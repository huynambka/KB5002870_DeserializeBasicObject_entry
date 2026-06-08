using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030BF RID: 12479
	[TargetSchemaVersion("15.0.8.0")]
	internal class EntitlementsM2IntegrationUpgrade : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B6A RID: 39786
		// (get) Token: 0x0601E3DD RID: 123869 RVA: 0x00A77BED File Offset: 0x00A75DED
		public override string Description
		{
			get
			{
				return "Schema changes introduced for the integration of SP Entitlements (Licensing) M2 FC with other FCs.";
			}
		}

		// Token: 0x0601E3DE RID: 123870 RVA: 0x00A77BF4 File Offset: 0x00A75DF4
		public override void Upgrade()
		{
			base.Log.DebugTag(2458191U, string.Format(CultureInfo.InvariantCulture, "Changing the data type of AppId column of AM_ProductOAuthRegistration table to nvarchar", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, EntitlementsM2IntegrationUpgrade.EnsureChangesSql);
		}

		// Token: 0x040192DE RID: 103134
		private static string EnsureChangesSql = "\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AM_ProductOAuthRegistration_CompositePartitionKey_AppId]') AND type = 'IF')\r\n            BEGIN\r\n                DROP FUNCTION [dbo].[TVF_AM_ProductOAuthRegistration_CompositePartitionKey_AppId]\r\n            END\r\n\r\n            IF EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_ProductOAuthRegistration_CompositePartitionKey_AppId]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_ProductOAuthRegistration] DROP CONSTRAINT [AM_ProductOAuthRegistration_CompositePartitionKey_AppId]\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[AM_ProductOAuthRegistration]') AND TYPE_DESC=N'USER_TABLE')\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_ProductOAuthRegistration]\r\n                (\r\n                    [CompositePartitionKey] varbinary(33) NOT NULL,\r\n                    [AppId] nvarchar(256) NOT NULL,\r\n                    [AppInstanceId] uniqueidentifier NOT NULL\r\n                )\r\n            END\r\n            ELSE\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_ProductOAuthRegistration] ALTER COLUMN [AppId] nvarchar(256) NOT NULL\r\n                ALTER TABLE [dbo].[AM_ProductOAuthRegistration] ADD [AppInstanceId] uniqueidentifier NOT NULL DEFAULT NEWID()\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_ProductOAuthRegistration_CompositePartitionKey_AppId_AppInstanceId]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_ProductOAuthRegistration] ADD CONSTRAINT [AM_ProductOAuthRegistration_CompositePartitionKey_AppId_AppInstanceId] PRIMARY KEY CLUSTERED ([CompositePartitionKey], [AppId], [AppInstanceId])\r\n            END\r\n            ";
	}
}
