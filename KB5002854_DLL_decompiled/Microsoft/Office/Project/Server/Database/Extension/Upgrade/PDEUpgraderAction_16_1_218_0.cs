using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[TargetSchemaVersion("16.1.218.0", BreaksSerialization = false)]
internal class PDEUpgraderAction_16_1_218_0 : EmptyDatabaseUpgrader
{
	public override string Description => "Add PK to batch update TVPs AssnCustFieldValuesChanges and TaskCustFieldValuesChanges";
}
