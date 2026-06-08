using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.92.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_92_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_Epm_GetAllRelatedCustomFields sproc";
}
