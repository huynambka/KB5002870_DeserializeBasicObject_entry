using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.214.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_214_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Export portfolio information and enhance column names returned from database";
}
