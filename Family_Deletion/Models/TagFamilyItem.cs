using System.Collections.ObjectModel;
using Autodesk.Revit.DB;

namespace Family_Deletion.Models
{
    /// <summary>
    ///     Represents a Revit <see cref="Family" /> in the Tag Deletion tree view.
    ///     Acts as the parent node; its child nodes are <see cref="TagSymbolItem" />
    ///     instances (one per FamilySymbol / type).
    ///     <para>
    ///         <see cref="IsSelected" /> is tri-state:
    ///         <c>true</c>  = all types selected,
    ///         <c>false</c> = no types selected,
    ///         <c>null</c>  = some types selected (indeterminate).
    ///     </para>
    /// </summary>
    public sealed class TagFamilyItem : ObservableObject
    {
        private bool? _isSelected = false;
        private bool _isExpanded = true;

        /// <summary>
        ///     <c>true</c> while cascading a selection change to child symbols so that
        ///     <see cref="RefreshSelectionState" /> does not run recursively.
        /// </summary>
        private bool _propagatingToChildren;

        /// <summary>
        ///     Initializes a new instance of <see cref="TagFamilyItem" />.
        /// </summary>
        /// <param name="family">The underlying Revit Family element.</param>
        public TagFamilyItem(Family family)
        {
            Family = family;
            FamilyName = family.Name;
            CategoryName = family.FamilyCategory?.Name ?? "Unknown Category";
            Symbols = new ObservableCollection<TagSymbolItem>();
        }

        // ── Properties ────────────────────────────────────────────────────────

        /// <summary>The underlying Revit Family element.</summary>
        public Family Family { get; }

        /// <summary>The family name shown as the parent tree node.</summary>
        public string FamilyName { get; }

        /// <summary>Category name (e.g. "Wall Tags", "Door Tags").</summary>
        public string CategoryName { get; }

        /// <summary>Child nodes — one per FamilySymbol (type) in this family.</summary>
        public ObservableCollection<TagSymbolItem> Symbols { get; }

        /// <summary>Whether the tree node is expanded to show sub-types.</summary>
        public bool IsExpanded
        {
            get => _isExpanded;
            set => SetProperty(ref _isExpanded, value);
        }

        /// <summary>
        ///     Tri-state selection for the family checkbox.
        ///     Setting it from the UI cascades the value to all child symbols.
        /// </summary>
        public bool? IsSelected
        {
            get => _isSelected;
            set
            {
                // When the UI clicks an indeterminate checkbox it passes null → treat as "select all"
                var resolved = value ?? true;
                if (!SetProperty(ref _isSelected, resolved)) return;

                OnPropertyChanged(nameof(SelectedTypeCount));

                // Cascade to children without re-triggering RefreshSelectionState
                _propagatingToChildren = true;
                foreach (var symbol in Symbols)
                    symbol.SetSelectedSilent(resolved);
                _propagatingToChildren = false;
            }
        }

        /// <summary>Number of types that are currently selected.</summary>
        public int SelectedTypeCount => Symbols.Count(s => s.IsSelected);

        // ── Internal API ──────────────────────────────────────────────────────

        /// <summary>
        ///     Recalculates <see cref="IsSelected" /> based on current child symbol states.
        ///     Called by <see cref="TagSymbolItem" /> whenever its own <c>IsSelected</c> changes.
        /// </summary>
        internal void RefreshSelectionState()
        {
            if (_propagatingToChildren) return;

            var selected = Symbols.Count(s => s.IsSelected);
            bool? newState = selected == 0 ? false
                           : selected == Symbols.Count ? true
                           : (bool?)null;

            SetProperty(ref _isSelected, newState, nameof(IsSelected));
            OnPropertyChanged(nameof(SelectedTypeCount));
        }
    }
}
