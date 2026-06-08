using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.92.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_92_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix e-global bug in earlier checkin/checkout change";
}
