using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.129.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_129_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Convert various SSP data access methods to use TVPs";
}
