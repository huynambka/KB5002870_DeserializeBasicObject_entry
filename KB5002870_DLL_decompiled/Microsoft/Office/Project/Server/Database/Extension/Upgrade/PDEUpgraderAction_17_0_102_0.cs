using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.102.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_102_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add a new version of Lock_Next_Available_Group with a timeout on sp_getapplock";
}
