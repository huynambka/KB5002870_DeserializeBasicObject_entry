using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.151.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_151_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_Epm_ResourceTimesheetData sproc";
}
