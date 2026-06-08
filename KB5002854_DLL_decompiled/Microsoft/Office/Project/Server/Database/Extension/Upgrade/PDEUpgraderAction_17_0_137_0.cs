using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.137.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_137_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add MSP_WEB_SP_QRY_ReadTransactions4 sproc to eliminate deadlock by two conflicting index locks on MSP_ASSIGNMENT_TRANSACTIONS table during select and delete (MSP_WEB_SP_QRY_Statusing_SubmitAssignment)";
}
