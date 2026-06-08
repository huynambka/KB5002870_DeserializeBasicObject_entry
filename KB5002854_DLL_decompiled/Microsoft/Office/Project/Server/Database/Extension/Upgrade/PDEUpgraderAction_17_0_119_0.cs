using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.119.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_119_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add specific check if the #NOLOCK for MSP_EpmTaskByDay is added";
}
