using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.127.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_127_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove SQL logic that automatically sends rolled down CF values in the result set";
}
