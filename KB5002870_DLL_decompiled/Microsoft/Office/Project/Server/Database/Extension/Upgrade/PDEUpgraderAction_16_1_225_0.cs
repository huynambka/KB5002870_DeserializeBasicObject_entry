using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.225.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_225_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add diagnostic for shadow tables";
}
