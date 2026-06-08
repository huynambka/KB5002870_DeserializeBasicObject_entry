using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.16.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_16_0 : EmptyDatabaseUpgrader
{
	public override string Description => "UDPLOCK hint was missing from pjdraft.MSP_PROJECTS";
}
