using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030C4 RID: 12484
	[TargetSchemaVersion("15.0.13.0")]
	internal class AppManagementAddAppsTable : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B6F RID: 39791
		// (get) Token: 0x0601E3F0 RID: 123888 RVA: 0x00A77E2C File Offset: 0x00A7602C
		public override string Description
		{
			get
			{
				return "Add AM_Apps table.";
			}
		}

		// Token: 0x0601E3F1 RID: 123889 RVA: 0x00A77E33 File Offset: 0x00A76033
		public override void Upgrade()
		{
			base.Log.DebugTag(2458200U, string.Format(CultureInfo.InvariantCulture, "Add AM_Apps table", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_Apps]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_Apps](\r\n                    [CompositePartitionKey] [varbinary](33) NOT NULL,\r\n                    [AppName] [nvarchar](1024) NOT NULL,\r\n                    [AssetId] [nvarchar](14) NOT NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_Apps_CompositePartitionKey]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_Apps] ADD CONSTRAINT AM_Apps_CompositePartitionKey PRIMARY KEY CLUSTERED ([CompositePartitionKey])\r\n            END\r\n            ");
		}

		// Token: 0x040192E3 RID: 103139
		private const string sqlstr = "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_Apps]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[AM_Apps](\r\n                    [CompositePartitionKey] [varbinary](33) NOT NULL,\r\n                    [AppName] [nvarchar](1024) NOT NULL,\r\n                    [AssetId] [nvarchar](14) NOT NULL\r\n                )\r\n            END\r\n\r\n            IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[AM_Apps_CompositePartitionKey]'))\r\n            BEGIN\r\n                ALTER TABLE [dbo].[AM_Apps] ADD CONSTRAINT AM_Apps_CompositePartitionKey PRIMARY KEY CLUSTERED ([CompositePartitionKey])\r\n            END\r\n            ";
	}
}
