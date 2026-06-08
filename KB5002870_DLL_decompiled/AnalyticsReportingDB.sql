-- This file was machine generated on __DATE__ __TIME__
/*
	Copyright (c) Microsoft Corporation.  All rights reserved.
*/
--
--  File: AnalyticsReportingDB.sql
--
--  Defines the SQL schema for the Analytics Reporting database
--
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
--DELETE_SQL_AZURE_START
IF (SERVERPROPERTY('EngineEdition') != 5)
Begin
Declare @nonAzureSupportedCommand nvarchar(max)
Set @nonAzureSupportedCommand = 'IF (SELECT value FROM sys.configurations WHERE name = ''max degree of parallelism'') <> 1
BEGIN
    exec sp_configure ''show advanced options'', 1;
    RECONFIGURE WITH OVERRIDE;
    exec sp_configure ''max degree of parallelism'', 1;
    RECONFIGURE WITH OVERRIDE;
END'
exec (@nonAzureSupportedCommand)
End
--DELETE_SQL_AZURE_END
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_ScaleOutInsertAnalyticsItemData' + N']') AND type = 'P') DROP PROCEDURE [dbo].[proc_ScaleOutInsertAnalyticsItemData]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_ScaleOutInsertSearchReportsData' + N']') AND type = 'P') DROP PROCEDURE [dbo].[proc_ScaleOutInsertSearchReportsData]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_ScaleOutInsertRecsItemData' + N']') AND type = 'P') DROP PROCEDURE [dbo].[proc_ScaleOutInsertRecsItemData]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_ScaleOutInsertTenantSettings' + N']') AND type = 'P') DROP PROCEDURE [dbo].[proc_ScaleOutInsertTenantSettings]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_ScaleOutInsertPendingDelete' + N']') AND type = 'P') DROP PROCEDURE [dbo].[proc_ScaleOutInsertPendingDelete]
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.types WHERE name='tvpScaleOutInsertAnalyticsItemData')
DROP TYPE [dbo].[tvpScaleOutInsertAnalyticsItemData]
GO
CREATE TYPE [dbo].[tvpScaleOutInsertAnalyticsItemData] AS TABLE (
    [PartitionId] varbinary(32),
    [EventType] int,
    [ScopeId] uniqueidentifier,
    [AggregationLevel] int,
    [ItemUri] nvarchar(4000),
    [ItemHash] int,
    [LastProcessingTime] datetime,
    [LastProcessingHitsCount] int,
    [TotalHitsCount] int,
    [LastProcessingUUsCount] int,
    [TotalUUsCount] int,
    [Day00Hits] int,
    [Day00UUs] int,
    [Day01Hits] int,
    [Day01UUs] int,
    [Day02Hits] int,
    [Day02UUs] int,
    [Day03Hits] int,
    [Day03UUs] int,
    [Day04Hits] int,
    [Day04UUs] int,
    [Day05Hits] int,
    [Day05UUs] int,
    [Day06Hits] int,
    [Day06UUs] int,
    [Day07Hits] int,
    [Day07UUs] int,
    [Day08Hits] int,
    [Day08UUs] int,
    [Day09Hits] int,
    [Day09UUs] int,
    [Day10Hits] int,
    [Day10UUs] int,
    [Day11Hits] int,
    [Day11UUs] int,
    [Day12Hits] int,
    [Day12UUs] int,
    [Day13Hits] int,
    [Day13UUs] int,
    [Day14Hits] int,
    [Day14UUs] int,
    [Month00Hits] int,
    [Month00UUs] int,
    [Month01Hits] int,
    [Month01UUs] int,
    [Month02Hits] int,
    [Month02UUs] int,
    [Month03Hits] int,
    [Month03UUs] int,
    [Month04Hits] int,
    [Month04UUs] int,
    [Month05Hits] int,
    [Month05UUs] int,
    [Month06Hits] int,
    [Month06UUs] int,
    [Month07Hits] int,
    [Month07UUs] int,
    [Month08Hits] int,
    [Month08UUs] int,
    [Month09Hits] int,
    [Month09UUs] int,
    [Month10Hits] int,
    [Month10UUs] int,
    [Month11Hits] int,
    [Month11UUs] int,
    [Month12Hits] int,
    [Month12UUs] int,
    [Month13Hits] int,
    [Month13UUs] int,
    [Month14Hits] int,
    [Month14UUs] int,
    [Month15Hits] int,
    [Month15UUs] int,
    [Month16Hits] int,
    [Month16UUs] int,
    [Month17Hits] int,
    [Month17UUs] int,
    [Month18Hits] int,
    [Month18UUs] int,
    [Month19Hits] int,
    [Month19UUs] int,
    [Month20Hits] int,
    [Month20UUs] int,
    [Month21Hits] int,
    [Month21UUs] int,
    [Month22Hits] int,
    [Month22UUs] int,
    [Month23Hits] int,
    [Month23UUs] int,
    [Month24Hits] int,
    [Month24UUs] int,
    [Month25Hits] int,
    [Month25UUs] int,
    [Month26Hits] int,
    [Month26UUs] int,
    [Month27Hits] int,
    [Month27UUs] int,
    [Month28Hits] int,
    [Month28UUs] int,
    [Month29Hits] int,
    [Month29UUs] int,
    [Month30Hits] int,
    [Month30UUs] int,
    [Month31Hits] int,
    [Month31UUs] int,
    [Month32Hits] int,
    [Month32UUs] int,
    [Month33Hits] int,
    [Month33UUs] int,
    [Month34Hits] int,
    [Month34UUs] int,
    [Month35Hits] int,
    [Month35UUs] int,
    [Month36Hits] int,
    [Month36UUs] int
)
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.types WHERE name='tvpScaleOutInsertSearchReportsData')
DROP TYPE [dbo].[tvpScaleOutInsertSearchReportsData]
GO
CREATE TYPE [dbo].[tvpScaleOutInsertSearchReportsData] AS TABLE (
    [PartitionId] varbinary(32),
    [ReportType] int,
    [ScopeId] uniqueidentifier,
    [ItemUri] nvarchar(4000),
    [ItemHash] int,
    [LastProcessingTime] datetime,
    [LastProcessingHitsCount] int,
    [TotalHitsCount] int,
    [Day00Hits] int,
    [Day00UUs] int,
    [Day01Hits] int,
    [Day01UUs] int,
    [Day02Hits] int,
    [Day02UUs] int,
    [Day03Hits] int,
    [Day03UUs] int,
    [Day04Hits] int,
    [Day04UUs] int,
    [Day05Hits] int,
    [Day05UUs] int,
    [Day06Hits] int,
    [Day06UUs] int,
    [Day07Hits] int,
    [Day07UUs] int,
    [Day08Hits] int,
    [Day08UUs] int,
    [Day09Hits] int,
    [Day09UUs] int,
    [Day10Hits] int,
    [Day10UUs] int,
    [Day11Hits] int,
    [Day11UUs] int,
    [Day12Hits] int,
    [Day12UUs] int,
    [Day13Hits] int,
    [Day13UUs] int,
    [Day14Hits] int,
    [Day14UUs] int,
    [Month00Hits] int,
    [Month00UUs] int,
    [Month01Hits] int,
    [Month01UUs] int,
    [Month02Hits] int,
    [Month02UUs] int,
    [Month03Hits] int,
    [Month03UUs] int,
    [Month04Hits] int,
    [Month04UUs] int,
    [Month05Hits] int,
    [Month05UUs] int,
    [Month06Hits] int,
    [Month06UUs] int,
    [Month07Hits] int,
    [Month07UUs] int,
    [Month08Hits] int,
    [Month08UUs] int,
    [Month09Hits] int,
    [Month09UUs] int,
    [Month10Hits] int,
    [Month10UUs] int,
    [Month11Hits] int,
    [Month11UUs] int,
    [Month12Hits] int,
    [Month12UUs] int,
    [Month13Hits] int,
    [Month13UUs] int,
    [Month14Hits] int,
    [Month14UUs] int,
    [Month15Hits] int,
    [Month15UUs] int
)
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.types WHERE name='tvpScaleOutInsertRecsItemData')
DROP TYPE [dbo].[tvpScaleOutInsertRecsItemData]
GO
CREATE TYPE [dbo].[tvpScaleOutInsertRecsItemData] AS TABLE (
    [PartitionId] varbinary(32),
    [ItemUri] nvarchar(4000),
    [ItemHash] int,
    [LastProcessingTime] datetime,
    [RecsData] varbinary(8000)
)
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.types WHERE name='tvpScaleOutInsertTenantSettings')
DROP TYPE [dbo].[tvpScaleOutInsertTenantSettings]
GO
CREATE TYPE [dbo].[tvpScaleOutInsertTenantSettings] AS TABLE (
    [PartitionId] varbinary(32),
    [EventTypeDefinitions] varbinary(8000),
    [Options] int,
    [Filters] varbinary(8000),
    [LastUpdateTime] datetime,
    [Version] int
)
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.types WHERE name='tvpScaleOutInsertPendingDelete')
DROP TYPE [dbo].[tvpScaleOutInsertPendingDelete]
GO
CREATE TYPE [dbo].[tvpScaleOutInsertPendingDelete] AS TABLE (
    [PartitionId] varbinary(32),
    [DeleteScope] int,
    [EventType] int,
    [LastUpdateTime] datetime
)
GO
--------------------------------------------------
--SqlSchema GenerateTables
--------------------------------------------------
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[DataRange]') AND TYPE_DESC=N'USER_TABLE')
BEGIN
CREATE TABLE [dbo].[DataRange]
(
    [ScaleOutDatabaseId] uniqueidentifier NOT NULL,
    [RangeStart] varbinary(32) NULL,
    [RangeEnd] varbinary(32) NULL,
    [LowerSubRangePoint] varbinary(32) NULL,
    [LowerSubRangeMode] tinyint NULL,
    [UpperSubRangePoint] varbinary(32) NULL,
    [UpperSubRangeMode] tinyint NULL
)
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[ScaleOutLog]') AND TYPE_DESC=N'USER_TABLE')
BEGIN
CREATE TABLE [dbo].[ScaleOutLog]
(
    [MinorActionType] tinyint NOT NULL,
    [MajorActionType] tinyint NOT NULL,
    [CorrelationId] uniqueidentifier NOT NULL,
    [SubRangePoint] varbinary(32) NULL,
    [RangeLimitPoint] varbinary(32) NULL,
    [TimeStarted] datetime NOT NULL,
    [Details] nvarchar(max) NULL,
    [TimeCompleted] datetime NOT NULL
)
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[AnalyticsItemData]') AND TYPE_DESC=N'USER_TABLE')
BEGIN
CREATE TABLE [dbo].[AnalyticsItemData]
(
    [PartitionId] varbinary(32) NOT NULL,
    [EventType] int NOT NULL,
    [ScopeId] uniqueidentifier NULL,
    [AggregationLevel] int NOT NULL,
    [ItemUri] nvarchar(4000) NULL,
    [ItemHash] int NOT NULL,
    [LastProcessingTime] datetime NOT NULL,
    [LastProcessingHitsCount] int NOT NULL,
    [TotalHitsCount] int NOT NULL,
    [LastProcessingUUsCount] int NOT NULL,
    [TotalUUsCount] int NOT NULL,
    [Day00Hits] int NULL,
    [Day00UUs] int NULL,
    [Day01Hits] int NULL,
    [Day01UUs] int NULL,
    [Day02Hits] int NULL,
    [Day02UUs] int NULL,
    [Day03Hits] int NULL,
    [Day03UUs] int NULL,
    [Day04Hits] int NULL,
    [Day04UUs] int NULL,
    [Day05Hits] int NULL,
    [Day05UUs] int NULL,
    [Day06Hits] int NULL,
    [Day06UUs] int NULL,
    [Day07Hits] int NULL,
    [Day07UUs] int NULL,
    [Day08Hits] int NULL,
    [Day08UUs] int NULL,
    [Day09Hits] int NULL,
    [Day09UUs] int NULL,
    [Day10Hits] int NULL,
    [Day10UUs] int NULL,
    [Day11Hits] int NULL,
    [Day11UUs] int NULL,
    [Day12Hits] int NULL,
    [Day12UUs] int NULL,
    [Day13Hits] int NULL,
    [Day13UUs] int NULL,
    [Day14Hits] int NULL,
    [Day14UUs] int NULL,
    [Month00Hits] int SPARSE NULL,
    [Month00UUs] int SPARSE NULL,
    [Month01Hits] int SPARSE NULL,
    [Month01UUs] int SPARSE NULL,
    [Month02Hits] int SPARSE NULL,
    [Month02UUs] int SPARSE NULL,
    [Month03Hits] int SPARSE NULL,
    [Month03UUs] int SPARSE NULL,
    [Month04Hits] int SPARSE NULL,
    [Month04UUs] int SPARSE NULL,
    [Month05Hits] int SPARSE NULL,
    [Month05UUs] int SPARSE NULL,
    [Month06Hits] int SPARSE NULL,
    [Month06UUs] int SPARSE NULL,
    [Month07Hits] int SPARSE NULL,
    [Month07UUs] int SPARSE NULL,
    [Month08Hits] int SPARSE NULL,
    [Month08UUs] int SPARSE NULL,
    [Month09Hits] int SPARSE NULL,
    [Month09UUs] int SPARSE NULL,
    [Month10Hits] int SPARSE NULL,
    [Month10UUs] int SPARSE NULL,
    [Month11Hits] int SPARSE NULL,
    [Month11UUs] int SPARSE NULL,
    [Month12Hits] int SPARSE NULL,
    [Month12UUs] int SPARSE NULL,
    [Month13Hits] int SPARSE NULL,
    [Month13UUs] int SPARSE NULL,
    [Month14Hits] int SPARSE NULL,
    [Month14UUs] int SPARSE NULL,
    [Month15Hits] int SPARSE NULL,
    [Month15UUs] int SPARSE NULL,
    [Month16Hits] int SPARSE NULL,
    [Month16UUs] int SPARSE NULL,
    [Month17Hits] int SPARSE NULL,
    [Month17UUs] int SPARSE NULL,
    [Month18Hits] int SPARSE NULL,
    [Month18UUs] int SPARSE NULL,
    [Month19Hits] int SPARSE NULL,
    [Month19UUs] int SPARSE NULL,
    [Month20Hits] int SPARSE NULL,
    [Month20UUs] int SPARSE NULL,
    [Month21Hits] int SPARSE NULL,
    [Month21UUs] int SPARSE NULL,
    [Month22Hits] int SPARSE NULL,
    [Month22UUs] int SPARSE NULL,
    [Month23Hits] int SPARSE NULL,
    [Month23UUs] int SPARSE NULL,
    [Month24Hits] int SPARSE NULL,
    [Month24UUs] int SPARSE NULL,
    [Month25Hits] int SPARSE NULL,
    [Month25UUs] int SPARSE NULL,
    [Month26Hits] int SPARSE NULL,
    [Month26UUs] int SPARSE NULL,
    [Month27Hits] int SPARSE NULL,
    [Month27UUs] int SPARSE NULL,
    [Month28Hits] int SPARSE NULL,
    [Month28UUs] int SPARSE NULL,
    [Month29Hits] int SPARSE NULL,
    [Month29UUs] int SPARSE NULL,
    [Month30Hits] int SPARSE NULL,
    [Month30UUs] int SPARSE NULL,
    [Month31Hits] int SPARSE NULL,
    [Month31UUs] int SPARSE NULL,
    [Month32Hits] int SPARSE NULL,
    [Month32UUs] int SPARSE NULL,
    [Month33Hits] int SPARSE NULL,
    [Month33UUs] int SPARSE NULL,
    [Month34Hits] int SPARSE NULL,
    [Month34UUs] int SPARSE NULL,
    [Month35Hits] int SPARSE NULL,
    [Month35UUs] int SPARSE NULL,
    [Month36Hits] int SPARSE NULL,
    [Month36UUs] int SPARSE NULL
)
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[RecsItemData]') AND TYPE_DESC=N'USER_TABLE')
BEGIN
CREATE TABLE [dbo].[RecsItemData]
(
    [PartitionId] varbinary(32) NOT NULL,
    [ItemUri] nvarchar(4000) NULL,
    [ItemHash] int NOT NULL,
    [LastProcessingTime] datetime NOT NULL,
    [RecsData] varbinary(8000) NULL
)
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[SearchReportsData]') AND TYPE_DESC=N'USER_TABLE')
BEGIN
CREATE TABLE [dbo].[SearchReportsData]
(
    [PartitionId] varbinary(32) NOT NULL,
    [ReportType] int NOT NULL,
    [ScopeId] uniqueidentifier NULL,
    [ItemUri] nvarchar(4000) NULL,
    [ItemHash] int NOT NULL,
    [LastProcessingTime] datetime NOT NULL,
    [LastProcessingHitsCount] int NOT NULL,
    [TotalHitsCount] int NOT NULL,
    [Day00Hits] int NULL,
    [Day00UUs] int NULL,
    [Day01Hits] int NULL,
    [Day01UUs] int NULL,
    [Day02Hits] int NULL,
    [Day02UUs] int NULL,
    [Day03Hits] int NULL,
    [Day03UUs] int NULL,
    [Day04Hits] int NULL,
    [Day04UUs] int NULL,
    [Day05Hits] int NULL,
    [Day05UUs] int NULL,
    [Day06Hits] int NULL,
    [Day06UUs] int NULL,
    [Day07Hits] int NULL,
    [Day07UUs] int NULL,
    [Day08Hits] int NULL,
    [Day08UUs] int NULL,
    [Day09Hits] int NULL,
    [Day09UUs] int NULL,
    [Day10Hits] int NULL,
    [Day10UUs] int NULL,
    [Day11Hits] int NULL,
    [Day11UUs] int NULL,
    [Day12Hits] int NULL,
    [Day12UUs] int NULL,
    [Day13Hits] int NULL,
    [Day13UUs] int NULL,
    [Day14Hits] int NULL,
    [Day14UUs] int NULL,
    [Month00Hits] int SPARSE NULL,
    [Month00UUs] int SPARSE NULL,
    [Month01Hits] int SPARSE NULL,
    [Month01UUs] int SPARSE NULL,
    [Month02Hits] int SPARSE NULL,
    [Month02UUs] int SPARSE NULL,
    [Month03Hits] int SPARSE NULL,
    [Month03UUs] int SPARSE NULL,
    [Month04Hits] int SPARSE NULL,
    [Month04UUs] int SPARSE NULL,
    [Month05Hits] int SPARSE NULL,
    [Month05UUs] int SPARSE NULL,
    [Month06Hits] int SPARSE NULL,
    [Month06UUs] int SPARSE NULL,
    [Month07Hits] int SPARSE NULL,
    [Month07UUs] int SPARSE NULL,
    [Month08Hits] int SPARSE NULL,
    [Month08UUs] int SPARSE NULL,
    [Month09Hits] int SPARSE NULL,
    [Month09UUs] int SPARSE NULL,
    [Month10Hits] int SPARSE NULL,
    [Month10UUs] int SPARSE NULL,
    [Month11Hits] int SPARSE NULL,
    [Month11UUs] int SPARSE NULL,
    [Month12Hits] int SPARSE NULL,
    [Month12UUs] int SPARSE NULL,
    [Month13Hits] int SPARSE NULL,
    [Month13UUs] int SPARSE NULL,
    [Month14Hits] int SPARSE NULL,
    [Month14UUs] int SPARSE NULL,
    [Month15Hits] int SPARSE NULL,
    [Month15UUs] int SPARSE NULL
)
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[TenantSettings]') AND TYPE_DESC=N'USER_TABLE')
BEGIN
CREATE TABLE [dbo].[TenantSettings]
(
    [PartitionId] varbinary(32) NOT NULL,
    [EventTypeDefinitions] varbinary(8000) NULL,
    [Options] int NULL,
    [Filters] varbinary(8000) NULL,
    [LastUpdateTime] datetime NOT NULL,
    [Version] int NOT NULL
)
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.tables WHERE object_id = object_id(N'[dbo].[PendingDelete]') AND TYPE_DESC=N'USER_TABLE')
BEGIN
CREATE TABLE [dbo].[PendingDelete]
(
    [PartitionId] varbinary(32) NOT NULL,
    [DeleteScope] int NOT NULL,
    [EventType] int NOT NULL,
    [LastUpdateTime] datetime NOT NULL
)
END
GO
--------------------------------------------------
--SqlSchema GenerateTableOptions
--------------------------------------------------
ALTER TABLE [dbo].[DataRange] SET(LOCK_ESCALATION = DISABLE)
GO
ALTER TABLE [dbo].[ScaleOutLog] SET(LOCK_ESCALATION = DISABLE)
GO
EXEC sp_tableoption N'[dbo].[ScaleOutLog]','large value types out of row','OFF'
GO
ALTER TABLE [dbo].[AnalyticsItemData] SET(LOCK_ESCALATION = DISABLE)
GO
ALTER TABLE [dbo].[RecsItemData] SET(LOCK_ESCALATION = DISABLE)
GO
ALTER TABLE [dbo].[SearchReportsData] SET(LOCK_ESCALATION = DISABLE)
GO
ALTER TABLE [dbo].[TenantSettings] SET(LOCK_ESCALATION = DISABLE)
GO
ALTER TABLE [dbo].[PendingDelete] SET(LOCK_ESCALATION = DISABLE)
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[DataRange]') AND name = 'DataRange_RangeStart')
BEGIN
    CREATE UNIQUE CLUSTERED INDEX [DataRange_RangeStart] ON [dbo].[DataRange] ([RangeStart]) 
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[ScaleOutLog]') AND name = 'ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType')
BEGIN
    CREATE UNIQUE CLUSTERED INDEX [ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType] ON [dbo].[ScaleOutLog] ([MajorActionType], [CorrelationId], [RangeLimitPoint], [MinorActionType]) 
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[AnalyticsItemData]') AND name = 'IX_AnalyticsItemData_ItemHash')
BEGIN
    CREATE CLUSTERED INDEX [IX_AnalyticsItemData_ItemHash] ON [dbo].[AnalyticsItemData] ([PartitionId], [EventType], [ItemHash]) 
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[AnalyticsItemData]') AND name = 'IX_AnalyticsItemData_LastProcessingTime')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AnalyticsItemData_LastProcessingTime] ON [dbo].[AnalyticsItemData] ([AggregationLevel], [EventType], [LastProcessingTime]) 
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[RecsItemData]') AND name = 'IX_RecsItemData_ItemHash')
BEGIN
    CREATE CLUSTERED INDEX [IX_RecsItemData_ItemHash] ON [dbo].[RecsItemData] ([PartitionId], [ItemHash]) 
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[RecsItemData]') AND name = 'IX_RecsItemData_LastProcessingTime')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_RecsItemData_LastProcessingTime] ON [dbo].[RecsItemData] ([LastProcessingTime]) 
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[SearchReportsData]') AND name = 'IX_SearchReportsData_ItemHash')
BEGIN
    CREATE CLUSTERED INDEX [IX_SearchReportsData_ItemHash] ON [dbo].[SearchReportsData] ([PartitionId], [ReportType], [ItemHash]) 
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[SearchReportsData]') AND name = 'IX_SearchReportsData_LastProcessingTime')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_SearchReportsData_LastProcessingTime] ON [dbo].[SearchReportsData] ([PartitionId], [ReportType], [LastProcessingTime]) 
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[SearchReportsData]') AND name = 'IX_SearchReportsData_Expiration_LastProcessingTime')
BEGIN
    CREATE NONCLUSTERED INDEX [IX_SearchReportsData_Expiration_LastProcessingTime] ON [dbo].[SearchReportsData] ([LastProcessingTime]) 
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.key_constraints WHERE object_id = object_id(N'[dbo].[IX_TenantSettings_CI]'))
BEGIN
    ALTER TABLE [dbo].[TenantSettings] ADD CONSTRAINT [IX_TenantSettings_CI] PRIMARY KEY CLUSTERED ([PartitionId])
