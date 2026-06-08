using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.233.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_233_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove some properties from Project User data that are exported in XML";
}
