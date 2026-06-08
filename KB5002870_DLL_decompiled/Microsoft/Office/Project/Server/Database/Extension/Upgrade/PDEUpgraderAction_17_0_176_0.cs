using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.176.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_176_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add pjdiag functions";
}
