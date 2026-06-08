using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.186.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_186_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Create the projectworkflowstatusinfo user view to be used by OData.";
}
