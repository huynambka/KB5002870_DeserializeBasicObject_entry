using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030CE RID: 12494
	[TargetSchemaVersion("15.0.23.0")]
	internal class AppManagementAddAppPrincipalAppInstances : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B79 RID: 39801
		// (get) Token: 0x0601E413 RID: 123923 RVA: 0x00A7823C File Offset: 0x00A7643C
		public override string Description
		{
			get
			{
				return "Add AM_AppPrincipalAppInstances table.";
			}
		}

		// Token: 0x0601E414 RID: 123924 RVA: 0x00A78243 File Offset: 0x00A76443
		public override void Upgrade()
		{
			base.Log.DebugTag(2458241U, string.Format(CultureInfo.InvariantCulture, "Add AM_AppPrincipalAppInstances table", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_AppPrincipalAppInstances]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_AppPrincipalAppInstances](\r\n                    [CompositePartitionKey] [varbinary](529) NOT NULL,\r\n                    [AppInstanceId] [uniqueidentifier] NOT NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_AppPrincipalInstances_CompositePartitionKey_AppInstanceId]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipalAppInstances] ADD CONSTRAINT [AM_AppPrincipalInstances_CompositePartitionKey_AppInstanceId] PRIMARY KEY CLUSTERED ([CompositePartitionKey], [AppInstanceId])\r\n            END\r\n            ");
		}

		// Token: 0x040192F1 RID: 103153
		private const string sqlstr = "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_AppPrincipalAppInstances]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_AppPrincipalAppInstances](\r\n                    [CompositePartitionKey] [varbinary](529) NOT NULL,\r\n                    [AppInstanceId] [uniqueidentifier] NOT NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_AppPrincipalInstances_CompositePartitionKey_AppInstanceId]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_AppPrincipalAppInstances] ADD CONSTRAINT [AM_AppPrincipalInstances_CompositePartitionKey_AppInstanceId] PRIMARY KEY CLUSTERED ([CompositePartitionKey], [AppInstanceId])\r\n            END\r\n            ";
	}
}
