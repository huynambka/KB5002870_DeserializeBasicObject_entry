using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.215.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_215_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update RDBSCHEMA.MSP_GetTimephasedAssignmentsAndEngagementsWorkByResourceAndProject to filter out inactive tasks";
}
