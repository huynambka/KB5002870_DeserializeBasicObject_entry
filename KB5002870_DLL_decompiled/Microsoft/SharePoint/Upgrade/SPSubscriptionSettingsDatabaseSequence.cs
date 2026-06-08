using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPSubscriptionSettingsDatabaseAction))]
[BackwardsCompatibleSchemaVersion("15.0.4.0")]
[Guid("7BEBEA20-0544-47a0-836C-277FD405361A")]
[Phase(0)]
[TargetSchemaVersion("16.0.1.1")]
[TargetUpgradableObject(typeof(SPSubscriptionSettingsDatabase))]
internal sealed class SPSubscriptionSettingsDatabaseSequence : SPDatabaseWssSequence
{
	private SPSubscriptionSettingsDatabase SubscriptionSettingsDatabase => base.UpgradableObject as SPSubscriptionSettingsDatabase;

	protected override string DatabaseConnectionString => SubscriptionSettingsDatabase.DatabaseConnectionString;

	public override bool PlaceHolderSequence => true;

	public override void Upgrade()
	{
		base.Log.DebugTag(2459664u, string.Format(CultureInfo.InvariantCulture, "Performing database upgrade for the Subscription Settings Database."));
		RevokeRolesPermissions("dbo");
		base.Upgrade();
		base.Log.DebugTag(2459665u, string.Format(CultureInfo.InvariantCulture, "Successfully completed database upgrade for the Subscription Settings Database."));
		base.Log.DebugTag(2459666u, string.Format(CultureInfo.InvariantCulture, "Refreshing stored procedures and functions for the Subscription Settings Database."));
	}

	public override void PostUpgrade()
	{
		base.PostUpgrade();
		DropRoleMemberOfDBOwner("dbo");
	}
}
