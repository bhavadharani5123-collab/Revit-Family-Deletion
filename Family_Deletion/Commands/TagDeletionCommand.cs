using Autodesk.Revit.Attributes;
using Family_Deletion.ViewModels;
using Family_Deletion.Views;
using Nice3point.Revit.Toolkit.External;

namespace Family_Deletion.Commands
{
    /// <summary>
    ///     External command that opens the Tag Deletion window.
    ///     Allows the user to select and delete tag families along with
    ///     all placed tag instances of those families in the current document.
    /// </summary>
    [UsedImplicitly]
    [Transaction(TransactionMode.Manual)]
    public class TagDeletionCommand : ExternalCommand
    {
        /// <inheritdoc />
        public override void Execute()
        {
            var doc = Application.ActiveUIDocument.Document;
            var viewModel = new TagDeletionViewModel(doc);
            var view = new TagDeletionView(viewModel);
            view.ShowDialog();
        }
    }
}
