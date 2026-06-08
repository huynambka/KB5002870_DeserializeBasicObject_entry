using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.88.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_88_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Create a new OData View MSP_EpmResourceDemandByDay_UserView";
}
