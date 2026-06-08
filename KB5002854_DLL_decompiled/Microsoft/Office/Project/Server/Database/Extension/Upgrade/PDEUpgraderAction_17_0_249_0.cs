using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.249.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_249_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Moved reporting resource plan sproc to right DAL for Export";
}