END
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[PendingDelete]') AND name = 'IX_PendingDelete_CI')
BEGIN
    CREATE CLUSTERED INDEX [IX_PendingDelete_CI] ON [dbo].[PendingDelete] ([PartitionId]) 
END
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_DataRange_RangeStart]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_DataRange_RangeStart]
GO
CREATE FUNCTION [dbo].[TVF_DataRange_RangeStart]
(
    @RangeStart varbinary(32)
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[DataRange] WITH (INDEX=DataRange_RangeStart)
    WHERE
        ((@RangeStart IS NULL AND RangeStart IS NULL) OR @RangeStart=RangeStart)
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_ScaleOutLog_MajorActionType]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_ScaleOutLog_MajorActionType]
GO
CREATE FUNCTION [dbo].[TVF_ScaleOutLog_MajorActionType]
(
    @MajorActionType tinyint
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[ScaleOutLog] WITH (INDEX=ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType)
    WHERE
        MajorActionType = @MajorActionType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_ScaleOutLog_MajorActionType_CorrelationId]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_ScaleOutLog_MajorActionType_CorrelationId]
GO
CREATE FUNCTION [dbo].[TVF_ScaleOutLog_MajorActionType_CorrelationId]
(
    @MajorActionType tinyint,
    @CorrelationId uniqueidentifier
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[ScaleOutLog] WITH (INDEX=ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType)
    WHERE
        MajorActionType = @MajorActionType AND
        CorrelationId = @CorrelationId
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint]
GO
CREATE FUNCTION [dbo].[TVF_ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint]
(
    @MajorActionType tinyint,
    @CorrelationId uniqueidentifier,
    @RangeLimitPoint varbinary(32)
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[ScaleOutLog] WITH (INDEX=ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType)
    WHERE
        MajorActionType = @MajorActionType AND
        CorrelationId = @CorrelationId AND
        ((@RangeLimitPoint IS NULL AND RangeLimitPoint IS NULL) OR @RangeLimitPoint=RangeLimitPoint)
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType]
GO
CREATE FUNCTION [dbo].[TVF_ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType]
(
    @MajorActionType tinyint,
    @CorrelationId uniqueidentifier,
    @RangeLimitPoint varbinary(32),
    @MinorActionType tinyint
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[ScaleOutLog] WITH (INDEX=ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint_MinorActionType)
    WHERE
        MajorActionType = @MajorActionType AND
        CorrelationId = @CorrelationId AND
        ((@RangeLimitPoint IS NULL AND RangeLimitPoint IS NULL) OR @RangeLimitPoint=RangeLimitPoint) AND
        MinorActionType = @MinorActionType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AnalyticsItemData_PartitionIdEventTypeItemHash]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_AnalyticsItemData_PartitionIdEventTypeItemHash]
GO
CREATE FUNCTION [dbo].[TVF_AnalyticsItemData_PartitionIdEventTypeItemHash]
(
    @PartitionId varbinary(32),
    @EventType int,
    @ItemHash int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[AnalyticsItemData] WITH (INDEX=IX_AnalyticsItemData_ItemHash)
    WHERE
        PartitionId = @PartitionId AND
        EventType = @EventType AND
        ItemHash = @ItemHash
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AnalyticsItemData_PartitionIdEventTypeItemHashGT]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_AnalyticsItemData_PartitionIdEventTypeItemHashGT]
GO
CREATE FUNCTION [dbo].[TVF_AnalyticsItemData_PartitionIdEventTypeItemHashGT]
(
    @PartitionId varbinary(32),
    @EventType int,
    @GTItemHash int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[AnalyticsItemData] WITH (INDEX=IX_AnalyticsItemData_ItemHash)
    WHERE
        PartitionId = @PartitionId AND
        EventType = @EventType AND
        ItemHash > @GTItemHash
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AnalyticsItemData_PartitionIdEventType]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_AnalyticsItemData_PartitionIdEventType]
GO
CREATE FUNCTION [dbo].[TVF_AnalyticsItemData_PartitionIdEventType]
(
    @PartitionId varbinary(32),
    @EventType int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[AnalyticsItemData] WITH (INDEX=IX_AnalyticsItemData_ItemHash)
    WHERE
        PartitionId = @PartitionId AND
        EventType = @EventType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AnalyticsItemData_PartitionIdGEQEventType]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_AnalyticsItemData_PartitionIdGEQEventType]
GO
CREATE FUNCTION [dbo].[TVF_AnalyticsItemData_PartitionIdGEQEventType]
(
    @GEQPartitionId varbinary(32),
    @EventType int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[AnalyticsItemData] WITH (INDEX=IX_AnalyticsItemData_ItemHash)
    WHERE
        PartitionId >= @GEQPartitionId AND
        EventType = @EventType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AnalyticsItemData_PartitionIdLEQEventType]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_AnalyticsItemData_PartitionIdLEQEventType]
GO
CREATE FUNCTION [dbo].[TVF_AnalyticsItemData_PartitionIdLEQEventType]
(
    @LEQPartitionId varbinary(32),
    @EventType int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[AnalyticsItemData] WITH (INDEX=IX_AnalyticsItemData_ItemHash)
    WHERE
        PartitionId <= @LEQPartitionId AND
        EventType = @EventType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AnalyticsItemData_EventTypeLastProcessingTime]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_AnalyticsItemData_EventTypeLastProcessingTime]
GO
CREATE FUNCTION [dbo].[TVF_AnalyticsItemData_EventTypeLastProcessingTime]
(
    @EventType int,
    @LastProcessingTime datetime
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[AnalyticsItemData] WITH (INDEX=IX_AnalyticsItemData_LastProcessingTime)
    WHERE
        AggregationLevel = 0 AND
        EventType = @EventType AND
        LastProcessingTime = @LastProcessingTime
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AnalyticsItemData_EventTypeLastProcessingTimeLT]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_AnalyticsItemData_EventTypeLastProcessingTimeLT]
GO
CREATE FUNCTION [dbo].[TVF_AnalyticsItemData_EventTypeLastProcessingTimeLT]
(
    @EventType int,
    @LTLastProcessingTime datetime
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[AnalyticsItemData] WITH (INDEX=IX_AnalyticsItemData_LastProcessingTime)
    WHERE
        AggregationLevel = 0 AND
        EventType = @EventType AND
        LastProcessingTime < @LTLastProcessingTime
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_AnalyticsItemData_AggregationLevelEventTypeLastProcessingTimeGT]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_AnalyticsItemData_AggregationLevelEventTypeLastProcessingTimeGT]
GO
CREATE FUNCTION [dbo].[TVF_AnalyticsItemData_AggregationLevelEventTypeLastProcessingTimeGT]
(
    @AggregationLevel int,
    @EventType int,
    @GTLastProcessingTime datetime
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[AnalyticsItemData] WITH (INDEX=IX_AnalyticsItemData_LastProcessingTime)
    WHERE
        AggregationLevel = @AggregationLevel AND
        EventType = @EventType AND
        LastProcessingTime > @GTLastProcessingTime
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_RecsItemData_PartitionIdItemHash]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_RecsItemData_PartitionIdItemHash]
GO
CREATE FUNCTION [dbo].[TVF_RecsItemData_PartitionIdItemHash]
(
    @PartitionId varbinary(32),
    @ItemHash int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[RecsItemData] WITH (INDEX=IX_RecsItemData_ItemHash)
    WHERE
        PartitionId = @PartitionId AND
        ItemHash = @ItemHash
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_RecsItemData_PartitionId]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_RecsItemData_PartitionId]
GO
CREATE FUNCTION [dbo].[TVF_RecsItemData_PartitionId]
(
    @PartitionId varbinary(32)
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[RecsItemData] WITH (INDEX=IX_RecsItemData_ItemHash)
    WHERE
        PartitionId = @PartitionId
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_RecsItemData_PartitionIdGEQ]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_RecsItemData_PartitionIdGEQ]
GO
CREATE FUNCTION [dbo].[TVF_RecsItemData_PartitionIdGEQ]
(
    @GEQPartitionId varbinary(32)
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[RecsItemData] WITH (INDEX=IX_RecsItemData_ItemHash)
    WHERE
        PartitionId >= @GEQPartitionId
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_RecsItemData_PartitionIdLEQ]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_RecsItemData_PartitionIdLEQ]
GO
CREATE FUNCTION [dbo].[TVF_RecsItemData_PartitionIdLEQ]
(
    @LEQPartitionId varbinary(32)
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[RecsItemData] WITH (INDEX=IX_RecsItemData_ItemHash)
    WHERE
        PartitionId <= @LEQPartitionId
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_RecsItemData_LastProcessingTime]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_RecsItemData_LastProcessingTime]
GO
CREATE FUNCTION [dbo].[TVF_RecsItemData_LastProcessingTime]
(
    @LastProcessingTime datetime
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[RecsItemData] WITH (INDEX=IX_RecsItemData_LastProcessingTime)
    WHERE
        LastProcessingTime = @LastProcessingTime
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_RecsItemData_LastProcessingTimeLT]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_RecsItemData_LastProcessingTimeLT]
GO
CREATE FUNCTION [dbo].[TVF_RecsItemData_LastProcessingTimeLT]
(
    @LTLastProcessingTime datetime
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[RecsItemData] WITH (INDEX=IX_RecsItemData_LastProcessingTime)
    WHERE
        LastProcessingTime < @LTLastProcessingTime
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_SearchReportsData_PK]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_SearchReportsData_PK]
GO
CREATE FUNCTION [dbo].[TVF_SearchReportsData_PK]
(
    @PartitionId varbinary(32),
    @ReportType int,
    @ItemHash int,
    @ItemUri nvarchar(4000),
    @ScopeId uniqueidentifier
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[SearchReportsData] WITH (INDEX=IX_SearchReportsData_ItemHash)
    WHERE
        PartitionId = @PartitionId AND
        ReportType = @ReportType AND
        ItemHash = @ItemHash AND
        ((@ItemUri IS NULL AND ItemUri IS NULL) OR @ItemUri=ItemUri) AND
        ((@ScopeId IS NULL AND ScopeId IS NULL) OR @ScopeId=ScopeId)
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_SearchReportsData_PartitionIdReportTypeItemHash]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_SearchReportsData_PartitionIdReportTypeItemHash]
GO
CREATE FUNCTION [dbo].[TVF_SearchReportsData_PartitionIdReportTypeItemHash]
(
    @PartitionId varbinary(32),
    @ReportType int,
    @ItemHash int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[SearchReportsData] WITH (INDEX=IX_SearchReportsData_ItemHash)
    WHERE
        PartitionId = @PartitionId AND
        ReportType = @ReportType AND
        ItemHash = @ItemHash
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_SearchReportsData_PartitionIdReportType]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_SearchReportsData_PartitionIdReportType]
GO
CREATE FUNCTION [dbo].[TVF_SearchReportsData_PartitionIdReportType]
(
    @PartitionId varbinary(32),
    @ReportType int
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[SearchReportsData] WITH (INDEX=IX_SearchReportsData_ItemHash)
    WHERE
        PartitionId = @PartitionId AND
        ReportType = @ReportType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_SearchReportsData_PartitionIdGEQ]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_SearchReportsData_PartitionIdGEQ]
GO
CREATE FUNCTION [dbo].[TVF_SearchReportsData_PartitionIdGEQ]
(
    @GEQPartitionId varbinary(32)
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[SearchReportsData] WITH (INDEX=IX_SearchReportsData_ItemHash)
    WHERE
        PartitionId >= @GEQPartitionId
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_SearchReportsData_PartitionIdReportTypeLastProcessingTime]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_SearchReportsData_PartitionIdReportTypeLastProcessingTime]
GO
CREATE FUNCTION [dbo].[TVF_SearchReportsData_PartitionIdReportTypeLastProcessingTime]
(
    @PartitionId varbinary(32),
    @ReportType int,
    @LastProcessingTime datetime
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[SearchReportsData] WITH (INDEX=IX_SearchReportsData_LastProcessingTime)
    WHERE
        PartitionId = @PartitionId AND
        ReportType = @ReportType AND
        LastProcessingTime = @LastProcessingTime
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_SearchReportsData_PartitionIdReportTypeGEQLastProcessingTime]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_SearchReportsData_PartitionIdReportTypeGEQLastProcessingTime]
GO
CREATE FUNCTION [dbo].[TVF_SearchReportsData_PartitionIdReportTypeGEQLastProcessingTime]
(
    @PartitionId varbinary(32),
    @ReportType int,
    @GEQLastProcessingTime datetime
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[SearchReportsData] WITH (INDEX=IX_SearchReportsData_LastProcessingTime)
    WHERE
        PartitionId = @PartitionId AND
        ReportType = @ReportType AND
        LastProcessingTime >= @GEQLastProcessingTime
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_SearchReportsData_Expiration_LastProcessingTimeLT]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_SearchReportsData_Expiration_LastProcessingTimeLT]
GO
CREATE FUNCTION [dbo].[TVF_SearchReportsData_Expiration_LastProcessingTimeLT]
(
    @LTLastProcessingTime datetime
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[SearchReportsData] WITH (INDEX=IX_SearchReportsData_Expiration_LastProcessingTime)
    WHERE
        LastProcessingTime < @LTLastProcessingTime
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_TenantSettings_PartitionId]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_TenantSettings_PartitionId]
GO
CREATE FUNCTION [dbo].[TVF_TenantSettings_PartitionId]
(
    @PartitionId varbinary(32)
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[TenantSettings] WITH (INDEX=IX_TenantSettings_CI)
    WHERE
        PartitionId = @PartitionId
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_TenantSettings_PartitionIdGT]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_TenantSettings_PartitionIdGT]
GO
CREATE FUNCTION [dbo].[TVF_TenantSettings_PartitionIdGT]
(
    @GTPartitionId varbinary(32)
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[TenantSettings] WITH (INDEX=IX_TenantSettings_CI)
    WHERE
        PartitionId > @GTPartitionId
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_PendingDelete_PartitionId]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_PendingDelete_PartitionId]
GO
CREATE FUNCTION [dbo].[TVF_PendingDelete_PartitionId]
(
    @PartitionId varbinary(32)
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[PendingDelete] WITH (INDEX=IX_PendingDelete_CI)
    WHERE
        PartitionId = @PartitionId
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_PendingDelete_PartitionIdGT]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_PendingDelete_PartitionIdGT]
GO
CREATE FUNCTION [dbo].[TVF_PendingDelete_PartitionIdGT]
(
    @GTPartitionId varbinary(32)
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[PendingDelete] WITH (INDEX=IX_PendingDelete_CI)
    WHERE
        PartitionId > @GTPartitionId
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_PendingDelete_PartitionIdGEQ]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_PendingDelete_PartitionIdGEQ]
GO
CREATE FUNCTION [dbo].[TVF_PendingDelete_PartitionIdGEQ]
(
    @GEQPartitionId varbinary(32)
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[PendingDelete] WITH (INDEX=IX_PendingDelete_CI)
    WHERE
        PartitionId >= @GEQPartitionId
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_PendingDelete_PartitionIdLEQ]') AND type = 'IF')
    DROP FUNCTION [dbo].[TVF_PendingDelete_PartitionIdLEQ]
