using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.28.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_28_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update MSP_ASSIGNMENT_CUSTOM_FIELDS_VIEW to return primary and secondary UID correctly to enable filtering";
}
