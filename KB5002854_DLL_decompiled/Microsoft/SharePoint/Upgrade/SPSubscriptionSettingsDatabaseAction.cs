namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPSubscriptionSettingsDatabaseAction : SPDatabaseWssAction
{
	protected SPSubscriptionSettingsDatabase SubscriptionSettingsDatabase => base.UpgradableObject as SPSubscriptionSettingsDatabase;
}
