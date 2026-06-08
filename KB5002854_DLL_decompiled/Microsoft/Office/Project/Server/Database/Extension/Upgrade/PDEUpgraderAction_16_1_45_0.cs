using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.45.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_45_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fixed sprocs that read installed languages";
}
