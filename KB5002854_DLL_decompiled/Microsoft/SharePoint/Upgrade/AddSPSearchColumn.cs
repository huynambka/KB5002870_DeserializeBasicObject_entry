using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.8.0")]
internal class AddSPSearchColumn : SPGlobalExtensionUpgradeAction
{
	public override string Description => "Add the SPSearch column";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPGlobalExtensionSchema.AddSPSearchToGlobal();
}
