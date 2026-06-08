using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class SignalStoreSqlScripts
{
	internal class SignalStoreSqlScript
	{
		internal string Name { get; set; }

		internal string Command { get; set; }
	}

	internal static readonly string VersionPrefix = "_v";

	internal static readonly string TableVersionSignalStoreTimestamps = "1";

	internal static readonly string TableVersionSignalstore = "1";

	internal static readonly string TableVersionSignalstoreExcludedUsers = "1";

	internal static readonly string TableVersionSignalStoreStatistics = "2";

	internal static readonly string TableVersionSignalStoreStatisticsUsers = "2";

	internal static readonly string SprocVersionPopulateStatisticsUsers = "2";

	internal static readonly string SprocVersionPopulateStatistics = "2";

	internal static readonly string SprocVersionGetSignalstoreIncrementalTimestamps = "1";

	internal static readonly string SprocVersionResetSignalstoreIncrementalTimestamps = "1";

	internal static readonly string SprocVersionIncrementSignalstoreIncrementalTimestamps = "1";

	internal static readonly string SprocVersionUpdateSignalstoreIncrementalTimestamps = "1";

	internal static readonly string SprocVersionReadSignals = "5";

	internal static readonly string SprocVersionDeleteExpiredSignals = "4";

	internal static readonly string SprocVersionCountSignals = "4";

	internal static readonly string SprocVersionPurgeSignals = "2";

	internal static readonly string SprocVersionBlockUserFromSignalstore = "1";

	internal static readonly string SprocVersionIsUserBlockedFromSignalstore = "1";

	internal static readonly string SprocVersionUnblockUsersForSignalstore = "1";

	internal static readonly string SprocVersionDetectMisbehavingUsers = "2";

	internal static readonly string SprocVersionReadExcludedUsers = "1";

	internal static readonly string TypeVersionSignals = "1";

	internal static readonly string SprocVersionInternalBatchAppend = "1";

	internal static readonly string SprocVersionBatchAppendSignals = "38";

	internal static readonly string TableNameSignalstoreTimestampsPrefix = "MSSSignalstoreTimestamps";

	internal static readonly string TableNameSignalstorePrefix = "MSSSignalstore";

	internal static readonly string TableNameSignalstoreTenantMovePrefix = "MSSSignalstoreTM";

	internal static readonly string TableNameSignalstoreExcludedUsersPrefix = "MSSSignalstoreExcludedUsers";

	internal static readonly string SignalStoreStatisticsUsersPrefix = "MSSSignalstoreStatisticsUsers";

	internal static readonly string SignalStoreStatisticsPrefix = "MSSSignalstoreStatistics";

	internal static readonly string SignalstoreClusteredIndexPrefix = "IX_InsertionTime";

	internal static readonly string SprocNameGetSignalstoreIncrementalTimestampsPrefix = "proc_MSS_GetSignalstoreIncrementalTimestamps";

	internal static readonly string SprocNameResetSignalstoreIncrementalTimestampsPrefix = "proc_MSS_ResetSignalstoreIncrementalTimestamps";

	internal static readonly string SprocNameIncrementSignalstoreIncrementalTimestampsPrefix = "proc_MSS_IncrementSignalstoreIncrementalTimestamps";

	internal static readonly string SprocNameUpdateSignalstoreIncrementalTimestampsPrefix = "proc_MSS_UpdateSignalstoreIncrementalTimestamps";

	internal static readonly string SprocNameSignalstoreStatisticsPrefix = "proc_MSS_PopulateStatistics";

	internal static readonly string SprocNameSignalstoreStatisticsUsersPrefix = "proc_MSS_PopulateStatisticsUsers";

	internal static readonly string SprocNameReadSignalsPrefix = "proc_MSS_ReadSignals";

	internal static readonly string SprocNameDeleteExpiredSignalsPrefix = "proc_MSS_DeleteExpiredSignals";

	internal static readonly string SprocNameCountSignalsPrefix = "proc_MSS_CountSignals";

	internal static readonly string SprocNamePurgeSignalsPrefix = "proc_MSS_PurgeSignals";

	internal static readonly string SprocNameDetectMisbehavingUsersPrefix = "proc_MSS_DetectMisbehavingUsers";

	internal static readonly string SprocNameReadExcludedUsersPrefix = "proc_MSS_ReadExcludedUsers";

	internal static readonly string TypeNameSignals_tbltypePrefix = "Signals_tbltype";

	internal static readonly string SprocNameBatchAppendSignalsPrefix = "proc_MSS_BatchAppendSignals";

	internal static readonly string SprocNameBlockUserFromSignalstorePrefix = "proc_MSS_BlockUserFromSignalstore";

	internal static readonly string SprocNameIsUserBlockedFromSignalstorePrefix = "proc_MSS_IsUserBlockedFromSignalstore";

	internal static readonly string SprocNameUnblockUsersForSignalstorePrefix = "proc_MSS_UnblockUsersForSignalstore";

	internal static readonly string TimeTablePattern = "[_]v[0-9]%[_][0-9][0-9][0-9][0-9][_][0-9]%";

	internal static readonly string TenantMovePattern = "[_]TenantMove[_]%";

	internal static readonly string TableNameSignalstoreTimestamps = TableNameSignalstoreTimestampsPrefix + VersionPrefix + TableVersionSignalStoreTimestamps;

	internal static readonly string TableNameSignalstorePrefixWVersion = TableNameSignalstorePrefix + VersionPrefix + TableVersionSignalstore;

	internal static readonly string TableNameSignalstoreExcludedUsers = TableNameSignalstoreExcludedUsersPrefix + VersionPrefix + TableVersionSignalstoreExcludedUsers;

	internal static readonly string TableNameSignalStoreStatisticsUsers = SignalStoreStatisticsUsersPrefix + VersionPrefix + TableVersionSignalStoreStatisticsUsers;

	internal static readonly string TableNameSignalStoreStatistics = SignalStoreStatisticsPrefix + VersionPrefix + TableVersionSignalStoreStatistics;

	internal static readonly string SprocNamePopulateStatistics = SprocNameSignalstoreStatisticsPrefix + VersionPrefix + SprocVersionPopulateStatistics;

	internal static readonly string SprocNamePopulateStatisticsUsers = SprocNameSignalstoreStatisticsUsersPrefix + VersionPrefix + SprocVersionPopulateStatisticsUsers;

	internal static readonly string SprocNameGetSignalstoreIncrementalTimestamps = SprocNameGetSignalstoreIncrementalTimestampsPrefix + VersionPrefix + SprocVersionGetSignalstoreIncrementalTimestamps;

	internal static readonly string SprocNameResetSignalstoreIncrementalTimestamps = SprocNameResetSignalstoreIncrementalTimestampsPrefix + VersionPrefix + SprocVersionResetSignalstoreIncrementalTimestamps;

	internal static readonly string SprocNameIncrementSignalstoreIncrementalTimestamps = SprocNameIncrementSignalstoreIncrementalTimestampsPrefix + VersionPrefix + SprocVersionIncrementSignalstoreIncrementalTimestamps;

	internal static readonly string SprocNameUpdateSignalstoreIncrementalTimestamps = SprocNameUpdateSignalstoreIncrementalTimestampsPrefix + VersionPrefix + SprocVersionUpdateSignalstoreIncrementalTimestamps;

	internal static readonly string SprocNameReadSignals = SprocNameReadSignalsPrefix + VersionPrefix + SprocVersionReadSignals;

	internal static readonly string SprocNameDeleteExpiredSignals = SprocNameDeleteExpiredSignalsPrefix + VersionPrefix + SprocVersionDeleteExpiredSignals;

	internal static readonly string SprocNameCountSignals = SprocNameCountSignalsPrefix + VersionPrefix + SprocVersionCountSignals;

	internal static readonly string SprocNamePurgeSignals = SprocNamePurgeSignalsPrefix + VersionPrefix + SprocVersionPurgeSignals;

	internal static readonly string SprocNameDetectMisbehavingUsers = SprocNameDetectMisbehavingUsersPrefix + VersionPrefix + SprocVersionDetectMisbehavingUsers;

	internal static readonly string SprocNameReadExcludedUsers = SprocNameReadExcludedUsersPrefix + VersionPrefix + SprocVersionReadExcludedUsers;

	internal static readonly string TypeNameSignals_tbltype = TypeNameSignals_tbltypePrefix + VersionPrefix + TypeVersionSignals;

	internal static readonly string SprocNameBatchAppendSignals = SprocNameBatchAppendSignalsPrefix + VersionPrefix + SprocVersionBatchAppendSignals;

	internal static readonly string SprocNameBlockUserFromSignalstore = SprocNameBlockUserFromSignalstorePrefix + VersionPrefix + SprocVersionBlockUserFromSignalstore;

	internal static readonly string SprocNameIsUserBlockedFromSignalstore = SprocNameIsUserBlockedFromSignalstorePrefix + VersionPrefix + SprocVersionIsUserBlockedFromSignalstore;

	internal static readonly string SprocNameUnblockUsersForSignalstore = SprocNameUnblockUsersForSignalstorePrefix + VersionPrefix + SprocVersionUnblockUsersForSignalstore;

	internal static readonly string SqlQueryStringGetWeekTables = "\r\n                            SELECT name \r\n                            FROM sys.tables \r\n                            WHERE (name LIKE N'" + TableNameSignalstorePrefix + TimeTablePattern + "');";

	internal static string SignalstoreTimestampsQuery = "SELECT *  FROM [dbo].[" + TableNameSignalstoreTimestamps + "]";

	internal static readonly string RemoveSignalStoreTablesAndSprocs = "\r\n                DECLARE @TableNames TABLE ( name nvarchar(MAX) );\r\n                DECLARE @SprocNames TABLE ( name nvarchar(MAX) );\r\n                DECLARE @TypeNames TABLE ( name nvarchar(MAX) );\r\n\r\n                INSERT INTO @TableNames\r\n                SELECT name\r\n                FROM sys.tables\r\n                WHERE (name LIKE N'" + TableNameSignalstorePrefix + "%')\r\n                OR    (name LIKE N'" + TableNameSignalstoreTenantMovePrefix + "%')\r\n\r\n                INSERT INTO @SprocNames\r\n                SELECT name\r\n                FROM sys.objects\r\n                WHERE (name LIKE N'" + SprocNameGetSignalstoreIncrementalTimestampsPrefix + "%')\r\n                    OR (name LIKE N'" + SprocNameResetSignalstoreIncrementalTimestampsPrefix + "%')\r\n                    OR (name LIKE N'" + SprocNameIncrementSignalstoreIncrementalTimestampsPrefix + "%')\r\n                    OR (name LIKE N'" + SprocNameUpdateSignalstoreIncrementalTimestampsPrefix + "%')\r\n                    OR (name LIKE N'" + SprocNameReadSignalsPrefix + "%') \r\n                    OR (name LIKE N'" + SprocNamePopulateStatistics + "%') \r\n                    OR (name LIKE N'" + SprocNamePopulateStatisticsUsers + "%') \r\n                    OR (name LIKE N'" + SprocNameDeleteExpiredSignalsPrefix + "%')\r\n                    OR (name LIKE N'" + SprocNameCountSignalsPrefix + "%') \r\n                    OR (name LIKE N'" + SprocNamePurgeSignalsPrefix + "%') \r\n                    OR (name LIKE N'" + SprocNameBatchAppendSignalsPrefix + "%')\r\n                    OR (name LIKE N'" + SprocNameBlockUserFromSignalstorePrefix + "%') \r\n                    OR (name LIKE N'" + SprocNameIsUserBlockedFromSignalstorePrefix + "%')\r\n                    OR (name LIKE N'" + SprocNameUnblockUsersForSignalstorePrefix + "%') \r\n                    OR (name LIKE N'" + SprocNameDetectMisbehavingUsers + "%')\r\n                    OR (name LIKE N'" + SprocNameReadExcludedUsersPrefix + "%');\r\n\r\n                INSERT INTO @TypeNames\r\n                SELECT name\r\n                FROM sys.types\r\n                WHERE (name LIKE N'" + TypeNameSignals_tbltypePrefix + "%');\r\n\r\n                DECLARE @name char( 100 )\r\n                /* Drop tables */\r\n                SELECT @name = MIN( name ) FROM @TableNames\r\n                WHILE @name IS NOT null\r\n                BEGIN\r\n                    DECLARE @removeTableSql NVARCHAR(MAX) =\r\n                        'IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N''dbo.' + quotename(@name) + ''') AND OBJECTPROPERTY(id, N''IsUserTable'') = 1) DROP TABLE dbo.' + QUOTENAME(@name)\r\n\t                EXEC sp_executesql @removeTableSql\r\n                    SELECT @name = MIN ( name ) FROM @TableNames WHERE name > @name\r\n                END\r\n\r\n                /* Drop sprocs */\r\n                SELECT @name = MIN( name ) FROM @SprocNames\r\n                WHILE @name IS NOT null\r\n                BEGIN\r\n                    DECLARE @removeSprocSql NVARCHAR(MAX) =\r\n                        'IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N''dbo.' + quotename(@name) + ''') AND type = ''P'') DROP PROCEDURE dbo.' + QUOTENAME(@name) \r\n\t                EXEC sp_executesql @removeSprocSql\r\n                    SELECT @name = MIN ( name ) FROM @SprocNames WHERE name > @name\r\n                END\r\n\r\n                /* Drop types */\r\n                SELECT @name = MIN( name ) FROM @TypeNames\r\n                WHILE @name IS NOT null\r\n                BEGIN\r\n                    DECLARE @removeTypeSql NVARCHAR(MAX) =\r\n                        'IF  EXISTS (SELECT * FROM sys.types WHERE name = N''' + @name + ''') DROP TYPE dbo.' + @name\r\n\t                EXEC sp_executesql @removeTypeSql\r\n                    SELECT @name = MIN ( name ) FROM @TypeNames WHERE name > @name\r\n                END\r\n            ";

	internal static readonly string CreateTableSignalStoreStatistics = "\r\n                IF NOT EXISTS (\r\n                    SELECT * \r\n                    FROM sysobjects \r\n                    WHERE id = object_id(N'dbo.' + N'" + TableNameSignalStoreStatistics + "') \r\n                    AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                    BEGIN\r\n                    CREATE TABLE [dbo].[" + TableNameSignalStoreStatistics + "](\r\n                        [NumberOfUsers] [int] NOT NULL,\r\n                        [Signals] [int] NOT NULL,\r\n                        [EdgeType] [nvarchar] (64) NOT NULL,\r\n                        [TenantId] [uniqueidentifier] NOT NULL                      \r\n                    ) ON [PRIMARY]\r\n                    END";

	internal static readonly string CreateTableSignalStoreStatisticsUsers = "\r\n                IF NOT EXISTS (\r\n                    SELECT * FROM sysobjects \r\n                    WHERE id = object_id(N'dbo.' + N'" + TableNameSignalStoreStatisticsUsers + "') \r\n                    AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                    BEGIN\r\n\t                CREATE TABLE [dbo].[" + TableNameSignalStoreStatisticsUsers + "](\r\n                        [NumberOfUsers] [int] NOT NULL,\r\n                        [TenantId] [uniqueidentifier] NOT NULL                      \r\n                    ) ON [PRIMARY]\r\n                    END";

	internal static readonly string CreateTableSignalStoreExcludedUsers = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + TableNameSignalstoreExcludedUsers + "') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                -- Create the table holding excluded users info --\r\n                CREATE TABLE [dbo].[" + TableNameSignalstoreExcludedUsers + "](\r\n\t\t            [TenantID] [uniqueidentifier] NOT NULL,\r\n\t\t            [FromNodeExternalId] [nvarchar](max) NOT NULL,\r\n\t\t            [Expire] [datetime2](7) NOT NULL,\r\n\t\t            [BlockedCount] [int] NOT NULL,\r\n\t\t            [LastWindowSignalCount] [int] NOT NULL,\r\n\t\t            [LastWindowSignalSize] [bigint] NOT NULL,\r\n\t\t            [PartitionBucket] [smallint] NOT NULL\r\n\t            ) ON [PRIMARY]\r\n                END\r\n                ";

	internal static readonly string CreateTableGraphTimestamps = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + TableNameSignalstoreTimestamps + "') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                -- Create the timestamp table for use when performing incremantal dumps from MSSGraphEdges and MSSGraphNodes --\r\n\t\t\t\tCREATE TABLE [dbo].[" + TableNameSignalstoreTimestamps + "](\r\n\t\t\t\t\t[IncrementalStart] [datetime2](7) NULL,\r\n\t\t\t\t\t[IncrementalStop] [datetime2](7) NOT NULL,\r\n\t\t\t\t) ON [PRIMARY]\r\n                END\r\n                ";

	internal static readonly string CreateTypeSignals_tbltype = "\r\n                IF NOT EXISTS (SELECT * FROM sys.types st JOIN sys.schemas ss ON st.schema_id = ss.schema_id WHERE st.name = N'" + TypeNameSignals_tbltype + "' AND ss.name = N'dbo')\r\n                BEGIN\r\n                CREATE TYPE [dbo].[" + TypeNameSignals_tbltype + "] AS TABLE \r\n                    ([TenantID] [uniqueidentifier] NOT NULL,\r\n\t                [FromNodeExternalId] [nvarchar](max) NOT NULL,\r\n\t                [FromNodeHash] [int] NOT NULL,\r\n\t                [ToNodeExternalId] [nvarchar](max) NOT NULL,\r\n\t                [ToNodeHash] [int] NOT NULL,\r\n\t                [EdgeType] [nvarchar](64) NOT NULL,\r\n\t                [Source] [nvarchar](64) NOT NULL,\r\n\t                [ExternalTime] [datetime2](7) NOT NULL,\r\n\t                [Expires] [datetime2](7) NOT NULL,\r\n\t                [FromNodeProperties] [nvarchar](max) NULL,\r\n\t                [EdgeProperties] [nvarchar](max) NULL,\r\n\t                [ToNodeProperties] [nvarchar](max) NULL,\r\n\t                [PartitionBucket] [smallint] NOT NULL\t\r\n                )\r\n                END\r\n                ";

	internal static readonly string CreateSprocPopulateStatistics = "\r\n                IF NOT EXISTS (SELECT * \r\n                    FROM sysobjects \r\n                    WHERE id = object_id(N'dbo.' + N'" + SprocNamePopulateStatistics + "') \r\n                    AND type = 'P')\r\n                    exec('\r\n                        CREATE PROCEDURE [dbo].[" + SprocNamePopulateStatistics + "]\r\n                        AS\r\n                        BEGIN \r\n                            TRUNCATE table [dbo].[" + TableNameSignalStoreStatistics + "]\r\n                            DECLARE @TableNames TABLE ( name nvarchar(30) ); \r\n                            INSERT INTO @TableNames \r\n                            SELECT name \r\n                            FROM sys.tables \r\n                            WHERE (name LIKE N''" + TableNameSignalstorePrefix + TimeTablePattern + "''); \r\n                            IF EXISTS(SELECT * FROM @TableNames) \r\n                            BEGIN \r\n                                DECLARE @sql nvarchar(MAX) =  \r\n                                ''INSERT INTO [dbo].[" + TableNameSignalStoreStatistics + "](Signals, NumberOfUsers, EdgeType, TenantId) \r\n                                SELECT COUNT(*) as Signals, COUNT(distinct FromNodeExternalId) as NumberOfUsers, EdgeType,TenantId FROM ('' \r\n                                DECLARE @name char(30) \r\n                                SELECT @name = MIN(name) FROM @TableNames \r\n                                WHILE @name IS NOT null \r\n                                BEGIN \r\n                                    DECLARE @indexName nvarchar(MAX) = ''" + SignalstoreClusteredIndexPrefix + "_'' + @name;\r\n                                    SET @sql = @sql +''\r\n                                        SELECT  EdgeType, FromNodeExternalId, TenantId\r\n                                        FROM dbo.'' + quotename(@name) + '' WITH(INDEX('' + @indexName + ''), NOLOCK)\r\n                                        UNION ALL'' \r\n                                    SELECT @name = MIN ( name ) FROM @TableNames WHERE name > @name \r\n                                END \r\n                                SET @sql = LEFT(@sql, LEN(@sql) - 11) + '') AS tmp'' \r\n                                SET @sql = @sql +  '' GROUP BY EdgeType, TenantId''\r\n                                EXEC sp_executesql @sql \r\n                            END \r\n                        END\r\n                    ')";

	internal static readonly string CreateSprocPopulateStatisticsUsers = "\r\n                IF NOT EXISTS (SELECT * \r\n                    FROM sysobjects \r\n                    WHERE id = object_id(N'dbo.' + N'" + SprocNamePopulateStatisticsUsers + "') \r\n                    AND type = 'P')\r\n                    exec('\r\n                        CREATE PROCEDURE [dbo].[" + SprocNamePopulateStatisticsUsers + "]\r\n                        AS\r\n                        BEGIN \r\n                            TRUNCATE table [dbo].[" + TableNameSignalStoreStatisticsUsers + "]\r\n                            DECLARE @TableNames TABLE ( name nvarchar(30) ); \r\n                            INSERT INTO @TableNames \r\n                            SELECT name \r\n                            FROM sys.tables \r\n                             WHERE (name LIKE N''" + TableNameSignalstorePrefix + TimeTablePattern + "''); \r\n                            IF EXISTS(SELECT * FROM @TableNames) \r\n                            BEGIN \r\n                                DECLARE @sql nvarchar(MAX) =  \r\n                                ''INSERT INTO [dbo].[" + TableNameSignalStoreStatisticsUsers + "](NumberOfUsers, TenantId) \r\n                                SELECT COUNT(DISTINCT FromNodeExternalId) AS NumberOfUsers, TenantId FROM ('' \r\n                                DECLARE @name char(30) \r\n                                SELECT @name = MIN(name) FROM @TableNames \r\n                                WHILE @name IS NOT null \r\n                                BEGIN \r\n                                    DECLARE @indexName nvarchar(MAX) = ''" + SignalstoreClusteredIndexPrefix + "_'' + @name; \r\n                                    SET @sql = @sql + '' \r\n                                        SELECT FromNodeExternalId, TenantId  \r\n                                        FROM dbo.'' + quotename(@name) + '' WITH(INDEX('' + @indexName + ''), NOLOCK)\r\n                                        UNION '' \r\n                                    SELECT @name = MIN ( name ) FROM @TableNames WHERE name > @name \r\n                                END \r\n                                SET @sql = LEFT(@sql, LEN(@sql) - 7) + '') AS tmp GROUP BY TenantId'' \r\n                                EXEC sp_executesql @sql \r\n                            END \r\n\r\n                        END\r\n                    ')";

	internal static readonly string CreateSprocBatchAppendSignals = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNameBatchAppendSignals + "') AND type = 'P')\r\n                exec('\r\n                CREATE PROCEDURE [dbo].[" + SprocNameBatchAppendSignals + "]\r\n                                (\r\n                                    @Signals [dbo].[" + TypeNameSignals_tbltype + "] READONLY,\r\n                                    @TableName nvarchar(300),\r\n                                    @CheckIfUserBlocked bit\r\n                                )\t\t\t\t\t\t\t\t\t\t\r\n                                AS\r\n                                BEGIN\r\n                                    \r\n                                    DECLARE @SignalsFiltered [dbo].[" + TypeNameSignals_tbltype + "]\t\t\t\r\n                                    IF @CheckIfUserBlocked = 1\r\n\t\t\t\t\t\t                BEGIN\r\n\t\t\t\t\t\t\t                INSERT INTO @SignalsFiltered SELECT * FROM @Signals AS S\r\n\t\t\t\t\t\t\t                WHERE NOT EXISTS (\r\n\t\t\t\t\t\t\t\t                SELECT E.TenantID, E.FromNodeExternalId \r\n\t\t\t\t\t\t\t\t                FROM [dbo].[" + TableNameSignalstoreExcludedUsers + "] as E\r\n\t\t\t\t\t\t\t\t                WHERE S.TenantID = E.TenantID\r\n\t\t\t\t\t\t\t\t                AND S.FromNodeExternalId = E.FromNodeExternalId\r\n\t\t\t\t\t\t\t\t                AND E.Expire > cast(GETUTCDATE() as datetime2(7))\r\n\t\t\t\t\t\t\t                )\r\n\t\t\t\t\t\t                END\r\n\t\t\t\t\t                ELSE \r\n\t\t\t\t\t\t                BEGIN\r\n\t\t\t\t\t\t\t                INSERT INTO @SignalsFiltered SELECT * FROM @Signals\r\n\t\t\t\t\t\t                END\r\n\r\n                                    DECLARE @DynamicSQL NVARCHAR(MAX) =\r\n\t                                ''INSERT INTO [dbo].[''+@TableName+'']\r\n                                        (\r\n\t\t\t\t\t\t\t                [TenantID]\r\n                                            ,[FromNodeExternalId]\r\n                                            ,[FromNodeHash]\r\n                                            ,[ToNodeExternalId]\r\n                                            ,[ToNodeHash]\r\n                                            ,[EdgeType]\r\n                                            ,[Source]\r\n                                            ,[ExternalTime]\r\n                                            ,[Expires]\r\n                                            ,[FromNodeProperties]\r\n                                            ,[EdgeProperties]\r\n                                            ,[ToNodeProperties]\r\n                                            ,[PartitionBucket]\r\n                                        )\r\n\t                                    SELECT\r\n\t\t\t                                TenantID,\r\n\t\t\t                                FromNodeExternalId,\r\n\t\t\t                                FromNodeHash,\r\n\t\t\t                                ToNodeExternalId,\r\n\t\t\t                                ToNodeHash,\r\n\t\t\t                                EdgeType,\r\n\t\t\t                                Source,\r\n\t\t\t                                ExternalTime,\r\n\t\t\t                                Expires,\r\n\t\t\t                                FromNodeProperties,\r\n\t\t\t                                EdgeProperties,\r\n\t\t\t                                ToNodeProperties,\r\n\t\t\t                                PartitionBucket\r\n\t\t\t                                FROM @Signals''\r\n                                    EXEC sp_executesql @DynamicSQL, N''@Signals [dbo].[" + TypeNameSignals_tbltype + "] READONLY'', @Signals = @SignalsFiltered\r\n                                    return (SELECT COUNT(*) FROM @SignalsFiltered)\r\n                                END\r\n                ')\r\n                ";

	internal static readonly string CreateSprocBlockUserFromSignalstore = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNameBlockUserFromSignalstore + "') AND type = 'P')\r\n                exec('\r\n\r\n                    CREATE PROCEDURE [dbo].[" + SprocNameBlockUserFromSignalstore + "]\r\n                    (\r\n                        @tenantId uniqueidentifier,\r\n                        @fromNodeExternalId nvarchar(max),\r\n                        @lastWindowSignalCount int,\r\n                        @lastWindowSignalSize bigint,\r\n                        @expire  datetime2(7) = NULL,\r\n                        @blockedCount int = NULL,\r\n                        @partitionBucket smallint\r\n                    )\t\t\t\t\t\t\t\t\t\t\r\n\t\t\t\t\tAS\r\n\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\tUPDATE [dbo].[" + TableNameSignalstoreExcludedUsers + "]\r\n\t\t\t\t\t\t\tSET\r\n\t\t\t\t\t\t\t\tExpire = CASE WHEN @expire IS NOT NULL THEN @expire ELSE DATEADD(hour, BlockedCount + 1, getutcdate()) END,\r\n\t\t\t\t\t\t\t\tBlockedCount = CASE WHEN @blockedCount IS NOT NULL THEN @BlockedCount ELSE BlockedCount + 1 END,\r\n\t\t\t\t\t\t\t\tLastWindowSignalCount = @lastWindowSignalCount,\r\n\t\t\t\t\t\t\t\tLastWindowSignalSize = @lastWindowSignalSize,\r\n                                PartitionBucket = @partitionBucket\r\n\t\t\t\t\t\t\tWHERE TenantID=@tenantId AND FromNodeExternalId=@fromNodeExternalId\r\n\r\n\t\t\t\t\t\t\tIF @@ROWCOUNT=0\r\n\t\t\t\t\t\t\t\tINSERT INTO [dbo].[" + TableNameSignalstoreExcludedUsers + "] VALUES\r\n\t\t\t\t\t\t\t\t(\r\n\t\t\t\t\t\t\t\t\t@tenantId,\r\n\t\t\t\t\t\t\t\t\t@fromNodeExternalId,\r\n\t\t\t\t\t\t\t\t\tCASE WHEN @expire IS NOT NULL THEN @expire ELSE DATEADD(hour, 1, getutcdate()) END,\r\n\t\t\t\t\t\t\t\t\tCASE WHEN @blockedCount IS NOT NULL THEN @BlockedCount ELSE 1 END,\r\n\t\t\t\t\t\t\t\t\t@lastWindowSignalCount,\r\n\t\t\t\t\t\t\t\t\t@lastWindowSignalSize,\r\n\t\t\t\t\t\t\t\t\t@partitionBucket\r\n\t\t\t\t\t\t\t\t)\r\n\t\t\t\t\t\t\tEND\r\n                ')\r\n                ";

	internal static readonly string CreateSprocIsUserBlockedFromSignalstore = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNameIsUserBlockedFromSignalstore + "') AND type = 'P')\r\n                exec('\r\n\r\n                    CREATE PROCEDURE [dbo].[" + SprocNameIsUserBlockedFromSignalstore + "]\r\n                                    (\r\n                                        @tenantId uniqueidentifier,\r\n                                        @fromNodeExternalId nvarchar(max)\r\n                                    )\t\t\t\t\t\t\t\t\t\t\r\n\t\t\t\t\tAS\r\n\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\tIF EXISTS (\r\n\t\t\t\t\t\t\t\tSELECT 1 FROM [dbo].[" + TableNameSignalstoreExcludedUsers + "] \r\n\t\t\t\t\t\t\t\tWHERE TenantID = @tenantId AND FromNodeExternalId = @fromNodeExternalId and Expire > cast(GETUTCDATE() as datetime2(7))\r\n\t\t\t\t\t\t\t\t)\r\n\t\t\t\t\t\t\t\treturn 1\r\n\t\t\t\t\t\t\tELSE\r\n\t\t\t\t\t\t\t\treturn 0\r\n\t\t\t\t\t\t\tEND\r\n                    ')\r\n                ";

	internal static readonly string CreateSprocUnblockUsersForSignalstore = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNameUnblockUsersForSignalstore + "') AND type = 'P')\r\n                exec('\r\n\r\n                    CREATE PROCEDURE [dbo].[" + SprocNameUnblockUsersForSignalstore + "]\r\n                    (\r\n                        @tenantId uniqueidentifier = NULL,\r\n                        @fromNodeExternalId nvarchar(max) = NULL,\r\n                        @expire datetime2(7) = NULL\r\n                    )\r\n                    AS\r\n\t                    BEGIN\r\n\t\t                    IF @expire IS NULL SET @expire = ''9999-12-31 23:59:59.9999999''\r\n\r\n                            IF @tenantId IS NULL\r\n                                DELETE [dbo].[" + TableNameSignalstoreExcludedUsers + "]\r\n                                    WHERE Expire <= @expire\r\n                            ELSE IF @fromNodeExternalId IS NULL\r\n                                DELETE [dbo].[" + TableNameSignalstoreExcludedUsers + "]\r\n                                    WHERE Expire <= @expire AND TenantID = @tenantId\r\n                            ELSE\r\n                                DELETE [dbo].[" + TableNameSignalstoreExcludedUsers + "]\r\n\t\t\t                        WHERE Expire <= @expire AND TenantID = @tenantId AND FromNodeExternalId = @fromNodeExternalId \r\n                        END\r\n                    ')\r\n                ";

	internal static readonly string CreateSprocGetSignalstoreIncrementalTimestamps = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNameGetSignalstoreIncrementalTimestamps + "') AND type = 'P')\r\n                exec('\r\n\r\n                CREATE PROCEDURE [dbo].[" + SprocNameGetSignalstoreIncrementalTimestamps + "]\r\n                    AS\r\n                    BEGIN\r\n                        SET NOCOUNT ON\r\n                        SELECT IncrementalStart, IncrementalStop FROM dbo." + TableNameSignalstoreTimestamps + "\r\n                    END\r\n                \r\n                ')\r\n                ";

	internal static readonly string CreateSprocResetSignalstoreIncrementalTimestamps = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNameResetSignalstoreIncrementalTimestamps + "') AND type = 'P')\r\n                exec('\r\n\r\n                CREATE PROCEDURE [dbo].[" + SprocNameResetSignalstoreIncrementalTimestamps + "]\r\n                AS\r\n                BEGIN\r\n                    DELETE FROM dbo." + TableNameSignalstoreTimestamps + "\r\n                END                \r\n\r\n                ')\r\n                ";

	internal static readonly string CreateSprocIncrementSignalstoreIncrementalTimestamps = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNameIncrementSignalstoreIncrementalTimestamps + "') AND type = 'P')\r\n                exec('\r\n\r\n                CREATE PROCEDURE [dbo].[" + SprocNameIncrementSignalstoreIncrementalTimestamps + "]\r\n                AS\r\n                BEGIN\r\n                    SET NOCOUNT ON\r\n                    DECLARE @From datetime2\r\n                    DECLARE @To datetime2\r\n                    SET @From = (SELECT IncrementalStart\r\n                                 FROM dbo." + TableNameSignalstoreTimestamps + ")\r\n                    SET @To = GETUTCDATE()\r\n                    DELETE FROM dbo." + TableNameSignalstoreTimestamps + "\r\n                    INSERT INTO\r\n                        dbo." + TableNameSignalstoreTimestamps + "\r\n                    VALUES\r\n                        (@From, @To)\r\n                END\r\n\r\n                ')\r\n                ";

	internal static readonly string CreateSprocUpdateSignalstoreIncrementalTimestamps = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNameUpdateSignalstoreIncrementalTimestamps + "') AND type = 'P')\r\n                exec('\r\n\r\n                CREATE PROCEDURE [dbo].[" + SprocNameUpdateSignalstoreIncrementalTimestamps + "]\r\n                AS\r\n                BEGIN\r\n                    DECLARE @OldStop datetime2\r\n                    DECLARE @NewStop datetime2\r\n                    SET NOCOUNT ON\r\n                    SET @NewStop = GETUTCDATE()\r\n                    SET @OldStop = (SELECT IncrementalStop\r\n                          FROM dbo." + TableNameSignalstoreTimestamps + ")\r\n                    IF (@OldStop IS NOT NULL)\r\n                        UPDATE\r\n                            dbo." + TableNameSignalstoreTimestamps + "\r\n                        SET\r\n                            IncrementalStart = @OldStop,\r\n                            IncrementalStop = @NewStop\r\n                        WHERE\r\n                            IncrementalStop = @OldStop\r\n                    ELSE\r\n                    BEGIN\r\n                        INSERT INTO \r\n                            dbo." + TableNameSignalstoreTimestamps + "\r\n                        VALUES (\r\n                            NULL,\r\n                            @NewStop\r\n                        )\r\n                    END\r\n                END\r\n                \r\n                ')\r\n                ";

	internal static readonly string CreateSprocReadSignals = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNameReadSignals + "') AND type = 'P')\r\n                exec('\r\n\r\n                CREATE PROCEDURE [dbo].[" + SprocNameReadSignals + "](\r\n                    @Mode smallint,\r\n                    @ForLastSeconds int = null)\r\n                AS\r\n                BEGIN\r\n                    DECLARE @From datetime2 = null\r\n                    DECLARE @To datetime2 = null\r\n\r\n                    IF (@ForLastSeconds IS NULL)\r\n                    BEGIN\r\n                        IF @Mode = 1\r\n                         BEGIN\r\n                            /* Use timestamps table */\r\n                            SELECT @From = IncrementalStart, @To = IncrementalStop\r\n                                FROM dbo." + TableNameSignalstoreTimestamps + "\r\n\t                        IF (@From IS NULL)\r\n    \t                    BEGIN\r\n\t    \t                    SET @From = ''1900-01-01 00:00:0.0000000''\r\n\t                        END\r\n                        END\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        /* Set from and to to display ForLastSeconds */\r\n                        SET @From = DateADD(ss, -@ForLastSeconds, GETUTCDATE())\r\n                        SET @To = null\r\n                    END\r\n\r\n                    /* Retrieve table names */\r\n                    DECLARE @TableNames TABLE ( name nvarchar(100) );\r\n                    INSERT INTO @TableNames\r\n                    SELECT name\r\n                    FROM sys.tables\r\n                    WHERE (name LIKE N''" + TableNameSignalstorePrefix + TimeTablePattern + "'')\r\n                    OR    (name LIKE N''" + TableNameSignalstoreTenantMovePrefix + TimeTablePattern + TenantMovePattern + "'');\r\n\r\n                    /* Iterate over tables */\r\n                    DECLARE @sql nvarchar(MAX) = ''''\r\n                    DECLARE @name char(100)\r\n                    SELECT @name = MIN(name) FROM @TableNames\r\n                    WHILE @name IS NOT null\r\n                    BEGIN\r\n\t\t\t\t\t\tDECLARE @indexName nvarchar(MAX) = ''" + SignalstoreClusteredIndexPrefix + "_'' + @name;\r\n\t\t\t\t\t\tSET @sql = @sql +\r\n                             ''SELECT\r\n                                    CAST([TenantID] as varchar(100)) as TenantID,\r\n                                    FromNodeExternalId,\r\n                                    FromNodeHash,\r\n                                    ToNodeExternalId,\r\n                                    ToNodeHash,\r\n                                    EdgeType,\r\n                                    Source,\r\n                                    InsertionTime,\r\n                                    ExternalTime,\r\n                                    Expires,\r\n                                    FromNodeProperties,\r\n                                    EdgeProperties,\r\n                                    ToNodeProperties\r\n                                FROM dbo.'' + quotename(@name) + ''WITH(INDEX('' + @indexName + ''), NOLOCK)''\r\n\t\t\t\t\t\tIF @From IS NOT NULL\r\n                        BEGIN\r\n\t\t\t\t\t\t\tSET @sql = @sql +\r\n                \t\t\t    ''WHERE\r\n\t\t\t                        InsertionTime >= @From'';\r\n\t\t\t                IF @To IS NOT NULL\r\n\t\t\t\t\t\t\t\tSET @sql = @sql +\r\n\t\t\t\t\t\t\t\t\t'' AND InsertionTime < @To'';\r\n                        END\r\n\t\t\t\t\t\tSELECT @name = MIN ( name ) FROM @TableNames WHERE name > @name\r\n\t\t\t\t\t\tIF @name IS NOT NULL\r\n\t\t\t\t\t\t\tSET @sql = @sql + '' UNION ALL ''\r\n                    END\r\n                    EXEC sp_executesql @sql, N''@From datetime2, @To datetime2'', @From, @To\r\n                END\r\n                ')\r\n                ";

	internal static readonly string CreateSprocDeleteExpiredSignals = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNameDeleteExpiredSignals + "') AND type = 'P')\r\n                exec('\r\n\r\n                CREATE PROCEDURE [dbo].[" + SprocNameDeleteExpiredSignals + "](\r\n                        @From datetime2 = null)\r\n                    AS\r\n                    BEGIN\r\n                        SET NOCOUNT ON\r\n                        IF (@From IS NULL)\r\n                        BEGIN\r\n                            SET @From = GETUTCDATE()\r\n                        END\r\n                        DECLARE @year int = DATEPART(year, @From)\r\n                        DECLARE @week int = DATEPART(dayofyear, @From)/7\r\n\r\n                        /* Retrieve table names */\r\n                        DECLARE @TableNames TABLE ( name nvarchar(100) );\r\n                        INSERT INTO @TableNames\r\n                        SELECT name\r\n                        FROM sys.tables\r\n                        WHERE (name LIKE N''" + TableNameSignalstorePrefix + TimeTablePattern + "'')\r\n                        OR    (name LIKE N''" + TableNameSignalstoreTenantMovePrefix + TimeTablePattern + TenantMovePattern + "'');\r\n                        /* Table of deleted table names */\r\n                        DECLARE @DeletedTableNames TABLE ( DeletedTableName nvarchar(100) );\r\n\r\n                        /* Iterate over tables */\r\n                        DECLARE @name char( 100 )\r\n                        SELECT @name = MIN( name ) FROM @TableNames\r\n                        WHILE @name IS NOT null\r\n                        BEGIN\r\n                            DECLARE @tableName nvarchar(100) = quotename(@name)\r\n\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t/* Find week number and year in tablename */\r\n                            DECLARE @parsedWeek nvarchar(40) = ''''\r\n                            DECLARE @parsedYear nvarchar(40) = ''''\r\n\t\t\t\t\t\t\tDECLARE @WordNo int = 0\r\n\t\t\t\t\t\t\tDECLARE @Pos int = 0\r\n\t\t\t\t\t\t\tDECLARE @Char nvarchar(1)\r\n\t\t\t\t\t\t\tWHILE @Pos <= LEN(@tableName)\r\n\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\tSET @Char = SUBSTRING(@tableName, @Pos, @Pos)\r\n\t\t\t\t\t\t\t\tIF @Char = ''_''\r\n\t\t\t\t\t\t\t\t\tSET @WordNo = @WordNo + 1\r\n\t\t\t\t\t\t\t\tELSE\r\n\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\tIF @WordNo = 3\r\n\t\t\t\t\t\t\t\t\t\tSET @parsedWeek = @parsedWeek + @Char\r\n\t\t\t\t\t\t\t\t\tELSE IF @WordNo = 2\r\n\t\t\t\t\t\t\t\t\t\tSET @parsedYear = @parsedYear + @Char\r\n\t\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\tSET @Pos = @Pos + 1\r\n\t\t\t\t\t\t\tEND\r\n\t\t\t\t\t\t\t\r\n\t\t\t\t\t\t\t/* Delete table if expired */\r\n                            IF CONVERT(int, @parsedYear) < @year OR (CONVERT(int, @parsedYear) <= @year AND CONVERT(int, @parsedWeek) < @week)\r\n                            BEGIN\r\n\t                            DECLARE @removeTableSql NVARCHAR(MAX) =\r\n                                     ''IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N''''dbo.'' + quotename(@name) + '''''') AND OBJECTPROPERTY(id, N''''IsUserTable'''') = 1) DROP TABLE dbo.'' + QUOTENAME(@name)\r\n    \t                        EXEC sp_executesql @removeTableSql, N''@name varchar(100)'', @name\r\n                                INSERT INTO @DeletedTableNames (DeletedTableName) SELECT @name\r\n                            END\r\n                            SELECT @name = MIN ( name ) FROM @TableNames WHERE name > @name\r\n                        END\r\n                        SELECT * FROM @DeletedTableNames\r\n                    END\r\n                ')\r\n                ";

	internal static readonly string CreateSprocCountSignals = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNameCountSignals + "') AND type = 'P')\r\n                exec('\r\n\r\n                CREATE PROCEDURE [dbo].[" + SprocNameCountSignals + "](\r\n                    @TenantId nvarchar(MAX) = null,\r\n                    @FromNodeExternalId nvarchar(MAX) = null,\r\n                    @ToNodeExternalId nvarchar(MAX) = null,\r\n                    @EdgeType nvarchar(MAX) = null,\r\n                    @Source nvarchar(MAX) = null,\r\n                    @InsertionTimeFrom datetime2 = null,\r\n                    @InsertionTimeTo datetime2 = null,\r\n                    @ExternalTimeFrom datetime2 = null,\r\n                    @ExternalTimeTo datetime2 = null,\r\n                    @ExpiresFrom datetime2 = null,\r\n                    @ExpiresTo datetime2 = null)\r\n                AS\r\n                BEGIN\r\n                    /* Build up filter */\r\n                    DECLARE @WhereConditions nvarchar(MAX) = ''''\r\n                    IF (@TenantId IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' TenantId = '''''' + @TenantId + '''''' AND''\r\n                    IF (@FromNodeExternalId IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' FromNodeExternalId = '''''' + @FromNodeExternalId + '''''' AND''\r\n                    IF (@ToNodeExternalId IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' ToNodeExternalId = '''''' + @ToNodeExternalId + '''''' AND''\r\n                    IF (@EdgeType IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' EdgeType = '''''' + @EdgeType + '''''' AND''\r\n                    IF (@Source IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' Source = '''''' + @Source + '''''' AND''\r\n                    IF (@InsertionTimeFrom IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' InsertionTime >= @InsertionTimeFrom AND''\r\n                    IF (@InsertionTimeTo IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' InsertionTime <= @InsertionTimeTo AND''\r\n                    IF (@ExternalTimeFrom IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' ExternalTime >= @ExternalTimeFrom AND''\r\n                    IF (@ExternalTimeTo IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' ExternalTime <= @ExternalTimeTo AND''\r\n                    IF (@ExpiresFrom IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' Expires >= @ExpiresFrom AND''\r\n                    IF (@ExpiresTo IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' Expires <= @ExpiresTo AND''\r\n                    IF (LEN(@WhereConditions) > 3)\r\n                        SET @WhereConditions = LEFT(@WhereConditions, LEN(@WhereConditions) - 4)\r\n\r\n                    /* Retrieve table names */\r\n                    DECLARE @TableNames TABLE ( name nvarchar(100) );\r\n                    INSERT INTO @TableNames\r\n                    SELECT name\r\n                    FROM sys.tables\r\n                    WHERE (name LIKE N''" + TableNameSignalstorePrefix + TimeTablePattern + "'')\r\n                    OR    (name LIKE N''" + TableNameSignalstoreTenantMovePrefix + TimeTablePattern + TenantMovePattern + "'');\r\n\r\n                    /* Iterate over tables */\r\n                    IF EXISTS(SELECT * FROM @TableNames)\r\n                    BEGIN\r\n                        DECLARE @sql nvarchar(MAX) = ''SELECT ''\r\n                        DECLARE @name char(100)\r\n                        SELECT @name = MIN(name) FROM @TableNames\r\n                        WHILE @name IS NOT null\r\n                        BEGIN\r\n                            DECLARE @indexName nvarchar(MAX) = ''" + SignalstoreClusteredIndexPrefix + "_'' + @name;\r\n                                SET @sql = @sql +\r\n                                 ''(SELECT COUNT(*) \r\n                                    FROM dbo.'' + quotename(@name) + '' WITH(INDEX('' + @indexName + ''), NOLOCK)''\r\n                            IF (LEN(@WhereConditions) > 0)\r\n                                SET @sql = @sql + '' WHERE '' + @WhereConditions\r\n                            SET @sql = @sql + '') +''\r\n                            SELECT @name = MIN ( name ) FROM @TableNames WHERE name > @name\r\n                        END\r\n                        SET @sql = LEFT(@sql, LEN(@sql) - 2)\r\n                        EXEC sp_executesql @sql, N''@InsertionTimeFrom datetime2, @InsertionTimeTo datetime2, @ExternalTimeFrom datetime2, @ExternalTimeTo datetime2, @ExpiresFrom datetime2, @ExpiresTo datetime2'', @InsertionTimeFrom, @InsertionTimeTo, @ExternalTimeFrom, @ExternalTimeTo, @ExpiresFrom, @ExpiresTo\r\n                    END\r\n                END\r\n                ')\r\n                ";

	internal static readonly string CreateSprocDetectMisbehavingUsers = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNameDetectMisbehavingUsers + "') AND type = 'P')\r\n                exec('\r\n\r\n                CREATE PROCEDURE [dbo].[" + SprocNameDetectMisbehavingUsers + "](\r\n                    @FromTime datetime2,\r\n                    @ToTime datetime2,\r\n                    @NumberOfSignalsThreshold int)\r\n                AS\r\n                BEGIN\r\n                    /* Retrieve table names */\r\n                    DECLARE @TableNames TABLE ( name nvarchar(100) );\r\n                    INSERT INTO @TableNames\r\n                    SELECT name\r\n                    FROM sys.tables\r\n                    WHERE (name LIKE N''" + TableNameSignalstorePrefix + TimeTablePattern + "'');\r\n\r\n                    IF EXISTS(SELECT * FROM @TableNames)\r\n                    BEGIN\r\n                        DECLARE @Sql nvarchar(max) = ''SELECT FromNodeExternalId, TenantID, SUM(NumberOfSignals) AS TotalNumberOfSignals FROM (''\r\n\r\n                        DECLARE @currentTableName char(100)\r\n                        SELECT @currentTableName = MIN(name) FROM @TableNames\r\n                        WHILE @currentTableName IS NOT null\r\n                        BEGIN\r\n    \t                    DECLARE @indexName nvarchar(MAX) = ''" + SignalstoreClusteredIndexPrefix + "_'' + @currentTableName;\r\n\t                        SET @Sql = @Sql + ''\r\n    \t    \t                SELECT FromNodeExternalId, TenantID, COUNT(*) AS NumberOfSignals\r\n\t    \t                    FROM '' + @currentTableName + ''\r\n\t\t                        WITH(INDEX('' + @indexName + ''), NOLOCK)\r\n\t\t                        WHERE InsertionTime BETWEEN @FromTime AND @ToTime\r\n\t\t                        GROUP BY FromNodeExternalId, TenantID\r\n\t\t                        UNION ALL''\r\n    \t                    SELECT @currentTableName = MIN ( name ) FROM @TableNames WHERE name > @currentTableName\r\n                        END\r\n\r\n                        SET @Sql = LEFT(@Sql, LEN(@Sql) - 11) + '') \r\n                            AS Temp\r\n                            GROUP BY FromNodeExternalId, TenantID\r\n                            HAVING SUM(NumberOfSignals) > @NumberOfSignalsThreshold''\r\n\r\n                        EXEC sp_executesql @Sql, N''@FromTime datetime2, @ToTime datetime2, @NumberOfSignalsThreshold int'', @FromTime, @ToTime, @NumberOfSignalsThreshold\r\n                    END\r\n                END\r\n                ')\r\n                ";

	internal static readonly string CreateSprocReadExcludedUsers = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNameReadExcludedUsers + "') AND type = 'P')\r\n                exec('\r\n\r\n                CREATE PROCEDURE [dbo].[" + SprocNameReadExcludedUsers + "]\r\n                AS\r\n                BEGIN\r\n                    IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N''dbo.'' + N''" + TableNameSignalstoreExcludedUsers + "'') AND OBJECTPROPERTY(id, N''IsUserTable'') = 1)\r\n                    BEGIN\r\n                        SELECT TenantId, FromNodeExternalId, Expire, BlockedCount, LastWindowSignalCount, LastWindowSignalSize, PartitionBucket FROM dbo." + TableNameSignalstoreExcludedUsers + "\r\n                    END\r\n                END\r\n                ')\r\n                ";

	internal static readonly string CreateSprocPurgeSignals = "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + SprocNamePurgeSignals + "') AND type = 'P')\r\n                exec('\r\n\r\n                CREATE PROCEDURE [dbo].[" + SprocNamePurgeSignals + "](\r\n                    @TenantId nvarchar(MAX) = null,\r\n                    @FromNodeExternalId nvarchar(MAX) = null,\r\n                    @ToNodeExternalId nvarchar(MAX) = null,\r\n                    @EdgeType nvarchar(MAX) = null,\r\n                    @Source nvarchar(MAX) = null,\r\n                    @InsertionTimeFrom datetime2 = null,\r\n                    @InsertionTimeTo datetime2 = null,\r\n                    @ExternalTimeFrom datetime2 = null,\r\n                    @ExternalTimeTo datetime2 = null,\r\n                    @ExpiresFrom datetime2 = null,\r\n                    @ExpiresTo datetime2 = null)\r\n                AS\r\n                BEGIN\r\n                    /* Build up filter */\r\n                    DECLARE @WhereConditions nvarchar(MAX) = ''''\r\n                    IF (@TenantId IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' TenantId = '''''' + @TenantId + '''''' AND''\r\n                    IF (@FromNodeExternalId IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' FromNodeExternalId = '''''' + @FromNodeExternalId + '''''' AND''\r\n                    IF (@ToNodeExternalId IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' ToNodeExternalId = '''''' + @ToNodeExternalId + '''''' AND''\r\n                    IF (@EdgeType IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' EdgeType = '''''' + @EdgeType + '''''' AND''\r\n                    IF (@Source IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' Source = '''''' + @Source + '''''' AND''\r\n                    IF (@InsertionTimeFrom IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' InsertionTime >= @InsertionTimeFrom AND''\r\n                    IF (@InsertionTimeTo IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' InsertionTime <= @InsertionTimeTo AND''\r\n                    IF (@ExternalTimeFrom IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' ExternalTime >= @ExternalTimeFrom AND''\r\n                    IF (@ExternalTimeTo IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' ExternalTime <= @ExternalTimeTo AND''\r\n                    IF (@ExpiresFrom IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' Expires >= @ExpiresFrom AND''\r\n                    IF (@ExpiresTo IS NOT NULL)\r\n                        SET @WhereConditions = @WhereConditions + '' Expires <= @ExpiresTo AND''\r\n                    IF (LEN(@WhereConditions) > 3)\r\n                        SET @WhereConditions = LEFT(@WhereConditions, LEN(@WhereConditions) - 4)\r\n\r\n                    /* Retrieve table names */\r\n                    DECLARE @TableNames TABLE ( name nvarchar(100) );\r\n                    INSERT INTO @TableNames\r\n                    SELECT name\r\n                    FROM sys.tables\r\n                    WHERE (name LIKE N''" + TableNameSignalstorePrefix + TimeTablePattern + "'')\r\n                    OR    (name LIKE N''" + TableNameSignalstoreTenantMovePrefix + TimeTablePattern + TenantMovePattern + "'');\r\n\r\n                    /* Iterate over tables */\r\n                    IF EXISTS(SELECT * FROM @TableNames)\r\n                    BEGIN\r\n                        DECLARE @sql nvarchar(MAX) = ''''\r\n                        DECLARE @name char(100)\r\n                        SELECT @name = MIN(name) FROM @TableNames\r\n                        WHILE @name IS NOT null\r\n                        BEGIN\r\n                            SET @sql = @sql +\r\n                                ''DELETE FROM dbo.'' + QUOTENAME(@name)\r\n                            IF (LEN(@WhereConditions) > 0)\r\n                                SET @sql = @sql + '' WHERE '' + @WhereConditions\r\n                             SET @sql = @sql + ''; ''\r\n                            SELECT @name = MIN ( name ) FROM @TableNames WHERE name > @name\r\n                        END\r\n                        EXEC sp_executesql @sql, N''@InsertionTimeFrom datetime2, @InsertionTimeTo datetime2, @ExternalTimeFrom datetime2, @ExternalTimeTo datetime2, @ExpiresFrom datetime2, @ExpiresTo datetime2'', @InsertionTimeFrom, @InsertionTimeTo, @ExternalTimeFrom, @ExternalTimeTo, @ExpiresFrom, @ExpiresTo\r\n                    END\r\n                END\r\n                ')\r\n                ";

	internal static readonly string SqlRoleName = "SPSearchDBAdmin";

	internal static readonly string GetSignalStorePermissions = "\r\n                /* Check that SPSearchDbAdmin has the roles db_datawriter */\r\n                select dp.name as UserName, dp2.name as RoleName, '' as ControlType, 'Datawriter' as Id from sys.database_role_members rm\r\n                JOIN sys.database_principals dp ON rm.member_principal_id = dp.principal_id\r\n                JOIN sys.database_principals dp2 ON rm.role_principal_id = dp2.principal_id\r\n                where dp.name = '" + SqlRoleName + "' and dp2.name = 'db_datawriter'\r\n                UNION ALL\r\n                /* List all users with given rolename */\r\n                select dp.name as UserName, dp2.name as RoleName, '' as ControlType, 'Users' as Id from sys.database_role_members rm\r\n                JOIN sys.database_principals dp ON rm.member_principal_id = dp.principal_id\r\n                JOIN sys.database_principals dp2 ON rm.role_principal_id = dp2.principal_id\r\n                where dp2.name = '" + SqlRoleName + "'\r\n                UNION ALL\r\n                /* Stored procedure check */\r\n                SELECT OBJECT_NAME(major_id) as ObjectName, USER_NAME(grantee_principal_id) as RoleName, permission_name as ControlType, 'Procedure' as Id\r\n                FROM\r\n                    sys.database_permissions p\r\n                WHERE OBJECT_NAME(major_id) = '" + SprocNameBatchAppendSignals + "'\r\n                UNION ALL\r\n                /* User defined table type check */\r\n                SELECT tt.name as ObjectName, USER_NAME(grantee_principal_id) as RoleName, permission_name as ControlType, 'TableType' as Id\r\n                FROM\r\n                    sys.database_permissions p \r\n                JOIN sys.table_types tt ON p.major_id = tt.user_type_id\r\n                WHERE tt.name = '" + TypeNameSignals_tbltype + "'\r\n                ";

	internal static readonly string SetSignalStorePermissions = "\r\n                DECLARE @Sql as NVARCHAR(1000)\r\n                SELECT @sql = '\r\n                                EXEC sp_addrolemember db_datawriter, N''" + SqlRoleName + "''\r\n                                EXEC sp_addrolemember db_datareader, N''" + SqlRoleName + "''\r\n                                GRANT CONTROL ON TYPE::[dbo].[" + TypeNameSignals_tbltype + "] TO [" + SqlRoleName + "]; \r\n                                GRANT CONTROL ON OBJECT::[dbo].[" + SprocNameBatchAppendSignals + "] TO [" + SqlRoleName + "];'\r\n                exec(@sql)\r\n                ";

	internal static List<SignalStoreSqlScript> GetTableAndSprocEnumeration()
	{
		List<SignalStoreSqlScript> list = new List<SignalStoreSqlScript>();
		list.Add(new SignalStoreSqlScript
		{
			Name = TableNameSignalstoreTimestamps,
			Command = CreateTableGraphTimestamps
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = TableNameSignalStoreStatistics,
			Command = CreateTableSignalStoreStatistics
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = TableNameSignalStoreStatisticsUsers,
			Command = CreateTableSignalStoreStatisticsUsers
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = TableNameSignalstoreExcludedUsers,
			Command = CreateTableSignalStoreExcludedUsers
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNamePopulateStatistics,
			Command = CreateSprocPopulateStatistics
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNamePopulateStatisticsUsers,
			Command = CreateSprocPopulateStatisticsUsers
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNameGetSignalstoreIncrementalTimestamps,
			Command = CreateSprocGetSignalstoreIncrementalTimestamps
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNameIncrementSignalstoreIncrementalTimestamps,
			Command = CreateSprocIncrementSignalstoreIncrementalTimestamps
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNameResetSignalstoreIncrementalTimestamps,
			Command = CreateSprocResetSignalstoreIncrementalTimestamps
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNameUpdateSignalstoreIncrementalTimestamps,
			Command = CreateSprocUpdateSignalstoreIncrementalTimestamps
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNameReadSignals,
			Command = CreateSprocReadSignals
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNameDeleteExpiredSignals,
			Command = CreateSprocDeleteExpiredSignals
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNameCountSignals,
			Command = CreateSprocCountSignals
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNameDetectMisbehavingUsers,
			Command = CreateSprocDetectMisbehavingUsers
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNameReadExcludedUsers,
			Command = CreateSprocReadExcludedUsers
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = TypeNameSignals_tbltype,
			Command = CreateTypeSignals_tbltype
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNameBlockUserFromSignalstore,
			Command = CreateSprocBlockUserFromSignalstore
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNameIsUserBlockedFromSignalstore,
			Command = CreateSprocIsUserBlockedFromSignalstore
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNameUnblockUsersForSignalstore,
			Command = CreateSprocUnblockUsersForSignalstore
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNamePurgeSignals,
			Command = CreateSprocPurgeSignals
		});
		list.Add(new SignalStoreSqlScript
		{
			Name = SprocNameBatchAppendSignals,
			Command = CreateSprocBatchAppendSignals
		});
		return list;
	}

	internal static string GetSprocVersionReadSignals()
	{
		return SprocVersionReadSignals;
	}

	internal static string CreateQuerystringExportImportAllSignals(string tableName, string fromDb, string toDb)
	{
		return "\r\n                INSERT INTO [" + toDb + "].[dbo].[" + tableName + "]\r\n                SELECT *  FROM [" + fromDb + "].[dbo].[" + tableName + "]";
	}

	internal static string CreateSignalStoreTable(string tableName)
	{
		return "\r\n                IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'" + tableName + "') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n                BEGIN\r\n                -- Create the SignalStore table --\r\n                CREATE TABLE [dbo].[" + tableName + "](\r\n\t\t\t\t\t[TenantID] [uniqueidentifier] NOT NULL,\r\n\t\t\t\t\t[FromNodeExternalId] [nvarchar] (MAX) NOT NULL,\r\n\t\t\t\t\t[FromNodeHash] [int] NOT NULL,\r\n\t\t\t\t\t[ToNodeExternalId] [nvarchar] (MAX) NOT NULL,\r\n\t\t\t\t\t[ToNodeHash] [int] NOT NULL,\r\n\t\t\t\t\t[EdgeType] [nvarchar] (64) NOT NULL,\r\n\t\t\t\t\t[Source] [nvarchar] (64) NOT NULL,\r\n\t\t\t\t\t[InsertionTime] [datetime2](7) NOT NULL DEFAULT GETUTCDATE(),\r\n\t\t\t\t\t[ExternalTime] [datetime2](7) NOT NULL,\r\n\t\t\t\t\t[Expires] [datetime2](7) NOT NULL,\r\n\t\t\t\t\t[FromNodeProperties] [nvarchar] (MAX),\r\n\t                [EdgeProperties] [nvarchar] (MAX),\r\n\t                [ToNodeProperties] [nvarchar] (MAX),\r\n\t                [PartitionBucket] [smallint] NOT NULL\t                \r\n                ) ON [PRIMARY]\r\n                END                ";
	}

	internal static string CreateClusteredIndexOnSignalStore(string tableName, string clusteredIndexName)
	{
		return "\r\n                IF NOT EXISTS (SELECT Name FROM sysindexes WHERE Name = '" + clusteredIndexName + "')\r\n                BEGIN\r\n                CREATE CLUSTERED INDEX [" + clusteredIndexName + "] ON [dbo].[" + tableName + "]\r\n                (\r\n                    [InsertionTime]\r\n                ) ON [PRIMARY]\r\n                END\r\n                ";
	}
}
