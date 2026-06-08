using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.15.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_15_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Show locked tasks lines in timesheet if there are actuals, update PUBSCHEMA.MSP_WEB_SP_QRY_GetTimeSheetLineStatusingDataByTSUID";
}
