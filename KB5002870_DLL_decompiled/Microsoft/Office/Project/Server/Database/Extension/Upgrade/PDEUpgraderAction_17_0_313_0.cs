using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("17.0.313.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_17_0_313_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Modified stored procedure to support multilingual for that changed datatype varchar to nvarchar";
}
