using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030CD RID: 12493
	[TargetSchemaVersion("15.0.22.0")]
	internal class AddAppHostingSeatTable : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B78 RID: 39800
		// (get) Token: 0x0601E410 RID: 123920 RVA: 0x00A781C2 File Offset: 0x00A763C2
		public override string Description
		{
			get
			{
				return "Adding App hosting seat management table and related tvfs and procs";
			}
		}

		// Token: 0x0601E411 RID: 123921 RVA: 0x00A781CC File Offset: 0x00A763CC
		public override void Upgrade()
		{
			base.Log.DebugTag(2458211U, string.Format(CultureInfo.InvariantCulture, "Running upgrade action to add AM_SiteSubscriptionAppSeatData", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[AM_SiteSubscriptionAppSeatData]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_SiteSubscriptionAppSeatData]\r\n                (\r\n                    [CompositePartitionKey] varbinary(17) NOT NULL,\r\n                    [AppSeatQuota] float NULL,\r\n                    [AppInstanceCountQuota] float NULL,\r\n                    [AppInstanceCounter] int NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_SiteSubscriptionAppSeatData_CompositePartitionKey]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_SiteSubscriptionAppSeatData] ADD CONSTRAINT [AM_SiteSubscriptionAppSeatData_CompositePartitionKey] PRIMARY KEY CLUSTERED ([CompositePartitionKey])\r\n            END\r\n            ");
			base.Log.DebugTag(2458240U, string.Format(CultureInfo.InvariantCulture, "Done adding table AM_SiteSubscriptionAppSeatData", new object[0]));
		}

		// Token: 0x040192F0 RID: 103152
		private const string sqlstr = "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[AM_SiteSubscriptionAppSeatData]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_SiteSubscriptionAppSeatData]\r\n                (\r\n                    [CompositePartitionKey] varbinary(17) NOT NULL,\r\n                    [AppSeatQuota] float NULL,\r\n                    [AppInstanceCountQuota] float NULL,\r\n                    [AppInstanceCounter] int NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_SiteSubscriptionAppSeatData_CompositePartitionKey]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_SiteSubscriptionAppSeatData] ADD CONSTRAINT [AM_SiteSubscriptionAppSeatData_CompositePartitionKey] PRIMARY KEY CLUSTERED ([CompositePartitionKey])\r\n            END\r\n            ";
	}
}
