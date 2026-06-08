using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.6.0")]
internal class AppManagementAddAppSiteContextsTableAgain : AppManagementServiceDatabaseAction
{
	private const string sqlstr = "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_AppSiteContexts]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n               CREATE TABLE [dbo].[AM_AppSiteContexts](\r\n                      [CompositePartitionKey] [varbinary](33) NOT NULL,\r\n                      [UserIdentity] [nvarchar](255) NOT NULL,\r\n                      [SiteContexts] [nvarchar](max) NULL,\r\n               CONSTRAINT [AM_AppSiteContexts_CompositePartitionKey_UserIdentity] PRIMARY KEY CLUSTERED \r\n               (\r\n                      [CompositePartitionKey] ASC,\r\n                      [UserIdentity] ASC\r\n               )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]\r\n               ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]\r\n\r\n               ALTER TABLE [dbo].[AM_AppSiteContexts] SET (LOCK_ESCALATION = DISABLE)\r\n            END\r\n            ";

	public override string Description => "Add AppSiteContexts Table";

	public override void Upgrade()
	{
		base.Log.DebugTag(0u, string.Format(CultureInfo.InvariantCulture, "Add AM_AppSiteContexts table"));
		ExecuteDataDefinitionMethod(SqlSession, "\r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[AM_AppSiteContexts]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n               CREATE TABLE [dbo].[AM_AppSiteContexts](\r\n                      [CompositePartitionKey] [varbinary](33) NOT NULL,\r\n                      [UserIdentity] [nvarchar](255) NOT NULL,\r\n                      [SiteContexts] [nvarchar](max) NULL,\r\n               CONSTRAINT [AM_AppSiteContexts_CompositePartitionKey_UserIdentity] PRIMARY KEY CLUSTERED \r\n               (\r\n                      [CompositePartitionKey] ASC,\r\n                      [UserIdentity] ASC\r\n               )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]\r\n               ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]\r\n\r\n               ALTER TABLE [dbo].[AM_AppSiteContexts] SET (LOCK_ESCALATION = DISABLE)\r\n            END\r\n            ");
	}
}
