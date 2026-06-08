using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.171.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_171_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Fixing MSP_DELETE_PROJECT_RESOURCES_INTERNAL for the case of deleting the same resource multiple times";
}
