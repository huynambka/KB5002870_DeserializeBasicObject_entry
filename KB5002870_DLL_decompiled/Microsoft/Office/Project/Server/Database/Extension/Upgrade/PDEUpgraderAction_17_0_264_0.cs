using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.264.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_264_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove obsolete user export stored procedures";
}