GO
CREATE FUNCTION [dbo].[TVF_PendingDelete_PartitionIdLEQ]
(
    @LEQPartitionId varbinary(32)
)
RETURNS TABLE AS RETURN
    SELECT
        *
    FROM
        [dbo].[PendingDelete] WITH (INDEX=IX_PendingDelete_CI)
    WHERE
        PartitionId <= @LEQPartitionId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_GetPartitionsCountAndWeight' + N']') AND type = 'P') DROP PROCEDURE [dbo].[proc_GetPartitionsCountAndWeight]
GO
CREATE PROCEDURE dbo.[proc_GetPartitionsCountAndWeight]
AS
    SET NOCOUNT ON
    SELECT COUNT(*) AS Count, CAST(ISNULL(SUM(Weight), 0) AS bigint) AS TotalWeight FROM
    (SELECT DISTINCT(PartitionId), Weight FROM fn_GetAllPartitions()) AS DistinctPartitions
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_ClearDeletedSubRange' + N']') AND type = 'P') DROP PROCEDURE [dbo].[proc_ClearDeletedSubRange]
GO
CREATE PROCEDURE dbo.[proc_ClearDeletedSubRange]
    @Upper bit,
    @InitialDeletedSubRangePoint varbinary(32),
    @InitialRangeStart varbinary(32),
    @InitialRangeEnd varbinary(32),
    @MajorActionType tinyint,
    @CorrelationId uniqueidentifier,
    @LogDetails nvarchar(max),
    @ErrorCode int OUTPUT
AS
    SET NOCOUNT ON
    SET @ErrorCode = 0;
    DECLARE @StartTime datetime;
    SET @StartTime = getutcdate();
    DECLARE @ShouldContinue bit;
    IF (@Upper = 0)
    BEGIN
            SET @ShouldContinue = 1;
            WHILE (@ShouldContinue = 1)
            BEGIN
                IF EXISTS (SELECT 1 FROM DataRange
                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                                 dbo.[fn_CompareRangePoints](LowerSubRangePoint, @InitialDeletedSubRangePoint) = 0 AND
                                 LowerSubRangeMode = 3)
                BEGIN
                    IF @InitialDeletedSubRangePoint IS NULL
                    BEGIN
                        DELETE TOP (1000) AnalyticsItemData;
                    END
                    ELSE
                    BEGIN
                        DELETE TOP (1000) FROM AnalyticsItemData WHERE PartitionId < @InitialDeletedSubRangePoint;
                    END
                    IF (@@ROWCOUNT < 1000)
                    BEGIN
                        SET @ShouldContinue = 0;
                    END
                END
                ELSE
                BEGIN
                    SET @ErrorCode = -3;
                    GOTO ON_ERROR;
                END
            END
            SET @ShouldContinue = 1;
            WHILE (@ShouldContinue = 1)
            BEGIN
                IF EXISTS (SELECT 1 FROM DataRange
                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                                 dbo.[fn_CompareRangePoints](LowerSubRangePoint, @InitialDeletedSubRangePoint) = 0 AND
                                 LowerSubRangeMode = 3)
                BEGIN
                    IF @InitialDeletedSubRangePoint IS NULL
                    BEGIN
                        DELETE TOP (1000) SearchReportsData;
                    END
                    ELSE
                    BEGIN
                        DELETE TOP (1000) FROM SearchReportsData WHERE PartitionId < @InitialDeletedSubRangePoint;
                    END
                    IF (@@ROWCOUNT < 1000)
                    BEGIN
                        SET @ShouldContinue = 0;
                    END
                END
                ELSE
                BEGIN
                    SET @ErrorCode = -3;
                    GOTO ON_ERROR;
                END
            END
            SET @ShouldContinue = 1;
            WHILE (@ShouldContinue = 1)
            BEGIN
                IF EXISTS (SELECT 1 FROM DataRange
                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                                 dbo.[fn_CompareRangePoints](LowerSubRangePoint, @InitialDeletedSubRangePoint) = 0 AND
                                 LowerSubRangeMode = 3)
                BEGIN
                    IF @InitialDeletedSubRangePoint IS NULL
                    BEGIN
                        DELETE TOP (1000) RecsItemData;
                    END
                    ELSE
                    BEGIN
                        DELETE TOP (1000) FROM RecsItemData WHERE PartitionId < @InitialDeletedSubRangePoint;
                    END
                    IF (@@ROWCOUNT < 1000)
                    BEGIN
                        SET @ShouldContinue = 0;
                    END
                END
                ELSE
                BEGIN
                    SET @ErrorCode = -3;
                    GOTO ON_ERROR;
                END
            END
            SET @ShouldContinue = 1;
            WHILE (@ShouldContinue = 1)
            BEGIN
                IF EXISTS (SELECT 1 FROM DataRange
                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                                 dbo.[fn_CompareRangePoints](LowerSubRangePoint, @InitialDeletedSubRangePoint) = 0 AND
                                 LowerSubRangeMode = 3)
                BEGIN
                    IF @InitialDeletedSubRangePoint IS NULL
                    BEGIN
                        DELETE TOP (1000) TenantSettings;
                    END
                    ELSE
                    BEGIN
                        DELETE TOP (1000) FROM TenantSettings WHERE PartitionId < @InitialDeletedSubRangePoint;
                    END
                    IF (@@ROWCOUNT < 1000)
                    BEGIN
                        SET @ShouldContinue = 0;
                    END
                END
                ELSE
                BEGIN
                    SET @ErrorCode = -3;
                    GOTO ON_ERROR;
                END
            END
            SET @ShouldContinue = 1;
            WHILE (@ShouldContinue = 1)
            BEGIN
                IF EXISTS (SELECT 1 FROM DataRange
                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                                 dbo.[fn_CompareRangePoints](LowerSubRangePoint, @InitialDeletedSubRangePoint) = 0 AND
                                 LowerSubRangeMode = 3)
                BEGIN
                    IF @InitialDeletedSubRangePoint IS NULL
                    BEGIN
                        DELETE TOP (1000) PendingDelete;
                    END
                    ELSE
                    BEGIN
                        DELETE TOP (1000) FROM PendingDelete WHERE PartitionId < @InitialDeletedSubRangePoint;
                    END
                    IF (@@ROWCOUNT < 1000)
                    BEGIN
                        SET @ShouldContinue = 0;
                    END
                END
                ELSE
                BEGIN
                    SET @ErrorCode = -3;
                    GOTO ON_ERROR;
                END
            END
        UPDATE DataRange
        SET LowerSubRangePoint = NULL,
            LowerSubRangeMode = NULL,
            RangeStart = @InitialDeletedSubRangePoint
        FROM DataRange WITH (TABLOCKX)
        WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
              ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
              dbo.[fn_CompareRangePoints](LowerSubRangePoint, @InitialDeletedSubRangePoint) = 0 AND
              LowerSubRangeMode = 3;
         IF (@@ROWCOUNT = 0)
         BEGIN
             SET @ErrorCode = -3;
         END
        EXEC proc_LogScaleOutOperation 5,
                               @MajorActionType,
                               @CorrelationId,
                               @InitialDeletedSubRangePoint,
                               @InitialRangeStart,
                               @StartTime,
                               @LogDetails;
    END
    ELSE
    BEGIN
            SET @ShouldContinue = 1;
            WHILE (@ShouldContinue = 1)
            BEGIN
                IF EXISTS (SELECT 1 FROM DataRange
                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                                 dbo.[fn_CompareRangePoints](UpperSubRangePoint, @InitialDeletedSubRangePoint) = 0 AND
                                 UpperSubRangeMode = 3)
                BEGIN
                    DELETE TOP (1000) FROM AnalyticsItemData WHERE PartitionId >= @InitialDeletedSubRangePoint;
                    IF (@@ROWCOUNT < 1000)
                    BEGIN
                        SET @ShouldContinue = 0;
                    END
                END
                ELSE
                BEGIN
                    SET @ErrorCode = -3;
                    GOTO ON_ERROR;
                END
            END
            SET @ShouldContinue = 1;
            WHILE (@ShouldContinue = 1)
            BEGIN
                IF EXISTS (SELECT 1 FROM DataRange
                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                                 dbo.[fn_CompareRangePoints](UpperSubRangePoint, @InitialDeletedSubRangePoint) = 0 AND
                                 UpperSubRangeMode = 3)
                BEGIN
                    DELETE TOP (1000) FROM SearchReportsData WHERE PartitionId >= @InitialDeletedSubRangePoint;
                    IF (@@ROWCOUNT < 1000)
                    BEGIN
                        SET @ShouldContinue = 0;
                    END
                END
                ELSE
                BEGIN
                    SET @ErrorCode = -3;
                    GOTO ON_ERROR;
                END
            END
            SET @ShouldContinue = 1;
            WHILE (@ShouldContinue = 1)
            BEGIN
                IF EXISTS (SELECT 1 FROM DataRange
                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                                 dbo.[fn_CompareRangePoints](UpperSubRangePoint, @InitialDeletedSubRangePoint) = 0 AND
                                 UpperSubRangeMode = 3)
                BEGIN
                    DELETE TOP (1000) FROM RecsItemData WHERE PartitionId >= @InitialDeletedSubRangePoint;
                    IF (@@ROWCOUNT < 1000)
                    BEGIN
                        SET @ShouldContinue = 0;
                    END
                END
                ELSE
                BEGIN
                    SET @ErrorCode = -3;
                    GOTO ON_ERROR;
                END
            END
            SET @ShouldContinue = 1;
            WHILE (@ShouldContinue = 1)
            BEGIN
                IF EXISTS (SELECT 1 FROM DataRange
                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                                 dbo.[fn_CompareRangePoints](UpperSubRangePoint, @InitialDeletedSubRangePoint) = 0 AND
                                 UpperSubRangeMode = 3)
                BEGIN
                    DELETE TOP (1000) FROM TenantSettings WHERE PartitionId >= @InitialDeletedSubRangePoint;
                    IF (@@ROWCOUNT < 1000)
                    BEGIN
                        SET @ShouldContinue = 0;
                    END
                END
                ELSE
                BEGIN
                    SET @ErrorCode = -3;
                    GOTO ON_ERROR;
                END
            END
            SET @ShouldContinue = 1;
            WHILE (@ShouldContinue = 1)
            BEGIN
                IF EXISTS (SELECT 1 FROM DataRange
                           WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                                 ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                                 dbo.[fn_CompareRangePoints](UpperSubRangePoint, @InitialDeletedSubRangePoint) = 0 AND
                                 UpperSubRangeMode = 3)
                BEGIN
                    DELETE TOP (1000) FROM PendingDelete WHERE PartitionId >= @InitialDeletedSubRangePoint;
                    IF (@@ROWCOUNT < 1000)
                    BEGIN
                        SET @ShouldContinue = 0;
                    END
                END
                ELSE
                BEGIN
                    SET @ErrorCode = -3;
                    GOTO ON_ERROR;
                END
            END
        UPDATE DataRange
        SET UpperSubRangePoint = NULL,
            UpperSubRangeMode = NULL,
            RangeEnd = @InitialDeletedSubRangePoint
        FROM DataRange WITH (TABLOCKX)
        WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
              ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
              dbo.[fn_CompareRangePoints](UpperSubRangePoint, @InitialDeletedSubRangePoint) = 0 AND
              UpperSubRangeMode = 3;
         IF (@@ROWCOUNT = 0)
         BEGIN
             SET @ErrorCode = -3;
         END
        EXEC proc_LogScaleOutOperation 5,
                               @MajorActionType,
                               @CorrelationId,
                               @InitialDeletedSubRangePoint,
                               @InitialRangeEnd,
                               @StartTime,
                               @LogDetails;
    END
ON_ERROR:
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_CreateDataMovePlan' + N']') AND type = 'P') DROP PROCEDURE [dbo].[proc_CreateDataMovePlan]
GO
CREATE PROCEDURE dbo.[proc_CreateDataMovePlan]
    @Upper bit,
    @ChunkSize int,
    @WeightToMove bigint,
    @TotalWeight bigint
AS
    SET NOCOUNT ON
    SET NOCOUNT ON
    DECLARE @MovePlan TABLE(CompositePartitionKey varbinary(max));
    DECLARE @TempCompositePartitionKey varbinary(max);
    DECLARE @TempWeight int;
    DECLARE @CompositePartitionKey varbinary(max);
    DECLARE @Weight int;
    DECLARE @TotalAccumulativeWeight bigint;
    DECLARE @NextTotalAccumulativeWeight bigint;
    DECLARE @WeightChunkCutPoint bigint;
    DECLARE @PartitionToAdd varbinary(max);
    DECLARE @LastPartitionAdded varbinary(max);
    DECLARE @PreviousPartition varbinary(max);
    DECLARE @ShouldAddRangeEnd bit;
    DECLARE @IsCompleted bit;
    DECLARE @CurrentExceedsWeightToMove bit;
    DECLARE @CurrentIncludedInWeightToMove bit;
    DECLARE @CurrentExceedsChunk bit;
    DECLARE @CurrentIncludedInChunk bit;
    DECLARE @ShouldReevaluateCurrent bit;
    DECLARE @CurrentWeightIncludedInChunk int;
    IF(@Upper = 0)
    BEGIN
        DECLARE partitionCursor CURSOR LOCAL FORWARD_ONLY FOR
        SELECT PartitionId, Weight FROM fn_GetAllPartitions()
        ORDER BY PartitionId ASC
        OPEN partitionCursor
    END
    ELSE
    BEGIN
        DECLARE partitionCursor CURSOR LOCAL FORWARD_ONLY FOR
        SELECT PartitionId, Weight FROM fn_GetAllPartitions()
        ORDER BY PartitionId DESC
        OPEN partitionCursor
    END
    SET @IsCompleted = 0;
    SET @TotalAccumulativeWeight = 0;
    SET @ShouldAddRangeEnd = 0;
    SET @CurrentWeightIncludedInChunk = 0;
    SET @WeightChunkCutPoint = @ChunkSize;
    WHILE (@IsCompleted = 0)
    BEGIN
        IF(@TempCompositePartitionKey IS NULL)
        BEGIN
            FETCH NEXT FROM partitionCursor INTO @CompositePartitionKey, @Weight
        END
        ELSE
        BEGIN
            SET @CompositePartitionKey = @TempCompositePartitionKey;
            SET @Weight = @TempWeight;
        END
        SET @TempCompositePartitionKey = NULL;
        SET @TempWeight = NULL;
        SET @PartitionToAdd = NULL;
        SET @CurrentWeightIncludedInChunk = 0;
        SET @ShouldReevaluateCurrent = 0;
        SET @NextTotalAccumulativeWeight = @TotalAccumulativeWeight + @Weight;
        SET @CurrentExceedsWeightToMove =
            CASE WHEN @NextTotalAccumulativeWeight >= @WeightToMove THEN 1 ELSE 0 END;
        SET @CurrentIncludedInWeightToMove =
            CASE WHEN (@WeightToMove - @TotalAccumulativeWeight) > (@Weight / 2) THEN 1 ELSE 0 END;
        SET @CurrentExceedsChunk =
            CASE WHEN @NextTotalAccumulativeWeight >= @WeightChunkCutPoint THEN 1 ELSE 0 END;
        SET @CurrentIncludedInChunk =
            CASE WHEN @WeightChunkCutPoint >= @NextTotalAccumulativeWeight THEN 1
                WHEN @Weight > @ChunkSize AND ((@WeightChunkCutPoint - @TotalAccumulativeWeight) = @ChunkSize) THEN 1
                ELSE 0 END;
        IF (@@FETCH_STATUS <> 0)
        BEGIN
            IF(@Upper = 0)
            BEGIN
                SET @ShouldAddRangeEnd = 1;
            END
            ELSE
            BEGIN
                SET @PartitionToAdd = @CompositePartitionKey;
            END
            SET @IsCompleted = 1;
        END
        ELSE IF(@CurrentExceedsWeightToMove = 1 OR @CurrentExceedsChunk = 1)
        BEGIN
            IF(@CurrentIncludedInWeightToMove = 1 AND @CurrentIncludedInChunk = 1)
            BEGIN
                SET @CurrentWeightIncludedInChunk = @Weight;
                IF(@Upper = 0)
                BEGIN
                    FETCH NEXT FROM partitionCursor INTO @TempCompositePartitionKey, @TempWeight
                    IF (@@FETCH_STATUS <> 0)
                    BEGIN
                        SET @ShouldAddRangeEnd = 1;
                    END
                    ELSE
                    BEGIN
                        SET @PartitionToAdd = @TempCompositePartitionKey;
                    END
                END
                ELSE
                BEGIN
                    SET @PartitionToAdd = @CompositePartitionKey;
                END
            END
            ELSE IF(@PreviousPartition IS NOT NULL)
            BEGIN
                IF(@CurrentExceedsWeightToMove = 1 AND @CurrentIncludedInWeightToMove = 1)
                BEGIN
                    SET @ShouldReevaluateCurrent = 1;
                END
                IF(@Upper = 0)
                BEGIN
                    SET @PartitionToAdd = @CompositePartitionKey;
                END
                ELSE
                BEGIN
                    SET @PartitionToAdd = @PreviousPartition;
                END
            END
            IF(@CurrentExceedsWeightToMove = 1 AND @ShouldReevaluateCurrent = 0)
            BEGIN
                SET @IsCompleted = 1;
            END
            IF(@CurrentExceedsChunk = 1)
            BEGIN
                SET @WeightChunkCutPoint = @TotalAccumulativeWeight + @CurrentWeightIncludedInChunk + @ChunkSize;
            END
        END
        IF(@PartitionToAdd IS NOT NULL AND
               (@LastPartitionAdded <> @PartitionToAdd OR
                @LastPartitionAdded IS NULL))
        BEGIN
            INSERT INTO @MovePlan(CompositePartitionKey) VALUES(@PartitionToAdd);
            SET @LastPartitionAdded = @PartitionToAdd;
        END
        IF(@ShouldReevaluateCurrent = 1)
        BEGIN
            SET @TempCompositePartitionKey = @CompositePartitionKey;
            SET @TempWeight = @Weight;
            CONTINUE;
        END
        SET @TotalAccumulativeWeight = @NextTotalAccumulativeWeight;
        SET @PreviousPartition = @CompositePartitionKey;
    END
    IF(@Upper = 0)
    BEGIN
        IF(@TotalWeight <= @WeightToMove OR @ShouldAddRangeEnd = 1)
        BEGIN
            INSERT INTO @MovePlan(CompositePartitionKey)
            SELECT RangeEnd From DataRange
            WHERE RangeEnd <> @LastPartitionAdded OR RangeEnd IS NULL OR @LastPartitionAdded IS NULL;
        END
        SELECT CompositePartitionKey FROM @MovePlan
        ORDER BY (CASE WHEN CompositePartitionKey IS NULL THEN 1 ELSE 0 END) ASC, CompositePartitionKey ASC;
    END
    ELSE
    BEGIN
        IF(@TotalWeight <= @WeightToMove)
        BEGIN
            INSERT INTO @MovePlan(CompositePartitionKey)
            SELECT RangeStart From DataRange
            WHERE RangeStart <> @LastPartitionAdded;
        END
        SELECT CompositePartitionKey FROM @MovePlan
        ORDER BY (CASE WHEN CompositePartitionKey IS NULL THEN 1 ELSE 0 END) DESC, CompositePartitionKey DESC;
    END
GO
CREATE PROCEDURE dbo.[proc_ScaleOutInsertAnalyticsItemData]
    @Data tvpScaleOutInsertAnalyticsItemData READONLY,
    @Upper bit,
    @ChangingSubRangePoint varbinary(32),
    @InitialRangeStart varbinary(32),
    @InitialRangeEnd varbinary(32),
    @ErrorCode int OUTPUT
