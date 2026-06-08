using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.135.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_135_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Changed the MSP_Epm_DeleteProject store procedure";
}
