using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.30.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_30_0 : EmptyDatabaseUpgrader
{
	public override string Description => "MSP_WSS_DeleteListItemAssociations needs to delete links between issues or risks and documents";
}
