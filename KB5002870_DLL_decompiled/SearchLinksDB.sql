-- This file was machine generated on __DATE__ __TIME__
/*
	Copyright (c) Microsoft Corporation.  All rights reserved.
*/
--
--  File: SearchLinksDB.sql
--
--  Defines the SQL schema for the Search
--  Links database.
--
SET QUOTED_IDENTIFIER ON 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSConfiguration') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSConfiguration (
	[Name] [nvarchar] (300) NOT NULL,
	[Value] [sql_variant] NULL,
	[LastModified] [datetime] NOT NULL
) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSConfiguration') AND name = N'IX_MSSConfiguration') CREATE CLUSTERED INDEX IX_MSSConfiguration ON dbo.MSSConfiguration([Name])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSOrdinal') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSOrdinal (
	[n] [int] NOT NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSOrdinal') AND name = N'IX_MSSOrdinal') CREATE CLUSTERED INDEX IX_MSSOrdinal ON dbo.MSSOrdinal([n])
GO
CREATE TABLE dbo.DatabaseInformation(
    [Name] [nvarchar](260) NOT NULL,
    [Value] [nvarchar](max) NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSearchAnalytics') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSearchAnalytics (
    [RowID]      [bigint] IDENTITY(1,1),
    [FromURL]    [nvarchar] (4000),
    [TenantID]   [uniqueidentifier] NOT NULL,
    [Pid]        [smallint] NOT NULL,
    [ID]         [bigint] NOT NULL,
    [Payload]    [varbinary] (MAX) ,
    [Timestamp]  [datetime2] (7) NOT NULL,
    [DeleteFlag] [bit] NOT NULL,
    [PartitionBucket] [smallint] NOT NULL,
    [IndexedChecksum] [int] NULL,
    [UrlTenantIdHash] [bigint] NULL
) ON [PRIMARY]
GO
-- NOTE: Any changes to these indexes must also be mirrored in the refactoring SPROCs
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSearchAnalytics') AND name = N'IX_MSSSearchAnalytics') CREATE UNIQUE CLUSTERED INDEX IX_MSSSearchAnalytics ON dbo.MSSSearchAnalytics
    (
        [RowID]
    ) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSearchAnalytics') AND name = N'IX_MSSSearchAnalytics_ID') CREATE  INDEX IX_MSSSearchAnalytics_ID ON dbo.MSSSearchAnalytics
    (
        [ID]
    ) INCLUDE ([Pid]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSearchAnalytics') AND name = N'IX_MSSSearchAnalytics_Timestamp') CREATE  INDEX IX_MSSSearchAnalytics_Timestamp ON dbo.MSSSearchAnalytics
    (
        [Timestamp]
    ) INCLUDE ([DeleteFlag]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSearchAnalytics') AND name = N'IX_MSSSearchAnalytics_PartitionBucket') CREATE  INDEX IX_MSSSearchAnalytics_PartitionBucket ON dbo.MSSSearchAnalytics
    (
        [PartitionBucket]
    ) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSearchAnalytics') AND name = N'IX_MSSSearchAnalytics_UrlTenantIdHash') CREATE  INDEX IX_MSSSearchAnalytics_UrlTenantIdHash ON dbo.MSSSearchAnalytics
    (
        [UrlTenantIdHash]
    ) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSearchAnalyticsTimestamps') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSearchAnalyticsTimestamps (
    [IncrementalStart] [datetime2] (7) NULL,
    [IncrementalStop]  [datetime2] (7) NOT NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSearchAlertsDocumentInfo') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSearchAlertsDocumentInfo (
    [ID]                [bigint] NOT NULL,
    [ContentSignature]  [binary] (32)  NOT NULL,
    [SchemaSignature]   [binary] (32)  NOT NULL,
    [PartitionBucket]   [smallint] NOT NULL,
    [Discovered]        [datetime2] (2) NOT NULL,
    [Modified]          [datetime2] (2) NOT NULL,
    [SchemaChanged]     [datetime2] (2) NOT NULL
) ON [PRIMARY]
GO
-- NOTE: Any changes to this index must also be mirrored in the refactoring SPROCs
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSearchAlertsDocumentInfo') AND name = N'IX_MSSSearchAlertsDocumentInfo_ID') CREATE CLUSTERED INDEX IX_MSSSearchAlertsDocumentInfo_ID ON dbo.MSSSearchAlertsDocumentInfo
    (
        [ID]
    ) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogPageImpressionQuery (
    [pageImpressionId] [bigint] NOT NULL, 
    [queryHash] [int] NOT NULL,
    [partitionBucket] AS [queryHash] % 4096,
    [queryString] [nvarchar] (max) NOT NULL,
    [basePageImpressionId] [bigint] NULL, 
    [searchTime] [datetime] NOT NULL,
    [siteGuid] [uniqueidentifier] NULL,
    [webGuid] [uniqueidentifier] NULL,
    [advancedSearch] [bit] NULL,
    [didYouMean] [nvarchar] (256) NULL,
    [continued] [bit] NULL,
    [lcid] [int] NULL,
    [sessionId] [uniqueidentifier] NULL,
    [userName] [nvarchar] (256) NULL,
    [tenantId] [uniqueidentifier] NULL,
    [clientType] [int] NULL,
    [originalSourceId] [uniqueidentifier] NULL,
    [refiners] [nvarchar] (256) NULL,
    [suggestedQuery] [bit] NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND name = N'IX_MSSQLogPageImpressionQuery_pageImpressionId') CREATE UNIQUE CLUSTERED INDEX IX_MSSQLogPageImpressionQuery_pageImpressionId ON dbo.MSSQLogPageImpressionQuery([pageImpressionId]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND name = N'IX_MSSQLogPageImpressionQuery_searchTime') CREATE NONCLUSTERED INDEX IX_MSSQLogPageImpressionQuery_searchTime ON dbo.MSSQLogPageImpressionQuery([searchTime]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND name = N'IX_MSSQLogPageImpressionQuery_partitionBucket') CREATE NONCLUSTERED INDEX IX_MSSQLogPageImpressionQuery_partitionBucket ON dbo.MSSQLogPageImpressionQuery([partitionBucket]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND name = N'IX_Query_Hash') CREATE NONCLUSTERED INDEX IX_Query_Hash ON dbo.MSSQLogPageImpressionQuery([queryHash], [siteGuid], [webGuid], [tenantId], [originalSourceId])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionResult') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogPageImpressionResult (
    [pageImpressionId] [bigint] NOT NULL, [partitionBucket] [smallint] NOT NULL, [blockType] [tinyint] NOT NULL, [resultPosition] [int] NOT NULL, [score] [float] NULL, [resultTypes] [varbinary](max) NULL, [resultDocId] [int] NULL, [docPartitionBucketId] [smallint] NULL, [subResultIndex] [tinyint] NOT NULL DEFAULT(0)
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionResult') AND name = N'IX_MSSQLogPageImpressionResult_pageImpressionId') CREATE CLUSTERED INDEX IX_MSSQLogPageImpressionResult_pageImpressionId ON dbo.MSSQLogPageImpressionResult([pageImpressionId], [resultDocId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogResultDocs (
    [resultDocId] [int] NOT NULL,
    [url] [nvarchar] (4000) NULL, [urlHash] [int] NULL, [partitionBucket] AS [urlHash] % 4096, [title] [nvarchar](1500) NULL, [titleHash] [int] NULL, [lastReference] [datetime] NULL, [tenantId] [uniqueidentifier] NULL,
    [lastTitleUpdate] [datetime] NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_resultDocId') CREATE UNIQUE CLUSTERED INDEX IX_MSSQLogResultDocs_resultDocId ON dbo.MSSQLogResultDocs([resultDocId]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_urlHash') CREATE NONCLUSTERED INDEX IX_MSSQLogResultDocs_urlHash ON dbo.MSSQLogResultDocs([urlHash]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_lastReference') CREATE NONCLUSTERED INDEX IX_MSSQLogResultDocs_lastReference ON dbo.MSSQLogResultDocs([lastReference]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionResultUnprocessed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogPageImpressionResultUnprocessed (
    [tmpSearchResultId] [uniqueidentifier] NOT NULL, [pageImpressionId] [bigint] NOT NULL, [partitionBucket] [smallint] NOT NULL, [blockType] [tinyint] NOT NULL, [resultPosition] [int] NOT NULL, [subResultIndex] [tinyint] NOT NULL DEFAULT(0)
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionResultUnprocessed') AND name = N'IX_MSSQLogPageImpressionResultUnprocessed_pageImpressionId') CREATE CLUSTERED INDEX IX_MSSQLogPageImpressionResultUnprocessed_pageImpressionId ON dbo.MSSQLogPageImpressionResultUnprocessed([pageImpressionId]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionResultTemp') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogPageImpressionResultTemp (
    [tmpSearchResultId] [uniqueidentifier] NOT NULL, [pageImpressionId] [bigint] NOT NULL, [partitionBucket] [smallint] NOT NULL, [blockType] [tinyint] NOT NULL, [resultPosition] [int] NOT NULL, [subResultIndex] [tinyint] NOT NULL DEFAULT(0),
    resultDocId [int] NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionResultTemp') AND name = N'IX_MSSQLogPageImpressionResultTemp_tmpSearchResultId') CREATE CLUSTERED INDEX IX_MSSQLogPageImpressionResultTemp_tmpSearchResultId ON dbo.MSSQLogPageImpressionResultTemp([tmpSearchResultId]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionResultTemp') AND name = N'IX_MSSQLogPageImpressionResultTemp_pageImpressionId') CREATE NONCLUSTERED INDEX IX_MSSQLogPageImpressionResultTemp_pageImpressionId ON dbo.MSSQLogPageImpressionResultTemp([pageImpressionId]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocsUnprocessed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogResultDocsUnprocessed (
    [tmpSearchResultId] [uniqueidentifier] NOT NULL,
    [queryPartitionBucket] [smallint] NOT NULL, 
    [url] [nvarchar] (4000) NULL, [urlHash] [int] NULL, [partitionBucket] AS [urlHash] % 4096, [title] [nvarchar](1500) NULL, [titleHash] [int] NULL, [lastReference] [datetime] NULL, [tenantId] [uniqueidentifier] NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocsUnprocessed') AND name = N'IX_MSSQLogResultDocsUnprocessed_queryPartitionBucket') CREATE CLUSTERED INDEX IX_MSSQLogResultDocsUnprocessed_queryPartitionBucket ON dbo.MSSQLogResultDocsUnprocessed([queryPartitionBucket]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocsTemp') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogResultDocsTemp (
    [resultDocId] [int] NULL,
    [tmpSearchResultId] [uniqueidentifier] NOT NULL,
    [queryPartitionBucket] [smallint] NOT NULL, 
    [url] [nvarchar] (4000) NULL, [urlHash] [int] NULL, [partitionBucket] AS [urlHash] % 4096, [title] [nvarchar](1500) NULL, [titleHash] [int] NULL, [lastReference] [datetime] NULL, [tenantId] [uniqueidentifier] NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocsTemp') AND name = N'IX_MSSQLogResultDocsTemp_queryPartitionBucket') CREATE CLUSTERED INDEX IX_MSSQLogResultDocsTemp_queryPartitionBucket ON dbo.MSSQLogResultDocsTemp([queryPartitionBucket]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocsTemp') AND name = N'IX_MSSQLogResultDocsTemp_urlHash') CREATE NONCLUSTERED INDEX IX_MSSQLogResultDocsTemp_urlHash ON dbo.MSSQLogResultDocsTemp([urlHash]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogResultNewDocsTemp') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogResultNewDocsTemp (
    [internalId] [int] IDENTITY(0, 1),
    [resultDocId] [int],
    [url] [nvarchar] (4000),
    [urlHash] [int],
    [tenantId] [uniqueidentifier] NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultNewDocsTemp') AND name = N'IX_MSSQLogResultNewDocsTemp_internalId') CREATE UNIQUE CLUSTERED INDEX IX_MSSQLogResultNewDocsTemp_internalId ON dbo.MSSQLogResultNewDocsTemp([internalId]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionBlock') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogPageImpressionBlock (
    [pageImpressionId] [bigint] NOT NULL, 
    [partitionBucket] [smallint] NOT NULL,
    [blockSet] [tinyint] NOT NULL,
    [blockType] [tinyint] NOT NULL,
    [blockPosition] [int] NOT NULL,
    [totalResultsCount] [bigint] NULL,
    [resultsOrder] [tinyint] NULL,
    [queryConditionRuleType] [smallint] NULL,
    [externalNovelOrDupe] [tinyint] NULL,
    [blockId] [uniqueidentifier] NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionBlock') AND name = N'IX_MSSQLogPageImpressionBlock_pageImpressionId') CREATE CLUSTERED INDEX IX_MSSQLogPageImpressionBlock_pageImpressionId ON dbo.MSSQLogPageImpressionBlock([pageImpressionId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQueryRule') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogPageImpressionQueryRule (
    [pageImpressionId] [bigint] NOT NULL, 
    [partitionBucket] [smallint] NOT NULL,
    [queryRuleId] [uniqueidentifier] NOT NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQueryRule') AND name = N'IX_MSSQLogPageImpressionQueryRule_pageImpressionId') CREATE CLUSTERED INDEX IX_MSSQLogPageImpressionQueryRule_pageImpressionId ON dbo.MSSQLogPageImpressionQueryRule([pageImpressionId]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogPageClick') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogPageClick (
    [pageImpressionId] [bigint] NOT NULL, 
    [partitionBucket] [smallint] NOT NULL,
    [blockType] [tinyint] NULL,
    [resultPosition] [int] NULL,
    [clickType] [tinyint] NULL,
    [clickTime] [datetime] NOT NULL,
    [subResultIndex] [tinyint] NOT NULL DEFAULT(0)
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageClick') AND name = N'IX_MSSQLogPageClick_pageImpressionId') CREATE CLUSTERED INDEX IX_MSSQLogPageClick_pageImpressionId ON dbo.MSSQLogPageClick([pageImpressionId],[blockType]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageClick') AND name = N'IX_MSSQLogPageImpressionQuery_clickTime') CREATE NONCLUSTERED INDEX IX_MSSQLogPageImpressionQuery_clickTime ON dbo.MSSQLogPageClick([clickTime]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogO14PageClick') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogO14PageClick (
    [queryString] [nvarchar] (max) NOT NULL,
    [queryHash] [int] NOT NULL,
    [partitionBucket] AS [queryHash] % 4096,
    [resultPosition] [int] NULL,
    [searchTime] [datetime] NOT NULL,
    [clickTime] [datetime] NOT NULL,
    [clickType] [tinyint] NULL,
    [tenantId] [uniqueidentifier] NULL,
    [siteGuid] [uniqueidentifier] NULL,
    [userName] [nvarchar] (256) NULL,
    [sourceId] [uniqueidentifier] NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogO14PageClick') AND name = N'IX_MSSQLogO14PageClick_searchTime') CREATE CLUSTERED INDEX IX_MSSQLogO14PageClick_searchTime ON dbo.MSSQLogO14PageClick([searchTime]) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetConfigurationProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetConfigurationProperty
GO
CREATE PROCEDURE dbo.proc_MSS_GetConfigurationProperty
(
    @Name nvarchar(300),
    @Value sql_variant OUTPUT 
)
AS
 SELECT @Value = Value
 FROM   dbo.MSSConfiguration WITH(NOLOCK)
 WHERE  Name = @Name
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetConfigurationProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetConfigurationProperty
GO
CREATE PROCEDURE dbo.proc_MSS_SetConfigurationProperty
(
    @Name nvarchar(300),
    @Value sql_variant  
)
AS
BEGIN TRANSACTION
    DELETE 
        dbo.MSSConfiguration
    WHERE
        Name = @Name
    INSERT INTO
        dbo.MSSConfiguration ( Name, Value, LastModified )
    VALUES
        ( @Name, @Value, GETUTCDATE() )
COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetConfigurationPropertyEx' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetConfigurationPropertyEx
GO
CREATE PROCEDURE dbo.proc_MSS_SetConfigurationPropertyEx
(
    @Name nvarchar(300),
    @Value sql_variant ,
    @AlwaysRecreateRecord int
)
AS
    IF @AlwaysRecreateRecord = 1
    BEGIN
        EXEC proc_MSS_SetConfigurationProperty @Name, @Value
    END
    ELSE
    BEGIN
        UPDATE dbo.MSSConfiguration set Value = @Value, LastModified=GETUTCDATE() WHERE Name LIKE @Name
    END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddConfigurationProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddConfigurationProperty
GO
CREATE PROCEDURE dbo.proc_MSS_AddConfigurationProperty
(
    @Name nvarchar(300),
    @Value sql_variant
)
AS
 DECLARE @Rows int
 SELECT
     @Rows = COUNT(*)
 FROM
     dbo.MSSConfiguration
 WHERE
     Name = @Name AND Value = @Value
 IF @Rows = 1
     RETURN
 INSERT INTO
     dbo.MSSConfiguration ( Name, Value, LastModified )
 VALUES
     ( @Name, @Value, GETUTCDATE() )
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteConfigurationProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteConfigurationProperty
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteConfigurationProperty
(
    @Name nvarchar(300)
)
AS
BEGIN TRANSACTION
IF NOT EXISTS (SELECT * FROM dbo.MSSConfiguration Where Name = @Name)
BEGIN
    COMMIT TRANSACTION
    return 0
END
DELETE 
    dbo.MSSConfiguration
WHERE
    Name = @Name
COMMIT TRANSACTION
return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteConfigurationProperties' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteConfigurationProperties
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteConfigurationProperties
(
    @Pattern nvarchar(300),
    @PropertiesToKeep nvarchar(1024)
)
AS
BEGIN TRANSACTION
DELETE 
    dbo.MSSConfiguration
WHERE
    Name LIKE @Pattern AND
    (PATINDEX(N'%,' + Name + N',%', @PropertiesToKeep) = 0
     OR @PropertiesToKeep IS NULL)
COMMIT TRANSACTION
return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetConfigurationProperties' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetConfigurationProperties
GO
CREATE PROCEDURE dbo.proc_MSS_GetConfigurationProperties
(
    @Pattern nvarchar(300)
)
AS
SELECT * FROM dbo.MSSConfiguration
    WHERE Name LIKE @Pattern
        ORDER BY Name
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetConfigurationPropertyList' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetConfigurationPropertyList
GO
CREATE PROCEDURE dbo.proc_MSS_GetConfigurationPropertyList
(
    @Name nvarchar(300)
)
AS
SELECT Value FROM dbo.MSSConfiguration
    WHERE Name = @Name
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddTopologyEvent' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddTopologyEvent
GO
CREATE PROCEDURE dbo.proc_MSS_AddTopologyEvent
(
    @Event nvarchar(64),
    @Message nvarchar(260)
)
AS
    INSERT INTO MSSTopologyLog(Time, Event, StringValue) VALUES(GETUTCDATE(), @Event, @Message)
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetDatabaseSchemaVersion' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetDatabaseSchemaVersion
GO
CREATE PROCEDURE dbo.proc_MSS_GetDatabaseSchemaVersion
    @VersionId nvarchar(64),
    @Version nvarchar(64) OUTPUT
AS
    SELECT @Version = Version FROM dbo.Versions where VersionId = @VersionId
    if (@@error <> 0)
        RETURN 1
     RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_Reset_LinksDB' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_Reset_LinksDB
GO
CREATE PROCEDURE dbo.proc_MSS_Reset_LinksDB
WITH RECOMPILE
AS
begin
    SET NOCOUNT ON
    truncate table dbo.MSSSearchAnalytics
    truncate table dbo.MSSSearchAnalyticsTimestamps
    truncate table dbo.MSSSearchAlertsDocumentInfo
end
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteSearchAnalyticsDocument' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteSearchAnalyticsDocument
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteSearchAnalyticsDocument(
    @ID bigint)
AS
BEGIN
    DECLARE @retries int
    SET NOCOUNT ON
    SET @retries = 4
    WHILE (@retries > 0)
    BEGIN
        BEGIN TRY
            BEGIN
                IF EXISTS(SELECT 1 FROM
                            dbo.MSSSearchAnalytics
                          WHERE
                            ID = @ID
                          )
                    BEGIN
                        DECLARE @Now datetime2
                        SET @Now = GETUTCDATE()
                        UPDATE
                            dbo.MSSSearchAnalytics
                        SET
                            DeleteFlag = '1',
                            Timestamp = @Now
                        WHERE
                            ID = @ID
                    END
                DELETE FROM dbo.MSSSearchAlertsDocumentInfo WHERE ID = @ID
                SET @retries = 0
            END
        END TRY
        BEGIN CATCH 
            IF (ERROR_NUMBER() = 1205 AND @retries > 1) 
                SET @retries = @retries - 1
            ELSE
                BEGIN
                    DECLARE @errmsg nvarchar(4000)
                    DECLARE @errsev int
                    DECLARE @errstate int
                    SELECT @errmsg = ERROR_MESSAGE()
                    SELECT @errsev = ERROR_SEVERITY()
                    SELECT @errstate = ERROR_STATE()
                    RAISERROR (@errmsg, @errsev, @errstate)
                    SET @retries = 0 ;
                END
        END CATCH
    END
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpsertSearchAnalyticsDocument' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpsertSearchAnalyticsDocument
GO
CREATE PROCEDURE dbo.proc_MSS_UpsertSearchAnalyticsDocument(
    @FromURL nvarchar(4000),
    @TenantID uniqueidentifier,
    @Pid smallint,
    @ID bigint,
    @Payload varbinary(MAX),
    @PartitionBucket smallint)
AS
BEGIN
    DECLARE @Now datetime2
    DECLARE @retries int
    SET NOCOUNT ON
    SET @Now = GETUTCDATE()
    SET @retries = 4
    WHILE (@retries > 0)
    BEGIN
        BEGIN TRY
            BEGIN
                IF EXISTS(SELECT 1 FROM
                     dbo.MSSSearchAnalytics
                WHERE
                    ID = @ID
                    )
                    BEGIN
                        UPDATE
                            dbo.MSSSearchAnalytics
                        SET
                            FromURL = @FromURL,
                            TenantID = @TenantID,
                            Payload = @Payload,
                            Timestamp = @Now,
                            Pid = @Pid,
                            DeleteFlag = 0
                        WHERE
                            ID = @ID
                    END
                ELSE
                    BEGIN
                        INSERT INTO 
                            dbo.MSSSearchAnalytics
                        VALUES (
                            @FromURL,
                            @TenantID,
                            @Pid,
                            @ID,
                            @Payload,
                            @Now,
                            '0',
                            @PartitionBucket,
                            NULL,
                            CAST(HASHBYTES('SHA1', @FromURL + CAST(@TenantID AS NVARCHAR(36))) AS BIGINT)
                        )
                    END
                SET @retries = 0
            END
        END TRY
        BEGIN CATCH 
            IF (ERROR_NUMBER() = 1205 AND @retries > 1) 
                SET @retries = @retries - 1
            ELSE
                BEGIN
                    DECLARE @errmsg nvarchar(4000)
                    DECLARE @errsev int
                    DECLARE @errstate int
                    SELECT @errmsg = ERROR_MESSAGE()
                    SELECT @errsev = ERROR_SEVERITY()
                    SELECT @errstate = ERROR_STATE()
                    RAISERROR (@errmsg, @errsev, @errstate)
                    SET @retries = 0 ;
                END
        END CATCH
    END
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSIndexedChecksumsTableType') CREATE TYPE dbo.MSSIndexedChecksumsTableType AS TABLE
(
	Id [bigint] NOT NULL,
	IndexedChecksum [int] NOT NULL
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateSearchAnalyticsChecksums' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateSearchAnalyticsChecksums
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateSearchAnalyticsChecksums(
    @IndexedChecksums dbo.MSSIndexedChecksumsTableType READONLY)
AS
BEGIN
    SET NOCOUNT ON
    UPDATE
        dbo.MSSSearchAnalytics
    SET IndexedChecksum = c.IndexedChecksum
    FROM MSSSearchAnalytics a
    INNER JOIN @IndexedChecksums c ON a.ID = c.Id
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ReadSearchAnalyticsDocuments' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ReadSearchAnalyticsDocuments
GO
CREATE PROCEDURE dbo.proc_MSS_ReadSearchAnalyticsDocuments(
    @Mode smallint,
    @RowIdMin bigint,
    @RowIdMax bigint)
AS
BEGIN
    SET NOCOUNT ON
    DECLARE @From datetime2
    DECLARE @To datetime2
    SET DEADLOCK_PRIORITY HIGH
    SELECT @From = IncrementalStart, @To = IncrementalStop
        FROM dbo.MSSSearchAnalyticsTimestamps
    IF (@To IS NULL)
        BEGIN
            SET @To = GETUTCDATE()
        END
    IF (@Mode != 2)
        BEGIN
            SET @From = NULL
            SET @To = NULL
        END
    IF (@From IS NULL)
    BEGIN
        IF (@RowIdMin = -1)
        BEGIN
            SELECT
                FromURL,
                ID,
                Payload,
                Pid,
                TenantID,
                DeleteFlag,
                IndexedChecksum,
                Timestamp
            FROM
                dbo.MSSSearchAnalytics
            WITH(INDEX(IX_MSSSearchAnalytics))
            ORDER BY RowID ASC
        END
        ELSE
        BEGIN
            SELECT
                FromURL,
                ID,
                Payload,
                Pid,
                TenantID,
                DeleteFlag,
                IndexedChecksum,
                Timestamp
            FROM
                dbo.MSSSearchAnalytics
            WITH(INDEX(IX_MSSSearchAnalytics))
            WHERE
                RowID BETWEEN @RowIdMin AND @RowIdMax
            ORDER BY RowID ASC
        END
    END
    ELSE
    BEGIN
        SELECT
            FromURL,
            ID,
            Payload,
            Pid,
            TenantID,
            DeleteFlag,
            IndexedChecksum,
            Timestamp
        FROM
            dbo.MSSSearchAnalytics
        WITH(INDEX(IX_MSSSearchAnalytics_Timestamp))
        WHERE
            Timestamp >= @From AND
            Timestamp <  @To
        ORDER BY Timestamp ASC
    END
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_PurgeDeletedSearchAnalyticsDocuments' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_PurgeDeletedSearchAnalyticsDocuments
GO
CREATE PROCEDURE dbo.proc_MSS_PurgeDeletedSearchAnalyticsDocuments
AS
BEGIN
    SELECT 1
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateIncrementalTimestamps' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateIncrementalTimestamps
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateIncrementalTimestamps
AS
BEGIN
    DECLARE @OldStop datetime2
    DECLARE @NewStop datetime2
    SET NOCOUNT ON
    SET @NewStop = GETUTCDATE()
    SET @OldStop = (SELECT IncrementalStop
          FROM dbo.MSSSearchAnalyticsTimestamps)
    IF (@OldStop IS NOT NULL)
        UPDATE
            dbo.MSSSearchAnalyticsTimestamps
        SET
            IncrementalStart = @OldStop,
            IncrementalStop = @NewStop
        WHERE
            IncrementalStop = @OldStop
    ELSE
    BEGIN
        INSERT INTO 
            dbo.MSSSearchAnalyticsTimestamps
        VALUES (
            NULL,
            @NewStop
        )
    END
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ResetIncrementalTimestamps' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ResetIncrementalTimestamps
GO
CREATE PROCEDURE dbo.proc_MSS_ResetIncrementalTimestamps
AS
BEGIN
    DELETE FROM dbo.MSSSearchAnalyticsTimestamps
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_IncrementIncrementalTimestamps' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_IncrementIncrementalTimestamps
GO
CREATE PROCEDURE dbo.proc_MSS_IncrementIncrementalTimestamps
AS
BEGIN
    SET NOCOUNT ON
    DECLARE @From datetime2
    DECLARE @To datetime2
    SET @From = (SELECT IncrementalStart
                 FROM dbo.MSSSearchAnalyticsTimestamps)
    SET @To = GETUTCDATE()
    DELETE FROM dbo.MSSSearchAnalyticsTimestamps
    INSERT INTO
        dbo.MSSSearchAnalyticsTimestamps
    VALUES
        (@From, @To)
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetIncrementalTimestamps' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetIncrementalTimestamps
GO
CREATE PROCEDURE dbo.proc_MSS_GetIncrementalTimestamps
AS
BEGIN
    SET NOCOUNT ON
    SELECT IncrementalStart, IncrementalStop FROM dbo.MSSSearchAnalyticsTimestamps
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetIncrementalTimestamps' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetIncrementalTimestamps
GO
CREATE PROCEDURE dbo.proc_MSS_SetIncrementalTimestamps(
    @Start datetime2,
    @Stop datetime2)
AS
BEGIN
    SET NOCOUNT ON
    DECLARE @Now datetime2
    DECLARE @OldStop datetime2
    SET @Now = GETUTCDATE()
    IF (@Now < @Stop)
        SET @Stop = @Now
    IF ((@Start IS NOT NULL) AND (@Now < @Start))
        SET @Start = @Now
    SET @OldStop = (SELECT IncrementalStop
                    FROM dbo.MSSSearchAnalyticsTimestamps)
    IF (@OldStop IS NOT NULL)
        UPDATE
            dbo.MSSSearchAnalyticsTimestamps
        SET
            IncrementalStart = @Start,
            IncrementalStop = @Stop
        WHERE
            IncrementalStop = @OldStop
    ELSE
    BEGIN
        INSERT INTO 
            dbo.MSSSearchAnalyticsTimestamps
        VALUES (
            @Start,
            @Stop
        )
    END
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchAnalyticsMinMaxRowIds' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchAnalyticsMinMaxRowIds
GO
CREATE PROCEDURE dbo.proc_MSS_GetSearchAnalyticsMinMaxRowIds(
    @MinRowId bigint output,
    @MaxRowId bigint output)
AS
BEGIN
    SET NOCOUNT ON
    SELECT TOP 1 @MinRowId = RowID FROM dbo.MSSSearchAnalytics ORDER BY RowID
    SELECT TOP 1 @MaxRowId = RowID FROM dbo.MSSSearchAnalytics ORDER BY RowID DESC
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchAlertsMinMaxRowIds' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchAlertsMinMaxRowIds
GO
CREATE PROCEDURE dbo.proc_MSS_GetSearchAlertsMinMaxRowIds(
    @MinRowId bigint output,
    @MaxRowId bigint output)
AS
BEGIN
    SET NOCOUNT ON
    SELECT TOP 1 @MinRowId = ID FROM dbo.MSSSearchAlertsDocumentInfo ORDER BY ID
    SELECT TOP 1 @MaxRowId = ID FROM dbo.MSSSearchAlertsDocumentInfo ORDER BY ID DESC
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RefactoringCreateTempTables' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RefactoringCreateTempTables
GO
CREATE PROCEDURE dbo.proc_MSS_RefactoringCreateTempTables
AS
    SET NOCOUNT ON
    -- Drop existing temp tables should they exist
    IF EXISTS (SELECT * FROM sysobjects
               WHERE id = object_id(N'dbo.' + N'MSSSearchAnalyticsRefactoringTemp') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
        DROP TABLE dbo.MSSSearchAnalyticsRefactoringTemp
    IF EXISTS (SELECT * FROM sysobjects
               WHERE id = object_id(N'dbo.' + N'MSSSearchAlertsDocumentInfoRefactoringTemp') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
        DROP TABLE dbo.MSSSearchAlertsDocumentInfoRefactoringTemp
    -- Copy table definition, but no rows, from existing analytics tables
    SELECT * INTO dbo.MSSSearchAnalyticsRefactoringTemp FROM dbo.MSSSearchAnalytics WHERE 1 = 2
    SELECT * INTO dbo.MSSSearchAlertsDocumentInfoRefactoringTemp FROM dbo.MSSSearchAlertsDocumentInfo WHERE 1 = 2
    -- Create unique clustered index for MSSSearchAnalyticsRefactoringTemp on RowID
    CREATE UNIQUE CLUSTERED INDEX IX_MSSSearchAnalytics ON dbo.MSSSearchAnalyticsRefactoringTemp
    (
        [RowID]
    ) ON [PRIMARY]
    -- Create unique non-clustered index for MSSSearchAnalyticsRefactoringTemp on ID+Pid, ignoring duplicates
    -- on insert. This index will be used to filter possible duplicate insertions during repartitioning,
    -- and will be re-created with the original properties at completion
    CREATE UNIQUE NONCLUSTERED INDEX IX_MSSSearchAnalytics_ID ON dbo.MSSSearchAnalyticsRefactoringTemp
    (
        [ID],
        [Pid]
    ) WITH (IGNORE_DUP_KEY = ON) ON [PRIMARY]
    -- Create unique clustered index for MSSSearchAlertsDocumentInfoRefactoringTemp on ID, same as above
    CREATE UNIQUE CLUSTERED INDEX IX_MSSSearchAlertsDocumentInfo_ID ON dbo.MSSSearchAlertsDocumentInfoRefactoringTemp
    (
        [ID]
    ) WITH (IGNORE_DUP_KEY = ON) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RefactoringCommitTempTables' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RefactoringCommitTempTables
GO
CREATE PROCEDURE dbo.proc_MSS_RefactoringCommitTempTables
AS
BEGIN
    SET NOCOUNT ON
    -- Replace MSSSearchAnalytics if MSSSearchAnalyticsRefactoringTemp exists
    IF EXISTS (SELECT * FROM sysobjects
               WHERE id = object_id(N'dbo.' + N'MSSSearchAnalyticsRefactoringTemp') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
    BEGIN
        -- Drop temporary unique index on ID
        IF EXISTS (SELECT * FROM sys.indexes
                       WHERE object_id = OBJECT_ID(N'dbo.MSSSearchAnalyticsRefactoringTemp') AND name = N'IX_MSSSearchAnalytics_ID')
        BEGIN
            DROP INDEX IX_MSSSearchAnalytics_ID ON dbo.MSSSearchAnalyticsRefactoringTemp
        END
        -- Re-create remaining indexes on the MSSSearchAnalyticsRefactoringTemp table
        CREATE INDEX IX_MSSSearchAnalytics_ID ON dbo.MSSSearchAnalyticsRefactoringTemp
        (
            [ID]
        ) INCLUDE ([Pid]) ON [PRIMARY]
        IF NOT EXISTS (SELECT * FROM sys.indexes
                       WHERE object_id = OBJECT_ID(N'dbo.MSSSearchAnalyticsRefactoringTemp') AND name = N'IX_MSSSearchAnalytics_Timestamp')
        BEGIN
            CREATE INDEX IX_MSSSearchAnalytics_Timestamp ON dbo.MSSSearchAnalyticsRefactoringTemp
            (
                [Timestamp]
            ) INCLUDE ([DeleteFlag]) ON [PRIMARY]
        END
        IF NOT EXISTS (SELECT * FROM sys.indexes
                       WHERE object_id = OBJECT_ID(N'dbo.MSSSearchAnalyticsRefactoringTemp') AND name = N'IX_MSSSearchAnalytics_PartitionBucket')
        BEGIN
            CREATE INDEX IX_MSSSearchAnalytics_PartitionBucket ON dbo.MSSSearchAnalyticsRefactoringTemp
            (
                [PartitionBucket]
            ) ON [PRIMARY]
        END
        -- Backup the old MSSSearchAnalytics table
        IF EXISTS (SELECT * FROM sysobjects
                   WHERE id = object_id(N'dbo.' + N'MSSSearchAnalytics') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
            EXEC sp_rename 'MSSSearchAnalytics', 'MSSSearchAnalyticsRefactoringBackup'
        -- Rename the MSSSearchAnalyticsRefactoringTemp table to MSSSearchAnalytics
        EXEC sp_rename 'MSSSearchAnalyticsRefactoringTemp', 'MSSSearchAnalytics'
    END
    -- Replace MSSSearchAlertsDocumentInfo if MSSSearchAlertsDocumentInfoRefactoringTemp exists
    IF EXISTS (SELECT * FROM sysobjects
               WHERE id = object_id(N'dbo.' + N'MSSSearchAlertsDocumentInfoRefactoringTemp') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
    BEGIN
        -- Drop temporary unique index on ID
        IF EXISTS (SELECT * FROM sys.indexes
                       WHERE object_id = OBJECT_ID(N'dbo.MSSSearchAlertsDocumentInfoRefactoringTemp') AND name = N'IX_MSSSearchAlertsDocumentInfo_ID ')
        BEGIN
            DROP INDEX IX_MSSSearchAlertsDocumentInfo_ID ON dbo.MSSSearchAlertsDocumentInfoRefactoringTemp
        END
        -- Re-create index on the MSSSearchAlertsDocumentInfoRefactoringTemptable
        CREATE CLUSTERED INDEX IX_MSSSearchAlertsDocumentInfo_ID ON dbo.MSSSearchAlertsDocumentInfoRefactoringTemp
        (
            [ID]
        ) ON [PRIMARY]
        -- Backup the old MSSSearchAlertsDocumentInfo table
        IF EXISTS (SELECT * FROM sysobjects
                   WHERE id = object_id(N'dbo.' + N'MSSSearchAlertsDocumentInfo') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
            EXEC sp_rename 'MSSSearchAlertsDocumentInfo', 'MSSSearchAlertsDocumentInfoRefactoringBackup'
        -- Rename the MSSSearchAnalyticsRefactoringTemp table to MSSSearchAnalytics
        EXEC sp_rename 'MSSSearchAlertsDocumentInfoRefactoringTemp', 'MSSSearchAlertsDocumentInfo'
    END
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RefactoringRollbackTempTables' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RefactoringRollbackTempTables
GO
CREATE PROCEDURE dbo.proc_MSS_RefactoringRollbackTempTables
AS
BEGIN TRANSACTION
    SET NOCOUNT ON
    -- Restore the MSSSearchAnalyticsRefactoringBackup table if it exists
    IF EXISTS (SELECT * FROM sysobjects
               WHERE id = object_id(N'dbo.' + N'MSSSearchAnalyticsRefactoringBackup') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
    BEGIN
        -- Delete the MSSSearchAnalytics table if it exists
        IF EXISTS (SELECT * FROM sysobjects
                   WHERE id = object_id(N'dbo.' + N'MSSSearchAnalytics') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
            DROP TABLE dbo.MSSSearchAnalytics
        -- Rename the MSSSearchAnalyticsRefactoringBackup table to MSSSearchAnalytics
        EXEC sp_rename 'MSSSearchAnalyticsRefactoringBackup', 'MSSSearchAnalytics'
    END
    -- Delete the MSSSearchAnalyticsRefactoringTemp table if it exists
    IF EXISTS (SELECT * FROM sysobjects
               WHERE id = object_id(N'dbo.' + N'MSSSearchAnalyticsRefactoringTemp') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
        DROP TABLE dbo.MSSSearchAnalyticsRefactoringTemp
    -- Restore the MSSSearchAlertsDocumentInfoRefactoringBackup table if it exists
    IF EXISTS (SELECT * FROM sysobjects
               WHERE id = object_id(N'dbo.' + N'MSSSearchAlertsDocumentInfoRefactoringBackup') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
    BEGIN
        -- Delete the MSSSearchAlertsDocumentInfo table if it exists
        IF EXISTS (SELECT * FROM sysobjects
                   WHERE id = object_id(N'dbo.' + N'MSSSearchAlertsDocumentInfo') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
            DROP TABLE dbo.MSSSearchAlertsDocumentInfo
        -- Rename the MSSSearchAnalyticsRefactoringBackup table to MSSSearchAnalytics
        EXEC sp_rename 'MSSSearchAlertsDocumentInfoRefactoringBackup', 'MSSSearchAlertsDocumentInfo'
    END
    -- Delete the MSSSearchAlertsDocumentInfoRefactoringTemp table if it exists
    IF EXISTS (SELECT * FROM sysobjects
               WHERE id = object_id(N'dbo.' + N'MSSSearchAlertsDocumentInfoRefactoringTemp') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
        DROP TABLE dbo.MSSSearchAlertsDocumentInfoRefactoringTemp
COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RefactoringCleanupBackupTables' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RefactoringCleanupBackupTables
GO
CREATE PROCEDURE dbo.proc_MSS_RefactoringCleanupBackupTables
AS
BEGIN TRANSACTION
    SET NOCOUNT ON
    -- Delete the MSSSearchAnalyticsRefactoringBackup table if it exists
    IF EXISTS (SELECT * FROM sysobjects
               WHERE id = object_id(N'dbo.' + N'MSSSearchAnalyticsRefactoringBackup') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
        DROP TABLE dbo.MSSSearchAnalyticsRefactoringBackup
    -- Delete the MSSSearchAlertsDocumentInfoRefactoringBackup table if it exists
    IF EXISTS (SELECT * FROM sysobjects
               WHERE id = object_id(N'dbo.' + N'MSSSearchAlertsDocumentInfoRefactoringBackup') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
        DROP TABLE dbo.MSSSearchAlertsDocumentInfoRefactoringBackup
COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchAnalyticsBucketStat' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchAnalyticsBucketStat
GO
CREATE PROCEDURE dbo.proc_MSS_GetSearchAnalyticsBucketStat
AS
    SELECT 
        PartitionBucket, COUNT(*) Count
    FROM 
        dbo.MSSSearchAnalytics
    WITH
        (NOLOCK)
    GROUP BY
        PartitionBucket
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_MoveUnprocToTemp' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_MoveUnprocToTemp
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_MoveUnprocToTemp
WITH RECOMPILE
AS
    BEGIN TRANSACTION  
    INSERT INTO 
        dbo.MSSQLogPageImpressionResultTemp
    WITH (TABLOCKX)
        (
            [tmpSearchResultId], [pageImpressionId], [partitionBucket], [blockType], [resultPosition], [subResultIndex]
        )
    SELECT 
        [tmpSearchResultId], [pageImpressionId], [partitionBucket], [blockType], [resultPosition], [subResultIndex]
    FROM 
        dbo.MSSQLogPageImpressionResultUnprocessed
    TRUNCATE TABLE 
        dbo.MSSQLogPageImpressionResultUnprocessed
    COMMIT TRANSACTION 
    BEGIN TRANSACTION  
    INSERT INTO 
        dbo.MSSQLogResultDocsTemp
    WITH (TABLOCKX)
        (
            [tmpSearchResultId],
            [queryPartitionBucket],
            [url], [urlHash], [title], [titleHash], [lastReference], [tenantId]
        )
    SELECT 
        [tmpSearchResultId],
        [queryPartitionBucket],
        [url], [urlHash], [title], [titleHash], [lastReference], [tenantId]
    FROM 
        dbo.MSSQLogResultDocsUnprocessed
    TRUNCATE TABLE 
        dbo.MSSQLogResultDocsUnprocessed
    COMMIT TRANSACTION 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_ProcessO14Clicks' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_ProcessO14Clicks
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_ProcessO14Clicks
    @timeDiffSeconds int,
    @cutOffTimeMinutes int
WITH RECOMPILE
AS
    DECLARE @MinTime datetime = (SELECT MIN(searchTime) FROM MSSQLogO14PageClick)
    IF (@MinTime IS NULL)
    BEGIN
        RETURN
    END
    DECLARE @EndTime datetime = DATEADD(minute, -@cutOffTimeMinutes, GETUTCDATE())
    DECLARE @StartTime datetime = DATEADD(minute, -@timeDiffSeconds, @MinTime)
    INSERT INTO 
        MSSQLogPageClick (pageImpressionId, partitionBucket, blockType, resultPosition, clickType, clickTime, subResultIndex)
    SELECT q.pageImpressionId, o14clck.partitionBucket, 2, o14clck.resultPosition, o14clck.clickType, o14clck.clickTime, 0
        FROM MSSQLogO14PageClick o14clck
        WITH(NOLOCK)
        JOIN MSSQLogPageImpressionQuery q 
        WITH(NOLOCK)
        ON 
            q.queryHash = o14clck.queryHash AND 
            q.queryString = o14clck.queryString AND 
            q.tenantId = o14clck.tenantId AND 
            q.siteGuid = o14clck.siteGuid AND
            q.originalSourceId = o14clck.sourceId AND
            q.userName = o14clck.userName
        WHERE
            q.searchTime BETWEEN @StartTime AND @EndTime AND 
            o14clck.searchTime < @EndTime AND
            q.clientType = 2 AND
            DATEDIFF(second, q.searchTime, o14clck.searchTime) < @timeDiffSeconds
    DELETE FROM
        MSSQLogO14PageClick
    WHERE
        searchTime < @EndTime
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_PostProcDocs' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_PostProcDocs
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_PostProcDocs
WITH RECOMPILE
AS
    BEGIN TRANSACTION  
    TRUNCATE TABLE 
        dbo.MSSQLogResultDocsTemp
    TRUNCATE TABLE 
        dbo.MSSQLogPageImpressionResultTemp
    COMMIT TRANSACTION 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_ProcessDocsResolveExisting' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_ProcessDocsResolveExisting
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_ProcessDocsResolveExisting
WITH RECOMPILE
AS
    BEGIN TRANSACTION  
    -- resolve existing doc ids
    UPDATE MSSQLogResultDocsTemp
    SET MSSQLogResultDocsTemp.resultDocId = MSSQLogResultDocs.resultDocId
    FROM MSSQLogResultDocs
    WHERE (MSSQLogResultDocsTemp.urlHash = MSSQLogResultDocs.urlHash) AND 
        (MSSQLogResultDocsTemp.url = MSSQLogResultDocs.url) AND 
        (MSSQLogResultDocsTemp.tenantId = MSSQLogResultDocs.tenantId)
    TRUNCATE TABLE MSSQLogResultNewDocsTemp
    -- add new unique results to temp table
    INSERT INTO MSSQLogResultNewDocsTemp (resultDocId, url, urlHash, tenantId)
    (
        SELECT DISTINCT 0, url, urlHash, tenantId FROM MSSQLogResultDocsTemp WHERE resultDocId IS NULL
    )
    SELECT COUNT(*) FROM MSSQLogResultNewDocsTemp WITH (NOLOCK)
    COMMIT TRANSACTION 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_ProcessDocsInsertNew' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_ProcessDocsInsertNew
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_ProcessDocsInsertNew
@NewDocIdStartInd int
WITH RECOMPILE
AS
    BEGIN TRANSACTION  
    -- assign docId
    DECLARE @min int
    SELECT @min = MIN (internalId) FROM MSSQLogResultNewDocsTemp
    IF @@ROWCOUNT <> 0
    BEGIN
        UPDATE MSSQLogResultNewDocsTemp SET resultDocId = internalId - @min + @NewDocIdStartInd
    END
    -- update resultDocId in temp
    UPDATE MSSQLogResultDocsTemp
    SET MSSQLogResultDocsTemp.resultDocId = MSSQLogResultNewDocsTemp.resultDocId
    FROM MSSQLogResultNewDocsTemp
    WHERE
    MSSQLogResultDocsTemp.urlHash = MSSQLogResultNewDocsTemp.urlHash AND
    MSSQLogResultDocsTemp.url = MSSQLogResultNewDocsTemp.url AND
    MSSQLogResultDocsTemp.tenantId = MSSQLogResultNewDocsTemp.tenantId
    -- insert new docs
    INSERT INTO MSSQLogResultDocs (resultDocId, [url], [urlHash], [tenantId])
    (SELECT resultDocId, [url], [urlHash], [tenantId] FROM MSSQLogResultNewDocsTemp)
    TRUNCATE TABLE MSSQLogResultNewDocsTemp
    -- update titles
    UPDATE MSSQLogResultDocs
    SET MSSQLogResultDocs.title = MSSQLogResultDocsTemp.title, 
        MSSQLogResultDocs.titleHash = MSSQLogResultDocsTemp.titleHash,
        MSSQLogResultDocs.lastTitleUpdate = MSSQLogResultDocsTemp.lastReference
    FROM MSSQLogResultDocsTemp
    WHERE 
        (MSSQLogResultDocsTemp.resultDocId = MSSQLogResultDocs.resultDocId) AND
        (MSSQLogResultDocsTemp.title IS NOT NULL) AND
        ((MSSQLogResultDocs.title IS NULL) OR
            ((MSSQLogResultDocs.titleHash <> MSSQLogResultDocsTemp.titleHash) AND
            (MSSQLogResultDocs.lastReference < MSSQLogResultDocsTemp.lastReference))
        )
    -- update last reference
    UPDATE MSSQLogResultDocs
    SET MSSQLogResultDocs.lastReference = MSSQLogResultDocsTemp.lastReference
    FROM MSSQLogResultDocsTemp
    WHERE 
        (MSSQLogResultDocsTemp.resultDocId = MSSQLogResultDocs.resultDocId)
    -- moving data into final Docs tables completed
    -- return next available global doc id
    COMMIT TRANSACTION 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_GetSearchResult2DocMap' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_GetSearchResult2DocMap
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_GetSearchResult2DocMap
WITH RECOMPILE
AS
    SELECT 
        tmpSearchResultId, resultDocId, queryPartitionBucket 
    FROM 
        dbo.MSSQLogResultDocsTemp
    WITH (NOLOCK)
    WHERE
        resultDocId IS NOT NULL
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_ApplySearchResult2DocMap' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_ApplySearchResult2DocMap
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQLogSearchResultToDocMap') DROP TYPE dbo.MSSQLogSearchResultToDocMap
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQLogSearchResultToDocMap') CREATE TYPE dbo.MSSQLogSearchResultToDocMap AS TABLE
(
    [tmpSearchResultId] [uniqueidentifier] NOT NULL,
    [resultDocId] [int] NOT NULL,
    [queryPartitionBucket] [smallint] NOT NULL
)
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_ApplySearchResult2DocMap
    @searchResult2DocMap dbo.MSSQLogSearchResultToDocMap READONLY
WITH RECOMPILE
AS
    BEGIN TRANSACTION
    UPDATE 
        MSSQLogPageImpressionResultTemp
    SET
        MSSQLogPageImpressionResultTemp.resultDocId = map.resultDocId
    FROM
        @searchResult2DocMap as map
    WHERE
        MSSQLogPageImpressionResultTemp.tmpSearchResultId = map.tmpSearchResultId
    UPDATE MSSQLogPageImpressionResult
    SET
        resultDocId = tmp.resultDocId
    FROM
        MSSQLogPageImpressionResultTemp as tmp
    WHERE
        MSSQLogPageImpressionResult.pageImpressionId = tmp.pageImpressionId AND
        MSSQLogPageImpressionResult.blockType = tmp.blockType AND
        MSSQLogPageImpressionResult.resultPosition = tmp.resultPosition AND
        MSSQLogPageImpressionResult.subResultIndex = tmp.subResultIndex
    DECLARE @unresolvedLinks int
    SET @unresolvedLinks = (SELECT COUNT(*) FROM MSSQLogPageImpressionResultTemp WITH (NOLOCK) WHERE resultDocId IS NULL)
    TRUNCATE TABLE MSSQLogPageImpressionResultTemp
    COMMIT TRANSACTION 
    RETURN @unresolvedLinks
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_PickContextForQuery' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_PickContextForQuery
GO
CREATE PROCEDURE dbo.proc_MSS_PickContextForQuery
@UserQuery NVARCHAR(256),
@ChosenLcid INT OUTPUT,
@ChosenUser NVARCHAR(256) OUTPUT
AS
    SET @ChosenUser = NULL;
    SET @ChosenLcid = NULL;
    DECLARE @RandPick INT;
    DECLARE @UsersForQueryString TABLE
    (
        OrderedIndex INT IDENTITY(1, 1),
        UserName NVARCHAR(256),
        NumQueriesByUser INT
    )
    INSERT into @UsersForQueryString (UserName, NumQueriesByUser)
    SELECT userName, COUNT(*) as NumQueriesByUser FROM dbo.MSSQLogPageImpressionQuery
    WHERE queryString = @UserQuery GROUP BY userName ORDER BY NumQueriesByUser DESC
    DECLARE @NumUsers INT;
    SET @RandPick = CAST(RAND()* @NumUsers AS INT)
    SELECT TOP 1 @ChosenUser=UserName FROM @UsersForQueryString WHERE OrderedIndex > @RandPick
    IF @ChosenUser IS NOT NULL
    BEGIN
        SELECT TOP 1 @ChosenLcid=lcid FROM dbo.MSSQLogPageImpressionQuery
        WHERE userName = @ChosenUser And queryString = @UserQuery
        ORDER BY RAND()    
    END    
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SampleQueriesRandom' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SampleQueriesRandom
GO
CREATE PROCEDURE dbo.proc_MSS_SampleQueriesRandom
@NumberOfQueries int,
@TenantId AS UNIQUEIDENTIFIER,
@SiteId AS UNIQUEIDENTIFIER,
@WebId AS UNIQUEIDENTIFIER,
@SourceId AS UNIQUEIDENTIFIER
AS
      CREATE TABLE #SampledQueries 
      (
            RowNumber INT
      );
      CREATE UNIQUE CLUSTERED INDEX #IX_Queries on #SampledQueries (RowNumber) WITH (IGNORE_DUP_KEY=ON)
      DECLARE @TotalQueriesLogged AS INT
      SET @TotalQueriesLogged = (SELECT COUNT(*) FROM dbo.MSSQLogPageImpressionQuery 
            WHERE tenantId = @TenantId 
                  AND siteGuid = @SiteId
                  AND webGuid = @WebId
                  AND originalSourceId = @SourceId)
      DECLARE @i AS INT
      SET @i = 1
      WHILE @i <= 10 * @NumberOfQueries
      BEGIN
            INSERT INTO #SampledQueries([RowNumber])
            SELECT CAST(RAND()* @TotalQueriesLogged AS INT)            
            SET @i = @i + 1
      END
      CREATE TABLE #SampledQueriesWithContext 
      (
            OrderedIndex INT IDENTITY(1, 1),
            UserQuery NVARCHAR(256),
            LcidContext INT,
            UserContext NVARCHAR(256)
      );
      CREATE UNIQUE CLUSTERED INDEX #IX_Queries on #SampledQueriesWithContext (OrderedIndex) WITH (IGNORE_DUP_KEY=ON)
      INSERT INTO #SampledQueriesWithContext([UserQuery])
      SELECT DISTINCT TOP (@NumberOfQueries) queryString from #SampledQueries as q
            JOIN 
            (SELECT ROW_NUMBER() OVER (ORDER BY pageImpressionId ASC) AS Row, queryString 
                  FROM dbo.MSSQLogPageImpressionQuery
                  WHERE tenantId = @TenantId 
                  AND siteGuid = @SiteId
                  AND webGuid = @WebId
                  AND originalSourceId = @SourceId
            ) AS Queries
            ON Queries.Row = q.RowNumber
       DECLARE @ChosenLcid INT;
       DECLARE @ChosenUser NVARCHAR(256);
       DECLARE @ChosenQuery NVARCHAR(256);
       SET @i = 1
       WHILE @i <= @NumberOfQueries
       BEGIN
            SELECT @ChosenQuery = UserQuery FROM #SampledQueriesWithContext WHERE OrderedIndex = @i
            EXEC proc_MSS_PickContextForQuery @ChosenQuery, @ChosenLcid OUTPUT, @ChosenUser OUTPUT
            UPDATE #SampledQueriesWithContext
                SET LcidContext = @ChosenLcid, UserContext = @ChosenUser
            WHERE OrderedIndex = @i                
            SET @i = @i + 1
       END
       SELECT UserQuery, LcidContext, UserContext FROM #SampledQueriesWithContext 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SampleQueriesFrequencyBased' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SampleQueriesFrequencyBased
GO
CREATE PROCEDURE dbo.proc_MSS_SampleQueriesFrequencyBased
@NumberOfQueries int,
@TenantId AS UNIQUEIDENTIFIER,
@SiteId AS UNIQUEIDENTIFIER,
@WebId AS UNIQUEIDENTIFIER,
@SourceId AS UNIQUEIDENTIFIER
AS
      -- Set these two to tradeoff head/tail bias
      DECLARE @HeadMultiple INT; SET @HeadMultiple = 5;
      DECLARE @TailMultiple INT; SET @TailMultiple = 5;
      DECLARE @NumHeadQueries INT;
      SET @NumHeadQueries = 
      CAST(((@HeadMultiple*@NumberOfQueries)/(@HeadMultiple+@TailMultiple)) AS INT)
      CREATE TABLE #QueryFrequencies
      (
           OrderedIndex INT IDENTITY(1, 1),
           PageImpressionId BIGINT,
           Frequency INT           
      );
      CREATE UNIQUE CLUSTERED INDEX #IX_QueryFrequencies on #QueryFrequencies (OrderedIndex)
      INSERT INTO #QueryFrequencies (PageImpressionId, Frequency) 
      SELECT pageImpressionId, COUNT(*) AS Frequency                        
           FROM dbo.MSSQLogPageImpressionQuery
           WHERE tenantId = @TenantId 
                  AND siteGuid = @SiteId
                  AND webGuid = @WebId
                  AND originalSourceId = @SourceId
           GROUP BY pageImpressionId
           ORDER BY Frequency DESC      
      DECLARE @NumQueryTypes AS INT
      SET @NumQueryTypes = (SELECT MAX(OrderedIndex) FROM #QueryFrequencies)
      DECLARE @NumSampleable AS INT
      IF @NumQueryTypes < @NumberOfQueries
        SET @NumSampleable = @NumQueryTypes
      ELSE 
        SET @NumSampleable = @NumberOfQueries
      CREATE TABLE #SampledQueries 
      (
            PageImpressionId BIGINT,
      );
      CREATE UNIQUE CLUSTERED INDEX #IX_Queries ON #SampledQueries (PageImpressionId) WITH (IGNORE_DUP_KEY=ON)
      INSERT INTO #SampledQueries
      SELECT DISTINCT TOP (10*@NumHeadQueries) PageImpressionId 
        FROM #QueryFrequencies        
        ORDER BY PageImpressionId
      DECLARE @RandPick INT
      DECLARE @PickedQuery BIGINT
      DECLARE @i AS INT
      SET @i = 1
      WHILE @i <= (10*(@NumSampleable-@NumHeadQueries))
      BEGIN
            SET @RandPick = CAST(RAND()* @NumQueryTypes AS INT)
            SELECT TOP 1 @PickedQuery=PageImpressionId FROM #QueryFrequencies 
                                    WHERE OrderedIndex > @RandPick 
            IF ((@PickedQuery IS NOT NULL) AND
                (@PickedQuery NOT IN (select PageImpressionId from #SampledQueries)))
            BEGIN
                INSERT INTO #SampledQueries (PageImpressionId) VALUES (@PickedQuery)                        
            END
            SET @i = @i + 1                            
      END
      CREATE TABLE #SampledQueriesWithContext 
      (
            OrderedIndex INT IDENTITY(1, 1),
            UserQuery NVARCHAR(256),
            LcidContext INT,
            UserContext NVARCHAR(256)
      );
      CREATE UNIQUE CLUSTERED INDEX #IX_Queries on #SampledQueriesWithContext (OrderedIndex) WITH (IGNORE_DUP_KEY=ON)
      INSERT INTO #SampledQueriesWithContext([UserQuery])
      SELECT DISTINCT TOP (@NumberOfQueries) queryString FROM #SampledQueries q      
            JOIN dbo.MSSQLogPageImpressionQuery piq ON piq.pageImpressionId=q.PageImpressionId
                  WHERE tenantId = @TenantId 
                  AND siteGuid = @SiteId
                  AND webGuid = @WebId
                  AND originalSourceId = @SourceId 
       DECLARE @ChosenLcid INT;
       DECLARE @ChosenUser NVARCHAR(256);
       DECLARE @ChosenQuery NVARCHAR(256);
       SET @i = 1
       WHILE @i <= @NumberOfQueries
       BEGIN
            SELECT @ChosenQuery = UserQuery FROM #SampledQueriesWithContext WHERE OrderedIndex = @i
            EXEC proc_MSS_PickContextForQuery @ChosenQuery, @ChosenLcid OUTPUT, @ChosenUser OUTPUT
            UPDATE #SampledQueriesWithContext
                SET LcidContext = @ChosenLcid, UserContext = @ChosenUser
            WHERE OrderedIndex = @i                
            SET @i = @i + 1
       END
       SELECT UserQuery, LcidContext, UserContext FROM #SampledQueriesWithContext
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_GetDocData' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_GetDocData
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQLogDocTableType') DROP TYPE dbo.MSSQLogDocTableType
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQLogDocTableType') CREATE TYPE dbo.MSSQLogDocTableType AS TABLE
(
    [idx] [int] NOT NULL,
    [resultDocId] [int] NOT NULL,
    [searchTime] [datetime] NOT NULL
)
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_GetDocData
    @docs dbo.MSSQLogDocTableType READONLY
AS
BEGIN
    SELECT 
        idx, title, titleHash, url, urlHash
    FROM
        @docs d
    JOIN
        dbo.MSSQLogResultDocs rd
    ON
        d.resultDocId = rd.resultDocId
    WHERE
        d.searchTime >= rd.lastTitleUpdate
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetPopularQueries' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetPopularQueries
GO
CREATE PROCEDURE dbo.proc_MSS_GetPopularQueries
@QueryFrequencyThreshold int
AS
BEGIN
SELECT MAX(QueryCount) AS QueryCount, COUNT(*) AS ClickCount, TopQueries.QueryString, TopQueries.lcid, 
        TopQueries.tenantId, TopQueries.siteId, TopQueries.webId, TopQueries.sourceId, resultTypes, CAST(0 AS BIT) AS alwaysSuggest 
        FROM
    (SELECT COUNT(*) as QueryCount, queryHash, queryString AS QueryString, lcid, tenantId, siteGuid as siteId, webGuid as webId, originalSourceId as sourceId from MSSQLogPageImpressionQuery
        JOIN MSSQLogPageClick ON MSSQLogPageImpressionQuery.pageImpressionId = MSSQLogPageClick.pageImpressionId AND clickType IN (0, 3, 6, 7, 9, 10, 11) 
        WHERE LEN(queryString) > 0
      GROUP BY tenantId, siteGuid, webGuid, originalSourceId, lcid, queryHash, queryString 
      HAVING COUNT(*) > @QueryFrequencyThreshold
    ) AS TopQueries
      JOIN dbo.MSSQLogPageImpressionQuery ON TopQueries.queryHash = dbo.MSSQLogPageImpressionQuery.queryHash
        AND TopQueries.QueryString = dbo.MSSQLogPageImpressionQuery.queryString
        AND dbo.MSSQLogPageImpressionQuery.siteGuid = TopQueries.siteId
        AND dbo.MSSQLogPageImpressionQuery.webGuid = TopQueries.webId
        AND dbo.MSSQLogPageImpressionQuery.tenantId = TopQueries.tenantId
        AND dbo.MSSQLogPageImpressionQuery.originalSourceId = TopQueries.sourceId
        AND dbo.MSSQLogPageImpressionQuery.lcid = TopQueries.lcid
      JOIN dbo.MSSQLogPageClick on dbo.MSSQLogPageImpressionQuery.pageImpressionId = dbo.MSSQLogPageClick.pageImpressionId AND clickType IN (0, 3, 6, 7, 9, 10, 11) 
      JOIN dbo.MSSQLogPageImpressionResult on dbo.MSSQLogPageImpressionQuery.pageImpressionId = dbo.MSSQLogPageImpressionResult.pageImpressionId AND
            dbo.MSSQLogPageImpressionResult.blockType = dbo.MSSQLogPageClick.blockType AND
            dbo.MSSQLogPageClick.resultPosition = dbo.MSSQLogPageImpressionResult.resultPosition
      WHERE
            dbo.MSSQLogPageClick.subResultIndex = 0 
    GROUP BY TopQueries.tenantId, TopQueries.siteId, TopQueries.webId, TopQueries.sourceId, 
        TopQueries.lcid, TopQueries.queryHash, TopQueries.QueryString, resultTypes
  ORDER BY tenantId, siteId, webId, sourceId, QueryString, lcid, resultTypes
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetPopularQueriesWithMaxDop' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetPopularQueriesWithMaxDop
GO
CREATE PROCEDURE dbo.proc_MSS_GetPopularQueriesWithMaxDop
@QueryFrequencyThreshold int
AS
BEGIN
	SELECT MAX(QueryCount) AS QueryCount, COUNT(*) AS ClickCount, TopQueries.QueryString, TopQueries.lcid, 
		TopQueries.tenantId, TopQueries.siteId, TopQueries.webId, TopQueries.sourceId, resultTypes, CAST(0 AS BIT) AS alwaysSuggest 
		FROM
	(SELECT COUNT(*) as QueryCount, queryHash, queryString AS QueryString, lcid, tenantId, siteGuid as siteId, webGuid as webId, originalSourceId as sourceId from MSSQLogPageImpressionQuery
		JOIN MSSQLogPageClick ON MSSQLogPageImpressionQuery.pageImpressionId = MSSQLogPageClick.pageImpressionId AND clickType IN (0, 3, 6, 7, 9, 10, 11) 
		WHERE LEN(queryString) > 0
		GROUP BY tenantId, siteGuid, webGuid, originalSourceId, lcid, queryHash, queryString 
		HAVING COUNT(*) > @QueryFrequencyThreshold
	) AS TopQueries
		JOIN dbo.MSSQLogPageImpressionQuery ON TopQueries.queryHash = dbo.MSSQLogPageImpressionQuery.queryHash
		AND TopQueries.QueryString = dbo.MSSQLogPageImpressionQuery.queryString
		AND dbo.MSSQLogPageImpressionQuery.siteGuid = TopQueries.siteId
		AND dbo.MSSQLogPageImpressionQuery.webGuid = TopQueries.webId
		AND dbo.MSSQLogPageImpressionQuery.tenantId = TopQueries.tenantId
		AND dbo.MSSQLogPageImpressionQuery.originalSourceId = TopQueries.sourceId
		AND dbo.MSSQLogPageImpressionQuery.lcid = TopQueries.lcid
		JOIN dbo.MSSQLogPageClick on dbo.MSSQLogPageImpressionQuery.pageImpressionId = dbo.MSSQLogPageClick.pageImpressionId AND clickType IN (0, 3, 6, 7, 9, 10, 11) 
		JOIN dbo.MSSQLogPageImpressionResult on dbo.MSSQLogPageImpressionQuery.pageImpressionId = dbo.MSSQLogPageImpressionResult.pageImpressionId AND
			dbo.MSSQLogPageImpressionResult.blockType = dbo.MSSQLogPageClick.blockType AND
			dbo.MSSQLogPageClick.resultPosition = dbo.MSSQLogPageImpressionResult.resultPosition
		WHERE
			dbo.MSSQLogPageClick.subResultIndex = 0 
	GROUP BY TopQueries.tenantId, TopQueries.siteId, TopQueries.webId, TopQueries.sourceId, 
		TopQueries.lcid, TopQueries.queryHash, TopQueries.QueryString, resultTypes
	ORDER BY tenantId, siteId, webId, sourceId, QueryString, lcid, resultTypes
	OPTION (MAXDOP 1)
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetPersonalQueries' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetPersonalQueries
GO
CREATE PROCEDURE dbo.proc_MSS_GetPersonalQueries
 @Since as DATETIME
AS 
BEGIN
SELECT PersonalQueries.tenantId, siteGuid, webGuid, originalSourceId, UserName, QueryCount, QueryString, lcid, url, title, isBestBet, searchTime, PersonalQueries.resultDocId, PersonalQueries.docPartitionBucketId FROM 
    (SELECT queryString AS QueryString, COUNT(*) AS QueryCount, tenantId, siteGuid, webGuid, originalSourceId, userName AS UserName, resultDocId, docPartitionBucketId,
        CAST(MAX(CASE WHEN MSSQLogPageClick.blockType <> 0 THEN 0 ELSE 1 END) AS BIT) AS isBestBet, MAX(lcid) AS lcid,
        MAX(searchTime) AS searchTime
    FROM MSSQLogPageImpressionQuery
        JOIN MSSQLogPageClick on MSSQLogPageImpressionQuery.pageImpressionId = MSSQLogPageClick.pageImpressionId AND clickType IN (0, 3, 6, 7, 9, 10, 11) 
        JOIN MSSQLogPageImpressionResult on MSSQLogPageImpressionQuery.pageImpressionId = MSSQLogPageImpressionResult.pageImpressionId AND
            MSSQLogPageImpressionResult.blockType = MSSQLogPageClick.blockType AND
            MSSQLogPageClick.resultPosition = MSSQLogPageImpressionResult.resultPosition
    WHERE searchTime > @Since AND
          dbo.MSSQLogPageClick.subResultIndex = 0 AND
          resultDocId IS NOT NULL
    GROUP BY tenantId, originalSourceId, siteGuid, webGuid, queryString, userName, resultDocId, docPartitionBucketId
    HAVING COUNT(*) >= 2
    ) AS PersonalQueries
        LEFT OUTER JOIN dbo.MSSQLogResultDocs on dbo.MSSQLogResultDocs.resultDocId = PersonalQueries.resultDocId
        WHERE
            dbo.MSSQLogResultDocs.resultDocId IS NULL OR
            dbo.MSSQLogResultDocs.lastTitleUpdate <= PersonalQueries.searchTime
ORDER BY tenantId, siteGuid, webGuid, originalSourceId, QueryString, UserName, url
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_GetPageImpressionBucketStat' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_GetPageImpressionBucketStat
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_GetPageImpressionBucketStat
AS
    SELECT 
        partitionBucket, SUM(Count) Count
    FROM (
        SELECT 
            partitionBucket, COUNT(*) Count
        FROM 
            dbo.MSSQLogPageImpressionQuery
        WITH
            (NOLOCK)
        GROUP BY
            partitionBucket
        UNION ALL
        SELECT 
            partitionBucket, CAST(COUNT(*) / 5 as int) Count
        FROM
            dbo.MSSQLogResultDocs
        WITH
            (NOLOCK)
        GROUP BY
            partitionBucket
    ) as a
    GROUP BY partitionBucket 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_Cleanup_Users' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_Cleanup_Users
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_Cleanup_Users(
    @LastCleanupTime datetime,
    @Days int
)
AS
    DECLARE @TooOld datetime
    SET @TooOld = DATEADD(day, -@Days, GETUTCDATE())
    DECLARE @FromLast datetime
    SET @FromLast = DATEADD(day, -@Days, @LastCleanupTime)
    BEGIN TRANSACTION
    UPDATE MSSQLogPageImpressionQuery
    SET userName = 'NA'
    WHERE @FromLast <= searchTime AND searchTime < @TooOld
    UPDATE MSSQLogO14PageClick
    SET userName = 'NA'
    WHERE @FromLast <= searchTime AND searchTime < @TooOld
    COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_Cleanup' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_Cleanup
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_Cleanup(
    @Days int
)
AS
    DECLARE @TooOld datetime
    SET @TooOld = DATEADD(day, -@Days, GETUTCDATE())
    BEGIN TRANSACTION
    DECLARE @OldPageImpressions table (
        pageImpressionId bigint NOT NULL);
    DECLARE @MinId bigint = (SELECT MIN(pageImpressionId) FROM MSSQLogPageImpressionQuery WHERE searchTime >= @TooOld )
    IF (@MinId IS NOT NULL)
    BEGIN
        DELETE FROM 
            MSSQLogPageImpressionQuery
        WHERE
            pageImpressionId < @MinId
        DELETE FROM 
            MSSQLogPageImpressionResult
        WHERE
            pageImpressionId < @MinId
        DELETE FROM 
            MSSQLogPageImpressionBlock
        WHERE
            pageImpressionId < @MinId
        DELETE FROM 
            MSSQLogPageImpressionQueryRule
        WHERE
            pageImpressionId < @MinId
    END
    ELSE
    BEGIN
        TRUNCATE TABLE MSSQLogPageImpressionQuery
        TRUNCATE TABLE MSSQLogPageImpressionBlock
        TRUNCATE TABLE MSSQLogPageImpressionResult
        TRUNCATE TABLE MSSQLogPageImpressionQueryRule
        TRUNCATE TABLE MSSQLogResultDocs
        TRUNCATE TABLE MSSQLogPageClick
        TRUNCATE TABLE MSSQLogO14PageClick
    END
    DELETE FROM 
        MSSQLogPageImpressionQuery
    OUTPUT 
        DELETED.pageImpressionId
    INTO 
        @OldPageImpressions
    WHERE
        searchTime < @TooOld
    DELETE FROM
        dbo.MSSQLogPageImpressionResult
    WHERE
        pageImpressionId IN (SELECT pageImpressionId FROM @OldPageImpressions)
    DELETE FROM
        dbo.MSSQLogPageImpressionBlock
    WHERE
        pageImpressionId IN (SELECT pageImpressionId FROM @OldPageImpressions)
    DELETE FROM
        dbo.MSSQLogPageImpressionQueryRule
    WHERE
        pageImpressionId IN (SELECT pageImpressionId FROM @OldPageImpressions)
    DELETE FROM
        dbo.MSSQLogResultDocs
    WHERE
        lastReference < @TooOld
    DELETE FROM 
        dbo.MSSQLogPageClick
    WHERE
        clickTime < @TooOld
    DELETE FROM 
        MSSQLogO14PageClick
    WHERE
        searchTime < @TooOld
    COMMIT TRANSACTION 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_PatchBasePageImpressions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_PatchBasePageImpressions
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_PatchBasePageImpressions(
    @StartTime datetime
)
WITH RECOMPILE
AS
    SET NOCOUNT ON
	DECLARE @idMapTable table (pageImpressionId bigint NOT NULL, basePageImpressionId bigint NOT NULL);
	DECLARE @cursor CURSOR
	DECLARE @lastSessionId uniqueidentifier
	DECLARE @lastSearchTime datetime
	DECLARE @lastTenantId uniqueidentifier
	DECLARE @lastUserName nvarchar(256)
	DECLARE @lastQueryString nvarchar(max)
	DECLARE @lastRefiners nvarchar(256)
	DECLARE @lastBasePageImpressionId bigint
	DECLARE @sessionId uniqueidentifier
	DECLARE @searchTime datetime
	DECLARE @tenantId uniqueidentifier
	DECLARE @userName nvarchar(256)
	DECLARE @queryString nvarchar(max)
	DECLARE @refiners nvarchar(256)
	DECLARE @basePageImpressionId bigint
	DECLARE @pageImpressionId bigint
	SET @cursor = CURSOR FAST_FORWARD FOR 
		SELECT sessionId, searchTime, tenantId, userName, queryString, refiners, basePageImpressionId, pageImpressionId 
		FROM MSSQLogPageImpressionQuery WITH(NOLOCK)
		WHERE searchTime > @StartTime AND clientType = 2 AND sessionId IS NOT NULL AND sessionId <> '00000000-0000-0000-0000-000000000000' AND basePageImpressionId IS NOT NULL
		ORDER BY sessionId, searchTime
	OPEN @cursor
	FETCH NEXT FROM @cursor INTO @sessionId, @searchTime, @tenantId, @userName, @queryString, @refiners, @basePageImpressionId, @pageImpressionId  
	WHILE @@FETCH_STATUS = 0
	BEGIN
		IF (@sessionId <> @lastSessionId OR @queryString <> @lastQueryString 
			OR (NOT (@refiners IS NULL AND @lastRefiners IS NULL) AND @refiners <> @lastRefiners)
			OR @userName <> @lastUserName OR @tenantId <> @lastTenantId
			OR DATEDIFF(minute, @lastSearchTime, @searchTime) > 30)
		BEGIN
			SET @lastSessionId             = @sessionId 
			SET @lastSearchTime			   = @searchTime
			SET @lastTenantId			   = @tenantId
			SET @lastUserName			   = @userName
			SET @lastQueryString		   = @queryString
			SET @lastRefiners			   = @refiners
			SET @lastBasePageImpressionId  = @basePageImpressionId
		END
		ELSE 
		BEGIN
			SET @lastSearchTime			   = @searchTime
			IF (@basePageImpressionId <> @lastBasePageImpressionId)
			BEGIN
				INSERT INTO @idMapTable
				(pageImpressionId, basePageImpressionId)
				VALUES (@pageImpressionId, @lastBasePageImpressionId)
			END
		END
		FETCH NEXT FROM @cursor INTO @sessionId, @searchTime, @tenantId, @userName, @queryString, @refiners, @basePageImpressionId, @pageImpressionId  
	END
	CLOSE @cursor
	DEALLOCATE @cursor
	UPDATE MSSQLogPageImpressionQuery
	SET basePageImpressionId = m.basePageImpressionId
	FROM MSSQLogPageImpressionQuery as q
	JOIN @idMapTable as m on q.pageImpressionId = m.pageImpressionId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_RemoveTenantData' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_RemoveTenantData
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_RemoveTenantData
    @tenantId uniqueidentifier
AS
    BEGIN TRANSACTION
    DECLARE @OldPageImpressions table (
        pageImpressionId bigint NOT NULL);
    DELETE FROM 
        MSSQLogPageImpressionQuery
    OUTPUT 
        DELETED.pageImpressionId
    INTO 
        @OldPageImpressions
    WHERE
        tenantId = @tenantId
    DELETE FROM
        dbo.MSSQLogPageImpressionResult
    WHERE
        pageImpressionId IN (SELECT pageImpressionId FROM @OldPageImpressions)
    DELETE FROM
        dbo.MSSQLogPageImpressionResultTemp
    WHERE
        pageImpressionId IN (SELECT pageImpressionId FROM @OldPageImpressions)
    DELETE FROM
        dbo.MSSQLogPageImpressionResultUnprocessed
    WHERE
        pageImpressionId IN (SELECT pageImpressionId FROM @OldPageImpressions)
    DELETE FROM
        dbo.MSSQLogPageImpressionBlock
    WHERE
        pageImpressionId IN (SELECT pageImpressionId FROM @OldPageImpressions)
    DELETE FROM
        dbo.MSSQLogPageImpressionQueryRule
    WHERE
        pageImpressionId IN (SELECT pageImpressionId FROM @OldPageImpressions)
    DELETE FROM 
        dbo.MSSQLogPageClick
    WHERE
        pageImpressionId IN (SELECT pageImpressionId FROM @OldPageImpressions)
    DELETE FROM 
        dbo.MSSQLogO14PageClick
    WHERE
        tenantId = @tenantId
    DELETE FROM
        dbo.MSSQLogResultDocs
    WHERE
        tenantId = @tenantId
    DELETE FROM
        dbo.MSSQLogResultDocsUnprocessed
    WHERE
        tenantId = @tenantId
    DELETE FROM
        dbo.MSSQLogResultDocsTemp
    WHERE
        tenantId = @tenantId
    DELETE FROM
        dbo.MSSQLogResultNewDocsTemp
    WHERE
        tenantId = @tenantId
    COMMIT TRANSACTION 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBlockRankingFeatures' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBlockRankingFeatures
GO
CREATE PROCEDURE dbo.proc_MSS_GetBlockRankingFeatures
    @startTime datetime,
    @endTime datetime,
    @substrateBlockId uniqueidentifier
AS
    DECLARE @FeatureVectors table (pageImpressionId bigint, searchTime datetime, tenantId uniqueidentifier, blockId uniqueidentifier, 
        blockPosition int, totalResultsCount bigint, resultsOrder tinyint, queryConditionRuleType smallint,
        externalNovelOrDupe tinyint, queryHash int, userAction bit);
    DECLARE @lastClickTime datetime;
    SET @lastClickTime = (SELECT MAX(clickTime) FROM dbo.MSSQLogPageClick)
    IF (@lastClickTime<@endTime)
    BEGIN
        SET @endTime = @lastClickTime
    END
    INSERT into @FeatureVectors
        SELECT pib.pageImpressionId, piq.searchTime, piq.tenantId, pib.blockId, pib.blockPosition, pib.totalResultsCount,
        pib.resultsOrder, pib.queryConditionRuleType, pib.externalNovelOrDupe, piq.queryHash, 0 as userAction
        FROM dbo.MSSQLogPageImpressionBlock pib
        JOIN dbo.MSSQLogPageImpressionQuery piq on (piq.pageImpressionId = pib.pageImpressionId)
        WHERE piq.searchTime>@startTime AND piq.searchTime<@endTime AND pib.blockId!=@substrateBlockId
            AND pib.pageImpressionId IN
            ( 
                SELECT DISTINCT pageImpressionId FROM dbo.MSSQLogPageClick pc
                WHERE clickTime>@startTime AND clickTime<=@endTime AND pc.clickType<4
            )
    -- The following will match clicks on results within a known block, but not 'More' 
    MERGE @FeatureVectors AS t
        USING 
        (
            -- The GROUP BY collapses multiple clicks per block, we just count them once here.
            SELECT pc.pageImpressionId, pq.queryHash, pb.blockId, COUNT(pc.resultPosition) AS NumClicksOnBlock
            FROM dbo.MSSQLogPageClick pc
            JOIN dbo.MSSQLogPageImpressionQuery pq on pq.pageImpressionId = pc.pageImpressionId
            JOIN dbo.MSSQLogPageImpressionBlock pb on pb.pageImpressionId = pc.pageImpressionId AND pb.blockType = pc.blockType
            WHERE clickTime>@startTime AND clickTime<=@endTime AND subResultIndex = 0
            GROUP BY pc.pageImpressionId, pq.queryHash, pb.blockId
        ) AS s 
    ON ((s.pageImpressionId=t.pageImpressionId) AND (s.queryHash=t.queryHash) AND (s.blockId=t.blockId))
    WHEN MATCHED THEN UPDATE SET userAction = 1;
    SELECT * FROM @FeatureVectors
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSqmUsersInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSqmUsersInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetSqmUsersInfo
(
    @Interval int,
    @UiQueriesClientType int,
    @WebserviceQueriesClientType int
)
WITH RECOMPILE
AS
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED
    SET NOCOUNT ON
    -- Define reporting period
    DECLARE @ReportingPeriodStart datetime
    DECLARE @ReportingPeriodEnd datetime
    SET @ReportingPeriodEnd = DATEADD(d, 0, DATEDIFF(d, 0, GETDATE()))
    SET @ReportingPeriodStart = DATEADD(DAY, -@Interval, @ReportingPeriodEnd)
    SELECT userName as UserName, COUNT(DISTINCT pageImpressionId) as NumQueries
    FROM dbo.MSSQLogPageImpressionQuery with(nolock)
    WHERE ((searchTime>=@ReportingPeriodStart) and (searchTime<@ReportingPeriodEnd) and 
           (clientType in (@UiQueriesClientType, @WebserviceQueriesClientType)))
    GROUP BY userName
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSqmQueryInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSqmQueryInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetSqmQueryInfo
(
    @Interval int,
    @PeopleSourceId uniqueidentifier,
    @SPSourceId uniqueidentifier,
    @UiQueriesClientType int,
    @WebserviceQueriesClientType int,
    @AlertsQueriesClientType int,
    @RSSQueriesClientType int
)
WITH RECOMPILE
AS
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED
    SET NOCOUNT ON
    DECLARE @timeoutSessionSizeInSeconds int;
    SET @timeoutSessionSizeInSeconds = 30*60; 
    DECLARE @NumQueryTypes int;
    DECLARE @NumQueryTokens int;
    DECLARE @QueryLengthAvg float; 
    DECLARE @QueryLengthSdv float; 
    DECLARE @SecondsPerQuerySessionAvg float;
    DECLARE @SecondsPerQuerySessionSdv float;
    DECLARE @QueryTokensPerDayAvg float; 
    DECLARE @QueryTokensPerDaySdv float; 
    DECLARE @QueryTypesPerDayAvg float; 
    DECLARE @QueryTypesPerDaySdv float; 
    DECLARE @ClicksPerQueryTokenAvg float;
    DECLARE @ClicksPerQueryTokenSdv float;
    DECLARE @NumPeopleQueries int;
    DECLARE @NumSPQueries int;
    DECLARE @NumWebServiceQueries int;
    DECLARE @NumAlertsQueries int;
    DECLARE @NumRSSQueries int;
    DECLARE @NumAdvancedQueries int;
    -- Define the reporting period
    DECLARE @ReportingPeriodStart datetime
    DECLARE @ReportingPeriodEnd datetime
    SET @ReportingPeriodEnd = DATEADD(d, 2, DATEDIFF(d, 0, GETDATE()))
    SET @ReportingPeriodStart = DATEADD(DAY, -@Interval, @ReportingPeriodEnd)
    DECLARE @QlogInReportingPeriod TABLE 
    (
        pageImpressionId [bigint],
        sessionId [uniqueidentifier],
        sourceId [uniqueidentifier],
        clientType [tinyint],
        queryHash [int],
        queryString [nvarchar] (1024),        
        advancedSearch [bit],
        searchTime [datetime]        
    );
    INSERT INTO @QlogInReportingPeriod
    SELECT pageImpressionId, sessionId, 
           originalSourceId, clientType, 
           queryHash, queryString, 
           advancedSearch, searchTime
    FROM dbo.MSSQLogPageImpressionQuery with(nolock)
    WHERE ((searchTime>=@ReportingPeriodStart) and (searchTime<@ReportingPeriodEnd) and 
           (clientType in (@UiQueriesClientType, @WebserviceQueriesClientType, @AlertsQueriesClientType, @RSSQueriesClientType))) 
    SELECT 
        @NumQueryTypes = COUNT (DISTINCT queryHash), 
        @NumQueryTokens = COUNT (DISTINCT pageImpressionId)        
    FROM @QlogInReportingPeriod 
    WHERE (clientType in (@UiQueriesClientType, @WebserviceQueriesClientType))
    IF(@NumQueryTypes is null)
            SET @NumQueryTypes = 0;
    IF(@NumQueryTypes is null)
            SET @NumQueryTypes = 0;
    SELECT @QueryTokensPerDayAvg = AVG(nqt.NumQueryTokens*1.0), 
          @QueryTokensPerDaySdv = STDEV(nqt.NumQueryTokens) 
    FROM (SELECT datediff(day, searchTime, @ReportingPeriodEnd) as DayNum, 
                 COUNT(DISTINCT pageImpressionId) as NumQueryTokens  
          FROM @QlogInReportingPeriod
          WHERE (clientType in (@UiQueriesClientType, @WebserviceQueriesClientType))
          GROUP BY datediff(day, searchTime, @ReportingPeriodEnd)) as nqt
    IF(@QueryTokensPerDayAvg is null)
            SET @QueryTokensPerDayAvg = 0;
    IF(@QueryTokensPerDaySdv is null)
            SET @QueryTokensPerDaySdv = 0;
    SELECT @QueryTypesPerDayAvg = AVG(nqt.NumQueryTypes*1.0), 
          @QueryTypesPerDaySdv = STDEV(nqt.NumQueryTypes) 
    FROM (SELECT datediff(day, searchTime, @ReportingPeriodEnd) as DayNum, 
                 COUNT(DISTINCT queryHash) as NumQueryTypes  
          FROM @QlogInReportingPeriod
          WHERE (clientType in (@UiQueriesClientType, @WebserviceQueriesClientType))
          GROUP BY datediff(day, searchTime, @ReportingPeriodEnd)) as nqt
    IF(@QueryTypesPerDayAvg is null)
            SET @QueryTypesPerDayAvg = 0;
    IF(@QueryTypesPerDaySdv is null)
            SET @QueryTypesPerDaySdv = 0;
    SELECT @QueryLengthAvg = AVG(nqc.NumCharacters*1.0), 
           @QueryLengthSdv = STDEV(nqc.NumCharacters)
    FROM (SELECT pageImpressionId, LEN(queryString) as NumCharacters
            FROM @QlogInReportingPeriod
            WHERE (clientType in (@UiQueriesClientType, @WebserviceQueriesClientType))) as nqc    
    IF(@QueryLengthAvg is null)
            SET @QueryLengthAvg = 0;
    IF(@QueryLengthSdv is null)
            SET @QueryLengthSdv = 0;
    DECLARE @ClicksPerQueryToken TABLE (pageImpressionId bigint, NumClicks int);
    INSERT INTO @ClicksPerQueryToken
    SELECT q.pageImpressionId, COUNT(DISTINCT clickTime) as NumClicks FROM @QlogInReportingPeriod q
    LEFT OUTER JOIN dbo.MSSQLogPageClick c with(nolock) on q.pageImpressionId=c.pageImpressionId
    WHERE (clientType in (@UiQueriesClientType, @WebserviceQueriesClientType))
    GROUP BY q.pageImpressionId
    update @ClicksPerQueryToken set NumClicks = 0 where NumClicks is null;        
    SELECT @ClicksPerQueryTokenAvg = AVG(NumClicks*1.0),
           @ClicksPerQueryTokenSdv = STDEV(NumClicks)
    FROM @ClicksPerQueryToken
    IF(@ClicksPerQueryTokenAvg is null)
            SET @ClicksPerQueryTokenAvg = 0;
    IF(@ClicksPerQueryTokenSdv is null)
            SET @ClicksPerQueryTokenSdv = 0;
    DECLARE @SessionExtentPerQueryToken TABLE (sessionId uniqueidentifier, searchTime datetime, maxClickTime datetime);
    INSERT INTO @SessionExtentPerQueryToken
    SELECT q.sessionId, q.searchTime, MAX(clickTime) 
    FROM @QlogInReportingPeriod q 
       JOIN dbo.MSSQLogPageClick c with(nolock) on q.pageImpressionId=c.pageImpressionId
    WHERE (clientType in (@UiQueriesClientType, @WebserviceQueriesClientType))
    GROUP BY q.sessionId, q.searchTime
    DECLARE @SessionSizeByQuery TABLE (sessionId uniqueidentifier, NumSeconds int);
    INSERT INTO @SessionSizeByQuery
    SELECT sessionId, datediff(second, searchTime, maxClickTime) as NumSeconds 
    FROM @SessionExtentPerQueryToken
    DELETE FROM @SessionSizeByQuery WHERE NumSeconds < 0
    UPDATE @SessionSizeByQuery
    SET NumSeconds = @timeoutSessionSizeInSeconds WHERE NumSeconds > @timeoutSessionSizeInSeconds;
    DECLARE @TotalNumSessions int; 
    DECLARE @NumClickedSessions int; 
    DECLARE @NumNoClicksSessions int; 
    DECLARE @SumClickedSessionLengths int; 
    SELECT @TotalNumSessions = COUNT(distinct sessionId) FROM @QlogInReportingPeriod WHERE (clientType in (@UiQueriesClientType, @WebserviceQueriesClientType))
    DECLARE @NumAvailableSessionSizes int;
    SELECT @NumAvailableSessionSizes = COUNT(*) FROM @SessionSizeByQuery;
    IF ((@TotalNumSessions = 0) or (@NumAvailableSessionSizes = 0))
    BEGIN
        SET @SecondsPerQuerySessionAvg = 0;
        SET @SecondsPerQuerySessionSdv = 0;
    END
    ELSE        
    BEGIN
        SELECT @NumClickedSessions = COUNT(distinct sessionId),
               @SumClickedSessionLengths = SUM(NumSeconds) 
        FROM @SessionSizeByQuery;
        IF @NumClickedSessions = 0
        BEGIN
            SET @SecondsPerQuerySessionAvg = @timeoutSessionSizeInSeconds;
            SET @SecondsPerQuerySessionSdv = 0;
        END
        ELSE
        BEGIN
            SET @NumNoClicksSessions = @TotalNumSessions - @NumClickedSessions;
            SET @SecondsPerQuerySessionAvg = ((@SumClickedSessionLengths+0.0)/@TotalNumSessions) + @timeoutSessionSizeInSeconds*((@NumNoClicksSessions+0.0)/@TotalNumSessions);
            IF(@SecondsPerQuerySessionAvg is null)
               SET @SecondsPerQuerySessionAvg = 0;
            IF @TotalNumSessions = 1
            BEGIN
                SET @SecondsPerQuerySessionSdv = 0;
            END
            ELSE
            BEGIN
                SELECT @SecondsPerQuerySessionSdv = SQRT(SUM(POWER((NumSeconds-@SecondsPerQuerySessionAvg+0.0)/SQRT(@TotalNumSessions-1), 2)) +
                                                         POWER(@timeoutSessionSizeInSeconds-@SecondsPerQuerySessionAvg, 2)*(@TotalNumSessions-@NumClickedSessions+0.0)/(@TotalNumSessions-1))
                FROM @SessionSizeByQuery;
                IF(@SecondsPerQuerySessionSdv is null)
                   SET @SecondsPerQuerySessionSdv = 0;
            END;
        END;
    END;
    SELECT @NumPeopleQueries = COUNT(DISTINCT pageImpressionId) 
          FROM @QlogInReportingPeriod
          WHERE ((clientType in (@UiQueriesClientType, @WebserviceQueriesClientType)) AND (sourceId = @PeopleSourceId))          
    IF(@NumPeopleQueries is null)
            SET @NumPeopleQueries = 0;
    SELECT @NumSPQueries = COUNT(DISTINCT pageImpressionId)
          FROM @QlogInReportingPeriod
          WHERE ((clientType in (@UiQueriesClientType, @WebserviceQueriesClientType)) AND (sourceId = @SPSourceId))          
    IF(@NumSPQueries is null)
            SET @NumSPQueries = 0;
    SELECT @NumWebServiceQueries = COUNT(DISTINCT pageImpressionId)
          FROM @QlogInReportingPeriod
          WHERE clientType = @WebserviceQueriesClientType         
    IF(@NumWebServiceQueries is null)
            SET @NumWebServiceQueries = 0;
    SELECT @NumAlertsQueries = COUNT(DISTINCT pageImpressionId)
          FROM @QlogInReportingPeriod
          WHERE clientType = @AlertsQueriesClientType         
    IF(@NumAlertsQueries is null)
            SET @NumAlertsQueries = 0;
    SELECT @NumRSSQueries = COUNT(DISTINCT pageImpressionId)
          FROM @QlogInReportingPeriod
          WHERE clientType = @RSSQueriesClientType         
    IF(@NumRSSQueries is null)
            SET @NumRSSQueries = 0;
    SELECT @NumAdvancedQueries = COUNT(DISTINCT pageImpressionId)
          FROM @QlogInReportingPeriod
          WHERE advancedSearch != 0 
    IF(@NumAdvancedQueries is null)
        SET @NumAdvancedQueries = 0;
    SELECT
        @QueryLengthAvg as QueryLengthAvg,
        @QueryLengthSdv as QueryLengthSdv,
        @SecondsPerQuerySessionAvg as SecondsPerQuerySessionAvg,
        @SecondsPerQuerySessionSdv as SecondsPerQuerySessionSdv,
        @QueryTokensPerDayAvg as QueriesTokensPerDayAvg,
        @QueryTokensPerDaySdv as QueriesTokensPerDaySdv, 
        @QueryTypesPerDayAvg as QueriesTypesPerDayAvg,
        @QueryTypesPerDaySdv as QueriesTypesPerDaySdv,        
        @ClicksPerQueryTokenAvg as ClicksPerQueryTokenAvg,
        @ClicksPerQueryTokenSdv as ClicksPerQueryTokenSdv,
        @NumQueryTokens as NumQueryTokens,
        @NumQueryTypes as NumQueryTypes,
        @TotalNumSessions as NumSessions,
        @NumPeopleQueries as NumPeopleQueries,
        @NumSPQueries as NumSPQueries,
        @NumWebServiceQueries as NumWebServiceQueries,
        @NumAlertsQueries as NumAlertsQueries,
        @NumRSSQueries as NumRSSQueries,
        @NumAdvancedQueries as NumAdvancedQueries
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSqmSourcesInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSqmSourcesInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetSqmSourcesInfo
(
    @Interval int,
    @UiQueriesClientType int,
    @WebserviceQueriesClientType int    
)
WITH RECOMPILE
AS
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED
    SET NOCOUNT ON
    -- Define reporting period
    DECLARE @ReportingPeriodStart datetime
    DECLARE @ReportingPeriodEnd datetime
    SET @ReportingPeriodEnd = DATEADD(d, 0, DATEDIFF(d, 0, GETDATE()))
    SET @ReportingPeriodStart = DATEADD(DAY, -@Interval, @ReportingPeriodEnd)
    SELECT originalSourceId as SourceId, COUNT(DISTINCT pageImpressionId) as NumQueries
    FROM dbo.MSSQLogPageImpressionQuery with(nolock)
    WHERE ((searchTime>=@ReportingPeriodStart) and (searchTime<@ReportingPeriodEnd) and 
           (clientType in (@UiQueriesClientType, @WebserviceQueriesClientType)))
    GROUP BY originalSourceId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ReadSearchReportsData' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ReadSearchReportsData
GO
CREATE PROCEDURE dbo.proc_MSS_ReadSearchReportsData(
    @Day datetime,
    @ClicksBlockType int)
AS
BEGIN
set nocount on
set transaction isolation level read uncommitted
select q.queryString as QUERY, 
       (CAST( q.tenantId AS nvarchar(40))) as TENANTID, 
       cast(q.siteGuid as nvarchar(40)) as SITEGUID, 
       cast(q.originalSourceId as nvarchar(40)) as SOURCEID, 
       CAST(CASE WHEN c.cnt is null THEN 0 ELSE c.cnt END as bigint) as REPORTCLICKS,
       CAST(CASE WHEN r.cnt is null THEN 0 ELSE r.cnt END as bigint) as REPORTRESULTS
from dbo.MSSQLogPageImpressionQuery as q
left outer join 
    (select pageImpressionId, COUNT(*) as cnt from MSSQLogPageClick
     where clickType in (0, 3, 6, 7, 9, 10) 
     group by pageImpressionId
    ) as c on c.pageImpressionId = q.pageImpressionId
left outer join 
    (select pageImpressionId, COUNT(*) as cnt from dbo.MSSQLogPageImpressionResult where blockType = @ClicksBlockType group by pageImpressionId
    ) as r on r.pageImpressionId = q.pageImpressionId    
where q.searchTime >= @Day and q.searchTime < @Day + 1 and q.clientType = 2
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ReadSearchQueryRuleReportsData' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ReadSearchQueryRuleReportsData
GO
CREATE PROCEDURE dbo.proc_MSS_ReadSearchQueryRuleReportsData(
    @Day datetime,
    @BestBetsBlockType int)
AS
BEGIN
set nocount on
set transaction isolation level read uncommitted
select distinct
      cast(q.pageImpressionId as bigint) as IMPRESSIONID, 
      cast(q.tenantId as nvarchar(40)) as TENANTID, 
      cast(q.siteGuid as nvarchar(40)) as SITEGUID, 
      cast(q.originalSourceId as nvarchar(40)) as SOURCEID,
      cast(qr.queryRuleId as nvarchar(40)) as QUERYRULEID,
      (case when clk.blockType = @BestBetsBlockType then docs.url else N'' end) AS BBURL,
      cast(case when clk.blockType IS NULL then 0 else 1 end as bigint) as RULECLICKS
from dbo.MSSQLogPageImpressionQuery q
INNER JOIN dbo.MSSQLogPageImpressionQueryRule qr
ON q.pageImpressionId = qr.pageImpressionId
LEFT OUTER JOIN MSSQLogPageClick clk
ON q.pageImpressionId = clk.pageImpressionId and 
   clk.clickType in (0, 3, 6, 7, 9, 10)
LEFT OUTER JOIN MSSQLogPageImpressionResult res
ON clk.pageImpressionId = res.pageImpressionId AND
   clk.blockType = res.blockType AND
   clk.resultPosition = res.resultPosition
LEFT OUTER JOIN MSSQLogResultDocs docs
ON res.resultDocId = docs.resultDocId  
where q.searchTime >= @Day and q.searchTime < @Day + 1 and q.clientType = 2
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_GetDocId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_GetDocId
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_GetDocId
(
    @url nvarchar(1024),
    @urlHash int
)
AS
    SELECT 
        resultDocId 
    FROM 
        dbo.MSSQLogResultDocs 
    WITH (INDEX(IX_MSSQLogResultDocs_urlHash))
    WHERE 
        (urlHash = @urlHash) AND (url = @url)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_GetClickFrequenciesForUrl' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_GetClickFrequenciesForUrl
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_GetClickFrequenciesForUrl
 @docId int,
 @referenceDate DATETIME
AS
    DECLARE @weekAgo DATETIME
    DECLARE @monthAgo DATETIME
    SET @weekAgo = DATEADD(DAY, -7, @referenceDate)
    SET @monthAgo = DATEADD(DAY, -30, @referenceDate);    
    SELECT 
        COUNT(*) 
    FROM 
        dbo.MSSQLogPageClick
    JOIN
        dbo.MSSQLogPageImpressionResult
    ON
        dbo.MSSQLogPageImpressionResult.pageImpressionId = dbo.MSSQLogPageClick.pageImpressionId AND
        dbo.MSSQLogPageImpressionResult.blockType = dbo.MSSQLogPageClick.blockType AND
        dbo.MSSQLogPageImpressionResult.resultPosition = dbo.MSSQLogPageClick.resultPosition AND
        dbo.MSSQLogPageImpressionResult.subResultIndex = dbo.MSSQLogPageClick.subResultIndex
    WHERE
        dbo.MSSQLogPageImpressionResult.resultDocId = @docId AND
        clickTime >= @monthAgo AND
        dbo.MSSQLogPageClick.subResultIndex = 0
    UNION ALL
    SELECT 
        COUNT(*) 
    FROM 
        dbo.MSSQLogPageClick
    INNER JOIN
        dbo.MSSQLogPageImpressionResult
    ON
        dbo.MSSQLogPageImpressionResult.pageImpressionId = dbo.MSSQLogPageClick.pageImpressionId AND
        dbo.MSSQLogPageImpressionResult.blockType = dbo.MSSQLogPageClick.blockType AND
        dbo.MSSQLogPageImpressionResult.resultPosition = dbo.MSSQLogPageClick.resultPosition AND
        dbo.MSSQLogPageImpressionResult.subResultIndex = dbo.MSSQLogPageClick.subResultIndex
    WHERE
        dbo.MSSQLogPageImpressionResult.resultDocId = @docId AND
        clickTime >= @weekAgo AND
        dbo.MSSQLogPageClick.subResultIndex = 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_GetTopQueryStringsForUrl' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_GetTopQueryStringsForUrl
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_GetTopQueryStringsForUrl
 @docId int,
 @topCount int
AS
    SELECT TOP (@topCount) 
        queryString, COUNT(*) as frequency
    FROM
        dbo.MSSQLogPageImpressionResult as r
    INNER JOIN
        dbo.MSSQLogPageClick as c
    ON
        r.pageImpressionId = c.pageImpressionId AND
        r.blockType = c.blockType AND
        r.resultPosition = c.resultPosition AND
        r.subResultIndex = c.subResultIndex
    INNER JOIN
        dbo.MSSQLogPageImpressionQuery as q
    ON
        r.pageImpressionId = q.pageImpressionId
    WHERE 
        r.resultDocId = @docId AND
        r.subResultIndex = 0
    GROUP BY 
        queryHash, queryString
    ORDER BY 
        frequency DESC
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpsertAndRetrieveDocumentAlertInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpsertAndRetrieveDocumentAlertInfo
GO
CREATE PROCEDURE dbo.proc_MSS_UpsertAndRetrieveDocumentAlertInfo(
    @ID bigint,
    @ContentSignature binary(32),
    @SchemaSignature binary(32),
    @PartitionBucket smallint)
AS
BEGIN
    DECLARE @Now datetime2(2)
    DECLARE @Discovered datetime2(2)
    DECLARE @Modified datetime2(2)
    DECLARE @ContentSignatureOld binary(32)
    DECLARE @SchemaSignatureOld binary(32)
    SET @Now = GETUTCDATE()
    SET NOCOUNT ON
    SELECT
        @Discovered             = Discovered,
        @Modified               = Modified,
        @ContentSignatureOld    = ContentSignature,
        @SchemaSignatureOld     = SchemaSignature
    FROM dbo.MSSSearchAlertsDocumentInfo WHERE ID = @ID
    IF @@ROWCOUNT = 1
        BEGIN
            IF @ContentSignatureOld <> @ContentSignature
                BEGIN
                    IF @SchemaSignatureOld = @SchemaSignature
                        BEGIN
                            UPDATE
                                dbo.MSSSearchAlertsDocumentInfo
                            SET
                                ContentSignature = @ContentSignature,
                                Modified = @Now
                            WHERE
                                ID = @ID
                            SET @Modified = @Now
                        END
                    ELSE
                        BEGIN
                            UPDATE
                                dbo.MSSSearchAlertsDocumentInfo
                            SET
                                ContentSignature = @ContentSignature,
                                SchemaSignature = @SchemaSignature,
                                SchemaChanged = @Now
                            WHERE
                                ID = @ID
                        END
                END
        END
    ELSE
        BEGIN
            SET @Discovered = @Now
            SET @Modified = @Now
            INSERT INTO 
                dbo.MSSSearchAlertsDocumentInfo
            VALUES (
                @ID,
                @ContentSignature,
                @SchemaSignature,
                @PartitionBucket,
                @Discovered,
                @Modified,
                @Now
            )
        END
    SELECT @Discovered, @Modified
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ConfigureQLogRepartitioningIndexes' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ConfigureQLogRepartitioningIndexes
GO
CREATE PROCEDURE dbo.proc_MSS_ConfigureQLogRepartitioningIndexes
AS
BEGIN
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND name = N'IX_MSSQLogPageImpressionQuery_pageImpressionId') DROP INDEX [IX_MSSQLogPageImpressionQuery_pageImpressionId] ON [dbo].[MSSQLogPageImpressionQuery]
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND name = N'IX_MSSQLogPageImpressionQuery_searchTime') DROP INDEX [IX_MSSQLogPageImpressionQuery_searchTime] ON [dbo].[MSSQLogPageImpressionQuery]
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND name = N'IX_Query_Hash') DROP INDEX [IX_Query_Hash] ON [dbo].[MSSQLogPageImpressionQuery]
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionBlock') AND name = N'IX_MSSQLogPageImpressionBlock_pageImpressionId') DROP INDEX [IX_MSSQLogPageImpressionBlock_pageImpressionId] ON [dbo].[MSSQLogPageImpressionBlock]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionBlock') AND name = N'IX_MSSQLogPageImpressionBlock_Tmp_partitionBucket') CREATE NONCLUSTERED INDEX IX_MSSQLogPageImpressionBlock_Tmp_partitionBucket ON dbo.MSSQLogPageImpressionBlock([partitionBucket]) ON [PRIMARY]
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionResult') AND name = N'IX_MSSQLogPageImpressionResult_pageImpressionId') DROP INDEX [IX_MSSQLogPageImpressionResult_pageImpressionId] ON [dbo].[MSSQLogPageImpressionResult]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionResult') AND name = N'IX_MSSQLogPageImpressionResult_Tmp_partitionBucket') CREATE NONCLUSTERED INDEX IX_MSSQLogPageImpressionResult_Tmp_partitionBucket ON dbo.MSSQLogPageImpressionResult([partitionBucket]) ON [PRIMARY]
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageClick') AND name = N'IX_MSSQLogPageClick_pageImpressionId') DROP INDEX [IX_MSSQLogPageClick_pageImpressionId] ON [dbo].[MSSQLogPageClick]
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageClick') AND name = N'IX_MSSQLogPageImpressionQuery_clickTime') DROP INDEX [IX_MSSQLogPageImpressionQuery_clickTime] ON [dbo].[MSSQLogPageClick]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageClick') AND name = N'IX_MSSQLogPageClick_Tmp_partitionBucket') CREATE NONCLUSTERED INDEX IX_MSSQLogPageClick_Tmp_partitionBucket ON dbo.MSSQLogPageClick([partitionBucket]) ON [PRIMARY]
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogO14PageClick') AND name = N'IX_MSSQLogO14PageClick_searchTime') DROP INDEX [IX_MSSQLogO14PageClick_searchTime] ON [dbo].[MSSQLogO14PageClick]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogO14PageClick') AND name = N'IX_MSSQLogO14PageClick_Tmp_partitionBucket') CREATE NONCLUSTERED INDEX IX_MSSQLogO14PageClick_Tmp_partitionBucket ON dbo.MSSQLogO14PageClick([partitionBucket]) ON [PRIMARY]
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_resultDocId') DROP INDEX [IX_MSSQLogResultDocs_resultDocId] ON [dbo].[MSSQLogResultDocs]
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_urlHash') DROP INDEX [IX_MSSQLogResultDocs_urlHash] ON [dbo].[MSSQLogResultDocs]
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_lastReference') DROP INDEX [IX_MSSQLogResultDocs_lastReference] ON [dbo].[MSSQLogResultDocs]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_Tmp_partitionBucket') CREATE NONCLUSTERED INDEX IX_MSSQLogResultDocs_Tmp_partitionBucket ON dbo.MSSQLogResultDocs([partitionBucket]) ON [PRIMARY]
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQueryRule') AND name = N'IX_MSSQLogPageImpressionQueryRule_pageImpressionId') DROP INDEX [IX_MSSQLogPageImpressionQueryRule_pageImpressionId] ON [dbo].[MSSQLogPageImpressionQueryRule]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQueryRule') AND name = N'IX_MSSQLogPageImpressionQueryRule_Tmp_partitionBucket') CREATE NONCLUSTERED INDEX IX_MSSQLogPageImpressionQueryRule_Tmp_partitionBucket ON dbo.MSSQLogPageImpressionQueryRule([partitionBucket]) ON [PRIMARY]
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ConfigureQLogNormalIndexes' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ConfigureQLogNormalIndexes
GO
CREATE PROCEDURE dbo.proc_MSS_ConfigureQLogNormalIndexes
AS
BEGIN
    DECLARE @DupPageImpressions TABLE (pageImpressionId bigint NOT NULL PRIMARY KEY (pageImpressionId))
    DECLARE @Dups bit = 0
    BEGIN TRY
        IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND name = N'IX_MSSQLogPageImpressionQuery_pageImpressionId') CREATE UNIQUE CLUSTERED INDEX IX_MSSQLogPageImpressionQuery_pageImpressionId ON dbo.MSSQLogPageImpressionQuery([pageImpressionId]) ON [PRIMARY]
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 1505
        BEGIN
            SET @Dups = 1
            -- should not happen. but to unblock - delete duplicated entries
            IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND name = N'IX_MSSQLogPageImpressionQuery_Tmp_pageImpressionId') CREATE CLUSTERED INDEX IX_MSSQLogPageImpressionQuery_Tmp_pageImpressionId ON dbo.MSSQLogPageImpressionQuery([pageImpressionId]) ON [PRIMARY]
            INSERT INTO @DupPageImpressions SELECT pageImpressionId FROM MSSQLogPageImpressionQuery GROUP BY pageImpressionId HAVING COUNT(*) > 1
            DELETE FROM MSSQLogPageImpressionQuery WHERE pageImpressionId IN (SELECT * FROM @DupPageImpressions)
            IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND name = N'IX_MSSQLogPageImpressionQuery_Tmp_pageImpressionId') DROP INDEX [IX_MSSQLogPageImpressionQuery_Tmp_pageImpressionId] ON [dbo].[MSSQLogPageImpressionQuery]
            IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND name = N'IX_MSSQLogPageImpressionQuery_pageImpressionId') CREATE UNIQUE CLUSTERED INDEX IX_MSSQLogPageImpressionQuery_pageImpressionId ON dbo.MSSQLogPageImpressionQuery([pageImpressionId]) ON [PRIMARY]
        END
        ELSE
        BEGIN
            DECLARE @errmsg1 nvarchar(4000)
            DECLARE @errsev1 int
            DECLARE @errstate1 int
            SELECT @errmsg1 = ERROR_MESSAGE()
            SELECT @errsev1 = ERROR_SEVERITY()
            SELECT @errstate1 = ERROR_STATE()
            RAISERROR (@errmsg1, @errsev1, @errstate1)
        END
    END CATCH
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND name = N'IX_MSSQLogPageImpressionQuery_searchTime') CREATE NONCLUSTERED INDEX IX_MSSQLogPageImpressionQuery_searchTime ON dbo.MSSQLogPageImpressionQuery([searchTime]) ON [PRIMARY]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQuery') AND name = N'IX_Query_Hash') CREATE NONCLUSTERED INDEX IX_Query_Hash ON dbo.MSSQLogPageImpressionQuery([queryHash], [siteGuid], [webGuid], [tenantId], [originalSourceId])
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionBlock') AND name = N'IX_MSSQLogPageImpressionBlock_Tmp_partitionBucket') DROP INDEX [IX_MSSQLogPageImpressionBlock_Tmp_partitionBucket] ON [dbo].[MSSQLogPageImpressionBlock]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionBlock') AND name = N'IX_MSSQLogPageImpressionBlock_pageImpressionId') CREATE CLUSTERED INDEX IX_MSSQLogPageImpressionBlock_pageImpressionId ON dbo.MSSQLogPageImpressionBlock([pageImpressionId]) ON [PRIMARY]
    IF @Dups = 1
    BEGIN
        DELETE FROM MSSQLogPageImpressionBlock WHERE pageImpressionId IN (SELECT * FROM @DupPageImpressions)
    END
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionResult') AND name = N'IX_MSSQLogPageImpressionResult_Tmp_partitionBucket') DROP INDEX [IX_MSSQLogPageImpressionResult_Tmp_partitionBucket] ON [dbo].[MSSQLogPageImpressionResult]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionResult') AND name = N'IX_MSSQLogPageImpressionResult_pageImpressionId') CREATE CLUSTERED INDEX IX_MSSQLogPageImpressionResult_pageImpressionId ON dbo.MSSQLogPageImpressionResult([pageImpressionId], [resultDocId]) ON [PRIMARY]
    IF @Dups = 1
    BEGIN
        DELETE FROM MSSQLogPageImpressionResult WHERE pageImpressionId IN (SELECT * FROM @DupPageImpressions)
    END
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageClick') AND name = N'IX_MSSQLogPageClick_Tmp_partitionBucket') DROP INDEX [IX_MSSQLogPageClick_Tmp_partitionBucket] ON [dbo].[MSSQLogPageClick]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageClick') AND name = N'IX_MSSQLogPageClick_pageImpressionId') CREATE CLUSTERED INDEX IX_MSSQLogPageClick_pageImpressionId ON dbo.MSSQLogPageClick([pageImpressionId],[blockType]) ON [PRIMARY]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageClick') AND name = N'IX_MSSQLogPageImpressionQuery_clickTime') CREATE NONCLUSTERED INDEX IX_MSSQLogPageImpressionQuery_clickTime ON dbo.MSSQLogPageClick([clickTime]) ON [PRIMARY]
    IF @Dups = 1
    BEGIN
        DELETE FROM MSSQLogPageClick WHERE pageImpressionId IN (SELECT * FROM @DupPageImpressions)
    END
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQueryRule') AND name = N'IX_MSSQLogPageImpressionQueryRule_Tmp_partitionBucket') DROP INDEX [IX_MSSQLogPageImpressionQueryRule_Tmp_partitionBucket] ON [dbo].[MSSQLogPageImpressionQueryRule]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPageImpressionQueryRule') AND name = N'IX_MSSQLogPageImpressionQueryRule_pageImpressionId') CREATE CLUSTERED INDEX IX_MSSQLogPageImpressionQueryRule_pageImpressionId ON dbo.MSSQLogPageImpressionQueryRule([pageImpressionId]) ON [PRIMARY]
    IF @Dups = 1
    BEGIN
        DELETE FROM MSSQLogPageImpressionQueryRule WHERE pageImpressionId IN (SELECT * FROM @DupPageImpressions)
    END
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogO14PageClick') AND name = N'IX_MSSQLogO14PageClick_Tmp_partitionBucket') DROP INDEX [IX_MSSQLogO14PageClick_Tmp_partitionBucket] ON [dbo].[MSSQLogO14PageClick]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogO14PageClick') AND name = N'IX_MSSQLogO14PageClick_searchTime') CREATE CLUSTERED INDEX IX_MSSQLogO14PageClick_searchTime ON dbo.MSSQLogO14PageClick([searchTime]) ON [PRIMARY]
    IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_Tmp_partitionBucket') DROP INDEX [IX_MSSQLogResultDocs_Tmp_partitionBucket] ON [dbo].[MSSQLogResultDocs]
    BEGIN TRY
        IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_resultDocId') CREATE UNIQUE CLUSTERED INDEX IX_MSSQLogResultDocs_resultDocId ON dbo.MSSQLogResultDocs([resultDocId]) ON [PRIMARY]
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 1505
        BEGIN
            -- should not happen. but to unblock - delete duplicated entries
            IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_Tmp_resultDocId') CREATE CLUSTERED INDEX IX_MSSQLogResultDocs_Tmp_resultDocId ON dbo.MSSQLogResultDocs([resultDocId]) ON [PRIMARY]
            DELETE FROM MSSQLogResultDocs WHERE resultDocId IN (SELECT resultDocId FROM MSSQLogResultDocs GROUP BY resultDocId HAVING COUNT(*) > 1)
            IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_Tmp_resultDocId') DROP INDEX [IX_MSSQLogResultDocs_Tmp_resultDocId] ON [dbo].[MSSQLogResultDocs]
            IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_resultDocId') CREATE UNIQUE CLUSTERED INDEX IX_MSSQLogResultDocs_resultDocId ON dbo.MSSQLogResultDocs([resultDocId]) ON [PRIMARY]
        END
        ELSE
        BEGIN
            DECLARE @errmsg2 nvarchar(4000)
            DECLARE @errsev2 int
            DECLARE @errstate2 int
            SELECT @errmsg2 = ERROR_MESSAGE()
            SELECT @errsev2 = ERROR_SEVERITY()
            SELECT @errstate2 = ERROR_STATE()
            RAISERROR (@errmsg2, @errsev2, @errstate2)
        END
    END CATCH
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_urlHash') CREATE NONCLUSTERED INDEX IX_MSSQLogResultDocs_urlHash ON dbo.MSSQLogResultDocs([urlHash]) ON [PRIMARY]
    IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogResultDocs') AND name = N'IX_MSSQLogResultDocs_lastReference') CREATE NONCLUSTERED INDEX IX_MSSQLogResultDocs_lastReference ON dbo.MSSQLogResultDocs([lastReference]) ON [PRIMARY]
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_GetMaxDocId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_GetMaxDocId
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_GetMaxDocId
AS
BEGIN
	SELECT MAX(resultDocId) FROM MSSQLogResultDocs WITH (NOLOCK)
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_PurgeDeletedSearchAnalyticsDocumentsBatch' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_PurgeDeletedSearchAnalyticsDocumentsBatch
GO
CREATE PROCEDURE dbo.proc_MSS_PurgeDeletedSearchAnalyticsDocumentsBatch(
    @MaxRuntimeSeconds int,
    @BatchSize bigint,
    @SleepMSecondsBetweenBatch int)
