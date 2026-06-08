using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030D8 RID: 12504
	[TargetSchemaVersion("16.0.6.0")]
	internal class AppManagementAddAppSiteContextsTableAgain : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B88 RID: 39816
		// (get) Token: 0x0601E434 RID: 123956 RVA: 0x00A78493 File Offset: 0x00A76693
		public override string Description
		{
			get
			{
				return "Add AppSiteContexts Table";
			}
		}

		// Token: 0x0601E435 RID: 123957 RVA: 0x00A7849A File Offset: 0x00A7669A
		public override void Upgrade()
		{
			base.Log.DebugTag(0U, string.Format(CultureInfo.InvariantCulture, "Add AM_AppSiteContexts table", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_AppSiteContexts]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n               CREATE TABLE [dbo].[AM_AppSiteContexts](\r\n                      [CompositePartitionKey] [varbinary](33) NOT NULL,\r\n                      [UserIdentity] [nvarchar](255) NOT NULL,\r\n                      [SiteContexts] [nvarchar](max) NULL,\r\n               CONSTRAINT [AM_AppSiteContexts_CompositePartitionKey_UserIdentity] PRIMARY KEY CLUSTERED \r\n               (\r\n                      [CompositePartitionKey] ASC,\r\n                      [UserIdentity] ASC\r\n               )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]\r\n               ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]\r\n\r\n               ALTER TABLE [dbo].[AM_AppSiteContexts] SET (LOCK_ESCALATION = DISABLE)\r\n            END\r\n            ");
		}

		// Token: 0x040192F9 RID: 103161
		private const string sqlstr = "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_AppSiteContexts]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n               CREATE TABLE [dbo].[AM_AppSiteContexts](\r\n                      [CompositePartitionKey] [varbinary](33) NOT NULL,\r\n                      [UserIdentity] [nvarchar](255) NOT NULL,\r\n                      [SiteContexts] [nvarchar](max) NULL,\r\n               CONSTRAINT [AM_AppSiteContexts_CompositePartitionKey_UserIdentity] PRIMARY KEY CLUSTERED \r\n               (\r\n                      [CompositePartitionKey] ASC,\r\n                      [UserIdentity] ASC\r\n               )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]\r\n               ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]\r\n\r\n               ALTER TABLE [dbo].[AM_AppSiteContexts] SET (LOCK_ESCALATION = DISABLE)\r\n            END\r\n            ";
	}
}
