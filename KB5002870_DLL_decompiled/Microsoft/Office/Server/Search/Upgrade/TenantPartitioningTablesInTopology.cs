using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.10.0")]
internal class TenantPartitioningTablesInTopology : SearchAdminDatabaseAction
{
	public override string Description => "Adds tables for tenant partitioning in the topology database.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(4468829u, string.Format(CultureInfo.InvariantCulture, "Adds tables for tenant partitioning in the topology database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql("\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTenantMappingData')\r\n\r\n                AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n\r\nCREATE TABLE dbo.MSSTenantMappingData(\r\n\r\n    [TenantId]                  [uniqueidentifier] NOT NULL,\r\n\r\n    [IndexSystem]               [int] NOT NULL,\r\n\r\n    [IndexSystemType]           [int] NOT NULL,\r\n\r\n    [ScratchIndexSystem]        [int] NOT NULL,\r\n\t\r\n\t[IdealStateOverride]        [int] NOT NULL,\r\n\r\n    [MovePriority]              [int] NOT NULL,\r\n\r\n    [State]                     [int] NOT NULL,\r\n\r\n    [TimeStamp]                 [int] NOT NULL,\r\n\t\r\n\t[CrawlStartedTimestamp]     [int] NOT NULL,\r\n\r\n    [Size]                      [int] NOT NULL,\r\n\r\n    [ScratchSize]               [int] NOT NULL,\r\n    \r\n\t[QueryStatistics]           [int] NOT NULL,\r\n  \r\n    [PendingUpdateGroups]       [int] NOT NULL,\r\n\r\n    CONSTRAINT [PK_MSSTenantMappingData] PRIMARY KEY CLUSTERED\r\n\r\n    (\r\n\r\n        [IndexSystemType],\r\n\r\n        [TenantId]\r\n\r\n    )\r\n\r\n)\r\n\r\nGO\r\n\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSIndexSystemData')\r\n\r\n                AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n\r\nCREATE TABLE dbo.MSSIndexSystemData (\r\n\r\n    [Id]                    [uniqueidentifier] NOT NULL,\r\n\r\n    [IndexSystemName]       [nvarchar](256) NOT NULL,\r\n\r\n    [Size]                  [int] NOT NULL,\r\n\r\n    [QueryLoad]             [int] NOT NULL,\r\n\r\n    [SizeCategory]          [int] NOT NULL,\r\n\r\n    [Type]                  [int] NOT NULL,\r\n\r\n    [State]                 [bigint] NOT NULL,\r\n\r\n    [Ordinal]               [int] NOT NULL,\r\n\t\r\n\t[LastCrawlCheckTime]    [int] NOT NULL,\r\n\t\r\n\t[Partitions]            [nvarchar](512) NOT NULL,\r\n\r\n    CONSTRAINT [PK_MSSIndexSystemData] PRIMARY KEY CLUSTERED\r\n\r\n    (\r\n\r\n        [Id]\r\n\r\n    )\r\n\r\n)\r\n\r\nGO\r\n\r\n        ");
	}
}
