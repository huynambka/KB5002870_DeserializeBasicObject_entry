using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.121.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_121_0 : EmptyDatabaseUpgrader
{
	public override string Description => "fix bug duplicate rows returned for one resource in ResourceDemandTimephasedDataSet";
}