AS
    SET NOCOUNT ON
    SET @ErrorCode = 0;
    IF (@Upper = 0)
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM DataRange
                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                             LowerSubRangeMode = 2 AND
                             dbo.[fn_CompareRangePoints](LowerSubRangePoint, @ChangingSubRangePoint) = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO On_Error;
        END
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM DataRange
                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                             UpperSubRangeMode = 2 AND
                             dbo.[fn_CompareRangePoints](UpperSubRangePoint, @ChangingSubRangePoint) = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO On_Error;
        END
    END
    INSERT INTO AnalyticsItemData(PartitionId, EventType, ScopeId, AggregationLevel, ItemUri, ItemHash, LastProcessingTime, LastProcessingHitsCount, TotalHitsCount, LastProcessingUUsCount, TotalUUsCount, Day00Hits, Day00UUs, Day01Hits, Day01UUs, Day02Hits, Day02UUs, Day03Hits, Day03UUs, Day04Hits, Day04UUs, Day05Hits, Day05UUs, Day06Hits, Day06UUs, Day07Hits, Day07UUs, Day08Hits, Day08UUs, Day09Hits, Day09UUs, Day10Hits, Day10UUs, Day11Hits, Day11UUs, Day12Hits, Day12UUs, Day13Hits, Day13UUs, Day14Hits, Day14UUs, Month00Hits, Month00UUs, Month01Hits, Month01UUs, Month02Hits, Month02UUs, Month03Hits, Month03UUs, Month04Hits, Month04UUs, Month05Hits, Month05UUs, Month06Hits, Month06UUs, Month07Hits, Month07UUs, Month08Hits, Month08UUs, Month09Hits, Month09UUs, Month10Hits, Month10UUs, Month11Hits, Month11UUs, Month12Hits, Month12UUs, Month13Hits, Month13UUs, Month14Hits, Month14UUs, Month15Hits, Month15UUs, Month16Hits, Month16UUs, Month17Hits, Month17UUs, Month18Hits, Month18UUs, Month19Hits, Month19UUs, Month20Hits, Month20UUs, Month21Hits, Month21UUs, Month22Hits, Month22UUs, Month23Hits, Month23UUs, Month24Hits, Month24UUs, Month25Hits, Month25UUs, Month26Hits, Month26UUs, Month27Hits, Month27UUs, Month28Hits, Month28UUs, Month29Hits, Month29UUs, Month30Hits, Month30UUs, Month31Hits, Month31UUs, Month32Hits, Month32UUs, Month33Hits, Month33UUs, Month34Hits, Month34UUs, Month35Hits, Month35UUs, Month36Hits, Month36UUs)
    SELECT PartitionId, EventType, ScopeId, AggregationLevel, ItemUri, ItemHash, LastProcessingTime, LastProcessingHitsCount, TotalHitsCount, LastProcessingUUsCount, TotalUUsCount, Day00Hits, Day00UUs, Day01Hits, Day01UUs, Day02Hits, Day02UUs, Day03Hits, Day03UUs, Day04Hits, Day04UUs, Day05Hits, Day05UUs, Day06Hits, Day06UUs, Day07Hits, Day07UUs, Day08Hits, Day08UUs, Day09Hits, Day09UUs, Day10Hits, Day10UUs, Day11Hits, Day11UUs, Day12Hits, Day12UUs, Day13Hits, Day13UUs, Day14Hits, Day14UUs, Month00Hits, Month00UUs, Month01Hits, Month01UUs, Month02Hits, Month02UUs, Month03Hits, Month03UUs, Month04Hits, Month04UUs, Month05Hits, Month05UUs, Month06Hits, Month06UUs, Month07Hits, Month07UUs, Month08Hits, Month08UUs, Month09Hits, Month09UUs, Month10Hits, Month10UUs, Month11Hits, Month11UUs, Month12Hits, Month12UUs, Month13Hits, Month13UUs, Month14Hits, Month14UUs, Month15Hits, Month15UUs, Month16Hits, Month16UUs, Month17Hits, Month17UUs, Month18Hits, Month18UUs, Month19Hits, Month19UUs, Month20Hits, Month20UUs, Month21Hits, Month21UUs, Month22Hits, Month22UUs, Month23Hits, Month23UUs, Month24Hits, Month24UUs, Month25Hits, Month25UUs, Month26Hits, Month26UUs, Month27Hits, Month27UUs, Month28Hits, Month28UUs, Month29Hits, Month29UUs, Month30Hits, Month30UUs, Month31Hits, Month31UUs, Month32Hits, Month32UUs, Month33Hits, Month33UUs, Month34Hits, Month34UUs, Month35Hits, Month35UUs, Month36Hits, Month36UUs FROM @Data;
ON_ERROR:
GO
CREATE PROCEDURE dbo.[proc_ScaleOutInsertSearchReportsData]
    @Data tvpScaleOutInsertSearchReportsData READONLY,
    @Upper bit,
    @ChangingSubRangePoint varbinary(32),
    @InitialRangeStart varbinary(32),
    @InitialRangeEnd varbinary(32),
    @ErrorCode int OUTPUT
AS
    SET NOCOUNT ON
    SET @ErrorCode = 0;
    IF (@Upper = 0)
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM DataRange
                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                             LowerSubRangeMode = 2 AND
                             dbo.[fn_CompareRangePoints](LowerSubRangePoint, @ChangingSubRangePoint) = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO On_Error;
        END
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM DataRange
                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                             UpperSubRangeMode = 2 AND
                             dbo.[fn_CompareRangePoints](UpperSubRangePoint, @ChangingSubRangePoint) = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO On_Error;
        END
    END
    INSERT INTO SearchReportsData(PartitionId, ReportType, ScopeId, ItemUri, ItemHash, LastProcessingTime, LastProcessingHitsCount, TotalHitsCount, Day00Hits, Day00UUs, Day01Hits, Day01UUs, Day02Hits, Day02UUs, Day03Hits, Day03UUs, Day04Hits, Day04UUs, Day05Hits, Day05UUs, Day06Hits, Day06UUs, Day07Hits, Day07UUs, Day08Hits, Day08UUs, Day09Hits, Day09UUs, Day10Hits, Day10UUs, Day11Hits, Day11UUs, Day12Hits, Day12UUs, Day13Hits, Day13UUs, Day14Hits, Day14UUs, Month00Hits, Month00UUs, Month01Hits, Month01UUs, Month02Hits, Month02UUs, Month03Hits, Month03UUs, Month04Hits, Month04UUs, Month05Hits, Month05UUs, Month06Hits, Month06UUs, Month07Hits, Month07UUs, Month08Hits, Month08UUs, Month09Hits, Month09UUs, Month10Hits, Month10UUs, Month11Hits, Month11UUs, Month12Hits, Month12UUs, Month13Hits, Month13UUs, Month14Hits, Month14UUs, Month15Hits, Month15UUs)
    SELECT PartitionId, ReportType, ScopeId, ItemUri, ItemHash, LastProcessingTime, LastProcessingHitsCount, TotalHitsCount, Day00Hits, Day00UUs, Day01Hits, Day01UUs, Day02Hits, Day02UUs, Day03Hits, Day03UUs, Day04Hits, Day04UUs, Day05Hits, Day05UUs, Day06Hits, Day06UUs, Day07Hits, Day07UUs, Day08Hits, Day08UUs, Day09Hits, Day09UUs, Day10Hits, Day10UUs, Day11Hits, Day11UUs, Day12Hits, Day12UUs, Day13Hits, Day13UUs, Day14Hits, Day14UUs, Month00Hits, Month00UUs, Month01Hits, Month01UUs, Month02Hits, Month02UUs, Month03Hits, Month03UUs, Month04Hits, Month04UUs, Month05Hits, Month05UUs, Month06Hits, Month06UUs, Month07Hits, Month07UUs, Month08Hits, Month08UUs, Month09Hits, Month09UUs, Month10Hits, Month10UUs, Month11Hits, Month11UUs, Month12Hits, Month12UUs, Month13Hits, Month13UUs, Month14Hits, Month14UUs, Month15Hits, Month15UUs FROM @Data;
ON_ERROR:
GO
CREATE PROCEDURE dbo.[proc_ScaleOutInsertRecsItemData]
    @Data tvpScaleOutInsertRecsItemData READONLY,
    @Upper bit,
    @ChangingSubRangePoint varbinary(32),
    @InitialRangeStart varbinary(32),
    @InitialRangeEnd varbinary(32),
    @ErrorCode int OUTPUT
AS
    SET NOCOUNT ON
    SET @ErrorCode = 0;
    IF (@Upper = 0)
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM DataRange
                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                             LowerSubRangeMode = 2 AND
                             dbo.[fn_CompareRangePoints](LowerSubRangePoint, @ChangingSubRangePoint) = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO On_Error;
        END
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM DataRange
                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                             UpperSubRangeMode = 2 AND
                             dbo.[fn_CompareRangePoints](UpperSubRangePoint, @ChangingSubRangePoint) = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO On_Error;
        END
    END
    INSERT INTO RecsItemData(PartitionId, ItemUri, ItemHash, LastProcessingTime, RecsData)
    SELECT PartitionId, ItemUri, ItemHash, LastProcessingTime, RecsData FROM @Data;
ON_ERROR:
GO
CREATE PROCEDURE dbo.[proc_ScaleOutInsertTenantSettings]
    @Data tvpScaleOutInsertTenantSettings READONLY,
    @Upper bit,
    @ChangingSubRangePoint varbinary(32),
    @InitialRangeStart varbinary(32),
    @InitialRangeEnd varbinary(32),
    @ErrorCode int OUTPUT
AS
    SET NOCOUNT ON
    SET @ErrorCode = 0;
    IF (@Upper = 0)
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM DataRange
                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                             LowerSubRangeMode = 2 AND
                             dbo.[fn_CompareRangePoints](LowerSubRangePoint, @ChangingSubRangePoint) = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO On_Error;
        END
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM DataRange
                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                             UpperSubRangeMode = 2 AND
                             dbo.[fn_CompareRangePoints](UpperSubRangePoint, @ChangingSubRangePoint) = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO On_Error;
        END
    END
    INSERT INTO TenantSettings(PartitionId, EventTypeDefinitions, Options, Filters, LastUpdateTime, Version)
    SELECT PartitionId, EventTypeDefinitions, Options, Filters, LastUpdateTime, Version FROM @Data;
ON_ERROR:
GO
CREATE PROCEDURE dbo.[proc_ScaleOutInsertPendingDelete]
    @Data tvpScaleOutInsertPendingDelete READONLY,
    @Upper bit,
    @ChangingSubRangePoint varbinary(32),
    @InitialRangeStart varbinary(32),
    @InitialRangeEnd varbinary(32),
    @ErrorCode int OUTPUT
AS
    SET NOCOUNT ON
    SET @ErrorCode = 0;
    IF (@Upper = 0)
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM DataRange
                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                             LowerSubRangeMode = 2 AND
                             dbo.[fn_CompareRangePoints](LowerSubRangePoint, @ChangingSubRangePoint) = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO On_Error;
        END
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM DataRange
                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                             UpperSubRangeMode = 2 AND
                             dbo.[fn_CompareRangePoints](UpperSubRangePoint, @ChangingSubRangePoint) = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO On_Error;
        END
    END
    INSERT INTO PendingDelete(PartitionId, DeleteScope, EventType, LastUpdateTime)
    SELECT PartitionId, DeleteScope, EventType, LastUpdateTime FROM @Data;
ON_ERROR:
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_ReadDataSubRange' + N']') AND type = 'P') DROP PROCEDURE [dbo].[proc_ReadDataSubRange]
GO
CREATE PROCEDURE dbo.[proc_ReadDataSubRange]
    @Upper bit,
    @ReadSubRangePoint varbinary(max),
    @InitialRangeStart varbinary(max),
    @InitialRangeEnd varbinary(max),
    @ErrorCode int OUTPUT
AS
    SET NOCOUNT ON
    DECLARE @TvpAndStoredProcedures TABLE (Tvp nvarchar(128), StoredProcedure nvarchar(128));
    INSERT INTO @TvpAndStoredProcedures(Tvp, StoredProcedure)
    VALUES ('tvpScaleOutInsertAnalyticsItemData', 'proc_ScaleOutInsertAnalyticsItemData')
    INSERT INTO @TvpAndStoredProcedures(Tvp, StoredProcedure)
    VALUES ('tvpScaleOutInsertSearchReportsData', 'proc_ScaleOutInsertSearchReportsData')
    INSERT INTO @TvpAndStoredProcedures(Tvp, StoredProcedure)
    VALUES ('tvpScaleOutInsertRecsItemData', 'proc_ScaleOutInsertRecsItemData')
    INSERT INTO @TvpAndStoredProcedures(Tvp, StoredProcedure)
    VALUES ('tvpScaleOutInsertTenantSettings', 'proc_ScaleOutInsertTenantSettings')
    INSERT INTO @TvpAndStoredProcedures(Tvp, StoredProcedure)
    VALUES ('tvpScaleOutInsertPendingDelete', 'proc_ScaleOutInsertPendingDelete')
    SELECT Tvp, StoredProcedure FROM @TvpAndStoredProcedures;
    SET @ErrorCode =0;
    IF (@Upper = 0)
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM DataRange
                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                             LowerSubRangeMode = 1 AND
                             dbo.[fn_CompareRangePoints](LowerSubRangePoint, @ReadSubRangePoint) = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO On_Error;
        END
        IF @ReadSubRangePoint IS NULL
        BEGIN
            SELECT PartitionId, EventType, ScopeId, AggregationLevel, ItemUri, ItemHash, LastProcessingTime, LastProcessingHitsCount, TotalHitsCount, LastProcessingUUsCount, TotalUUsCount, Day00Hits, Day00UUs, Day01Hits, Day01UUs, Day02Hits, Day02UUs, Day03Hits, Day03UUs, Day04Hits, Day04UUs, Day05Hits, Day05UUs, Day06Hits, Day06UUs, Day07Hits, Day07UUs, Day08Hits, Day08UUs, Day09Hits, Day09UUs, Day10Hits, Day10UUs, Day11Hits, Day11UUs, Day12Hits, Day12UUs, Day13Hits, Day13UUs, Day14Hits, Day14UUs, Month00Hits, Month00UUs, Month01Hits, Month01UUs, Month02Hits, Month02UUs, Month03Hits, Month03UUs, Month04Hits, Month04UUs, Month05Hits, Month05UUs, Month06Hits, Month06UUs, Month07Hits, Month07UUs, Month08Hits, Month08UUs, Month09Hits, Month09UUs, Month10Hits, Month10UUs, Month11Hits, Month11UUs, Month12Hits, Month12UUs, Month13Hits, Month13UUs, Month14Hits, Month14UUs, Month15Hits, Month15UUs, Month16Hits, Month16UUs, Month17Hits, Month17UUs, Month18Hits, Month18UUs, Month19Hits, Month19UUs, Month20Hits, Month20UUs, Month21Hits, Month21UUs, Month22Hits, Month22UUs, Month23Hits, Month23UUs, Month24Hits, Month24UUs, Month25Hits, Month25UUs, Month26Hits, Month26UUs, Month27Hits, Month27UUs, Month28Hits, Month28UUs, Month29Hits, Month29UUs, Month30Hits, Month30UUs, Month31Hits, Month31UUs, Month32Hits, Month32UUs, Month33Hits, Month33UUs, Month34Hits, Month34UUs, Month35Hits, Month35UUs, Month36Hits, Month36UUs FROM AnalyticsItemData;
        END
        ELSE
        BEGIN
            SELECT PartitionId, EventType, ScopeId, AggregationLevel, ItemUri, ItemHash, LastProcessingTime, LastProcessingHitsCount, TotalHitsCount, LastProcessingUUsCount, TotalUUsCount, Day00Hits, Day00UUs, Day01Hits, Day01UUs, Day02Hits, Day02UUs, Day03Hits, Day03UUs, Day04Hits, Day04UUs, Day05Hits, Day05UUs, Day06Hits, Day06UUs, Day07Hits, Day07UUs, Day08Hits, Day08UUs, Day09Hits, Day09UUs, Day10Hits, Day10UUs, Day11Hits, Day11UUs, Day12Hits, Day12UUs, Day13Hits, Day13UUs, Day14Hits, Day14UUs, Month00Hits, Month00UUs, Month01Hits, Month01UUs, Month02Hits, Month02UUs, Month03Hits, Month03UUs, Month04Hits, Month04UUs, Month05Hits, Month05UUs, Month06Hits, Month06UUs, Month07Hits, Month07UUs, Month08Hits, Month08UUs, Month09Hits, Month09UUs, Month10Hits, Month10UUs, Month11Hits, Month11UUs, Month12Hits, Month12UUs, Month13Hits, Month13UUs, Month14Hits, Month14UUs, Month15Hits, Month15UUs, Month16Hits, Month16UUs, Month17Hits, Month17UUs, Month18Hits, Month18UUs, Month19Hits, Month19UUs, Month20Hits, Month20UUs, Month21Hits, Month21UUs, Month22Hits, Month22UUs, Month23Hits, Month23UUs, Month24Hits, Month24UUs, Month25Hits, Month25UUs, Month26Hits, Month26UUs, Month27Hits, Month27UUs, Month28Hits, Month28UUs, Month29Hits, Month29UUs, Month30Hits, Month30UUs, Month31Hits, Month31UUs, Month32Hits, Month32UUs, Month33Hits, Month33UUs, Month34Hits, Month34UUs, Month35Hits, Month35UUs, Month36Hits, Month36UUs FROM AnalyticsItemData WHERE PartitionId < @ReadSubRangePoint;
        END
        IF @ReadSubRangePoint IS NULL
        BEGIN
            SELECT PartitionId, ReportType, ScopeId, ItemUri, ItemHash, LastProcessingTime, LastProcessingHitsCount, TotalHitsCount, Day00Hits, Day00UUs, Day01Hits, Day01UUs, Day02Hits, Day02UUs, Day03Hits, Day03UUs, Day04Hits, Day04UUs, Day05Hits, Day05UUs, Day06Hits, Day06UUs, Day07Hits, Day07UUs, Day08Hits, Day08UUs, Day09Hits, Day09UUs, Day10Hits, Day10UUs, Day11Hits, Day11UUs, Day12Hits, Day12UUs, Day13Hits, Day13UUs, Day14Hits, Day14UUs, Month00Hits, Month00UUs, Month01Hits, Month01UUs, Month02Hits, Month02UUs, Month03Hits, Month03UUs, Month04Hits, Month04UUs, Month05Hits, Month05UUs, Month06Hits, Month06UUs, Month07Hits, Month07UUs, Month08Hits, Month08UUs, Month09Hits, Month09UUs, Month10Hits, Month10UUs, Month11Hits, Month11UUs, Month12Hits, Month12UUs, Month13Hits, Month13UUs, Month14Hits, Month14UUs, Month15Hits, Month15UUs FROM SearchReportsData;
        END
        ELSE
        BEGIN
            SELECT PartitionId, ReportType, ScopeId, ItemUri, ItemHash, LastProcessingTime, LastProcessingHitsCount, TotalHitsCount, Day00Hits, Day00UUs, Day01Hits, Day01UUs, Day02Hits, Day02UUs, Day03Hits, Day03UUs, Day04Hits, Day04UUs, Day05Hits, Day05UUs, Day06Hits, Day06UUs, Day07Hits, Day07UUs, Day08Hits, Day08UUs, Day09Hits, Day09UUs, Day10Hits, Day10UUs, Day11Hits, Day11UUs, Day12Hits, Day12UUs, Day13Hits, Day13UUs, Day14Hits, Day14UUs, Month00Hits, Month00UUs, Month01Hits, Month01UUs, Month02Hits, Month02UUs, Month03Hits, Month03UUs, Month04Hits, Month04UUs, Month05Hits, Month05UUs, Month06Hits, Month06UUs, Month07Hits, Month07UUs, Month08Hits, Month08UUs, Month09Hits, Month09UUs, Month10Hits, Month10UUs, Month11Hits, Month11UUs, Month12Hits, Month12UUs, Month13Hits, Month13UUs, Month14Hits, Month14UUs, Month15Hits, Month15UUs FROM SearchReportsData WHERE PartitionId < @ReadSubRangePoint;
        END
        IF @ReadSubRangePoint IS NULL
        BEGIN
            SELECT PartitionId, ItemUri, ItemHash, LastProcessingTime, RecsData FROM RecsItemData;
        END
        ELSE
        BEGIN
            SELECT PartitionId, ItemUri, ItemHash, LastProcessingTime, RecsData FROM RecsItemData WHERE PartitionId < @ReadSubRangePoint;
        END
        IF @ReadSubRangePoint IS NULL
        BEGIN
            SELECT PartitionId, EventTypeDefinitions, Options, Filters, LastUpdateTime, Version FROM TenantSettings;
        END
        ELSE
        BEGIN
            SELECT PartitionId, EventTypeDefinitions, Options, Filters, LastUpdateTime, Version FROM TenantSettings WHERE PartitionId < @ReadSubRangePoint;
        END
        IF @ReadSubRangePoint IS NULL
        BEGIN
            SELECT PartitionId, DeleteScope, EventType, LastUpdateTime FROM PendingDelete;
        END
        ELSE
        BEGIN
            SELECT PartitionId, DeleteScope, EventType, LastUpdateTime FROM PendingDelete WHERE PartitionId < @ReadSubRangePoint;
        END
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM DataRange
                       WHERE ((@InitialRangeStart IS NULL AND RangeStart IS NULL) OR @InitialRangeStart = RangeStart) AND
                             ((@InitialRangeEnd IS NULL AND RangeEnd IS NULL) OR @InitialRangeEnd = RangeEnd) AND
                             UpperSubRangeMode = 1 AND
                             dbo.[fn_CompareRangePoints](UpperSubRangePoint, @ReadSubRangePoint) = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO On_Error;
        END
        SELECT PartitionId, EventType, ScopeId, AggregationLevel, ItemUri, ItemHash, LastProcessingTime, LastProcessingHitsCount, TotalHitsCount, LastProcessingUUsCount, TotalUUsCount, Day00Hits, Day00UUs, Day01Hits, Day01UUs, Day02Hits, Day02UUs, Day03Hits, Day03UUs, Day04Hits, Day04UUs, Day05Hits, Day05UUs, Day06Hits, Day06UUs, Day07Hits, Day07UUs, Day08Hits, Day08UUs, Day09Hits, Day09UUs, Day10Hits, Day10UUs, Day11Hits, Day11UUs, Day12Hits, Day12UUs, Day13Hits, Day13UUs, Day14Hits, Day14UUs, Month00Hits, Month00UUs, Month01Hits, Month01UUs, Month02Hits, Month02UUs, Month03Hits, Month03UUs, Month04Hits, Month04UUs, Month05Hits, Month05UUs, Month06Hits, Month06UUs, Month07Hits, Month07UUs, Month08Hits, Month08UUs, Month09Hits, Month09UUs, Month10Hits, Month10UUs, Month11Hits, Month11UUs, Month12Hits, Month12UUs, Month13Hits, Month13UUs, Month14Hits, Month14UUs, Month15Hits, Month15UUs, Month16Hits, Month16UUs, Month17Hits, Month17UUs, Month18Hits, Month18UUs, Month19Hits, Month19UUs, Month20Hits, Month20UUs, Month21Hits, Month21UUs, Month22Hits, Month22UUs, Month23Hits, Month23UUs, Month24Hits, Month24UUs, Month25Hits, Month25UUs, Month26Hits, Month26UUs, Month27Hits, Month27UUs, Month28Hits, Month28UUs, Month29Hits, Month29UUs, Month30Hits, Month30UUs, Month31Hits, Month31UUs, Month32Hits, Month32UUs, Month33Hits, Month33UUs, Month34Hits, Month34UUs, Month35Hits, Month35UUs, Month36Hits, Month36UUs FROM AnalyticsItemData WHERE PartitionId >= @ReadSubRangePoint;
        SELECT PartitionId, ReportType, ScopeId, ItemUri, ItemHash, LastProcessingTime, LastProcessingHitsCount, TotalHitsCount, Day00Hits, Day00UUs, Day01Hits, Day01UUs, Day02Hits, Day02UUs, Day03Hits, Day03UUs, Day04Hits, Day04UUs, Day05Hits, Day05UUs, Day06Hits, Day06UUs, Day07Hits, Day07UUs, Day08Hits, Day08UUs, Day09Hits, Day09UUs, Day10Hits, Day10UUs, Day11Hits, Day11UUs, Day12Hits, Day12UUs, Day13Hits, Day13UUs, Day14Hits, Day14UUs, Month00Hits, Month00UUs, Month01Hits, Month01UUs, Month02Hits, Month02UUs, Month03Hits, Month03UUs, Month04Hits, Month04UUs, Month05Hits, Month05UUs, Month06Hits, Month06UUs, Month07Hits, Month07UUs, Month08Hits, Month08UUs, Month09Hits, Month09UUs, Month10Hits, Month10UUs, Month11Hits, Month11UUs, Month12Hits, Month12UUs, Month13Hits, Month13UUs, Month14Hits, Month14UUs, Month15Hits, Month15UUs FROM SearchReportsData WHERE PartitionId >= @ReadSubRangePoint;
        SELECT PartitionId, ItemUri, ItemHash, LastProcessingTime, RecsData FROM RecsItemData WHERE PartitionId >= @ReadSubRangePoint;
        SELECT PartitionId, EventTypeDefinitions, Options, Filters, LastUpdateTime, Version FROM TenantSettings WHERE PartitionId >= @ReadSubRangePoint;
        SELECT PartitionId, DeleteScope, EventType, LastUpdateTime FROM PendingDelete WHERE PartitionId >= @ReadSubRangePoint;
    END
