using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.8.0")]
internal class EntitlementsM2IntegrationUpgrade : AppManagementServiceDatabaseAction
{
	private static string EnsureChangesSql = "\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AM_ProductOAuthRegistration_CompositePartitionKey_AppId]') AND type = 'IF')\r\n            BEGIN\r\n                DROP FUNCTION [dbo].[TVF_AM_ProductOAuthRegistration_CompositePartitionKey_AppId]\r\n            END\r\n\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_ProductOAuthRegistration_CompositePartitionKey_AppId]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_ProductOAuthRegistration] DROP CONSTRAINT [AM_ProductOAuthRegistration_CompositePartitionKey_AppId]\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[AM_ProductOAuthRegistration]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_ProductOAuthRegistration]\r\n                (\r\n                    [CompositePartitionKey] varbinary(33) NOT NULL,\r\n                    [AppId] nvarchar(256) NOT NULL,\r\n                    [AppInstanceId] uniqueidentifier NOT NULL\r\n                )\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_ProductOAuthRegistration] ALTER COLUMN [AppId] nvarchar(256) NOT NULL\r\n                ALTER TABLE [dbo].[AM_ProductOAuthRegistration] ADD [AppInstanceId] uniqueidentifier NOT NULL DEFAULT NEWID()\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_ProductOAuthRegistration_CompositePartitionKey_AppId_AppInstanceId]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_ProductOAuthRegistration] ADD CONSTRAINT [AM_ProductOAuthRegistration_CompositePartitionKey_AppId_AppInstanceId] PRIMARY KEY CLUSTERED ([CompositePartitionKey], [AppId], [AppInstanceId])\r\n            END\r\n            ";

	public override string Description => "Schema changes introduced for the integration of SP Entitlements (Licensing) M2 FC with other FCs.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458191u, string.Format(CultureInfo.InvariantCulture, "Changing the data type of AppId column of AM_ProductOAuthRegistration table to nvarchar"));
		ExecuteDataDefinitionMethod(SqlSession, EnsureChangesSql);
	}
}
