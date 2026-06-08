using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.22.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_22_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fix deadlock on MSP_ASSIGNMENTS_SAVED when calling MSP_DATAEDIT_SET_ASSIGNMENTSAVED_DATA";
}
