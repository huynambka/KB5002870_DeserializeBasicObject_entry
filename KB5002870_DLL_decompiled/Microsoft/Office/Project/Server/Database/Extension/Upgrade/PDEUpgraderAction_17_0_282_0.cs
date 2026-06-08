using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.282.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_282_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix issue with export of other web settings for User properties";
}
