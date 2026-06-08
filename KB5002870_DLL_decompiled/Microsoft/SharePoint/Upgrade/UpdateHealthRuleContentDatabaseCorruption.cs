using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.25.0")]
internal sealed class UpdateHealthRuleContentDatabaseCorruption : SPFarmAction
{
	public override string Description => "Update the health rule ContentDatabaseCorruption to run only on servers that host a content Web application.";

	public override void Upgrade()
	{
		string text = string.Format("Microsoft.SharePoint.Administration.Health.ContentDatabaseCorruption, Microsoft.SharePoint.Health, Version={0}, Culture=neutral, PublicKeyToken={1}", "16.0.0.0", "71e9bce111e9429c");
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name = \"HealthRuleType\"/><Value Type=\"Text\">" + text + "</Value></Eq></Where>";
		using SPHealthRulesList sPHealthRulesList = SPHealthRulesList.Local;
		SPListItemCollection items = sPHealthRulesList.GetItems(sPQuery);
		int count = items.Count;
		if (count == 0)
		{
			base.Log.InfoTag(39688401u, "The Health Analysis Rule with type ContentDatabaseCorruption is not found.");
			return;
		}
		if (count > 1)
		{
			base.Log.InfoTag(39688402u, "Found multiple Health Analysis Rules with type ContentDatabaseCorruption. Only the first one will be upgraded.");
		}
		SPListItem sPListItem = items[0];
		sPListItem["HealthRuleService"] = typeof(SPWebService);
		sPListItem.Update();
		base.Log.InfoTag(39688403u, "Updated health rule ContentDatabaseCorruption.");
	}
}
