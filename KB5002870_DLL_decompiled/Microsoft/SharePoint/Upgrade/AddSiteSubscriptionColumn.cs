using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.5.0")]
internal class AddSiteSubscriptionColumn : SPGlobalExtensionUpgradeAction
{
	public override string Description => "Add the SiteSubscription column";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPGlobalExtensionSchema.AddSiteSubscriptionToGlobal();
}
