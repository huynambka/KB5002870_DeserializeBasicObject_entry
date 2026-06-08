using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.134.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_134_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove unused sproc pjdraft.MSP_ProjQ_Lock_Next_Available_Group";
}
