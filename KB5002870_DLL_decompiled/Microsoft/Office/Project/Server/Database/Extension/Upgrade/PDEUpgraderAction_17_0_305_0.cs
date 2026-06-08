using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.305.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_305_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Select resource by login name to fix CSOM SetOwner performance issue";
}
