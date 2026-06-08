using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.221.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_221_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix lookup table validation for local fields";
}
