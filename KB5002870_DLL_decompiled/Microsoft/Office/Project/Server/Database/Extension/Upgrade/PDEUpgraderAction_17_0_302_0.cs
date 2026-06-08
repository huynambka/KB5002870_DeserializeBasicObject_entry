using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.302.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_302_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Trigger Deliverables Sync Queue job when splist is empty but msp_deliverables has records";
}
