using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.314.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_314_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Updating SPROC MSP_WINPROJ_UPDATE_PROJECT_HIERARCHIES to save default rev_counter value 1 after restore the master project in MSP_PROj_HIERACHIES table";
}
