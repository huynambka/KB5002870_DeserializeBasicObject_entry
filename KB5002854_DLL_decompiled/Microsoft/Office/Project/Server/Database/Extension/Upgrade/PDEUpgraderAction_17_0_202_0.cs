using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.202.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_202_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Create publishing privacy related sprocs. ";
}