ON_ERROR:
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_ClearPartitions' + N']') AND type = 'P') DROP PROCEDURE [dbo].[proc_ClearPartitions]
GO
CREATE PROCEDURE dbo.[proc_ClearPartitions]
    @RangeStart varbinary(32) OUTPUT,
    @RangeEnd varbinary(32) OUTPUT,
    @Limit int
AS
    SET NOCOUNT ON
    BEGIN TRANSACTION
    EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 1;
    DECLARE @ChunkEnd varbinary(32);
    DECLARE @ChunkCount int;
    DECLARE @Partitions TABLE(PartitionKey varbinary(32));
    INSERT INTO @Partitions
    SELECT TOP(@Limit) PartitionId
    FROM fn_GetAllPartitions()
    WHERE PartitionId >= @RangeStart AND (PartitionId < @RangeEnd OR @RangeEnd IS NULL) 
    ORDER BY PartitionId ASC
    SELECT @ChunkCount = COUNT(1)
    FROM @Partitions
    IF (@ChunkCount = 0)
    BEGIN
    GOTO DONE
    END
    SELECT TOP 1 @ChunkEnd = PartitionKey
    FROM @Partitions
    ORDER BY PartitionKey DESC
    DELETE
    FROM AnalyticsItemData
    WHERE PartitionId >= @RangeStart AND PartitionId <= @ChunkEnd
    DELETE
    FROM SearchReportsData
    WHERE PartitionId >= @RangeStart AND PartitionId <= @ChunkEnd
    DELETE
    FROM RecsItemData
    WHERE PartitionId >= @RangeStart AND PartitionId <= @ChunkEnd
    DELETE
    FROM TenantSettings
    WHERE PartitionId >= @RangeStart AND PartitionId <= @ChunkEnd
    DELETE
    FROM PendingDelete
    WHERE PartitionId >= @RangeStart AND PartitionId <= @ChunkEnd
    DONE:
    SELECT @ChunkCount
    COMMIT TRANSACTION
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
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'fn_GetAllPartitions' + N']') AND type = 'IF') DROP FUNCTION [dbo].[fn_GetAllPartitions]
GO
CREATE FUNCTION [dbo].[fn_GetAllPartitions]
(
)
RETURNS TABLE AS RETURN
    SELECT PartitionId, 1 AS Weight FROM AnalyticsItemData WITH(NOLOCK)
    UNION SELECT PartitionId, 1 AS Weight FROM SearchReportsData WITH(NOLOCK)
    UNION SELECT PartitionId, 1 AS Weight FROM RecsItemData WITH(NOLOCK)
    UNION SELECT PartitionId, 1 AS Weight FROM TenantSettings WITH(NOLOCK)
    UNION SELECT PartitionId, 1 AS Weight FROM PendingDelete WITH(NOLOCK)
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'fn_GetMonthSlot') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.fn_GetMonthSlot
GO
CREATE FUNCTION dbo.fn_GetMonthSlot(@dt datetime, @offsetUTC int = 0)
RETURNS int
AS
    BEGIN
        SET @dt = DATEADD(hour, @offsetUTC,  @dt)
        RETURN DATEDIFF(month, '1900-01-01', @dt) % 37
    END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'fn_GetMonthSlotSearch') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.fn_GetMonthSlotSearch
GO
CREATE FUNCTION dbo.fn_GetMonthSlotSearch(@dt datetime, @offsetUTC int = 0)
RETURNS int
AS
    BEGIN
        SET @dt = DATEADD(hour, @offsetUTC,  @dt)
        RETURN DATEDIFF(month, '1900-01-01', @dt) % 16
    END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'fn_GetFirstDayOfMonth') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.fn_GetFirstDayOfMonth
GO
CREATE FUNCTION dbo.fn_GetFirstDayOfMonth(@dt datetime)
RETURNS datetime
AS
    BEGIN
        RETURN DATEADD(day, 1 - DATEPART(day, @dt), @dt)
    END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'fn_GetDaySlot') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.fn_GetDaySlot
GO
CREATE FUNCTION dbo.fn_GetDaySlot(@dt datetime, @offsetUTC int = 0)
RETURNS int
AS
    BEGIN
        SET @dt = DATEADD(hour, @offsetUTC,  @dt)
        RETURN DATEDIFF(day, '1900-01-01', @dt) % 15
    END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'fn_MaxInt') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.fn_MaxInt
GO
CREATE FUNCTION dbo.fn_MaxInt(@Int1 int, @Int2 int)
RETURNS int
AS
    BEGIN
        IF @Int1 >= @Int2
            RETURN @Int1
        ELSE
            RETURN @Int2
        RETURN NULL --Never Hit
    END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'fn_GetItemHash') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.fn_GetItemHash
GO
CREATE FUNCTION dbo.fn_GetItemHash(@itemUri nvarchar(4000))
RETURNS int
AS
    BEGIN
        RETURN CHECKSUM(@itemUri)
    END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_UpsertAnalyticsItemData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_UpsertAnalyticsItemData
GO
CREATE PROCEDURE dbo.proc_AR_UpsertAnalyticsItemData
        @EventType int,
        @PartitionId varbinary(32),
        @AggregationLevel int,
        @ScopeId uniqueidentifier,
        @ItemUri nvarchar(4000),
        @LastProcessingTime datetime,
        @OffsetUTC int,
        @LastProcessingHitsCount int,
        @LastProcessingUUsCount int = 0,
        @TotalCachedHitsCount int = 0,
        @TotalCachedUUsCount int = 0
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 1) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        DECLARE @daySlot int
        SET @daySlot = dbo.fn_GetDaySlot(@LastProcessingTime, @OffsetUTC)
        DECLARE @monthSlot int
        SET @monthSlot = dbo.fn_GetMonthSlot(@LastProcessingTime, @OffsetUTC)
        DECLARE @ItemHash int
        SET @ItemHash = dbo.fn_GetItemHash(@ItemUri)
        DECLARE @OldProcessingTime datetime
        DECLARE @TotalHitsCount int
        DECLARE @TotalUUsCount int
        DECLARE @CrtDayHits int
        DECLARE @CrtDayUUs int
        DECLARE @CrtMonthHits int
        DECLARE @CrtMonthUUs int
        DECLARE @sqlSelect nvarchar(max)
        SET @sqlSelect =    'SET NOCOUNT ON ' +
                            'SELECT @OldProcessingTime = LastProcessingTime, @TotalHitsCount = TotalHitsCount, @TotalUUsCount = TotalUUsCount, ' +
                                '@CrtDayHits = Day' + REPLACE(STR(@daySlot, 2, 0), ' ', '0') + 'Hits, ' +
                                '@CrtMonthHits = Month' + REPLACE(STR(@monthSlot, 2, 0), ' ', '0') + 'Hits, ' +
                                '@CrtDayUUs = Day' + REPLACE(STR(@daySlot, 2, 0), ' ', '0') + 'UUs, ' +
                                '@CrtMonthUUs = Month' + REPLACE(STR(@monthSlot, 2, 0), ' ', '0') + 'UUs ' +
                            'FROM TVF_AnalyticsItemData_PartitionIdEventTypeItemHash(@PartitionId, @EventType, @ItemHash)' +
                            'WHERE ItemUri = @ItemUri'
        EXEC sp_executesql @sqlSelect,
                    N'@EventType int, @PartitionId varbinary(32), @ItemHash int, @ItemUri nvarchar(4000),
                        @OldProcessingTime datetime OUTPUT, @TotalHitsCount int OUTPUT, @TotalUUsCount int OUTPUT,
                        @CrtDayHits int OUTPUT, @CrtMonthHits int OUTPUT, @CrtDayUUs int OUTPUT, @CrtMonthUUs int OUTPUT',
                    @EventType, @PartitionId, @ItemHash, @ItemUri,
                        @OldProcessingTime OUTPUT, @TotalHitsCount OUTPUT, @TotalUUsCount OUTPUT,
                        @CrtDayHits OUTPUT, @CrtMonthHits OUTPUT, @CrtDayUUs OUTPUT, @CrtMonthUUs OUTPUT
        IF (@@ROWCOUNT > 0)
        BEGIN
            IF (@LastProcessingTime > @OldProcessingTime)
            BEGIN
                IF @TotalUUsCount is null
                    SET @TotalUUsCount = 0
                IF @CrtDayHits is null
                    SET @CrtDayHits = 0
                IF @CrtDayUUs is null
                    SET @CrtDayUUs = 0
                IF @CrtMonthHits is null
                    SET @CrtMonthHits = 0
                IF @CrtMonthUUs is null
                    SET @CrtMonthUUs = 0
                DECLARE @oldDaySlot int
                SET @oldDaySlot = dbo.fn_GetDaySlot(@OldProcessingTime, @OffsetUTC)
                DECLARE @oldMonthSlot int
                SET @oldMonthSlot = dbo.fn_GetMonthSlot(@OldProcessingTime, @OffsetUTC)
                DECLARE @newDayHits int
                DECLARE @newDayUUs int
                DECLARE @newMonthHits int
                DECLARE @newMonthUUs int
                DECLARE @daysToReset int
                SET @daysToReset = 0
                DECLARE @monthsToReset int
                SET @monthsToReset = 0
                SET @TotalHitsCount = dbo.fn_MaxInt(@TotalHitsCount + @LastProcessingHitsCount, @TotalCachedHitsCount)
                SET @TotalUUsCount = dbo.fn_MaxInt(@TotalUUsCount + @LastProcessingUUsCount, @TotalCachedUUsCount)
                IF DATEPART(dy, @LastProcessingTime) = DATEPART(dy, @OldProcessingTime) AND
                            DATEPART(yy, @LastProcessingTime) = DATEPART(yy, @OldProcessingTime)
                    BEGIN
                        SET @newDayHits = @CrtDayHits + @LastProcessingHitsCount
                        SET @newDayUUs = @LastProcessingUUsCount
                    END
                ELSE
                    BEGIN
                        SET @newDayHits = @LastProcessingHitsCount
                        SET @newDayUUs = @LastProcessingUUsCount
                        SET @daysToReset = DATEDIFF(d, @OldProcessingTime, @LastProcessingTime) - 1
                        IF @daysToReset > 15 - 1
                        BEGIN
                            SET @daysToReset = 15 - 1
                        END
                    END
                IF DATEPART(m, @LastProcessingTime) = DATEPART(m, @OldProcessingTime) AND
                            DATEPART(yy, @LastProcessingTime) = DATEPART(yy, @OldProcessingTime)
                    BEGIN
                        SET @newMonthHits = @CrtMonthHits + @LastProcessingHitsCount
                        SET @newMonthUUs = @CrtMonthUUs + @LastProcessingUUsCount
                    END
                ELSE
                    BEGIN
                        SET @newMonthHits = @LastProcessingHitsCount
                        SET @newMonthUUs = @LastProcessingUUsCount
                        SET @monthsToReset = DATEDIFF(m, @OldProcessingTime, @LastProcessingTime) - 1
                        IF @monthsToReset > 37 - 1
                        BEGIN
                            SET @monthsToReset = 37 - 1
                        END
                    END
                DECLARE @sqlUpdate nvarchar(max)
                SET @sqlUpdate = 'SET NOCOUNT ON ' +
                                'UPDATE AD ' +
                                'SET LastProcessingTime = @LastProcessingTime, ' +
                                'LastProcessingHitsCount = @LastProcessingHitsCount, ' +
                                'LastProcessingUUsCount = @LastProcessingUUsCount, ' +
                                'TotalHitsCount = @TotalHitsCount, ' +
                                'TotalUUsCount = @TotalUUsCount, ' +
                                'Day' + REPLACE(STR(@daySlot, 2, 0), ' ', '0') + 'Hits = @newDayHits, ' +
                                'Day' + REPLACE(STR(@daySlot, 2, 0), ' ', '0') + 'UUs = @newDayUUs, ' +
                                'Month' + REPLACE(STR(@monthSlot, 2, 0), ' ', '0') + 'Hits = @newMonthHits, ' +
                                'Month' + REPLACE(STR(@monthSlot, 2, 0), ' ', '0') + 'UUs = @newMonthUUs '
                DECLARE @resetSlot int
                WHILE (@daysToReset > 0)
                BEGIN
                    SET @resetSlot = (@daySlot - @daysToReset + 15) % 15
                    SET @sqlUpdate = @sqlUpdate +
                                ', Day' + REPLACE(STR(@resetSlot, 2, 0), ' ', '0') + 'Hits = 0 ' +
                                ', Day' + REPLACE(STR(@resetSlot, 2, 0), ' ', '0') + 'UUs = 0 '
                    SET @daysToReset = @daysToReset -1
                END
                WHILE (@monthsToReset > 0)
                BEGIN
                    SET @resetSlot = (@monthSlot - @monthsToReset + 37) % 37
                    SET @sqlUpdate = @sqlUpdate +
                                ', Month' + REPLACE(STR(@resetSlot, 2, 0), ' ', '0') + 'Hits = 0 ' +
                                ', Month' + REPLACE(STR(@resetSlot, 2, 0), ' ', '0') + 'UUs = 0 '
                    SET @monthsToReset = @monthsToReset -1
                END
                SET @sqlUpdate = @sqlUpdate +
                                'FROM TVF_AnalyticsItemData_PartitionIdEventTypeItemHash(@PartitionId, @EventType, @ItemHash) AS AD ' +
                                'WHERE AD.ItemUri = @ItemUri'
                EXEC sp_executesql @sqlUpdate,
                        N'@EventType int, @PartitionId varbinary(32), @ItemHash int, @ItemUri nvarchar(4000),
                            @LastProcessingTime datetime, @LastProcessingHitsCount int, @LastProcessingUUsCount int,
                            @TotalHitsCount int, @TotalUUsCount int, @newDayHits int, @newDayUUs int, @newMonthHits int, @newMonthUUs int',
                        @EventType, @PartitionId, @ItemHash, @ItemUri,
                            @LastProcessingTime, @LastProcessingHitsCount, @LastProcessingUUsCount,
                            @TotalHitsCount, @TotalUUsCount, @newDayHits, @newDayUUs, @newMonthHits, @newMonthUUs
            END
        END
        ELSE
        BEGIN
            SET @TotalHitsCount = dbo.fn_MaxInt(@LastProcessingHitsCount, @TotalCachedHitsCount)
            SET @TotalUUsCount = dbo.fn_MaxInt(@LastProcessingUUsCount, @TotalCachedUUsCount)
            DECLARE @sqlInsert nvarchar(max)
            SET @sqlInsert =    'SET NOCOUNT ON ' +
                                'INSERT INTO AnalyticsItemData(EventType, PartitionId, AggregationLevel, ScopeId, ItemUri, ItemHash, ' +
                                    'LastProcessingTime, LastProcessingHitsCount, LastProcessingUUsCount, TotalHitsCount, TotalUUsCount, ' +
                                    'Day' + REPLACE(STR(@daySlot, 2, 0), ' ', '0') + 'Hits, ' +
                                    'Month' + REPLACE(STR(@monthSlot, 2, 0), ' ', '0') + 'Hits, ' +
                                    'Day' + REPLACE(STR(@daySlot, 2, 0), ' ', '0') + 'UUs, ' +
                                    'Month' + REPLACE(STR(@monthSlot, 2, 0), ' ', '0') + 'UUs)' +
                                'VALUES (@EventType, @PartitionId, @AggregationLevel, @ScopeId, @ItemUri, @ItemHash, ' +
                                    '@LastProcessingTime, @LastProcessingHitsCount, @LastProcessingUUsCount, @TotalHitsCount, @TotalUUsCount, ' +
                                    '@LastProcessingHitsCount, @LastProcessingHitsCount, @LastProcessingUUsCount, @LastProcessingUUsCount)'
            EXEC sp_executesql @sqlInsert,
                    N'@EventType int, @PartitionId varbinary(32), @AggregationLevel int, @ScopeId uniqueidentifier, @ItemUri nvarchar(4000), @ItemHash int,
                        @LastProcessingTime datetime, @LastProcessingHitsCount int, @LastProcessingUUsCount int, @TotalHitsCount int, @TotalUUsCount int',
                    @EventType, @PartitionId, @AggregationLevel, @ScopeId, @ItemUri, @ItemHash,
                        @LastProcessingTime, @LastProcessingHitsCount, @LastProcessingUUsCount, @TotalHitsCount, @TotalUUsCount
            SET @OldProcessingTime = DATEADD(day, -1, @LastProcessingTime)
        END
        SELECT @OldProcessingTime AS OldProcessingTime, *
        FROM TVF_AnalyticsItemData_PartitionIdEventTypeItemHash(@PartitionId, @EventType, @ItemHash)
        WHERE ItemUri = @ItemUri
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_GetAnalyticsItemData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_GetAnalyticsItemData
GO
CREATE PROCEDURE dbo.proc_AR_GetAnalyticsItemData
        @EventType int,
        @PartitionId varbinary(32),
        @ItemUri nvarchar(4000)
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 0) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        DECLARE @ItemHash int
        SET @ItemHash = dbo.fn_GetItemHash(@ItemUri)
        SELECT *
        FROM
            TVF_AnalyticsItemData_PartitionIdEventTypeItemHash(@PartitionId, @EventType, @ItemHash)
        WHERE
            ItemUri = @ItemUri
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_UpsertRecsItemData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_UpsertRecsItemData
GO
CREATE PROCEDURE dbo.proc_AR_UpsertRecsItemData
        @PartitionId varbinary(32),
        @ItemUri nvarchar(4000),
        @LastProcessingTime datetime,
        @RecsData varbinary(8000)
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 1) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        DECLARE @ItemHash int
        SET @ItemHash = dbo.fn_GetItemHash(@ItemUri)
        SELECT
            LastProcessingTime
        FROM
            TVF_RecsItemData_PartitionIdItemHash(@PartitionId, @ItemHash)
        WHERE
            ItemUri = @ItemUri
        IF (@@ROWCOUNT > 0)
        BEGIN
            UPDATE
                RD
            SET
                LastProcessingTime = @LastProcessingTime,
                RecsData = @RecsData
            FROM
                TVF_RecsItemData_PartitionIdItemHash(@PartitionId, @ItemHash) AS RD
            WHERE
                RD.ItemUri = @ItemUri
        END
        ELSE
        BEGIN
            INSERT INTO RecsItemData
                (PartitionId, ItemUri, ItemHash, LastProcessingTime, RecsData)
            VALUES
                (@PartitionId, @ItemUri, @ItemHash, @LastProcessingTime, @RecsData)
        END
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_GetRecsItemData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_GetRecsItemData
GO
CREATE PROCEDURE dbo.proc_AR_GetRecsItemData
        @PartitionId varbinary(32),
        @ItemUri nvarchar(4000)
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 0) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        DECLARE @ItemHash int
        SET @ItemHash = dbo.fn_GetItemHash(@ItemUri)
        SELECT *
        FROM
            TVF_RecsItemData_PartitionIdItemHash(@PartitionId, @ItemHash)
        WHERE
            ItemUri = @ItemUri
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_GetAnalyticsBatchData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_GetAnalyticsBatchData
GO
CREATE PROCEDURE dbo.proc_AR_GetAnalyticsBatchData
        @EventType int,
        @LastPartitionId varbinary(32),
        @LastItemHash int,
        @ScopeType int,
        @BatchSize int,
        @RangeStart varbinary(32) OUTPUT,
        @RangeEnd varbinary(32) OUTPUT
