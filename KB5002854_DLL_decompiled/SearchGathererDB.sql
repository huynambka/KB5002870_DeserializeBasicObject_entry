-- This file was machine generated on __DATE__ __TIME__
/*
	Copyright (c) Microsoft Corporation.  All rights reserved.
*/
--
--  File: SearchGathererDB.sql
--
--  Defines the SQL schema for the Search
--  Gatherer database.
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
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBatchHistory') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSBatchHistory (
    [BatchID]   [bigint] IDENTITY (1, 1) NOT NULL ,
    [CrawlID]   [int] NOT NULL ,
    [Stamp]     [datetime] NOT NULL CONSTRAINT [DF_MSSBatchHistory_Stamp] DEFAULT (GetUTCDate()),
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSBatchHistory') AND name = N'IX_MSSBatchHistory') CREATE CLUSTERED INDEX IX_MSSBatchHistory ON dbo.MSSBatchHistory([CrawlID],[Stamp]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawlDeletedURL') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawlDeletedURL (
    [URLID]             [bigint] NOT NULL IDENTITY (1, 1),
    [PartitionID]       [int] NOT NULL,
    [DocID]             [int] NULL,
    [CrawlID]           [int] NOT NULL,
    [AccessURL]         [nvarchar] (4000) COLLATE Latin1_General_CS_AS_KS_WS NOT NULL,
    [AccessHash]        [int] NOT NULL,
    [SPOIndexTypeName]  [nvarchar] (80) NULL,
    [TenantID]          [uniqueidentifier] NULL,
    [EndPathFlag]       [tinyint] NULL,
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlDeletedURL') AND name = N'IX_MSSCrawlDeletedURL_URLID') CREATE UNIQUE CLUSTERED INDEX IX_MSSCrawlDeletedURL_URLID ON dbo.MSSCrawlDeletedURL([URLID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlDeletedURL') AND name = N'IX_MSSCrawlDeletedURL_AccessHash') CREATE  INDEX IX_MSSCrawlDeletedURL_AccessHash ON dbo.MSSCrawlDeletedURL([AccessHash]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlDeletedURL') AND name = N'IX_MSSCrawlDeletedURL_CrawlID') CREATE  INDEX IX_MSSCrawlDeletedURL_CrawlID ON dbo.MSSCrawlDeletedURL([CrawlID]) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlDeletedURL_AccessHash') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlDeletedURL_AccessHash
GO
CREATE FUNCTION dbo.TVF_MSSCrawlDeletedURL_AccessHash
(
    @AccessHash int,
    @AccessURL nvarchar(4000),
    @PartitionID int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlDeletedURL WITH (INDEX=IX_MSSCrawlDeletedURL_AccessHash, FORCESEEK)
    WHERE
        AccessHash = @AccessHash AND
        AccessURL = @AccessURL AND
        PartitionID/256 = @PartitionID/256
GO        
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlDeletedURL_CrawlID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlDeletedURL_CrawlID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlDeletedURL_CrawlID
(
    @CrawlID int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlDeletedURL WITH (INDEX=IX_MSSCrawlDeletedURL_CrawlID, FORCESEEK)
    WHERE
        CrawlID = @CrawlID
GO        
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlDeletedURL_URLID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlDeletedURL_URLID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlDeletedURL_URLID
(
    @URLID bigint
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlDeletedURL WITH (INDEX=IX_MSSCrawlDeletedURL_URLID, FORCESEEK)
    WHERE
        URLID = @URLID
GO        
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawlHostList') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawlHostList (
    [HostID]        [int] NOT NULL CONSTRAINT [DF_MSSCrawlHostList_HostID] DEFAULT ((0)),
    [SuccessCount]  [int] NOT NULL CONSTRAINT [DF_MSSCrawlHostList_SuccessCount] DEFAULT ((0)),
    [ErrorCount]    [int] NOT NULL CONSTRAINT [DF_MSSCrawlHostList_ErrorCount] DEFAULT ((0)),
    [WarningCount]  [int] NOT NULL CONSTRAINT [DF_MSSCrawlHostList_WarningCount] DEFAULT ((0)),
    [DeleteCount]   [int] NOT NULL CONSTRAINT [DF_MSSCrawlHostList_DeleteCount] DEFAULT ((0)),
    [LevelHighErrorCount] [int] NOT NULL CONSTRAINT [DF_MSSCrawlHostList_LevelHighErrorCount] DEFAULT ((0)),
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSCrawlHostList') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSCrawlHostList DROP CONSTRAINT PK_MSSCrawlHostList END ALTER TABLE dbo.MSSCrawlHostList WITH NOCHECK ADD CONSTRAINT PK_MSSCrawlHostList PRIMARY KEY  CLUSTERED ([HostID]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawlQueue') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawlQueue (
    [SeqID]             [bigint] IDENTITY(1,1) NOT NULL,
    [PartitionID]       [int] NOT NULL,
    [DocID]             [int] NOT NULL,
    [ComponentID]       [int] NULL,
    [CrawlID]           [int] NOT NULL,
    [StartAddressID]    [int] NOT NULL,
    [ContentSourceID]   [int] NOT NULL,
    [TransactionType]   [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlQueue_TransactionType] DEFAULT ((1)),
    [Scope]             [tinyint] NOT NULL,
    [TransactionFlags]  [int] NOT NULL,
    [HostDepth]         [int] NOT NULL,
    [EnumerationDepth]  [int] NOT NULL,
    [SourceDocID]       [int] NOT NULL CONSTRAINT [DF_MSSCrawlQueue_SourceDocID] DEFAULT ((0)),
    [BatchID]           [bigint] NOT NULL CONSTRAINT [DF_MSSCrawlQueue_AcquiredID] DEFAULT ((0)),
    [HostID]            [int] NOT NULL,
    [DeleteReason]      [tinyint] NULL,
    [ExclusionReason]   [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlQueue_ExclusionReason]  DEFAULT ((0)),
    [MiniCrawlID]       [int] NOT NULL CONSTRAINT [DF_MSSCrawlQueue_MiniCrawlID]  DEFAULT ((0)),
    [CachedBlob]        [varbinary](MAX) NULL,
    [LastCrawlID]       AS ( CASE WHEN CrawlID > MiniCrawlID THEN CrawlID ELSE MiniCrawlID END) PERSISTED,
    [TimeInsertedInLinksTable]   [datetime] CONSTRAINT [DF_MSSCrawlQueue_TimeInsertedInLinks]  DEFAULT GetUTCDate(),
    [TimeInsertedInQueue]       [datetime] CONSTRAINT [DF_MSSCrawlQueue_TimeInsertedInQueue]  DEFAULT GetUTCDate(),
    [ChangeTime]        [bigint] NULL
) ON [PRIMARY]
GO
sp_tableoption 'MSSCrawlQueue', 'large value types out of row', 'ON'
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlQueue') AND name = N'IX_MSSCrawlQueue_SeqID') CREATE UNIQUE CLUSTERED INDEX IX_MSSCrawlQueue_SeqID ON dbo.MSSCrawlQueue([SeqID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlQueue') AND name = N'IX_MSSCrawlQueue_DocID') CREATE UNIQUE INDEX IX_MSSCrawlQueue_DocID ON dbo.MSSCrawlQueue([DocID], [LastCrawlID], [TransactionType], [Scope], [TransactionFlags]) WITH (IGNORE_DUP_KEY = ON) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlQueue') AND name = N'IX_MSSCrawlQueue_ComponentID') CREATE  INDEX IX_MSSCrawlQueue_ComponentID ON dbo.MSSCrawlQueue([ComponentID]) INCLUDE ([BatchID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlQueue') AND name = N'IX_MSSCrawlQueue_CrawlID') CREATE  INDEX IX_MSSCrawlQueue_CrawlID ON dbo.MSSCrawlQueue([CrawlID], [BatchID]) INCLUDE ([ComponentID], [HostID]) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlQueue_SeqID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlQueue_SeqID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlQueue_SeqID
(
    @SeqID bigint
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlQueue WITH (INDEX=IX_MSSCrawlQueue_SeqID, FORCESEEK)
    WHERE
        SeqID = @SeqID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlQueue_CrawlID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlQueue_CrawlID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlQueue_CrawlID
(
    @CrawlID int
)
RETURNS TABLE AS RETURN
SELECT
    *
FROM
    MSSCrawlQueue WITH (INDEX=IX_MSSCrawlQueue_CrawlID, FORCESEEK)
WHERE
    CrawlID = @CrawlID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlQueue_CrawlID_Nolock') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlQueue_CrawlID_Nolock
GO
CREATE FUNCTION dbo.TVF_MSSCrawlQueue_CrawlID_Nolock
(
    @CrawlID int
)
RETURNS TABLE AS RETURN
SELECT
    *
FROM
    MSSCrawlQueue WITH (NOLOCK, INDEX=IX_MSSCrawlQueue_CrawlID, FORCESEEK)
WHERE
    CrawlID = @CrawlID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlQueue_CrawlID_BatchID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlQueue_CrawlID_BatchID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlQueue_CrawlID_BatchID
(
    @CrawlID int,
    @BatchID bigint
)
RETURNS TABLE AS RETURN
SELECT
    *
FROM
    MSSCrawlQueue WITH (INDEX=IX_MSSCrawlQueue_CrawlID, FORCESEEK)
WHERE
    CrawlID = @CrawlID AND
    BatchID = @BatchID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlQueue_DocID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlQueue_DocID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlQueue_DocID
(
    @DocID int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlQueue WITH (INDEX=IX_MSSCrawlQueue_DocID, FORCESEEK)
    WHERE
        DocID = @DocID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlQueue_DocID_ComponentID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlQueue_DocID_ComponentID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlQueue_DocID_ComponentID
(
    @DocID int,
    @ComponentID int
)
RETURNS TABLE AS RETURN
    SELECT TOP 1
        DocID
    FROM
        MSSCrawlQueue WITH (INDEX=IX_MSSCrawlQueue_DocID, FORCESEEK)
    WHERE
        DocID = @DocID AND
        ComponentID = @ComponentID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlQueue_ComponentID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlQueue_ComponentID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlQueue_ComponentID
(
    @ComponentID int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlQueue WITH (INDEX=IX_MSSCrawlQueue_ComponentID, FORCESEEK)
    WHERE
        ComponentID = @ComponentID
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawlPostponedQueue') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawlPostponedQueue (
    [PartitionID]       [int] NOT NULL,
    [DocID]             [int] NOT NULL,
    [StartAddressID]    [int] NOT NULL,
    [ContentSourceID]   [int] NOT NULL,
    [TransactionType]   [tinyint] NOT NULL,
    [Scope]             [tinyint] NOT NULL,
    [TransactionFlags]  [int] NOT NULL,
    [HostDepth]         [int] NOT NULL,
    [EnumerationDepth]  [int] NOT NULL,
    [SourceDocID]       [int] NOT NULL,
    [HostID]            [int] NOT NULL,
    [DeleteReason]      [tinyint] NULL,
    [ExclusionReason]   [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlPostponedQueue_ExclusionReason]  DEFAULT ((0)),
    [CachedBlob]        [varbinary](MAX) NULL,
) ON [PRIMARY]
GO
sp_tableoption 'MSSCrawlPostponedQueue', 'large value types out of row', 'ON'
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlPostponedQueue') AND name = N'IX_MSSCrawlPostponedQueue_ContentSourceID') CREATE CLUSTERED INDEX IX_MSSCrawlPostponedQueue_ContentSourceID ON dbo.MSSCrawlPostponedQueue([ContentSourceID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlPostponedQueue') AND name = N'IX_MSSCrawlPostponedQueue_DocID') CREATE  INDEX IX_MSSCrawlPostponedQueue_DocID ON dbo.MSSCrawlPostponedQueue([DocID]) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlPostponedQueue_ContentSourceID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlPostponedQueue_ContentSourceID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlPostponedQueue_ContentSourceID
(
    @ContentSourceID int
)
RETURNS TABLE AS RETURN
    SELECT 
        * 
    FROM
        MSSCrawlPostponedQueue WITH (INDEX=IX_MSSCrawlPostponedQueue_ContentSourceID, FORCESEEK)
    WHERE
        ContentSourceID = @ContentSourceID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlPostponedQueue_DocID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlPostponedQueue_DocID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlPostponedQueue_DocID
(
    @DocID int
)
RETURNS TABLE AS RETURN
    SELECT 
        * 
    FROM
        MSSCrawlPostponedQueue WITH (INDEX=IX_MSSCrawlPostponedQueue_DocID, FORCESEEK)
    WHERE
        DocID = @DocID
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawlURL') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawlURL (
    [PartitionID]           [int] NOT NULL,
    [DocID]                 [int] NOT NULL,
    [StartAddressID]        [int] NOT NULL,
    [ContentSourceID]       [int] NOT NULL,
    [HostID]                [int] NOT NULL,
    [CrawlID]               [int] NOT NULL,
    [SecurityUpdateCrawlID] [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_SecurityUpdateCrawlID]  DEFAULT ((0)),
    [CommitCrawlID]         [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_CommitCrawlID] DEFAULT ((0)),
    [FirstCrawlID]          [int] NOT NULL,
    [DeletePending]         [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_DeletePending] DEFAULT ((0)),
    [AccessURL]             [nvarchar](4000) COLLATE Latin1_General_CS_AS_KS_WS NOT NULL,
    [AccessHash]            [int] NOT NULL,
    [CompactURL]            [nvarchar](80) NULL,
    [CompactHash]           [int] NULL CONSTRAINT [DF_MSSCrawlURL_CompactHash] DEFAULT ((0)),
    [TransactionFlags]      [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_TransactionFlags] DEFAULT ((0)),
    [HostDepth]             [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_HostDepth] DEFAULT ((0)),
    [EnumerationDepth]      [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_EnumerationDepth] DEFAULT ((0)),
    [ParentDocID]           [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_ParentDocID] DEFAULT ((0)),
    [ParentHostID]          [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_ParentHostID]  DEFAULT ((0)),
    [ParentSeqID]           [bigint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_ParentSeqID] DEFAULT ((0)),
    [ChangeLogCookie]       [varbinary](8000) NULL,
    [ChangeLogCookieEnd]    [varbinary](8000) NULL,
    [ChangeLogCookieType]   [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_ChangeLogCookieType] DEFAULT ((0)),
    [IndexType]             [bit] NOT NULL CONSTRAINT [DF_MSSCrawlURL_IndexType] DEFAULT ((0)),
    [MD5]                   [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_MD5] DEFAULT ((0)),
    [PropMD5]               [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_PropMD5] DEFAULT ((0)),
    [LastModifiedTime]      [bigint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_LastModifiedTime] DEFAULT ((0)),
    [FolderDelCount]        [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_FolderDelCount] DEFAULT ((0)),
    [EndPathFlag]           [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_EndPathFlag] DEFAULT ((0)),
    [CrawlScope]            [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_CrawlScope] DEFAULT ((0)),
    [IsCachedSecurityCrawl] [bit] NOT NULL CONSTRAINT [DF_MSSCrawlURL_IsCachedSecurityCrawl]  DEFAULT ((0)),
    [SecurityID]            [nvarchar] (40) NULL ,
    [PHFlags]               [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_PHFlags]  DEFAULT ((0)),
    [RetryCount]            [smallint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_RETRYCOUNT] DEFAULT ((0)),
    [DelayRetryCount]       [smallint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_DelayRetryCount] DEFAULT ((0)),
    [IncludeInIncCrawl]     [bit] NOT NULL CONSTRAINT DF_MSSCrawlURL_IncludeInIncCrawl DEFAULT ((0)),
    [IncludeInSecCrawl]     [bit] NOT NULL CONSTRAINT DF_MSSCrawlURL_IncludeInSecCrawl DEFAULT ((0)),
    [IncludeInMiniCrawl]    [bit] NOT NULL CONSTRAINT DF_MSSCrawlURL_IncludeInMiniCrawl DEFAULT ((0)),
    [RefreshBucket]         [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_RefreshFrequency] DEFAULT ((0)),
    [RefreshPromoteCount]   [smallint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_RefreshPromoteCount] DEFAULT ((0)),
    [RefreshNextTime]       [datetime] NULL,
    [ErrorID]               [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_ErrorID] DEFAULT ((0)),
    [ErrorLevel]            [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_ErrorLevel] DEFAULT ((0)),
    [ErrorCount]            [smallint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_ErrorCount] DEFAULT ((0)),
    [ErrorDeleteCount]      [smallint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_ErrorDeleteCount]  DEFAULT ((0)),
    [FirstErrorTime]        [datetime] NULL,
    [FirstErrorDeleteTime]  [datetime] NULL,
    [SecurityUpdateErrorID] [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_SecurityUpdateErrorID]  DEFAULT ((0)),
    [LogLevel]              [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_LogLevel]  DEFAULT ((0)),     
    [SDHash]                [varbinary] (32) NULL,
    [AccessHash256]         [varbinary] (32) NULL,
    [CommitSecurityCrawlID]     [int] NOT NULL CONSTRAINT [DF_MSSCrawlURL_CommitSecurityCrawlID] DEFAULT ((0)),
    [IncludeInIncCrawlAsDelete] [bit] NOT NULL CONSTRAINT [DF_MSSCrawlURL_IncludeInIncCrawlAsDelete] DEFAULT ((0)),
    [TenantID]              [uniqueidentifier] NOT NULL CONSTRAINT [DF_MSSCrawlURL_TenantID]  DEFAULT ((0x0000000000000000)),
    [SPOIndexTypeName]      [nvarchar] (80) NULL,
    [SecurityUpdateErrorCount]  [smallint] NOT NULL CONSTRAINT [DF_MSSCrawlURL_SecurityUpdateErrorCount] DEFAULT ((0)),
    [SCSClientID]      [nvarchar] (64) NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlURL') AND name = N'IX_MSSCrawlURL_DocID') CREATE UNIQUE CLUSTERED INDEX IX_MSSCrawlURL_DocID ON dbo.MSSCrawlURL([DocID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlURL') AND name = N'IX_MSSCrawlURL_AccessHash') CREATE  INDEX IX_MSSCrawlURL_AccessHash ON dbo.MSSCrawlURL([AccessHash]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlURL') AND name = N'IX_MSSCrawlURL_CompactHash') CREATE  INDEX IX_MSSCrawlURL_CompactHash ON dbo.MSSCrawlURL([CompactHash]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlURL') AND name = N'IX_MSSCrawlURL_ParentDocID') CREATE  INDEX IX_MSSCrawlURL_ParentDocID ON dbo.MSSCrawlURL([ParentDocID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlURL') AND name = N'IX_MSSCrawlURL_ContentSourceID') CREATE  INDEX IX_MSSCrawlURL_ContentSourceID ON dbo.MSSCrawlURL([ContentSourceID]) INCLUDE ([StartAddressID],[IncludeInIncCrawl],[IncludeInSecCrawl],[IncludeInMiniCrawl],[IncludeInIncCrawlAsDelete],[RefreshNextTime]) ON [PRIMARY]
GO
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlURL_DocID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlURL_DocID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlURL_DocID
(
    @DocID int
)
RETURNS TABLE AS RETURN
    SELECT
    *
FROM
    MSSCrawlURL WITH (INDEX=IX_MSSCrawlURL_DocID, FORCESEEK)
WHERE
    DocID = @DocID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlURL_ContentSourceID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlURL_ContentSourceID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlURL_ContentSourceID
(
    @ContentSourceID int
)
RETURNS TABLE AS RETURN
    SELECT
    *
FROM
    MSSCrawlURL WITH (INDEX=IX_MSSCrawlURL_ContentSourceID, FORCESEEK)
WHERE
    ContentSourceID = @ContentSourceID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlURL_AccessHash') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlURL_AccessHash
GO
CREATE FUNCTION dbo.TVF_MSSCrawlURL_AccessHash
(
    @AccessHash int,
    @AccessURL nvarchar(4000),
    @PartitionID int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlURL WITH (INDEX=IX_MSSCrawlURL_AccessHash, FORCESEEK)
    WHERE
        AccessHash = @AccessHash AND
        AccessURL = @AccessURL AND
        PartitionID/256 = @PartitionID/256 AND
        DeletePending = 0
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlURL_CompactHash') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlURL_CompactHash
GO
CREATE FUNCTION dbo.TVF_MSSCrawlURL_CompactHash
(
    @CompactHash int,
    @CompactURL nvarchar(80),
    @PartitionID int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlURL WITH (INDEX=IX_MSSCrawlURL_CompactHash, FORCESEEK)
    WHERE
        CompactHash = @CompactHash AND
        CompactURL = @CompactURL AND
        PartitionID/256 = @PartitionID/256 AND
        DeletePending = 0
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlURL_ParentDocID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlURL_ParentDocID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlURL_ParentDocID
(
    @ParentDocID int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlURL WITH (INDEX=IX_MSSCrawlURL_ParentDocID, FORCESEEK)
    WHERE
        ParentDocID = @ParentDocID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlURL_ParentDocID_Nolock') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlURL_ParentDocID_Nolock
GO
CREATE FUNCTION dbo.TVF_MSSCrawlURL_ParentDocID_Nolock
(
    @ParentDocID int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlURL WITH (NOLOCK, INDEX=IX_MSSCrawlURL_ParentDocID, FORCESEEK)
    WHERE
        ParentDocID = @ParentDocID
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawlURLLog') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawlURLLog (
    [PartitionID]           [int] NOT NULL ,
    [DocID]                 [int] NULL ,
    [AccessURL]             [nvarchar](4000) NOT NULL,
    [AccessHash]            [int] NOT NULL,
    [CrawlID]               [int] NULL ,
    [ErrorID]               [int] NULL ,
    [ErrorLevel]            [tinyint] NOT NULL,
    [ErrorDesc]             [nvarchar](512) NULL,
    [LogTime]               [datetime] NULL,
    [LogLevel]              [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlURLLog_LogLevel]  DEFAULT ((0)),     
    [ErrorCount]            [smallint] NOT NULL CONSTRAINT [DF_MSSCrawlURLLog_ErrorCount]  DEFAULT ((0)),
    [ErrorDeleteCount]      [smallint] NOT NULL CONSTRAINT [DF_MSSCrawlURLLog_ErrorDeleteCount]  DEFAULT ((0)),
    [FirstErrorTime]        [datetime] NULL,
    [FirstErrorDeleteTime]  [datetime] NULL,
    [ContentSourceID]       [int] NULL,
    [StartAddressID]        [int] NULL,
    [ParentDocID]           [int] NULL,
    [TransactionFlags]      [int] NULL,
    [CrawlScope]            [tinyint] NULL ,
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlURLLog') AND name = N'IX_MSSCrawlURLLog_CrawlID') CREATE CLUSTERED INDEX IX_MSSCrawlURLLog_CrawlID ON dbo.MSSCrawlURLLog([CrawlID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSDocIDsDeleted') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSDocIDsDeleted (
    [DocID] [int] NOT NULL,
    [DeletedTime] [datetime] NOT NULL,
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSDocIDsDeleted') AND name = N'IX_MSSDocIDsDeleted_DocID') CREATE UNIQUE CLUSTERED INDEX IX_MSSDocIDsDeleted_DocID ON dbo.MSSDocIDsDeleted([DocID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSDocIDsDeleted') AND name = N'IX_MSSDocIDsDeleted_DeletedTime') CREATE  INDEX IX_MSSDocIDsDeleted_DeletedTime ON dbo.MSSDocIDsDeleted([DeletedTime]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSDocIDsAvailable') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSDocIDsAvailable (
    [DocID] [int] NOT NULL,
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSDocIDsAvailable') AND name = N'IX_MSSDocIDsAvailable_DocID') CREATE UNIQUE CLUSTERED INDEX IX_MSSDocIDsAvailable_DocID ON dbo.MSSDocIDsAvailable([DocID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSNextDocID') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSNextDocID (
	[NextDocID] [int] NOT NULL CONSTRAINT [DF_MSSNextDocID_NextDocID]  DEFAULT ((0)),
	[MaxDocID] [int] NOT NULL CONSTRAINT [DF_MSSNextDocID_MaxDocID]  DEFAULT ((0)),
	[NextDocID2] [int] NOT NULL CONSTRAINT [DF_MSSNextDocID_NextDocID2]  DEFAULT ((0)),
	[MaxDocID2] [int] NOT NULL CONSTRAINT [DF_MSSNextDocID_MaxDocID2]  DEFAULT ((0))
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSNextDocID') AND name = N'IX_MSSNextDocID') CREATE CLUSTERED INDEX IX_MSSNextDocID ON dbo.MSSNextDocID([NextDocID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawlLinks') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawlLinks (
    [LinkID]            [bigint] IDENTITY(1,1) NOT NULL,
    [PartitionID]       [int] NOT NULL,
    [DocID]             [int] NOT NULL,
    [SourceDocID]       [int] NOT NULL,
    [StartAddressID]    [int] NOT NULL,
    [ContentSourceID]   [int] NOT NULL,
    [HostID]            [int] NOT NULL,
    [CrawlID]           [int] NOT NULL,
    [CrawlType]         [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlLinks_CrawlType] DEFAULT ((0)),
    [AccessURL]         [nvarchar](4000) COLLATE Latin1_General_CS_AS_KS_WS NOT NULL,
    [AccessHash]        [int] NOT NULL,
    [CompactURL]        [nvarchar](80) NULL,
    [CompactHash]       [int] NULL,
    [ParentCompactURL]  [nvarchar](80) NULL,
    [ParentCompactHash] [int] NULL,
    [DisplayURL]        [nvarchar](4000) COLLATE Latin1_General_CS_AS_KS_WS NOT NULL,
    [DisplayHash]       [int] NOT NULL,
    [TransactionType]   [tinyint] NOT NULL,
    [Scope]             [tinyint] NOT NULL,
    [ItemType]          [tinyint] NOT NULL,
    [TransactionFlags]  [int] NOT NULL,
    [HostDepth]         [int] NOT NULL,
    [EnumerationDepth]  [int] NOT NULL,
    [SeqID]             [bigint] NOT NULL,
    [EndPathFlag]       [tinyint] NOT NULL CONSTRAINT [DF_MSSTranLinksTableMain0_EndPathFlag] DEFAULT ((0)),
    [PropMD5]           [int] NOT NULL, 
    [LastModifiedTime]  [bigint] NOT NULL,
    [ProtocolSwitch]    [bit] NOT NULL,
    [SourceHostID]      [int] NOT NULL,
    [SourceIsStartAddress] [bit] NOT NULL,
    [SourceHostHop]     [bit] NOT NULL,
    [ErrorID]           [int] NOT NULL CONSTRAINT [DF_MSSCrawlLinks_ErrorID]  DEFAULT ((0)),
    [ErrorLevel]        [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlLinks_ErrorLevel]  DEFAULT ((0)),
    [MarkDelete]        [bit] NOT NULL CONSTRAINT [DF_MSSCrawlLinks_MarkDelete]  DEFAULT ((0)),
    [CachedBlob]        [varbinary](MAX) NULL,
    [ExclusionReason]   [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlLinks_ExclusionReason]  DEFAULT ((0)),
    [AccessHash256]     [varbinary](32) NULL,
    [MiniCrawlID]       [int] NOT NULL CONSTRAINT [DF_MSSTranLinksTable0_MiniCrawlID]  DEFAULT ((0)),
    [TimeInsertedInLinksTable]  [datetime] CONSTRAINT [DF_MSSCrawlLinks_TimeInserted]  DEFAULT GetUTCDate(),
    [TenantID]          [uniqueidentifier] NOT NULL CONSTRAINT [DF_MSSCrawlLinks_TenantID]  DEFAULT ((0x0000000000000000)),
    [ChangeTime]        [bigint] NULL
) ON [PRIMARY]
GO
sp_tableoption 'MSSCrawlLinks', 'large value types out of row', 'ON'
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlLinks') AND name = N'IX_MSSCrawlLinks_LinkID') CREATE UNIQUE CLUSTERED INDEX IX_MSSCrawlLinks_LinkID ON dbo.MSSCrawlLinks ([LinkID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlLinks') AND name = N'IX_MSSCrawlLinks_CrawlID') CREATE  INDEX IX_MSSCrawlLinks_CrawlID ON dbo.MSSCrawlLinks([CrawlID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlLinks') AND name = N'IX_MSSCrawlLinks_SourceDocID') CREATE  INDEX IX_MSSCrawlLinks_SourceDocID ON dbo.MSSCrawlLinks([SourceDocID]) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlLinks_CrawlID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlLinks_CrawlID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlLinks_CrawlID
(
    @CrawlID int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlLinks WITH (INDEX=IX_MSSCrawlLinks_CrawlID, FORCESEEK)
    WHERE
        CrawlID = @CrawlID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlLinks_LinkID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlLinks_LinkID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlLinks_LinkID
(
    @LinkID bigint
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlLinks WITH (INDEX=IX_MSSCrawlLinks_LinkID, FORCESEEK)
    WHERE
        LinkID = @LinkID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlLinks_SourceDocID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlLinks_SourceDocID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlLinks_SourceDocID
(
    @SourceDocID int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlLinks WITH (INDEX=IX_MSSCrawlLinks_SourceDocID, FORCESEEK)
    WHERE
        SourceDocID = @SourceDocID
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawlComponentsLocal') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawlComponentsLocal (
	[ComponentID] [int] NOT NULL CONSTRAINT [DF_MSSCrawlComponentsLocal_ComponentID]  DEFAULT ((0)),
	[Status] [int] NOT NULL CONSTRAINT [DF_MSSCrawlComponentsLocal_Status]  DEFAULT ((0))
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlComponentsLocal') AND name = N'IX_MSSCrawlComponentsLocal') CREATE CLUSTERED INDEX IX_MSSCrawlComponentsLocal ON dbo.MSSCrawlComponentsLocal([ComponentID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSChangeLogCookies') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSChangeLogCookies (
    [PartitionID] [int] NOT NULL ,
    [DocID] [int] NOT NULL,
    [CrawlID] [int] NOT NULL,
    [ChangeLogCookie_old] [varbinary] (8000) NULL ,
    [ChangeLogCookieType_old] [tinyint] NULL,
    [ChangeLogCookie_new] [varbinary] (8000) NULL ,
    [ChangeLogCookieType_new] [tinyint] NULL,
    [UpdateTime] [datetime] NOT NULL,
    [ChangeLogCookie_end] [varbinary] (8000) NULL ,
    [ErrorID] [int] NOT NULL CONSTRAINT [DF_MSSChangeLogCookies_ErrorID] DEFAULT ((0)) ,
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSChangeLogCookies') AND name = N'IX_MSSChangeLogCookies') CREATE CLUSTERED INDEX IX_MSSChangeLogCookies ON dbo.MSSChangeLogCookies([CrawlID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawlLinksLog') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawlLinksLog (
    [PartitionID] [int] NOT NULL ,
    [DocID] [int] NOT NULL,
    [CrawlID] [int] NOT NULL,
    [AccessURL] [nvarchar](4000) NOT NULL,
    [AccessHash] [int] NOT NULL,
    [Reason] [tinyint] NOT NULL,
    [StartAddressID] [int] NOT NULL,
    [SourceDocID] [int] NOT NULL,
    [HostID] [int] NOT NULL,
    [SourceHostID] [int] NOT NULL,
    [HisStartAddressID] [int] NOT NULL,
    [HisParentDocID] [int] NOT NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlLinksLog') AND name = N'IX_MSSCrawlLinksLog_CrawlID') CREATE CLUSTERED INDEX IX_MSSCrawlLinksLog_CrawlID ON dbo.MSSCrawlLinksLog([CrawlID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawlHostsLog') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawlHostsLog (
    [CrawlID] [int] NOT NULL,
    [HostID] [int] NOT NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlHostsLog') AND name = N'IX_MSSCrawlHostsLog_CrawlID') CREATE CLUSTERED INDEX IX_MSSCrawlHostsLog_CrawlID ON dbo.MSSCrawlHostsLog ([CrawlID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlHostsLog') AND name = N'IX_MSSCrawlHostsLog_CrawlIDHostID') CREATE UNIQUE INDEX IX_MSSCrawlHostsLog_CrawlIDHostID ON dbo.MSSCrawlHostsLog ([CrawlID], [HostID]) WITH (IGNORE_DUP_KEY = ON) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSRowOrdinal') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSRowOrdinal 
(
  ordinal int NOT NULL
)
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSRowOrdinal') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSRowOrdinal DROP CONSTRAINT PK_MSSRowOrdinal END ALTER TABLE dbo.MSSRowOrdinal WITH NOCHECK ADD CONSTRAINT PK_MSSRowOrdinal PRIMARY KEY CLUSTERED
    (
        [ordinal]
    )  ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawlURLReport') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawlURLReport (
    [PartitionID] [int] NOT NULL ,
    [URLID] [bigint] NOT NULL,
    [DisplayURL] [nvarchar](450) COLLATE Latin1_General_CI_AS_KS_WS NOT NULL,
    [DisplayURLTail] [nvarchar](3550) COLLATE Latin1_General_CI_AS_KS_WS NULL, 
    [IsDeleted] [bit] NOT NULL, 
    [ContentSourceID] [int] NOT NULL CONSTRAINT [DF_MSSCrawlURLReport_ContentSourceID] DEFAULT ((0)),
    [HostID] [int] NOT NULL CONSTRAINT [DF_MSSCrawlURLReport_HostID]  DEFAULT ((0)),
    [TimeStamp] [datetime] NULL, 
    [LastRepositoryModifiedTime]  [bigint] NULL,
    [ErrorID] [int] NOT NULL CONSTRAINT [DF_MSSCrawlURLReport_ErrorID]  DEFAULT ((0)),
    [ErrorLevel] [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlURLReport_ErrorLevel]  DEFAULT ((0)),
    [DeleteReason] [tinyint] NULL,
    [ExclusionReason] [tinyint] NULL,
    [LogLevel] [tinyint] NOT NULL CONSTRAINT [DF_MSSCrawlURLReport_LogLevel]  DEFAULT ((0)),
    [ErrorDesc] [nvarchar] (512) NULL, 
    [IsCommitted] [bit] NULL,
    [TenantID] [uniqueidentifier] NOT NULL CONSTRAINT [DF_MSSCrawlURLReport_TenantID]  DEFAULT ((0x0000000000000000)),
    [ErrorCount] [smallint] NOT NULL CONSTRAINT [DF_MSSCrawlURLReport_ErrorCount] DEFAULT ((0))
) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlURLReport') AND name = N'IX_MSSCrawlURLReport_URLID') CREATE CLUSTERED INDEX IX_MSSCrawlURLReport_URLID ON dbo.MSSCrawlURLReport([URLID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlURLReport') AND name = N'IX_MSSCrawlURLReport_DisplayURL') CREATE NONCLUSTERED INDEX IX_MSSCrawlURLReport_DisplayURL ON dbo.MSSCrawlURLReport([DisplayURL]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlURLReport') AND name = N'IX_MSSCrawlURLReport_HostID') CREATE NONCLUSTERED INDEX IX_MSSCrawlURLReport_HostID ON dbo.MSSCrawlURLReport([HostID] ASC, [TimeStamp] DESC) INCLUDE ([ContentSourceID], [ErrorID], [IsDeleted], [ErrorLevel], [LogLevel], [IsCommitted]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlURLReport') AND name = N'IX_MSSCrawlURLReport_ContentSourceID') CREATE NONCLUSTERED INDEX IX_MSSCrawlURLReport_ContentSourceID ON dbo.MSSCrawlURLReport([ContentSourceID] ASC, [TimeStamp] DESC) INCLUDE ([ErrorID], [IsDeleted], [ErrorLevel], [LogLevel], [IsCommitted], [ErrorCount]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlURLReport') AND name = N'IX_MSSCrawlURLReport_ErrorID') CREATE NONCLUSTERED INDEX IX_MSSCrawlURLReport_ErrorID ON dbo.MSSCrawlURLReport([ErrorID] ASC, [TimeStamp] DESC) INCLUDE ([IsDeleted], [ErrorLevel], [LogLevel]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlURLReport') AND name = N'IX_MSSCrawlURLReport_TenantID') CREATE NONCLUSTERED INDEX IX_MSSCrawlURLReport_TenantID ON dbo.MSSCrawlURLReport([TenantID] ASC) INCLUDE ([IsDeleted], [LogLevel]) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlURLReport_URLID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlURLReport_URLID
GO
CREATE FUNCTION dbo.TVF_MSSCrawlURLReport_URLID
(
    @URLID bigint
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        MSSCrawlURLReport WITH (INDEX=IX_MSSCrawlURLReport_URLID, FORCESEEK)
    WHERE
        URLID = @URLID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlURLReport_DisplayURL_Nolock') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlURLReport_DisplayURL_Nolock
GO
CREATE FUNCTION dbo.TVF_MSSCrawlURLReport_DisplayURL_Nolock
(
    @DisplayURL nvarchar(450)
)
RETURNS TABLE AS RETURN
SELECT
    *
FROM
    MSSCrawlURLReport WITH (NOLOCK, INDEX=IX_MSSCrawlURLReport_DisplayURL)
    WHERE DisplayURL = @DisplayURL
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlURLReport_DisplayURLLike_Nolock') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlURLReport_DisplayURLLike_Nolock
GO
CREATE FUNCTION dbo.TVF_MSSCrawlURLReport_DisplayURLLike_Nolock
(
    @DisplayURL nvarchar(450)
)
RETURNS TABLE AS RETURN
SELECT
    *
FROM
    MSSCrawlURLReport WITH (NOLOCK, INDEX=IX_MSSCrawlURLReport_DisplayURL)
    WHERE DisplayURL LIKE @DisplayURL
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlURLReport_HostID_Nolock') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlURLReport_HostID_Nolock
GO
CREATE FUNCTION dbo.TVF_MSSCrawlURLReport_HostID_Nolock
(
    @HostID int
)
RETURNS TABLE AS RETURN
SELECT
    *
FROM
    MSSCrawlURLReport WITH (NOLOCK, INDEX=IX_MSSCrawlURLReport_HostID, FORCESEEK)
WHERE
    HostID = @HostID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlURLReport_ContentSourceID_Nolock') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlURLReport_ContentSourceID_Nolock
GO
CREATE FUNCTION dbo.TVF_MSSCrawlURLReport_ContentSourceID_Nolock
(
    @ContentSourceID int
)
RETURNS TABLE AS RETURN
SELECT
    *
FROM
    MSSCrawlURLReport WITH (NOLOCK, INDEX=IX_MSSCrawlURLReport_ContentSourceID, FORCESEEK)
WHERE
    ContentSourceID = @ContentSourceID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlURLReport_ErrorID_Nolock') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlURLReport_ErrorID_Nolock
GO
CREATE FUNCTION dbo.TVF_MSSCrawlURLReport_ErrorID_Nolock
(
    @ErrorID int
)
RETURNS TABLE AS RETURN
SELECT
    *
FROM
    MSSCrawlURLReport WITH (NOLOCK, INDEX=IX_MSSCrawlURLReport_ErrorID, FORCESEEK)
WHERE
    ErrorID = @ErrorID
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'TVF_MSSCrawlURLReport_TenantID_Nolock') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.TVF_MSSCrawlURLReport_TenantID_Nolock
GO
CREATE FUNCTION dbo.TVF_MSSCrawlURLReport_TenantID_Nolock
(
    @TenantID uniqueidentifier
)
RETURNS TABLE AS RETURN
SELECT
    *
FROM
    MSSCrawlURLReport WITH (NOLOCK, INDEX=IX_MSSCrawlURLReport_TenantID, FORCESEEK)
WHERE
    TenantID = @TenantID
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawlHistoryLocal') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawlHistoryLocal (
    [CrawlID] [int] NOT NULL,
    [SeedCrawl] [bit] NOT NULL CONSTRAINT [DF_MSSCrawlHistoryLocal_SeedCrawl] DEFAULT ((0)),
    [UnvisitedToQueue] [bit] NOT NULL CONSTRAINT [DF_MSSCrawlHistoryLocal_UnvisitedToQueue] DEFAULT ((0)),
    [Completed] [bit] NOT NULL CONSTRAINT [DF_MSSCrawlHistoryLocal_Completed] DEFAULT ((0)),
    [CompletedTime] datetime,
    [MiniCrawl] [bit] NOT NULL CONSTRAINT [DF_MSSCrawlHistoryLocal_MiniCrawl] DEFAULT ((0)),
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlHistoryLocal') AND name = N'IX_MSSCrawlHistoryLocal') CREATE CLUSTERED INDEX IX_MSSCrawlHistoryLocal ON dbo.MSSCrawlHistoryLocal([CrawlID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSDocMultipleUpdatesLog') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSDocMultipleUpdatesLog(
    [PartitionID] [int] NOT NULL ,
    [DocID] [int] NOT NULL,
    [LastCrawlID] [int] NOT NULL,
    [CurrentCrawlID] [int] NOT NULL,
    [MiniCrawlID] [int] NOT NULL,
    [TransactionType] [tinyint] NOT NULL,
    [TransactionFlags] [int] NOT NULL,
    [Scope] [tinyint] NOT NULL,
    [Type] [tinyint] NOT NULL,
    [UpdateTime]     [datetime] NOT NULL CONSTRAINT [DF_MSSDocMultipleUpdatesLog_UpdateTime] DEFAULT (GetUTCDate()),
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSDocMultipleUpdatesLog') AND name = N'IX_MSSDocMultipleUpdatesLog') CREATE CLUSTERED INDEX IX_MSSDocMultipleUpdatesLog ON dbo.MSSDocMultipleUpdatesLog([DocID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawlDeletedURLLog') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawlDeletedURLLog (
    [UrlId]                 [int] NOT NULL CONSTRAINT [DF_MSSCrawlDeletedURLLog_UrlId]  DEFAULT ((0)),
    [DeleteReason]          [tinyint] NULL,
    [ExclusionReason]       [tinyint] NULL,
    [DeleteCrawlID]         [int] NOT NULL,
    [DeleteErrorID]         [int] NULL,
    [DeleteErrorLevel]      [tinyint] NULL,
    [DeleteLogLevel]        [tinyint] NULL,     
    [LogTime]               [datetime] NOT NULL CONSTRAINT [DF_MSSCrawlDeletedURLLog_LogTime] DEFAULT (GetUTCDate()),
    [PartitionID]           [int] NOT NULL,
    [DocID]                 [int] NOT NULL,
    [StartAddressID]        [int] NULL,
    [ContentSourceID]       [int] NULL,
    [HostID]                [int] NULL,
    [CrawlID]               [int] NULL,
    [SecurityUpdateCrawlID] [int] NULL,
    [CommitCrawlID]         [int] NULL,
    [FirstCrawlID]          [int] NULL,
    [DeletePending]         [tinyint] NULL,
    [AccessURL]             [nvarchar](4000) COLLATE Latin1_General_CS_AS_KS_WS NOT NULL,
    [AccessHash]            [int] NULL,
    [CompactURL]            [nvarchar](80) NULL,
    [CompactHash]           [int] NULL,
    [TransactionFlags]      [int] NULL,
    [HostDepth]             [int] NULL,
    [EnumerationDepth]      [int] NULL,
    [ParentDocID]           [int] NULL,
    [ParentHostID]          [int] NULL,
    [ParentSeqID]           [bigint] NULL,
    [ChangeLogCookie]       [varbinary](8000) NULL,
    [ChangeLogCookieEnd]    [varbinary](8000) NULL,
    [ChangeLogCookieType]   [tinyint] NULL,
    [IndexType]             [bit] NULL,
    [MD5]                   [int] NULL,
    [PropMD5]               [int] NULL,
    [LastModifiedTime]      [bigint] NULL,
    [FolderDelCount]        [int] NULL,
    [EndPathFlag]           [tinyint] NULL,
    [CrawlScope]            [tinyint] NULL,
    [IsCachedSecurityCrawl] [bit] NULL,
    [SecurityID]            [nvarchar] (40) NULL ,
    [PHFlags]               [int] NULL,
    [RetryCount]            [smallint] NULL,
    [DelayRetryCount]       [smallint] NULL,
    [IncludeInIncCrawl]     [bit] NULL,
    [IncludeInSecCrawl]     [bit] NULL,
    [IncludeInMiniCrawl]    [bit] NULL,
    [RefreshBucket]         [tinyint] NULL,
    [RefreshPromoteCount]   [smallint] NULL,
    [RefreshNextTime]       [datetime] NULL,
    [ErrorID]               [int] NULL,
    [ErrorLevel]            [tinyint] NULL,
    [ErrorCount]            [smallint] NULL,
    [ErrorDeleteCount]      [smallint] NULL,
    [FirstErrorTime]        [datetime] NULL,
    [FirstErrorDeleteTime]  [datetime] NULL,
    [SecurityUpdateErrorID] [int] NULL,
    [LogLevel]              [tinyint] NULL,    
    [SDHash]                [varbinary] (32) NULL,
    [AccessHash256]         [varbinary] (32) NULL,
    [CommitSecurityCrawlID]     [int] NULL,
    [IncludeInIncCrawlAsDelete] [bit] NULL,
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawlDeletedURLLog') AND name = N'IX_MSSCrawlDeletedURLLog_DeleteCrawlID') CREATE CLUSTERED INDEX IX_MSSCrawlDeletedURLLog_DeleteCrawlID ON dbo.MSSCrawlDeletedURLLog([DeleteCrawlID]) ON [PRIMARY]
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
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'fn_MSS_GetCurrentCrawlID') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.fn_MSS_GetCurrentCrawlID
GO
CREATE FUNCTION dbo.fn_MSS_GetCurrentCrawlID(@CrawlID1 int, @CrawlID2 int)
RETURNS int
AS
    BEGIN
        RETURN CASE WHEN @CrawlID1 > @CrawlID2 THEN @CrawlID1 ELSE @CrawlID2 END
    END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_Crawl' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_Crawl
GO
CREATE PROCEDURE dbo.proc_MSS_Crawl
@ComponentID int,
@CrawlStage int,
@CrawlType int,
@CrawlID int,
@ContentSourceID int,
@MiscInputData int,
@MiscInputDataString nvarchar(max),
@MiscOutputData int OUTPUT,
@CrawlStatus int OUTPUT,
@CrawlSubStatus int OUTPUT
WITH RECOMPILE
AS
SET NOCOUNT ON
DECLARE @CRAWLTYPE_FULL int SET @CRAWLTYPE_FULL = 1 DECLARE @CRAWLTYPE_INCREMENTAL int SET @CRAWLTYPE_INCREMENTAL = 2 DECLARE @CRAWLTYPE_DELETE int SET @CRAWLTYPE_DELETE = 6 
DECLARE @GTHR_CA_ADD tinyint SET @GTHR_CA_ADD = 0 DECLARE @GTHR_CA_DELETE tinyint SET @GTHR_CA_DELETE = 1 DECLARE @GTHR_CA_MODIFY tinyint SET @GTHR_CA_MODIFY = 2 DECLARE @GTHR_CA_MOVE_RENAME tinyint SET @GTHR_CA_MOVE_RENAME = 3 
DECLARE @SCOPE_SHALLOW tinyint SET @SCOPE_SHALLOW = 0X0001 DECLARE @SCOPE_DEEP tinyint SET @SCOPE_DEEP = 0X0002
DECLARE @DELETE_ERROR tinyint SET @DELETE_ERROR = 1 DECLARE @DELETE_CRAWL tinyint SET @DELETE_CRAWL = 2 DECLARE @DELETE_UNVISITED_FULL tinyint SET @DELETE_UNVISITED_FULL = 3 DECLARE @DELETE_UNVISITED_INC tinyint SET @DELETE_UNVISITED_INC = 4 DECLARE @DELETE_UNVISITED_LOG tinyint SET @DELETE_UNVISITED_LOG = 5 DECLARE @DELETE_RECURSIVE tinyint SET @DELETE_RECURSIVE = 6 DECLARE @DELETE_EXCLUDED tinyint SET @DELETE_EXCLUDED = 7 DECLARE @DELETE_CHANGELOG tinyint SET @DELETE_CHANGELOG = 8 DECLARE @DELETE_EXPIRED tinyint SET @DELETE_EXPIRED = 9
DECLARE @ACTION_COMPONENT_RECOVER int SET @ACTION_COMPONENT_RECOVER = 90 DECLARE @ACTION_ADMIN_RESET int SET @ACTION_ADMIN_RESET = 91 DECLARE @ACTION_ADMIN_RESET_PARTITION int SET @ACTION_ADMIN_RESET_PARTITION = 92 DECLARE @ACTION_COMPONENT_RECOVER_ADMINDB int SET @ACTION_COMPONENT_RECOVER_ADMINDB = 94 DECLARE @ACTION_COMPONENT_UPDATE_STATUS int SET @ACTION_COMPONENT_UPDATE_STATUS = 95 DECLARE @ACTION_ADMIN_CHECK_COMPONENTS int SET @ACTION_ADMIN_CHECK_COMPONENTS = 96 DECLARE @ACTION_COMPONENT_GETSTATE int SET @ACTION_COMPONENT_GETSTATE = 97 DECLARE @ACTION_COMPONENT_SETSTATE int SET @ACTION_COMPONENT_SETSTATE = 98 DECLARE @ACTION_ADMIN_START_CRAWL_REQUESTED int SET @ACTION_ADMIN_START_CRAWL_REQUESTED = 100 DECLARE @ACTION_MASTER_CRAWL_STARTING1 int SET @ACTION_MASTER_CRAWL_STARTING1 = 102 DECLARE @ACTION_MASTER_CRAWL_STARTING2 int SET @ACTION_MASTER_CRAWL_STARTING2 = 103 DECLARE @ACTION_MASTER_CRAWL_FAIL int SET @ACTION_MASTER_CRAWL_FAIL = 105 DECLARE @ACTION_MASTER_QUERY_CRAWL_STARTED int SET @ACTION_MASTER_QUERY_CRAWL_STARTED = 104 DECLARE @ACTION_COMPONENT_CRAWL_START_DONE int SET @ACTION_COMPONENT_CRAWL_START_DONE = 106 DECLARE @ACTION_MASTER_SEED_DELETE_CRAWL int SET @ACTION_MASTER_SEED_DELETE_CRAWL = 107 DECLARE @ACTION_COMPONENT_JOIN_CRAWL int SET @ACTION_COMPONENT_JOIN_CRAWL = 108 DECLARE @ACTION_MASTER_SEED_INC_CRAWL int SET @ACTION_MASTER_SEED_INC_CRAWL = 109 DECLARE @ACTION_MASTER_CRAWL_QUERY_DONE int SET @ACTION_MASTER_CRAWL_QUERY_DONE = 140 DECLARE @ACTION_COMPONENT_QUERY_CRAWL_STATUS int SET @ACTION_COMPONENT_QUERY_CRAWL_STATUS = 141 DECLARE @ACTION_COMPONENT_CRAWL_DONE int SET @ACTION_COMPONENT_CRAWL_DONE = 142 DECLARE @ACTION_COMPONENT_CRAWL_INPROGRESS int SET @ACTION_COMPONENT_CRAWL_INPROGRESS = 143 DECLARE @ACTION_MASTER_START_DELETEUNVISITED int SET @ACTION_MASTER_START_DELETEUNVISITED = 144 DECLARE @ACTION_MASTER_UNVISITED_TO_QUEUE int SET @ACTION_MASTER_UNVISITED_TO_QUEUE = 145 DECLARE @ACTION_MASTER_QUERY_COMPLETE_DONE int SET @ACTION_MASTER_QUERY_COMPLETE_DONE = 146 DECLARE @ACTION_COMPONENT_COMPLETE_DONE int SET @ACTION_COMPONENT_COMPLETE_DONE = 147 DECLARE @ACTION_MASTER_REPORT_DONE int SET @ACTION_MASTER_REPORT_DONE = 148 DECLARE @ACTION_MASTER_COMPLETE_CRAWL int SET @ACTION_MASTER_COMPLETE_CRAWL = 149 DECLARE @ACTION_MASTER_LEAVE_CRAWL int SET @ACTION_MASTER_LEAVE_CRAWL = 150 DECLARE @ACTION_MASTER_COMPLETING_DISTRIBUTED_DONE int SET @ACTION_MASTER_COMPLETING_DISTRIBUTED_DONE = 152 DECLARE @ACTION_MASTER_UPDATE_HOST_STATISTICS int SET @ACTION_MASTER_UPDATE_HOST_STATISTICS = 154 DECLARE @ACTION_ADMIN_STOP_REQUESTED int SET @ACTION_ADMIN_STOP_REQUESTED = 110 DECLARE @ACTION_MASTER_STOP_START int SET @ACTION_MASTER_STOP_START = 111 DECLARE @ACTION_COMPONENT_STOP_DONE int SET @ACTION_COMPONENT_STOP_DONE = 112 DECLARE @ACTION_MASTER_QUERY_STOP_DONE int SET @ACTION_MASTER_QUERY_STOP_DONE = 113 DECLARE @ACTION_MASTER_REPORT_CRAWL_STOPPED int SET @ACTION_MASTER_REPORT_CRAWL_STOPPED = 114 DECLARE @ACTION_MASTER_COMPLETE_STOP int SET @ACTION_MASTER_COMPLETE_STOP = 115 DECLARE @ACTION_ADMIN_PAUSE_REQUESTED int SET @ACTION_ADMIN_PAUSE_REQUESTED = 120 DECLARE @ACTION_MASTER_PAUSE_START int SET @ACTION_MASTER_PAUSE_START = 121 DECLARE @ACTION_COMPONENT_PAUSE_DONE int SET @ACTION_COMPONENT_PAUSE_DONE = 122 DECLARE @ACTION_MASTER_QUERY_PAUSE_DONE int SET @ACTION_MASTER_QUERY_PAUSE_DONE = 123 DECLARE @ACTION_ADMIN_RESUME_REQUESTED int SET @ACTION_ADMIN_RESUME_REQUESTED = 130 DECLARE @ACTION_MASTER_RESUME_START int SET @ACTION_MASTER_RESUME_START = 131 DECLARE @ACTION_COMPONENT_RESUME_DONE int SET @ACTION_COMPONENT_RESUME_DONE = 132 DECLARE @ACTION_MASTER_QUERY_RESUME_DONE int SET @ACTION_MASTER_QUERY_RESUME_DONE = 133 DECLARE @ACTION_ADMIN_DISABLE_ADMINDB int SET @ACTION_ADMIN_DISABLE_ADMINDB = 162 DECLARE @ACTION_ADMIN_DISABLE_GATHERERDB int SET @ACTION_ADMIN_DISABLE_GATHERERDB = 163 DECLARE @ACTION_ADMIN_START_DELETE_CRAWL int SET @ACTION_ADMIN_START_DELETE_CRAWL = 164 DECLARE @ACTION_ADMIN_DISABLE_FOR_REMOVE_ADMINDB int SET @ACTION_ADMIN_DISABLE_FOR_REMOVE_ADMINDB = 165 DECLARE @ACTION_MASTER_START_MINICRAWL int SET @ACTION_MASTER_START_MINICRAWL = 171 DECLARE @ACTION_ADMIN_GENERATE_MINICRAWLID int SET @ACTION_ADMIN_GENERATE_MINICRAWLID = 172 DECLARE @ACTION_ADMIN_ADD_PUSH_CS_TO_CRAWL_CONTENT_TABLE int SET @ACTION_ADMIN_ADD_PUSH_CS_TO_CRAWL_CONTENT_TABLE = 173 DECLARE @ACTION_ADMIN_GET_CONTINUOUS_CRAWL_STATE int SET @ACTION_ADMIN_GET_CONTINUOUS_CRAWL_STATE = 174 DECLARE @ACTION_ADMIN_END_CONTINUOUS_CRAWL int SET @ACTION_ADMIN_END_CONTINUOUS_CRAWL = 175 DECLARE @ACTION_MASTER_END_CONTINUOUS_CRAWL_PHASE1 int SET @ACTION_MASTER_END_CONTINUOUS_CRAWL_PHASE1 = 176 DECLARE @ACTION_MASTER_END_CONTINUOUS_CRAWL_COMPLETE int SET @ACTION_MASTER_END_CONTINUOUS_CRAWL_COMPLETE = 177 DECLARE @ACTION_COMPONENT_CONTINUOUS_CRAWL_IDLE int SET @ACTION_COMPONENT_CONTINUOUS_CRAWL_IDLE = 178 DECLARE @ACTION_MASTER_CHECK_CONTINUOUS_CRAWL_IDLE int SET @ACTION_MASTER_CHECK_CONTINUOUS_CRAWL_IDLE = 179 DECLARE @ACTION_MASTER_FLUSH_CONTINUOUS_CRAWL_QUEUE int SET @ACTION_MASTER_FLUSH_CONTINUOUS_CRAWL_QUEUE = 180 DECLARE @ACTION_MASTER_CHECK_FLUSH_LINKS_DONE int SET @ACTION_MASTER_CHECK_FLUSH_LINKS_DONE = 181
DECLARE @CRAWL_STATUS_STARTING int SET @CRAWL_STATUS_STARTING = 1 DECLARE @CRAWL_STATUS_STARTED int SET @CRAWL_STATUS_STARTED = 4 DECLARE @CRAWL_STATUS_START_FAILED int SET @CRAWL_STATUS_START_FAILED = 5 DECLARE @CRAWL_STATUS_DONE int SET @CRAWL_STATUS_DONE = 11 DECLARE @CRAWL_STATUS_COMPLETING int SET @CRAWL_STATUS_COMPLETING = 14 DECLARE @CRAWL_STATUS_STOPPING int SET @CRAWL_STATUS_STOPPING = 13 DECLARE @CRAWL_STATUS_STOP int SET @CRAWL_STATUS_STOP = 12 DECLARE @CRAWL_STATUS_PAUSED int SET @CRAWL_STATUS_PAUSED = 9 DECLARE @CRAWL_STATUS_PAUSING int SET @CRAWL_STATUS_PAUSING = 8 DECLARE @CRAWL_STATUS_RESUMING int SET @CRAWL_STATUS_RESUMING = 7 DECLARE @CRAWL_STATUS_CONTINUOUS_TRANSITION int SET @CRAWL_STATUS_CONTINUOUS_TRANSITION = 20
DECLARE @CRAWL_SUBSTATUS_ADD_SAS int SET @CRAWL_SUBSTATUS_ADD_SAS = 1 DECLARE @CRAWL_SUBSTATUS_WAIT_CC int SET @CRAWL_SUBSTATUS_WAIT_CC = 2 DECLARE @CRAWL_SUBSTATUS_CRAWLING int SET @CRAWL_SUBSTATUS_CRAWLING = 1 DECLARE @CRAWL_SUBSTATUS_UNVISITED_TO_QUEUE int SET @CRAWL_SUBSTATUS_UNVISITED_TO_QUEUE = 2 DECLARE @CRAWL_SUBSTATUS_DELETEUNVISITED int SET @CRAWL_SUBSTATUS_DELETEUNVISITED = 3 DECLARE @CRAWL_SUBSTATUS_WAIT_CC2 int SET @CRAWL_SUBSTATUS_WAIT_CC2 = 1 DECLARE @CRAWL_SUBSTATUS_COMPLETING int SET @CRAWL_SUBSTATUS_COMPLETING = 2 DECLARE @CRAWL_SUBSTATUS_GET_DELETES_PENDING int SET @CRAWL_SUBSTATUS_GET_DELETES_PENDING = 4 DECLARE @CRAWL_SUBSTATUS_WAIT_CC_STOP int SET @CRAWL_SUBSTATUS_WAIT_CC_STOP = 1 DECLARE @CRAWL_SUBSTATUS_COMPLETE_STOP int SET @CRAWL_SUBSTATUS_COMPLETE_STOP = 2 DECLARE @CRAWL_SUBSTATUS_CONTINUOUS_WAIT_CC int SET @CRAWL_SUBSTATUS_CONTINUOUS_WAIT_CC = 1 DECLARE @CRAWL_SUBSTATUS_CONTINUOUS_COMPLETING int SET @CRAWL_SUBSTATUS_CONTINUOUS_COMPLETING = 2 DECLARE @CRAWL_SUBSTATUS_CONTINUOUS_WAIT_DISTRIBUTED int SET @CRAWL_SUBSTATUS_CONTINUOUS_WAIT_DISTRIBUTED = 3
DECLARE @ERRORLEVEL_SUCCESS tinyint SET @ERRORLEVEL_SUCCESS = 0 DECLARE @ERRORLEVEL_WARNING tinyint SET @ERRORLEVEL_WARNING = 1 DECLARE @ERRORLEVEL_ERROR tinyint SET @ERRORLEVEL_ERROR = 2 
DECLARE @TF_DIRECTORY int = 0x0004 DECLARE @TF_FOLLOW_DIRECTORIES int = 0x0008 DECLARE @TF_USES_EXTENDED_DIRLINKS int = 0x0200 DECLARE @TF_USE_LAST_MODIFIED int = 0x0040 DECLARE @TF_HOST_HOP int = 0x00010000 DECLARE @TF_UPDATE_SECURITY_ONLY int = 0x2000000 DECLARE @TF_UPDATE_CACHEDSECURITY_ONLY int = 0x0200000 DECLARE @TF_IGNORE_SITE_DELETE int = 0x00000400 DECLARE @TF_IGNORE_HOST_HOP int = 0x0000800 DECLARE @TF_POSTPONE_SECURITY_MINICRAWL int = 0x00004000 DECLARE @TF_USE_CHANGELOG int = 0x0001000 DECLARE @TF_REFRESH_ONLY int = 0x01000000 DECLARE @TF_FORCE_FULL_CRAWL int = 0x10000000 DECLARE @TF_DELETE_FROM_RENAME int = 0x20000000 DECLARE @TF_ONENOTE_PAGE int = 0x40000000
DECLARE @STATUS_OK int SET @STATUS_OK = 1 DECLARE @STATUS_NOTINITIALIZED int SET @STATUS_NOTINITIALIZED = 0 DECLARE @STATUS_DISABLED int SET @STATUS_DISABLED = 3 DECLARE @STATUS_REMOUNT int SET @STATUS_REMOUNT = 4 DECLARE @STATUS_INACTIVE int SET @STATUS_INACTIVE= 5 DECLARE @STATUS_DISABLED_FOR_REMOVE int SET @STATUS_DISABLED_FOR_REMOVE = 6
DECLARE @GTHR_DELETEUNVISITED_ALL int SET @GTHR_DELETEUNVISITED_ALL = 0 DECLARE @GTHR_DELETEUNVISITED_DEFAULT int SET @GTHR_DELETEUNVISITED_DEFAULT = 1 DECLARE @GTHR_DELETEUNVISITED_NONE int SET @GTHR_DELETEUNVISITED_NONE = 2
DECLARE @MINI_HIGH_PRIORITY_CRAWL_ID int SET @MINI_HIGH_PRIORITY_CRAWL_ID = 1 DECLARE @MINI_LOW_PRIORITY_CRAWL_ID int SET @MINI_LOW_PRIORITY_CRAWL_ID = 2
DECLARE @CSF_REFRESH_ENABLED int = 0x1 DECLARE @CSF_CONTINUOUS_CRAWL_ENABLED int = 0x2
SET @MiscOutputData = @CrawlID 
SET @CrawlStatus = 0
SET @CrawlSubStatus = 0
DECLARE @CrawlDone int
DECLARE @IsCompleted bit 
SET @IsCompleted = 1
DECLARE @TimeNow datetime
SET @TimeNow = GetUTCDate()
SET XACT_ABORT ON
BEGIN TRANSACTION
DECLARE @Status int
SELECT @Status = Status FROM MSSCrawlComponentsLocal WITH(HOLDLOCK) WHERE ComponentID = @ComponentID
IF @@ROWCOUNT = 0 OR @Status = @STATUS_DISABLED
BEGIN
    --recover and admin actions are allowed
    IF @CrawlStage NOT IN (@ACTION_COMPONENT_RECOVER, 
                        @ACTION_ADMIN_RESET_PARTITION,
                        @ACTION_ADMIN_DISABLE_GATHERERDB)
    BEGIN
        ROLLBACK TRANSACTION
        RAISERROR
            (N'The component ID %d is disabled',
            16, -- Severity.
            1, -- State.
            @ComponentID)
        RETURN 0
    END
END
IF @ACTION_COMPONENT_RECOVER = @CrawlStage
BEGIN
    DECLARE @MasterOnlyRecovery int
    SET @MasterOnlyRecovery = @MiscInputData
    IF NOT EXISTS (SELECT ComponentID FROM MSSCrawlComponentsLocal WHERE ComponentID = @ComponentID)
    BEGIN
        INSERT INTO MSSCrawlComponentsLocal (ComponentID, Status) VALUES (@ComponentID, @STATUS_OK)
    END
    ELSE
    BEGIN
        SELECT @Status = Status FROM MSSCrawlComponentsLocal WHERE ComponentID = @ComponentID
        IF @Status = @STATUS_DISABLED
            UPDATE MSSCrawlComponentsLocal SET Status = @STATUS_OK WHERE ComponentID = @ComponentID
    END
    IF @MasterOnlyRecovery = 0
    BEGIN
        UPDATE TVF_MSSCrawlQueue_ComponentID(@ComponentID) 
        SET BatchID = 0, ComponentID = NULL 
        WHERE BatchID != 0
    END
END
IF @ACTION_MASTER_SEED_DELETE_CRAWL = @CrawlStage
BEGIN
    IF NOT EXISTS (SELECT CrawlID FROM MSSCrawlHistoryLocal WHERE CrawlID = @CrawlID) 
    BEGIN
        INSERT INTO MSSCrawlHistoryLocal (CrawlID) VALUES (@CrawlID)
    END
    IF NOT EXISTS (SELECT CrawlID FROM MSSCrawlHistoryLocal WHERE CrawlID = @CrawlID AND SeedCrawl = 1) 
    BEGIN
        UPDATE MSSCrawlHistoryLocal SET SeedCrawl = 1 WHERE CrawlID = @CrawlID
        CREATE TABLE #DocsToDelete (DocID int)
        CREATE INDEX #IX_DocsToDelete ON #DocsToDelete (DocID)
        --insert rows with DeletePending = 1; these are from a crawl that was stopped before the deletes were done, or failed deletes
        IF LEN(@MiscInputDataString) > 0
        BEGIN
            CREATE TABLE #StartAddresses(StartAddressID int)
            CREATE INDEX #IX_StartAddresses ON #StartAddresses (StartAddressID)
            DECLARE @stmt nvarchar(max)
            SET @stmt = 'INSERT INTO #StartAddresses (StartAddressID) VALUES ' + @MiscInputDataString
            EXEC sp_executesql @stmt
            --no TVFs on these 2 statements. very rare operation and not worth an index on ContentSourceID or StartAddressID.
            --cannot delete based on CrawlID because there are several CrawlIDs (regular crawl, crawl 1 and 2)
            DELETE MSSCrawlQueue
            WHERE StartAddressID IN (SELECT StartAddressID FROM #StartAddresses)
                AND DeleteReason IS NULL OR DeleteReason != @DELETE_CRAWL
            DELETE MSSCrawlLinks
            WHERE StartAddressID IN (SELECT StartAddressID FROM #StartAddresses)
            INSERT INTO MSSCrawlQueue (
                    PartitionID,
                    CrawlID,
                    StartAddressID, 
                    DocID,                  
                    TransactionType,
                    Scope, 
                    TransactionFlags,
                    HostDepth,
                    EnumerationDepth,
                    SourceDocID,
                    ContentSourceID,
                    HostID,
                    DeleteReason)
            OUTPUT inserted.DocID INTO #DocsToDelete
            SELECT PartitionID,
                    @CrawlID,
                    StartAddressID,
                    DocID,
                    @GTHR_CA_DELETE,
                    @SCOPE_SHALLOW,   
                    TransactionFlags, 
                    HostDepth,
                    EnumerationDepth,
                    0, 
                    ContentSourceID,
                    HostID,
                    @DELETE_CRAWL
            FROM TVF_MSSCrawlURL_ContentSourceID(@ContentSourceID)
            WHERE StartAddressID IN (SELECT StartAddressID FROM #StartAddresses)
            DELETE TVF_MSSCrawlPostponedQueue_ContentSourceID(@ContentSourceID)
            WHERE StartAddressID IN (SELECT StartAddressID FROM #StartAddresses)
        END
        ELSE
        BEGIN
            INSERT INTO MSSCrawlQueue (
                    PartitionID,
                    CrawlID,
                    StartAddressID, 
                    DocID,                  
                    TransactionType,
                    Scope, 
                    TransactionFlags,
                    HostDepth,
                    EnumerationDepth,
                    SourceDocID,
                    ContentSourceID,
                    HostID,
                    DeleteReason)
            OUTPUT inserted.DocID INTO #DocsToDelete
            SELECT PartitionID,
                    @CrawlID,
                    StartAddressID,
                    DocID,
                    @GTHR_CA_DELETE,
                    @SCOPE_SHALLOW,   
                    TransactionFlags, 
                    HostDepth,
                    EnumerationDepth,
                    0, 
                    ContentSourceID,
                    HostID,
                    @DELETE_CRAWL
            FROM TVF_MSSCrawlURL_ContentSourceID(@ContentSourceID)
            DELETE TVF_MSSCrawlPostponedQueue_ContentSourceID(@ContentSourceID)
        END
        UPDATE _MSSCrawlURL 
        SET DeletePending = 2, IncludeInIncCrawl = 0, IncludeInMiniCrawl = 0, RefreshNextTime = NULL
        FROM #DocsToDelete
        CROSS APPLY TVF_MSSCrawlURL_DocID(#DocsToDelete.DocID) AS _MSSCrawlURL
        OPTION(FORCE ORDER)
    END
    --return @MiscOutputData = 1 if there is anything in the queue for this crawl
    --select top 1 instead of using ROWCOUNT after previous inserts because the SP can be 
    --called more than once, if the service crashes
    SELECT TOP 1 DocID 
    FROM TVF_MSSCrawlQueue_CrawlID(@CrawlID)
    SET @MiscOutputData = @@ROWCOUNT
END
IF @ACTION_MASTER_SEED_INC_CRAWL = @CrawlStage
BEGIN
    DECLARE @RefreshEnabled bit = 0
    IF @MiscInputData & @CSF_REFRESH_ENABLED != 0
        SET @RefreshEnabled = 1
    DECLARE @ContinuousCrawlEnabled bit = 0
    IF @MiscInputData & @CSF_CONTINUOUS_CRAWL_ENABLED  != 0
        SET @ContinuousCrawlEnabled = 1
    IF NOT EXISTS (SELECT CrawlID FROM MSSCrawlHistoryLocal WHERE CrawlID = @CrawlID) 
    BEGIN
        INSERT INTO MSSCrawlHistoryLocal (CrawlID) VALUES (@CrawlID)
    END
    IF NOT EXISTS (SELECT CrawlID FROM MSSCrawlHistoryLocal WHERE CrawlID = @CrawlID AND SeedCrawl = 1) 
    BEGIN
        UPDATE MSSCrawlHistoryLocal SET SeedCrawl = 1 WHERE CrawlID = @CrawlID
        CREATE TABLE #DocsToCrawl (DocID int)
        CREATE INDEX #IX_DocsToCrawl ON #DocsToCrawl (DocID)
        INSERT INTO MSSCrawlQueue (
            PartitionID,
            CrawlID,                
            StartAddressID,
            DocID,
            TransactionType,
            Scope, 
            TransactionFlags,
            HostDepth,
            EnumerationDepth,
            SourceDocID,
            HostID,
            ContentSourceID)
        OUTPUT inserted.DocID INTO #DocsToCrawl
        SELECT PartitionID,
            @CrawlID,
            StartAddressID,
            DocID,
            @GTHR_CA_MODIFY,
            CrawlScope,
            TransactionFlags | @TF_USE_LAST_MODIFIED,
            HostDepth,
            EnumerationDepth,
            ParentDocID,
            HostID,
            ContentSourceID
        FROM TVF_MSSCrawlURL_ContentSourceID(@ContentSourceID)
        WHERE IncludeInIncCrawl = 1
            AND (IncludeInMiniCrawl = 0 OR @ContinuousCrawlEnabled = 0 OR TransactionFlags & @TF_FORCE_FULL_CRAWL != 0)
        UPDATE _MSSCrawlURL 
        SET CrawlID = @CrawlID 
        FROM #DocsToCrawl
        CROSS APPLY TVF_MSSCrawlURL_DocID(#DocsToCrawl.DocID) AS _MSSCrawlURL
        OPTION(FORCE ORDER)
        CREATE TABLE #SecurityOnlyDocs (DocID int)
        CREATE INDEX #IX_SecurityOnlyDocs ON #SecurityOnlyDocs (DocID)
        INSERT INTO MSSCrawlQueue (
            PartitionID,
            CrawlID,
            StartAddressID,
            DocID,
            TransactionType,
            Scope, 
            TransactionFlags,
            HostDepth,
            EnumerationDepth,
            SourceDocID,
            HostID,
            ContentSourceID)
        OUTPUT inserted.DocID INTO #SecurityOnlyDocs
        SELECT PartitionID,
            @CrawlID,
            StartAddressID,
            DocID,
            @GTHR_CA_MODIFY,
            @SCOPE_DEEP,
            CASE IsCachedSecurityCrawl
                WHEN 1 THEN TransactionFlags | @TF_UPDATE_SECURITY_ONLY | @TF_UPDATE_CACHEDSECURITY_ONLY
                ELSE TransactionFlags | @TF_UPDATE_SECURITY_ONLY 
            END,
            HostDepth,
            EnumerationDepth,
            ParentDocID,
            HostID,
            ContentSourceID
        FROM TVF_MSSCrawlURL_ContentSourceID(@ContentSourceID)
        WHERE IncludeInSecCrawl = 1
        UPDATE _MSSCrawlURL 
        SET SecurityUpdateCrawlID = @CrawlID 
        FROM #SecurityOnlyDocs
        CROSS APPLY TVF_MSSCrawlURL_DocID(#SecurityOnlyDocs.DocID) AS _MSSCrawlURL
        OPTION(FORCE ORDER)
        --insert document postponed in the continuous crawl
        --insert with @TF_USE_LAST_MODIFIED to be consistent with the previous insert and avaid duplicates in the crawl queue
        INSERT INTO MSSCrawlQueue (
            PartitionID,
            CrawlID,
            DocID,
            StartAddressID,
            ContentSourceID,
            TransactionType,
            Scope, 
            TransactionFlags,
            HostDepth,
            EnumerationDepth,
            SourceDocID,
            HostID,
            DeleteReason,
            ExclusionReason,
            CachedBlob)
        SELECT
            PartitionID,      
            @CrawlID,
            DocID,            
            StartAddressID,   
            ContentSourceID,  
            TransactionType,  
            Scope,            
            TransactionFlags | @TF_USE_LAST_MODIFIED,
            HostDepth,        
            EnumerationDepth, 
            SourceDocID,      
            HostID,           
            DeleteReason,     
            ExclusionReason,  
            CachedBlob
        FROM TVF_MSSCrawlPostponedQueue_ContentSourceID(@ContentSourceID)
        UPDATE _MSSCrawlURL 
        SET 
            CrawlID = CASE WHEN _PostponedQueue.TransactionFlags & @TF_UPDATE_SECURITY_ONLY = 0 
                            THEN @CrawlID ELSE CrawlID END,
            DeletePending = CASE WHEN _PostponedQueue.TransactionType = @GTHR_CA_DELETE
                            THEN 1 ELSE DeletePending END,
            SecurityUpdateCrawlID = CASE WHEN _PostponedQueue.TransactionFlags & @TF_UPDATE_SECURITY_ONLY = @TF_UPDATE_SECURITY_ONLY 
                            THEN @CrawlID ELSE SecurityUpdateCrawlID END,
            IsCachedSecurityCrawl = CASE WHEN _PostponedQueue.TransactionFlags & @TF_UPDATE_SECURITY_ONLY = @TF_UPDATE_SECURITY_ONLY  
                            THEN CASE WHEN _PostponedQueue.TransactionFlags & @TF_UPDATE_CACHEDSECURITY_ONLY = @TF_UPDATE_CACHEDSECURITY_ONLY 
                                THEN 1 ELSE 0 END
                            ELSE IsCachedSecurityCrawl END
        FROM TVF_MSSCrawlPostponedQueue_ContentSourceID(@ContentSourceID) _PostponedQueue
        CROSS APPLY TVF_MSSCrawlURL_DocID(_PostponedQueue.DocID) AS _MSSCrawlURL
        OPTION(FORCE ORDER)
        DELETE TVF_MSSCrawlPostponedQueue_ContentSourceID(@ContentSourceID)
        IF @RefreshEnabled <> 0
        BEGIN
            CREATE TABLE #DocsToRefresh (DocID int)
            CREATE INDEX #IX_DocsToRefresh ON #DocsToRefresh (DocID)
            INSERT INTO MSSCrawlQueue (
                PartitionID,
                CrawlID,                
                StartAddressID,
                DocID,
                TransactionType,
                Scope, 
                TransactionFlags,
                HostDepth,
                EnumerationDepth,
                SourceDocID,
                HostID,
                ContentSourceID)
            OUTPUT inserted.DocID INTO #DocsToRefresh
            SELECT PartitionID,
                @CrawlID,
                StartAddressID,
                DocID,
                @GTHR_CA_MODIFY,
                @SCOPE_SHALLOW,
                TransactionFlags | @TF_REFRESH_ONLY,
                HostDepth,
                EnumerationDepth,
                ParentDocID,
                HostID,
                ContentSourceID
            FROM TVF_MSSCrawlURL_ContentSourceID(@ContentSourceID)
            WHERE IncludeInIncCrawl = 0 AND RefreshNextTime < @TimeNow
            UPDATE _MSSCrawlURL 
            SET CrawlID = @CrawlID 
            FROM #DocsToRefresh
            CROSS APPLY TVF_MSSCrawlURL_DocID(#DocsToRefresh.DocID) AS _MSSCrawlURL
            OPTION(FORCE ORDER)
        END
        CREATE TABLE #DocsToDeleteInIncrementalCrawl (DocID int)
        CREATE INDEX #IX_DocsToDeleteInIncrementalCrawl ON #DocsToDeleteInIncrementalCrawl(DocID)
        INSERT INTO MSSCrawlQueue (
                PartitionID,
                CrawlID,
                StartAddressID, 
                DocID,                  
                TransactionType,
                Scope, 
                TransactionFlags,
                HostDepth,
                EnumerationDepth,
                SourceDocID,
                ContentSourceID,
                HostID,
                DeleteReason)
        OUTPUT inserted.DocID INTO #DocsToDeleteInIncrementalCrawl
        SELECT PartitionID,
                @CrawlID,
                StartAddressID,
                DocID,
                @GTHR_CA_DELETE,
                @SCOPE_DEEP,   
                TransactionFlags, 
                HostDepth,
                EnumerationDepth,
                0, 
                ContentSourceID,
                HostID,
                @DELETE_EXPIRED
        FROM TVF_MSSCrawlURL_ContentSourceID(@ContentSourceID)
        WHERE IncludeInIncCrawlAsDelete = 1
        UPDATE _MSSCrawlURL 
        SET DeletePending = 1, IncludeInIncCrawl = 0, IncludeInMiniCrawl = 0, RefreshNextTime = NULL
        FROM #DocsToDeleteInIncrementalCrawl
        CROSS APPLY TVF_MSSCrawlURL_DocID(#DocsToDeleteInIncrementalCrawl.DocID) AS _MSSCrawlURL
        OPTION(FORCE ORDER)
    END
    --return @MiscOutputData = 1 if there is anything in the queue for this crawl
    --select top 1 instead of using ROWCOUNT after previous inserts because the SP can be 
    --called more than once, if the service crashes
    SELECT TOP 1 DocID 
    FROM TVF_MSSCrawlQueue_CrawlID(@CrawlID)
    SET @MiscOutputData = @@ROWCOUNT
END
IF @ACTION_MASTER_START_MINICRAWL = @CrawlStage
BEGIN
    DECLARE @NumberOfSecurityOnlyCrawls int = 0
    CREATE TABLE #DifferentMiniCrawlIDs(MiniCrawlID int)
    INSERT INTO #DifferentMiniCrawlIDs
    SELECT DISTINCT MiniCrawlID FROM MSSCrawlQueue WITH (nolock) WHERE ContentSourceID = @ContentSourceID AND CrawlID = @MINI_HIGH_PRIORITY_CRAWL_ID
    INSERT INTO #DifferentMiniCrawlIDs
    SELECT DISTINCT MiniCrawlID FROM MSSCrawlQueue WITH (nolock) WHERE ContentSourceID = @ContentSourceID AND CrawlID = @MINI_LOW_PRIORITY_CRAWL_ID
    SELECT @NumberOfSecurityOnlyCrawls = @@ROWCOUNT
    DECLARE @NumberOfMiniCrawls int
    SELECT @NumberOfMiniCrawls = COUNT(DISTINCT MiniCrawlID) FROM #DifferentMiniCrawlIDs WITH (nolock) 
    IF @NumberOfMiniCrawls < 50
    BEGIN
        DECLARE @MiniCrawlID int = @MiscInputData
        IF NOT EXISTS (SELECT CrawlID FROM MSSCrawlHistoryLocal WHERE CrawlID = @MiniCrawlID) 
        BEGIN
            --MiniCrawl never completes, so setting the completed time to current time. The time is required for Crawl log cleanup
            INSERT INTO MSSCrawlHistoryLocal (CrawlID, MiniCrawl, CompletedTime) VALUES (@MiniCrawlID, 1, GetUTCDate() )
            CREATE TABLE #DocsForMiniCrawl (DocID int)
            CREATE INDEX #IX_DocsForMiniCrawl ON #DocsForMiniCrawl (DocID)
            INSERT INTO MSSCrawlQueue (
                    PartitionID,
                    CrawlID,
                    StartAddressID,
                    DocID,
                    TransactionType,
                    Scope, 
                    TransactionFlags,
                    HostDepth,
                    EnumerationDepth,
                    SourceDocID,
                    HostID,
                    ContentSourceID,
                    MiniCrawlID)
            OUTPUT inserted.DocID INTO #DocsForMiniCrawl
            SELECT PartitionID,
                @CrawlID,
                StartAddressID,
                DocID,
                @GTHR_CA_MODIFY,
                _MSSCrawlURL.CrawlScope,
                TransactionFlags | @TF_USE_LAST_MODIFIED,
                HostDepth,
                EnumerationDepth,
                ParentDocID,
                HostID,
                ContentSourceID,
                @MiniCrawlID
            FROM TVF_MSSCrawlURL_ContentSourceID(@ContentSourceID) AS _MSSCrawlURL
            --Mini Crawl will not process ChangeLog Containers that are currently being crawled in other crawls.
            WHERE IncludeInMiniCrawl = 1 AND 
            NOT EXISTS ( SELECT TOP 1 1 FROM TVF_MSSCrawlQueue_DocID(_MSSCrawlURL.DocID))
            UPDATE _MSSCrawlURL 
            SET CrawlID = dbo.fn_MSS_GetCurrentCrawlID(@CrawlID, @MiniCrawlID)
            FROM #DocsForMiniCrawl
            CROSS APPLY TVF_MSSCrawlURL_DocID(#DocsForMiniCrawl.DocID) AS _MSSCrawlURL
            OPTION(FORCE ORDER)
            INSERT INTO MSSChangeLogCookies(PartitionID, DocID, CrawlID, UpdateTime)
            SELECT PartitionID, #DocsForMiniCrawl.DocID, @MiniCrawlID, GetUTCDate()
            FROM #DocsForMiniCrawl
            CROSS APPLY TVF_MSSCrawlURL_DocID(#DocsForMiniCrawl.DocID) AS _MSSCrawlURL
            OPTION(FORCE ORDER)
        END
    END
    SET @MiscOutputData = @NumberOfMiniCrawls * 1000 + @NumberOfSecurityOnlyCrawls
END
IF @ACTION_COMPONENT_QUERY_CRAWL_STATUS = @CrawlStage
BEGIN
    SET @CrawlDone = 1
    IF EXISTS (SELECT TOP 1 1 FROM TVF_MSSCrawlLinks_CrawlID(@CrawlID)) 
        SET @CrawlDone = 0
    IF @CrawlDone = 1 AND EXISTS (SELECT TOP 1 1 FROM TVF_MSSCrawlQueue_CrawlID(@CrawlID))
        SET @CrawlDone = 0
    IF @CrawlDone = 1
        SET @CrawlStatus = @CRAWL_STATUS_DONE
    ELSE
        SET @CrawlStatus = @CRAWL_STATUS_STARTED
END
IF @ACTION_MASTER_UNVISITED_TO_QUEUE = @CrawlStage
BEGIN
    --only for full crawls
    IF NOT EXISTS (SELECT CrawlID FROM MSSCrawlHistoryLocal WHERE CrawlID = @CrawlID) 
    BEGIN
        INSERT INTO MSSCrawlHistoryLocal (CrawlID) VALUES (@CrawlID)
    END
    IF NOT EXISTS (SELECT CrawlID FROM MSSCrawlHistoryLocal WHERE CrawlID = @CrawlID AND UnvisitedToQueue = 1) 
    BEGIN
        UPDATE MSSCrawlHistoryLocal SET UnvisitedToQueue = 1 WHERE CrawlID = @CrawlID
        DECLARE @DeleteUnvisitedMethod int
        SET @DeleteUnvisitedMethod = @MiscInputData
        CREATE TABLE #DocsToDeleteAsUnvisited (DocID int)
        CREATE INDEX #IX_DocsToDeleteAsUnvisited ON #DocsToDeleteAsUnvisited (DocID)
        CREATE TABLE #DocsToRecrawl (DocID int)
        CREATE INDEX #IX_DocsToRecrawl ON #DocsToRecrawl (DocID)
        IF @DeleteUnvisitedMethod = @GTHR_DELETEUNVISITED_DEFAULT
        BEGIN
            --insert unvisited items in the crawl queue to be recrawled, if they are dir links and no hop from the SA
            INSERT INTO MSSCrawlQueue (
                PartitionID,
                CrawlID,
                StartAddressID,
                DocID,
                TransactionType,
                Scope, 
                TransactionFlags,
                HostDepth,
                EnumerationDepth,
                SourceDocID,
                HostID,
                ContentSourceID)
            OUTPUT inserted.DocID INTO #DocsToRecrawl
            SELECT PartitionID,
                @CrawlID,
                StartAddressID, 
                DocID,
                @GTHR_CA_MODIFY,
                @SCOPE_DEEP,
                TransactionFlags,  
                HostDepth,
                EnumerationDepth, 
                ParentDocID,
                HostID,
                ContentSourceID
            FROM TVF_MSSCrawlURL_ContentSourceID(@ContentSourceID)
            WHERE DeletePending = 0 
                AND CrawlID < @CrawlID
                AND TransactionFlags & @TF_FOLLOW_DIRECTORIES != 0
                AND TransactionFlags & @TF_HOST_HOP = 0
        END
        IF @DeleteUnvisitedMethod = @GTHR_DELETEUNVISITED_NONE
        BEGIN
            --insert all unvisited items in the crawl queue to be recrawled
            INSERT INTO MSSCrawlQueue (
                PartitionID,
                CrawlID,
                StartAddressID,
                DocID,
                TransactionType,
                Scope, 
                TransactionFlags,
                HostDepth,
                EnumerationDepth,
                SourceDocID,
                HostID,
                ContentSourceID)
            OUTPUT inserted.DocID INTO #DocsToRecrawl
            SELECT PartitionID,
                @CrawlID,
                StartAddressID, 
                DocID,
                @GTHR_CA_MODIFY,
                @SCOPE_DEEP,
                TransactionFlags,  
                HostDepth,
                EnumerationDepth, 
                ParentDocID,
                HostID,
                ContentSourceID
            FROM TVF_MSSCrawlURL_ContentSourceID(@ContentSourceID)
            WHERE DeletePending = 0 
                AND CrawlID < @CrawlID
        END
        UPDATE _MSSCrawlURL 
        SET CrawlID = @CrawlID 
        FROM #DocsToRecrawl
        CROSS APPLY TVF_MSSCrawlURL_DocID(#DocsToRecrawl.DocID) AS _MSSCrawlURL
        OPTION(FORCE ORDER)
        --documents with DeletePending = 1 have to be processed in this full crawl. documents have DeletePending = 1 when 
        --1. the previous crawl was stopped before the deletes were processed 
        --2. delete transactions were removed from the crawl queue when a continuous crawl was disabled
        --for other documents (DeletePending = 0), insert in the crawl queue as deletes the documents that are not recrawled
        INSERT INTO MSSCrawlQueue (
            PartitionID,
            CrawlID,
            StartAddressID,
            DocID,
            TransactionType,
            Scope, 
            TransactionFlags,
            HostDepth,
            EnumerationDepth,
            SourceDocID,
            ContentSourceID,
            HostID,
            DeleteReason)
        OUTPUT inserted.DocID INTO #DocsToDeleteAsUnvisited
        SELECT PartitionID,
            @CrawlID,
            StartAddressID, 
            DocID,
            @GTHR_CA_DELETE,
            @SCOPE_SHALLOW,
            0,  
            HostDepth,
            EnumerationDepth, 
            ParentDocID,
            ContentSourceID,
            HostID,
            @DELETE_UNVISITED_FULL
        FROM TVF_MSSCrawlURL_ContentSourceID(@ContentSourceID)
        WHERE DeletePending = 1 OR
            (
                DeletePending = 0 
                AND CrawlID < @CrawlID
                AND DocID NOT IN (SELECT DocID FROM #DocsToRecrawl)
                AND DocID NOT IN (SELECT DocID FROM #DocsToDeleteAsUnvisited)
            )
        UPDATE _MSSCrawlURL 
        SET DeletePending = 1, IncludeInIncCrawl = 0, IncludeInMiniCrawl = 0, RefreshNextTime = NULL
        FROM #DocsToDeleteAsUnvisited
        CROSS APPLY TVF_MSSCrawlURL_DocID(#DocsToDeleteAsUnvisited.DocID) AS _MSSCrawlURL
        OPTION(FORCE ORDER)
    END
    --return @MiscOutputData = 1 if there is anything in the queue for this crawl
    --select top 1 instead of using ROWCOUNT after previous inserts because the SP can be 
    --called more than once, if the service crashes
    SELECT TOP 1 DocID 
    FROM TVF_MSSCrawlQueue_CrawlID(@CrawlID)
    SET @MiscOutputData = @@ROWCOUNT
END    
IF @ACTION_MASTER_COMPLETE_CRAWL = @CrawlStage
BEGIN
    IF NOT EXISTS (SELECT CrawlID FROM MSSCrawlHistoryLocal WHERE CrawlID = @CrawlID) 
        INSERT INTO MSSCrawlHistoryLocal (CrawlID) VALUES (@CrawlID)
    IF NOT EXISTS (SELECT CrawlID FROM MSSCrawlHistoryLocal WHERE CrawlID = @CrawlID AND Completed = 1)
    BEGIN
        UPDATE MSSCrawlHistoryLocal SET Completed = 1, CompletedTime = GetUTCDate() WHERE CrawlID = @CrawlID
        EXEC proc_MSS_UpdateHostStats @CrawlID
        DELETE MSSCrawlHostsLog WHERE CrawlID = @CrawlID
    END
    SET @MiscOutputData = 1
    --return MiscOutputData = 0 if there are no documents for the content source
    SELECT TOP 1 1 
    FROM TVF_MSSCrawlURL_ContentSourceID(@ContentSourceID)
    IF @@ROWCOUNT = 0
        SET @MiscOutputData = 0
END
IF @ACTION_MASTER_UPDATE_HOST_STATISTICS = @CrawlStage
BEGIN
    EXEC proc_MSS_UpdateHostStats @CrawlID
END 
IF @ACTION_MASTER_COMPLETE_STOP = @CrawlStage
BEGIN
    DECLARE @BatchSize int
    SET @BatchSize = 1000000
    DELETE TOP (@BatchSize) 
    FROM TVF_MSSCrawlQueue_CrawlID(@CrawlID)
    IF @@ROWCOUNT = @BatchSize
        SET @IsCompleted = 0
    IF @IsCompleted = 1
    BEGIN			        
        DELETE TOP (@BatchSize) 
        FROM TVF_MSSCrawlLinks_CrawlID(@CrawlID)
        IF @@ROWCOUNT = @BatchSize
            SET @IsCompleted = 0
    END
    IF @IsCompleted = 1
    BEGIN
        EXEC proc_MSS_UpdateHostStats @CrawlID
        DELETE MSSCrawlHostsLog WHERE CrawlID = @CrawlID
        IF NOT EXISTS (SELECT CrawlID FROM MSSCrawlHistoryLocal WHERE CrawlID = @CrawlID) 
        BEGIN
            INSERT INTO MSSCrawlHistoryLocal (CrawlID) VALUES (@CrawlID)
        END
        UPDATE MSSCrawlHistoryLocal SET Completed = 1, CompletedTime = GetUTCDate() WHERE CrawlID = @CrawlID
    END
    SET @MiscOutputData = @IsCompleted 
END
IF @CrawlStage = @ACTION_ADMIN_RESET_PARTITION
BEGIN
    TRUNCATE TABLE MSSCrawlQueue
    TRUNCATE TABLE MSSCrawlPostponedQueue
    TRUNCATE TABLE MSSCrawlLinks
    TRUNCATE TABLE MSSCrawlHostList
    TRUNCATE TABLE MSSCrawlURL
    TRUNCATE TABLE MSSCrawlURLLog
    TRUNCATE TABLE MSSCrawlDeletedURL
    TRUNCATE TABLE MSSCrawlDeletedURLLog
    TRUNCATE TABLE MSSCrawlURLReport 
    TRUNCATE TABLE MSSBatchHistory
    TRUNCATE TABLE MSSDocIDsDeleted
    TRUNCATE TABLE MSSDocIDsAvailable
    TRUNCATE TABLE MSSNextDocID 
    TRUNCATE TABLE MSSCrawlHostsLog
    TRUNCATE TABLE MSSCrawlLinksLog
    TRUNCATE TABLE MSSChangeLogCookies
    TRUNCATE TABLE MSSCrawlHistoryLocal
    TRUNCATE TABLE MSSDocMultipleUpdatesLog
END
IF @CrawlStage = @ACTION_ADMIN_DISABLE_GATHERERDB
BEGIN
    DECLARE @ComponentToDisable int
    SET @ComponentToDisable = @MiscInputData
    UPDATE MSSCrawlComponentsLocal WITH(TABLOCKX) SET Status = @STATUS_DISABLED WHERE ComponentID = @ComponentToDisable
    UPDATE TVF_MSSCrawlQueue_ComponentID(@ComponentToDisable)
    SET BatchID = 0, ComponentID = NULL
    WHERE BatchID != 0 
END
IF @CrawlStage = @ACTION_MASTER_FLUSH_CONTINUOUS_CRAWL_QUEUE
BEGIN
    INSERT INTO MSSCrawlPostponedQueue (
        PartitionID,      
        DocID,            
        StartAddressID,   
        ContentSourceID,  
        TransactionType,  
        Scope,            
        TransactionFlags, 
        HostDepth,        
        EnumerationDepth, 
        SourceDocID,      
        HostID,           
        DeleteReason,     
        ExclusionReason,  
        CachedBlob)
    SELECT     
        PartitionID,      
        DocID,            
        StartAddressID,   
        ContentSourceID,  
        TransactionType,  
        Scope,            
        TransactionFlags, 
        HostDepth,        
        EnumerationDepth, 
        SourceDocID,      
        HostID,           
        DeleteReason,     
        ExclusionReason,  
        CachedBlob
    FROM TVF_MSSCrawlQueue_CrawlID(@MINI_HIGH_PRIORITY_CRAWL_ID)
    WHERE ContentSourceID = @ContentSourceID
    UNION 
    SELECT     
        PartitionID,      
        DocID,            
        StartAddressID,   
        ContentSourceID,  
        TransactionType,  
        Scope,            
        TransactionFlags, 
        HostDepth,        
        EnumerationDepth, 
        SourceDocID,      
        HostID,           
        DeleteReason,     
        ExclusionReason,  
        CachedBlob
    FROM TVF_MSSCrawlQueue_CrawlID(@MINI_LOW_PRIORITY_CRAWL_ID)
    WHERE ContentSourceID = @ContentSourceID
    DELETE TVF_MSSCrawlQueue_CrawlID(@MINI_HIGH_PRIORITY_CRAWL_ID)		
    WHERE ContentSourceID = @ContentSourceID
    DELETE TVF_MSSCrawlQueue_CrawlID(@MINI_LOW_PRIORITY_CRAWL_ID)		
    WHERE ContentSourceID = @ContentSourceID
END
IF @CrawlStage = @ACTION_MASTER_CHECK_FLUSH_LINKS_DONE
BEGIN
    SET @MiscOutputData = 0
    IF NOT EXISTS ( SELECT TOP 1 1 FROM TVF_MSSCrawlLinks_CrawlID(@MINI_HIGH_PRIORITY_CRAWL_ID) WHERE ContentSourceID = @ContentSourceID)
    AND NOT EXISTS ( SELECT TOP 1 1 FROM TVF_MSSCrawlLinks_CrawlID(@MINI_LOW_PRIORITY_CRAWL_ID) WHERE ContentSourceID = @ContentSourceID)
        SET @MiscOutputData = 1
END
COMMIT TRANSACTION
RETURN 1
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ProcessDelete' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ProcessDelete
GO
CREATE PROCEDURE dbo.proc_MSS_ProcessDelete
    @PartitionID int,
    @DocID int,
    @CrawlID int,
    @HisCommitCrawlID int,
    @DeleteReason tinyint,
    @HisTransactionFlags int,
    @ErrorID int,
    @ErrorLevel tinyint,
    @AccessURL nvarchar(4000), 
    @AccessHash int, 
    @LogLevel int,
    @ErrorCount int,
    @ExclusionReason int,
    @SPOIndexTypeName nvarchar(80),
    @TenantID uniqueidentifier,
    @EndPathFlag tinyint
AS
DECLARE @ERRORLEVEL_SUCCESS tinyint SET @ERRORLEVEL_SUCCESS = 0 DECLARE @ERRORLEVEL_WARNING tinyint SET @ERRORLEVEL_WARNING = 1 DECLARE @ERRORLEVEL_ERROR tinyint SET @ERRORLEVEL_ERROR = 2
DECLARE @GTHR_CA_ADD tinyint SET @GTHR_CA_ADD = 0 DECLARE @GTHR_CA_DELETE tinyint SET @GTHR_CA_DELETE = 1 DECLARE @GTHR_CA_MODIFY tinyint SET @GTHR_CA_MODIFY = 2 DECLARE @GTHR_CA_MOVE_RENAME tinyint SET @GTHR_CA_MOVE_RENAME = 3 
DECLARE @CRAWLTYPE_FULL int SET @CRAWLTYPE_FULL = 1 DECLARE @CRAWLTYPE_INCREMENTAL int SET @CRAWLTYPE_INCREMENTAL = 2 DECLARE @CRAWLTYPE_DELETE int SET @CRAWLTYPE_DELETE = 6 
DECLARE @TF_DIRECTORY int = 0x0004 DECLARE @TF_FOLLOW_DIRECTORIES int = 0x0008 DECLARE @TF_USES_EXTENDED_DIRLINKS int = 0x0200 DECLARE @TF_USE_LAST_MODIFIED int = 0x0040 DECLARE @TF_HOST_HOP int = 0x00010000 DECLARE @TF_UPDATE_SECURITY_ONLY int = 0x2000000 DECLARE @TF_UPDATE_CACHEDSECURITY_ONLY int = 0x0200000 DECLARE @TF_IGNORE_SITE_DELETE int = 0x00000400 DECLARE @TF_IGNORE_HOST_HOP int = 0x0000800 DECLARE @TF_POSTPONE_SECURITY_MINICRAWL int = 0x00004000 DECLARE @TF_USE_CHANGELOG int = 0x0001000 DECLARE @TF_REFRESH_ONLY int = 0x01000000 DECLARE @TF_FORCE_FULL_CRAWL int = 0x10000000 DECLARE @TF_DELETE_FROM_RENAME int = 0x20000000 DECLARE @TF_ONENOTE_PAGE int = 0x40000000
DECLARE @DELETE_ERROR tinyint SET @DELETE_ERROR = 1 DECLARE @DELETE_CRAWL tinyint SET @DELETE_CRAWL = 2 DECLARE @DELETE_UNVISITED_FULL tinyint SET @DELETE_UNVISITED_FULL = 3 DECLARE @DELETE_UNVISITED_INC tinyint SET @DELETE_UNVISITED_INC = 4 DECLARE @DELETE_UNVISITED_LOG tinyint SET @DELETE_UNVISITED_LOG = 5 DECLARE @DELETE_RECURSIVE tinyint SET @DELETE_RECURSIVE = 6 DECLARE @DELETE_EXCLUDED tinyint SET @DELETE_EXCLUDED = 7 DECLARE @DELETE_CHANGELOG tinyint SET @DELETE_CHANGELOG = 8 DECLARE @DELETE_EXPIRED tinyint SET @DELETE_EXPIRED = 9
DECLARE @URLIDDeleted bigint
--
-- Do not insert in MSSCrawlDeletedURL documents that were never committed, unless they were excluded documents.
--
IF @HisCommitCrawlID != 0 OR @DeleteReason = @DELETE_EXCLUDED OR @HisTransactionFlags & @TF_FOLLOW_DIRECTORIES != 0
BEGIN
    INSERT INTO MSSCrawlDeletedURL (
        PartitionID,
        CrawlID,
        DocID,
        AccessURL,
        AccessHash,
        SPOIndexTypeName,
        TenantID,
        EndPathFlag
        )
    VALUES (
        @PartitionID,
        @CrawlID,
        @DocID,
        @AccessURL,
        @AccessHash,
        @SPOIndexTypeName,
        @TenantID,
        @EndPathFlag
        )
    SET @URLIDDeleted = @@IDENTITY
    DELETE TVF_MSSCrawlURL_DocID(@DocID) 
    OUTPUT @URLIDDeleted,
        @DeleteReason,
        @ExclusionReason,
        @CrawlID,
        @ErrorID,
        @ErrorLevel,
        @LogLevel,
        DELETED.PartitionID,
        DELETED.DocID,
        DELETED.StartAddressID,
        DELETED.ContentSourceID,
        DELETED.HostID,
        DELETED.CrawlID,
        DELETED.SecurityUpdateCrawlID,
        DELETED.CommitCrawlID,
        DELETED.FirstCrawlID,
        DELETED.DeletePending,
        DELETED.AccessURL,
        DELETED.AccessHash,
        DELETED.CompactURL,
        DELETED.CompactHash,
        DELETED.TransactionFlags,
        DELETED.HostDepth,
        DELETED.EnumerationDepth,
        DELETED.ParentDocID,
        DELETED.ParentHostID,
        DELETED.ParentSeqID,
        DELETED.ChangeLogCookie,
        DELETED.ChangeLogCookieEnd,
        DELETED.ChangeLogCookieType,
        DELETED.IndexType,
        DELETED.MD5,
        DELETED.PropMD5,
        DELETED.LastModifiedTime,
        DELETED.FolderDelCount,
        DELETED.EndPathFlag,
        DELETED.CrawlScope,
        DELETED.IsCachedSecurityCrawl,
        DELETED.SecurityID,
        DELETED.PHFlags,
        DELETED.RetryCount,
        DELETED.DelayRetryCount,
        DELETED.IncludeInIncCrawl,
        DELETED.IncludeInSecCrawl,
        DELETED.IncludeInMiniCrawl,
        DELETED.RefreshBucket,
        DELETED.RefreshPromoteCount,
        DELETED.RefreshNextTime,
        DELETED.ErrorID,
        DELETED.ErrorLevel,
        DELETED.ErrorCount,
        DELETED.ErrorDeleteCount,
        DELETED.FirstErrorTime,
        DELETED.FirstErrorDeleteTime,
        DELETED.SecurityUpdateErrorID,
        DELETED.LogLevel,
        DELETED.SDHash,
        DELETED.AccessHash256,
        DELETED.CommitSecurityCrawlID,
        DELETED.IncludeInIncCrawlAsDelete
    INTO MSSCrawlDeletedURLLog (
        UrlId,
        DeleteReason,
        ExclusionReason,
        DeleteCrawlID,
        DeleteErrorID,
        DeleteErrorLevel,
        DeleteLogLevel,
        PartitionID,
        DocID,
        StartAddressID,
        ContentSourceID,
        HostID,
        CrawlID,
        SecurityUpdateCrawlID,
        CommitCrawlID,
        FirstCrawlID,
        DeletePending,
        AccessURL,
        AccessHash,
        CompactURL,
        CompactHash,
        TransactionFlags,
        HostDepth,
        EnumerationDepth,
        ParentDocID,
        ParentHostID,
        ParentSeqID,
        ChangeLogCookie,
        ChangeLogCookieEnd,
        ChangeLogCookieType,
        IndexType,
        MD5,
        PropMD5,
        LastModifiedTime,
        FolderDelCount,
        EndPathFlag,
        CrawlScope,
        IsCachedSecurityCrawl,
        SecurityID,
        PHFlags,
        RetryCount,
        DelayRetryCount,
        IncludeInIncCrawl,
        IncludeInSecCrawl,
        IncludeInMiniCrawl,
        RefreshBucket,
        RefreshPromoteCount,
        RefreshNextTime,
        ErrorID,
        ErrorLevel,
        ErrorCount,
        ErrorDeleteCount,
        FirstErrorTime,
        FirstErrorDeleteTime,
        SecurityUpdateErrorID,
        LogLevel,
        SDHash,
        AccessHash256,
        CommitSecurityCrawlID,
        IncludeInIncCrawlAsDelete
)
    UPDATE TVF_MSSCrawlURLReport_URLID(@DocID) 
    SET URLID = @URLIDDeleted, 
        IsDeleted = 1, 
        ErrorID = @ErrorID, 
        ErrorLevel = @ErrorLevel, 
        DeleteReason = @DeleteReason, 
        ExclusionReason = @ExclusionReason, 
        LogLevel = @LogLevel, 
        TimeStamp = GetUTCDate(), 
        IsCommitted = 1,
        ErrorCount = @ErrorCount
    WHERE IsDeleted = 0
END
ELSE
BEGIN
    DELETE TVF_MSSCrawlURL_DocID(@DocID) 
    DELETE TVF_MSSCrawlURLReport_URLID(@DocID)
    WHERE IsDeleted = 0
END
--delete the transaction from the crawl queue, even if Document is getting processed (have a valid BatchID).
--Commit should ignore the documents which has valid BatchID
DELETE TVF_MSSCrawlQueue_DocID(@DocID)
DELETE TVF_MSSCrawlPostponedQueue_DocID(@DocID) 
--Recycle the DocIDs
IF NOT EXISTS (SELECT DocID FROM MSSDocIDsDeleted WHERE DocID = @DocID) 
BEGIN
    INSERT INTO MSSDocIDsDeleted (DocID, DeletedTime) VALUES (@DocID, GetUTCDate())
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ProcessCommitted' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ProcessCommitted
GO
CREATE PROCEDURE dbo.proc_MSS_ProcessCommitted
@DocID int,
@CrawlID int, 
@CrawlType int,
@TransactionType tinyint, 
@Scope tinyint, 
@TransactionFlags int, 
@CompactURL nvarchar(80), @CompactHash int, 
@ParentCompactURL nvarchar(80), @ParentCompactHash int, 
@DisplayURL nvarchar(4000),  @DisplayHash int, 
@LastModifiedTime bigint, 
@EndPathFlag tinyint, 
@PropMD5 int, 
@MD5 int, 
@FolderDelCount int, 
@HostDepth int, @EnumerationDepth int, 
@RetryCount int, @DelayRetryCount int,
@IndexType bit, 
@SeqID bigint, 
@ExclusionReason tinyint,
@ChangeLogCookie varbinary(8000), 
@ChangeLogCookieEnd varbinary(8000),
@ChangeLogCookieType tinyint,
@ErrorDesc nvarchar(1024),
@hrResult int,
@TransactionStatus int,
@ErrorID int, @ErrorLevel tinyint, @MarkDelete bit,
@SecurityID nvarchar(40) ,
@PHFlags int,
@LogLevel int,
@RecrawlErrorCount int, @RecrawlErrorInterval int,
@ErrorCountAllowed int, @ErrorIntervalAllowed int,
@ErrorDeleteCountAllowed int, @ErrorDeleteIntervalAllowed int,
@SDHash varbinary(32),
@MiniCrawlID int,
@TenantID uniqueidentifier,
@RefreshBucket tinyint,
@RefreshPromoteCount smallint,
@RefreshInterval int,
@DeleteAfterManyErrors bit,
@LastRepositoryModifiedTime bigint,
@SPOIndexTypeName nvarchar(80),
@SCSClientID nvarchar(64)
AS
SET NOCOUNT ON  
DECLARE @ERRORLEVEL_SUCCESS tinyint SET @ERRORLEVEL_SUCCESS = 0 DECLARE @ERRORLEVEL_WARNING tinyint SET @ERRORLEVEL_WARNING = 1 DECLARE @ERRORLEVEL_ERROR tinyint SET @ERRORLEVEL_ERROR = 2
DECLARE @GTHR_CA_ADD tinyint SET @GTHR_CA_ADD = 0 DECLARE @GTHR_CA_DELETE tinyint SET @GTHR_CA_DELETE = 1 DECLARE @GTHR_CA_MODIFY tinyint SET @GTHR_CA_MODIFY = 2 DECLARE @GTHR_CA_MOVE_RENAME tinyint SET @GTHR_CA_MOVE_RENAME = 3 
DECLARE @SCOPE_SHALLOW tinyint SET @SCOPE_SHALLOW = 0X0001 DECLARE @SCOPE_DEEP tinyint SET @SCOPE_DEEP = 0X0002
DECLARE @CRAWLTYPE_FULL int SET @CRAWLTYPE_FULL = 1 DECLARE @CRAWLTYPE_INCREMENTAL int SET @CRAWLTYPE_INCREMENTAL = 2 DECLARE @CRAWLTYPE_DELETE int SET @CRAWLTYPE_DELETE = 6 
DECLARE @TF_DIRECTORY int = 0x0004 DECLARE @TF_FOLLOW_DIRECTORIES int = 0x0008 DECLARE @TF_USES_EXTENDED_DIRLINKS int = 0x0200 DECLARE @TF_USE_LAST_MODIFIED int = 0x0040 DECLARE @TF_HOST_HOP int = 0x00010000 DECLARE @TF_UPDATE_SECURITY_ONLY int = 0x2000000 DECLARE @TF_UPDATE_CACHEDSECURITY_ONLY int = 0x0200000 DECLARE @TF_IGNORE_SITE_DELETE int = 0x00000400 DECLARE @TF_IGNORE_HOST_HOP int = 0x0000800 DECLARE @TF_POSTPONE_SECURITY_MINICRAWL int = 0x00004000 DECLARE @TF_USE_CHANGELOG int = 0x0001000 DECLARE @TF_REFRESH_ONLY int = 0x01000000 DECLARE @TF_FORCE_FULL_CRAWL int = 0x10000000 DECLARE @TF_DELETE_FROM_RENAME int = 0x20000000 DECLARE @TF_ONENOTE_PAGE int = 0x40000000
DECLARE @PRTH_S_NOT_MODIFIED int SET @PRTH_S_NOT_MODIFIED = 0x41203 DECLARE @GTHR_E_URL_EXCLUDED int SET @GTHR_E_URL_EXCLUDED = 0x80040d07 DECLARE @GTHR_S_NO_INDEX int SET @GTHR_S_NO_INDEX = 0x40D90 DECLARE @WSS_TOKEN_TOO_EARLY int SET @WSS_TOKEN_TOO_EARLY = 0x810200BC DECLARE @PRTH_E_ACCESS_DENIED int SET @PRTH_E_ACCESS_DENIED = 0x80041205 DECLARE @PRTH_E_OBJ_NOT_FOUND int SET @PRTH_E_OBJ_NOT_FOUND = 0x80041201 DECLARE @STS_NO_INDEX int SET @STS_NO_INDEX = 0x0004123A DECLARE @PRTH_E_SHAREPOINT_VERSION_UPGRADE int SET @PRTH_E_SHAREPOINT_VERSION_UPGRADE = 0x8004FD36 DECLARE @DOCPARSING_E_MALFORMED_FILE int SET @DOCPARSING_E_MALFORMED_FILE = 0x8004FE3F 
DECLARE @DELETE_ERROR tinyint SET @DELETE_ERROR = 1 DECLARE @DELETE_CRAWL tinyint SET @DELETE_CRAWL = 2 DECLARE @DELETE_UNVISITED_FULL tinyint SET @DELETE_UNVISITED_FULL = 3 DECLARE @DELETE_UNVISITED_INC tinyint SET @DELETE_UNVISITED_INC = 4 DECLARE @DELETE_UNVISITED_LOG tinyint SET @DELETE_UNVISITED_LOG = 5 DECLARE @DELETE_RECURSIVE tinyint SET @DELETE_RECURSIVE = 6 DECLARE @DELETE_EXCLUDED tinyint SET @DELETE_EXCLUDED = 7 DECLARE @DELETE_CHANGELOG tinyint SET @DELETE_CHANGELOG = 8 DECLARE @DELETE_EXPIRED tinyint SET @DELETE_EXPIRED = 9 
DECLARE @STATUS_OK int SET @STATUS_OK = 1 DECLARE @STATUS_NOTINITIALIZED int SET @STATUS_NOTINITIALIZED = 0 DECLARE @STATUS_DISABLED int SET @STATUS_DISABLED = 3 DECLARE @STATUS_REMOUNT int SET @STATUS_REMOUNT = 4 DECLARE @STATUS_INACTIVE int SET @STATUS_INACTIVE= 5 DECLARE @STATUS_DISABLED_FOR_REMOVE int SET @STATUS_DISABLED_FOR_REMOVE = 6
DECLARE @LOG_LEVEL_LOW tinyint SET @LOG_LEVEL_LOW = 0 DECLARE @LOG_LEVEL_MEDIUM tinyint SET @LOG_LEVEL_MEDIUM = 1 DECLARE @LOG_LEVEL_HIGH tinyint SET @LOG_LEVEL_HIGH = 2 DECLARE @LOG_LEVEL_IMPORTANT tinyint SET @LOG_LEVEL_IMPORTANT = 3
DECLARE @TS_RETRY int SET @TS_RETRY = 3
DECLARE @MINI_HIGH_PRIORITY_CRAWL_ID int SET @MINI_HIGH_PRIORITY_CRAWL_ID = 1 DECLARE @MINI_LOW_PRIORITY_CRAWL_ID int SET @MINI_LOW_PRIORITY_CRAWL_ID = 2
DECLARE @MAX_SECURITY_UPDATE_ERRORS int = 10
DECLARE
@HisPartitionID int,
@HisStartAddressID int,
@HisContentSourceID int,
@HisAccessURL nvarchar(4000), 
@HisAccessHash int, 
@HisCrawlID int,
@HisCommitCrawlID int, 
@HisCommitSecurityCrawlID int, 
@HisPropMD5 int,
@HisErrorID int,
@HisErrorLevel tinyint,
@HisParentDocID int,
@HisLastModifiedTime bigint,
@HisTransactionFlags int,
@HisFolderDelCount int,
@HisErrorCount smallint,
@HisErrorDeleteCount smallint,
@HisSecurityUpdateErrorID int,
@HisHostID int,
@HisLogLevel tinyint,
@HisFirstErrorTime datetime,
@HisFirstErrorDeleteTime datetime,
@HisFirstCrawlID int,
@HisDeletePending bit,
@DeleteReason tinyint,
@SourceDocID int,
@ResetMarkDelete bit,
@StopRecrawling bit,
@ChildrenCount int,
@IncludeInIncCrawl bit,
@IncludeInSecCrawl bit,
@HisChangeLogCookieType int,
@OutOfOrderSecurityError bit,
@IncludeInMiniCrawl bit,
@CurrentCrawlID int
DECLARE @TransactionFlagsUniqueMask int = @TF_UPDATE_CACHEDSECURITY_ONLY | @TF_UPDATE_SECURITY_ONLY | @TF_REFRESH_ONLY
DECLARE @NotModifiedErrorID int = 1
DECLARE @OutOfOrderUpdateErrorID int = 3
SET @IncludeInSecCrawl = 0
SET @OutOfOrderSecurityError = 0
SET @IncludeInMiniCrawl = 0
SET @CurrentCrawlID = dbo.fn_MSS_GetCurrentCrawlID(@CrawlID, @MiniCrawlID)
SELECT @HisPartitionID = PartitionID,
        @HisCrawlID = CrawlID, 
        @HisCommitCrawlID = CommitCrawlID, 
        @HisCommitSecurityCrawlID = CommitSecurityCrawlID,
        @HisPropMD5 = PropMD5, 
        @HisLastModifiedTime = LastModifiedTime, 
        @HisFolderDelCount = FolderDelCount, 
        @HisTransactionFlags = TransactionFlags,
        @HisErrorID = ErrorID, 
        @HisErrorCount = ErrorCount, 
        @HisParentDocID = ParentDocID, 
        @HisStartAddressID = StartAddressID, 
        @HisContentSourceID = ContentSourceID,
        @HisAccessURL = AccessURL, 
        @HisAccessHash = AccessHash, 
        @HisHostID = HostID, 
        @HisErrorLevel = ErrorLevel,
        @HisErrorDeleteCount = ErrorDeleteCount,
        @HisSecurityUpdateErrorID = SecurityUpdateErrorID,
        @HisLogLevel = LogLevel,
        @HisFirstErrorTime = FirstErrorTime,
        @HisFirstErrorDeleteTime = FirstErrorDeleteTime,
        @HisFirstCrawlID = FirstCrawlID,
        @IncludeInSecCrawl = IncludeInSecCrawl,
        @HisChangeLogCookieType = ChangeLogCookieType,
        @HisDeletePending = DeletePending
FROM TVF_MSSCrawlURL_DocID(@DocID)
DECLARE @rc int = @@ROWCOUNT
-- ignore commit for not found or mismatched documents
IF @rc = 0
    OR (@HisDeletePending <> 0 AND @TransactionType != @GTHR_CA_DELETE)
    OR (@HisDeletePending = 0 AND @TransactionType = @GTHR_CA_DELETE)
BEGIN
    IF (@rc <> 0 AND @HisDeletePending = 0 AND @TransactionType = @GTHR_CA_DELETE)
    BEGIN
        -- this shouldn't happen, log the mismatch
        INSERT INTO MSSCrawlLinksLog (PartitionID, DocID, CrawlID, AccessURL, AccessHash, Reason, StartAddressID, SourceDocID, HostID, SourceHostID, HisStartAddressID, HisParentDocID)
        VALUES (@HisPartitionID, @DocID, @CrawlID, @HisAccessURL, @HisAccessHash, 6, @HisStartAddressID, 0, @HisHostID, 0, @HisStartAddressID, @HisParentDocID)
    END
    DELETE TVF_MSSCrawlQueue_SeqID(@SeqID)
    goto _Done
END
--Retry
IF @TransactionStatus = @TS_RETRY
BEGIN
    UPDATE TVF_MSSCrawlURL_DocID(@DocID)
    SET RetryCount = CASE WHEN @RetryCount < 20000 THEN @RetryCount ELSE 20000 END, 
        DelayRetryCount = CASE WHEN @DelayRetryCount < 20000 THEN @DelayRetryCount ELSE 20000 END
    IF EXISTS 
        (SELECT SeqID 
        FROM TVF_MSSCrawlQueue_DocID(@DocID)
        WHERE LastCrawlID = @CurrentCrawlID AND
	        TransactionType = @TransactionType AND
	        Scope = @Scope AND 
	        TransactionFlags & @TransactionFlagsUniqueMask = @TransactionFlags & @TransactionFlagsUniqueMask AND
	        SeqID != @SeqID)
    BEGIN
        --already a transaction in the queue with the exact unique key but different SeqID
        --update would fail with unique key violation
        --there is no need for this transaction (the other one is enough) so removing this one
        DELETE TVF_MSSCrawlQueue_SeqID(@SeqID) 
    END
    ELSE
    BEGIN
        UPDATE TVF_MSSCrawlQueue_SeqID(@SeqID)
        SET BatchID = 0, ComponentID = NULL, TransactionFlags = @TransactionFlags 
    END
    goto _Done
END
IF @ChangeLogCookie = 0x
BEGIN
    SET @ChangeLogCookie = NULL
    SET @ChangeLogCookieType = 0
END
--partial update
IF @CrawlType = @CRAWLTYPE_INCREMENTAL 
    AND @ChangeLogCookie IS NOT NULL 
    AND @ErrorLevel != @ERRORLEVEL_ERROR 
    AND @hrResult != @PRTH_E_SHAREPOINT_VERSION_UPGRADE
    AND @ChangeLogCookieEnd IS NOT NULL
    AND @TransactionFlags & @TF_UPDATE_SECURITY_ONLY = 0
BEGIN
    INSERT INTO MSSChangeLogCookies (
        PartitionID,
        ChangeLogCookieType_old,
        ChangeLogCookieType_new,
        ChangeLogCookie_old,
        ChangeLogCookie_new,
        ChangeLogCookie_end,
        CrawlID,
        DocID,
        UpdateTime,
        ErrorID)
    SELECT PartitionID,
        ChangeLogCookieType, 
        @ChangeLogCookieType, 
        ChangeLogCookie, 
        @ChangeLogCookie, 
        @ChangeLogCookieEnd, 
        CrawlID, 
        @DocID, 
        GetUTCDate(),
        @ErrorID
    FROM TVF_MSSCrawlURL_DocID(@DocID)
    if @HisTransactionFlags & @TF_FORCE_FULL_CRAWL != 0
    BEGIN
        SET @TransactionFlags = @TransactionFlags | @TF_FORCE_FULL_CRAWL 
    END
    UPDATE TVF_MSSCrawlURL_DocID(@DocID)
    SET  TransactionFlags = @TransactionFlags,
        ChangeLogCookie = @ChangeLogCookie,
        ChangeLogCookieType = @ChangeLogCookieType,
        ChangeLogCookieEnd = @ChangeLogCookieEnd,
        RetryCount = 0,
        DelayRetryCount = 0
    UPDATE TVF_MSSCrawlQueue_SeqID(@SeqID)
    SET TransactionFlags = @TransactionFlags, BatchID = 0, ComponentID = NULL
    goto _Done
END
SET @ResetMarkDelete = 0
SET @StopRecrawling = 0
IF @TransactionFlags & @TF_UPDATE_SECURITY_ONLY <> 0
BEGIN
    SET @MarkDelete = 0
END
ELSE
BEGIN
    --don't delete on not found/access denied, unless ErrorDeleteCountAllowed = 0 (file shares)
    IF(@hrResult = @PRTH_E_ACCESS_DENIED OR @hrResult = @PRTH_E_OBJ_NOT_FOUND) AND
        (@HisCommitCrawlID != 0 OR @TransactionFlags & @TF_FOLLOW_DIRECTORIES <> 0 OR @LogLevel = @LOG_LEVEL_HIGH) AND
        @ErrorDeleteCountAllowed > 0 
    BEGIN
        SET @MarkDelete = 0
        SET @ResetMarkDelete = 1
    END
    --stop recrawling delete errors
    IF @HisParentDocID != -1 AND 
       (@hrResult = @PRTH_E_ACCESS_DENIED OR @hrResult = @PRTH_E_OBJ_NOT_FOUND) AND
        @ErrorDeleteCountAllowed > 0 AND
        (@HisErrorDeleteCount >= @ErrorDeleteCountAllowed AND @HisFirstErrorDeleteTime IS NOT NULL AND DATEDIFF(hh, @HisFirstErrorDeleteTime, GetUTCDate()) > @ErrorDeleteIntervalAllowed)
    BEGIN
        SET @StopRecrawling = 1
    END
    --stop recrawling other errors
    IF @HisParentDocID != -1 AND 
       @ErrorLevel = @ERRORLEVEL_ERROR AND
       NOT(@hrResult = @PRTH_E_ACCESS_DENIED OR @hrResult = @PRTH_E_OBJ_NOT_FOUND) AND
       @HisErrorCount >= @ErrorCountAllowed AND
       @HisFirstErrorTime IS NOT NULL AND 
       DATEDIFF(hh, @HisFirstErrorTime, GetUTCDate()) > @ErrorIntervalAllowed
    BEGIN
        SET @StopRecrawling = 1
    END
END    
IF @TransactionType = @GTHR_CA_DELETE
BEGIN
    SELECT @DeleteReason = DeleteReason, @ExclusionReason = ExclusionReason, @SourceDocID = SourceDocID
    FROM TVF_MSSCrawlQueue_SeqID(@SeqID)
    IF @SourceDocID IS NULL
    BEGIN
        SET @SourceDocID = -1
    END
    IF @ErrorLevel != @ERRORLEVEL_ERROR
    BEGIN
        IF @DeleteReason != @DELETE_ERROR AND @DeleteReason != @DELETE_EXCLUDED
        BEGIN
            --ErrorID = 2 means Deleted by the gatherer
            SET @ErrorID = 2 
            SET @ErrorLevel = @ERRORLEVEL_SUCCESS
        END
        ELSE
        BEGIN
            SET @ErrorID = @HisErrorID
            SET @ErrorLevel = @HisErrorLevel
        END
        SET @LogLevel = @HisLogLevel
    END
END
IF @TransactionFlags & @TF_UPDATE_SECURITY_ONLY = 0
BEGIN
    IF NOT EXISTS (SELECT HostID FROM MSSCrawlHostsLog WITH(NOLOCK) WHERE CrawlID = @CrawlID AND HostID = @HisHostID)
    BEGIN
        INSERT INTO MSSCrawlHostsLog (CrawlID, HostID) VALUES (@CrawlID, @HisHostID)
    END
END    
IF @TransactionType != @GTHR_CA_DELETE AND @ErrorLevel != @ERRORLEVEL_ERROR and ( @HisCommitCrawlID > @CurrentCrawlID OR @HisCommitSecurityCrawlID > @CurrentCrawlID)
BEGIN
    DECLARE @ConflictType int
    DECLARE @ConflictCrawlID int
    --Out of order can happen in four different ways as listed in the following table
    --In the below column ContentX represents the content was updated in Crawl X. Similarly for Security.
    --LastCrawlId   CurrentCrawlID      Case Number
    --Content2      Content1            1
    --Cotnent2      Security1           2
    --Security2     Security1           3
    --Security2     Content1            4
    --Except for the first case all three cases can be marked as Security Error if the document does not previously fail with an out of order content error.
    IF @HisErrorID != @OutOfOrderUpdateErrorID AND          --Previously the document should not be in Out of Order Error
        (@TransactionFlags & @TF_UPDATE_SECURITY_ONLY = 0 AND @HisCommitCrawlID <= @CurrentCrawlID) --Case 4
    BEGIN
        SET @ConflictType = 6
        SET @OutOfOrderSecurityError = 1
        SET @HisSecurityUpdateErrorID = @OutOfOrderUpdateErrorID
    END
    ELSE    -- Case 1,2 and 3
    BEGIN
        IF @TransactionFlags & @TF_UPDATE_SECURITY_ONLY != 0
            SET @ConflictType = 5
        ELSE IF @HisErrorID = @OutOfOrderUpdateErrorID
            SET @ConflictType = 7
        ELSE
            SET @ConflictType = 1
        SET @ErrorLevel = @ERRORLEVEL_ERROR
        SET @ErrorID = @OutOfOrderUpdateErrorID
    END
    SET @ConflictCrawlID = CASE WHEN @HisCommitCrawlID > @HisCommitSecurityCrawlID THEN @HisCommitCrawlID ELSE @HisCommitSecurityCrawlID END
    INSERT INTO MSSDocMultipleUpdatesLog (
        PartitionID,
        DocID,
        LastCrawlID,
        CurrentCrawlID,
        MiniCrawlID,
        TransactionType,
        TransactionFlags,
        Scope,
        Type)
    VALUES(
        @HisPartitionID,
        @DocID,
        @ConflictCrawlID,
        @CurrentCrawlID,
        @MiniCrawlID,
        @TransactionType,
        @TransactionFlags,
        @Scope,
        @ConflictType)
END
--delete from deleted table
--if the document is deleted it will be inserted in the Deleted table when the delete is processed   
DECLARE @URLIDDeleted bigint
SELECT @URLIDDeleted = URLID 
FROM TVF_MSSCrawlDeletedURL_AccessHash(@HisAccessHash, @HisAccessURL, @HisPartitionID)
IF @@ROWCOUNT > 0
BEGIN
    DELETE TVF_MSSCrawlDeletedURL_URLID(@URLIDDeleted) 
    DELETE TVF_MSSCrawlURLReport_URLID(@URLIDDeleted) 
    WHERE IsDeleted = 1
END
IF @GTHR_CA_DELETE = @TransactionType
BEGIN
    IF @ErrorLevel = @ERRORLEVEL_ERROR
    BEGIN
        INSERT INTO MSSCrawlPostponedQueue (
            PartitionID,      
            DocID,            
            StartAddressID,   
            ContentSourceID,  
            TransactionType,  
            Scope,            
            TransactionFlags, 
            HostDepth,        
            EnumerationDepth, 
            SourceDocID,      
            HostID,
            DeleteReason,     
            ExclusionReason)
        VALUES (
            @HisPartitionID,      
            @DocID,            
            @HisStartAddressID,   
            @HisContentSourceID,  
            @TransactionType,  
            @Scope,            
            @TransactionFlags, 
            @HostDepth,        
            @EnumerationDepth, 
            @SourceDocID,      
            @HisHostID,
            @DeleteReason,     
            @ExclusionReason)
    END
    ELSE
    BEGIN
        EXEC dbo.proc_MSS_ProcessDelete
            @HisPartitionID,
            @DocID,
            @CurrentCrawlID,
            @HisCommitCrawlID,
            @DeleteReason,
            @HisTransactionFlags,
            @ErrorID,
            @ErrorLevel,
            @HisAccessURL, 
            @HisAccessHash, 
            @LogLevel,
            @HisErrorCount,
            @ExclusionReason,
            @SPOIndexTypeName,
            @TenantID,
            @EndPathFlag
    END
END         
ELSE 
--Not a Delete Transaction
BEGIN
    --If MarkDelete = 1 then insert into the queue a delete transaction
    IF @MarkDelete = 1
    BEGIN
        DECLARE @DeleteCrawlID int
        SET @DeleteCrawlID = @CrawlID
        IF @CrawlID = @MINI_HIGH_PRIORITY_CRAWL_ID
            SET @DeleteCrawlID = @MINI_LOW_PRIORITY_CRAWL_ID
        INSERT INTO MSSCrawlQueue (
            PartitionID,
            CrawlID,
            StartAddressID, 
            DocID,                  
            TransactionType,
            Scope, 
            TransactionFlags,
            HostDepth,
            EnumerationDepth,
            SourceDocID,
            ContentSourceID,
            HostID,
            DeleteReason,
            ExclusionReason,
            MiniCrawlID)
        VALUES(
            @HisPartitionID,
            @DeleteCrawlID,
            @HisStartAddressID,
            @DocID,
            @GTHR_CA_DELETE,
            @SCOPE_DEEP,   
            @TransactionFlags, 
            0, --HostDepth,
            0, --EnumerationDepth,
            0, --SourceDocID,
            @HisContentSourceID,
            @HisHostID,
            CASE WHEN @hrResult = @GTHR_E_URL_EXCLUDED THEN @DELETE_EXCLUDED ELSE @DELETE_ERROR END,
            @ExclusionReason,
            @MiniCrawlID )
        UPDATE TVF_MSSCrawlURL_DocID(@DocID) 
        SET LastModifiedTime = 0,
            ErrorID = @ErrorID,
            ErrorLevel = @ErrorLevel,
            LogLevel = @LogLevel,
            DeletePending = 1,
            IncludeInIncCrawl = 0,
            IncludeInMiniCrawl = 0,
            RefreshNextTime = NULL
    END
    ELSE 
    --MarkDelete = 0
    BEGIN
        IF @TransactionFlags & @TF_UPDATE_SECURITY_ONLY = 0
        BEGIN
            IF @ChangeLogCookie IS NOT NULL OR @HisChangeLogCookieType != 0
            BEGIN
                INSERT INTO MSSChangeLogCookies
                (
                    PartitionID,
                    ChangeLogCookieType_old,
                    ChangeLogCookieType_new,
                    ChangeLogCookie_old,
                    ChangeLogCookie_new,
                    ChangeLogCookie_end,
                    CrawlID,
                    DocID,
                    UpdateTime,
                    ErrorID
                )
                SELECT PartitionID,
                    ChangeLogCookieType, 
                    @ChangeLogCookieType, 
                    ChangeLogCookie, 
                    @ChangeLogCookie, 
                    NULL, 
                    @CurrentCrawlID, 
                    @DocID, 
                    GetUTCDate(),
                    @ErrorID
                FROM TVF_MSSCrawlURL_DocID(@DocID)
            END
            IF @ErrorLevel = @ERRORLEVEL_ERROR
            BEGIN
                IF @HisErrorCount >= 20000 
                BEGIN
                    SET @HisErrorCount = @HisErrorCount-1
                END
                IF @HisErrorDeleteCount >= 20000 
                BEGIN
                    SET @HisErrorDeleteCount = @HisErrorDeleteCount-1
                END
                DECLARE @TransactionFlagsTmp int
                SET @TransactionFlagsTmp = @TransactionFlags | @HisTransactionFlags
                IF @Scope = @SCOPE_DEEP OR (@TransactionFlagsTmp & @TF_USES_EXTENDED_DIRLINKS <> 0 AND @TransactionFlagsTmp & @TF_DIRECTORY = 0) 
                    SET @IncludeInSecCrawl = 0
                DECLARE @TransactionFlagsExtra int = 0
                IF @CrawlType = @CRAWLTYPE_FULL AND @HisChangeLogCookieType != 0
                    SET @TransactionFlagsExtra = @TF_FORCE_FULL_CRAWL
                UPDATE TVF_MSSCrawlURL_DocID(@DocID)
                SET CommitCrawlID = CASE WHEN @CurrentCrawlID > @HisCommitCrawlID THEN @CurrentCrawlID ELSE @HisCommitCrawlID END,
                    TransactionFlags = 
                        CASE
                            WHEN @TransactionFlags & @TF_DIRECTORY != 0 THEN TransactionFlags | @TF_DIRECTORY | @TransactionFlagsExtra
                            ELSE TransactionFlags | @TransactionFlagsExtra
                        END,
                    HostDepth = @HostDepth,
                    EnumerationDepth = @EnumerationDepth,
                    --do not change ChangeLogCookie and ChangeLogCookieType on error; set ChangeLogCookieEnd to NULL
                    ChangeLogCookieEnd = NULL,
                    RetryCount = 0,
                    DelayRetryCount = 0,
                    LastModifiedTime = @LastModifiedTime,
                    ErrorID = @ErrorID,
                    ErrorLevel = @ErrorLevel,
                    ErrorCount = @HisErrorCount + 1,
                    CrawlScope = CASE WHEN @TransactionFlags & @TF_REFRESH_ONLY = 0 OR IncludeInIncCrawl = 0 THEN @Scope ELSE CrawlScope END,
                    SecurityUpdateErrorID = 
                        CASE 
                            WHEN @IncludeInSecCrawl = 0 THEN 0 
                            ELSE @HisSecurityUpdateErrorID 
                        END,
                    ErrorDeleteCount = 
                        CASE 
                            WHEN @ResetMarkDelete = 1 THEN @HisErrorDeleteCount + 1 
                            ELSE 0 
                        END,
                    FirstErrorTime = 
                        CASE 
                            WHEN @HisFirstErrorTime IS NULL THEN GetUTCDate() 
                            ELSE @HisFirstErrorTime 
                        END,
                    FirstErrorDeleteTime = 
                        CASE 
                            WHEN @ResetMarkDelete = 0 THEN NULL
                            ELSE 
                                CASE 
                                    WHEN @HisFirstErrorDeleteTime IS NULL THEN GetUTCDate()
                                    ELSE @HisFirstErrorDeleteTime
                                END
                        END,
                    LogLevel = CASE WHEN @HisLogLevel > @LogLevel THEN @HisLogLevel ELSE @LogLevel END,
                    SDHash = NULL,
                    IncludeInIncCrawl =
                        CASE
                            WHEN @StopRecrawling = 1 OR @hrResult = @DOCPARSING_E_MALFORMED_FILE THEN 0
                            ELSE 1
                        END,
                    IncludeInSecCrawl = @IncludeInSecCrawl,
                    RefreshBucket = @RefreshBucket,
                    RefreshPromoteCount = @RefreshPromoteCount,
                    RefreshNextTime = CASE WHEN @RefreshInterval <> 0 THEN DATEADD(minute, @RefreshInterval, GetUTCDate()) ELSE NULL END,
                    SPOIndexTypeName=@SPOIndexTypeName,
                    SCSClientID=@SCSClientID
                UPDATE TVF_MSSCrawlURLReport_URLID(@DocID)
                --Update ContentSourceID because the ownership might have changed
                SET ContentSourceID = @HisContentSourceID,
                    TimeStamp = GetUTCDate(), 
                    ErrorID = @ErrorID,
                    ErrorLevel = @ErrorLevel,
                    LogLevel = CASE WHEN @HisLogLevel > @LogLevel THEN @HisLogLevel ELSE @LogLevel END,
                    ErrorDesc = @ErrorDesc,
                    IsCommitted = 1,
                    ErrorCount = @HisErrorCount + 1
                WHERE IsDeleted = 0
            END
            ELSE
            BEGIN
                --for shallow transactions that have a new PropMD5, abandon this transaction and force a deep transaction
                IF @Scope = @SCOPE_SHALLOW AND @PropMD5 != @HisPropMD5
                BEGIN
                    IF EXISTS 
                        (SELECT SeqID 
                        FROM TVF_MSSCrawlQueue_DocID(@DocID)
                        WHERE LastCrawlID = @CurrentCrawlID AND
                            TransactionType = @TransactionType AND
                            Scope = @SCOPE_DEEP AND 
                 	    TransactionFlags & @TransactionFlagsUniqueMask = @TransactionFlags & @TransactionFlagsUniqueMask AND
                            SeqID != @SeqID)
                    BEGIN
                        --already a transaction in the queue with different SeqID and deep
                        --update would fail with unique key violation
                        --there is no need for this transaction (the other one is enough) so removing this one
                        DELETE TVF_MSSCrawlQueue_SeqID(@SeqID) 
                    END
                    ELSE
                    BEGIN
                        UPDATE TVF_MSSCrawlQueue_SeqID(@SeqID)
                        SET BatchID = 0, ComponentID = NULL, Scope = @SCOPE_DEEP
                    END
                    goto _Done
                END
                SET @IncludeInIncCrawl = 0
                IF @ChangeLogCookieType != 0
                BEGIN
                    SET @IncludeInMiniCrawl = 1
                END
                IF @ChangeLogCookieType != 0 OR
                    (
                        @TransactionFlags & @TF_USE_CHANGELOG = 0  AND 
                        (
                        @TransactionFlags & @TF_USES_EXTENDED_DIRLINKS = 0 OR 
                        @TransactionFlags & @TF_DIRECTORY <> 0
                        )
                    )
                    SET @IncludeInIncCrawl = 1
                IF @Scope = @SCOPE_DEEP OR (@TransactionFlags & @TF_USES_EXTENDED_DIRLINKS <> 0 AND @TransactionFlags & @TF_DIRECTORY = 0) 
                    SET @IncludeInSecCrawl = 0
                IF @OutOfOrderSecurityError = 1
                    SET @IncludeInSecCrawl = 1
                -- If we recrawled the DB, reset the recrawl flag. Otherwise, keep the flag from history flags
                IF @CrawlID != @MINI_HIGH_PRIORITY_CRAWL_ID AND @TransactionFlags & @TF_FORCE_FULL_CRAWL <> 0
                BEGIN
                    SET @TransactionFlags = @TransactionFlags & ~@TF_FORCE_FULL_CRAWL
                END
                ELSE IF @HisTransactionFlags & @TF_FORCE_FULL_CRAWL != 0
                BEGIN
                    SET @TransactionFlags = @TransactionFlags | @TF_FORCE_FULL_CRAWL 
                END
                UPDATE TVF_MSSCrawlURL_DocID(@DocID)
                SET CommitCrawlID = @CurrentCrawlID,
                    CompactURL = @CompactURL,
                    CompactHash = @CompactHash,
                    TransactionFlags = @TransactionFlags & ~@TF_REFRESH_ONLY,
                    HostDepth = @HostDepth,
                    EnumerationDepth = @EnumerationDepth,
                    ChangeLogCookie = @ChangeLogCookie,
                    ChangeLogCookieType = @ChangeLogCookieType,
                    ChangeLogCookieEnd = NULL,
                    IndexType = @IndexType,
                    MD5 = @MD5,
                    PropMD5 = @PropMD5,
                    RetryCount = 0,
                    DelayRetryCount = 0,
                    LastModifiedTime = @LastModifiedTime,
                    FolderDelCount = @FolderDelCount,
                    EndPathFlag = @EndPathFlag,
                    ErrorID = CASE WHEN @ErrorID = @NotModifiedErrorID AND @HisErrorLevel = 1 THEN @HisErrorID ELSE @ErrorID END,
                    ErrorLevel = CASE WHEN @ErrorID = @NotModifiedErrorID AND @HisErrorLevel = 1 THEN @HisErrorLevel ELSE @ErrorLevel END,
                    ErrorCount = 0,
                    CrawlScope = CASE WHEN @TransactionFlags & @TF_REFRESH_ONLY = 0 OR IncludeInIncCrawl = 0 THEN @Scope ELSE CrawlScope END,
                    ErrorDeleteCount = 0,
                    SecurityID = @SecurityID ,
                    PHFlags = @PHFlags,
                    SecurityUpdateErrorID = CASE WHEN @IncludeInSecCrawl = 0 THEN 0 ELSE @HisSecurityUpdateErrorID END,
                    SecurityUpdateErrorCount = 0,
                    LogLevel = @LogLevel,
                    FirstErrorTime = NULL,
                    FirstErrorDeleteTime = NULL,
                    SDHash = @SDHash,
                    IncludeInIncCrawl = CASE WHEN @TransactionFlags & @TF_REFRESH_ONLY = 0 THEN @IncludeInIncCrawl ELSE IncludeInIncCrawl END,
                    IncludeInSecCrawl = @IncludeInSecCrawl,
                    IncludeInMiniCrawl = @IncludeInMiniCrawl,
                    RefreshBucket = @RefreshBucket,
                    RefreshPromoteCount = @RefreshPromoteCount,
                    RefreshNextTime = CASE WHEN @RefreshInterval <> 0 THEN DATEADD(minute, @RefreshInterval, GetUTCDate()) ELSE NULL END,
                    TenantID = @TenantID,
                    SPOIndexTypeName = @SPOIndexTypeName,
                    SCSClientID = @SCSClientID
                --Update ContentSourceID because the ownership might have changed
                UPDATE TVF_MSSCrawlURLReport_URLID(@DocID)
                SET DisplayURL = SUBSTRING(@DisplayURL, 1, 450),
                    DisplayURLTail = CASE WHEN Len(@DisplayURL) > 450 THEN Substring(@DisplayURL, 450, Len(@DisplayURL) - 450) ELSE NULL END,
                    ContentSourceID = @HisContentSourceID,
                    TimeStamp = GetUTCDate(), 
                    ErrorID = CASE WHEN @ErrorID = @NotModifiedErrorID AND @HisErrorLevel = 1 THEN @HisErrorID ELSE @ErrorID END,
                    ErrorLevel = CASE WHEN @ErrorID = @NotModifiedErrorID AND @HisErrorLevel = 1 THEN @HisErrorLevel ELSE @ErrorLevel END,
                    LogLevel = @LogLevel,
                    ErrorDesc = @ErrorDesc,
                    TenantID = @TenantID,
                    IsCommitted = 1,
                    LastRepositoryModifiedTime = @LastRepositoryModifiedTime,
                    ErrorCount = 0
                WHERE IsDeleted = 0
            END
        END
        ELSE 
        --@TransactionFlags & @TF_UPDATE_SECURITY_ONLY <> 0
        BEGIN
            UPDATE TVF_MSSCrawlURL_DocID(@DocID) 
            SET CommitSecurityCrawlID = CASE WHEN @CurrentCrawlID > @HisCommitSecurityCrawlID THEN @CurrentCrawlID ELSE @HisCommitSecurityCrawlID END,
                SDHash = CASE WHEN @ErrorLevel = @ERRORLEVEL_ERROR THEN NULL ELSE @SDHash END,
                SecurityUpdateErrorID = CASE WHEN @ErrorLevel = @ERRORLEVEL_ERROR THEN @ErrorID ELSE 0 END,
                IncludeInSecCrawl = CASE WHEN @ErrorLevel = @ERRORLEVEL_ERROR THEN 1 ELSE 0 END,
                SecurityID = @SecurityID,
                PHFlags = @PHFlags,
                SecurityUpdateErrorCount = CASE WHEN  @ErrorLevel = @ERRORLEVEL_ERROR 
                                                THEN CASE WHEN SecurityUpdateErrorCount < @MAX_SECURITY_UPDATE_ERRORS THEN SecurityUpdateErrorCount + 1 ELSE 0 END
                                                ELSE 0 END, --reset in case of success (increase SecurityUpdateErrorCount only for repetitive errors)
                IncludeInIncCrawl = CASE WHEN  @ErrorLevel = @ERRORLEVEL_ERROR AND SecurityUpdateErrorCount >= @MAX_SECURITY_UPDATE_ERRORS THEN 1
                                         ELSE IncludeInIncCrawl END,
                CrawlScope = CASE WHEN  @ErrorLevel = @ERRORLEVEL_ERROR AND SecurityUpdateErrorCount >= @MAX_SECURITY_UPDATE_ERRORS THEN @SCOPE_DEEP
                                  ELSE CrawlScope END
        END
    END
END
--start a deep crawl after 'token too early' exception, or after too many consecutive errors
DECLARE @ResetCookie bit
SET @ResetCookie = 0
IF @CrawlType = @CRAWLTYPE_INCREMENTAL 
    AND @ChangeLogCookie IS NOT NULL 
    AND @ErrorLevel = @ERRORLEVEL_ERROR 
    AND @HisErrorCount >= @RecrawlErrorCount 
    AND DATEDIFF(hh, @HisFirstErrorTime, GetUTCDate()) >= @RecrawlErrorInterval
BEGIN
    DECLARE @HisChangeLogCookie varbinary(8000)
    SELECT @HisChangeLogCookie = ChangeLogCookie FROM MSSCrawlURL WHERE DocID = @DocID
    IF @HisChangeLogCookie IS NOT NULL
        SET @ResetCookie = 1
END
IF @ResetCookie = 1 OR (@TransactionType = @GTHR_CA_MODIFY AND (@hrResult = @WSS_TOKEN_TOO_EARLY OR @hrResult = @PRTH_E_SHAREPOINT_VERSION_UPGRADE ) )
BEGIN
    UPDATE TVF_MSSCrawlURL_DocID(@DocID)
    SET ChangeLogCookie = NULL, ChangeLogCookieType = 0, IncludeInMiniCrawl = 0
    INSERT INTO MSSCrawlQueue (
        PartitionID,
        CrawlID,
        StartAddressID, 
        DocID,                  
        TransactionType,
        Scope, 
        TransactionFlags,
        HostDepth,
        EnumerationDepth,
        SourceDocID,
        ContentSourceID,
        HostID,
        MiniCrawlID)
    VALUES(
        @HisPartitionID,
        @CrawlID,
        @HisStartAddressID,
        @DocID,
        @GTHR_CA_MODIFY,
        @SCOPE_DEEP,   
        @TransactionFlags, 
        @HostDepth,
        @EnumerationDepth,
        @HisParentDocID, 
        @HisContentSourceID,
        @HisHostID,
        @MiniCrawlID)
END
--Log
IF @ErrorLevel = @ERRORLEVEL_ERROR
BEGIN
    INSERT INTO MSSCrawlURLLog (
        PartitionID,
        DocID,
        AccessURL,
        AccessHash,
        CrawlID,
        ErrorID,
        ErrorLevel,
        ErrorDesc,
        LogLevel,
        LogTime,
        ErrorCount,
        ErrorDeleteCount,
        FirstErrorTime,
        FirstErrorDeleteTime,
        ContentSourceID,
        StartAddressID,
        ParentDocID,
        TransactionFlags,
        CrawlScope
        )
    VALUES(
        @HisPartitionID,
        @DocID,
        @HisAccessURL,
        @HisAccessHash,
        @CurrentCrawlID,
        @ErrorID,
        @ERRORLEVEL_ERROR,
        @ErrorDesc,
        @LogLevel,
        GetUTCDate(),
        @HisErrorCount,
        @HisErrorDeleteCount,
        @HisFirstErrorTime,
        @HisFirstErrorDeleteTime,
        @HisContentSourceID,
        @HisStartAddressID,
        @HisParentDocID,
        @TransactionFlags,
        @Scope
        )
END
--delete from queue
DELETE TVF_MSSCrawlQueue_SeqID(@SeqID)
_Done:
RETURN
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_CommitTransactions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_CommitTransactions
GO
CREATE PROCEDURE dbo.proc_MSS_CommitTransactions
@ComponentID int,
@DocRows int,
@DocFixedSize int,
@DocFixedBlob varbinary(max),
@DocStrings nvarchar(max),
@DocBlobs varbinary(max)
AS
SET NOCOUNT ON  
DECLARE @ERRORLEVEL_SUCCESS tinyint SET @ERRORLEVEL_SUCCESS = 0 DECLARE @ERRORLEVEL_WARNING tinyint SET @ERRORLEVEL_WARNING = 1 DECLARE @ERRORLEVEL_ERROR tinyint SET @ERRORLEVEL_ERROR = 2
DECLARE @GTHR_CA_ADD tinyint SET @GTHR_CA_ADD = 0 DECLARE @GTHR_CA_DELETE tinyint SET @GTHR_CA_DELETE = 1 DECLARE @GTHR_CA_MODIFY tinyint SET @GTHR_CA_MODIFY = 2 DECLARE @GTHR_CA_MOVE_RENAME tinyint SET @GTHR_CA_MOVE_RENAME = 3 
DECLARE @SCOPE_SHALLOW tinyint SET @SCOPE_SHALLOW = 0X0001 DECLARE @SCOPE_DEEP tinyint SET @SCOPE_DEEP = 0X0002
DECLARE @TF_DIRECTORY int = 0x0004 DECLARE @TF_FOLLOW_DIRECTORIES int = 0x0008 DECLARE @TF_USES_EXTENDED_DIRLINKS int = 0x0200 DECLARE @TF_USE_LAST_MODIFIED int = 0x0040 DECLARE @TF_HOST_HOP int = 0x00010000 DECLARE @TF_UPDATE_SECURITY_ONLY int = 0x2000000 DECLARE @TF_UPDATE_CACHEDSECURITY_ONLY int = 0x0200000 DECLARE @TF_IGNORE_SITE_DELETE int = 0x00000400 DECLARE @TF_IGNORE_HOST_HOP int = 0x0000800 DECLARE @TF_POSTPONE_SECURITY_MINICRAWL int = 0x00004000 DECLARE @TF_USE_CHANGELOG int = 0x0001000 DECLARE @TF_REFRESH_ONLY int = 0x01000000 DECLARE @TF_FORCE_FULL_CRAWL int = 0x10000000 DECLARE @TF_DELETE_FROM_RENAME int = 0x20000000 DECLARE @TF_ONENOTE_PAGE int = 0x40000000
DECLARE @STATUS_OK int SET @STATUS_OK = 1 DECLARE @STATUS_NOTINITIALIZED int SET @STATUS_NOTINITIALIZED = 0 DECLARE @STATUS_DISABLED int SET @STATUS_DISABLED = 3 DECLARE @STATUS_REMOUNT int SET @STATUS_REMOUNT = 4 DECLARE @STATUS_INACTIVE int SET @STATUS_INACTIVE= 5 DECLARE @STATUS_DISABLED_FOR_REMOVE int SET @STATUS_DISABLED_FOR_REMOVE = 6
DECLARE @TS_RETRY int SET @TS_RETRY = 3
DECLARE @PRTH_S_NOT_MODIFIED int SET @PRTH_S_NOT_MODIFIED = 0x41203 DECLARE @GTHR_E_URL_EXCLUDED int SET @GTHR_E_URL_EXCLUDED = 0x80040d07 DECLARE @GTHR_S_NO_INDEX int SET @GTHR_S_NO_INDEX = 0x40D90 DECLARE @WSS_TOKEN_TOO_EARLY int SET @WSS_TOKEN_TOO_EARLY = 0x810200BC DECLARE @PRTH_E_ACCESS_DENIED int SET @PRTH_E_ACCESS_DENIED = 0x80041205 DECLARE @PRTH_E_OBJ_NOT_FOUND int SET @PRTH_E_OBJ_NOT_FOUND = 0x80041201 DECLARE @STS_NO_INDEX int SET @STS_NO_INDEX = 0x0004123A DECLARE @PRTH_E_SHAREPOINT_VERSION_UPGRADE int SET @PRTH_E_SHAREPOINT_VERSION_UPGRADE = 0x8004FD36 DECLARE @DOCPARSING_E_MALFORMED_FILE int SET @DOCPARSING_E_MALFORMED_FILE = 0x8004FE3F 
DECLARE @MAX_SECURITY_UPDATE_ERRORS int = 10
DECLARE 
@DocID int,
@CrawlID int, 
@CrawlType int,
@TransactionType tinyint, 
@Scope tinyint, 
@TransactionFlags int, 
@CompactURL nvarchar(80), @CompactHash int, 
@ParentCompactURL nvarchar(80), @ParentCompactHash int, 
@DisplayURL nvarchar(4000), @DisplayHash int, 
@LastModifiedTime bigint, 
@EndPathFlag tinyint, 
@PropMD5 int, 
@MD5 int, 
@FolderDelCount int, 
@HostDepth int, @EnumerationDepth int, 
@RetryCount int, @DelayRetryCount int,
@IndexType bit, 
@SeqID bigint, 
@ExclusionReason tinyint, 
@ChangeLogCookie varbinary(8000), 
@ChangeLogCookieType tinyint,
@ChangeLogCookieEnd varbinary(8000),
@ChildSecurityBlob varbinary(8000),
@SDHash varbinary(32),
@ErrorDesc nvarchar(1024),
@hrResult int,
@TransactionStatus int,
@ErrorID int, @ErrorLevel tinyint, @MarkDelete bit,
@SecurityID nvarchar(40) ,
@PHFlags int ,
@LogLevel tinyint,
@RecrawlErrorCount int, @RecrawlErrorInterval int,
@ErrorCountAllowed int, @ErrorIntervalAllowed int,
@ErrorDeleteCountAllowed int, @ErrorDeleteIntervalAllowed int,
@MiniCrawlID int,
@TenantID uniqueidentifier,
@RefreshBucket tinyint,
@RefreshPromoteCount smallint,
@RefreshInterval int,
@DeleteAfterManyErrors bit,
@LastRepositoryModifiedTime bigint,
@SPOIndexTypeName nvarchar(80),
@SCSClientID nvarchar(64)
SET XACT_ABORT ON
BEGIN TRANSACTION
DECLARE @Status int
SELECT @Status = Status FROM MSSCrawlComponentsLocal WITH(HOLDLOCK) WHERE ComponentID = @ComponentID
IF @@ROWCOUNT = 0 OR @Status = @STATUS_DISABLED
BEGIN
    ROLLBACK TRANSACTION
    RAISERROR
        (N'The component ID %d is disabled',
        16, -- Severity.
        1, -- State.
        @ComponentID)
    RETURN 0
END
CREATE TABLE #Docs (
    DocID int,
    CrawlID int, 
    CrawlType int,
    TransactionType tinyint, 
    Scope tinyint, 
    TransactionFlags int, 
    CompactURL nvarchar(80), CompactHash int, 
    ParentCompactURL nvarchar(80), ParentCompactHash int, 
    DisplayURL nvarchar(4000), DisplayHash int, 
    LastModifiedTime bigint, 
    EndPathFlag tinyint, 
    PropMD5 int, 
    MD5 int, 
    FolderDelCount int, 
    HostDepth int, EnumerationDepth int, 
    RetryCount int, DelayRetryCount int,
    IndexType bit, 
    SeqID bigint, 
    ExclusionReason tinyint, 
    ChangeLogCookie varbinary(8000), 
    ChangeLogCookieType tinyint,
    ChangeLogCookieEnd varbinary(8000),
    ErrorDesc nvarchar(1024),
    hrResult int,
    TransactionStatus int,
    ErrorID int, ErrorLevel tinyint, MarkDelete bit,
    SecurityID nvarchar(40), PHFlags int,
    LogLevel tinyint,
    RecrawlErrorCount int, RecrawlErrorInterval int,
    ErrorCountAllowed int, ErrorIntervalAllowed int,
    ErrorDeleteCountAllowed int, ErrorDeleteIntervalAllowed int,
    SDHash varbinary(32),
    MiniCrawlID int,
    TenantID uniqueidentifier,
    RefreshBucket tinyint,
    RefreshPromoteCount smallint,
    RefreshInterval int,
    DeleteAfterManyErrors bit,
    LastRepositoryModifiedTime bigint,
    IsProcessedFast tinyint,
    SPOIndexTypeName nvarchar(80),
    SCSClientID nvarchar(64),
    LastCrawlID AS ( CASE WHEN CrawlID > MiniCrawlID THEN CrawlID ELSE MiniCrawlID END )
)
DECLARE @Pos_DocID			    int = 1
DECLARE @Pos_CrawlID		    int = @Pos_DocID + 4
DECLARE @Pos_CrawlType		    int = @Pos_CrawlID + 4
DECLARE @Pos_TransactionType    int = @Pos_CrawlType + 4
DECLARE @Pos_Scope			    int = @Pos_TransactionType + 4
DECLARE @Pos_TransactionFlags   int = @Pos_Scope + 4
DECLARE @Pos_CompactURL		    int = @Pos_TransactionFlags + 4
DECLARE @Pos_CompactHash	    int = @Pos_CompactURL + 6		
DECLARE @Pos_ParentCompactURL   int = @Pos_CompactHash + 4		
DECLARE @Pos_ParentCompactHash  int = @Pos_ParentCompactURL + 6
DECLARE @Pos_DisplayURL		    int = @Pos_ParentCompactHash + 4
DECLARE @Pos_DisplayHash	    int = @Pos_DisplayURL + 6	
DECLARE @Pos_LastModified	    int = @Pos_DisplayHash + 4
DECLARE @Pos_EndPathFlag	    int = @Pos_LastModified + 8
DECLARE @Pos_PropMD5		    int = @Pos_EndPathFlag + 4
DECLARE @Pos_MD5			    int = @Pos_PropMD5 + 4
DECLARE @Pos_FolderDelCount     int = @Pos_MD5 + 4
DECLARE @Pos_HostDepth          int = @Pos_FolderDelCount + 4
DECLARE @Pos_EnumerationDepth   int = @Pos_HostDepth + 4			
DECLARE @Pos_RetryCount         int = @Pos_EnumerationDepth + 4			
DECLARE @Pos_DelayRetryCount    int = @Pos_RetryCount + 4			
DECLARE @Pos_IndexType          int = @Pos_DelayRetryCount + 4			
DECLARE @Pos_SeqID              int = @Pos_IndexType + 4			
DECLARE @Pos_ExclusionReason    int = @Pos_SeqID + 8			                  --107
DECLARE @Pos_ChangeLogCookie    int = @Pos_ExclusionReason + 4 
DECLARE @Pos_ChangeLogCookieType int = @Pos_ChangeLogCookie + 8
DECLARE @Pos_ChangeLogCookieEnd int = @Pos_ChangeLogCookieType + 4
DECLARE @Pos_ErrorDescription   int = @Pos_ChangeLogCookieEnd + 8
DECLARE @Pos_hrResult           int = @Pos_ErrorDescription + 6
DECLARE @Pos_TransactionStatus  int = @Pos_hrResult + 4
DECLARE @Pos_ErrorID            int = @Pos_TransactionStatus + 4
DECLARE @Pos_ErrorLevel         int = @Pos_ErrorID + 4
DECLARE @Pos_MarkDelete         int = @Pos_ErrorLevel + 4
DECLARE @Pos_SecurityID         int = @Pos_MarkDelete + 1                   
DECLARE @Pos_PHFlags            int = @Pos_SecurityID + 6
DECLARE @Pos_LogLevel           int = @Pos_PHFlags + 4
DECLARE @Pos_RecrawlErrorCount  int = @Pos_LogLevel + 4
DECLARE @Pos_RecrawlErrorInterval int = @Pos_RecrawlErrorCount + 4
DECLARE @Pos_ErrorCountAllowed   int = @Pos_RecrawlErrorInterval + 4
DECLARE @Pos_ErrorIntervalAllowed int = @Pos_ErrorCountAllowed + 4
DECLARE @Pos_ErrorDeleteCountAllowed int = @Pos_ErrorIntervalAllowed + 4
DECLARE @Pos_ErrorDeleteIntervalAllowed int = @Pos_ErrorDeleteCountAllowed + 4
DECLARE @Pos_SDHash             int = @Pos_ErrorDeleteIntervalAllowed  + 4
DECLARE @Pos_MiniCrawlID        int = @Pos_SDHash  + 8        --200
DECLARE @Pos_TenantID           int = @Pos_MiniCrawlID  + 4        --204
DECLARE @Pos_RefreshBucket      int = @Pos_TenantID  + 8           
DECLARE @Pos_RefreshPromoteCount int = @Pos_RefreshBucket  + 4
DECLARE @Pos_RefreshInterval    int = @Pos_RefreshPromoteCount  + 4    
DECLARE @Pos_DeleteAfterManyErrors   int = @Pos_RefreshInterval + 4 --228
DECLARE @Pos_LastRepositoryModifiedTime   int = @Pos_DeleteAfterManyErrors + 1 --229
DECLARE @Pos_SPOIndexTypeName int = @Pos_LastRepositoryModifiedTime + 8
DECLARE @Pos_SCSClientID int = @Pos_SPOIndexTypeName + 6
INSERT INTO #Docs
SELECT TOP (@DocRows) 
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_DocID, 4) AS INT) AS DocID,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_CrawlID, 4) AS INT) AS CrawlID,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_CrawlType, 4) AS INT) AS CrawlType,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_TransactionType, 4) AS TINYINT) AS TransactionType,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_Scope, 4) AS TINYINT) AS Scope,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_TransactionFlags, 4) AS INT) AS TransactionFlags,
CASE WHEN CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_CompactURL + 4, 2) AS SMALLINT) > 0           
    THEN SUBSTRING(@DocStrings, 
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_CompactURL, 4) AS int),
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_CompactURL + 4, 2) AS SMALLINT))
    ELSE NULL
END AS CompactURL,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_CompactHash, 4) AS INT) AS CompactHash,
CASE WHEN CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_ParentCompactURL + 4, 2) AS SMALLINT) > 0           
    THEN SUBSTRING(@DocStrings, 
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_ParentCompactURL, 4) AS int),
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_ParentCompactURL + 4, 2) AS SMALLINT))
    ELSE NULL
END AS ParentCompactURL,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ParentCompactHash, 4) AS INT) AS ParentCompactHash,
CASE WHEN CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_DisplayURL + 4, 2) AS SMALLINT) > 0           
    THEN SUBSTRING(@DocStrings, 
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_DisplayURL, 4) AS int),
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_DisplayURL + 4, 2) AS SMALLINT))
    ELSE NULL
END AS DisplayURL,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_DisplayHash, 4) AS INT) AS DisplayHash,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_LastModified, 8) AS BIGINT) AS LastModified,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_EndPathFlag, 4) AS INT) AS EndPathFlag,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_PropMD5, 4) AS INT) AS PropMD5,     
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_MD5, 4) AS INT) AS MD5,     
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_FolderDelCount, 4) AS INT) AS FolderDelCount,     
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_HostDepth, 4) AS INT) AS HostDepth,     
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_EnumerationDepth, 4) AS INT) AS EnumerationDepth,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_RetryCount, 4) AS INT) AS RetryCount,     
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_DelayRetryCount, 4) AS INT) AS DelayRetryCount,     
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_IndexType, 4) AS BIT) AS IndexType,     
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_SeqID, 8) AS BIGINT) AS SeqID,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ExclusionReason, 4) AS TINYINT) AS ExclusionReason, 
CASE WHEN CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ChangeLogCookie + 4, 4) AS INT) > 0           
    THEN SUBSTRING(@DocBlobs, 
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ChangeLogCookie, 4) AS INT),
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ChangeLogCookie + 4, 4) AS INT))  
    ELSE NULL
END AS ChangeLogCookie,     
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ChangeLogCookieType, 4) AS TINYINT) AS ChangeLogCookieType,
CASE WHEN CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ChangeLogCookieEnd + 4, 4) AS INT) > 0           
    THEN SUBSTRING(@DocBlobs, 
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ChangeLogCookieEnd, 4) AS INT),
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ChangeLogCookieEnd + 4, 4) AS INT))  
    ELSE NULL
END AS ChangeLogCookieEnd,
CASE WHEN CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_ErrorDescription + 4, 2) AS SMALLINT) > 0           
    THEN SUBSTRING(@DocStrings, 
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_ErrorDescription, 4) AS INT),
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_ErrorDescription + 4, 2) AS SMALLINT))
    ELSE NULL
END AS ErrorDescription,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_hrResult, 4) AS INT) AS hrResult,     
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_TransactionStatus, 4) AS INT) AS TransactionStatus,     
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ErrorID, 4) AS INT) AS ErrorID,     
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ErrorLevel, 4) AS TINYINT) AS ErrorLevel,     
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_MarkDelete, 1) AS BIT) AS MarkDelete,
CASE WHEN CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_SecurityID + 4, 2) AS SMALLINT) > 0           
    THEN SUBSTRING(@DocStrings, 
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_SecurityID, 4) AS int),
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_SecurityID + 4, 2) AS SMALLINT))
    ELSE NULL
END AS SecurityID,     
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_PHFlags, 4) AS INT) AS PHFlags,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_LogLevel, 4) AS TINYINT) AS LogLevel,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_RecrawlErrorCount, 4) AS INT) AS RecrawlErrorCount,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_RecrawlErrorInterval, 4) AS INT) AS RecrawlErrorInterval,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ErrorCountAllowed, 4) AS INT) AS ErrorCountAllowed,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ErrorIntervalAllowed, 4) AS INT) AS ErrorIntervalAllowed,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ErrorDeleteCountAllowed, 4) AS INT) AS ErrorDeleteCountAllowed,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_ErrorDeleteIntervalAllowed, 4) AS INT) AS ErrorDeleteIntervalAllowed,
CASE WHEN CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_SDHash + 4, 4) AS INT) > 0           
    THEN SUBSTRING(@DocBlobs, 
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_SDHash, 4) AS INT),
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_SDHash + 4, 4) AS INT))  
    ELSE NULL
END AS SDHash,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_MiniCrawlID, 4) AS INT) AS MiniCrawlID,
CAST(SUBSTRING(@DocBlobs, CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_TenantID, 4) AS INT), CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_TenantID + 4, 4) AS INT)) AS uniqueidentifier) AS TenantID,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_RefreshBucket, 4) AS TINYINT) AS RefreshBucket,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_RefreshPromoteCount, 4) AS SMALLINT) AS RefreshPromoteCount,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_RefreshInterval, 4) AS INT) AS RefreshInterval,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_DeleteAfterManyErrors, 1) AS BIT) AS DeleteAfterManyErrors,
CAST(SUBSTRING(@DocFixedBlob, (n.ordinal - 1)*@DocFixedSize + @Pos_LastRepositoryModifiedTime, 8) AS BIGINT) AS LastRepositoryModifiedTime,
0, --IsProcessedFast
CASE WHEN CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_SPOIndexTypeName + 4, 2) AS SMALLINT) > 0
    THEN SUBSTRING(@DocStrings, 
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_SPOIndexTypeName, 4) AS INT),
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_SPOIndexTypeName + 4, 2) AS SMALLINT))
    ELSE NULL
END AS SPOIndexTypeName,
CASE WHEN CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_SCSClientID + 4, 2) AS SMALLINT) > 0
    THEN SUBSTRING(@DocStrings, 
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_SCSClientID, 4) AS INT),
        CAST(SUBSTRING(@DocFixedBlob, (n.ordinal -1)*@DocFixedSize + @Pos_SCSClientID + 4, 2) AS SMALLINT))
    ELSE NULL
END AS SCSClientID
FROM MSSRowOrdinal n where n.ordinal <= @DocRows
CREATE CLUSTERED INDEX #IX_Docs on #Docs (DocID)
UPDATE #Docs
SET IsProcessedFast = 1
FROM #Docs
CROSS APPLY TVF_MSSCrawlURL_DocID(#Docs.DocID) AS _MSSCrawlURL
OUTER APPLY TVF_MSSCrawlDeletedURL_AccessHash(_MSSCrawlURL.AccessHash, _MSSCrawlURL.AccessURL, _MSSCrawlURL.PartitionID) AS _MSSCrawlDeletedURL
WHERE #Docs.TransactionStatus != @TS_RETRY
    AND #Docs.TransactionType != @GTHR_CA_DELETE
    AND #Docs.ErrorLevel != @ERRORLEVEL_ERROR 
    AND #Docs.MarkDelete != 1
    AND (#Docs.Scope = @SCOPE_DEEP OR #Docs.PropMD5 = _MSSCrawlURL.PropMD5)
    AND #Docs.ChangeLogCookieType = 0
    AND #Docs.TransactionFlags & @TF_UPDATE_SECURITY_ONLY = 0
    AND _MSSCrawlURL.ErrorLevel = 0
    AND _MSSCrawlURL.DeletePending = 0
    AND _MSSCrawlURL.SecurityUpdateErrorID = 0
    AND _MSSCrawlURL.CommitCrawlID <= #Docs.LastCrawlID
    AND _MSSCrawlURL.CommitSecurityCrawlID <= #Docs.LastCrawlID
    AND _MSSCrawlDeletedURL.URLID IS NULL
OPTION(FORCE ORDER)
UPDATE _MSSCrawlURL
SET CommitCrawlID = #Docs.LastCrawlID,
    CompactURL = #Docs.CompactURL,
    CompactHash = #Docs.CompactHash,
    TransactionFlags = CASE WHEN #Docs.TransactionFlags & @TF_REFRESH_ONLY = 0 THEN #Docs.TransactionFlags ELSE _MSSCrawlURL.TransactionFlags END,
    HostDepth = #Docs.HostDepth,
    EnumerationDepth = #Docs.EnumerationDepth,
    ChangeLogCookie = NULL,
    ChangeLogCookieType = 0,
    ChangeLogCookieEnd = NULL,
    IndexType = #Docs.IndexType,
    MD5 = #Docs.MD5,
    PropMD5 = #Docs.PropMD5,
    RetryCount = 0,
    DelayRetryCount = 0,
    LastModifiedTime = #Docs.LastModifiedTime,
    FolderDelCount = #Docs.FolderDelCount,
    EndPathFlag = #Docs.EndPathFlag,
    ErrorID = #Docs.ErrorID,
    ErrorLevel = #Docs.ErrorLevel,
    ErrorCount = 0,
    CrawlScope = CASE WHEN #Docs.TransactionFlags & @TF_REFRESH_ONLY = 0 OR _MSSCrawlURL.IncludeInIncCrawl = 0 THEN #Docs.Scope ELSE _MSSCrawlURL.CrawlScope END,
    ErrorDeleteCount = 0,
    SecurityID = #Docs.SecurityID,
    PHFlags = #Docs.PHFlags,
    LogLevel = #Docs.LogLevel,
    FirstErrorTime = NULL,
    FirstErrorDeleteTime = NULL,
    SDHash = #Docs.SDHash,
    IncludeInIncCrawl = CASE WHEN #Docs.TransactionFlags & @TF_USE_CHANGELOG = 0 THEN
                            CASE WHEN (#Docs.TransactionFlags & @TF_USES_EXTENDED_DIRLINKS = 0 OR #Docs.TransactionFlags & @TF_DIRECTORY <> 0) THEN 1 ELSE 0 END
                        ELSE _MSSCrawlURL.IncludeInIncCrawl END,
    IncludeInSecCrawl = 0,
    RefreshBucket = #Docs.RefreshBucket,
    RefreshPromoteCount = #Docs.RefreshPromoteCount,
    RefreshNextTime = CASE WHEN #Docs.RefreshInterval <> 0 THEN DATEADD(minute, #Docs.RefreshInterval, GetUTCDate()) ELSE NULL END,
    TenantID = #Docs.TenantID,
    SPOIndexTypeName = #Docs.SPOIndexTypeName,
    SCSClientID = #Docs.SCSClientID,
    SecurityUpdateErrorCount = 0
FROM #Docs
CROSS APPLY TVF_MSSCrawlURL_DocID(#Docs.DocID) AS _MSSCrawlURL
WHERE IsProcessedFast = 1
OPTION(FORCE ORDER)
--Update ContentSourceID because the ownership might have changed
UPDATE _MSSCrawlURLReport
SET DisplayURL = SUBSTRING(#Docs.DisplayURL, 1, 450),
    DisplayURLTail = CASE WHEN Len(#Docs.DisplayURL) > 450 THEN Substring(#Docs.DisplayURL, 450, Len(#Docs.DisplayURL) - 450) ELSE NULL END,
    ContentSourceID = _MSSCrawlURL.ContentSourceID,
    TimeStamp = GetUTCDate(), 
    ErrorID = #Docs.ErrorID,
    ErrorLevel = #Docs.ErrorLevel,
    LogLevel = #Docs.LogLevel,
    ErrorDesc = #Docs.ErrorDesc,
    TenantID = #Docs.TenantID,
    IsCommitted = 1,
    LastRepositoryModifiedTime = #Docs.LastRepositoryModifiedTime,
    ErrorCount = 0
FROM #Docs
CROSS APPLY TVF_MSSCrawlURLReport_URLID(#Docs.DocID) AS _MSSCrawlURLReport
CROSS APPLY TVF_MSSCrawlURL_DocID(#Docs.DocID) AS _MSSCrawlURL
WHERE IsProcessedFast = 1
AND _MSSCrawlURLReport.IsDeleted = 0
AND #Docs.hrResult <> @PRTH_S_NOT_MODIFIED 
OPTION (FORCE ORDER)
INSERT INTO MSSCrawlHostsLog (CrawlID, HostID) 
SELECT DISTINCT #Docs.CrawlID, _MSSCrawlURL.HostID
FROM #Docs
CROSS APPLY TVF_MSSCrawlURL_DocID(#Docs.DocID) AS _MSSCrawlURL
WHERE IsProcessedFast = 1
OPTION (FORCE ORDER)
UPDATE #Docs
SET IsProcessedFast = 2
FROM #Docs
CROSS APPLY TVF_MSSCrawlURL_DocID(#Docs.DocID) AS _MSSCrawlURL
WHERE #Docs.IsProcessedFast = 0
    AND #Docs.TransactionStatus != @TS_RETRY
    AND #Docs.TransactionType != @GTHR_CA_DELETE
    AND #Docs.TransactionFlags & @TF_UPDATE_SECURITY_ONLY <> 0
    AND _MSSCrawlURL.DeletePending = 0
    AND _MSSCrawlURL.CommitCrawlID <= #Docs.LastCrawlID
    AND _MSSCrawlURL.CommitSecurityCrawlID <= #Docs.LastCrawlID
OPTION(FORCE ORDER)
UPDATE _MSSCrawlURL
SET SecurityID = #Docs.SecurityID,
    PHFlags = #Docs.PHFlags,
    SDHash = CASE WHEN #Docs.ErrorLevel = @ERRORLEVEL_ERROR THEN NULL ELSE #Docs.SDHash END,
    SecurityUpdateErrorID = CASE WHEN #Docs.ErrorLevel = @ERRORLEVEL_ERROR THEN #Docs.ErrorID ELSE 0 END,
    IncludeInSecCrawl = CASE WHEN #Docs.ErrorLevel = @ERRORLEVEL_ERROR THEN 1 ELSE 0 END,
    CommitSecurityCrawlID = #Docs.LastCrawlID,
    SecurityUpdateErrorCount = CASE WHEN  #Docs.ErrorLevel = @ERRORLEVEL_ERROR 
                                    THEN CASE WHEN _MSSCrawlURL.SecurityUpdateErrorCount  < @MAX_SECURITY_UPDATE_ERRORS THEN _MSSCrawlURL.SecurityUpdateErrorCount + 1 ELSE 0 END
                                    ELSE 0 END, --reset in case of success (increase SecurityUpdateErrorCount only for repetitive errors)
    IncludeInIncCrawl = CASE WHEN  #Docs.ErrorLevel = @ERRORLEVEL_ERROR AND _MSSCrawlURL.SecurityUpdateErrorCount >= @MAX_SECURITY_UPDATE_ERRORS THEN 1
                             ELSE _MSSCrawlURL.IncludeInIncCrawl END,
    CrawlScope = CASE WHEN  #Docs.ErrorLevel = @ERRORLEVEL_ERROR AND _MSSCrawlURL.SecurityUpdateErrorCount >= @MAX_SECURITY_UPDATE_ERRORS THEN @SCOPE_DEEP
                      ELSE _MSSCrawlURL.CrawlScope END
FROM #Docs
CROSS APPLY TVF_MSSCrawlURL_DocID(#Docs.DocID) AS _MSSCrawlURL
WHERE IsProcessedFast = 2
OPTION(FORCE ORDER)
DELETE _MSSCrawlQueue
FROM #Docs
CROSS APPLY TVF_MSSCrawlQueue_SeqID(#Docs.SeqID) AS _MSSCrawlQueue
WHERE IsProcessedFast != 0
OPTION(FORCE ORDER)
DECLARE Documents CURSOR FAST_FORWARD FOR
SELECT DocID, 
    CrawlID, 
    CrawlType, 
    TransactionType,	
    Scope, 
    TransactionFlags, 
    CompactURL, CompactHash, 
    ParentCompactURL, ParentCompactHash, 
    DisplayURL, DisplayHash, 
    LastModifiedTime, 
    EndPathFlag, 
    PropMD5, 
    MD5, 
    FolderDelCount, 
    HostDepth, EnumerationDepth, 
    RetryCount, DelayRetryCount, 
    IndexType, 
    SeqID, 
    ExclusionReason, 
    ChangeLogCookie, 
    ChangeLogCookieType, 
    ErrorDesc, 
    hrResult, 
    TransactionStatus, 
    ErrorID, ErrorLevel, MarkDelete, 
    SecurityID, 
    PHFlags, 
    LogLevel, 
    RecrawlErrorCount, RecrawlErrorInterval, 
    ErrorCountAllowed, ErrorIntervalAllowed, 
    ErrorDeleteCountAllowed, ErrorDeleteIntervalAllowed, 
    ChangeLogCookieEnd, 
    SDHash,
    MiniCrawlID,
    TenantID,
    RefreshBucket,
    RefreshPromoteCount,
    RefreshInterval,
    DeleteAfterManyErrors,
    LastRepositoryModifiedTime,
    SPOIndexTypeName,
    SCSClientID
FROM #Docs
WHERE IsProcessedFast = 0
OPEN Documents
FETCH NEXT FROM Documents INTO 
    @DocID, 
    @CrawlID, 
    @CrawlType, 
    @TransactionType,	
    @Scope,	
    @TransactionFlags, 
    @CompactURL, @CompactHash, 
    @ParentCompactURL, @ParentCompactHash, 
    @DisplayURL, @DisplayHash, 
    @LastModifiedTime, 
    @EndPathFlag, 
    @PropMD5, 
    @MD5, 
    @FolderDelCount, 
    @HostDepth, @EnumerationDepth, 
    @RetryCount, @DelayRetryCount, 
    @IndexType, 
    @SeqID, 
    @ExclusionReason, 
    @ChangeLogCookie, 
    @ChangeLogCookieType, 
    @ErrorDesc, 
    @hrResult, 
    @TransactionStatus, 
    @ErrorID, @ErrorLevel, @MarkDelete, 
    @SecurityID, @PHFlags, 
    @LogLevel, 
    @RecrawlErrorCount, @RecrawlErrorInterval,
    @ErrorCountAllowed, @ErrorIntervalAllowed, 
    @ErrorDeleteCountAllowed, @ErrorDeleteIntervalAllowed, 
    @ChangeLogCookieEnd, 
    @SDHash,
    @MiniCrawlID,
    @TenantID,
    @RefreshBucket,
    @RefreshPromoteCount,
    @RefreshInterval,
    @DeleteAfterManyErrors,
    @LastRepositoryModifiedTime,
    @SPOIndexTypeName,
    @SCSClientID
WHILE @@FETCH_STATUS = 0
BEGIN
    EXEC proc_MSS_ProcessCommitted
        @DocID, 
        @CrawlID, 
        @CrawlType, 
        @TransactionType,	
        @Scope,	
        @TransactionFlags, 
        @CompactURL, @CompactHash, 
        @ParentCompactURL, @ParentCompactHash, 
        @DisplayURL, @DisplayHash, 
        @LastModifiedTime, 
        @EndPathFlag, 
        @PropMD5, 
        @MD5, 
        @FolderDelCount, 
        @HostDepth, @EnumerationDepth, 
        @RetryCount, @DelayRetryCount, 
        @IndexType, 
        @SeqID, 
        @ExclusionReason, 
        @ChangeLogCookie, 
        @ChangeLogCookieEnd, 
        @ChangeLogCookieType, 
        @ErrorDesc, 
        @hrResult, 
        @TransactionStatus, 
        @ErrorID, @ErrorLevel, @MarkDelete, 
        @SecurityID, @PHFlags, 
        @LogLevel,
        @RecrawlErrorCount, @RecrawlErrorInterval, 
        @ErrorCountAllowed, @ErrorIntervalAllowed, 
        @ErrorDeleteCountAllowed, @ErrorDeleteIntervalAllowed, 
        @SDHash,
        @MiniCrawlID,
        @TenantID,
        @RefreshBucket,
        @RefreshPromoteCount,
        @RefreshInterval,
        @DeleteAfterManyErrors,
        @LastRepositoryModifiedTime,
        @SPOIndexTypeName,
        @SCSClientID
    FETCH NEXT FROM Documents INTO 
        @DocID, 
        @CrawlID, 
        @CrawlType, 
        @TransactionType,	
        @Scope,	
        @TransactionFlags, 
        @CompactURL, @CompactHash, 
        @ParentCompactURL, @ParentCompactHash, 
        @DisplayURL, @DisplayHash, 
        @LastModifiedTime, 
        @EndPathFlag, 
        @PropMD5, 
        @MD5, 
        @FolderDelCount, 
        @HostDepth, @EnumerationDepth, 
        @RetryCount, @DelayRetryCount, 
        @IndexType, 
        @SeqID, 
        @ExclusionReason, 
        @ChangeLogCookie, 
        @ChangeLogCookieType, 
        @ErrorDesc, 
        @hrResult, 
        @TransactionStatus, 
        @ErrorID, @ErrorLevel, @MarkDelete, 
        @SecurityID, @PHFlags, 
        @LogLevel, 
        @RecrawlErrorCount, @RecrawlErrorInterval,
        @ErrorCountAllowed, @ErrorIntervalAllowed, 
        @ErrorDeleteCountAllowed, @ErrorDeleteIntervalAllowed, 
        @ChangeLogCookieEnd, 
        @SDHash,
        @MiniCrawlID,
        @TenantID,
        @RefreshBucket,
        @RefreshPromoteCount,
        @RefreshInterval,
        @DeleteAfterManyErrors,
        @LastRepositoryModifiedTime,
        @SPOIndexTypeName,
        @SCSClientID
END 
CLOSE Documents
DEALLOCATE Documents
COMMIT TRANSACTION
RETURN 1
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ProcessNew' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ProcessNew
GO
CREATE PROCEDURE dbo.proc_MSS_ProcessNew
@PartitionID int,
@DocID int OUTPUT,
@StartAddressID int, 
@ContentSourceID int, 
@CrawlID int, 
@SourceDocID int, 
@TransactionFlags int, 
@HostDepth int, 
@EnumerationDepth int, 
@EndPathFlag tinyint, 
@HostID int,
@SourceHostID int,
@AccessURL nvarchar(4000), 
@AccessHash int, 
@CompactURL nvarchar(80), 
@CompactHash int, 
@DisplayURL nvarchar(4000), 
@DisplayHash int, 
@AccessHash256 varbinary(32),
@TenantID uniqueidentifier
AS
SET NOCOUNT ON 
DECLARE @SCOPE_SHALLOW tinyint SET @SCOPE_SHALLOW = 0X0001 DECLARE @SCOPE_DEEP tinyint SET @SCOPE_DEEP = 0X0002
SELECT @DocID = (SELECT TOP 1 DocID FROM MSSDocIDsAvailable WITH (TABLOCKX)) 
IF @DocID IS NOT NULL AND @DocID <> 0
BEGIN
    DELETE FROM MSSDocIDsAvailable WHERE DocID = @DocID
END
ELSE
BEGIN
    DECLARE @MaxDocID int, @NextDocID2 int, @MaxDocID2 int
    SELECT @DocID = NextDocID, @MaxDocID = MaxDocID, @NextDocID2 = NextDocID2, @MaxDocID2 = MaxDocID2 FROM MSSNextDocID
    IF @DocID > @MaxDocID 
    BEGIN
        IF @NextDocID2 = 0
        BEGIN
            --need more DocIDs
            RETURN 2
        END
        --start using DocIDs from the next chunk
        SET @DocID = @NextDocID2
        UPDATE MSSNextDocID SET
            NextDocID = @NextDocID2 + 1,
            MaxDocID = MaxDocID2,
            NextDocID2 = 0,
            MaxDocID2 = 0
    END
    ELSE
    BEGIN
        UPDATE MSSNextDocID SET NextDocID = @DocID + 1
    END
END
INSERT INTO MSSCrawlURL (
    PartitionID,
    StartAddressID, 
    ContentSourceID,
    DocID,
    CrawlID, 
    FirstCrawlID,
    AccessURL, 
    AccessHash,
    CompactURL,
    CompactHash,
    TransactionFlags, 
    HostDepth,
    EnumerationDepth,
    ParentDocID,
    EndPathFlag, 
    CrawlScope,
    HostID,
    ParentHostID,
    AccessHash256,
    TenantID)
VALUES ( 
    @PartitionID,
    @StartAddressID,
    @ContentSourceID,
    @DocID,
    @CrawlID,
    @CrawlID,
    @AccessURL,
    @AccessHash,
    @CompactURL,
    @CompactHash,
    @TransactionFlags,
    @HostDepth,
    @EnumerationDepth,
    @SourceDocID,
    @EndPathFlag,
    @SCOPE_DEEP,
    @HostID,
    @SourceHostID,
    @AccessHash256,
    @TenantID)
INSERT INTO MSSCrawlURLReport (
    PartitionID, 
    URLID, 
    DisplayURL, 
    DisplayURLTail, 
    IsDeleted, 
    ContentSourceID, 
    HostID, 
    TimeStamp,
    TenantID)
VALUES (
    @PartitionID, 
    @DocID, 
    SUBSTRING(@DisplayURL, 1, 450), CASE WHEN Len(@DisplayURL) > 450 THEN Substring(@DisplayURL, 450, Len(@DisplayURL) - 450) ELSE NULL END, 
    0, 
    @ContentSourceID, 
    @HostID, 
    GetUTCDate(),
    @TenantID)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ProcessLink' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ProcessLink
GO
CREATE PROCEDURE dbo.proc_MSS_ProcessLink
@PartitionID int,
@DocID int OUTPUT,
@StartAddressID int, 
@ContentSourceID int, 
@CrawlID int, 
@CrawlType tinyint,
@SourceDocID int, 
@ItemType tinyint, 
@TransactionType tinyint, 
@Scope tinyint, 
@TransactionFlags int, 
@AccessURL nvarchar(4000), 
@AccessHash int, 
@CompactURL nvarchar(80), 
@CompactHash int, 
@ParentCompactURL nvarchar(500), 
@ParentCompactHash int, 
@DisplayURL nvarchar(4000), 
@DisplayHash int, 
@LastModifiedTime bigint, 
@EndPathFlag tinyint, 
@PropMD5 int, 
@HostDepth int, 
@EnumerationDepth int, 
@SeqID bigint, 
@ProtocolSwitch bit,
@HostID int,
@SourceHostID int,
@SourceIsStartAddress bit,
@SourceHostHop bit,
@ErrorID int, 
@ErrorLevel tinyint, 
@MarkDelete bit,
@CachedBlob varbinary(8000), 
@ExclusionReason tinyint,
@AccessHash256 varbinary(32),
@MiniCrawlID int,
@TimeInsertedInLinksTable datetime,
@TenantID uniqueidentifier,
@ChangeTime bigint
AS
SET NOCOUNT ON  
DECLARE @ITEMTYPE_INVALIDLINK tinyint SET @ITEMTYPE_INVALIDLINK = 0 DECLARE @ITEMTYPE_STARTADDRESS tinyint SET @ITEMTYPE_STARTADDRESS = 1 DECLARE @ITEMTYPE_LINK tinyint SET @ITEMTYPE_LINK = 2 DECLARE @ITEMTYPE_LINK_CHANGELOG tinyint SET @ITEMTYPE_LINK_CHANGELOG = 4 DECLARE @ITEMTYPE_LINK_EXCLUDED tinyint SET @ITEMTYPE_LINK_EXCLUDED = 5 DECLARE @ITEMTYPE_LASTLINK tinyint SET @ITEMTYPE_LASTLINK = 7 DECLARE @ITEMTYPE_LINK_DISCOVERED tinyint SET @ITEMTYPE_LINK_DISCOVERED = 8
DECLARE @ERRORLEVEL_SUCCESS tinyint SET @ERRORLEVEL_SUCCESS = 0 DECLARE @ERRORLEVEL_WARNING tinyint SET @ERRORLEVEL_WARNING = 1 DECLARE @ERRORLEVEL_ERROR tinyint SET @ERRORLEVEL_ERROR = 2
DECLARE @GTHR_CA_ADD tinyint SET @GTHR_CA_ADD = 0 DECLARE @GTHR_CA_DELETE tinyint SET @GTHR_CA_DELETE = 1 DECLARE @GTHR_CA_MODIFY tinyint SET @GTHR_CA_MODIFY = 2 DECLARE @GTHR_CA_MOVE_RENAME tinyint SET @GTHR_CA_MOVE_RENAME = 3 
DECLARE @SCOPE_SHALLOW tinyint SET @SCOPE_SHALLOW = 0X0001 DECLARE @SCOPE_DEEP tinyint SET @SCOPE_DEEP = 0X0002
DECLARE @CRAWLTYPE_FULL int SET @CRAWLTYPE_FULL = 1 DECLARE @CRAWLTYPE_INCREMENTAL int SET @CRAWLTYPE_INCREMENTAL = 2 DECLARE @CRAWLTYPE_DELETE int SET @CRAWLTYPE_DELETE = 6 
DECLARE @TF_DIRECTORY int = 0x0004 DECLARE @TF_FOLLOW_DIRECTORIES int = 0x0008 DECLARE @TF_USES_EXTENDED_DIRLINKS int = 0x0200 DECLARE @TF_USE_LAST_MODIFIED int = 0x0040 DECLARE @TF_HOST_HOP int = 0x00010000 DECLARE @TF_UPDATE_SECURITY_ONLY int = 0x2000000 DECLARE @TF_UPDATE_CACHEDSECURITY_ONLY int = 0x0200000 DECLARE @TF_IGNORE_SITE_DELETE int = 0x00000400 DECLARE @TF_IGNORE_HOST_HOP int = 0x0000800 DECLARE @TF_POSTPONE_SECURITY_MINICRAWL int = 0x00004000 DECLARE @TF_USE_CHANGELOG int = 0x0001000 DECLARE @TF_REFRESH_ONLY int = 0x01000000 DECLARE @TF_FORCE_FULL_CRAWL int = 0x10000000 DECLARE @TF_DELETE_FROM_RENAME int = 0x20000000 DECLARE @TF_ONENOTE_PAGE int = 0x40000000
DECLARE @PRTH_S_NOT_MODIFIED int SET @PRTH_S_NOT_MODIFIED = 0x41203 DECLARE @GTHR_E_URL_EXCLUDED int SET @GTHR_E_URL_EXCLUDED = 0x80040d07 DECLARE @GTHR_S_NO_INDEX int SET @GTHR_S_NO_INDEX = 0x40D90 DECLARE @WSS_TOKEN_TOO_EARLY int SET @WSS_TOKEN_TOO_EARLY = 0x810200BC DECLARE @PRTH_E_ACCESS_DENIED int SET @PRTH_E_ACCESS_DENIED = 0x80041205 DECLARE @PRTH_E_OBJ_NOT_FOUND int SET @PRTH_E_OBJ_NOT_FOUND = 0x80041201 DECLARE @STS_NO_INDEX int SET @STS_NO_INDEX = 0x0004123A DECLARE @PRTH_E_SHAREPOINT_VERSION_UPGRADE int SET @PRTH_E_SHAREPOINT_VERSION_UPGRADE = 0x8004FD36 DECLARE @DOCPARSING_E_MALFORMED_FILE int SET @DOCPARSING_E_MALFORMED_FILE = 0x8004FE3F 
DECLARE @CRAWL_STATUS_STARTING int SET @CRAWL_STATUS_STARTING = 1 DECLARE @CRAWL_STATUS_STARTED int SET @CRAWL_STATUS_STARTED = 4 DECLARE @CRAWL_STATUS_START_FAILED int SET @CRAWL_STATUS_START_FAILED = 5 DECLARE @CRAWL_STATUS_DONE int SET @CRAWL_STATUS_DONE = 11 DECLARE @CRAWL_STATUS_COMPLETING int SET @CRAWL_STATUS_COMPLETING = 14 DECLARE @CRAWL_STATUS_STOPPING int SET @CRAWL_STATUS_STOPPING = 13 DECLARE @CRAWL_STATUS_STOP int SET @CRAWL_STATUS_STOP = 12 DECLARE @CRAWL_STATUS_PAUSED int SET @CRAWL_STATUS_PAUSED = 9 DECLARE @CRAWL_STATUS_PAUSING int SET @CRAWL_STATUS_PAUSING = 8 DECLARE @CRAWL_STATUS_RESUMING int SET @CRAWL_STATUS_RESUMING = 7 DECLARE @CRAWL_STATUS_CONTINUOUS_TRANSITION int SET @CRAWL_STATUS_CONTINUOUS_TRANSITION = 20
DECLARE @DELETE_ERROR tinyint SET @DELETE_ERROR = 1 DECLARE @DELETE_CRAWL tinyint SET @DELETE_CRAWL = 2 DECLARE @DELETE_UNVISITED_FULL tinyint SET @DELETE_UNVISITED_FULL = 3 DECLARE @DELETE_UNVISITED_INC tinyint SET @DELETE_UNVISITED_INC = 4 DECLARE @DELETE_UNVISITED_LOG tinyint SET @DELETE_UNVISITED_LOG = 5 DECLARE @DELETE_RECURSIVE tinyint SET @DELETE_RECURSIVE = 6 DECLARE @DELETE_EXCLUDED tinyint SET @DELETE_EXCLUDED = 7 DECLARE @DELETE_CHANGELOG tinyint SET @DELETE_CHANGELOG = 8 DECLARE @DELETE_EXPIRED tinyint SET @DELETE_EXPIRED = 9 
DECLARE @MINI_HIGH_PRIORITY_CRAWL_ID int SET @MINI_HIGH_PRIORITY_CRAWL_ID = 1 DECLARE @MINI_LOW_PRIORITY_CRAWL_ID int SET @MINI_LOW_PRIORITY_CRAWL_ID = 2
DECLARE @NotModifiedErrorID int SET @NotModifiedErrorID = 1
DECLARE @NotModifiedErrorLevel int SET @NotModifiedErrorLevel = 0
DECLARE
@HisCrawlID int,
@HisCommitCrawlID int, 
@HisParentDocID int,
@HisLastModifiedTime bigint,
@HisStartAddressID int,
@HisTransactionFlags int,
@HisCrawlScope int,
@HisAccessURL nvarchar(4000), 
@HisAccessHash int, 
@HisSecurityUpdateCrawlID int, 
@HisIsCachedSecurityCrawl bit,
@HisErrorLevel tinyint,
@CurrentCrawlID int,
@CreateAddModifyTransaction int,
@CreateDeleteTransaction int,
@RetVal int
SET @CreateAddModifyTransaction = 0
SET @CreateDeleteTransaction = 0
SET @HisSecurityUpdateCrawlID = 0
SET @HisIsCachedSecurityCrawl = 0
SET @CurrentCrawlID = dbo.fn_MSS_GetCurrentCrawlID( @CrawlID , @MiniCrawlID )
--Find the link in the history 
--Delete
--  find the document in the history by DocID when the partition is subpartitioned (and the DocID is available already)
--  if not subpartitioned, find the document by compact URL
IF (@ITEMTYPE_LINK_CHANGELOG = @ItemType AND @GTHR_CA_DELETE = @TransactionType)
BEGIN
    IF @DocID != -1
    BEGIN
        SELECT @HisCrawlID = CrawlID, 
            @HisCommitCrawlID = CommitCrawlID, 
            @HisParentDocID = ParentDocID,
            @HisLastModifiedTime = LastModifiedTime, 
            @HisStartAddressID = StartAddressID, 
            @HisTransactionFlags = TransactionFlags,
            @HisCrawlScope = CrawlScope,
            @AccessURL = AccessURL, @AccessHash = AccessHash
        FROM TVF_MSSCrawlURL_DocID(@DocID)
    END
    ELSE
    BEGIN
        SELECT @DocID = DocID, 
            @HisCrawlID = CrawlID, 
            @HisCommitCrawlID = CommitCrawlID, 
            @HisParentDocID = ParentDocID,
            @HisLastModifiedTime = LastModifiedTime, 
            @HisStartAddressID = StartAddressID, 
            @HisTransactionFlags = TransactionFlags,
            @HisCrawlScope = CrawlScope,
            @AccessURL = AccessURL, @AccessHash = AccessHash
        FROM TVF_MSSCrawlURL_CompactHash(@CompactHash, @CompactURL, @PartitionID)
    END
    IF @@ROWCOUNT = 0
        RETURN
END
--Add or Modify
ELSE 
BEGIN
    IF @DocID = -1 SET @DocID = NULL
    IF @DocID IS NULL 
    --new document not processed in a batch
    BEGIN
        SELECT @DocID = DocID, 
            @HisCrawlID = CrawlID, 
            @HisCommitCrawlID = CommitCrawlID, 
            @HisParentDocID = ParentDocID,
            @HisLastModifiedTime = LastModifiedTime, 
            @HisStartAddressID = StartAddressID, 
            @HisTransactionFlags = TransactionFlags,
            @HisCrawlScope = CrawlScope,
            @HisSecurityUpdateCrawlID = SecurityUpdateCrawlID,
            @HisIsCachedSecurityCrawl = IsCachedSecurityCrawl,
            @HisErrorLevel = ErrorLevel
        FROM TVF_MSSCrawlURL_AccessHash(@AccessHash, @AccessURL, @PartitionID)
    END
    ELSE
    BEGIN
        SELECT @HisCrawlID = CrawlID, 
            @HisCommitCrawlID = CommitCrawlID, 
            @HisParentDocID = ParentDocID,
            @HisLastModifiedTime = LastModifiedTime, 
            @HisStartAddressID = StartAddressID, 
            @HisTransactionFlags = TransactionFlags,
            @HisCrawlScope = CrawlScope,
            @HisSecurityUpdateCrawlID = SecurityUpdateCrawlID,
            @HisIsCachedSecurityCrawl = IsCachedSecurityCrawl,
            @HisErrorLevel = ErrorLevel
        FROM TVF_MSSCrawlURL_DocID(@DocID)
    END        
END
IF @TransactionFlags & @TF_UPDATE_SECURITY_ONLY != 0
BEGIN
    --postpone the change if the document was never committed; the full/incremental crawl will process process it out of order anyway
    IF @DocID IS NOT NULL
        AND @HisCommitCrawlID = 0
    BEGIN
        INSERT INTO MSSCrawlPostponedQueue (
            PartitionID,      
            DocID,            
            StartAddressID,   
            ContentSourceID,  
            TransactionType,  
            Scope,            
            TransactionFlags, 
            HostDepth,        
            EnumerationDepth, 
            SourceDocID,      
            HostID)           
        SELECT     
            @PartitionID,      
            @DocID,            
            @StartAddressID,   
            @ContentSourceID,  
            @TransactionType,  
            @Scope,            
            @TransactionFlags, 
            @HostDepth,        
            @EnumerationDepth, 
            @SourceDocID,      
            @HostID
        RETURN
    END
    IF @DocID IS NOT NULL
    BEGIN
        DECLARE @IsCachedSecurityCrawl bit
        SET @IsCachedSecurityCrawl = 0
        IF @TransactionFlags & @TF_UPDATE_CACHEDSECURITY_ONLY  <> 0
        BEGIN
            SET @IsCachedSecurityCrawl = 1
        END
        DECLARE @TransactionFlagMask int
        SET @TransactionFlagMask = CASE @IsCachedSecurityCrawl 
            WHEN 1 THEN @TF_UPDATE_SECURITY_ONLY | @TF_UPDATE_CACHEDSECURITY_ONLY
            ELSE @TF_UPDATE_SECURITY_ONLY
        END
        IF (@HisSecurityUpdateCrawlID < @CurrentCrawlID
            OR (@HisSecurityUpdateCrawlID = @CurrentCrawlID AND @IsCachedSecurityCrawl = 0 AND @HisIsCachedSecurityCrawl = 1))
        BEGIN
            UPDATE TVF_MSSCrawlURL_DocID(@DocID)
            SET SecurityUpdateCrawlID = @CurrentCrawlID, 
                IsCachedSecurityCrawl = @IsCachedSecurityCrawl,
                SecurityID = CASE @IsCachedSecurityCrawl WHEN 1 THEN SecurityID ELSE NULL END 
            INSERT INTO MSSCrawlQueue (
                PartitionID,
                CrawlID,
                StartAddressID, 
                DocID,                  
                TransactionType,
                Scope, 
                TransactionFlags,
                HostDepth,
                EnumerationDepth,
                SourceDocID,
                ContentSourceID,
                HostID,
                MiniCrawlID)
            SELECT
                @PartitionID,
                @CrawlID,
                @StartAddressID,
                @DocID,
                @GTHR_CA_MODIFY,
                @SCOPE_DEEP,   
                TransactionFlags | @TransactionFlagMask, 
                HostDepth,
                EnumerationDepth,
                ParentDocID,
                @ContentSourceID,
                HostID,
                @MiniCrawlID
            FROM TVF_MSSCrawlURL_DocID(@DocID)
            --If there are security only transactions for previous crawl and not in processing state they can be removed
            --as they will be processed by the current Crawl
            DELETE _MSSCrawlQueue
            OUTPUT DELETED.PartitionID, DELETED.DocID, DELETED.LastCrawlID, @CurrentCrawlID , @MiniCrawlID, DELETED.TransactionType , DELETED.TransactionFlags , DELETED.Scope , 2 , GetUTCDate()
                INTO MSSDocMultipleUpdatesLog
            FROM TVF_MSSCrawlQueue_DocID(@DocID) _MSSCrawlQueue
            WHERE TransactionType = @GTHR_CA_MODIFY AND
                -- TransactionFlag Mask is a bit mask with two fields SecurityOnly or CachedSecurityOnly Change.
                -- SecurityOnly Crawl removes both CachedSecurityOnly and SecurityOnly from older crawls.  CachedSecurityOnly removes only the CachedSecurityOnly from older crawls.
                TransactionFlags & @TransactionFlagMask = @TransactionFlagMask AND 
                ( LastCrawlID < @CurrentCrawlID OR 
                    --If a document is already queued for CachedSecurityOnly in the current crawl and the current change is SecurityOnly remove that CachedSecurityOnly.
                    (LastCrawlID = @CurrentCrawlID AND @IsCachedSecurityCrawl = 0 AND TransactionFlags & @TF_UPDATE_CACHEDSECURITY_ONLY = @TF_UPDATE_CACHEDSECURITY_ONLY) 
                ) AND
                BatchID = 0
        END
    END 
    RETURN
END
IF @ItemType = @ITEMTYPE_STARTADDRESS AND @CrawlType = @CRAWLTYPE_FULL
BEGIN
    DELETE TVF_MSSCrawlPostponedQueue_ContentSourceID(@ContentSourceID)
    WHERE StartAddressID = @StartAddressID
    AND TransactionType != @GTHR_CA_DELETE
END
--start addresses in the incremental crawl can be ignored, if they are already in the history
IF @DocID IS NOT NULL AND @ItemType = @ITEMTYPE_STARTADDRESS AND @CrawlType = @CRAWLTYPE_INCREMENTAL
BEGIN
    UPDATE TVF_MSSCrawlURL_DocID(@DocID)
    SET CrawlID = @CurrentCrawlID, ParentDocID = -1, StartAddressID = @StartAddressID, ContentSourceID = @ContentSourceID 
    RETURN
END
--ignore links already processed during this crawl 
IF @DocID IS NOT NULL AND @TransactionType <> @GTHR_CA_DELETE
BEGIN
    IF NOT (@CrawlType = @CRAWLTYPE_INCREMENTAL AND @TransactionFlags & @TF_USE_CHANGELOG != 0)
    --not a change log crawl
    BEGIN
        IF @HisCrawlID = @CurrentCrawlID
            RETURN
    END
    ELSE
    --change log crawl
    BEGIN
        --ignore links in the change log crawl if the document is not yet committed
        IF @ITEMTYPE_STARTADDRESS != @ItemType AND 
            (@GTHR_CA_MODIFY = @TransactionType OR @GTHR_CA_ADD = @TransactionType) AND 
            @HisCommitCrawlID = 0
            RETURN
        --ignore items already processed in the change log crawl
        IF @HisCrawlID >= @CurrentCrawlID AND 
            @HisCommitCrawlID != 0 AND 
            @HisTransactionFlags & @TF_USES_EXTENDED_DIRLINKS <> 0 AND 
            @HisTransactionFlags & @TF_DIRECTORY = 0
            RETURN
        --ignore any document if it was already processed with scope deep
        IF @HisCrawlID >= @CurrentCrawlID AND 
            @HisCommitCrawlID != 0 AND 
            @HisCrawlScope = @SCOPE_DEEP
            RETURN
        --ignore shallow transactions if the document failed in a deep transaction
        IF @HisCommitCrawlID != 0 AND 
            @HisErrorLevel = @ERRORLEVEL_ERROR AND
            @HisCrawlScope = @SCOPE_DEEP AND
            @Scope = @SCOPE_SHALLOW
            RETURN
    END
END
IF @DocID IS NOT NULL AND @StartAddressID != @HisStartAddressID
BEGIN
    --1
    IF @HisParentDocID = -1 AND
        @ITEMTYPE_STARTADDRESS != @ItemType
    BEGIN
        INSERT INTO MSSCrawlLinksLog (PartitionID, DocID, CrawlID, AccessURL, AccessHash, Reason, StartAddressID, SourceDocID, HostID, SourceHostID, HisStartAddressID, HisParentDocID)
        VALUES (@PartitionID, @DocID, @CurrentCrawlID, @AccessURL, @AccessHash, 1, @StartAddressID, @SourceDocID, @HostID, 0, @HisStartAddressID, @HisParentDocID)
        RETURN
    END
    --2
    IF @SourceDocID != -1 AND
        @HostID != @SourceHostID AND
        @TransactionFlags & @TF_IGNORE_HOST_HOP = 0
    BEGIN
        INSERT INTO MSSCrawlLinksLog (PartitionID, DocID, CrawlID, AccessURL, AccessHash, Reason, StartAddressID, SourceDocID, HostID, SourceHostID, HisStartAddressID, HisParentDocID)
        VALUES (@PartitionID, @DocID, @CurrentCrawlID, @AccessURL, @AccessHash, 2, @StartAddressID, @SourceDocID, @HostID, @SourceHostID, @HisStartAddressID, @HisParentDocID)
        RETURN
    END
    --3
    IF @SourceDocID != -1 AND
        @ProtocolSwitch = 1 AND
        @SourceIsStartAddress != 1 AND
        @SourceHostHop = 1
    BEGIN
        INSERT INTO MSSCrawlLinksLog (PartitionID, DocID, CrawlID, AccessURL, AccessHash, Reason, StartAddressID, SourceDocID, HostID, SourceHostID, HisStartAddressID, HisParentDocID)
        VALUES (@PartitionID, @DocID, @CurrentCrawlID, @AccessURL, @AccessHash, 3, @StartAddressID, @SourceDocID, @HostID, @SourceHostID, @HisStartAddressID, @HisParentDocID)
        RETURN
    END
    INSERT INTO MSSCrawlLinksLog (PartitionID, DocID, CrawlID, AccessURL, AccessHash, Reason, StartAddressID, SourceDocID, HostID, SourceHostID, HisStartAddressID, HisParentDocID)
    VALUES (@PartitionID, @DocID, @CurrentCrawlID, @AccessURL, @AccessHash, 4, @StartAddressID, @SourceDocID, @HostID, @SourceHostID, @HisStartAddressID, @HisParentDocID)
END
--Ignore OneNote pages if LastModifiedTime in link is the same as what we last saw
IF  @DocID IS NOT NULL AND
    (@TransactionFlags & @TF_ONENOTE_PAGE) <> 0 AND
    @LastModifiedTime <= @HisLastModifiedTime
BEGIN    
    RETURN
END
--Ignore Dir Links with time in the incremental crawl if they are not modified
IF @CrawlType = @CRAWLTYPE_INCREMENTAL AND
    @DocID IS NOT NULL AND
    @TransactionFlags & @TF_USE_CHANGELOG = 0 AND
    @CurrentCrawlID > @HisCrawlID  AND
    (@TransactionFlags & @TF_USES_EXTENDED_DIRLINKS) <> 0 AND
    @LastModifiedTime = @HisLastModifiedTime
BEGIN
    UPDATE TVF_MSSCrawlURL_DocID(@DocID)
    SET CrawlID = @CurrentCrawlID, CommitCrawlID = @CurrentCrawlID, ErrorID = @NotModifiedErrorID, ErrorLevel = @NotModifiedErrorLevel
    RETURN
END
--postpone site collections deletes in the continuous crawl to the next incremental crawl
IF @CrawlID IN (@MINI_HIGH_PRIORITY_CRAWL_ID, @MINI_LOW_PRIORITY_CRAWL_ID)
    AND @TransactionType = @GTHR_CA_DELETE
    AND @AccessURL like '%siteid=%'
    AND @AccessURL not like '%webid=%'
    AND (@TransactionFlags & @TF_DELETE_FROM_RENAME) = 0
BEGIN
    INSERT INTO MSSCrawlPostponedQueue (
        PartitionID,      
        DocID,            
        StartAddressID,   
        ContentSourceID,  
        TransactionType,  
        Scope,            
        TransactionFlags, 
        HostDepth,        
        EnumerationDepth, 
        SourceDocID,      
        HostID, 
        DeleteReason)           
    SELECT     
        @PartitionID,      
        @DocID,            
        @StartAddressID,   
        @ContentSourceID,  
        @TransactionType,  
        @SCOPE_DEEP,            
        @TransactionFlags, 
        @HostDepth,        
        @EnumerationDepth, 
        @SourceDocID,      
        @HostID,
        @DELETE_CHANGELOG
    RETURN
END
--process deletes; only the change log crawl produces links with TransactionType = GTHR_CA_DELETE 
IF @TransactionType = @GTHR_CA_DELETE
BEGIN
    SET @CreateDeleteTransaction = 1
    UPDATE TVF_MSSCrawlURL_DocID(@DocID)
    SET CrawlID = @CurrentCrawlID 
END
IF @ItemType != @ITEMTYPE_LINK_EXCLUDED AND @TransactionType <> @GTHR_CA_DELETE 
    SET @CreateAddModifyTransaction = 1;        
--ADD or MODIFY: add to queue
IF @CreateAddModifyTransaction = 1
BEGIN
    DECLARE @ParentDocID int
    SET @ParentDocID = @SourceDocID
    DECLARE @ParentHostID int
    SET @ParentHostID = @SourceHostID
    DECLARE @ParentEnumDepth int
    IF @TransactionFlags & @TF_USE_CHANGELOG != 0
    BEGIN
        IF @ItemType = @ITEMTYPE_LINK_CHANGELOG AND @ParentCompactURL IS NOT NULL AND LEN(@ParentCompactURL) > 0
        BEGIN
            DECLARE @PartitionIDTmp int
            SET @PartitionIDTmp = @PartitionID/256
            EXEC proc_MSS_GetDocIDFromCompactURL @ParentCompactHash, @ParentCompactURL, @PartitionIDTmp, 1, @ParentDocID out, @PartitionIDTmp out, @ParentEnumDepth out
            IF @ParentDocID = 0
                RETURN
            SET @EnumerationDepth = @ParentEnumDepth - 1
        END
        -- check to make sure we're not about to introduce a loop in the graph. if we are then use the existing parent DocID.
        -- the only way we know that this might happen is when performing a changelog crawl on a sitecollection where the sitecollection itself had an entry.
        IF @DocID = @ParentDocID
            SELECT @ParentDocID = ParentDocID FROM TVF_MSSCrawlURL_DocID(@DocID)
    END
    IF @DocID IS NULL
    BEGIN
        EXEC @RetVal = dbo.proc_MSS_ProcessNew
            @PartitionID,
            @DocID OUTPUT,
            @StartAddressID, 
            @ContentSourceID,
            @CurrentCrawlID, 
            @ParentDocID, 
            @TransactionFlags, 
            @HostDepth, 
            @EnumerationDepth, 
            @EndPathFlag, 
            @HostID,
            @ParentHostID,
            @AccessURL, @AccessHash,
            @CompactURL, @CompactHash, 
            @DisplayURL, @DisplayHash,
            @AccessHash256,
            @TenantID
        IF @RetVal = 2
            RETURN 2
        SET @Scope = @SCOPE_DEEP
    END
    ELSE
    BEGIN
        --the SA takes ownership of the document
        UPDATE TVF_MSSCrawlURL_DocID(@DocID)
        SET CrawlID = @CurrentCrawlID,
            ParentDocID = @ParentDocID, 
            StartAddressID = @StartAddressID, 
            ContentSourceID = @ContentSourceID, 
            ParentHostID = @ParentHostID,
            HostDepth = @HostDepth,
            EnumerationDepth = @EnumerationDepth,
            CompactURL = @CompactURL,
            CompactHash = @CompactHash
    END
    INSERT INTO MSSCrawlQueue (
        PartitionID,
        CrawlID,
        StartAddressID,
        ContentSourceID,
        DocID,
        TransactionType,
        Scope, 
        TransactionFlags,
        HostDepth,
        EnumerationDepth,
        SourceDocID,
        HostID,
        CachedBlob,
        MiniCrawlID,
        TimeInsertedInLinksTable,
        ChangeTime
        )
    VALUES (  
        @PartitionID,
        @CrawlID,
        @StartAddressID,
        @ContentSourceID,
        @DocID,
        @GTHR_CA_MODIFY,
        @Scope,
        @TransactionFlags,
        @HostDepth,
        @EnumerationDepth,
        @ParentDocID,
        @HostID,
        @CachedBlob,
        @MiniCrawlID,
        @TimeInsertedInLinksTable,
        @ChangeTime
        )
    --If there are Update/Modify transactions for previous crawl with same scope, transaction flags and 
    --not in processing state they can be removed as they will be processed by the current Crawl.
    DELETE _MSSCrawlQueue
    OUTPUT DELETED.PartitionID, DELETED.DocID, DELETED.LastCrawlID, @CurrentCrawlID , @MiniCrawlID, DELETED.TransactionType ,DELETED.TransactionFlags , DELETED.Scope , 3 , GetUTCDate()
        INTO MSSDocMultipleUpdatesLog
    FROM TVF_MSSCrawlQueue_DocID(@DocID) _MSSCrawlQueue
    WHERE LastCrawlID < @CurrentCrawlID AND
        TransactionType = @GTHR_CA_MODIFY AND
        Scope = @Scope AND
        TransactionFlags = @TransactionFlags AND 
        BatchID = 0
END
IF @ItemType = @ITEMTYPE_LINK_EXCLUDED
BEGIN
    --create delete transaction if the document is already in the history and it is owned by this StartAddress.
    --if the document is already in the history owned by another StartAddress then do nothing
    IF @DocID IS NOT NULL 
    BEGIN
        IF @HisStartAddressID = @StartAddressID
        BEGIN
            SET @CreateDeleteTransaction = 1
            UPDATE TVF_MSSCrawlURL_DocID(@DocID) 
            SET ErrorID = @ErrorID, ErrorLevel = @ErrorLevel
        END
    END
    ELSE
    BEGIN
        DECLARE @URLIDDeleted bigint
        SELECT @URLIDDeleted = URLID FROM TVF_MSSCrawlDeletedURL_AccessHash(@AccessHash, @AccessURL, @PartitionID)
        IF @@ROWCOUNT > 0
        BEGIN
            DELETE TVF_MSSCrawlDeletedURL_URLID(@URLIDDeleted)
            DELETE TVF_MSSCrawlURLReport_URLID(@URLIDDeleted)
            WHERE IsDeleted = 1
        END
        --add to deleted table
        INSERT INTO MSSCrawlDeletedURL (
            PartitionID,
            CrawlID,
            DocID,
            AccessURL,
            AccessHash,
            EndPathFlag
            )
        VALUES (
            @PartitionID,
            @CurrentCrawlID,
            @DocID,
            @AccessURL,
            @AccessHash,
            @EndPathFlag
            )
        SET @URLIDDeleted = @@IDENTITY
        INSERT INTO MSSCrawlDeletedURLLog (
            UrlId,
            DeleteReason,
            ExclusionReason,
            DeleteCrawlID,
            DeleteErrorID,
            DeleteErrorLevel,
            PartitionID,
            DocID,
            StartAddressID,
            ContentSourceID,
            HostID,
            CrawlID,
            AccessURL,
            AccessHash,
            ParentDocID
            )
        VALUES (
            @URLIDDeleted,
            @DELETE_EXCLUDED,
            @ExclusionReason,
            @CurrentCrawlID,
            @ErrorID,
            @ErrorLevel,
            @PartitionID,
            -1,
            @StartAddressID,
            @ContentSourceID,
            @HostID,
            @CurrentCrawlID,
            @AccessURL,
            @AccessHash,
            @SourceDocID
            )
        INSERT INTO MSSCrawlURLReport (
            PartitionID, 
            URLID, 
            DisplayURL, 
            DisplayURLTail, 
            IsDeleted, 
            ContentSourceID, 
            HostID, 
            TimeStamp, 
            ErrorID, 
            ErrorLevel, 
            DeleteReason, 
            ExclusionReason,
            IsCommitted,
            TenantID)
        VALUES (
            @PartitionID, 
            @URLIDDeleted, 
            SUBSTRING(@DisplayURL, 1, 450), CASE WHEN Len(@DisplayURL) > 450 THEN Substring(@DisplayURL, 450, Len(@DisplayURL) - 450) ELSE NULL END, 
            1, 
            @ContentSourceID, 
            @HostID, 
            GetUTCDate(), 
            @ErrorID, 
            @ErrorLevel, 
            @DELETE_EXCLUDED, 
            @ExclusionReason,
            1,
            @TenantID)
        IF NOT EXISTS (SELECT HostID FROM MSSCrawlHostsLog WITH(NOLOCK) WHERE CrawlID = @CrawlID AND HostID = @HostID)
        BEGIN
            INSERT INTO MSSCrawlHostsLog (CrawlID, HostID) VALUES (@CrawlID, @HostID)
        END
    END
END
--DELETE Transaction: add to queue
IF @CreateDeleteTransaction = 1
BEGIN
    IF @DocID IS NULL
    BEGIN
        INSERT INTO MSSCrawlLinksLog (PartitionID, DocID, CrawlID, AccessURL, AccessHash, Reason, StartAddressID, SourceDocID, HostID, SourceHostID, HisStartAddressID, HisParentDocID)
        VALUES (@PartitionID, @DocID, @CurrentCrawlID, @CompactURL, @CompactHash, 5, @StartAddressID, @SourceDocID, @HostID, @SourceHostID, @HisStartAddressID, @HisParentDocID)
        RETURN
    END
    DECLARE @DeleteReason int
    IF @ItemType = @ITEMTYPE_LINK_EXCLUDED
        SET @DeleteReason = @DELETE_EXCLUDED
    ELSE
        SET @DeleteReason = @DELETE_CHANGELOG
    INSERT INTO MSSCrawlQueue (
        PartitionID,
        CrawlID,
        StartAddressID, 
        ContentSourceID,
        DocID,                  
        TransactionType,
        Scope, 
        TransactionFlags,
        HostDepth,
        EnumerationDepth,
        SourceDocID,
        HostID,
        DeleteReason,
        ExclusionReason,
        MiniCrawlID,
        ChangeTime)
    VALUES(
        @PartitionID,
        @CrawlID,
        @StartAddressID,
        @ContentSourceID,
        @DocID,
        @GTHR_CA_DELETE,
        @SCOPE_DEEP,   
        @TransactionFlags,
        0, --HostDepth,
        0, --EnumerationDepth,
        0, --SourceDocID,
        @HostID,
        @DeleteReason,
        @ExclusionReason,
        @MiniCrawlID,
        @ChangeTime)
    UPDATE TVF_MSSCrawlURL_DocID(@DocID)
    SET DeletePending = 1, IncludeInIncCrawl = 0, IncludeInMiniCrawl = 0, RefreshNextTime = NULL
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_FlushLinksInternal' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_FlushLinksInternal
GO
CREATE PROCEDURE dbo.proc_MSS_FlushLinksInternal
@CrawlID int,
@BatchSize int,
@LinksProcessed int OUTPUT
AS
SET NOCOUNT ON 
SET @LinksProcessed = 0
DECLARE @PRTH_S_NOT_MODIFIED int SET @PRTH_S_NOT_MODIFIED = 0x41203 DECLARE @GTHR_E_URL_EXCLUDED int SET @GTHR_E_URL_EXCLUDED = 0x80040d07 DECLARE @GTHR_S_NO_INDEX int SET @GTHR_S_NO_INDEX = 0x40D90 DECLARE @WSS_TOKEN_TOO_EARLY int SET @WSS_TOKEN_TOO_EARLY = 0x810200BC DECLARE @PRTH_E_ACCESS_DENIED int SET @PRTH_E_ACCESS_DENIED = 0x80041205 DECLARE @PRTH_E_OBJ_NOT_FOUND int SET @PRTH_E_OBJ_NOT_FOUND = 0x80041201 DECLARE @STS_NO_INDEX int SET @STS_NO_INDEX = 0x0004123A DECLARE @PRTH_E_SHAREPOINT_VERSION_UPGRADE int SET @PRTH_E_SHAREPOINT_VERSION_UPGRADE = 0x8004FD36 DECLARE @DOCPARSING_E_MALFORMED_FILE int SET @DOCPARSING_E_MALFORMED_FILE = 0x8004FE3F
DECLARE @ITEMTYPE_INVALIDLINK tinyint SET @ITEMTYPE_INVALIDLINK = 0 DECLARE @ITEMTYPE_STARTADDRESS tinyint SET @ITEMTYPE_STARTADDRESS = 1 DECLARE @ITEMTYPE_LINK tinyint SET @ITEMTYPE_LINK = 2 DECLARE @ITEMTYPE_LINK_CHANGELOG tinyint SET @ITEMTYPE_LINK_CHANGELOG = 4 DECLARE @ITEMTYPE_LINK_EXCLUDED tinyint SET @ITEMTYPE_LINK_EXCLUDED = 5 DECLARE @ITEMTYPE_LASTLINK tinyint SET @ITEMTYPE_LASTLINK = 7 DECLARE @ITEMTYPE_LINK_DISCOVERED tinyint SET @ITEMTYPE_LINK_DISCOVERED = 8
DECLARE @CRAWLTYPE_FULL int SET @CRAWLTYPE_FULL = 1 DECLARE @CRAWLTYPE_INCREMENTAL int SET @CRAWLTYPE_INCREMENTAL = 2 DECLARE @CRAWLTYPE_DELETE int SET @CRAWLTYPE_DELETE = 6
DECLARE @GTHR_CA_ADD tinyint SET @GTHR_CA_ADD = 0 DECLARE @GTHR_CA_DELETE tinyint SET @GTHR_CA_DELETE = 1 DECLARE @GTHR_CA_MODIFY tinyint SET @GTHR_CA_MODIFY = 2 DECLARE @GTHR_CA_MOVE_RENAME tinyint SET @GTHR_CA_MOVE_RENAME = 3
DECLARE @SCOPE_SHALLOW tinyint SET @SCOPE_SHALLOW = 0X0001 DECLARE @SCOPE_DEEP tinyint SET @SCOPE_DEEP = 0X0002
DECLARE @TF_DIRECTORY int = 0x0004 DECLARE @TF_FOLLOW_DIRECTORIES int = 0x0008 DECLARE @TF_USES_EXTENDED_DIRLINKS int = 0x0200 DECLARE @TF_USE_LAST_MODIFIED int = 0x0040 DECLARE @TF_HOST_HOP int = 0x00010000 DECLARE @TF_UPDATE_SECURITY_ONLY int = 0x2000000 DECLARE @TF_UPDATE_CACHEDSECURITY_ONLY int = 0x0200000 DECLARE @TF_IGNORE_SITE_DELETE int = 0x00000400 DECLARE @TF_IGNORE_HOST_HOP int = 0x0000800 DECLARE @TF_POSTPONE_SECURITY_MINICRAWL int = 0x00004000 DECLARE @TF_USE_CHANGELOG int = 0x0001000 DECLARE @TF_REFRESH_ONLY int = 0x01000000 DECLARE @TF_FORCE_FULL_CRAWL int = 0x10000000 DECLARE @TF_DELETE_FROM_RENAME int = 0x20000000 DECLARE @TF_ONENOTE_PAGE int = 0x40000000
DECLARE @DELETE_ERROR tinyint SET @DELETE_ERROR = 1 DECLARE @DELETE_CRAWL tinyint SET @DELETE_CRAWL = 2 DECLARE @DELETE_UNVISITED_FULL tinyint SET @DELETE_UNVISITED_FULL = 3 DECLARE @DELETE_UNVISITED_INC tinyint SET @DELETE_UNVISITED_INC = 4 DECLARE @DELETE_UNVISITED_LOG tinyint SET @DELETE_UNVISITED_LOG = 5 DECLARE @DELETE_RECURSIVE tinyint SET @DELETE_RECURSIVE = 6 DECLARE @DELETE_EXCLUDED tinyint SET @DELETE_EXCLUDED = 7 DECLARE @DELETE_CHANGELOG tinyint SET @DELETE_CHANGELOG = 8 DECLARE @DELETE_EXPIRED tinyint SET @DELETE_EXPIRED = 9
DECLARE @MINI_HIGH_PRIORITY_CRAWL_ID int SET @MINI_HIGH_PRIORITY_CRAWL_ID = 1 DECLARE @MINI_LOW_PRIORITY_CRAWL_ID int SET @MINI_LOW_PRIORITY_CRAWL_ID = 2
CREATE TABLE #LinksTBD (
    [LinkID] [bigint] NOT NULL,
    [PartitionID] [int] NOT NULL,
    [DocID] [int] NOT NULL,
    [SourceDocID] [int] NOT NULL,
    [StartAddressID] [int] NOT NULL,
    [ContentSourceID] [int] NOT NULL,
    [HostID] [int] NOT NULL,
    [CrawlID] [int] NOT NULL,
    [CrawlType] [tinyint] NOT NULL,
    [AccessURL] [nvarchar](4000) COLLATE Latin1_General_CS_AS_KS_WS, 
    [AccessHash] [int] NOT NULL,
    [CompactURL] [nvarchar](80) NULL,
    [CompactHash] [int] NULL,
    [ParentCompactURL] [nvarchar](80) NULL,
    [ParentCompactHash] [int] NULL,
    [DisplayURL] [nvarchar](4000) NOT NULL,
    [DisplayHash] [int] NOT NULL,
    [TransactionType] [tinyint] NOT NULL,
    [Scope] [tinyint] NOT NULL,
    [ItemType] [tinyint] NOT NULL,
    [TransactionFlags] [int] NOT NULL,
    [HostDepth] [int] NOT NULL,
    [EnumerationDepth] [int] NOT NULL,
    [SeqID] [bigint] NOT NULL,
    [EndPathFlag] [tinyint] NOT NULL,
    [PropMD5] [int] NOT NULL,
    [LastModifiedTime] [bigint] NOT NULL,
    [ProtocolSwitch] [bit] NOT NULL,
    [SourceHostID] [int] NOT NULL,
    [SourceIsStartAddress] [bit] NOT NULL,
    [SourceHostHop] [bit] NOT NULL,
    [ErrorID] [int] NOT NULL,
    [ErrorLevel] [tinyint] NOT NULL,
    [MarkDelete] [bit] NOT NULL,
    [CachedBlob] [varbinary](max) NULL,
    [ExclusionReason] [tinyint] NOT NULL,
    [AccessHash256] [varbinary](32) NULL,
    [MiniCrawlID] [int] NOT NULL,
    [TimeInsertedInLinksTable] [datetime] NULL,
    [TenantID] [uniqueidentifier] NOT NULL,
    [ChangeTime] [bigint] NULL,
    [HisCrawlID] [int] NOT NULL, 
    [HisStartAddressID] [int] NOT NULL,
    [HisChangeLogCookieType] [tinyint] NOT NULL,
    [IsProcessedFast] [tinyint] NOT NULL,
    [CurrentCrawlID] AS ( CASE WHEN CrawlID > MiniCrawlID THEN CrawlID ELSE MiniCrawlID END))
DECLARE @RowCount int
INSERT INTO #LinksTBD
SELECT TOP (@BatchSize) *, 0, 0, 0, 0
FROM TVF_MSSCrawlLinks_CrawlID(@CrawlID)
WHERE DateDiff(ss, TimeInsertedInLinksTable, GetUTCDate()) > 2
SET @LinksProcessed = @@ROWCOUNT        
CREATE CLUSTERED INDEX #IX_LinksTBD on #LinksTBD (LinkID)
DECLARE @FAST_PROCESSED_TYPE_IGNORE_OLD_UPDATES             int = 1
DECLARE @FAST_PROCESSED_TYPE_IGNORE_CONTENTDBS              int = 2
DECLARE @FAST_PROCESSED_TYPE_POSTPONE_MINICRAWL_SECURITY    int = 3
DECLARE @FAST_PROCESSED_TYPE_FULL_CRAWL_LINK                int = 4
DECLARE @FAST_PROCESSED_TYPE_NEW_NONCHANGELOG_LINK          int = 5
IF @LinksProcessed != 0
BEGIN
    --existing URLs (only add/modify transactions): update DocID in the temp table
    UPDATE #LinksTBD
    SET DocID = _MSSCrawlURL.DocID, 
        HisCrawlID = _MSSCrawlURL.CrawlID, 
        HisStartAddressID = _MSSCrawlURL.StartAddressID,
        HisChangeLogCookieType = _MSSCrawlURL.ChangeLogCookieType
    FROM #LinksTBD
    CROSS APPLY TVF_MSSCrawlURL_AccessHash(#LinksTBD.AccessHash, #LinksTBD.AccessURL, #LinksTBD.PartitionID) AS _MSSCrawlURL
    WHERE ItemType IN (@ITEMTYPE_STARTADDRESS, @ITEMTYPE_LINK, @ITEMTYPE_LINK_CHANGELOG, @ITEMTYPE_LINK_EXCLUDED) 
        AND (TransactionType = @GTHR_CA_ADD OR TransactionType = @GTHR_CA_MODIFY) 
    OPTION(FORCE ORDER)
    --existing URL already visited can be ignored right here
    UPDATE #LinksTBD 
    SET IsProcessedFast = @FAST_PROCESSED_TYPE_IGNORE_OLD_UPDATES
    WHERE ItemType = @ITEMTYPE_LINK 
        AND DocID != -1 
        AND HisCrawlID >= CurrentCrawlID 
        AND NOT (CrawlType = @CRAWLTYPE_INCREMENTAL AND TransactionFlags & @TF_USE_CHANGELOG != 0)
    --ignore URLs with changelogcookies in the incremental crawl. 
    --these are already in the crawl queue, or must be ignored, if cont. crawl is enabled
    UPDATE #LinksTBD 
    SET IsProcessedFast = @FAST_PROCESSED_TYPE_IGNORE_CONTENTDBS
    WHERE ItemType = @ITEMTYPE_LINK 
        AND DocID != -1 
        AND CrawlType = @CRAWLTYPE_INCREMENTAL 
        AND HisChangeLogCookieType != 0
    --insert missing hosts
    INSERT INTO MSSCrawlHostList (HostID)
    SELECT DISTINCT HostID FROM #LinksTBD
    WHERE IsProcessedFast = 0 
        AND ItemType != @ITEMTYPE_LASTLINK
        AND HostID NOT IN (SELECT HostID FROM MSSCrawlHostList) 
    UPDATE #LinksTBD 
    SET IsProcessedFast = @FAST_PROCESSED_TYPE_POSTPONE_MINICRAWL_SECURITY
    WHERE ItemType = @ITEMTYPE_LINK_CHANGELOG
        AND DocID != -1 
        AND (TransactionFlags & @TF_UPDATE_SECURITY_ONLY != 0)
        AND (TransactionFlags & @TF_POSTPONE_SECURITY_MINICRAWL != 0)
    INSERT INTO MSSCrawlPostponedQueue (
            PartitionID,      
            DocID,            
            StartAddressID,   
            ContentSourceID,  
            TransactionType,  
            Scope,            
            TransactionFlags, 
            HostDepth,        
            EnumerationDepth, 
            SourceDocID,      
            HostID)           
        SELECT     
            PartitionID,      
            DocID,            
            StartAddressID,   
            ContentSourceID,  
            TransactionType,  
            Scope,            
            TransactionFlags & ~@TF_POSTPONE_SECURITY_MINICRAWL ,
            HostDepth,        
            EnumerationDepth, 
            SourceDocID,      
            HostID
        FROM #LinksTBD
        WHERE IsProcessedFast = @FAST_PROCESSED_TYPE_POSTPONE_MINICRAWL_SECURITY
    CREATE TABLE #ProcessOneByOne (LinkID bigint)
    --check for duplicate links. duplicates are not fast-processed
    INSERT INTO #ProcessOneByOne (LinkID)
    SELECT A.LinkID
    FROM #LinksTBD A, #LinksTBD B
    WHERE 
        A.AccessHash = B.AccessHash
        AND A.PartitionID = B.PartitionID
        AND A.AccessURL = B.AccessURL
        AND A.LinkID <> B.LinkID
        AND A.IsProcessedFast = 0
        AND B.IsProcessedFast = 0
        AND A.ItemType IN (@ITEMTYPE_LINK, @ITEMTYPE_STARTADDRESS)
        AND B.ItemType IN (@ITEMTYPE_LINK, @ITEMTYPE_STARTADDRESS)
    --check for potential crawl overlap links. these links are not fast-processed
    INSERT INTO #ProcessOneByOne (LinkID)
    SELECT LinkID
    FROM #LinksTBD
    WHERE HisStartAddressID != 0 AND StartAddressID != HisStartAddressID
        AND LinkID NOT IN (SELECT LinkID FROM #ProcessOneByOne)
    --existing URL, no error, full crawl - insert into crawl queue, update history 
    UPDATE #LinksTBD 
    SET IsProcessedFast = @FAST_PROCESSED_TYPE_FULL_CRAWL_LINK
    WHERE ItemType = @ITEMTYPE_LINK
        AND IsProcessedFast = 0 
        AND LinkID NOT IN (SELECT LinkID FROM #ProcessOneByOne)
        AND DocID != -1 
        AND CrawlType = @CRAWLTYPE_FULL
    IF @@ROWCOUNT != 0 
    BEGIN
        INSERT INTO MSSCrawlQueue (
            PartitionID, 
            CrawlID, 
            StartAddressID, 
            ContentSourceID, 
            DocID, 
            TransactionType, 
            Scope, 
            TransactionFlags, 
            HostDepth, 
            EnumerationDepth, 
            SourceDocID, 
            HostID,
            CachedBlob,
            MiniCrawlID,
            TimeInsertedInLinksTable)
        SELECT 
            PartitionID, 
            @CrawlID, 
            StartAddressID, 
            ContentSourceID, 
            DocID, 
            @GTHR_CA_MODIFY, 
            Scope, 
            TransactionFlags, 
            HostDepth, 
            EnumerationDepth, 
            SourceDocID, 
            HostID,
            CachedBlob,
            MiniCrawlID,
            TimeInsertedInLinksTable
        FROM #LinksTBD
        WHERE IsProcessedFast = @FAST_PROCESSED_TYPE_FULL_CRAWL_LINK
        UPDATE _MSSCrawlURL 
        SET CrawlID = #LinksTBD.CurrentCrawlID, ParentDocID = #LinksTBD.SourceDocID,
        CompactURL = #LinksTBD.CompactURL, CompactHash = #LinksTBD.CompactHash
        FROM #LinksTBD
        CROSS APPLY TVF_MSSCrawlURL_DocID(#LinksTBD.DocID) AS _MSSCrawlURL
        WHERE IsProcessedFast = @FAST_PROCESSED_TYPE_FULL_CRAWL_LINK
        OPTION(FORCE ORDER)
    END
    --new URLs, but not coming from the URL with a cookie in the change log crawls (because for these ParentDocID is not always equals SourceDocID)
    IF NOT EXISTS (SELECT TOP 1 1 FROM MSSDocIDsAvailable WITH (NOLOCK))
    BEGIN
        UPDATE #LinksTBD 
        SET IsProcessedFast = @FAST_PROCESSED_TYPE_NEW_NONCHANGELOG_LINK
        WHERE ItemType = @ITEMTYPE_LINK
            AND IsProcessedFast = 0 
            AND LinkID NOT IN (SELECT LinkID FROM #ProcessOneByOne)
            AND (TransactionType = @GTHR_CA_ADD OR TransactionType = @GTHR_CA_MODIFY) 
            AND HisCrawlID = 0
        SET @RowCount = @@ROWCOUNT
        IF @RowCount != 0
        BEGIN
            DECLARE @NextDocID int, @MaxDocID int, @NextDocID2 int
            SELECT @NextDocID = NextDocID, @MaxDocID = MaxDocID, @NextDocID2 = NextDocID2 FROM MSSNextDocID
            IF @NextDocID + @RowCount > @MaxDocID + 1
            BEGIN
                --cannot do fast processing because there are not enough DocIDs in sequence
                IF @NextDocID2 = 0
                BEGIN
                    --need more doc IDs, return
                    RETURN 2
                END
                ELSE
                BEGIN
                    --more DocIDs are available but not in sequence
                    --set IsProcessedFast back to 0 where IsProcessedFast = 3 so the documents are processed one by one
                    UPDATE #LinksTBD
                    SET IsProcessedFast = 0
                    WHERE IsProcessedFast = @FAST_PROCESSED_TYPE_NEW_NONCHANGELOG_LINK
                END
            END
            ELSE
            BEGIN
                CREATE TABLE #NewURLs (LinkID bigint NOT NULL,
                                       DocID int NOT NULL IDENTITY (0, 1))
                INSERT INTO #NewURLs(LinkID)
                    SELECT LinkID 
                    FROM #LinksTBD 
                    WHERE IsProcessedFast = @FAST_PROCESSED_TYPE_NEW_NONCHANGELOG_LINK
                UPDATE MSSNextDocID SET NextDocID = NextDocID + @@ROWCOUNT
                UPDATE #LinksTBD 
                SET DocID = New.DocID + @NextDocID
                FROM #LinksTBD Tmp, #NewURLs New
                WHERE Tmp.LinkID = New.LinkID
                --new URLs: insert into history
                INSERT INTO MSSCrawlURL (
                    PartitionID, 
                    StartAddressID, 
                    ContentSourceID, 
                    DocID, 
                    CrawlID, 
                    FirstCrawlID, 
                    AccessURL, AccessHash, 
                    CompactURL, CompactHash,
                    TransactionFlags, 
                    HostDepth, 
                    EnumerationDepth, 
                    ParentDocID, 
                    EndPathFlag, 
                    CrawlScope, 
                    HostID, 
                    ParentHostID, 
                    AccessHash256,
                    TenantID)
                SELECT 
                    PartitionID, 
                    StartAddressID, 
                    ContentSourceID, 
                    DocID, 
                    CurrentCrawlID,
                    CurrentCrawlID,
                    AccessURL, AccessHash, 
                    CompactURL, CompactHash, 
                    TransactionFlags, 
                    HostDepth, 
                    EnumerationDepth, 
                    SourceDocID, 
                    EndPathFlag, 
                    @SCOPE_DEEP, 
                    HostID, 
                    SourceHostID, 
                    AccessHash256,
                    TenantID
                FROM #LinksTBD
                WHERE IsProcessedFast = @FAST_PROCESSED_TYPE_NEW_NONCHANGELOG_LINK 
                INSERT INTO MSSCrawlURLReport (
                    PartitionID, 
                    URLID, 
                    DisplayURL, 
                    DisplayURLTail, 
                    IsDeleted, 
                    ContentSourceID, 
                    HostID, 
                    TimeStamp,
                    TenantID)
                SELECT 
                    PartitionID, 
                    DocID, 
                    SUBSTRING(DisplayURL, 1, 450),
                    CASE WHEN Len(DisplayURL) > 450 THEN Substring(DisplayURL, 450, Len(DisplayURL) - 450) ELSE NULL END, 
                    0, 
                    ContentSourceID, 
                    HostID, 
                    GetUTCDate(),
                    TenantID
                FROM #LinksTBD 
                WHERE IsProcessedFast = @FAST_PROCESSED_TYPE_NEW_NONCHANGELOG_LINK
                --new URLs: insert into Queue
                INSERT INTO MSSCrawlQueue (
                    PartitionID, 
                    CrawlID, 
                    StartAddressID, 
                    ContentSourceID, 
                    DocID, 
                    TransactionType, 
                    Scope, 
                    TransactionFlags, 
                    HostDepth, 
                    EnumerationDepth, 
                    SourceDocID, 
                    HostID,
                    CachedBlob,
                    MiniCrawlID,
                    TimeInsertedInLinksTable)
                SELECT 
                    PartitionID, 
                    @CrawlID, 
                    StartAddressID, 
                    ContentSourceID, 
                    DocID, 
                    @GTHR_CA_MODIFY, 
                    @SCOPE_DEEP, 
                    TransactionFlags, 
                    HostDepth, 
                    EnumerationDepth, 
                    SourceDocID, 
                    HostID,
                    CachedBlob,
                    MiniCrawlID,
                    TimeInsertedInLinksTable
                FROM #LinksTBD
                WHERE IsProcessedFast = @FAST_PROCESSED_TYPE_NEW_NONCHANGELOG_LINK 
            END
        END
    END            
    --start the slow process links for links not processed so far
	DECLARE @LinkID bigint, 
            @PartitionID int, 
            @CrawlType tinyint, 
            @SourceDocID int, 
            @DocID int, 
            @StartAddressID int, @ContentSourceID int, 
            @AccessURL nvarchar(4000), @AccessHash int, 
            @CompactURL nvarchar(80), @CompactHash int, 
            @ParentCompactURL nvarchar(80), @ParentCompactHash int, 
            @DisplayURL nvarchar(4000), @DisplayHash int, 
            @TransactionType tinyint, 
            @Scope tinyint, 
            @ItemType tinyint, 
            @TransactionFlags int, 
            @HostDepth int, @EnumerationDepth int, 
            @SeqID bigint, 
            @EndPathFlag int, 
            @PropMD5 int, 
            @LastModifiedTime bigint, 
            @ProtocolSwitch bit, 
            @HostID int, 
            @SourceHostID int, 
            @SourceIsStartAddress bit, 
            @SourceHostHop bit, 
            @ErrorID int, @ErrorLevel tinyint, @MarkDelete bit, 
            @CachedBlob varbinary(8000), 
            @ExclusionReason int, 
            @AccessHash256 varbinary(32),
            @MiniCrawlID int,
            @TimeInsertedInLinksTable datetime,
            @CurrentCrawlID int,
            @TenantID uniqueidentifier,
            @ChangeTime bigint
    DECLARE Links CURSOR FAST_FORWARD FOR
    SELECT LinkID, 
        PartitionID, 
        CrawlID, 
        CrawlType, 
        SourceDocID, 
        DocID, 
        StartAddressID, ContentSourceID, 
        AccessURL, AccessHash, 
        CompactURL, CompactHash, 
        ParentCompactURL, ParentCompactHash, 
        DisplayURL, DisplayHash, 
        TransactionType, 
        Scope, 
        ItemType, 
        TransactionFlags, 
        HostDepth, EnumerationDepth, 
        SeqID, 
        EndPathFlag, 
        PropMD5, 
        LastModifiedTime, 
        ProtocolSwitch, 
        HostID, 
        SourceHostID, 
        SourceIsStartAddress, 
        SourceHostHop, 
        ErrorID, ErrorLevel, MarkDelete, 
        CachedBlob, 
        ExclusionReason, 
        AccessHash256,
        MiniCrawlID,
        TimeInsertedInLinksTable,
        TenantID,
        ChangeTime
    FROM #LinksTBD
    WHERE ItemType IN (@ITEMTYPE_LINK, @ITEMTYPE_STARTADDRESS, @ITEMTYPE_LINK_CHANGELOG, @ITEMTYPE_LINK_EXCLUDED) 
        AND IsProcessedFast = 0 
    OPEN Links
    FETCH NEXT FROM Links INTO 
        @LinkID, 
        @PartitionID, 
        @CrawlID, 
        @CrawlType, 
        @SourceDocID, 
        @DocID, 
        @StartAddressID, @ContentSourceID, 
        @AccessURL, @AccessHash, 
        @CompactURL, @CompactHash, 
        @ParentCompactURL, @ParentCompactHash, 
        @DisplayURL, @DisplayHash, 
        @TransactionType, 
        @Scope, 
        @ItemType, 
        @TransactionFlags, 
        @HostDepth, @EnumerationDepth, 
        @SeqID, 
        @EndPathFlag, 
        @PropMD5, 
        @LastModifiedTime, 
        @ProtocolSwitch, 
        @HostID, 
        @SourceHostID, 
        @SourceIsStartAddress, 
        @SourceHostHop, 
        @ErrorID, @ErrorLevel, @MarkDelete, 
        @CachedBlob, 
        @ExclusionReason, 
        @AccessHash256,
        @MiniCrawlID,
        @TimeInsertedInLinksTable,
        @TenantID,
        @ChangeTime
    WHILE @@FETCH_STATUS = 0
    BEGIN
        DECLARE @DocIDIn int
        SET @DocIDIn = @DocID
        DECLARE @RetVal int
        EXEC @RetVal = dbo.proc_MSS_ProcessLink
            @PartitionID,
            @DocID OUTPUT,
            @StartAddressID, @ContentSourceID,
            @CrawlID, 
            @CrawlType,
            @SourceDocID, 
            @ItemType, 
            @TransactionType, 
            @Scope, 
            @TransactionFlags, 
            @AccessURL, @AccessHash, 
            @CompactURL, @CompactHash,
            @ParentCompactURL, @ParentCompactHash,
            @DisplayURL, @DisplayHash,
            @LastModifiedTime,
            @EndPathFlag, 
            @PropMD5,
            @HostDepth, 
            @EnumerationDepth, 
            @SeqID,
            @ProtocolSwitch,
            @HostID,
            @SourceHostID,
            @SourceIsStartAddress,
            @SourceHostHop,
            @ErrorID, @ErrorLevel, @MarkDelete,
            @CachedBlob,
            @ExclusionReason,
            @AccessHash256,
            @MiniCrawlID,
            @TimeInsertedInLinksTable,
            @TenantID,
            @ChangeTime
        IF @RetVal = 2
        BEGIN
            CLOSE Links
            DEALLOCATE Links
            RETURN 2
        END
        IF @DocID != @DocIDIn
            UPDATE #LinksTBD
            SET DocID = @DocID 
            WHERE LinkID = @LinkID
        FETCH NEXT FROM Links INTO 
        @LinkID, 
        @PartitionID, 
        @CrawlID, 
        @CrawlType, 
        @SourceDocID, 
        @DocID, 
        @StartAddressID, @ContentSourceID, 
        @AccessURL, @AccessHash, 
        @CompactURL, @CompactHash, 
        @ParentCompactURL, @ParentCompactHash, 
        @DisplayURL, @DisplayHash, 
        @TransactionType, 
        @Scope, 
        @ItemType, 
        @TransactionFlags, 
        @HostDepth, @EnumerationDepth, 
        @SeqID, 
        @EndPathFlag, 
        @PropMD5, 
        @LastModifiedTime, 
        @ProtocolSwitch, 
        @HostID, 
        @SourceHostID, 
        @SourceIsStartAddress, 
        @SourceHostHop, 
        @ErrorID, @ErrorLevel, @MarkDelete, 
        @CachedBlob, 
        @ExclusionReason, 
        @AccessHash256,
        @MiniCrawlID,
        @TimeInsertedInLinksTable,
        @TenantID,
        @ChangeTime
    END
    CLOSE Links
    DEALLOCATE Links
    --Set the crawlID to 2 when the crawl ID is 1.
    DECLARE @DeleteOrSecurityCrawlID int
    SET @DeleteOrSecurityCrawlID = @CrawlID
    IF @DeleteOrSecurityCrawlID = @MINI_HIGH_PRIORITY_CRAWL_ID
        SET @DeleteOrSecurityCrawlID = @MINI_LOW_PRIORITY_CRAWL_ID
    --mark items in smart folders as visited
    UPDATE _MSSCrawlURL
    SET ParentSeqID = SeqID
    FROM #LinksTBD
    CROSS APPLY TVF_MSSCrawlURL_DocID(#LinksTBD.DocID) AS _MSSCrawlURL
    WHERE ItemType = @ITEMTYPE_LINK
		AND #LinksTBD.TransactionFlags & @TF_USES_EXTENDED_DIRLINKS <> 0 
		AND ParentSeqID < SeqID
    OPTION(FORCE ORDER)
    --delete unvisited items
    CREATE TABLE #ParentDocIDsForUnvisited (DocID int, PartitionID int, SeqID bigint, CrawlType tinyint, MiniCrawlID int)
    INSERT INTO #ParentDocIDsForUnvisited (DocID, PartitionID, SeqID, CrawlType, MiniCrawlID)
    SELECT SourceDocID, PartitionID, SeqID, CrawlType, MiniCrawlID
    FROM #LinksTBD
    WHERE ItemType = @ITEMTYPE_LASTLINK
        AND SeqID != 0
    --TODO: Seems like we are checking the ParentSeqID before deleting the items. Later crawls would have greater parent SeqID and hence 
    -- items that are recrawled in mini crawls should not be deleted. Confirm this with Mircea.
    CREATE TABLE #DocsToDeleteAsUnvisited (DocID int)
    CREATE CLUSTERED INDEX #IX_DocsToDeleteAsUnvisited ON #DocsToDeleteAsUnvisited (DocID)
    INSERT INTO MSSCrawlQueue (
        PartitionID,
        CrawlID,
        StartAddressID,
        DocID,
        TransactionType,
        Scope, 
        TransactionFlags,
        HostDepth,
        EnumerationDepth,
        SourceDocID,
        ContentSourceID,
        HostID,
        DeleteReason,
        MiniCrawlID)
    OUTPUT inserted.DocID INTO #DocsToDeleteAsUnvisited
    SELECT _MSSCrawlURL.PartitionID,
        @DeleteOrSecurityCrawlID,
        _MSSCrawlURL.StartAddressID, 
        _MSSCrawlURL.DocID,
        @GTHR_CA_DELETE,
        @SCOPE_DEEP,
        0,  
        _MSSCrawlURL.HostDepth,
        _MSSCrawlURL.EnumerationDepth, 
        _MSSCrawlURL.ParentDocID,
        _MSSCrawlURL.ContentSourceID,
        _MSSCrawlURL.HostID,
        CASE WHEN #ParentDocIDsForUnvisited.CrawlType = @CRAWLTYPE_FULL THEN @DELETE_UNVISITED_FULL ELSE @DELETE_UNVISITED_INC END,
        MiniCrawlID
    FROM #ParentDocIDsForUnvisited
    CROSS APPLY TVF_MSSCrawlURL_ParentDocID(#ParentDocIDsForUnvisited.DocID) AS _MSSCrawlURL
    WHERE _MSSCrawlURL.PartitionID = #ParentDocIDsForUnvisited.PartitionID
        AND _MSSCrawlURL.ParentSeqID < #ParentDocIDsForUnvisited.SeqID
        AND _MSSCrawlURL.DeletePending = 0
        AND _MSSCrawlURL.TransactionFlags & @TF_USES_EXTENDED_DIRLINKS <> 0
    OPTION(FORCE ORDER)
    UPDATE _MSSCrawlURL 
    SET DeletePending = 1, IncludeInIncCrawl = 0, IncludeInMiniCrawl = 0, RefreshNextTime = NULL
    FROM #DocsToDeleteAsUnvisited
    CROSS APPLY TVF_MSSCrawlURL_DocID(#DocsToDeleteAsUnvisited.DocID) AS _MSSCrawlURL
    OPTION(FORCE ORDER)
    --security only
    CREATE TABLE #DocsToUpdateSecurity (DocID int)
    CREATE CLUSTERED INDEX #IX_DocsToUpdateSecurity ON #DocsToUpdateSecurity (DocID)
    DECLARE SecUpdates CURSOR FAST_FORWARD FOR
    SELECT SourceDocID, TransactionFlags, PartitionID, CurrentCrawlID, MiniCrawlID 
    FROM #LinksTBD
    WHERE ItemType = @ITEMTYPE_LASTLINK
        --no need for checking TF_DIRECTORY; if not a directory there is no last link
        --AND TransactionFlags & @TF_DIRECTORY <> 0
        AND TransactionFlags & @TF_UPDATE_SECURITY_ONLY <> 0
    OPEN SecUpdates
    FETCH NEXT FROM SecUpdates INTO @DocID, @TransactionFlags, @PartitionID, @CurrentCrawlID, @MiniCrawlID 
    WHILE @@FETCH_STATUS = 0
    BEGIN
        --postpone the change if the document was never committed; the full/incremental crawl will process process it out of order anyway
        INSERT INTO MSSCrawlPostponedQueue (
            PartitionID,      
            DocID,            
            StartAddressID,   
            ContentSourceID,  
            TransactionType,  
            Scope,            
            TransactionFlags, 
            HostDepth,        
            EnumerationDepth, 
            SourceDocID,      
            HostID)           
        SELECT     
            PartitionID,      
            DocID,            
            StartAddressID,   
            ContentSourceID,  
            @GTHR_CA_MODIFY,  
            @SCOPE_DEEP,            
            @TransactionFlags, 
            HostDepth,        
            EnumerationDepth, 
            ParentDocID,      
            HostID
        FROM TVF_MSSCrawlURL_ParentDocID(@DocID)
        WHERE PartitionID = @PartitionID AND
            CommitCrawlID = 0 AND
            TransactionFlags & @TF_USE_CHANGELOG != 0 AND
            DeletePending = 0 AND
            TransactionFlags & @TF_USES_EXTENDED_DIRLINKS <> 0 
        DECLARE @IsCachedSecurityCrawl bit
        SET @IsCachedSecurityCrawl = 0
        IF @TransactionFlags & @TF_UPDATE_CACHEDSECURITY_ONLY  <> 0
        BEGIN
            SET @IsCachedSecurityCrawl = 1
        END
        DECLARE @TransactionFlagMask int
        SET @TransactionFlagMask = CASE @IsCachedSecurityCrawl 
            WHEN 1 THEN @TF_UPDATE_SECURITY_ONLY | @TF_UPDATE_CACHEDSECURITY_ONLY
            ELSE @TF_UPDATE_SECURITY_ONLY
        END
        TRUNCATE TABLE #DocsToUpdateSecurity
        INSERT INTO MSSCrawlQueue (
            PartitionID,
            CrawlID,
            StartAddressID, 
            DocID,                  
            TransactionType,
            Scope, 
            TransactionFlags,
            HostDepth,
            EnumerationDepth,
            SourceDocID,
            ContentSourceID,
            HostID,
            MiniCrawlID)
        OUTPUT inserted.DocID INTO #DocsToUpdateSecurity
        SELECT
            PartitionID,
            @DeleteOrSecurityCrawlID,
            StartAddressID,
            DocID,
            @GTHR_CA_MODIFY,
            @SCOPE_DEEP,   
            TransactionFlags | @TransactionFlagMask, 
            HostDepth,
            EnumerationDepth,
            ParentDocID,
            ContentSourceID,
            HostID,
            @MiniCrawlID
        FROM TVF_MSSCrawlURL_ParentDocID(@DocID)
        WHERE PartitionID = @PartitionID AND
            CommitCrawlID > 0 AND
            TransactionFlags & @TF_USE_CHANGELOG != 0 AND
            DeletePending = 0 AND
            (
                SecurityUpdateCrawlID < @CurrentCrawlID OR 
                (SecurityUpdateCrawlID = @CurrentCrawlID AND @IsCachedSecurityCrawl = 0 AND IsCachedSecurityCrawl = 1) 
            )   AND 
            (
                (TransactionFlags & @TF_USES_EXTENDED_DIRLINKS <> 0 AND TransactionFlags & @TF_DIRECTORY = 0 AND CrawlID < @CurrentCrawlID ) OR
                (TransactionFlags & @TF_USES_EXTENDED_DIRLINKS <> 0 AND TransactionFlags & @TF_DIRECTORY <> 0)
            )
        IF @@ROWCOUNT > 0
        BEGIN
            UPDATE _MSSCrawlURL 
            SET SecurityUpdateCrawlID = @CurrentCrawlID, 
                IsCachedSecurityCrawl = @IsCachedSecurityCrawl,
                SecurityID = CASE @IsCachedSecurityCrawl WHEN 1 THEN SecurityID ELSE NULL END
            FROM #DocsToUpdateSecurity
            CROSS APPLY TVF_MSSCrawlURL_DocID(#DocsToUpdateSecurity.DocID) AS _MSSCrawlURL
            OPTION(FORCE ORDER)
            --If there are security only transactions for previous crawl and not in processing state they can be removed
            --as they will be processed by the current Crawl
            DELETE _MSSCrawlQueue
            OUTPUT DELETED.PartitionID, DELETED.DocID, DELETED.LastCrawlID, @CurrentCrawlID , @MiniCrawlID, DELETED.TransactionType , DELETED.TransactionFlags , DELETED.Scope , 4 , GetUTCDate()
                INTO MSSDocMultipleUpdatesLog
            FROM #DocsToUpdateSecurity
            CROSS APPLY TVF_MSSCrawlQueue_DocID(#DocsToUpdateSecurity.DocID) _MSSCrawlQueue
            WHERE TransactionType = @GTHR_CA_MODIFY AND
                -- TransactionFlag Mask is a bit mask with two fields SecurityOnly or CachedSecurityOnly Change.
                -- SecurityOnly Crawl removes both CachedSecurityOnly and SecurityOnly from older crawls.  CachedSecurityOnly removes only the CachedSecurityOnly from older crawls.
                TransactionFlags & @TransactionFlagMask = @TransactionFlagMask AND 
                ( LastCrawlID < @CurrentCrawlID OR 
                    --If a document is already queued for CachedSecurityOnly in the current crawl and the current change is SecurityOnly remove that CachedSecurityOnly.
                    (LastCrawlID = @CurrentCrawlID AND @IsCachedSecurityCrawl = 0 AND TransactionFlags & @TF_UPDATE_CACHEDSECURITY_ONLY = @TF_UPDATE_CACHEDSECURITY_ONLY) 
                ) AND
                BatchID = 0
        END
        FETCH NEXT FROM SecUpdates INTO @DocID, @TransactionFlags, @PartitionID, @CurrentCrawlID, @MiniCrawlID 
    END
    CLOSE SecUpdates
    DEALLOCATE SecUpdates
    CREATE TABLE #ParentDocIDsForDelete (DocID int, PartitionID int, MiniCrawlID int, TransactionFlags int)
    INSERT INTO #ParentDocIDsForDelete (DocID, PartitionID, MiniCrawlID, TransactionFlags)
    SELECT SourceDocID, PartitionID, MiniCrawlID, TransactionFlags
    FROM #LinksTBD
    WHERE ItemType = @ITEMTYPE_LASTLINK
        AND TransactionType = @GTHR_CA_DELETE
        AND Scope = @SCOPE_DEEP
        --Delete Transaction should autmoatically have CrawlID set to 2 for MiniContentCrawls.
    CREATE TABLE #DocsToDelete (DocID int)
    CREATE CLUSTERED INDEX #IX_DocsToDelete ON #DocsToDelete (DocID)
    INSERT INTO MSSCrawlQueue (
        PartitionID,
        CrawlID,
        StartAddressID, 
        DocID,                  
        TransactionType,
        Scope, 
        TransactionFlags,
        HostDepth,
        EnumerationDepth,
        SourceDocID,
        ContentSourceID,
        HostID,
        DeleteReason,
        MiniCrawlID)
    OUTPUT inserted.DocID INTO #DocsToDelete
    SELECT _MSSCrawlURL.PartitionID,
        @CrawlID,
        _MSSCrawlURL.StartAddressID,
        _MSSCrawlURL.DocID,
        @GTHR_CA_DELETE,
        @SCOPE_DEEP,   
        _MSSCrawlURL.TransactionFlags | ParentDoc.TransactionFlags & @TF_IGNORE_SITE_DELETE,
        _MSSCrawlURL.HostDepth,
        _MSSCrawlURL.EnumerationDepth,
        _MSSCrawlURL.ParentDocID,
        _MSSCrawlURL.ContentSourceID,
        _MSSCrawlURL.HostID,
        @DELETE_RECURSIVE,
        ParentDoc.MiniCrawlID
    FROM #ParentDocIDsForDelete ParentDoc
    CROSS APPLY TVF_MSSCrawlURL_ParentDocID(ParentDoc.DocID) AS _MSSCrawlURL
    WHERE _MSSCrawlURL.PartitionID = ParentDoc.PartitionID
        AND _MSSCrawlURL.TransactionFlags & @TF_USES_EXTENDED_DIRLINKS <> 0
        AND DeletePending = 0
    OPTION(FORCE ORDER)
    -- Multiple Deletes are not possible for same document. So no cleanup of crawl queue for previous crawl is requried for deletes.
    UPDATE _MSSCrawlURL 
    SET DeletePending = 1, IncludeInIncCrawl = 0, IncludeInMiniCrawl = 0, RefreshNextTime = NULL
    FROM #DocsToDelete
    CROSS APPLY TVF_MSSCrawlURL_DocID(#DocsToDelete.DocID) AS _MSSCrawlURL
    OPTION(FORCE ORDER)
    --delete from links table documents with parents deleted
    DELETE _MSSCrawlLinks
    FROM #ParentDocIDsForDelete ParentDoc
    CROSS APPLY TVF_MSSCrawlLinks_SourceDocID(ParentDoc.DocID) AS _MSSCrawlLinks
    OPTION(FORCE ORDER)
    --delete from the links table    
    DELETE _MSSCrawlLinks
	FROM #LinksTBD
	CROSS APPLY TVF_MSSCrawlLinks_LinkID(#LinksTBD.LinkID) AS _MSSCrawlLinks
    OPTION(FORCE ORDER)
END --IF @LinksProcessed != 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_FlushLinks' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_FlushLinks
GO
CREATE PROCEDURE dbo.proc_MSS_FlushLinks
@ComponentID int,
@CrawlID int,
@BatchSize int,
@NextDocID int,
@MaxDocID int OUTPUT,
@LinksProcessed int OUTPUT
AS
SET NOCOUNT ON  
DECLARE @STATUS_OK int SET @STATUS_OK = 1 DECLARE @STATUS_NOTINITIALIZED int SET @STATUS_NOTINITIALIZED = 0 DECLARE @STATUS_DISABLED int SET @STATUS_DISABLED = 3 DECLARE @STATUS_REMOUNT int SET @STATUS_REMOUNT = 4 DECLARE @STATUS_INACTIVE int SET @STATUS_INACTIVE= 5 DECLARE @STATUS_DISABLED_FOR_REMOVE int SET @STATUS_DISABLED_FOR_REMOVE = 6
SET @LinksProcessed = 0
DECLARE @RetVal int
SET XACT_ABORT ON
BEGIN TRANSACTION
DECLARE @Status int
SELECT @Status = Status FROM MSSCrawlComponentsLocal WITH(HOLDLOCK) WHERE ComponentID = @ComponentID
IF @@ROWCOUNT = 0 OR @Status = @STATUS_DISABLED
BEGIN
    ROLLBACK TRANSACTION
    RAISERROR
        (N'The component ID %d is disabled',
        16, -- Severity.
        1, -- State.
        @ComponentID)
    RETURN 0
END
IF NOT EXISTS (SELECT NextDocID FROM MSSNextDocID)
BEGIN
    IF @NextDocID = 0
        Goto _NeedDocIDs
    ELSE
        INSERT INTO MSSNextDocID VALUES (@NextDocID, @MaxDocID, 0, 0)
END
ELSE
BEGIN
    IF @NextDocID != 0
    BEGIN
        UPDATE MSSNextDocID SET NextDocID2 = @NextDocID, MaxDocID2 = @MaxDocID
    END
END
EXEC @RetVal = dbo.proc_MSS_FlushLinksInternal @CrawlID, @BatchSize, @LinksProcessed OUTPUT
IF @RetVal = 2
    Goto _NeedDocIDs
IF @NextDocID != 0
    UPDATE MSSNextDocID SET NextDocID2 = 0, MaxDocID2 = 0
COMMIT TRANSACTION
RETURN 1
_NeedDocIDs:
ROLLBACK TRANSACTION
SELECT @MaxDocID = MaxDocID FROM MSSNextDocID
IF @MaxDocID IS NULL
    SET @MaxDocID = 0
RETURN 2
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetNextCrawlBatch' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetNextCrawlBatch
GO
CREATE PROCEDURE dbo.proc_MSS_GetNextCrawlBatch
@ComponentID int,
@CrawlID int,
@BatchSize int,
@MaxTransactionsPerHost int,
@BatchID bigint OUTPUT
AS
DECLARE @ITEMTYPE_INVALIDLINK tinyint SET @ITEMTYPE_INVALIDLINK = 0 DECLARE @ITEMTYPE_STARTADDRESS tinyint SET @ITEMTYPE_STARTADDRESS = 1 DECLARE @ITEMTYPE_LINK tinyint SET @ITEMTYPE_LINK = 2 DECLARE @ITEMTYPE_LINK_CHANGELOG tinyint SET @ITEMTYPE_LINK_CHANGELOG = 4 DECLARE @ITEMTYPE_LINK_EXCLUDED tinyint SET @ITEMTYPE_LINK_EXCLUDED = 5 DECLARE @ITEMTYPE_LASTLINK tinyint SET @ITEMTYPE_LASTLINK = 7 DECLARE @ITEMTYPE_LINK_DISCOVERED tinyint SET @ITEMTYPE_LINK_DISCOVERED = 8
DECLARE @STATUS_OK int SET @STATUS_OK = 1 DECLARE @STATUS_NOTINITIALIZED int SET @STATUS_NOTINITIALIZED = 0 DECLARE @STATUS_DISABLED int SET @STATUS_DISABLED = 3 DECLARE @STATUS_REMOUNT int SET @STATUS_REMOUNT = 4 DECLARE @STATUS_INACTIVE int SET @STATUS_INACTIVE= 5 DECLARE @STATUS_DISABLED_FOR_REMOVE int SET @STATUS_DISABLED_FOR_REMOVE = 6
DECLARE @MINI_HIGH_PRIORITY_CRAWL_ID int SET @MINI_HIGH_PRIORITY_CRAWL_ID = 1 DECLARE @MINI_LOW_PRIORITY_CRAWL_ID int SET @MINI_LOW_PRIORITY_CRAWL_ID = 2
SET NOCOUNT ON
--SET XACT_ABORT ON - no need to set XACT_ABORT ON because the transaction is now driven by C++ code
DECLARE @Status int
SELECT @Status = Status FROM MSSCrawlComponentsLocal WITH(HOLDLOCK) WHERE ComponentID = @ComponentID
IF @@ROWCOUNT = 0 OR @Status = @STATUS_DISABLED
BEGIN
    RAISERROR
        (N'The component ID %d is disabled',
        16, -- Severity.
        1, -- State.
        @ComponentID)
    RETURN 0
END
--this exclusive lock prevents 2 crawl components to load transactions from the queue concurently
INSERT INTO MSSBatchHistory WITH(TABLOCKX)(CrawlID) VALUES (@CrawlID) 
SELECT @BatchID = @@IDENTITY
DECLARE @RowsSelected int
SET @RowsSelected = 0
DECLARE @HostsInCrawl int
SELECT @HostsInCrawl = COUNT(*) FROM MSSCrawlHostsLog WITH(NOLOCK) WHERE CrawlID = @CrawlID
IF @HostsInCrawl > 1
BEGIN
    DECLARE @DocsInQueue int = 0
    SELECT @DocsInQueue = COUNT(*) FROM MSSCrawlQueue WITH(NOLOCK) WHERE CrawlID = @CrawlID
    IF @DocsInQueue < 1000000 OR @CrawlID IN(@MINI_HIGH_PRIORITY_CRAWL_ID, @MINI_LOW_PRIORITY_CRAWL_ID)
    BEGIN
        CREATE TABLE #HostsInQueue (HostID int, DocCount int)
        INSERT INTO #HostsInQueue (HostID, DocCount)
        SELECT TOP 10 HostID, COUNT(*) as C
        FROM TVF_MSSCrawlQueue_CrawlID_Nolock (@CrawlID)
        WHERE BatchID != 0 
            AND ComponentID = @ComponentID
        GROUP BY HostID
        ORDER BY C DESC
        DELETE #HostsInQueue WHERE DocCount < @MaxTransactionsPerHost
        UPDATE _CrawlQueue 
        SET BatchID = @BatchID, ComponentID = @ComponentID 
        FROM 
        (
            SELECT TOP (@BatchSize) SeqID
            FROM TVF_MSSCrawlQueue_CrawlID_BatchID(@CrawlID, 0) _CrawlQueue_Tmp
            OUTER APPLY TVF_MSSCrawlQueue_DocID_ComponentID(_CrawlQueue_Tmp.DocID, @ComponentID) AS _CrawlQueue_DocID
            --CROSS APPLY TVF_MSSCrawlURL_DocID (_CrawlQueue_Tmp.DocID) _CrawlURL
            WHERE _CrawlQueue_Tmp.HostID NOT IN (SELECT HostID FROM #HostsInQueue)
                AND _CrawlQueue_DocID.DocID IS NULL
                --AND _CrawlURL.DocID = xxxx
            ORDER BY SeqID
        ) AS _CrawlQueue_Top
        CROSS APPLY
        TVF_MSSCrawlQueue_SeqID(_CrawlQueue_Top.SeqID) AS _CrawlQueue
        OPTION(FORCE ORDER, MAXDOP 1)
        SELECT @RowsSelected = @@ROWCOUNT
    END
END
IF @RowsSelected < @BatchSize
BEGIN
    UPDATE _CrawlQueue 
    SET BatchID = @BatchID, ComponentID = @ComponentID 
    FROM 
    (
        SELECT TOP (@BatchSize - @RowsSelected) SeqID
        FROM TVF_MSSCrawlQueue_CrawlID_BatchID(@CrawlID, 0) _CrawlQueue_Tmp
        OUTER APPLY TVF_MSSCrawlQueue_DocID_ComponentID(_CrawlQueue_Tmp.DocID, @ComponentID) AS _CrawlQueue_DocID
        --CROSS APPLY TVF_MSSCrawlURL_DocID (_CrawlQueue_Tmp.DocID) _CrawlURL
        WHERE _CrawlQueue_DocID.DocID IS NULL
            --AND _CrawlURL.DocID = xxxx
        ORDER BY SeqID
    ) AS _CrawlQueue_Top
    CROSS APPLY
    TVF_MSSCrawlQueue_SeqID(_CrawlQueue_Top.SeqID) AS _CrawlQueue
    OPTION(FORCE ORDER, MAXDOP 1)
END
SELECT 
    _CrawlQueue.SeqID,
    _CrawlQueue.SourceDocID,
    _CrawlQueue.DocID,
    _CrawlQueue.StartAddressID,
    _CrawlQueue.HostDepth,
    _CrawlQueue.EnumerationDepth,
    _CrawlQueue.TransactionFlags | _CrawlURL.TransactionFlags,
    _CrawlQueue.TransactionType,
    _CrawlQueue.Scope,
    _CrawlQueue.CachedBlob,
    _CrawlURL.AccessURL,
    _CrawlURL.CompactURL,
    _CrawlURL.EndPathFlag,
    _CrawlURL.MD5,
    _CrawlURL.LastModifiedTime,
    _CrawlURL.FolderDelCount,
    _CrawlURL.ChangeLogCookie,
    _CrawlURL.ChangeLogCookieType,
    _CrawlURL.RetryCount,
    _CrawlURL.HostID,
    _CrawlURL.ParentHostID,
    _CrawlURL.SecurityID,
    _CrawlURL.PHFlags,
    _CrawlURL.DelayRetryCount,
    _CrawlURL.ChangeLogCookieEnd,
    _CrawlURL.LogLevel,
    _CrawlURL.IndexType,
    _CrawlURL.SDHash,
    _CrawlURL.PartitionID,
    _CrawlQueue.MiniCrawlID,
    DATEDIFF(second, _CrawlQueue.TimeInsertedInLinksTable, _CrawlQueue.TimeInsertedInQueue),
    DATEDIFF(second, _CrawlQueue.TimeInsertedInQueue, GetUTCDate() ),
    _CrawlURL.ContentSourceID,
    _CrawlURL.RefreshBucket,
    _CrawlURL.RefreshPromoteCount,
    _CrawlURL.TenantID,
    _CrawlURL.SPOIndexTypeName,
    _CrawlQueue.ChangeTime,
    _CrawlURL.SCSClientID
FROM TVF_MSSCrawlQueue_CrawlID_BatchID (@CrawlID, @BatchID) _CrawlQueue
CROSS APPLY TVF_MSSCrawlURL_DocID(_CrawlQueue.DocID) _CrawlURL
ORDER BY SeqID
OPTION(FORCE ORDER)
RETURN 1
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ReleaseDocument' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ReleaseDocument
GO
CREATE PROCEDURE dbo.proc_MSS_ReleaseDocument
@SeqID bigint
AS
UPDATE TVF_MSSCrawlQueue_SeqID(@SeqID)
SET BatchID = 0, ComponentID = NULL
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ReleaseBatch' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ReleaseBatch
GO
CREATE PROCEDURE dbo.proc_MSS_ReleaseBatch
@ComponentID int,
@BatchID bigint
AS
UPDATE TVF_MSSCrawlQueue_ComponentID(@ComponentID)
SET BatchID = 0, ComponentID = NULL
WHERE BatchID = @BatchID
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateHostStats' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateHostStats
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateHostStats
@CrawlID int
WITH RECOMPILE
AS
DECLARE @ERRORLEVEL_SUCCESS tinyint SET @ERRORLEVEL_SUCCESS = 0 DECLARE @ERRORLEVEL_WARNING tinyint SET @ERRORLEVEL_WARNING = 1 DECLARE @ERRORLEVEL_ERROR tinyint SET @ERRORLEVEL_ERROR = 2
DECLARE @LOG_LEVEL_LOW tinyint SET @LOG_LEVEL_LOW = 0 DECLARE @LOG_LEVEL_MEDIUM tinyint SET @LOG_LEVEL_MEDIUM = 1 DECLARE @LOG_LEVEL_HIGH tinyint SET @LOG_LEVEL_HIGH = 2 DECLARE @LOG_LEVEL_IMPORTANT tinyint SET @LOG_LEVEL_IMPORTANT = 3
UPDATE MSSCrawlHostList SET 
    SuccessCount = 
    (
        SELECT COUNT(*) FROM TVF_MSSCrawlURLReport_HostID_Nolock(A.HostID)
        WHERE
            IsDeleted = 0 AND
            ErrorLevel = @ERRORLEVEL_SUCCESS AND
            IsCommitted = 1
    ),
    WarningCount =
    (
        SELECT COUNT(*) FROM TVF_MSSCrawlURLReport_HostID_Nolock(A.HostID)
        WHERE
            ErrorLevel = @ERRORLEVEL_WARNING AND
            IsCommitted = 1
    ),
    ErrorCount = 
    (
        SELECT COUNT(*) FROM TVF_MSSCrawlURLReport_HostID_Nolock(A.HostID)
        WHERE
            ErrorLevel = @ERRORLEVEL_ERROR AND
            IsCommitted = 1
    ),
    DeleteCount = 
    (
        SELECT COUNT(*) FROM TVF_MSSCrawlURLReport_HostID_Nolock(A.HostID)
        WHERE
            IsDeleted = 1 AND
            ErrorLevel = @ERRORLEVEL_SUCCESS AND
            IsCommitted = 1
    ),
    LevelHighErrorCount = 
    (
        SELECT COUNT(*) FROM TVF_MSSCrawlURLReport_HostID_Nolock(A.HostID)
        WHERE
            ErrorLevel = @ERRORLEVEL_ERROR AND
            LogLevel = @LOG_LEVEL_HIGH AND
            IsCommitted = 1
    )
FROM MSSCrawlHostList A
WHERE HostID IN (SELECT HostID FROM MSSCrawlHostsLog WHERE CrawlID = @CrawlID)
DELETE MSSCrawlHostsLog WHERE CrawlID = @CrawlID
INSERT INTO MSSCrawlHostsLog (HostID, CrawlID)
SELECT DISTINCT HostID, @CrawlID
FROM TVF_MSSCrawlQueue_CrawlID_Nolock(@CrawlID)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateHostStatsAfterCleanup' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateHostStatsAfterCleanup
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateHostStatsAfterCleanup
WITH RECOMPILE
AS
DECLARE @ERRORLEVEL_SUCCESS tinyint SET @ERRORLEVEL_SUCCESS = 0 DECLARE @ERRORLEVEL_WARNING tinyint SET @ERRORLEVEL_WARNING = 1 DECLARE @ERRORLEVEL_ERROR tinyint SET @ERRORLEVEL_ERROR = 2
DECLARE @LOG_LEVEL_LOW tinyint SET @LOG_LEVEL_LOW = 0 DECLARE @LOG_LEVEL_MEDIUM tinyint SET @LOG_LEVEL_MEDIUM = 1 DECLARE @LOG_LEVEL_HIGH tinyint SET @LOG_LEVEL_HIGH = 2 DECLARE @LOG_LEVEL_IMPORTANT tinyint SET @LOG_LEVEL_IMPORTANT = 3
UPDATE MSSCrawlHostList SET
   WarningCount =
    (
        SELECT COUNT(*) FROM TVF_MSSCrawlURLReport_HostID_Nolock(A.HostID)
        WHERE
            ErrorLevel = @ERRORLEVEL_WARNING AND
            IsCommitted = 1
    ),
    ErrorCount = 
    (
        SELECT COUNT(*) FROM TVF_MSSCrawlURLReport_HostID_Nolock(A.HostID)
        WHERE
            ErrorLevel = @ERRORLEVEL_ERROR AND
            IsCommitted = 1
    ),
    DeleteCount = 
    (
        SELECT COUNT(*) FROM TVF_MSSCrawlURLReport_HostID_Nolock(A.HostID)
        WHERE
            ErrorLevel = @ERRORLEVEL_SUCCESS AND
            IsDeleted = 1 AND
            IsCommitted = 1
    ),
    LevelHighErrorCount = 
    (
        SELECT COUNT(*) FROM TVF_MSSCrawlURLReport_HostID_Nolock(A.HostID)
        WHERE
            ErrorLevel = @ERRORLEVEL_ERROR AND
            LogLevel = @LOG_LEVEL_HIGH AND
            IsCommitted = 1
    )
FROM MSSCrawlHostList A
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetDocCount' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetDocCount
GO
CREATE PROCEDURE dbo.proc_MSS_GetDocCount
@DocCount int OUTPUT,
@LinksInQueue int OUTPUT,
@DocsInQueue int OUTPUT,
@DatabaseSize int OUTPUT,
@ContinuousCrawl1DocsInQueue int OUTPUT,
@ContinuousCrawl2DocsInQueue int OUTPUT
WITH RECOMPILE
AS
SET @DocCount = 0
SET @LinksInQueue = 0
SET @DocsInQueue = 0
SET @DatabaseSize = 0
SET @ContinuousCrawl1DocsInQueue = 0
SET @ContinuousCrawl2DocsInQueue = 0
-- DELETE_SQL_AZURE_START
SELECT @DocCount = rowcnt FROM sysindexes WHERE name = 'IX_MSSCrawlURL_DocID'
SELECT @DocsInQueue = rowcnt FROM sysindexes WHERE name = 'IX_MSSCrawlQueue_SeqID'
SELECT @LinksInQueue = rowcnt FROM sysindexes WHERE name = 'IX_MSSCrawlLinks_LinkId'
SELECT @DatabaseSize = SUM(size) FROM dbo.sysfiles WHERE status & 64 = 0
SET @DatabaseSize = @DatabaseSize * 8 / 1024
-- DELETE_SQL_AZURE_END
IF @DocCount = 0
    SELECT @DocCount = COUNT(*) FROM MSSCrawlURL WITH(NOLOCK)
IF @LinksInQueue = 0
    SELECT @LinksInQueue = COUNT(*) FROM MSSCrawlLinks WITH(NOLOCK)
IF @DocsInQueue = 0
    SELECT @DocsInQueue = COUNT(*) FROM MSSCrawlQueue WITH(NOLOCK)
IF @DatabaseSize = 0
    SELECT @DatabaseSize = (SUM(reserved_page_count) * 8192) / 1024 / 1024 FROM sys.dm_db_partition_stats
SELECT @ContinuousCrawl1DocsInQueue = COUNT(*) FROM TVF_MSSCrawlQueue_CrawlID(1)
SELECT @ContinuousCrawl2DocsInQueue = COUNT(*) FROM TVF_MSSCrawlQueue_CrawlID(2)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetContentSourceDocCount' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetContentSourceDocCount
GO
CREATE PROCEDURE dbo.proc_MSS_GetContentSourceDocCount
@ContentSourceID int,
@SuccessCount int OUTPUT,
@WarningCount int OUTPUT,
@ErrorCount int OUTPUT,
@DeleteCount int OUTPUT,
@LevelImportantRecurringErrorCount int = null OUTPUT,
@LevelHighRecurringErrorCount int = null OUTPUT,
@LevelHighTotalCount int = null OUTPUT,
@LevelImportantTotalCount int = null OUTPUT
WITH RECOMPILE
AS
DECLARE @ERRORLEVEL_SUCCESS tinyint SET @ERRORLEVEL_SUCCESS = 0 DECLARE @ERRORLEVEL_WARNING tinyint SET @ERRORLEVEL_WARNING = 1 DECLARE @ERRORLEVEL_ERROR tinyint SET @ERRORLEVEL_ERROR = 2
DECLARE @LOG_LEVEL_LOW tinyint SET @LOG_LEVEL_LOW = 0 DECLARE @LOG_LEVEL_MEDIUM tinyint SET @LOG_LEVEL_MEDIUM = 1 DECLARE @LOG_LEVEL_HIGH tinyint SET @LOG_LEVEL_HIGH = 2 DECLARE @LOG_LEVEL_IMPORTANT tinyint SET @LOG_LEVEL_IMPORTANT = 3
SELECT @SuccessCount = COUNT(*) FROM TVF_MSSCrawlURLReport_ContentSourceID_Nolock(@ContentSourceID)
WHERE
    IsDeleted = 0 AND
    ErrorLevel = @ERRORLEVEL_SUCCESS AND
    IsCommitted = 1
SELECT @WarningCount = COUNT(*) FROM TVF_MSSCrawlURLReport_ContentSourceID_Nolock(@ContentSourceID)
WHERE
    ErrorLevel = @ERRORLEVEL_WARNING AND
    IsCommitted = 1
SELECT @ErrorCount = COUNT(*) FROM TVF_MSSCrawlURLReport_ContentSourceID_Nolock(@ContentSourceID)
WHERE
    ErrorLevel = @ERRORLEVEL_ERROR AND
    IsCommitted = 1
SELECT @DeleteCount = COUNT(*) FROM TVF_MSSCrawlURLReport_ContentSourceID_Nolock(@ContentSourceID)
WHERE
    IsDeleted = 1 AND
    ErrorLevel = @ERRORLEVEL_SUCCESS AND
    IsCommitted = 1
SELECT @LevelImportantRecurringErrorCount = COUNT(*) FROM TVF_MSSCrawlURLReport_ContentSourceID_Nolock(@ContentSourceID)
WHERE
    ErrorLevel = @ERRORLEVEL_ERROR AND
    LogLevel = @LOG_LEVEL_IMPORTANT AND
    ErrorCount > 3 AND
    IsCommitted = 1 AND
    IsDeleted = 0
SELECT @LevelHighRecurringErrorCount = COUNT(*) FROM TVF_MSSCrawlURLReport_ContentSourceID_Nolock(@ContentSourceID)
WHERE
    ErrorLevel = @ERRORLEVEL_ERROR AND
    LogLevel = @LOG_LEVEL_HIGH AND
    ErrorCount > 3 AND
    IsCommitted = 1 AND
    IsDeleted = 0
SELECT @LevelHighTotalCount = COUNT(*) FROM TVF_MSSCrawlURLReport_ContentSourceID_Nolock(@ContentSourceID)
WHERE
    LogLevel = @LOG_LEVEL_HIGH AND
    IsCommitted = 1 AND
    IsDeleted = 0
SELECT @LevelImportantTotalCount = COUNT(*) FROM TVF_MSSCrawlURLReport_ContentSourceID_Nolock(@ContentSourceID)
WHERE
    LogLevel = @LOG_LEVEL_IMPORTANT AND
    IsCommitted = 1 AND
    IsDeleted = 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_CrawlReportCleanup' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_CrawlReportCleanup
GO
CREATE PROCEDURE dbo.proc_MSS_CrawlReportCleanup
@MinCrawlID int,
@CleanupInterval int
AS
--returns 0 = done, 1 = need to be called again
DECLARE @MINI_HIGH_PRIORITY_CRAWL_ID int SET @MINI_HIGH_PRIORITY_CRAWL_ID = 1 DECLARE @MINI_LOW_PRIORITY_CRAWL_ID int SET @MINI_LOW_PRIORITY_CRAWL_ID = 2
SET XACT_ABORT ON
BEGIN TRANSACTION
DECLARE @MaxRowCount int = 50000
DECLARE @RowCount int = 0
DELETE MSSBatchHistory WHERE CrawlID NOT IN (@MINI_HIGH_PRIORITY_CRAWL_ID, @MINI_LOW_PRIORITY_CRAWL_ID) AND CrawlID <= @MinCrawlID
DELETE MSSChangeLogCookies WHERE CrawlID NOT IN (@MINI_HIGH_PRIORITY_CRAWL_ID, @MINI_LOW_PRIORITY_CRAWL_ID) AND CrawlID <= @MinCrawlID
DELETE MSSCrawlLinksLog WHERE CrawlID <= @MinCrawlID
DELETE TOP (@MaxRowCount) MSSCrawlURLLog WHERE CrawlID <= @MinCrawlID
SET @RowCount = @RowCount + @@ROWCOUNT
IF @RowCount >= @MaxRowCount goto _Done
DELETE TOP (@MaxRowCount) MSSCrawlDeletedURLLog WHERE DeleteCrawlID <= @MinCrawlID
SET @RowCount = @RowCount + @@ROWCOUNT
IF @RowCount >= @MaxRowCount goto _Done
--delete from MSSCrawlUrlReport when IsDeleted = 1 and there is no corresponding record in MSSCrawlDeletedUrl
DELETE TOP (@MaxRowCount) _MSSCrawlUrlReport
FROM MSSCrawlUrlReport _MSSCrawlUrlReport 
LEFT JOIN MSSCrawlDeletedURL _MSSCrawlDeletedURL
    ON _MSSCrawlUrlReport.UrlID = _MSSCrawlDeletedURL.UrlID
WHERE _MSSCrawlUrlReport.IsDeleted = 1
    AND _MSSCrawlDeletedURL.UrlID IS NULL
SET @RowCount = @RowCount + @@ROWCOUNT
IF @RowCount >= @MaxRowCount goto _Done
CREATE TABLE #DocsDeleted (URLID bigint)
CREATE INDEX #IX_DocsDeleted ON #DocsDeleted (URLID)
DELETE TOP (@MaxRowCount) _MSSCrawlURLReport 
OUTPUT deleted.URLID INTO #DocsDeleted
FROM MSSCrawlDeletedURL _MSSCrawlDeletedURL WITH(INDEX(IX_MSSCrawlDeletedURL_CrawlID), FORCESEEK)
CROSS APPLY TVF_MSSCrawlURLReport_URLID(_MSSCrawlDeletedURL.URLID) AS _MSSCrawlURLReport 
WHERE IsDeleted = 1
AND _MSSCrawlDeletedURL.CrawlID <= @MinCrawlID
OPTION(FORCE ORDER)
SET @RowCount = @RowCount + @@ROWCOUNT
--delete corresponding rows in MSSCrawlDeletedURL right here so tables don't get out of sync
DELETE _MSSCrawlDeletedURL
FROM #DocsDeleted
CROSS APPLY TVF_MSSCrawlDeletedURL_URLID(#DocsDeleted.URLID) AS _MSSCrawlDeletedURL
SET @RowCount = @RowCount + @@ROWCOUNT
IF @RowCount >= @MaxRowCount goto _Done
--should not delete anything in teh common case when MSSCrawlDeletedURL is in sync with MSSCrawlURLReport 
DELETE TOP (@MaxRowCount) _MSSCrawlDeletedURL
FROM MSSCrawlDeletedURL _MSSCrawlDeletedURL WITH(INDEX(IX_MSSCrawlDeletedURL_CrawlID), FORCESEEK)
WHERE CrawlID <= @MinCrawlID
SET @RowCount = @RowCount + @@ROWCOUNT
IF @RowCount >= @MaxRowCount goto _Done
DELETE MSSCrawlHistoryLocal WHERE CrawlID <= @MinCrawlID
EXEC proc_MSS_UpdateHostStatsAfterCleanup
DECLARE @CurrentTime DATETIME = GetUTCDate()
--Remove all the rows in MSSBatchHistory that are left behind by MiniCrawls that are @CleanupInterval days old
DELETE MSSBatchHistory 
WHERE CrawlID IN (@MINI_HIGH_PRIORITY_CRAWL_ID, @MINI_LOW_PRIORITY_CRAWL_ID) 
    AND DateAdd( dd, -1 * @CleanupInterval, @CurrentTime) > Stamp
--Remove all the rows in MSSChangeLogCookies that are left behind by MiniCrawls that are 90 days old
DELETE MSSChangeLogCookies 
WHERE CrawlID IN (@MINI_HIGH_PRIORITY_CRAWL_ID, @MINI_LOW_PRIORITY_CRAWL_ID) 
    AND datediff(dd, UpdateTime, GetUTCDate()) >= @CleanupInterval
DECLARE @ReuseDocIDInterval int = 30
INSERT INTO MSSDocIDsAvailable(DocID)
SELECT DocID 
FROM MSSDocIDsDeleted
WHERE datediff(dd, DeletedTime, GetUTCDate()) > @ReuseDocIDInterval
DELETE MSSDocIDsDeleted
WHERE datediff(dd, DeletedTime, GetUTCDate()) > @ReuseDocIDInterval
DELETE MSSCrawlHostList
WHERE HostID NOT IN (SELECT Distinct HostID FROM MSSCrawlURLReport)
COMMIT TRANSACTION
RETURN 1 
_Done:
COMMIT TRANSACTION
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_CleanupStaleDocuments' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_CleanupStaleDocuments
GO
CREATE PROCEDURE dbo.proc_MSS_CleanupStaleDocuments
@ErrorCountAllowed int,
@ErrorIntervalAllowedMax int,
@ErrorDeleteCountAllowed int,
@ErrorDeleteIntervalAllowedMax int
AS
DECLARE @ERRORLEVEL_SUCCESS tinyint SET @ERRORLEVEL_SUCCESS = 0 DECLARE @ERRORLEVEL_WARNING tinyint SET @ERRORLEVEL_WARNING = 1 DECLARE @ERRORLEVEL_ERROR tinyint SET @ERRORLEVEL_ERROR = 2
DECLARE @TF_DIRECTORY int = 0x0004 DECLARE @TF_FOLLOW_DIRECTORIES int = 0x0008 DECLARE @TF_USES_EXTENDED_DIRLINKS int = 0x0200 DECLARE @TF_USE_LAST_MODIFIED int = 0x0040 DECLARE @TF_HOST_HOP int = 0x00010000 DECLARE @TF_UPDATE_SECURITY_ONLY int = 0x2000000 DECLARE @TF_UPDATE_CACHEDSECURITY_ONLY int = 0x0200000 DECLARE @TF_IGNORE_SITE_DELETE int = 0x00000400 DECLARE @TF_IGNORE_HOST_HOP int = 0x0000800 DECLARE @TF_POSTPONE_SECURITY_MINICRAWL int = 0x00004000 DECLARE @TF_USE_CHANGELOG int = 0x0001000 DECLARE @TF_REFRESH_ONLY int = 0x01000000 DECLARE @TF_FORCE_FULL_CRAWL int = 0x10000000 DECLARE @TF_DELETE_FROM_RENAME int = 0x20000000 DECLARE @TF_ONENOTE_PAGE int = 0x40000000
--set files to be deleted
UPDATE _MSSCrawlURL
SET IncludeInIncCrawlAsDelete = 1
FROM MSSCrawlURLReport _MSSCrawlURLReport WITH(INDEX(IX_MSSCrawlURLReport_ErrorID))
CROSS APPLY TVF_MSSCrawlURL_DocID(_MSSCrawlURLReport.URLID) AS _MSSCrawlURL
WHERE _MSSCrawlURLReport.IsDeleted = 0
    AND _MSSCrawlURLReport.ErrorID NOT IN (0, 1, 2)
    AND _MSSCrawlURLReport.ErrorLevel = @ERRORLEVEL_ERROR
    AND ((_MSSCrawlURLReport.ErrorCount > @ErrorCountAllowed AND DATEDIFF(dd, FirstErrorTime, GetUTCDate()) > @ErrorIntervalAllowedMax) 
        OR (ErrorDeleteCount > @ErrorDeleteCountAllowed AND DATEDIFF(dd, FirstErrorDeleteTime, GetUTCDate()) > @ErrorDeleteIntervalAllowedMax))
    AND TransactionFlags & @TF_DIRECTORY = 0
    AND IncludeInIncCrawlAsDelete = 0
OPTION(FORCE ORDER)
--return containers
SELECT _MSSCrawlURL.DocID, _MSSCrawlURL.PartitionID, TransactionFlags
FROM MSSCrawlURLReport _MSSCrawlURLReport WITH(INDEX(IX_MSSCrawlURLReport_ErrorID))
CROSS APPLY TVF_MSSCrawlURL_DocID(_MSSCrawlURLReport.URLID) AS _MSSCrawlURL
WHERE _MSSCrawlURLReport.IsDeleted = 0
    AND _MSSCrawlURLReport.ErrorID NOT IN (0, 1, 2)
    AND _MSSCrawlURLReport.ErrorLevel = @ERRORLEVEL_ERROR
    AND ((_MSSCrawlURLReport.ErrorCount > @ErrorCountAllowed AND DATEDIFF(dd, FirstErrorTime, GetUTCDate()) > @ErrorIntervalAllowedMax) 
        OR (ErrorDeleteCount > @ErrorDeleteCountAllowed AND DATEDIFF(dd, FirstErrorDeleteTime, GetUTCDate()) > @ErrorDeleteIntervalAllowedMax))
    AND TransactionFlags & @TF_DIRECTORY <> 0
    AND IncludeInIncCrawlAsDelete = 0
OPTION(FORCE ORDER)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_HasChildren' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_HasChildren
GO
CREATE PROCEDURE dbo.proc_MSS_HasChildren
@DocID int
AS
    SELECT TOP 1 DocID FROM TVF_MSSCrawlURL_ParentDocID_Nolock(@DocID)
    IF @@ROWCOUNT > 0 RETURN 1
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_MarkDocumentForDelete' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_MarkDocumentForDelete
GO
CREATE PROCEDURE dbo.proc_MSS_MarkDocumentForDelete
@DocID int
AS
UPDATE TVF_MSSCrawlURL_DocID(@DocID) 
SET IncludeInIncCrawlAsDelete = 1
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_StopRecrawlingDocument' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_StopRecrawlingDocument
GO
CREATE PROCEDURE dbo.proc_MSS_StopRecrawlingDocument
@DocID int
AS
UPDATE TVF_MSSCrawlURL_DocID(@DocID) 
SET IncludeInIncCrawl = 0,
ErrorCount = 1000,
FirstErrorTime = '01-01-2000',
ErrorDeleteCount = 1000,
FirstErrorDeleteTime = '01-01-2000'
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_CountChildren' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_CountChildren
GO
CREATE PROCEDURE dbo.proc_MSS_CountChildren
@DocID int
AS
DECLARE @TF_DIRECTORY int = 0x0004 DECLARE @TF_FOLLOW_DIRECTORIES int = 0x0008 DECLARE @TF_USES_EXTENDED_DIRLINKS int = 0x0200 DECLARE @TF_USE_LAST_MODIFIED int = 0x0040 DECLARE @TF_HOST_HOP int = 0x00010000 DECLARE @TF_UPDATE_SECURITY_ONLY int = 0x2000000 DECLARE @TF_UPDATE_CACHEDSECURITY_ONLY int = 0x0200000 DECLARE @TF_IGNORE_SITE_DELETE int = 0x00000400 DECLARE @TF_IGNORE_HOST_HOP int = 0x0000800 DECLARE @TF_POSTPONE_SECURITY_MINICRAWL int = 0x00004000 DECLARE @TF_USE_CHANGELOG int = 0x0001000 DECLARE @TF_REFRESH_ONLY int = 0x01000000 DECLARE @TF_FORCE_FULL_CRAWL int = 0x10000000 DECLARE @TF_DELETE_FROM_RENAME int = 0x20000000 DECLARE @TF_ONENOTE_PAGE int = 0x40000000
DECLARE @RecursiveLevel int
SET @RecursiveLevel = 1
CREATE TABLE #Folders (
    DocID int, 
    RecursiveLevel int)
INSERT INTO #Folders (DocID, RecursiveLevel) VALUES (@DocID, @RecursiveLevel)
DECLARE @RowCount int
--current document - RowCount = 1
SET @RowCount = 1 
DECLARE @TmpRowCount int
SET @TmpRowCount = 0
--WHILE TRUE
WHILE @RecursiveLevel > 0 
BEGIN
    SELECT @TmpRowCount = COUNT(_MSSCrawlURL.DocID) 
    FROM #Folders
    CROSS APPLY TVF_MSSCrawlURL_ParentDocID_Nolock(#Folders.DocID) AS _MSSCrawlURL
    WHERE #Folders.RecursiveLevel = @RecursiveLevel AND  
        (TransactionFlags & @TF_USES_EXTENDED_DIRLINKS != 0 AND TransactionFlags & @TF_DIRECTORY = 0) AND 
        DeletePending = 0
    SET @RowCount = @RowCount + @TmpRowCount
    INSERT INTO #Folders(DocID, RecursiveLevel)
    SELECT _MSSCrawlURL.DocID, @RecursiveLevel + 1
    FROM #Folders
    CROSS APPLY TVF_MSSCrawlURL_ParentDocID_Nolock(#Folders.DocID) AS _MSSCrawlURL
    WHERE #Folders.RecursiveLevel = @RecursiveLevel AND 
        (TransactionFlags & @TF_USES_EXTENDED_DIRLINKS != 0 AND TransactionFlags & @TF_DIRECTORY != 0 AND TransactionFlags & @TF_USE_CHANGELOG != 0) AND 
        DeletePending = 0
    SET @TmpRowCount = @@ROWCOUNT
    IF @TmpRowCount = 0
        BREAK
    SET @RowCount = @RowCount + @TmpRowCount
    SET @RecursiveLevel = @RecursiveLevel + 1
END
RETURN @RowCount
GO	
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_Recompile' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_Recompile
GO
CREATE PROCEDURE dbo.proc_MSS_Recompile
AS
EXEC sp_recompile 'proc_MSS_FlushLinks'
EXEC sp_recompile 'proc_MSS_FlushLinksInternal'
EXEC sp_recompile 'proc_MSS_ProcessLink'
EXEC sp_recompile 'proc_MSS_ProcessNew'
EXEC sp_recompile 'proc_MSS_GetNextCrawlBatch'
EXEC sp_recompile 'proc_MSS_CommitTransactions'
EXEC sp_recompile 'proc_MSS_ProcessCommitted'
EXEC sp_recompile 'proc_MSS_ProcessDelete'
EXEC sp_recompile 'proc_MSS_GetAccessURLFromCompactURL'
EXEC sp_recompile 'proc_MSS_GetDocIDFromCompactURL'
EXEC sp_recompile 'proc_MSS_GetPartitionIDFromDocID'
EXEC sp_recompile 'proc_MSS_GetTenantIDFromDocID'
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetRecrawl' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetRecrawl
GO
CREATE PROCEDURE dbo.proc_MSS_SetRecrawl
@DocID as int,
@ErrorID as int,
@ErrorLevel as int
AS
DECLARE @GTHR_CA_ADD tinyint SET @GTHR_CA_ADD = 0 DECLARE @GTHR_CA_DELETE tinyint SET @GTHR_CA_DELETE = 1 DECLARE @GTHR_CA_MODIFY tinyint SET @GTHR_CA_MODIFY = 2 DECLARE @GTHR_CA_MOVE_RENAME tinyint SET @GTHR_CA_MOVE_RENAME = 3
DECLARE @SCOPE_SHALLOW tinyint SET @SCOPE_SHALLOW = 0X0001 DECLARE @SCOPE_DEEP tinyint SET @SCOPE_DEEP = 0X0002
DECLARE @MINI_HIGH_PRIORITY_CRAWL_ID int SET @MINI_HIGH_PRIORITY_CRAWL_ID = 1 DECLARE @MINI_LOW_PRIORITY_CRAWL_ID int SET @MINI_LOW_PRIORITY_CRAWL_ID = 2
DECLARE @TF_DIRECTORY int = 0x0004 DECLARE @TF_FOLLOW_DIRECTORIES int = 0x0008 DECLARE @TF_USES_EXTENDED_DIRLINKS int = 0x0200 DECLARE @TF_USE_LAST_MODIFIED int = 0x0040 DECLARE @TF_HOST_HOP int = 0x00010000 DECLARE @TF_UPDATE_SECURITY_ONLY int = 0x2000000 DECLARE @TF_UPDATE_CACHEDSECURITY_ONLY int = 0x0200000 DECLARE @TF_IGNORE_SITE_DELETE int = 0x00000400 DECLARE @TF_IGNORE_HOST_HOP int = 0x0000800 DECLARE @TF_POSTPONE_SECURITY_MINICRAWL int = 0x00004000 DECLARE @TF_USE_CHANGELOG int = 0x0001000 DECLARE @TF_REFRESH_ONLY int = 0x01000000 DECLARE @TF_FORCE_FULL_CRAWL int = 0x10000000 DECLARE @TF_DELETE_FROM_RENAME int = 0x20000000 DECLARE @TF_ONENOTE_PAGE int = 0x40000000
--for content DBs, set TF_FORCE_FULL_CRAWL so the cookie is removed in the next incremental crawl
UPDATE TVF_MSSCrawlURL_DocID(@DocID)
SET TransactionFlags = TransactionFlags | @TF_FORCE_FULL_CRAWL
WHERE ChangeLogCookie IS NOT NULL OR ChangeLogCookieType != 0
UPDATE TVF_MSSCrawlURL_DocID(@DocID)
SET ErrorID = @ErrorID, 
    ErrorLevel = @ErrorLevel, 
    LastModifiedTime = 0,
    IncludeInIncCrawl = 1,
    CrawlScope = @SCOPE_DEEP
UPDATE TVF_MSSCrawlURLReport_URLID(@DocID)
SET ErrorID = @ErrorID,
    ErrorLevel = @ErrorLevel,
    TimeStamp = GetUTCDate()
WHERE IsDeleted = 0
-- remove updates from the queue so that commit doesn't overwrite the scope and the error
-- this should be replaced with a fix in processcommitted, bug 997094
DELETE TVF_MSSCrawlQueue_DocID(@DocID) 
WHERE @GTHR_CA_DELETE <> TransactionType
AND BatchID = 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetRecrawlProgress' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetRecrawlProgress
GO
CREATE PROCEDURE [dbo].[proc_MSS_GetRecrawlProgress]
    @TenantID uniqueidentifier = null,
    @StartTime datetime = null
AS
DECLARE @TotalCount int
DECLARE @SuccessesSinceTimeStamp int
DECLARE @ErrorsSinceTimeStamp int
SELECT @TotalCount = COUNT(*) 
FROM TVF_MSSCrawlURLReport_TenantID_Nolock(@TenantID)
WHERE IsDeleted = 0
SELECT @SuccessesSinceTimeStamp = COUNT(*)
FROM TVF_MSSCrawlURLReport_TenantID_Nolock(@TenantID)
WHERE ErrorLevel != 2
    AND TimeStamp >@StartTime
SELECT @ErrorsSinceTimeStamp = COUNT(*)
FROM TVF_MSSCrawlURLReport_TenantID_Nolock(@TenantID)
WHERE ErrorLevel = 2 
AND TimeStamp >@StartTime
SELECT @TotalCount AS TotalCount, @SuccessesSinceTimeStamp AS SuccessesSinceTimeStamp, @ErrorsSinceTimeStamp AS ErrorsSinceTimeStamp
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RecrawlTenant' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RecrawlTenant
GO
CREATE PROCEDURE dbo.proc_MSS_RecrawlTenant
@TenantID uniqueidentifier,
@ErrorID as int,
@ErrorLevel as int,
@PeopleContentOnly bit
AS
DECLARE @LOG_LEVEL_LOW tinyint SET @LOG_LEVEL_LOW = 0 DECLARE @LOG_LEVEL_MEDIUM tinyint SET @LOG_LEVEL_MEDIUM = 1 DECLARE @LOG_LEVEL_HIGH tinyint SET @LOG_LEVEL_HIGH = 2 DECLARE @LOG_LEVEL_IMPORTANT tinyint SET @LOG_LEVEL_IMPORTANT = 3
DECLARE @SCOPE_SHALLOW tinyint SET @SCOPE_SHALLOW = 0X0001 DECLARE @SCOPE_DEEP tinyint SET @SCOPE_DEEP = 0X0002
CREATE TABLE #DocsToRecrawl (DocID int)
CREATE INDEX #IX_DocsToRecrawl ON #DocsToRecrawl (DocID)
IF @PeopleContentOnly = 1
BEGIN
    INSERT INTO #DocsToRecrawl
    SELECT URLID 
    FROM TVF_MSSCrawlURLReport_TenantID_Nolock(@TenantID) AS _MSSCrawlURLReport
    CROSS APPLY TVF_MSSCrawlURL_DocID(_MSSCrawlURLReport.URLID) AS _MSSCrawlURL
    WHERE
        IsDeleted = 0
        AND DeletePending = 0
        AND ( AccessURL LIKE 'sps%' )
END
ELSE
BEGIN
    INSERT INTO #DocsToRecrawl
    SELECT URLID 
    FROM TVF_MSSCrawlURLReport_TenantID_Nolock(@TenantID) AS _MSSCrawlURLReport
    CROSS APPLY TVF_MSSCrawlURL_DocID(_MSSCrawlURLReport.URLID) AS _MSSCrawlURL
    WHERE
        IsDeleted = 0
        AND DeletePending = 0
        AND (   (_MSSCrawlURL.LogLevel = @LOG_LEVEL_IMPORTANT AND (AccessURL LIKE '%siteid%' AND AccessURL NOT LIKE '%webid%'))
             OR (AccessURL LIKE 'sps%') )
END
UPDATE _MSSCrawlURLReport
SET ErrorID = @ErrorID,
    ErrorLevel = @ErrorLevel,
    TimeStamp = GetUTCDate()
FROM #DocsToRecrawl
CROSS APPLY TVF_MSSCrawlURLReport_URLID(#DocsToRecrawl.DocID) AS _MSSCrawlURLReport
OPTION (FORCE ORDER)
UPDATE _MSSCrawlURL 
SET ErrorID = @ErrorID, 
    ErrorLevel = @ErrorLevel, 
    LastModifiedTime = 0,
    ChangeLogCookie = NULL, 
    ChangeLogCookieType = 0,
    IncludeInIncCrawl = 1,
    IncludeInMiniCrawl = 0,
    CrawlScope = @SCOPE_DEEP
FROM #DocsToRecrawl
CROSS APPLY TVF_MSSCrawlURL_DocID(#DocsToRecrawl.DocID) AS _MSSCrawlURL
OPTION (FORCE ORDER)
DELETE _MSSCrawlQueue
FROM #DocsToRecrawl 
CROSS APPLY TVF_MSSCrawlQueue_DocID(#DocsToRecrawl.DocID) AS _MSSCrawlQueue
OPTION (FORCE ORDER)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetPartitionIDFromDocID' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetPartitionIDFromDocID
GO
CREATE PROCEDURE dbo.proc_MSS_GetPartitionIDFromDocID
@DocID int
AS
SELECT
    PartitionID
FROM
    TVF_MSSCrawlURL_DocID(@DocID)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetTenantIDFromDocID' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetTenantIDFromDocID
GO
CREATE PROCEDURE dbo.proc_MSS_GetTenantIDFromDocID
@DocID int
AS
SELECT
    TenantID
FROM
    TVF_MSSCrawlURLReport_URLID(@DocID)
WHERE
    IsDeleted = 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetAccessURLFromCompactURL' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetAccessURLFromCompactURL
GO
CREATE PROCEDURE dbo.proc_MSS_GetAccessURLFromCompactURL
@CompactHash int,
@CompactURL nvarchar(80),
@MasterPartitionID int,
@AccessURL nvarchar(4000) OUTPUT
AS
SET @AccessURL = NULL
SELECT @AccessURL = AccessURL
FROM TVF_MSSCrawlURL_CompactHash(@CompactHash, @CompactURL, 256*@MasterPartitionID)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetDocIDFromCompactURL' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetDocIDFromCompactURL
GO
CREATE PROCEDURE dbo.proc_MSS_GetDocIDFromCompactURL
@CompactHash int,
@CompactURL nvarchar(80),
@MasterPartitionID int,
@ParentDocument bit,
@DocID int OUTPUT,
@PartitionID int OUTPUT,
@EnumerationDepth int OUTPUT
AS
DECLARE @TF_DIRECTORY int = 0x0004 DECLARE @TF_FOLLOW_DIRECTORIES int = 0x0008 DECLARE @TF_USES_EXTENDED_DIRLINKS int = 0x0200 DECLARE @TF_USE_LAST_MODIFIED int = 0x0040 DECLARE @TF_HOST_HOP int = 0x00010000 DECLARE @TF_UPDATE_SECURITY_ONLY int = 0x2000000 DECLARE @TF_UPDATE_CACHEDSECURITY_ONLY int = 0x0200000 DECLARE @TF_IGNORE_SITE_DELETE int = 0x00000400 DECLARE @TF_IGNORE_HOST_HOP int = 0x0000800 DECLARE @TF_POSTPONE_SECURITY_MINICRAWL int = 0x00004000 DECLARE @TF_USE_CHANGELOG int = 0x0001000 DECLARE @TF_REFRESH_ONLY int = 0x01000000 DECLARE @TF_FORCE_FULL_CRAWL int = 0x10000000 DECLARE @TF_DELETE_FROM_RENAME int = 0x20000000 DECLARE @TF_ONENOTE_PAGE int = 0x40000000
IF @ParentDocument = 1
BEGIN
--return the parent doc only if it is a directory; if the parent is found but it is not a directory then it means that the parent was never successfully crawled so it will be retried deep
    SELECT @DocID = DocID, @PartitionID = PartitionID, @EnumerationDepth = EnumerationDepth
    FROM TVF_MSSCrawlURL_CompactHash(@CompactHash, @CompactURL, 256*@MasterPartitionID)
    WHERE TransactionFlags & @TF_DIRECTORY != 0
END
ELSE
BEGIN
    SELECT @DocID = DocID, @PartitionID = PartitionID, @EnumerationDepth = EnumerationDepth
    FROM TVF_MSSCrawlURL_CompactHash(@CompactHash, @CompactURL, 256*@MasterPartitionID)
END
IF @@ROWCOUNT = 0
BEGIN
    SET @DocID = 0
    SET @PartitionID = 0
    SET @EnumerationDepth = 0
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SplitPartition' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SplitPartition
GO
CREATE PROCEDURE dbo.proc_MSS_SplitPartition
@OldPartitionID int,
@NewPartitionID int,
@AccessHashMask int
AS
SET NOCOUNT ON  
DECLARE @GTHR_CA_ADD tinyint SET @GTHR_CA_ADD = 0 DECLARE @GTHR_CA_DELETE tinyint SET @GTHR_CA_DELETE = 1 DECLARE @GTHR_CA_MODIFY tinyint SET @GTHR_CA_MODIFY = 2 DECLARE @GTHR_CA_MOVE_RENAME tinyint SET @GTHR_CA_MOVE_RENAME = 3 
DECLARE @TF_DIRECTORY int = 0x0004 DECLARE @TF_FOLLOW_DIRECTORIES int = 0x0008 DECLARE @TF_USES_EXTENDED_DIRLINKS int = 0x0200 DECLARE @TF_USE_LAST_MODIFIED int = 0x0040 DECLARE @TF_HOST_HOP int = 0x00010000 DECLARE @TF_UPDATE_SECURITY_ONLY int = 0x2000000 DECLARE @TF_UPDATE_CACHEDSECURITY_ONLY int = 0x0200000 DECLARE @TF_IGNORE_SITE_DELETE int = 0x00000400 DECLARE @TF_IGNORE_HOST_HOP int = 0x0000800 DECLARE @TF_POSTPONE_SECURITY_MINICRAWL int = 0x00004000 DECLARE @TF_USE_CHANGELOG int = 0x0001000 DECLARE @TF_REFRESH_ONLY int = 0x01000000 DECLARE @TF_FORCE_FULL_CRAWL int = 0x10000000 DECLARE @TF_DELETE_FROM_RENAME int = 0x20000000 DECLARE @TF_ONENOTE_PAGE int = 0x40000000
DECLARE @ITEMTYPE_INVALIDLINK tinyint SET @ITEMTYPE_INVALIDLINK = 0 DECLARE @ITEMTYPE_STARTADDRESS tinyint SET @ITEMTYPE_STARTADDRESS = 1 DECLARE @ITEMTYPE_LINK tinyint SET @ITEMTYPE_LINK = 2 DECLARE @ITEMTYPE_LINK_CHANGELOG tinyint SET @ITEMTYPE_LINK_CHANGELOG = 4 DECLARE @ITEMTYPE_LINK_EXCLUDED tinyint SET @ITEMTYPE_LINK_EXCLUDED = 5 DECLARE @ITEMTYPE_LASTLINK tinyint SET @ITEMTYPE_LASTLINK = 7 DECLARE @ITEMTYPE_LINK_DISCOVERED tinyint SET @ITEMTYPE_LINK_DISCOVERED = 8
SET XACT_ABORT ON
BEGIN TRANSACTION
UPDATE
    MSSCrawlLinks
SET
    DocID = H.DocID,
    PartitionID = H.PartitionID
FROM
    MSSCrawlLinks TTT0,
    MSSCrawlURL H
WHERE
    @ITEMTYPE_LINK_CHANGELOG = TTT0.ItemType AND
    @GTHR_CA_DELETE = TTT0.TransactionType AND
    TTT0.CompactHash = H.CompactHash AND
    TTT0.PartitionID/256 = H.PartitionID/256 AND
    TTT0.CompactURL = H.CompactURL AND
    H.DeletePending = 0
DELETE
    MSSCrawlLinks
WHERE
    @ITEMTYPE_LINK_CHANGELOG = ItemType AND
    @GTHR_CA_DELETE = TransactionType AND
    DocID = -1
UPDATE
    MSSCrawlLinks
SET
    SourceDocID = H.DocID,
    ParentCompactURL = NULL
FROM
    MSSCrawlLinks TTT0,
    MSSCrawlURL H
WHERE
    @ITEMTYPE_LINK_CHANGELOG = TTT0.ItemType AND
    (@GTHR_CA_ADD = TTT0.TransactionType OR @GTHR_CA_MODIFY = TTT0.TransactionType) AND
    TTT0.ParentCompactHash = H.CompactHash AND
    TTT0.PartitionID/256 = H.PartitionID/256 AND
    TTT0.ParentCompactURL = H.CompactURL AND
    H.DeletePending = 0 AND
    H.TransactionFlags & @TF_DIRECTORY != 0
DELETE
    MSSCrawlLinks
WHERE
    @ITEMTYPE_LINK_CHANGELOG = ItemType AND
    (@GTHR_CA_ADD = TransactionType OR @GTHR_CA_MODIFY = TransactionType) AND
    ParentCompactURL IS NOT NULL
INSERT INTO MSSCrawlLinks
(
    PartitionID, DocID, SourceDocID, StartAddressID, ContentSourceID,
    HostID, CrawlID, AccessURL, AccessHash, DisplayURL, DisplayHash,
    TransactionType, Scope, ItemType, TransactionFlags, HostDepth,
    EnumerationDepth, SeqID, EndPathFlag, PropMD5, LastModifiedTime,
    ProtocolSwitch, CrawlType, SourceHostID, SourceIsStartAddress,
    SourceHostHop, TimeInsertedInLinksTable, ChangeTime
)
SELECT
    @NewPartitionID, DocID, SourceDocID, StartAddressID, ContentSourceID,
    HostID, CrawlID, AccessURL, AccessHash, DisplayURL, DisplayHash,
    TransactionType, Scope, ItemType, TransactionFlags, HostDepth,
    EnumerationDepth, SeqID, EndPathFlag, PropMD5, LastModifiedTime,
    ProtocolSwitch, CrawlType, SourceHostID, SourceIsStartAddress,
    SourceHostHop, TimeInsertedInLinksTable, ChangeTime
FROM
    MSSCrawlLinks
WHERE
    PartitionID = @OldPartitionID AND 
    ItemType = @ITEMTYPE_LASTLINK
CREATE TABLE #DocIDs (DocID int)
CREATE INDEX #IX_DocIDs ON #DocIDs (DocID)
INSERT INTO #DocIDs
SELECT
    DocID FROM MSSCrawlURL
WHERE
    PartitionID = @OldPartitionID AND
    (AccessHash & @AccessHashMask) != 0
UPDATE MSSCrawlQueue SET PartitionID = @NewPartitionID WHERE DocID IN (SELECT DocID FROM #DocIDs)
UPDATE MSSCrawlPostponedQueue SET PartitionID = @NewPartitionID WHERE DocID IN (SELECT DocID FROM #DocIDs)
UPDATE MSSChangeLogCookies SET PartitionID = @NewPartitionID WHERE DocID IN (SELECT DocID FROM #DocIDs)
UPDATE MSSCrawlURL SET PartitionID = @NewPartitionID WHERE DocID IN (SELECT DocID FROM #DocIDs)
UPDATE MSSCrawlLinks
SET
    PartitionID = @NewPartitionID 
WHERE
    @ITEMTYPE_LINK_CHANGELOG = ItemType AND
    @GTHR_CA_DELETE = TransactionType AND
    DocID IN (SELECT DocID FROM #DocIDs)
UPDATE MSSCrawlLinks
SET
    PartitionID = @NewPartitionID 
WHERE
    PartitionID = @OldPartitionID AND
    (AccessHash & @AccessHashMask) != 0 AND
    NOT (@ITEMTYPE_LINK_CHANGELOG = ItemType AND @GTHR_CA_DELETE = TransactionType)
UPDATE MSSCrawlURLLog 
SET 
    PartitionID = @NewPartitionID 
WHERE 
    PartitionID = @OldPartitionID AND 
    (AccessHash & @AccessHashMask) != 0
UPDATE MSSCrawlDeletedURLLog 
SET 
    PartitionID = @NewPartitionID 
WHERE 
    PartitionID = @OldPartitionID AND 
    (AccessHash & @AccessHashMask) != 0
UPDATE MSSCrawlLinksLog
SET
    PartitionID = @NewPartitionID 
WHERE
    PartitionID = @OldPartitionID AND
    (AccessHash & @AccessHashMask) != 0
CREATE TABLE #DeletedDocIDs (URLID bigint)
CREATE INDEX #IX_DeletedDocIDs ON #DeletedDocIDs (URLID)
INSERT INTO #DeletedDocIDs
SELECT
    URLID
FROM
    MSSCrawlDeletedURL
WHERE
    PartitionID = @OldPartitionID AND
    (AccessHash & @AccessHashMask) != 0
UPDATE
    MSSCrawlDeletedURL
SET
    PartitionID = @NewPartitionID 
WHERE
    URLID IN (SELECT URLID FROM #DeletedDocIDs)
UPDATE MSSCrawlURLReport SET PartitionID = @NewPartitionID WHERE URLID IN (SELECT DocID FROM #DocIDs) AND IsDeleted = 0
UPDATE MSSCrawlURLReport SET PartitionID = @NewPartitionID WHERE URLID IN (SELECT URLID FROM #DeletedDocIDs) AND IsDeleted = 1
COMMIT TRANSACTION
RETURN 1
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DefragGathererIndexes' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DefragGathererIndexes
GO
CREATE PROCEDURE dbo.proc_MSS_DefragGathererIndexes
@ProcessOffline bit = 0, -- defrag in offline (locks will be hold, no queries agains the tables are possible) mode
@maxdopLevel int = 0, -- If your system is experiencing high I/O latencies setting this to may help
@DefragThreshold float = 10.0
AS
SET NOCOUNT ON
DECLARE @objectid int
DECLARE @indexid int
DECLARE @command varchar(8000)
DECLARE @baseCommand varchar(8000)
DECLARE @schemaname sysname
DECLARE @objectname sysname
DECLARE @indexname sysname
DECLARE @defragDone bit
DECLARE @currentDdbId int
DECLARE @ServerEdition int
DECLARE @EnterpriseEdition int
DECLARE @ServerVersion varchar(64)
DECLARE @Sql2008AndUp bit
DECLARE @CompressCmd varchar(64)
DECLARE @OnlineModeAvailable bit
SELECT @defragDone = 0
SELECT @currentDdbId = DB_ID()
PRINT CONVERT(nvarchar, GETDATE(), 126) + ': Defraging with maxdopLevel of: ' + CAST(@maxdopLevel as nvarchar)
PRINT CONVERT(nvarchar, GETDATE(), 126) + ': Calculating fragmentation'
-- get server version and edition
-- online defrag available only in enterprise edition
SELECT @ServerEdition = CONVERT(int, ServerProperty('EngineEdition'))
IF @ServerEdition = 3
BEGIN
    SELECT @EnterpriseEdition = 1
END
ELSE
BEGIN
    SELECT @EnterpriseEdition = 0
END
SELECT @ServerVersion = CONVERT(nvarchar(128), SERVERPROPERTY('ProductVersion'))
IF @ServerVersion LIKE N'_.%'
BEGIN
    -- version lower than 10. => SQL 2005 and lower
    SELECT @Sql2008AndUp = 0
END
ELSE
BEGIN
    -- version 10 and greater => 2008 and up
    SELECT @Sql2008AndUp = 1
END
-- use compress 
SELECT @CompressCmd = ''
IF @Sql2008AndUp = 1 AND @EnterpriseEdition = 1
BEGIN
    SELECT @CompressCmd = 'DATA_COMPRESSION = PAGE, '
END
declare @IndexesToDefrag table (objectid int, indexid int, objectname sysname)
INSERT INTO @IndexesToDefrag (objectid, indexid, objectname)
SELECT 
    i.object_id, 
    i.index_id, 
    i.name
FROM 
    sys.indexes AS i
INNER JOIN 
    sys.objects AS o
ON
    i.object_id = o.object_id
INNER JOIN 
    sys.dm_db_index_physical_stats (DB_ID(), NULL, NULL, NULL, NULL) AS ps
ON 
    ps.object_id = i.object_id AND ps.index_id = i.index_id
WHERE 
    i.index_id > 0 AND
    o.type = 'U' AND
    ps.avg_fragmentation_in_percent >= @DefragThreshold
DECLARE indexesToDefrag CURSOR FOR 
select objectid, indexid, objectname
from @IndexesToDefrag
OPEN indexesToDefrag
-- Loop through the partitions.
FETCH NEXT
FROM
    indexesToDefrag
INTO 
    @objectid, 
    @indexid,
    @indexname
WHILE @@FETCH_STATUS = 0
BEGIN
	IF @DefragThreshold = 0 OR (@indexname not like 'IX_MSSCrawlQueue%' AND @indexname not like 'IX_MSSCrawlLinks%')
	BEGIN		
        -- Lookup the name of the index
        SELECT 
            @schemaname = s.name
        FROM 
            sys.objects AS o
        JOIN 
            sys.schemas AS s
        ON
            s.schema_id = o.schema_id
        WHERE
            o.object_id = @objectid
        PRINT CONVERT(nvarchar, GETDATE(), 126) + ': Working with index: ' + @indexname
        -- Choose online/offline mode
        SELECT @OnlineModeAvailable = 1
        IF @EnterpriseEdition != 1
        BEGIN
            SELECT @OnlineModeAvailable = 0
        END
        -- Fragmentation is bad enough that it will be more efficient to rebuild the index
        SELECT @baseCommand = 
            ' ALTER INDEX ' + 
                @indexname +
            ' ON ' + 
                @schemaname + '.' + object_name(@objectid) + 
            ' REBUILD WITH (MAXDOP = ' + CAST(@maxdopLevel as nvarchar) + ', FILLFACTOR = 95, ' + @CompressCmd + 'ONLINE = '
        IF @ProcessOffline = 0 AND @OnlineModeAvailable = 1
        BEGIN
            -- Use dynamic sql so this compiles in SQL 2000
            SELECT @command =
                ' BEGIN TRY ' + 
                    @baseCommand + 'ON) ' +
                ' END TRY ' +
                ' BEGIN CATCH ' +
                    -- Indices with image-like columns can't be rebuilt online, so go offline
                    @baseCommand + 'OFF) ' +
                ' END CATCH '
        END
        ELSE
        BEGIN
            -- process offline
            SELECT @command = @baseCommand + 'OFF) '
        END
        PRINT CONVERT(nvarchar, GETDATE(), 126) + ':    Rebuilding'
        EXEC (@command)
        PRINT CONVERT(nvarchar, GETDATE(), 126) + ':    Done'
        SELECT @defragDone = 1
    END
    FETCH NEXT FROM indexesToDefrag INTO @objectid, @indexid, @indexname
END
CLOSE indexesToDefrag
DEALLOCATE indexesToDefrag
PRINT CONVERT(nvarchar, GETDATE(), 126) + ': Finished defraging indexes'
RETURN @defragDone
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_UpdateStatistics' AND type = 'P') DROP PROCEDURE dbo.proc_UpdateStatistics
GO
CREATE PROCEDURE dbo.proc_UpdateStatistics
AS
-- SQL Azure doesn't support 'sysindexes.rowcnt'
-- DELETE_SQL_AZURE_START
SET NOCOUNT ON
DECLARE @objectid int
DECLARE @indexid int
DECLARE @command varchar(8000)
DECLARE @baseCommand varchar(8000)
DECLARE @schemaname sysname
DECLARE @objectname sysname
DECLARE @statname sysname
DECLARE @indexname sysname
DECLARE @currentDdbId int
SELECT @currentDdbId = DB_ID()
PRINT CONVERT(nvarchar, GETDATE(), 126) + ': Starting'
PRINT CONVERT(nvarchar, GETDATE(), 126) + ': Updating automatically created stats on user tables'
DECLARE statsToUpdate CURSOR FORWARD_ONLY READ_ONLY FOR 
SELECT
    o.name
FROM [sys].[stats] AS s WITH (NOLOCK)
    INNER JOIN sys.objects AS o WITH (NOLOCK)
ON o.object_id = s.object_id
WHERE 
    s.auto_created = 1
    AND o.type = 'U'
    AND o.name LIKE 'MSS%'
GROUP BY o.name
-- Loop through the stats we want to update.
OPEN statsToUpdate
FETCH NEXT
FROM
    statsToUpdate
INTO 
    @objectname
WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT CONVERT(nvarchar, GETDATE(), 126) + ': updating autostats named ' + @objectname
    SET @command = N'UPDATE STATISTICS ' +  @objectname + ' WITH COLUMNS';
    EXEC (@command)
    FETCH NEXT
    FROM
        statsToUpdate
    INTO 
        @objectname
    END
CLOSE statsToUpdate
DEALLOCATE statsToUpdate
PRINT CONVERT(nvarchar, GETDATE(), 126) + ': Updating statistics on user indices'
-- Loop over each of the indices
DECLARE indexesToRestat CURSOR FORWARD_ONLY READ_ONLY FOR 
SELECT 
    i.object_id, 
    i.index_id, 
    i.name,
    o.name
FROM 
    sys.indexes AS i WITH (NOLOCK)
INNER JOIN 
    sys.objects AS o WITH (NOLOCK)
ON
    i.object_id = o.object_id
INNER JOIN
    sysindexes AS si WITH (NOLOCK)
ON
    i.object_id = si.id AND
    si.indid=i.index_id
WHERE 
    i.index_id > 0 AND
    o.type = 'U' AND
    si.rowmodctr > 0 AND
    si.rowcnt > 0 AND
    (CAST(si.rowmodctr AS bigint) * 100) / (si.rowcnt + 1) > 1 AND
    o.name LIKE 'MSS%'
OPEN indexesToRestat
-- Loop through the partitions.
FETCH NEXT
FROM
    indexesToRestat
INTO 
    @objectid, 
    @indexid,
    @indexname,
    @objectname
WHILE @@FETCH_STATUS = 0
BEGIN
    -- Lookup the name of the index
    SELECT 
        @schemaname = s.name
    FROM 
        sys.objects AS o
    JOIN 
        sys.schemas AS s
    ON
        s.schema_id = o.schema_id
    WHERE
        o.object_id = @objectid
    PRINT CONVERT(nvarchar, GETDATE(), 126) + ': Statistics for ' + @schemaname + '.' + @indexname + ' are now being updated with default sampling.'
    SELECT @command = 
        ' UPDATE STATISTICS ' +
            @schemaname + '.' + object_name(@objectid) + ' ' + @indexname +
        ' WITH INDEX ' 
    PRINT CONVERT(nvarchar, GETDATE(), 126) + ': Rebuilding'
    EXEC (@command)
    PRINT CONVERT(nvarchar, GETDATE(), 126) + ': Done'
    FETCH NEXT FROM indexesToRestat INTO @objectid, @indexid, @indexname, @objectname
END
CLOSE indexesToRestat
DEALLOCATE indexesToRestat
PRINT CONVERT(nvarchar, GETDATE(), 126) + ': Done updating statistics'
RETURN 0
-- DELETE_SQL_AZURE_END
GO
IF SERVERPROPERTY('EngineEdition') <> 5
BEGIN
    -- SQL Azure doesn't support turning on/off statistics
    DECLARE @EnableStatsCmd nvarchar(512)
    SET @EnableStatsCmd = 'ALTER DATABASE [' + DB_NAME() + '] SET AUTO_CREATE_STATISTICS ON WITH NO_WAIT '
    + 'ALTER DATABASE [' + DB_NAME() + '] SET AUTO_UPDATE_STATISTICS ON WITH NO_WAIT '
    EXEC (@EnableStatsCmd)
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetPartitions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetPartitions
GO
CREATE PROCEDURE dbo.proc_MSS_GetPartitions
AS
SELECT
    PartitionID,
    COUNT(*) as PartitionSizeInDocs
FROM
    MSSCrawlURL a WITH (NOLOCK)
GROUP BY
    PartitionID
ORDER BY 
    PartitionSizeInDocs DESC
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetContentSourceIDsForPartition' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetContentSourceIDsForPartition
GO
CREATE PROCEDURE dbo.proc_MSS_GetContentSourceIDsForPartition
    @PartitionID int
AS
SELECT
    DISTINCT ContentSourceID
FROM
    MSSCrawlURL WITH (NOLOCK)
WHERE
    PartitionID = @PartitionID
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetContentSourceIDs' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetContentSourceIDs
GO
CREATE PROCEDURE dbo.proc_MSS_GetContentSourceIDs
AS
SELECT
    DISTINCT ContentSourceID
FROM
    MSSCrawlURL WITH (NOLOCK)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetUsedErrorIDs' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetUsedErrorIDs
GO
CREATE PROCEDURE dbo.proc_MSS_GetUsedErrorIDs
AS
SELECT
    DISTINCT ErrorID
FROM
    MSSCrawlURLReport WITH(NOLOCK, INDEX=IX_MSSCrawlURLReport_ErrorID, FORCESEEK)
WHERE
    ErrorID != 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetHostStatistics' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetHostStatistics
GO
CREATE PROCEDURE dbo.proc_MSS_GetHostStatistics
AS
SELECT
    HostID,
    SuccessCount,
    ErrorCount,
    WarningCount,
    DeleteCount,
    LevelHighErrorCount
FROM
    MSSCrawlHostList WITH (NOLOCK)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetHostStatisticsByID' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetHostStatisticsByID
GO
CREATE PROCEDURE dbo.proc_MSS_GetHostStatisticsByID
    @HostIDList NVARCHAR(MAX)
AS
SET NOCOUNT ON
DECLARE @Command NVARCHAR(MAX);
SET @Command = '
SELECT
    HostID,
    SuccessCount,
    ErrorCount,
    WarningCount,
    DeleteCount,
    LevelHighErrorCount
FROM
    MSSCrawlHostList WITH (NOLOCK)
WHERE
    HostID IN (' + @HostIDList + ')'
EXEC sp_executesql @Command
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawlErrorCounts' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawlErrorCounts
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawlErrorCounts
    @HostID int,
    @ContentSourceID int
AS
DECLARE @Command NVARCHAR(500)
SET @Command = '
SELECT
    COUNT(*) AS ErrorCount,
    ErrorID '
IF(@HostID >= 0)
BEGIN
    SET @Command = @Command + ' FROM TVF_MSSCrawlURLReport_HostID_Nolock(@ParamHostID) WHERE ErrorID != 0 '
    IF(@ContentSourceID >= 0)
    BEGIN
        SET @Command = @Command + ' AND ContentSourceID = @ParamContentSourceID '
    END
END
ELSE
BEGIN
    IF(@ContentSourceID >= 0)
    BEGIN    
        SET @Command = @Command + ' FROM TVF_MSSCrawlURLReport_ContentSourceID_Nolock(@ParamContentSourceID) WHERE ErrorID != 0 '
    END
    ELSE
    BEGIN
        SET @Command = @Command + ' FROM MSSCrawlURLReport WITH(NOLOCK) WHERE ErrorID != 0 '
    END
END
SET @Command = @Command + ' AND ErrorLevel = 2 GROUP BY ErrorID ORDER BY ErrorCount DESC'
EXEC sp_executesql 
    @Command,
    N'@ParamHostID int, @ParamContentSourceID int',
    @ParamHostID = @HostID,
    @ParamContentSourceID = @ContentSourceID
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledURLs' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledURLs
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledURLs
    @GetCountOnly bit,
    @MaximumRows int,
    @Url NVARCHAR(450) = null,
    @IsLike bit = 1,
    @HostID int = -1,
    @ContentSourceID int = -1,
    @ErrorID int = -1,
    @ErrorLevel int = -1,
    @MinimumTimeStamp datetime = null,
    @MaximumTimeStamp datetime = null,
    @TenantID uniqueidentifier = null,
    @LogLevel int = null,
    @IsDeleted int = null,
    @OrderByLastRepositoryModifiedTime bit = 0
AS
SET ROWCOUNT @MaximumRows
DECLARE @Select nvarchar(500) = ''
DECLARE @From nvarchar(500) = ''
DECLARE @Where nvarchar(2000) = ''
DECLARE @OrderBy nvarchar(50) = ''
DECLARE @Command nvarchar(4000) = ''
DECLARE @ERRORLEVEL_SUCCESS tinyint SET @ERRORLEVEL_SUCCESS = 0 DECLARE @ERRORLEVEL_WARNING tinyint SET @ERRORLEVEL_WARNING = 1 DECLARE @ERRORLEVEL_ERROR tinyint SET @ERRORLEVEL_ERROR = 2
IF(@GetCountOnly = 1)
BEGIN
    SET @Select = 'SELECT COUNT(URLID) AS DocumentCount'
END
ELSE
BEGIN
    SET @Select = 'SELECT TOP ' + CAST(@MaximumRows as NVARCHAR)
    SET @Select = @Select + '
        PartitionID,
        URLID,
        DisplayURL + ISNULL(DisplayUrlTail, '''') AS FullUrl,
        ContentSourceID,
        HostID,
        TimeStamp,
        ErrorID,
        IsDeleted,
        LogLevel,
        DeleteReason,
        ExclusionReason,
        ErrorDesc,
        ErrorLevel,
        LastRepositoryModifiedTime '
END
SET @Where = @Where + ' WHERE IsCommitted = 1 '
IF (@Url != '')
BEGIN
    IF (@IsLike = 1)            SET @From = @From + ' FROM TVF_MSSCrawlURLReport_DisplayURLLike_Nolock(@ParamURL) '
    ELSE                        SET @From = @From + ' FROM TVF_MSSCrawlURLReport_DisplayURL_Nolock(@ParamURL) '
    IF (@HostID > -1)           SET @Where = @Where + ' AND HostID = @ParamHostID '
    IF (@ContentSourceID > -1)  SET @Where = @Where + ' AND ContentSourceID = @ParamContentSourceID '
    IF (@ErrorID > -1)          SET @Where = @Where + ' AND ErrorId = @ParamErrorID '
    IF (@OrderByLastRepositoryModifiedTime = 1)      SET @Where = @Where + ' AND LastRepositoryModifiedTime != 0 AND LastRepositoryModifiedTime IS NOT NULL AND ErrorLevel != ' + CAST(@ERRORLEVEL_ERROR as varchar)
    IF (@GetCountOnly = 0)
    BEGIN
        IF (@OrderByLastRepositoryModifiedTime = 0)  SET @OrderBy = @OrderBy + ' ORDER BY DisplayUrl ASC '
        ELSE                                         SET @OrderBy = @OrderBy + ' ORDER BY LastRepositoryModifiedTime DESC '
    END
END
ELSE IF (@HostID > -1)
BEGIN
                                SET @From = @From + ' FROM TVF_MSSCrawlURLReport_HostID_Nolock(@ParamHostID) '
    IF (@ContentSourceID > -1)  SET @Where = @Where + ' AND ContentSourceID = @ParamContentSourceID '
    IF (@ErrorID > -1)          SET @Where = @Where + ' AND ErrorId = @ParamErrorID '
    IF (@GetCountOnly = 0)      SET @OrderBy = @OrderBy + ' ORDER BY TimeStamp DESC '
END
ELSE IF (@ContentSourceID > -1)
BEGIN
                                SET @From = @From + ' FROM TVF_MSSCrawlURLReport_ContentSourceID_Nolock(@ParamContentSourceID) '
    IF (@ErrorID > -1)          SET @Where = @Where + ' AND ErrorId = @ParamErrorID '
    IF (@GetCountOnly = 0)      SET @OrderBy = @OrderBy + ' ORDER BY TimeStamp DESC '
END
ELSE IF (@ErrorID > -1)
BEGIN
                                SET @From = @From + ' FROM TVF_MSSCrawlURLReport_ErrorID_Nolock(@ParamErrorID) '
    IF (@GetCountOnly = 0)      SET @OrderBy = @OrderBy + ' ORDER BY TimeStamp DESC '
END
ELSE
BEGIN
                                SET @From = @From + ' FROM MSSCrawlURLReport WITH (NOLOCK) '
    IF (@GetCountOnly = 0)      SET @OrderBy = @OrderBy + ' ORDER BY TimeStamp DESC '
END
IF (@MinimumTimeStamp IS NOT NULL) SET @Where = @Where + ' AND TimeStamp >= @ParamMinimumTimeStamp '
IF (@MaximumTimeStamp IS NOT NULL) SET @Where = @Where + ' AND TimeStamp <= @ParamMaximumTimeStamp '
IF (@TenantID IS NOT NULL) SET @Where = @Where + ' AND TenantID = @ParamTenantID '
IF (@ErrorLevel > -1)
BEGIN
    SET @Where = @Where + ' AND ErrorLevel = ' + CAST(@ErrorLevel AS varchar)
END
IF (@LogLevel IS NOT NULL AND @LogLevel > -1)
BEGIN
    SET @Where = @Where + ' AND LogLevel = ' + CAST(@LogLevel AS varchar)
END
IF (@IsDeleted IS NOT NULL AND @IsDeleted > -1)
BEGIN
    SET @Where = @Where + ' AND IsDeleted = ' +  CAST(@IsDeleted AS varchar)
END
SET @Command = @Select + @From + @Where + @OrderBy
EXEC sp_executesql
    @Command,
    N'@ParamURL nvarchar(450), @ParamHostID int, @ParamContentSourceID int, @ParamErrorID int, @ParamMinimumTimeStamp DateTime, @ParamMaximumTimeStamp DateTime, @ParamTenantID uniqueidentifier',
    @ParamURL = @Url,
    @ParamHostID = @HostID,
    @ParamContentSourceID = @ContentSourceID,
    @ParamErrorID = @ErrorID,
    @ParamMinimumTimeStamp = @MinimumTimeStamp,
    @ParamMaximumTimeStamp = @MaximumTimeStamp,
    @ParamTenantID = @TenantID
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_CheckIfItemRemoved' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_CheckIfItemRemoved
GO
CREATE PROCEDURE dbo.proc_MSS_CheckIfItemRemoved
    @DocID INT,
    @DeletedErrorID INT
AS
    IF EXISTS ( SELECT TOP 1 1 FROM TVF_MSSCrawlURL_DocID(@DocID) WHERE ErrorID != @DeletedErrorID )
        RETURN 0
    ELSE
        RETURN 1
GO
-- DELETE_SQL_AZURE_START
EXEC proc_MSS_DefragGathererIndexes 0, 0, 0
GO
-- DELETE_SQL_AZURE_END
go
