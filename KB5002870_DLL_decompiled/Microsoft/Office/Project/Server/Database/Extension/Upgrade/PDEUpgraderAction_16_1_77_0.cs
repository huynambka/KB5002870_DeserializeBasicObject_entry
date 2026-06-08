using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.77.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_77_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Removing obsolete sprocs used by the obsolete full farm dependent upgraders";
}
