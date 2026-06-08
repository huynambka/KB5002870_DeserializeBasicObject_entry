using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.222.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_222_0 : EmptyDatabaseUpgrader
{
	public override string Description => "The ReadProjects sproc needs to sort tasks by TASK_OPTINDEX column to ensure correct Outline numbering";
}
