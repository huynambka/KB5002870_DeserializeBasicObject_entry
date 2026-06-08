using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.267.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_267_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Handle empty resource names in Notification sprocs";
}
