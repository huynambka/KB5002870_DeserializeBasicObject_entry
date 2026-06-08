using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.241.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_241_0 : EmptyDatabaseUpgrader
{
	public override string Description => "New sproc to get subprojects from draft store";
}
