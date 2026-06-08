using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.1.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_1_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Include PROJ_UTILIZATION_TYPE,PROJ_UTILIZATION_DATE and PROJ_IDENTIFIER fields for Archive and Restore.";
}
