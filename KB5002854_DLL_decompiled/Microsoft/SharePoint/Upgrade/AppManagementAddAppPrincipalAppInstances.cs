using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.23.0")]
internal class AppManagementAddAppPrincipalAppInstances : AppManagementServiceDatabaseAction
{
	private const string sqlstr = "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_AppPrincipalAppInstances]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_AppPrincipalAppInstances](\r\n                    [CompositePartitionKey] [varbinary](529) NOT NULL,\r\n                    [AppInstanceId] [uniqueidentifier] NOT NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_AppPrincipalInstances_CompositePartitionKey_AppInstanceId]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipalAppInstances] ADD CONSTRAINT [AM_AppPrincipalInstances_CompositePartitionKey_AppInstanceId] PRIMARY KEY CLUSTERED ([CompositePartitionKey], [AppInstanceId])\r\n            END\r\n            ";

	public override string Description => "Add AM_AppPrincipalAppInstances table.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458241u, string.Format(CultureInfo.InvariantCulture, "Add AM_AppPrincipalAppInstances table"));
		ExecuteDataDefinitionMethod(SqlSession, "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_AppPrincipalAppInstances]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_AppPrincipalAppInstances](\r\n                    [CompositePartitionKey] [varbinary](529) NOT NULL,\r\n                    [AppInstanceId] [uniqueidentifier] NOT NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_AppPrincipalInstances_CompositePartitionKey_AppInstanceId]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipalAppInstances] ADD CONSTRAINT [AM_AppPrincipalInstances_CompositePartitionKey_AppInstanceId] PRIMARY KEY CLUSTERED ([CompositePartitionKey], [AppInstanceId])\r\n            END\r\n            ");
	}
}
