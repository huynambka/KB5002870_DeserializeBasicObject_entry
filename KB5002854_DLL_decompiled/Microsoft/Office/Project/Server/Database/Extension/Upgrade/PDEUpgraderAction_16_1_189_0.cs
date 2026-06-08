using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.189.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_189_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add sprocs to read only comments or only engagements metadata";
}
