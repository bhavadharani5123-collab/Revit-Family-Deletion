using System.Collections.ObjectModel;
using System.Windows;
using Autodesk.Revit.DB;
using CommunityToolkit.Mvvm.Input;
using Family_Deletion.Models;

namespace Family_Deletion.ViewModels
{
    /// <summary>
    ///     Drives the Tag Deletion window.
    ///     Builds a two-level tree of tag families and their sub-types (FamilySymbols).
    ///     Deletion can target an entire family or individual types within a family.
    /// </summary>
    public sealed class TagDeletionViewModel : ObservableObject
    {
        private readonly Document _document;
        private bool _selectAll;

        /// <inheritdoc cref="TagDeletionViewModel"/>
        /// <param name="document">The active Revit document.</param>
        public TagDeletionViewModel(Document document)
        {
            _document = document;
            TagFamilies = new ObservableCollection<TagFamilyItem>();
            DeleteSelectedCommand = new RelayCommand(DeleteSelected, CanDelete);
            SelectAllCommand = new RelayCommand(ToggleSelectAll);
            ExpandAllCommand = new RelayCommand(() => SetExpansion(true));
            CollapseAllCommand = new RelayCommand(() => SetExpansion(false));
            LoadTagFamilies();
        }

        // ── Public Properties ─────────────────────────────────────────────────

        /// <summary>Root nodes — one per tag family in the document.</summary>
        public ObservableCollection<TagFamilyItem> TagFamilies { get; }

        /// <summary>Master "select all" toggle state.</summary>
        public bool SelectAll
        {
            get => _selectAll;
            set => SetProperty(ref _selectAll, value);
        }

        /// <summary>
        ///     Summary shown in the toolbar, e.g.
        ///     "12 tag families  |  3 type(s) selected"
        /// </summary>
        public string StatusText =>
            $"{TagFamilies.Count} tag famil{(TagFamilies.Count == 1 ? "y" : "ies")}  |  " +
            $"{TagFamilies.Sum(f => f.SelectedTypeCount)} type(s) selected";

        // ── Commands ──────────────────────────────────────────────────────────

        /// <summary>Delete all selected tag families / types + their placed instances.</summary>
        public RelayCommand DeleteSelectedCommand { get; }

        /// <summary>Toggle every checkbox on or off.</summary>
        public RelayCommand SelectAllCommand { get; }

        /// <summary>Expand all family nodes.</summary>
        public RelayCommand ExpandAllCommand { get; }

        /// <summary>Collapse all family nodes.</summary>
        public RelayCommand CollapseAllCommand { get; }

        // ── Data Loading ──────────────────────────────────────────────────────

