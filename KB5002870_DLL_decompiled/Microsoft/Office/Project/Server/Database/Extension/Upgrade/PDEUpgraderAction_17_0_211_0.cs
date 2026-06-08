using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.211.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_211_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Create draft user data related sprocs for getting list of projects. ";
}
