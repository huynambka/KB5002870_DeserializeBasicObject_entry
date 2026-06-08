using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.63.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_63_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Keep CUSTOM_FIELD_UID when saving from WinProj/PCS.";
}
