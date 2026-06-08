using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.100.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_100_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_FailedUpdateTransactions sproc";
}
