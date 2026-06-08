using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030BB RID: 12475
	[TargetSchemaVersion("15.0.4.0")]
	internal class AppManagementAddAppPrincipals : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B66 RID: 39782
		// (get) Token: 0x0601E3D0 RID: 123856 RVA: 0x00A77AC5 File Offset: 0x00A75CC5
		public override string Description
		{
			get
			{
				return "Add AM_AppPrincipals, AM_AppPrincipalPermissions table and update the size of composite key.";
			}
		}

		// Token: 0x0601E3D1 RID: 123857 RVA: 0x00A77ACC File Offset: 0x00A75CCC
		public override void Upgrade()
		{
			base.Log.DebugTag(2458187U, string.Format(CultureInfo.InvariantCulture, "Add AM_AppPrincipals, AM_AppPrincipalPermissions table and update the size of composite partition key", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[AM_Apps]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                DROP TABLE AM_Apps\r\n            END\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_AppPrincipals]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_AppPrincipals](\r\n                    [CompositePartitionKey] [varbinary](529) NOT NULL,\r\n                    [Title] [nvarchar](255) NOT NULL,\r\n                    [RedirectUrl] [nvarchar](255) NULL,\r\n                    [Flag] [int] NOT NULL\r\n                )\r\n            END\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_AppPrincipalPerms]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_AppPrincipalPerms](\r\n                    [CompositePartitionKey] [varbinary](529) NOT NULL,\r\n                    [ProviderTypeId] [uniqueidentifier] NOT NULL,\r\n                    [Perm] [varbinary](max) NOT NULL,\r\n                    [Version] [int] NOT NULL\r\n                )\r\n            END\r\n            ALTER TABLE [dbo].[DataRange] ALTER COLUMN [RangeStart] [varbinary](529) NULL\r\n            ALTER TABLE [dbo].[DataRange] ALTER COLUMN [RangeEnd] [varbinary](529) NULL\r\n            ALTER TABLE [dbo].[DataRange] ALTER COLUMN [LowerSubRangePoint] [varbinary](529) NULL\r\n            ALTER TABLE [dbo].[DataRange] ALTER COLUMN [UpperSubRangePoint] [varbinary](529) NULL\r\n            ");
		}

		// Token: 0x040192DA RID: 103130
		private const string sqlstr = "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[AM_Apps]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                DROP TABLE AM_Apps\r\n            END\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_AppPrincipals]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_AppPrincipals](\r\n                    [CompositePartitionKey] [varbinary](529) NOT NULL,\r\n                    [Title] [nvarchar](255) NOT NULL,\r\n                    [RedirectUrl] [nvarchar](255) NULL,\r\n                    [Flag] [int] NOT NULL\r\n                )\r\n            END\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_AppPrincipalPerms]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_AppPrincipalPerms](\r\n                    [CompositePartitionKey] [varbinary](529) NOT NULL,\r\n                    [ProviderTypeId] [uniqueidentifier] NOT NULL,\r\n                    [Perm] [varbinary](max) NOT NULL,\r\n                    [Version] [int] NOT NULL\r\n                )\r\n            END\r\n            ALTER TABLE [dbo].[DataRange] ALTER COLUMN [RangeStart] [varbinary](529) NULL\r\n            ALTER TABLE [dbo].[DataRange] ALTER COLUMN [RangeEnd] [varbinary](529) NULL\r\n            ALTER TABLE [dbo].[DataRange] ALTER COLUMN [LowerSubRangePoint] [varbinary](529) NULL\r\n            ALTER TABLE [dbo].[DataRange] ALTER COLUMN [UpperSubRangePoint] [varbinary](529) NULL\r\n            ";
	}
}
