using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.252.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_252_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Remove RES_CODE as part of the redaction.";
}
