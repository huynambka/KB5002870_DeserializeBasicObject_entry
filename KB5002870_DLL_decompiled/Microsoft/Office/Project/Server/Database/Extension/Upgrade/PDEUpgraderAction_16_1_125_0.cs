using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.125.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_125_0 : EmptyDatabaseUpgrader
{
	public override string Description => "update MSP_ProjQ_Lock_Next_Available* sprocs to return READY_FOR_PROCESSING_DATE and PROCESSING_DATE and delete MSP_ProjQ_Update_Queue_Stats_Wait_Time";
}