AS
    SET NOCOUNT ON BEGIN TRANSACTION DECLARE @InitialRangeStart varbinary(32) SET @InitialRangeStart = @RangeStart EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 0; IF (@InitialRangeStart = @RangeStart) BEGIN
        SELECT TOP (@BatchSize)
            *
        FROM
            TVF_AnalyticsItemData_PartitionIdGEQEventType(@LastPartitionId, @EventType)
        WHERE
            (
                (PartitionId = @LastPartitionId AND ItemHash > @LastItemHash) OR
                (@ScopeType = 0 AND PartitionId > @LastPartitionId)
            ) AND
            (PartitionId >= @RangeStart AND (PartitionId < @RangeEnd OR @RangeEnd IS NULL))
        ORDER BY
            PartitionId, ItemHash
            ASC
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_GetAnalyticsBatchGlobalData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_GetAnalyticsBatchGlobalData
GO
CREATE PROCEDURE dbo.proc_AR_GetAnalyticsBatchGlobalData
        @EventType int,
        @LastPartitionId varbinary(32),
        @LastItemHash int,
        @Since datetime,
        @BatchSize int,
        @RangeStart varbinary(32) OUTPUT,
        @RangeEnd varbinary(32) OUTPUT
AS
    SET NOCOUNT ON BEGIN TRANSACTION DECLARE @InitialRangeStart varbinary(32) SET @InitialRangeStart = @RangeStart EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 0; IF (@InitialRangeStart = @RangeStart) BEGIN
        SELECT TOP (@BatchSize)
            *
        FROM
            TVF_AnalyticsItemData_AggregationLevelEventTypeLastProcessingTimeGT(2, @EventType, @Since)
        WHERE
            (
                (PartitionId = @LastPartitionId AND ItemHash > @LastItemHash) OR
                PartitionId > @LastPartitionId
            ) AND
            (PartitionId >= @RangeStart AND (PartitionId < @RangeEnd OR @RangeEnd IS NULL))
        ORDER BY
            PartitionId, ItemHash
            ASC
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_GetRecsBatchData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_GetRecsBatchData
GO
CREATE PROCEDURE dbo.proc_AR_GetRecsBatchData
        @LastPartitionId varbinary(32),
        @LastItemHash int,
        @ScopeType int,
        @BatchSize int,
        @RangeStart varbinary(32) OUTPUT,
        @RangeEnd varbinary(32) OUTPUT
AS
    SET NOCOUNT ON BEGIN TRANSACTION DECLARE @InitialRangeStart varbinary(32) SET @InitialRangeStart = @RangeStart EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 0; IF (@InitialRangeStart = @RangeStart) BEGIN
        SELECT TOP (@BatchSize)
            *
        FROM
            TVF_RecsItemData_PartitionIdGEQ(@LastPartitionId)
        WHERE
            ((PartitionId = @LastPartitionId AND ItemHash > @LastItemHash) OR
                (@ScopeType = 0 AND PartitionId > @LastPartitionId)) AND
            (PartitionId >= @RangeStart AND (PartitionId < @RangeEnd OR @RangeEnd IS NULL))
        ORDER BY
            PartitionId, ItemHash
            ASC
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_DeleteAnalyticsItemData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_DeleteAnalyticsItemData
GO
CREATE PROCEDURE dbo.proc_AR_DeleteAnalyticsItemData
        @PartitionId varbinary(32),
        @EventType int,
        @ItemId nvarchar(4000)
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 1) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        DECLARE @ItemHash int
        SET @ItemHash = dbo.fn_GetItemHash(@ItemId)
        DELETE
        FROM
            [dbo].[AnalyticsItemData]
        WHERE
            PartitionId = @PartitionId AND
            EventType = @EventType AND
            ItemHash = @ItemHash AND
            ItemUri = @ItemId
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_DeleteRecsItemData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_DeleteRecsItemData
GO
CREATE PROCEDURE dbo.proc_AR_DeleteRecsItemData
        @PartitionId varbinary(32),
        @ItemId nvarchar(4000)
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 1) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        DECLARE @ItemHash int
        SET @ItemHash = dbo.fn_GetItemHash(@ItemId)
        DELETE
        FROM
            [dbo].[RecsItemData]
        WHERE
            PartitionId = @PartitionId AND
            ItemHash = @ItemHash AND
            ItemUri = @ItemId
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_DeleteEventTypeSiteItemData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_DeleteEventTypeSiteItemData
GO
CREATE PROCEDURE dbo.proc_AR_DeleteEventTypeSiteItemData
        @EventType int,
        @PartitionId varbinary(32)
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 1) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        WHILE EXISTS
        (
            SELECT TOP 1 1 FROM TVF_AnalyticsItemData_PartitionIdEventType(@PartitionId, @EventType)
        )
        BEGIN
            DELETE TOP (1000) FROM TVF_AnalyticsItemData_PartitionIdEventType(@PartitionId, @EventType)
        END
    END COMMIT TRANSACTION
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_DeleteEventTypeTenantItemData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_DeleteEventTypeTenantItemData
GO
CREATE PROCEDURE dbo.proc_AR_DeleteEventTypeTenantItemData
        @EventType int,
        @RangeStart varbinary(32) OUTPUT,
        @RangeEnd varbinary(32) OUTPUT
AS
    SET NOCOUNT ON BEGIN TRANSACTION DECLARE @InitialRangeStart varbinary(32) SET @InitialRangeStart = @RangeStart EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 1; IF (@InitialRangeStart = @RangeStart) BEGIN
        WHILE EXISTS
        (
            SELECT TOP 1 1 FROM TVF_AnalyticsItemData_PartitionIdGEQEventType(@RangeStart, @EventType)
            WHERE
                PartitionId <= @RangeEnd
        )
        BEGIN
            DELETE TOP (1000) FROM TVF_AnalyticsItemData_PartitionIdGEQEventType(@RangeStart, @EventType)
            WHERE
                PartitionId <= @RangeEnd
        END
    END COMMIT TRANSACTION
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_DeleteRecsSiteItemData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_DeleteRecsSiteItemData
GO
CREATE PROCEDURE dbo.proc_AR_DeleteRecsSiteItemData
        @PartitionId varbinary(32)
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 1) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        WHILE EXISTS
        (
            SELECT TOP 1 1 FROM TVF_RecsItemData_PartitionId(@PartitionId)
        )
        BEGIN
            DELETE TOP (1000) FROM TVF_RecsItemData_PartitionId(@PartitionId)
        END
    END COMMIT TRANSACTION
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_DeleteRecsTenantItemData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_DeleteRecsTenantItemData
GO
CREATE PROCEDURE dbo.proc_AR_DeleteRecsTenantItemData
        @RangeStart varbinary(32) OUTPUT,
        @RangeEnd varbinary(32) OUTPUT
AS
    SET NOCOUNT ON BEGIN TRANSACTION DECLARE @InitialRangeStart varbinary(32) SET @InitialRangeStart = @RangeStart EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 1; IF (@InitialRangeStart = @RangeStart) BEGIN
        WHILE EXISTS
        (
            SELECT TOP 1 1 FROM TVF_RecsItemData_PartitionIdGEQ(@RangeStart)
            WHERE
                PartitionId <= @RangeEnd
        )
        BEGIN
            DELETE TOP (1000) FROM TVF_RecsItemData_PartitionIdGEQ(@RangeStart)
            WHERE
                PartitionId <= @RangeEnd
        END
    END COMMIT TRANSACTION
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_DeleteSearchTenantData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_DeleteSearchTenantData
GO
CREATE PROCEDURE dbo.proc_AR_DeleteSearchTenantData
        @RangeStart varbinary(32) OUTPUT,
        @RangeEnd varbinary(32) OUTPUT
AS
    SET NOCOUNT ON BEGIN TRANSACTION DECLARE @InitialRangeStart varbinary(32) SET @InitialRangeStart = @RangeStart EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 1; IF (@InitialRangeStart = @RangeStart) BEGIN
        WHILE EXISTS
        (
            SELECT TOP 1 1 FROM TVF_SearchReportsData_PartitionIdGEQ(@RangeStart)
            WHERE
                PartitionId <= @RangeEnd
        )
        BEGIN
            DELETE TOP (1000) FROM TVF_SearchReportsData_PartitionIdGEQ(@RangeStart)
            WHERE
                PartitionId <= @RangeEnd
        END
    END COMMIT TRANSACTION
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_UpsertSearchReportData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_UpsertSearchReportData
GO
CREATE PROCEDURE dbo.proc_AR_UpsertSearchReportData
        @ReportType int,
        @PartitionId varbinary(32),
        @ScopeId uniqueidentifier,
        @Query nvarchar(4000),
        @LastProcessingTime datetime,
        @LastProcessingHitsCount int
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 1) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        DECLARE @daySlot int
        SET @daySlot = dbo.fn_GetDaySlot(@LastProcessingTime, 0)
        DECLARE @monthSlot int
        SET @monthSlot = dbo.fn_GetMonthSlotSearch(@LastProcessingTime, 0)
        DECLARE @ItemHash int
        SET @ItemHash = dbo.fn_GetItemHash(@Query)
        DECLARE @OldProcessingTime datetime
        DECLARE @TotalHitsCount int
        DECLARE @CrtDayHits int
        DECLARE @CrtMonthHits int
        DECLARE @sqlSelect nvarchar(max)
        SET @sqlSelect =    'SET NOCOUNT ON ' +
                            'SELECT @OldProcessingTime = LastProcessingTime, @TotalHitsCount = TotalHitsCount, ' +
                                '@CrtDayHits = Day' + REPLACE(STR(@daySlot, 2, 0), ' ', '0') + 'Hits, ' +
                                '@CrtMonthHits = Month' + REPLACE(STR(@monthSlot, 2, 0), ' ', '0') + 'Hits ' +
                            'FROM TVF_SearchReportsData_PK(@PartitionId, @ReportType, @ItemHash, @Query, @ScopeId)'
        EXEC sp_executesql @sqlSelect,
                    N'@ReportType int, @PartitionId varbinary(32), @ScopeId uniqueidentifier, @ItemHash int, @Query nvarchar(4000),
                        @OldProcessingTime datetime OUTPUT, @TotalHitsCount int OUTPUT,
                        @CrtDayHits int OUTPUT, @CrtMonthHits int OUTPUT',
                    @ReportType, @PartitionId, @ScopeId, @ItemHash, @Query,
                        @OldProcessingTime OUTPUT, @TotalHitsCount OUTPUT,
                        @CrtDayHits OUTPUT, @CrtMonthHits OUTPUT
        IF (@@ROWCOUNT > 0)
        BEGIN
            IF (@LastProcessingTime > @OldProcessingTime)
            BEGIN
                IF @CrtDayHits is null
                    SET @CrtDayHits = 0
                IF @CrtMonthHits is null
                    SET @CrtMonthHits = 0
                DECLARE @oldDaySlot int
                SET @oldDaySlot = dbo.fn_GetDaySlot(@OldProcessingTime, 0)
                DECLARE @oldMonthSlot int
                SET @oldMonthSlot = dbo.fn_GetMonthSlotSearch(@OldProcessingTime, 0)
                DECLARE @newDayHits int
                DECLARE @newMonthHits int
                DECLARE @daysToReset int
                SET @daysToReset = 0
                DECLARE @monthsToReset int
                SET @monthsToReset = 0
                SET @TotalHitsCount = @TotalHitsCount + @LastProcessingHitsCount
                IF DATEPART(dy, @LastProcessingTime) = DATEPART(dy, @OldProcessingTime) AND
                            DATEPART(yy, @LastProcessingTime) = DATEPART(yy, @OldProcessingTime)
                    BEGIN
                        SET @newDayHits = @CrtDayHits + @LastProcessingHitsCount
                    END
                ELSE
                    BEGIN
                        SET @newDayHits = @LastProcessingHitsCount
                        SET @daysToReset = DATEDIFF(d, @OldProcessingTime, @LastProcessingTime) - 1
                        IF @daysToReset > 15 - 1
                        BEGIN
                            SET @daysToReset = 15 - 1
                        END
                    END
                IF DATEPART(m, @LastProcessingTime) = DATEPART(m, @OldProcessingTime) AND
                            DATEPART(yy, @LastProcessingTime) = DATEPART(yy, @OldProcessingTime)
                    BEGIN
                        SET @newMonthHits = @CrtMonthHits + @LastProcessingHitsCount
                    END
                ELSE
                    BEGIN
                        SET @newMonthHits = @LastProcessingHitsCount
                        SET @monthsToReset = DATEDIFF(m, @OldProcessingTime, @LastProcessingTime) - 1
                        IF @monthsToReset > 16 - 1
                        BEGIN
                            SET @monthsToReset = 16 - 1
                        END
                    END
                DECLARE @sqlUpdate nvarchar(max)
                SET @sqlUpdate = 'SET NOCOUNT ON ' +
                                'UPDATE SRD ' +
                                'SET LastProcessingTime = @LastProcessingTime, ' +
                                'LastProcessingHitsCount = @LastProcessingHitsCount, ' +
                                'TotalHitsCount = @TotalHitsCount, ' +
                                'Day' + REPLACE(STR(@daySlot, 2, 0), ' ', '0') + 'Hits = @newDayHits, ' +
                                'Month' + REPLACE(STR(@monthSlot, 2, 0), ' ', '0') + 'Hits = @newMonthHits '
                DECLARE @resetSlot int
                WHILE (@daysToReset > 0)
                BEGIN
                    SET @resetSlot = (@daySlot - @daysToReset + 15) % 15
                    SET @sqlUpdate = @sqlUpdate +
                                ', Day' + REPLACE(STR(@resetSlot, 2, 0), ' ', '0') + 'Hits = 0 '
                    SET @daysToReset = @daysToReset -1
                END
                WHILE (@monthsToReset > 0)
                BEGIN
                    SET @resetSlot = (@monthSlot - @monthsToReset + 16) % 16
                    SET @sqlUpdate = @sqlUpdate +
                                ', Month' + REPLACE(STR(@resetSlot, 2, 0), ' ', '0') + 'Hits = 0 '
                    SET @monthsToReset = @monthsToReset -1
                END
                SET @sqlUpdate = @sqlUpdate +
                                'FROM TVF_SearchReportsData_PK(@PartitionId, @ReportType, @ItemHash, @Query, @ScopeId) AS SRD'
                EXEC sp_executesql @sqlUpdate,
                        N'@ReportType int, @PartitionId varbinary(32), @ScopeId uniqueidentifier, @ItemHash int, @Query nvarchar(4000),
                            @LastProcessingTime datetime, @LastProcessingHitsCount int,
                            @TotalHitsCount int, @newDayHits int, @newMonthHits int',
                        @ReportType, @PartitionId, @ScopeId, @ItemHash, @Query,
                            @LastProcessingTime, @LastProcessingHitsCount,
                            @TotalHitsCount, @newDayHits, @newMonthHits
            END
        END
        ELSE
        BEGIN
            DECLARE @sqlInsert nvarchar(max)
            SET @sqlInsert =    'SET NOCOUNT ON ' +
                                'INSERT INTO SearchReportsData(ReportType, PartitionId, ScopeId, ItemUri, ItemHash, ' +
                                    'LastProcessingTime, LastProcessingHitsCount, TotalHitsCount, ' +
                                    'Day' + REPLACE(STR(@daySlot, 2, 0), ' ', '0') + 'Hits, ' +
                                    'Month' + REPLACE(STR(@monthSlot, 2, 0), ' ', '0') + 'Hits) ' +
                                'VALUES (@ReportType, @PartitionId, @ScopeId, @Query, @ItemHash, ' +
                                    '@LastProcessingTime, @LastProcessingHitsCount, @LastProcessingHitsCount, ' +
                                    '@LastProcessingHitsCount, @LastProcessingHitsCount)'
            EXEC sp_executesql @sqlInsert,
                    N'@ReportType int, @PartitionId varbinary(32), @ScopeId uniqueidentifier, @Query nvarchar(4000), @ItemHash int,
                        @LastProcessingTime datetime, @LastProcessingHitsCount int',
                    @ReportType, @PartitionId, @ScopeId, @Query, @ItemHash,
                        @LastProcessingTime, @LastProcessingHitsCount
            SET @OldProcessingTime = DATEADD(day, -1, @LastProcessingTime)
        END
        SELECT @OldProcessingTime AS OldProcessingTime, *
        FROM TVF_SearchReportsData_PK(@PartitionId, @ReportType, @ItemHash, @Query, @ScopeId)
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_GetTopSearchReport' AND type = 'P') DROP PROCEDURE dbo.proc_AR_GetTopSearchReport
GO
CREATE PROCEDURE dbo.proc_AR_GetTopSearchReport
        @ReportType int,
        @PartitionId varbinary(32),
        @MaxRows int,
        @TimeFrame tinyint,
        @ReportDate datetime = NULL
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 0) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        DECLARE @sqlSelect nvarchar(4000)
        DECLARE @daySlot int
        SET @ReportDate = CONVERT(date, @ReportDate)
        IF @TimeFrame = 0
            BEGIN
                SET @daySlot = dbo.fn_GetDaySlot(@ReportDate, 0)
                SET @sqlSelect =
                        'SET NOCOUNT ON ' +
                        'SELECT TOP(@MaxRows) ItemUri AS Query, Day' + REPLACE(STR(@daySlot, 2, 0), ' ', '0') + 'Hits AS Count, ScopeId ' +
                        'FROM TVF_SearchReportsData_PartitionIdReportTypeGEQLastProcessingTime(@PartitionId, @ReportType, @ReportDate) ' +
                        'WHERE Day' + REPLACE(STR(@daySlot, 2, 0), ' ', '0') + 'Hits > 0 ' +
                        'ORDER BY Count DESC'
            END
        ELSE IF @TimeFrame = 1
            BEGIN
                DECLARE @monthSlot int
                SET @monthSlot = dbo.fn_GetMonthSlotSearch(@ReportDate, 0)
                SET @ReportDate = dbo.fn_GetFirstDayOfMonth(@ReportDate)
                SET @sqlSelect =
                        'SET NOCOUNT ON ' +
                        'SELECT TOP(@MaxRows) ItemUri AS Query, Month' + REPLACE(STR(@monthSlot, 2, 0), ' ', '0') + 'Hits AS Count, ScopeId ' +
                        'FROM TVF_SearchReportsData_PartitionIdReportTypeGEQLastProcessingTime(@PartitionId, @ReportType, @ReportDate) ' +
                        'WHERE Month' + REPLACE(STR(@monthSlot, 2, 0), ' ', '0') + 'Hits > 0 ' +
                        'ORDER BY Count DESC'
            END
        EXEC sp_executesql @sqlSelect,
                    N'@ReportType int, @PartitionId varbinary(32), @MaxRows int, @ReportDate datetime',
                    @ReportType, @PartitionId, @MaxRows, @ReportDate
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_DeleteOldEventTypeItemData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_DeleteOldEventTypeItemData
GO
CREATE PROCEDURE dbo.proc_AR_DeleteOldEventTypeItemData
        @EventType int,
        @ExpirationDate datetime,
        @RangeStart varbinary(32) OUTPUT,
        @RangeEnd varbinary(32) OUTPUT