        /// <summary>
        ///     Queries every annotation-category <see cref="Family" /> in the document
        ///     and populates <see cref="TagFamilies" /> with a two-level tree
        ///     (family → its FamilySymbols).
        /// </summary>
        private void LoadTagFamilies()
        {
            TagFamilies.Clear();

            // All tag-related built-in categories.
            var tagCategories = new HashSet<BuiltInCategory>
            {
                BuiltInCategory.OST_WallTags,
                BuiltInCategory.OST_FloorTags,
                BuiltInCategory.OST_CeilingTags,
                BuiltInCategory.OST_RoofTags,
                BuiltInCategory.OST_DoorTags,
                BuiltInCategory.OST_WindowTags,
                BuiltInCategory.OST_ColumnTags,
                BuiltInCategory.OST_StructuralColumnTags,
                BuiltInCategory.OST_StructuralFramingTags,
                BuiltInCategory.OST_StructuralFoundationTags,
                BuiltInCategory.OST_PipeTags,
                BuiltInCategory.OST_DuctTags,
                BuiltInCategory.OST_MechanicalEquipmentTags,
                BuiltInCategory.OST_ElectricalEquipmentTags,
                BuiltInCategory.OST_ElectricalFixtureTags,
                BuiltInCategory.OST_LightingFixtureTags,
                BuiltInCategory.OST_FurnitureTags,
                BuiltInCategory.OST_PlumbingFixtureTags,
                BuiltInCategory.OST_RoomTags,
                BuiltInCategory.OST_AreaTags,
                BuiltInCategory.OST_MultiCategoryTags,
                BuiltInCategory.OST_MaterialTags,
                BuiltInCategory.OST_KeynoteTags,
                BuiltInCategory.OST_GenericAnnotation,
            };

            var families = new FilteredElementCollector(_document)
                .OfClass(typeof(Family))
                .Cast<Family>()
                .Where(f => f.FamilyCategory != null &&
                            tagCategories.Contains(GetBuiltInCategory(f.FamilyCategory.Id)))
                .OrderBy(f => f.Name);

            foreach (var family in families)
            {
                var familyItem = new TagFamilyItem(family);

                // Add one child node per FamilySymbol (type).
                var symbolIds = family.GetFamilySymbolIds().ToList();
                foreach (var symbolId in symbolIds)
                {
                    if (_document.GetElement(symbolId) is not FamilySymbol symbol) continue;

                    var symbolItem = new TagSymbolItem(symbol, familyItem);

                    // Bubble symbol selection changes up to status bar & delete button.
                    symbolItem.PropertyChanged += (_, args) =>
                    {
                        if (args.PropertyName != nameof(TagSymbolItem.IsSelected)) return;
                        DeleteSelectedCommand.NotifyCanExecuteChanged();
                        OnPropertyChanged(nameof(StatusText));
                    };

                    familyItem.Symbols.Add(symbolItem);
                }

                // Bubble family-level changes.
                familyItem.PropertyChanged += (_, _) =>
                {
                    DeleteSelectedCommand.NotifyCanExecuteChanged();
                    OnPropertyChanged(nameof(StatusText));
                };

                TagFamilies.Add(familyItem);
            }

            OnPropertyChanged(nameof(StatusText));
        }

        // ── Command Implementations ───────────────────────────────────────────

        private bool CanDelete() =>
            TagFamilies.Any(f => f.IsSelected == true || f.IsSelected == null);

