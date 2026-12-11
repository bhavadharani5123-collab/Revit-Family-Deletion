using Autodesk.Revit.DB;

namespace Family_Deletion.Models
{
    /// <summary>
    ///     Represents a single <see cref="FamilySymbol" /> (sub-type / type definition)
    ///     within a tag family, shown as a child node in the Tag Deletion tree view.
    /// </summary>
    public sealed class TagSymbolItem : ObservableObject
    {
        private bool _isSelected;
        private readonly TagFamilyItem _parent;

        /// <summary>
        ///     Initializes a new instance of <see cref="TagSymbolItem" />.
        /// </summary>
        /// <param name="symbol">The underlying Revit FamilySymbol.</param>
        /// <param name="parent">The parent <see cref="TagFamilyItem" /> that owns this type.</param>
        public TagSymbolItem(FamilySymbol symbol, TagFamilyItem parent)
        {
            Symbol = symbol;
            TypeName = string.IsNullOrWhiteSpace(symbol.Name) ? "(Default)" : symbol.Name;
            _parent = parent;
        }

        // ── Properties ────────────────────────────────────────────────────────

        /// <summary>The underlying Revit FamilySymbol element.</summary>
        public FamilySymbol Symbol { get; }

        /// <summary>The type name shown in the tree (e.g. "LIGHTING FIXTURE TAG").</summary>
        public string TypeName { get; }

        /// <summary>ElementId of this symbol, used during deletion.</summary>
        public ElementId SymbolId => Symbol.Id;

        /// <summary>Whether this type is checked for deletion.</summary>
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (SetProperty(ref _isSelected, value))
                    _parent.RefreshSelectionState(); // update parent tri-state
            }
        }

        /// <summary>
        ///     Sets the selection state without triggering a parent refresh.
        ///     Used when the parent cascades a selection change down to its children.
        /// </summary>
        internal void SetSelectedSilent(bool value)
        {
            SetProperty(ref _isSelected, value, nameof(IsSelected));
        }
    }
}
