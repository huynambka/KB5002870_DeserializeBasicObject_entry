using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.255.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_255_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update Delete Hierarchy sproc to also fix up subprojects proj_type";
}
