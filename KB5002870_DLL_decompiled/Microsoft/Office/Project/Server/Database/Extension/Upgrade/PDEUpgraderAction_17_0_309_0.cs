using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.309.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_309_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Added new sproc same as ReadTimePhasedDataForAssignments with few optimizations";
}