AS
    SET NOCOUNT ON BEGIN TRANSACTION DECLARE @InitialRangeStart varbinary(32) SET @InitialRangeStart = @RangeStart EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 1; IF (@InitialRangeStart = @RangeStart) BEGIN
        WHILE EXISTS
        (
            SELECT TOP 1 1 FROM TVF_AnalyticsItemData_EventTypeLastProcessingTimeLT(@EventType, @ExpirationDate)
        )
        BEGIN
            DELETE TOP (1000) FROM TVF_AnalyticsItemData_EventTypeLastProcessingTimeLT(@EventType, @ExpirationDate)
        END
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_DeleteOldRecsItemData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_DeleteOldRecsItemData
GO
CREATE PROCEDURE dbo.proc_AR_DeleteOldRecsItemData
        @ExpirationDate datetime,
        @RangeStart varbinary(32) OUTPUT,
        @RangeEnd varbinary(32) OUTPUT
AS
    SET NOCOUNT ON BEGIN TRANSACTION DECLARE @InitialRangeStart varbinary(32) SET @InitialRangeStart = @RangeStart EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 1; IF (@InitialRangeStart = @RangeStart) BEGIN
        WHILE EXISTS
        (
            SELECT TOP 1 1 FROM TVF_RecsItemData_LastProcessingTimeLT(@ExpirationDate)
        )
        BEGIN
            DELETE TOP (1000) FROM TVF_RecsItemData_LastProcessingTimeLT(@ExpirationDate)
        END
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_DeleteOldSearchReportData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_DeleteOldSearchReportData
GO
CREATE PROCEDURE dbo.proc_AR_DeleteOldSearchReportData
        @ExpirationDate datetime,
        @RangeStart varbinary(32) OUTPUT,
        @RangeEnd varbinary(32) OUTPUT
AS
    SET NOCOUNT ON BEGIN TRANSACTION DECLARE @InitialRangeStart varbinary(32) SET @InitialRangeStart = @RangeStart EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 1; IF (@InitialRangeStart = @RangeStart) BEGIN
        WHILE EXISTS
        (
            SELECT TOP 1 1 FROM TVF_SearchReportsData_Expiration_LastProcessingTimeLT(@ExpirationDate)
        )
        BEGIN
            DELETE TOP (1000) FROM TVF_SearchReportsData_Expiration_LastProcessingTimeLT(@ExpirationDate)
        END
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_GetAnalyticsItemDataByTime' AND type = 'P') DROP PROCEDURE dbo.proc_AR_GetAnalyticsItemDataByTime
GO
CREATE PROCEDURE dbo.proc_AR_GetAnalyticsItemDataByTime
        @AggregationLevel int,
        @EventType int,
        @Start datetime,
        @MinEnd datetime,
        @End datetime,
        @BatchSizeHint int,
        @RangeStart varbinary(32) OUTPUT,
        @RangeEnd varbinary(32) OUTPUT
AS
    SET NOCOUNT ON BEGIN TRANSACTION DECLARE @InitialRangeStart varbinary(32) SET @InitialRangeStart = @RangeStart EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 0; IF (@InitialRangeStart = @RangeStart) BEGIN
        SELECT * FROM
        (
        SELECT PartitionId,EventType,ItemHash,ItemUri,LastProcessingTime,
                ROW_NUMBER() OVER(ORDER BY LastProcessingTime) AS RowNumber
        FROM
            [dbo].[AnalyticsItemData]
        WHERE
            AggregationLevel = @AggregationLevel AND
            EventType = @EventType AND
            LastProcessingTime >= @Start AND
            LastProcessingTime < @End
        )p
        -- To avoid an infinite loop we must make sure that we at least return all rows with timestamp
        -- from @Start to @MinEnd. Otherwise we risk reading the same batch of rows forever.
        WHERE
            (RowNumber <= @BatchSizeHint) OR
            (RowNumber > @BatchSizeHint AND LastProcessingTime < @MinEnd);
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_GetAnalyticsItemCollectionData' AND type = 'P') DROP PROCEDURE dbo.proc_AR_GetAnalyticsItemCollectionData
GO
CREATE PROCEDURE dbo.proc_AR_GetAnalyticsItemCollectionData
        @EventType int,
        @PartitionId varbinary(32),
        @ItemsXml xml
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 0) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
		DECLARE @ItemCollection TABLE (itemId nvarchar(max))
		INSERT INTO @ItemCollection (itemId)
			SELECT Items.r.value('./@ID', 'nvarchar(max)')
			FROM @ItemsXml.nodes('/root/item') as Items(r)
        SELECT
			Aid.*
        FROM
			@ItemCollection as Items
		CROSS APPLY
			TVF_AnalyticsItemData_PartitionIdEventTypeItemHash(@PartitionId, @EventType, dbo.fn_GetItemHash(Items.itemId)) as Aid
        WHERE
            Aid.ItemUri = Items.itemId
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_GetAllTenantSettings' AND type = 'P') DROP PROCEDURE dbo.proc_AR_GetAllTenantSettings
GO
CREATE PROCEDURE dbo.proc_AR_GetAllTenantSettings
        @ReturnColumns int,
        @LastPartitionId varbinary(32),
        @BatchSize int,
        @RangeStart varbinary(32) OUTPUT,
        @RangeEnd varbinary(32) OUTPUT
AS
    SET NOCOUNT ON BEGIN TRANSACTION DECLARE @InitialRangeStart varbinary(32) SET @InitialRangeStart = @RangeStart EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 0; IF (@InitialRangeStart = @RangeStart) BEGIN
        SELECT TOP (@BatchSize)
            *
        FROM
            TVF_TenantSettings_PartitionIdGT(@LastPartitionId)
        WHERE
            (PartitionId >= @RangeStart AND (PartitionId < @RangeEnd OR @RangeEnd IS NULL))
        ORDER BY
            PartitionId ASC
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_GetTenantSettings' AND type = 'P') DROP PROCEDURE dbo.proc_AR_GetTenantSettings
GO
CREATE PROCEDURE dbo.proc_AR_GetTenantSettings
        @PartitionId varbinary(32)
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 0) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        SELECT *
        FROM
            TVF_TenantSettings_PartitionId(@PartitionId)
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_InsertTenantSettings' AND type = 'P') DROP PROCEDURE dbo.proc_AR_InsertTenantSettings
GO
CREATE PROCEDURE dbo.proc_AR_InsertTenantSettings
        @PartitionId varbinary(32),
        @LastUpdateTime datetime,
        @EventTypeDefinitions varbinary(8000) = null,
        @Options int = null,
        @Filters varbinary(8000) = null
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 1) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        INSERT INTO TenantSettings
            (PartitionId, LastUpdateTime, Version, EventTypeDefinitions, Options, Filters)
        VALUES
            (@PartitionId, @LastUpdateTime, 1, @EventTypeDefinitions, @Options, @Filters)
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_UpdateTenantSettings' AND type = 'P') DROP PROCEDURE dbo.proc_AR_UpdateTenantSettings
GO
CREATE PROCEDURE dbo.proc_AR_UpdateTenantSettings
        @PartitionId varbinary(32),
        @LastUpdateTime datetime,
        @Version int,
        @EventTypeDefinitions varbinary(8000) = null,
        @Options int = null,
        @Filters varbinary(8000) = null
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 1) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        DECLARE @OldVersion int
        SELECT
            @OldVersion = Version
        FROM
            TVF_TenantSettings_PartitionId(@PartitionId)
        IF (@Version = @OldVersion)
            BEGIN
                UPDATE
                    TS
                SET
                    LastUpdateTime = @LastUpdateTime,
                    Version = @Version + 1,
                    EventTypeDefinitions = @EventTypeDefinitions,
                    Options = @Options,
                    Filters = @Filters
                FROM
                    TVF_TenantSettings_PartitionId(@PartitionId) AS TS
                SELECT @Version as OldVersion
            END
        ELSE
            BEGIN
                SELECT @OldVersion as OldVersion
            END
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_DeleteTenantSettings' AND type = 'P') DROP PROCEDURE dbo.proc_AR_DeleteTenantSettings
GO
CREATE PROCEDURE dbo.proc_AR_DeleteTenantSettings
        @PartitionId varbinary(32)
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 1) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        DELETE FROM TVF_TenantSettings_PartitionId(@PartitionId)
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_SetPendingDelete' AND type = 'P') DROP PROCEDURE dbo.proc_AR_SetPendingDelete
GO
CREATE PROCEDURE dbo.proc_AR_SetPendingDelete
        @PartitionId varbinary(32),
        @DeleteScope int,
        @EventType int,
        @LastUpdateTime datetime
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 1) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        INSERT INTO PendingDelete
            (PartitionId, DeleteScope, EventType, LastUpdateTime)
        VALUES
            (@PartitionId, @DeleteScope, @EventType, @LastUpdateTime)
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_ResetPendingDelete' AND type = 'P') DROP PROCEDURE dbo.proc_AR_ResetPendingDelete
GO
CREATE PROCEDURE dbo.proc_AR_ResetPendingDelete
        @PartitionId varbinary(32),
        @DeleteScope int,
        @EventType int
AS
    SET NOCOUNT ON DECLARE @MappingError int BEGIN TRANSACTION IF(dbo.[fn_CheckInternalRange](@PartitionId, 1) = 0) BEGIN SET @MappingError = -1000 END ELSE BEGIN SET @MappingError = 0 END SELECT @MappingError AS MappingError IF @MappingError = 0 BEGIN
        DELETE
            FROM TVF_PendingDelete_PartitionId(@PartitionId)
        WHERE
            @EventType = EventType AND
            @DeleteScope = DeleteScope
    END COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_AR_GetAllPendingDeletes' AND type = 'P') DROP PROCEDURE dbo.proc_AR_GetAllPendingDeletes
GO
CREATE PROCEDURE dbo.proc_AR_GetAllPendingDeletes
        @LastPartitionId varbinary(32) OUTPUT,
        @BatchSize int,
        @RangeStart varbinary(32) OUTPUT,
        @RangeEnd varbinary(32) OUTPUT
AS
    SET NOCOUNT ON BEGIN TRANSACTION DECLARE @InitialRangeStart varbinary(32) SET @InitialRangeStart = @RangeStart EXEC proc_CheckInternalRangeContainment @RangeStart OUTPUT, @RangeEnd OUTPUT, 0; IF (@InitialRangeStart = @RangeStart) BEGIN
        SELECT TOP (@BatchSize) PartitionId, DeleteScope, EventType
        FROM
            TVF_PendingDelete_PartitionIdGT(@LastPartitionId)
        WHERE
            (PartitionId >= @RangeStart AND (PartitionId < @RangeEnd OR @RangeEnd IS NULL))
        ORDER BY
            PartitionId ASC,
            EventType ASC
    END COMMIT TRANSACTION
GO
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_Reset_AnalyticsReportingDB' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_Reset_AnalyticsReportingDB
GO
CREATE PROCEDURE dbo.proc_MSS_Reset_AnalyticsReportingDB
WITH RECOMPILE
AS
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_CreateDataRange' AND type = 'P') DROP PROCEDURE dbo.proc_CreateDataRange
GO
CREATE PROCEDURE [dbo].[proc_CreateDataRange]
    @RangeStart varbinary(max),
    @RangeEnd varbinary(max),
    @ErrorCode int OUTPUT
AS
SET NOCOUNT ON;
    SET @ErrorCode = 0;
    IF NOT EXISTS (SELECT 1 FROM DataRange)
    BEGIN
        INSERT INTO DataRange(ScaleOutDatabaseId, RangeStart, RangeEnd, LowerSubRangePoint, LowerSubRangeMode, UpperSubRangePoint, UpperSubRangeMode)
        VALUES(NewID(), @RangeStart, @RangeEnd, NULL, NULL, NULL, NULL)
    END
    ELSE
    BEGIN
        SET @ErrorCode = -1;
    END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MarkDataSubRange' AND type = 'P') DROP PROCEDURE dbo.proc_MarkDataSubRange
GO
CREATE PROCEDURE [dbo].[proc_MarkDataSubRange]
    @SubRangePoint varbinary(max),
    @SubRangeMode tinyint,
    @Upper bit,
    @InitialRangeStart varbinary(max),
    @InitialRangeEnd varbinary(max),
    @InitialSubRangePoint varbinary(max),
    @InitialSubRangeMode tinyint,
    @InitialOppositeSubRangePoint varbinary(max),
    @InitialOppositeSubRangeMode tinyint,
    @MajorActionType tinyint, 
    @CorrelationId uniqueidentifier,
    @LogDetails nvarchar(max),
    @ErrorCode int OUTPUT
