using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.167.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_167_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Updated pjpub.MSP_WEB_SP_QRY_Statusing_CreateNewAssignment so that correct status manager is set.";
}
