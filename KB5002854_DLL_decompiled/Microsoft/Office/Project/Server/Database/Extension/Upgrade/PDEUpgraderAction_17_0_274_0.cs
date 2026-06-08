using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.274.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_274_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update PUBSCHEMA.MSP_RESTORE_CUSTOM_FIELDS sproc to restore custom fields selectively";
}
