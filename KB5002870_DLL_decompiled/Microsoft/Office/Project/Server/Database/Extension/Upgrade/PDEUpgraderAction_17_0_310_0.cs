using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.310.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_310_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update some queries to use no lock on MSP_PROJECT";
}
