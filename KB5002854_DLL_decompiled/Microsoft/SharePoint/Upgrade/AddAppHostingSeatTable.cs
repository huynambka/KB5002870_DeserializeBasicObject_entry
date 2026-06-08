using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.22.0")]
internal class AddAppHostingSeatTable : AppManagementServiceDatabaseAction
{
	private const string sqlstr = "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[AM_SiteSubscriptionAppSeatData]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_SiteSubscriptionAppSeatData]\r\n                (\r\n                    [CompositePartitionKey] varbinary(17) NOT NULL,\r\n                    [AppSeatQuota] float NULL,\r\n                    [AppInstanceCountQuota] float NULL,\r\n                    [AppInstanceCounter] int NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_SiteSubscriptionAppSeatData_CompositePartitionKey]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_SiteSubscriptionAppSeatData] ADD CONSTRAINT [AM_SiteSubscriptionAppSeatData_CompositePartitionKey] PRIMARY KEY CLUSTERED ([CompositePartitionKey])\r\n            END\r\n            ";

	public override string Description => "Adding App hosting seat management table and related tvfs and procs";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458211u, string.Format(CultureInfo.InvariantCulture, "Running upgrade action to add AM_SiteSubscriptionAppSeatData"));
		ExecuteDataDefinitionMethod(SqlSession, "\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[AM_SiteSubscriptionAppSeatData]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_SiteSubscriptionAppSeatData]\r\n                (\r\n                    [CompositePartitionKey] varbinary(17) NOT NULL,\r\n                    [AppSeatQuota] float NULL,\r\n                    [AppInstanceCountQuota] float NULL,\r\n                    [AppInstanceCounter] int NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_SiteSubscriptionAppSeatData_CompositePartitionKey]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_SiteSubscriptionAppSeatData] ADD CONSTRAINT [AM_SiteSubscriptionAppSeatData_CompositePartitionKey] PRIMARY KEY CLUSTERED ([CompositePartitionKey])\r\n            END\r\n            ");
		base.Log.DebugTag(2458240u, string.Format(CultureInfo.InvariantCulture, "Done adding table AM_SiteSubscriptionAppSeatData"));
	}
}
