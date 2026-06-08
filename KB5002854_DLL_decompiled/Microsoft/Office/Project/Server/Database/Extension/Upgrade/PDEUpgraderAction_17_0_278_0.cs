using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.278.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_278_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Adding MSP_WEB_SP_QRY_ClearUpdateConflictsFromSaved2 to improve perf of ConflictResolutionMessage";
}
