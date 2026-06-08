using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.86.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_86_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Update the checkin/checkout SPROCS so they update both the Draft and Published stores in lockstep";
}
