using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.29.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_29_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Read resource name from msp_resouces instead from msp_project_resources";
}