        /// <summary>
        ///     Performs the deletion:
        ///     <list type="bullet">
        ///         <item>
        ///             Families where <c>IsSelected == true</c> (all types checked) →
        ///             delete the entire family including all types and placed instances.
        ///         </item>
        ///         <item>
        ///             Families where <c>IsSelected == null</c> (some types checked) →
        ///             delete only the checked types and their placed instances.
        ///             The family itself remains if it still has remaining types.
        ///         </item>
        ///     </list>
        /// </summary>
        private void DeleteSelected()
        {
            var fullFamilies  = TagFamilies.Where(f => f.IsSelected == true).ToList();
            var partialFamilies = TagFamilies.Where(f => f.IsSelected == null).ToList();

            if (fullFamilies.Count == 0 && partialFamilies.Count == 0) return;

            // ── Build confirmation text ───────────────────────────────────────
            var confirmLines = new List<string>();

            foreach (var f in fullFamilies)
                confirmLines.Add($"[Entire Family]  {f.FamilyName}  ({f.Symbols.Count} type(s))");

            foreach (var f in partialFamilies)
            {
                var selected = f.Symbols.Where(s => s.IsSelected).ToList();
                foreach (var s in selected)
                    confirmLines.Add($"[Type]  {f.FamilyName}  →  {s.TypeName}");
            }

            var answer = MessageBox.Show(
                "The following tag families / types and ALL their placed instances " +
                "in the model will be permanently deleted:\n\n  • " +
                string.Join("\n  • ", confirmLines) +
                "\n\nThis action cannot be undone. Continue?",
                "Confirm Tag Deletion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (answer != MessageBoxResult.Yes) return;

            // ── Execute in a single transaction ───────────────────────────────
            using var tx = new Transaction(_document, "Delete Tag Families / Types");
            tx.Start();

            var deletedFamilies  = 0;
            var deletedTypes     = 0;
            var deletedInstances = 0;
            var errors = new List<string>();

            // Delete entire families
            foreach (var fi in fullFamilies)
            {
                try
                {
                    var symbolIds = fi.Family.GetFamilySymbolIds().ToList();

                    foreach (var sid in symbolIds)
                        deletedInstances += DeleteTagInstances(sid);

                    foreach (var sid in symbolIds)
                        _document.Delete(sid);

                    _document.Delete(fi.Family.Id);
                    deletedFamilies++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Family '{fi.FamilyName}': {ex.Message}");
                }
            }

            // Delete selected types from partially-selected families
            foreach (var fi in partialFamilies)
            {
                foreach (var si in fi.Symbols.Where(s => s.IsSelected).ToList())
                {
                    try
                    {
                        deletedInstances += DeleteTagInstances(si.SymbolId);
                        _document.Delete(si.SymbolId);
                        deletedTypes++;
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Type '{fi.FamilyName} → {si.TypeName}': {ex.Message}");
                    }
                }
            }

            tx.Commit();

            // Refresh tree
            LoadTagFamilies();
            SelectAll = false;

            // ── Result summary ────────────────────────────────────────────────
            var summary =
                $"✔  Deleted {deletedFamilies} tag famil{(deletedFamilies == 1 ? "y" : "ies")} " +
                $"and {deletedTypes} individual type(s).\n" +
                $"✔  Removed {deletedInstances} placed tag instance(s) from the model.";

            if (errors.Count > 0)
                summary += $"\n\n⚠  {errors.Count} error(s):\n  • " + string.Join("\n  • ", errors);

            MessageBox.Show(summary, "Tag Deletion Complete",
                MessageBoxButton.OK,
                errors.Count > 0 ? MessageBoxImage.Warning : MessageBoxImage.Information);
        }

        /// <summary>
        ///     Toggles all family and symbol checkboxes between fully selected and
        ///     fully deselected.
        /// </summary>
        private void ToggleSelectAll()
        {
            var anySelected = TagFamilies.Any(f => f.IsSelected != false);
            var newState = !anySelected;

            foreach (var f in TagFamilies)
                f.IsSelected = newState;

            SelectAll = newState;
            DeleteSelectedCommand.NotifyCanExecuteChanged();
            OnPropertyChanged(nameof(StatusText));
        }

        /// <summary>Expands or collapses every family node in the tree.</summary>
        private void SetExpansion(bool expand)
        {
            foreach (var f in TagFamilies)
                f.IsExpanded = expand;
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        /// <summary>
        ///     Deletes all <see cref="IndependentTag" /> and <see cref="SpatialElementTag" />
        ///     instances that use the given <paramref name="symbolId" />.
        /// </summary>
        /// <returns>Number of instances deleted.</returns>
        private int DeleteTagInstances(ElementId symbolId)
        {
            var count = 0;

            var tagIds = new FilteredElementCollector(_document)
                .OfClass(typeof(IndependentTag))
                .Cast<IndependentTag>()
                .Where(t => t.GetTypeId() == symbolId)
                .Select(t => t.Id)
                .ToList();

            count += tagIds.Count;
            foreach (var id in tagIds)
                _document.Delete(id);

            var spatialIds = new FilteredElementCollector(_document)
                .OfClass(typeof(SpatialElementTag))
                .Cast<SpatialElementTag>()
                .Where(t => t.GetTypeId() == symbolId)
                .Select(t => t.Id)
                .ToList();

            count += spatialIds.Count;
            foreach (var id in spatialIds)
                _document.Delete(id);

            return count;
        }

        /// <summary>
        ///     Returns the <see cref="BuiltInCategory" /> for an <see cref="ElementId" />
        ///     using the correct API for the target Revit version.
        /// </summary>
        private static BuiltInCategory GetBuiltInCategory(ElementId id)
        {
#if REVIT2024_OR_GREATER
            return (BuiltInCategory)id.Value;
#else
            return (BuiltInCategory)id.IntegerValue;
#endif
        }
    }
}
