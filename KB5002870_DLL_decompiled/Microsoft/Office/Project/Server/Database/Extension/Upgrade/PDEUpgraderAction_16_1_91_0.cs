using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.91.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_91_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Improve resiliency of Project Delete";
}
