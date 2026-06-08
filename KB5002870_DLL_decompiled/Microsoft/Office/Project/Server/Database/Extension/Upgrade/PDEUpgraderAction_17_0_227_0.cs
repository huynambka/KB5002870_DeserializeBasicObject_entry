using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.227.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_227_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Another sproc update for RedactUser.";
}
