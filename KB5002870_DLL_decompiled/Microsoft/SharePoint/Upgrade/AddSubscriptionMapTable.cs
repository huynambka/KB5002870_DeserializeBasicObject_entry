using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.3.0")]
internal class AddSubscriptionMapTable : SPGlobalExtensionUpgradeAction
{
	public override string Description => "Add the SubscriptionMap table";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPGlobalExtensionSchema.AddSubscriptionMapTable();
}
