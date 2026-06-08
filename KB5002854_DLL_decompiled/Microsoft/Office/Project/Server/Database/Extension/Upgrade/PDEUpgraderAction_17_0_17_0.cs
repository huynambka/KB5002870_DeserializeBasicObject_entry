using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.17.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_17_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove Project Identifier from reporting related sproc in pub";
}
