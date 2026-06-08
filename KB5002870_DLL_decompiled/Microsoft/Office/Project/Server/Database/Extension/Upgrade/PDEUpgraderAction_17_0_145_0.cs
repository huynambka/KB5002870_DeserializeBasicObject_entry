using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.145.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_145_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Nest the SPDataAccess role as a member of PSDataAccess and PSReportingSchemaAdmin";
}
