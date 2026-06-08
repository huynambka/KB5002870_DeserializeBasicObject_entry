using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.27.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_27_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Show locked tasks lines in timesheet but only if there are actuals, update PUBSCHEMA.MSP_WEB_SP_QRY_GetTimeSheetLineStatusingDataByTSUID";
}
