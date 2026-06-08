using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.0.1.0", BreaksSerialization = true)]
internal class PDEUpgraderAction_16_0_1_0 : PDECreateSchemaObjectsUpgrader
{
	public override string Description => "Create schema objects for project in Content database";
}