AS
BEGIN
    DECLARE @DeleteOlderThan datetime2
    DECLARE @ItemsDeleted bigint
    DECLARE @ProcedureEndTime datetime2
    DECLARE @SleepAmountBetweenBatch datetime
    DECLARE @TotalItemsDeleted bigint
    SET NOCOUNT ON
    SET DEADLOCK_PRIORITY LOW
    SET @ProcedureEndTime = DATEADD(second, @MaxRuntimeSeconds, SYSUTCDATETIME())
    SET @SleepAmountBetweenBatch = DATEADD(millisecond, @SleepMSecondsBetweenBatch, CONVERT(DATETIME, 0))
    SET @ItemsDeleted = @BatchSize
    SET @TotalItemsDeleted = 0
    SET @DeleteOlderThan = (SELECT IncrementalStart FROM dbo.MSSSearchAnalyticsTimestamps)
    IF (@DeleteOlderThan IS NOT NULL)
        BEGIN
            WHILE (@ItemsDeleted = @BatchSize AND @ProcedureEndTime > SYSUTCDATETIME())
            BEGIN
                BEGIN TRANSACTION
                    DELETE TOP(@BatchSize)
                        dbo.MSSSearchAnalytics
                    FROM
                        dbo.MSSSearchAnalytics
                    WITH(ROWLOCK, INDEX(IX_MSSSearchAnalytics_Timestamp))
                    WHERE
                        Timestamp <  @DeleteOlderThan AND
                        DeleteFlag = '1'
                    SET @ItemsDeleted = @@ROWCOUNT
                    SET @TotalItemsDeleted = @TotalItemsDeleted + @ItemsDeleted
                COMMIT TRANSACTION
                IF (@ItemsDeleted = @BatchSize AND @SleepMSecondsBetweenBatch > 0)
                    BEGIN
                        WAITFOR DELAY @SleepAmountBetweenBatch
                    END
            END
        END
    SELECT @TotalItemsDeleted
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryTermsForUser' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryTermsForUser
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryTermsForUser(
    @UserName nvarchar(256),
    @TenantId uniqueidentifier,
    @StartTime datetime)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT searchTime, queryString
    FROM
        dbo.MSSQLogPageImpressionQuery
    WITH
        (NOLOCK)
    WHERE
        userName = @UserName AND
        tenantId = @TenantId AND
        searchTime > @StartTime
END
GO
go
