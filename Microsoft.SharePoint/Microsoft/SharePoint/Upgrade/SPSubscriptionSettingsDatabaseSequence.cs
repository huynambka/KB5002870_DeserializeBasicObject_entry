using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003355 RID: 13141
	[TargetSchemaVersion("16.0.1.1")]
	[ActionBaseType(typeof(SPSubscriptionSettingsDatabaseAction))]
	[TargetUpgradableObject(typeof(SPSubscriptionSettingsDatabase))]
	[Phase(0)]
	[BackwardsCompatibleSchemaVersion("15.0.4.0")]
	[Guid("7BEBEA20-0544-47a0-836C-277FD405361A")]
	internal sealed class SPSubscriptionSettingsDatabaseSequence : SPDatabaseWssSequence
	{
		// Token: 0x17009F46 RID: 40774
		// (get) Token: 0x0601ED30 RID: 126256 RVA: 0x00A9D097 File Offset: 0x00A9B297
		private SPSubscriptionSettingsDatabase SubscriptionSettingsDatabase
		{
			get
			{
				return base.UpgradableObject as SPSubscriptionSettingsDatabase;
			}
		}

		// Token: 0x17009F47 RID: 40775
		// (get) Token: 0x0601ED31 RID: 126257 RVA: 0x00A9D0A4 File Offset: 0x00A9B2A4
		protected override string DatabaseConnectionString
		{
			get
			{
				return this.SubscriptionSettingsDatabase.DatabaseConnectionString;
			}
		}

		// Token: 0x17009F48 RID: 40776
		// (get) Token: 0x0601ED32 RID: 126258 RVA: 0x00A9D0B1 File Offset: 0x00A9B2B1
		public override bool PlaceHolderSequence
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601ED33 RID: 126259 RVA: 0x00A9D0B4 File Offset: 0x00A9B2B4
		public override void Upgrade()
		{
			base.Log.DebugTag(2459664U, string.Format(CultureInfo.InvariantCulture, "Performing database upgrade for the Subscription Settings Database.", new object[0]));
			base.RevokeRolesPermissions("dbo");
			base.Upgrade();
			base.Log.DebugTag(2459665U, string.Format(CultureInfo.InvariantCulture, "Successfully completed database upgrade for the Subscription Settings Database.", new object[0]));
			base.Log.DebugTag(2459666U, string.Format(CultureInfo.InvariantCulture, "Refreshing stored procedures and functions for the Subscription Settings Database.", new object[0]));
		}

		// Token: 0x0601ED34 RID: 126260 RVA: 0x00A9D141 File Offset: 0x00A9B341
		public override void PostUpgrade()
		{
			base.PostUpgrade();
			base.DropRoleMemberOfDBOwner("dbo");
		}
	}
}
