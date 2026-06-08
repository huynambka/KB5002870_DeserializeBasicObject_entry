using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.66.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_66_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_WEB_SP_QRY_Statusing_QueryTransactionDelta to include updates that are in the rejected, pending state and submission date";
}
