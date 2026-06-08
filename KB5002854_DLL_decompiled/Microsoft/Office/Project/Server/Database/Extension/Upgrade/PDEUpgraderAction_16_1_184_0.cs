using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.184.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_184_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add published project UID to the Engagements rollup view";
}
