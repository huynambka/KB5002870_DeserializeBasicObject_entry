using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.48.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_48_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix SSP Sproc to include RTF fields";
}
