using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.230.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_230_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Change MSP_PUBLISH_PROJECT_CUSTOM_FIELDS_UPDATE to take the @projUID parameter into account";
}
