using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.25.0")]
internal class TenantRecrawlTables : SearchAdminDatabaseAction
{
	public override string Description => "Adds tables for tenant re-crawl support.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(4985244u, string.Format(CultureInfo.InvariantCulture, "Adds tables for tenant re-crawl support '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(" \r\n        IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTenantRefeedState') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n        BEGIN\r\n            CREATE TABLE dbo.MSSTenantRefeedState\r\n            (\r\n                [TenantId] [uniqueidentifier] NOT NULL,\r\n                [Size] [int],\r\n                [TenantType] [TINYINT] NOT NULL DEFAULT 0,\r\n                [LastUpdated] [DATETIME] NOT NULL,\r\n                [FeedState] [TINYINT] NOT NULL,\r\n                [Priority] [SMALLINT] NOT NULL,\r\n                [LastRefeedRequested] [DATETIME],\r\n                [LastRefeedStarted] [DATETIME],\r\n                [LastMarkedAsDone] [DATETIME] NOT NULL,\r\n                CONSTRAINT [PK_MSSTenantRefeedState] PRIMARY KEY CLUSTERED\r\n                (\r\n                    [TenantId]\r\n                )  \r\n            )\r\n        END\r\n\r\n        GO\r\n\r\n        IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTenantRefeedProgress') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n        BEGIN\r\n            CREATE TABLE dbo.MSSTenantRefeedProgress\r\n            (\r\n                [TenantId] [uniqueidentifier] NOT NULL,\r\n                [FeedingProviderId] TINYINT NOT NULL,\r\n                [FeedingAttempts] TINYINT NOT NULL,\r\n                [Size] [INT] NOT NULL,\r\n                [DocumentsSucceeded] [INT] NOT NULL,\r\n                [DocumentsFailed] [INT] NOT NULL,\r\n                [IsDone] BIT NOT NULL,\r\n                [LastUpdated] [DATETIME] NOT NULL,\r\n                CONSTRAINT [PK_MSSTenantRefeedProgress] PRIMARY KEY CLUSTERED\r\n                (\r\n                    [TenantId],\r\n                    [FeedingProviderId]\r\n                )  \r\n            )\r\n        END\r\n\r\n        GO");
	}
}