AS
SET NOCOUNT ON;
    SET @ErrorCode = 0;
    DECLARE @MinorActionType tinyint;
    DECLARE @StartTime datetime;
    SET @StartTime = getutcdate(); 
    IF (@SubRangeMode = 1)
    BEGIN
        SET @MinorActionType = 1;
    END
    ELSE IF (@SubRangeMode = 2)
    BEGIN
        SET @MinorActionType = 2;
    END
    ELSE IF (@SubRangeMode = 3)
    BEGIN
        SET @MinorActionType = 3;
    END
    ELSE IF (@SubRangeMode IS NULL)
    BEGIN
        SET @MinorActionType = 0;
    END
    IF (@InitialSubRangeMode = 3 AND 
        (@SubRangeMode IS NULL OR
         @SubRangeMode <> 3))
    BEGIN
        SET @ErrorCode = -4;
        GOTO ON_ERROR;
    END
    IF (@InitialSubRangeMode = 1 AND 
        @SubRangeMode IS NOT NULL AND 
        @SubRangeMode = 2)
    BEGIN
        SET @ErrorCode = -8;
        GOTO ON_ERROR;
    END
    IF (@InitialSubRangeMode = 2 AND @SubRangeMode IS NULL)
    BEGIN
        SET @ErrorCode = -9;
        GOTO ON_ERROR;
    END
    DECLARE @EffectiveSubRangePoint varbinary(max);
    IF (@SubRangeMode IS NULL)
    BEGIN
        SET @EffectiveSubRangePoint = NULL;
    END
    ELSE
    BEGIN
        SET @EffectiveSubRangePoint = @SubRangePoint;
    END
    IF (@Upper = 0)
    BEGIN
        IF(@InitialSubRangeMode IS NOT NULL AND dbo.[fn_CompareRangePoints](@SubRangePoint, @InitialSubRangePoint) < 0)
        BEGIN
            SET @ErrorCode = -7;
            GOTO ON_ERROR;
        END
        IF (dbo.[fn_CompareRangePoints](@SubRangePoint, @InitialRangeStart) <= 0 OR
            dbo.[fn_CompareRangePoints](@SubRangePoint, @InitialRangeEnd) > 0)
        BEGIN
            SET @ErrorCode = -2;
            GOTO ON_ERROR;
        END
        IF(@InitialOppositeSubRangeMode IS NOT NULL AND 
           @SubRangeMode IS NOT NULL AND
           dbo.[fn_CompareRangePoints](@SubRangePoint, @InitialOppositeSubRangePoint) > 0)
        BEGIN
            SET @ErrorCode = -10;
            GOTO ON_ERROR;
        END
        UPDATE DataRange
        SET LowerSubRangePoint = @EffectiveSubRangePoint,
            LowerSubRangeMode =  @SubRangeMode
        FROM TVF_DataRange_XLock_Fetch_With_Initial_Values(
            @InitialRangeStart,
            @InitialRangeEnd,
            @InitialSubRangePoint,
            @InitialSubRangeMode,
            @InitialOppositeSubRangePoint,
            @InitialOppositeSubRangeMode);
        IF (@@ROWCOUNT = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO ON_ERROR;
        END
        EXEC proc_LogScaleOutOperation @MinorActionType, 
                               @MajorActionType,
                               @CorrelationId,
                               @SubRangePoint,
                               @InitialRangeStart,
                               @StartTime,
                               @LogDetails;
    END
    ELSE
    BEGIN
        IF(@InitialSubRangeMode IS NOT NULL AND dbo.[fn_CompareRangePoints](@SubRangePoint, @InitialSubRangePoint) > 0)
        BEGIN
            SET @ErrorCode = -7;
            GOTO ON_ERROR;
        END
        IF (dbo.[fn_CompareRangePoints](@SubRangePoint, @InitialRangeStart) < 0 OR
            dbo.[fn_CompareRangePoints](@SubRangePoint, @InitialRangeEnd) >= 0)
        BEGIN
            SET @ErrorCode = -2;
            GOTO ON_ERROR;
        END
        IF(@InitialOppositeSubRangeMode IS NOT NULL AND 
           @SubRangeMode IS NOT NULL AND
           dbo.[fn_CompareRangePoints](@SubRangePoint, @InitialOppositeSubRangePoint) < 0)
        BEGIN
            SET @ErrorCode = -10;
            GOTO ON_ERROR;
        END
        UPDATE DataRange
        SET UpperSubRangePoint = @EffectiveSubRangePoint,
            UpperSubRangeMode = @SubRangeMode
        FROM TVF_DataRange_XLock_Fetch_With_Initial_Values(
            @InitialRangeStart,
            @InitialRangeEnd,
            @InitialOppositeSubRangePoint,
            @InitialOppositeSubRangeMode,
            @InitialSubRangePoint,
            @InitialSubRangeMode);
        IF (@@ROWCOUNT = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO ON_ERROR;
        END
        EXEC proc_LogScaleOutOperation @MinorActionType, 
                               @MajorActionType,
                               @CorrelationId,
                               @SubRangePoint,
                               @InitialRangeEnd,
                               @StartTime,
                               @LogDetails;
    END
ON_ERROR:
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_ExtendRange' AND type = 'P') DROP PROCEDURE dbo.proc_ExtendRange
GO
CREATE PROCEDURE [dbo].[proc_ExtendRange]
    @RangePoint varbinary(max),
    @Upper bit,
    @AsChanging bit,
    @InitialRangeStart varbinary(max),
    @InitialRangeEnd varbinary(max),
    @InitialSubRangePoint varbinary(max),
    @InitialSubRangeMode tinyint,
    @InitialOppositeSubRangePoint varbinary(max),
    @InitialOppositeSubRangeMode tinyint,
    @MajorActionType tinyint, 
    @CorrelationId uniqueidentifier,
    @LogDetails nvarchar(max),
    @ErrorCode int OUTPUT
AS
SET NOCOUNT ON;
    SET @ErrorCode = 0;
    DECLARE @StartTime datetime;
    SET @StartTime = getutcdate(); 
    IF (@InitialSubRangeMode IS NOT NULL AND (@AsChanging = 1 OR @InitialSubRangeMode <> 1))
    BEGIN
        SET @ErrorCode = -6;
        GOTO ON_ERROR;
    END
    IF (@Upper = 0)
    BEGIN
        IF (dbo.[fn_CompareRangePoints](@RangePoint, @InitialRangeStart) >= 0)
        BEGIN
            SET @ErrorCode = -5;
            GOTO ON_ERROR;
        END
        UPDATE DataRange
        SET LowerSubRangeMode = (CASE WHEN @AsChanging = 1 THEN 2
                                     ELSE FetchedRange.LowerSubRangeMode
                                 END),
            LowerSubRangePoint = (CASE WHEN @AsChanging = 1 THEN FetchedRange.RangeStart
                                     ELSE FetchedRange.LowerSubRangePoint
                                  END),
            RangeStart = @RangePoint
        FROM TVF_DataRange_XLock_Fetch_With_Initial_Values(
            @InitialRangeStart,
            @InitialRangeEnd,
            @InitialSubRangePoint,
            @InitialSubRangeMode,
            @InitialOppositeSubRangePoint,
            @InitialOppositeSubRangeMode) AS FetchedRange;
        IF (@@ROWCOUNT = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO ON_ERROR;
        END
        EXEC proc_LogScaleOutOperation 4, 
                               @MajorActionType,
                               @CorrelationId,
                               @InitialRangeStart,
                               @RangePoint, 
                               @StartTime,
                               @LogDetails;
    END
    ELSE
    BEGIN
        IF (dbo.[fn_CompareRangePoints](@RangePoint, @InitialRangeEnd) <= 0)
        BEGIN
            SET @ErrorCode = -5;
            GOTO ON_ERROR;
        END
        UPDATE DataRange
        SET UpperSubRangeMode = (CASE WHEN @AsChanging = 1 THEN 2
                                     ELSE FetchedRange.UpperSubRangeMode
                                 END),
            UpperSubRangePoint = (CASE WHEN @AsChanging = 1 THEN FetchedRange.RangeEnd
                                     ELSE FetchedRange.UpperSubRangePoint
                                  END),
            RangeEnd = @RangePoint
        FROM TVF_DataRange_XLock_Fetch_With_Initial_Values(
            @InitialRangeStart,
            @InitialRangeEnd,
            @InitialOppositeSubRangePoint,
            @InitialOppositeSubRangeMode,
            @InitialSubRangePoint,
            @InitialSubRangeMode) AS FetchedRange;
        IF (@@ROWCOUNT = 0)
        BEGIN
            SET @ErrorCode = -3;
            GOTO ON_ERROR;
        END
        EXEC proc_LogScaleOutOperation 4, 
                               @MajorActionType,
                               @CorrelationId,
                               @InitialRangeEnd,
                               @RangePoint,
                               @StartTime,
                               @LogDetails;
    END
ON_ERROR:
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_GetDataRange' AND type = 'P') DROP PROCEDURE dbo.proc_GetDataRange
GO
CREATE PROCEDURE [dbo].[proc_GetDataRange]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ScaleOutDatabaseId, RangeStart, RangeEnd, LowerSubRangePoint, LowerSubRangeMode, UpperSubRangePoint, UpperSubRangeMode
    FROM DataRange WITH(TABLOCK);
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_RenewScaleOutDatabaseId' AND type = 'P') DROP PROCEDURE dbo.proc_RenewScaleOutDatabaseId
GO
CREATE PROCEDURE [dbo].[proc_RenewScaleOutDatabaseId]
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE DataRange
    SET ScaleOutDatabaseId = NewID();
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_LogScaleOutOperation' AND type = 'P') DROP PROCEDURE dbo.proc_LogScaleOutOperation
GO
CREATE PROCEDURE [dbo].[proc_LogScaleOutOperation]
(
    @MinorActionType tinyint,
    @MajorActionType tinyint, 
    @CorrelationId uniqueidentifier,
    @SubRangePoint varbinary(max),
    @RangeLimitPoint varbinary(max),
    @TimeStarted datetime,
    @Details nvarchar(max)
)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO ScaleOutLog(
        MinorActionType,
        MajorActionType, 
        CorrelationId,
        SubRangePoint,
        RangeLimitPoint,
        TimeStarted,
        Details,
        TimeCompleted)
    VALUES(
        @MinorActionType,
        @MajorActionType, 
        @CorrelationId,
        @SubRangePoint,
        @RangeLimitPoint,
        @TimeStarted,
        @Details,
        getutcdate());
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_QueryScaleOutLog' AND type = 'P') DROP PROCEDURE dbo.proc_QueryScaleOutLog
GO
CREATE PROCEDURE [dbo].[proc_QueryScaleOutLog]
(
    @Count int
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP(@Count)
            MinorActionType,
            MajorActionType,
            CorrelationId,
            SubRangePoint,
            RangeLimitPoint,
            TimeStarted,
            Details,
            TimeCompleted
    FROM ScaleOutLog
    ORDER BY TimeCompleted DESC;
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_QueryScaleOutLogWithMajorAction' AND type = 'P') DROP PROCEDURE dbo.proc_QueryScaleOutLogWithMajorAction
GO
CREATE PROCEDURE [dbo].[proc_QueryScaleOutLogWithMajorAction]
(
    @MajorActionType tinyint,
    @Count int
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP(@Count)
            MinorActionType,
            MajorActionType, 
            CorrelationId,
            SubRangePoint,
            RangeLimitPoint,
            TimeStarted,
            Details,
            TimeCompleted
    FROM TVF_ScaleOutLog_MajorActionType(@MajorActionType)
    ORDER BY TimeCompleted DESC;
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_QueryScaleOutLogWithCorrelationId' AND type = 'P') DROP PROCEDURE dbo.proc_QueryScaleOutLogWithCorrelationId
GO
CREATE PROCEDURE [dbo].[proc_QueryScaleOutLogWithCorrelationId]
(
    @MajorActionType tinyint, 
    @CorrelationId uniqueidentifier,
    @Count int
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP(@Count)
            MinorActionType,
            MajorActionType, 
            CorrelationId,
            SubRangePoint,
            RangeLimitPoint,
            TimeStarted,
            Details,
            TimeCompleted
    FROM TVF_ScaleOutLog_MajorActionType_CorrelationId(@MajorActionType, @CorrelationId)
    ORDER BY TimeCompleted DESC;
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_QueryScaleOutLogWithRangeLimitPoint' AND type = 'P') DROP PROCEDURE dbo.proc_QueryScaleOutLogWithRangeLimitPoint
GO
CREATE PROCEDURE [dbo].[proc_QueryScaleOutLogWithRangeLimitPoint]
(
    @MajorActionType tinyint, 
    @CorrelationId uniqueidentifier,
    @RangeLimitPoint varbinary(max),
    @Count int
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP(@Count)
            MinorActionType,
            MajorActionType, 
            CorrelationId,
            SubRangePoint,
            RangeLimitPoint,
            TimeStarted,
            Details,
            TimeCompleted
    FROM TVF_ScaleOutLog_MajorActionType_CorrelationId_RangeLimitPoint(@MajorActionType, @CorrelationId, @RangeLimitPoint)
    ORDER BY TimeCompleted DESC;
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_ClearScaleOutLog' AND type = 'P') DROP PROCEDURE dbo.proc_ClearScaleOutLog
GO
CREATE PROCEDURE [dbo].[proc_ClearScaleOutLog]
(
    @LogEntryTimeout int,
    @ErrorCode int OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;
    SET @ErrorCode = 0;
    BEGIN TRANSACTION
    IF NOT EXISTS (SELECT 1 FROM ScaleOutLog WITH(TABLOCK, HOLDLOCK) WHERE TimeCompleted > dateadd(mi, -@LogEntryTimeout, getutcdate()))
    BEGIN
        TRUNCATE TABLE ScaleOutLog;
        COMMIT TRANSACTION
    END
    ELSE
    BEGIN
        SET @ErrorCode = -11;
        ROLLBACK TRANSACTION
    END
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_CheckInternalRangeContainment' AND type = 'P') DROP PROCEDURE dbo.proc_CheckInternalRangeContainment
GO
CREATE PROCEDURE [dbo].[proc_CheckInternalRangeContainment]
(
    @TargetRangeStart varbinary(max) OUTPUT,
    @TargetRangeEnd varbinary(max) OUTPUT,
    @ForWrite bit
)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @RangeStart varbinary(max);
    DECLARE @RangeEnd varbinary(max);
    DECLARE @LowerSubRangePoint varbinary(max);
    DECLARE @LowerSubRangeMode tinyint;
    DECLARE @UpperSubRangePoint varbinary(max);
    DECLARE @UpperSubRangeMode tinyint;
    SELECT @RangeStart = RangeStart,
           @RangeEnd = RangeEnd,
           @LowerSubRangePoint = LowerSubRangePoint,
           @LowerSubRangeMode = LowerSubRangeMode,
           @UpperSubRangePoint = UpperSubRangePoint,
           @UpperSubRangeMode = UpperSubRangeMode
           FROM DataRange WITH (TABLOCK, HOLDLOCK)
    IF (@LowerSubRangeMode IS NOT NULL AND dbo.[fn_CompareRangePoints](@TargetRangeStart, @LowerSubRangePoint) < 0 AND
                (@ForWrite = 1 OR @LowerSubRangeMode <> 1))
    BEGIN
        SET @TargetRangeStart = @LowerSubRangePoint;
    END
    ELSE IF (dbo.[fn_CompareRangePoints](@TargetRangeStart, @RangeStart) < 0)
    BEGIN
        SET @TargetRangeStart = @RangeStart;
    END
    IF (@UpperSubRangeMode IS NOT NULL AND dbo.[fn_CompareRangePoints](@TargetRangeEnd, @UpperSubRangePoint) >= 0 AND
                (@ForWrite = 1 OR @UpperSubRangeMode <> 1))
    BEGIN
        SET @TargetRangeEnd = @UpperSubRangePoint;
    END
    ELSE IF (dbo.[fn_CompareRangePoints](@TargetRangeEnd, @RangeEnd) >= 0)
    BEGIN
        SET @TargetRangeEnd = @RangeEnd;
    END
    IF(dbo.[fn_CompareRangePoints](@TargetRangeStart, @TargetRangeEnd) > 0)
    BEGIN
        SET @TargetRangeStart = @TargetRangeEnd;
    END
END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'fn_CompareRangePoints') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.fn_CompareRangePoints
GO
CREATE FUNCTION [dbo].[fn_CompareRangePoints]
(
    @CompositeKey1 varbinary(max),
    @CompositeKey2 varbinary(max)
)
RETURNS int
AS
BEGIN
    DECLARE @Result int
    IF (@CompositeKey1 > @CompositeKey2)
    BEGIN
        SET @Result = 1;
    END
    ELSE IF (@CompositeKey1 < @CompositeKey2)
    BEGIN
        SET @Result = -1;
    END
    ELSE IF (@CompositeKey1 = @CompositeKey2)
    BEGIN
        SET @Result = 0;
    END
    ELSE IF(@CompositeKey1 IS NULL)
    BEGIN
        IF(@CompositeKey2 IS NULL)
        BEGIN
            SET @Result = 0;
        END
        ELSE
        BEGIN
            SET @Result = 1;
        END
    END
    ELSE
    BEGIN
        SET @Result = -1;
    END    
    RETURN @Result;
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'TVF_DataRange_XLock_Fetch_With_Initial_Values' + N']') AND type = 'IF') DROP FUNCTION [dbo].[TVF_DataRange_XLock_Fetch_With_Initial_Values]
GO
CREATE FUNCTION [dbo].[TVF_DataRange_XLock_Fetch_With_Initial_Values]
(
    @RangeStart varbinary(max),
    @RangeEnd varbinary(max),
    @LowerSubRangePoint varbinary(max),
    @LowerSubRangeMode tinyint,
    @UpperSubRangePoint varbinary(max),
    @UpperSubRangeMode tinyint
)
RETURNS TABLE AS RETURN
    SELECT RangeStart, RangeEnd, LowerSubRangePoint, LowerSubRangeMode, UpperSubRangePoint, UpperSubRangeMode
    FROM DataRange WITH (TABLOCKX)
    WHERE (((@RangeStart IS NULL AND RangeStart IS NULL) OR @RangeStart = RangeStart) AND
          ((@RangeEnd IS NULL AND RangeEnd IS NULL) OR @RangeEnd = RangeEnd) AND
          (LowerSubRangeMode IS NULL OR dbo.[fn_CompareRangePoints](@LowerSubRangePoint, LowerSubRangePoint) = 0) AND 
          ((LowerSubRangeMode IS NULL AND @LowerSubRangeMode IS NULL) OR LowerSubRangeMode = @LowerSubRangeMode) AND
          (UpperSubRangeMode IS NULL OR dbo.[fn_CompareRangePoints](@UpperSubRangePoint, UpperSubRangePoint) = 0) AND 
          ((UpperSubRangeMode IS NULL AND @UpperSubRangeMode IS NULL) OR UpperSubRangeMode = @UpperSubRangeMode));
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'fn_CheckInternalRange') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.fn_CheckInternalRange
GO
CREATE FUNCTION [dbo].[fn_CheckInternalRange]
(
    @CompositeKey varbinary(max),
    @ForWrite bit
)
RETURNS bit
AS
BEGIN
    DECLARE @Result bit
    SET @Result = 1;
    DECLARE @RangeStart varbinary(max);
    DECLARE @RangeEnd varbinary(max);
    DECLARE @LowerSubRangePoint varbinary(max);
    DECLARE @LowerSubRangeMode tinyint;
    DECLARE @UpperSubRangePoint varbinary(max);
    DECLARE @UpperSubRangeMode tinyint;
    SELECT @RangeStart = RangeStart,
           @RangeEnd = RangeEnd,
           @LowerSubRangePoint = LowerSubRangePoint,
           @LowerSubRangeMode = LowerSubRangeMode,
           @UpperSubRangePoint = UpperSubRangePoint,
           @UpperSubRangeMode = UpperSubRangeMode
           FROM DataRange WITH (TABLOCK, HOLDLOCK)
    IF (dbo.[fn_CompareRangePoints](@CompositeKey, @RangeStart) < 0 OR
        dbo.[fn_CompareRangePoints](@CompositeKey, @RangeEnd) >= 0)
    BEGIN
         SET @Result = 0;
    END
    ELSE IF (@LowerSubRangeMode IS NOT NULL AND dbo.[fn_CompareRangePoints](@CompositeKey, @LowerSubRangePoint) < 0 AND
             (@ForWrite = 1 OR @LowerSubRangeMode <> 1))
    BEGIN
        SET @Result = 0;
    END
    ELSE IF (@UpperSubRangeMode IS NOT NULL AND dbo.[fn_CompareRangePoints](@CompositeKey, @UpperSubRangePoint) >= 0 AND
             (@ForWrite = 1 OR @UpperSubRangeMode <> 1))
    BEGIN
        SET @Result = 0;
    END
    RETURN @Result
END
GO
