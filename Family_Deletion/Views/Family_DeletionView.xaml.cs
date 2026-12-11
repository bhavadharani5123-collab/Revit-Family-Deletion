using Family_Deletion.ViewModels;

namespace Family_Deletion.Views
{
    /// <summary>
    ///     Represents the add-in window.
    /// </summary>
    public sealed partial class Family_DeletionView
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Family_DeletionView" /> class.
        /// </summary>
        /// <param name="viewModel">The view model associated with the window.</param>
        public Family_DeletionView(Family_DeletionViewModel viewModel)
        {
            DataContext = viewModel;
            InitializeComponent();
        }
    }
}
