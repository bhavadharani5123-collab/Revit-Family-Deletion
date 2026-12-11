using Autodesk.Revit.Attributes;
using Family_Deletion.ViewModels;
using Family_Deletion.Views;
using Nice3point.Revit.Toolkit.External;

namespace Family_Deletion.Commands
{
    /// <summary>
    ///     Provides the Revit external command entry point.
    /// </summary>
    [UsedImplicitly]
    [Transaction(TransactionMode.Manual)]
    public class StartupCommand : ExternalCommand
    {
        /// <inheritdoc />
        public override void Execute()
        {
            var viewModel = new Family_DeletionViewModel();
            var view = new Family_DeletionView(viewModel);
            view.ShowDialog();
        }
    }
}
