using Family_Deletion.ViewModels;

namespace Family_Deletion.Views
{
    /// <summary>
    ///     Interaction logic for the Tag Deletion window.
    /// </summary>
    public sealed partial class TagDeletionView
    {
        /// <summary>
        ///     Initializes a new instance of <see cref="TagDeletionView" />.
        /// </summary>
        /// <param name="viewModel">The view model that drives this window.</param>
        public TagDeletionView(TagDeletionViewModel viewModel)
        {
            DataContext = viewModel;
            InitializeComponent();
        }
    }
}
