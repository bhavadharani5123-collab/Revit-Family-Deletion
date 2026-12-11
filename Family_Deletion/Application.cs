using Family_Deletion.Commands;
using Nice3point.Revit.Toolkit.External;

namespace Family_Deletion
{
    /// <summary>
    ///     Provides the Revit application entry point.
    ///     Registers two ribbon tabs:
    ///     1. Family_Deletion – general family management commands.
    ///     2. Tag Deletion    – tag family deletion commands.
    /// </summary>
    [UsedImplicitly]
    public class Application : ExternalApplication
    {
        /// <inheritdoc />
        public override void OnStartup()
        {
            CreateRibbon();
        }

        private void CreateRibbon()
        {
            // ── Tab 1: Family Deletion ────────────────────────────────────────
            var familyPanel = Application.CreatePanel("Commands", "Family_Deletion");

            familyPanel.AddPushButton<StartupCommand>("Execute")
                .SetImage("/Family_Deletion;component/Resources/Icons/RibbonIcon16.png")
                .SetLargeImage("/Family_Deletion;component/Resources/Icons/RibbonIcon32.png");

            // ── Tab 2: Tag Deletion ───────────────────────────────────────────
            var tagPanel = Application.CreatePanel("Tag Tools", "Tag Deletion");

            tagPanel.AddPushButton<TagDeletionCommand>("Delete Tags")
                .SetImage("/Family_Deletion;component/Resources/Icons/TagDeleteIcon16.png")
                .SetLargeImage("/Family_Deletion;component/Resources/Icons/TagDeleteIcon32.png")
                .SetToolTip("Delete selected tag families and all their placed instances from the model.");
        }
    }
}
