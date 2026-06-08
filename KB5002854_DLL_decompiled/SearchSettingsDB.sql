-- This file was machine generated on __DATE__ __TIME__
/*
	Copyright (c) Microsoft Corporation.  All rights reserved.
*/
--
--  File: SearchSettingsDB.sql
--
--  Defines the SQL schema for the Search
--  Search Settings database.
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
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSLocationAuthentication_MSSLocations') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSLocationAuthentication DROP CONSTRAINT FK_MSSLocationAuthentication_MSSLocations
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSLocationUrlTemplates_MSSLocations') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSLocationUrlTemplates DROP CONSTRAINT FK_MSSLocationUrlTemplates_MSSLocations
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSLocationVisualisations_MSSLocations') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSLocationVisualisations DROP CONSTRAINT FK_MSSLocationVisualisations_MSSLocations
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSLocationXml_MSSLocations') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSLocationXml DROP CONSTRAINT FK_MSSLocationXml_MSSLocations
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLocationAuthentication') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) DROP TABLE dbo.MSSLocationAuthentication
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLocationAuthentication') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSLocationAuthentication (
	[LocationId] [int] NOT NULL ,
	[Type] [tinyint] NOT NULL ,
	[Data] [nvarchar] (max) NULL 
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSLocationAuthentication') AND name = N'IX_MSSLocationAuthentication') CREATE CLUSTERED INDEX IX_MSSLocationAuthentication ON dbo.MSSLocationAuthentication([LocationId]) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLocationSystem') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) DROP TABLE dbo.MSSLocationSystem
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLocationSystem') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSLocationSystem (
	[LastUpdate] [bigint] NOT NULL ,
	[UseCrawlProxy] [bit] NOT NULL 
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSLocationSystem') AND name = N'IX_MSSLocationSystem') CREATE CLUSTERED INDEX IX_MSSLocationSystem ON dbo.MSSLocationSystem([LastUpdate]) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'DF_MSSLocationCacheInformation_LastUpdate') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSLocationSystem DROP CONSTRAINT DF_MSSLocationCacheInformation_LastUpdate END ALTER TABLE dbo.MSSLocationSystem WITH NOCHECK ADD CONSTRAINT DF_MSSLocationCacheInformation_LastUpdate DEFAULT (0) FOR [LastUpdate]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLocationUrlTemplates') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) DROP TABLE dbo.MSSLocationUrlTemplates
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLocationUrlTemplates') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSLocationUrlTemplates (
	[LocationId] [int] NOT NULL ,
	[UrlTemplate] [nvarchar] (2048) NULL ,
	[TemplateType] [tinyint] NOT NULL 
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSLocationUrlTemplates') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSLocationUrlTemplates DROP CONSTRAINT PK_MSSLocationUrlTemplates END ALTER TABLE dbo.MSSLocationUrlTemplates WITH NOCHECK ADD CONSTRAINT PK_MSSLocationUrlTemplates PRIMARY KEY  CLUSTERED 
	(
		[LocationId],
		[TemplateType]
	)  ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLocationVisualisations') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) DROP TABLE dbo.MSSLocationVisualisations
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLocationVisualisations') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSLocationVisualisations (
	[LocationId] [int] NOT NULL ,
	[VisualisationName] [nvarchar] (60) NOT NULL ,
	[Xsl] [nvarchar]  (max) NULL ,
	[Properties] [nvarchar] (max) NULL ,
	[SampleData] [nvarchar] (max) NULL 
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSLocationVisualisations') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSLocationVisualisations DROP CONSTRAINT PK_MSSLocationVisualisations END ALTER TABLE dbo.MSSLocationVisualisations WITH NOCHECK ADD CONSTRAINT PK_MSSLocationVisualisations PRIMARY KEY  CLUSTERED 
	(
		[LocationId],
		[VisualisationName]
	)  ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLocationXml') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) DROP TABLE dbo.MSSLocationXml
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLocationXml') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSLocationXml (
	[LocationId] [int] NOT NULL ,
	[Xml] [nvarchar] (max) NULL 
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSLocationXml') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSLocationXml DROP CONSTRAINT PK_MSSLocationXml END ALTER TABLE dbo.MSSLocationXml WITH NOCHECK ADD CONSTRAINT PK_MSSLocationXml PRIMARY KEY  CLUSTERED 
	(
		[LocationId]
	)  ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLocations') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) DROP TABLE dbo.MSSLocations
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLocations') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSLocations (
	[Id] [int] IDENTITY (1, 1) NOT NULL ,
	[InternalName] [nvarchar] (60) NOT NULL,
	[DisplayName] [nvarchar] (60) NOT NULL ,
	[AdminDescription] [nvarchar] (1024) NULL ,
	[LocationType] [tinyint] NOT NULL ,
	[Author] [nvarchar] (60) NULL ,
	[Version] [nvarchar] (50) NULL ,
	[IsDeletable] [bit] NOT NULL ,
	[IsPrefixPattern] [bit] NOT NULL ,
	[QueryReformatPattern] [nvarchar] (512) NULL ,
	[QueryReformatPatternBig] [nvarchar] (max) NULL ,
	[PropertySchema] [nvarchar] (max) NULL ,
	[QueryRestriction] [nvarchar] (512) NULL ,
	[KindsOfResults] [nvarchar] (max) NULL ,
	[Languages] [nvarchar] (max) NULL ,
	[IsRestricted] [bit] NOT NULL ,
	[AllowedSiteCollectionGuids] [nvarchar] (max) NULL ,
	[CreationDate] [datetime] NOT NULL ,
	[LastModifiedDate] [datetime] NOT NULL 
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSLocations') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSLocations DROP CONSTRAINT PK_MSSLocations END ALTER TABLE dbo.MSSLocations WITH NOCHECK ADD CONSTRAINT PK_MSSLocations PRIMARY KEY  CLUSTERED 
	(
		[Id]
	)  ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UQ_MSSLocations_InternalName') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSLocations DROP CONSTRAINT UQ_MSSLocations_InternalName END ALTER TABLE dbo.MSSLocations WITH NOCHECK ADD CONSTRAINT UQ_MSSLocations_InternalName UNIQUE NONCLUSTERED ([InternalName])
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'DF_MSSLocations_CreationDate') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSLocations DROP CONSTRAINT DF_MSSLocations_CreationDate END ALTER TABLE dbo.MSSLocations WITH NOCHECK ADD CONSTRAINT DF_MSSLocations_CreationDate DEFAULT (getutcdate()) FOR [CreationDate]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'DF_MSSLocations_IsDeletable') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSLocations DROP CONSTRAINT DF_MSSLocations_IsDeletable END ALTER TABLE dbo.MSSLocations WITH NOCHECK ADD CONSTRAINT DF_MSSLocations_IsDeletable DEFAULT (1) FOR [IsDeletable]
GO
ALTER TABLE [dbo].[MSSLocationAuthentication] ADD 
	CONSTRAINT [FK_MSSLocationAuthentication_MSSLocations] FOREIGN KEY 
	(
		[LocationId]
	) REFERENCES [dbo].[MSSLocations] (
		[Id]
	)
GO
ALTER TABLE [dbo].[MSSLocationUrlTemplates] ADD 
	CONSTRAINT [FK_MSSLocationUrlTemplates_MSSLocations] FOREIGN KEY 
	(
		[LocationId]
	) REFERENCES [dbo].[MSSLocations] (
		[Id]
	)
GO
ALTER TABLE [dbo].[MSSLocationVisualisations] ADD 
	CONSTRAINT [FK_MSSLocationVisualisations_MSSLocations] FOREIGN KEY 
	(
		[LocationId]
	) REFERENCES [dbo].[MSSLocations] (
		[Id]
	)
GO
ALTER TABLE [dbo].[MSSLocationXml] ADD 
	CONSTRAINT [FK_MSSLocationXml_MSSLocations] FOREIGN KEY 
	(
		[LocationId]
	) REFERENCES [dbo].[MSSLocations] (
		[Id]
	)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSResultItemTypes_SourceID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) ALTER TABLE dbo.MSSResultItemTypes DROP CONSTRAINT FK_MSSResultItemTypes_SourceID
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSResultItemTypes_OwnerID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) ALTER TABLE dbo.MSSResultItemTypes DROP CONSTRAINT FK_MSSResultItemTypes_OwnerID
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSOwners') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSOwners (
    [Id] [uniqueidentifier] NOT NULL DEFAULT(NEWID()),
    SiteId uniqueidentifier NULL, SiteCollectionId uniqueidentifier NULL, TenantId uniqueidentifier NULL, FarmId uniqueidentifier NULL,
    [DisableInheritance] [bit]   NOT NULL CONSTRAINT [DF_MSSOwners_DisableInheritance] DEFAULT(0),
    [LastModified] [datetime]    NOT NULL CONSTRAINT [DF_MSSOwners_LastModified]       DEFAULT GetUTCDate()
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSOwners') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSOwners DROP CONSTRAINT PK_MSSOwners END ALTER TABLE dbo.MSSOwners WITH NOCHECK ADD CONSTRAINT PK_MSSOwners PRIMARY KEY CLUSTERED ([Id]) ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UQ_MSSOwners_Owner') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSOwners DROP CONSTRAINT UQ_MSSOwners_Owner END ALTER TABLE dbo.MSSOwners WITH NOCHECK ADD CONSTRAINT UQ_MSSOwners_Owner UNIQUE (TenantId, SiteCollectionId, SiteId, FarmId)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSOwners') AND name = N'IX_MSSOwners_DisableInheritance') CREATE NONCLUSTERED INDEX IX_MSSOwners_DisableInheritance ON dbo.MSSOwners ([DisableInheritance])  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSOwners') AND name = N'IX_MSSOwners_LastModified') CREATE NONCLUSTERED INDEX IX_MSSOwners_LastModified ON dbo.MSSOwners ([LastModified])  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSProviders') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSProviders (
    [Id]          [uniqueidentifier]                         NOT NULL DEFAULT(NEWID()),
    [Name]        [nvarchar]         (256)   NOT NULL ,
    [FlowName]    [nvarchar]         (1024)       NOT NULL ,
    [DisplayName] [nvarchar]         (256)   NOT NULL ,
    [IsRemote]    [bit]                                      NOT NULL DEFAULT(0)
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSProviders') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSProviders DROP CONSTRAINT PK_MSSProviders END ALTER TABLE dbo.MSSProviders WITH NOCHECK ADD CONSTRAINT PK_MSSProviders PRIMARY KEY CLUSTERED ([Id]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSources') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSources (
    [Id]                    [uniqueidentifier]                             NOT NULL DEFAULT(NEWID()),
    [Active]                [bit]                                          NOT NULL ,
    [AuthInfoType]          [tinyint]                                      NOT NULL ,
    [AuthInfoData]          [nvarchar]         (max)                       NULL     ,
    [BuiltIn]               [bit]                                          NOT NULL ,
    [ConnectionTimeout]     [int]                                          NOT NULL ,
    [ConnectionUrlTemplate] [nvarchar]         (max)                       NULL     ,
    [CreatedDate]           [datetime]                                     NOT NULL ,
    [Description]           [nvarchar]         (1024)  NULL     ,
    [IndexOffset]           [int]                                          NOT NULL ,
    [LastModifiedDate]      [datetime]                                     NOT NULL ,
    [MaximumResponseLength] [int]                                          NOT NULL ,
    [Name]                  [nvarchar]         (64)         NOT NULL ,
    [ProviderId]            [uniqueidentifier]                             NOT NULL ,
    [OwnerId]               [uniqueidentifier]                             NOT NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO             
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSSources') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSSources DROP CONSTRAINT PK_MSSSources END ALTER TABLE dbo.MSSSources WITH NOCHECK ADD CONSTRAINT PK_MSSSources PRIMARY KEY  CLUSTERED ([Id]) ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSSources_Name') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSSources DROP CONSTRAINT UK_MSSSources_Name END ALTER TABLE dbo.MSSSources WITH NOCHECK ADD CONSTRAINT UK_MSSSources_Name UNIQUE (Name, OwnerId)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSources') AND name = N'IX_MSSSources_OwnerId') CREATE NONCLUSTERED INDEX IX_MSSSources_OwnerId ON dbo.MSSSources ([OwnerId])  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSDefaultSources') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSDefaultSources (
	[OwnerId]   [uniqueidentifier] NOT NULL,
	[SourceId]  [uniqueidentifier] NOT NULL,
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSDefaultSources') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSDefaultSources DROP CONSTRAINT PK_MSSDefaultSources END ALTER TABLE dbo.MSSDefaultSources WITH NOCHECK ADD CONSTRAINT PK_MSSDefaultSources PRIMARY KEY CLUSTERED ([OwnerId]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSDefaultSources') AND name = N'IX_MSSDefaultSources_SourceId') CREATE NONCLUSTERED INDEX IX_MSSDefaultSources_SourceId ON dbo.MSSDefaultSources
(
    [SourceId]
) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSModifiedDefaultSources') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSModifiedDefaultSources
(
	[OwnerId] [uniqueidentifier] NOT NULL,
	[LastModified] [datetime] NOT NULL
) 
ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSModifiedDefaultSources') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSModifiedDefaultSources DROP CONSTRAINT PK_MSSModifiedDefaultSources END ALTER TABLE dbo.MSSModifiedDefaultSources WITH NOCHECK ADD CONSTRAINT PK_MSSModifiedDefaultSources PRIMARY KEY CLUSTERED ([OwnerId]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSModifiedDefaultSources') AND name = N'IX_MSSModifiedDefaultSources_LastModified') CREATE NONCLUSTERED INDEX IX_MSSModifiedDefaultSources_LastModified ON dbo.MSSModifiedDefaultSources
(
    [LastModified]
)  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryConditions') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryConditions(
    [Id] [uniqueidentifier] NOT NULL,
	[QueryRuleId] [uniqueidentifier] NOT NULL,
	[Type] [tinyint] NOT NULL,
	[Order] [tinyint] NOT NULL,
	[SubjectTermsOrigin] [tinyint] NOT NULL,
	[MatchingOptions] [tinyint] NOT NULL,
	[CreatedWithSimpleUI] [bit] NOT NULL,
	[Keyword_LCID] [int] NULL,
    [Keyword_ResourceStringName] [nvarchar] (64) NULL,
	[CommonQuery_SourceId] [uniqueidentifier] NULL,
	[CommonQuery_Threshold] [float] NULL,
	[CommonQuery_Additions] [nvarchar] (4000) NULL,
	[CommonlyClickedProperty_PropertyName] [nvarchar] (64) NULL,
	[CommonlyClickedProperty_PropertyValues] [nvarchar] (4000) NULL,
	[CommonlyClickedProperty_Threshold] [float] NULL,
	[RegularExpression_Pattern] [nvarchar] (512) NULL,
    [TaxonomyDictionary_DisplayName] [nvarchar] (256) NULL,
    [TaxonomyDictionary_DictionaryId] [int] NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryConditions') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryConditions DROP CONSTRAINT PK_MSSQueryConditions END ALTER TABLE dbo.MSSQueryConditions WITH NOCHECK ADD CONSTRAINT PK_MSSQueryConditions PRIMARY KEY CLUSTERED
(
	[Id]
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryConditions') AND name = N'IX_MSSQueryConditions_QueryRuleId') CREATE UNIQUE NONCLUSTERED INDEX IX_MSSQueryConditions_QueryRuleId ON dbo.MSSQueryConditions
(
	[QueryRuleId],
    [Order]
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryConditions') AND name = N'IX_MSSQueryConditions_TaxonomyDictionaryId') CREATE NONCLUSTERED INDEX IX_MSSQueryConditions_TaxonomyDictionaryId ON dbo.MSSQueryConditions
(
	[TaxonomyDictionary_DictionaryId]
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSKeywords') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSKeywords (
	[QueryConditionId] [uniqueidentifier] NOT NULL,
	[Term] [nvarchar] (100) NOT NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSKeywords') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSKeywords DROP CONSTRAINT PK_MSSKeywords END ALTER TABLE dbo.MSSKeywords WITH NOCHECK ADD CONSTRAINT PK_MSSKeywords PRIMARY KEY CLUSTERED
(
	[Term],
    [QueryConditionId]
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSKeywords') AND name = N'IX_MSSKeywords_QueryConditionId') CREATE NONCLUSTERED INDEX IX_MSSKeywords_QueryConditionId ON dbo.MSSKeywords
(
	[QueryConditionId],
	[Term]
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTaxonomyDictionaries') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTaxonomyDictionaries(
  [Id]                  [int] IDENTITY(100,1) NOT NULL,
  [ServiceTermStoreId]  [uniqueidentifier] NOT NULL,
  [SiteSubscriptionId]  [uniqueidentifier] NOT NULL,
  [TermSetId]           [uniqueidentifier] NOT NULL,
  [TermId]              [uniqueidentifier] NOT NULL,
  [TermStoreId]         [uniqueidentifier] NOT NULL,
  [LastUseTime]         [datetime]         NOT NULL DEFAULT(GETUTCDATE()),
  [CompiledTermsCount]  [int]              NOT NULL DEFAULT(0)
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSTaxonomyDictionaries') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSTaxonomyDictionaries DROP CONSTRAINT PK_MSSTaxonomyDictionaries END ALTER TABLE dbo.MSSTaxonomyDictionaries WITH NOCHECK ADD CONSTRAINT PK_MSSTaxonomyDictionaries PRIMARY KEY CLUSTERED
(
	[Id]
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTaxonomyDictionaries') AND name = N'IX_MSSTaxonomyDictionaries_Ids') CREATE UNIQUE NONCLUSTERED INDEX IX_MSSTaxonomyDictionaries_Ids ON dbo.MSSTaxonomyDictionaries
(
    [ServiceTermStoreId],
    [SiteSubscriptionId],
    [TermSetId],
    [TermId],
    [TermStoreId]
)  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTaxonomyDictionaries') AND name = N'IX_MSSTaxonomyDictionaries_LastUseTime') CREATE NONCLUSTERED INDEX IX_MSSTaxonomyDictionaries_LastUseTime ON dbo.MSSTaxonomyDictionaries
(
    [LastUseTime]
)  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryConfigurationSystem') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryConfigurationSystem(
  [QueryRuleLastModified]   [datetime] NOT NULL,
  [SourceLastModified]      [datetime] NOT NULL,
  [ResultTypeLastModified]  [datetime] NOT NULL,
  [UserSegmentLastModified] [datetime] NOT NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'DF_MSSQueryConfigurationSystem_QueryRule') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryConfigurationSystem DROP CONSTRAINT DF_MSSQueryConfigurationSystem_QueryRule END ALTER TABLE dbo.MSSQueryConfigurationSystem WITH NOCHECK ADD CONSTRAINT DF_MSSQueryConfigurationSystem_QueryRule DEFAULT (getutcdate()) FOR [QueryRuleLastModified]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'DF_MSSQueryConfigurationSystem_Source') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryConfigurationSystem DROP CONSTRAINT DF_MSSQueryConfigurationSystem_Source END ALTER TABLE dbo.MSSQueryConfigurationSystem WITH NOCHECK ADD CONSTRAINT DF_MSSQueryConfigurationSystem_Source DEFAULT (getutcdate()) FOR [SourceLastModified] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'DF_MSSQueryConfigurationSystem_ResultType') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryConfigurationSystem DROP CONSTRAINT DF_MSSQueryConfigurationSystem_ResultType END ALTER TABLE dbo.MSSQueryConfigurationSystem WITH NOCHECK ADD CONSTRAINT DF_MSSQueryConfigurationSystem_ResultType DEFAULT (getutcdate()) FOR [ResultTypeLastModified]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'DF_MSSQueryConfigurationSystem_UserSegment') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryConfigurationSystem DROP CONSTRAINT DF_MSSQueryConfigurationSystem_UserSegment END ALTER TABLE dbo.MSSQueryConfigurationSystem WITH NOCHECK ADD CONSTRAINT DF_MSSQueryConfigurationSystem_UserSegment DEFAULT (getutcdate()) FOR [UserSegmentLastModified]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryRules') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryRules(
  [Id] [uniqueidentifier] NOT NULL,
  [DisplayName] [nvarchar] (64) NOT NULL,
  [IsSystem] [bit] NOT NULL,
  [OwnerId] [uniqueidentifier] NOT NULL,
  [StartDate] [datetime] NULL,
  [EndDate] [datetime] NULL,
  [ReviewDate] [datetime] NULL,
  [Contact] [nvarchar] (256) NULL,
  [IsBestBetOnly] [bit] NOT NULL DEFAULT(0),
  [LastModified] [datetime] NOT NULL,
  [CreationDate] [datetime] NOT NULL CONSTRAINT [DF_MSSQueryRules_CreationDate] default (GETUTCDATE())
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryRules') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRules DROP CONSTRAINT PK_MSSQueryRules END ALTER TABLE dbo.MSSQueryRules WITH NOCHECK ADD CONSTRAINT PK_MSSQueryRules PRIMARY KEY  CLUSTERED
    (
        [Id]
    )  ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSQueryRules_DisplayName') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRules DROP CONSTRAINT UK_MSSQueryRules_DisplayName END ALTER TABLE dbo.MSSQueryRules WITH NOCHECK ADD CONSTRAINT UK_MSSQueryRules_DisplayName UNIQUE (DisplayName, OwnerId)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryRules') AND name = N'IX_MSSQueryRules_OwnerId') CREATE NONCLUSTERED INDEX IX_MSSQueryRules_OwnerId ON dbo.MSSQueryRules ([OwnerId])  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryRuleConsumerOptOut') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryRuleConsumerOptOut(
  [ConsumerId] [uniqueidentifier] NOT NULL,
  [QueryRuleId] [uniqueidentifier] NOT NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryRuleConsumerOptOut') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRuleConsumerOptOut DROP CONSTRAINT PK_MSSQueryRuleConsumerOptOut END ALTER TABLE dbo.MSSQueryRuleConsumerOptOut WITH NOCHECK ADD CONSTRAINT PK_MSSQueryRuleConsumerOptOut PRIMARY KEY  CLUSTERED
    (
        [ConsumerId],
        [QueryRuleId]
    )  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryRuleGroups') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryRuleGroups(
  [Id] [uniqueidentifier] NOT NULL,
  [Name] [nvarchar] (256) NOT NULL,
  [OwnerId] [uniqueidentifier] NOT NULL,
  [LastModified] [datetime] NOT NULL,
  [CreationDate] [datetime] NOT NULL CONSTRAINT [DF_MSSQueryRuleGroups_CreationDate] default (GETUTCDATE())
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryRuleGroups') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRuleGroups DROP CONSTRAINT PK_MSSQueryRuleGroups END ALTER TABLE dbo.MSSQueryRuleGroups WITH NOCHECK ADD CONSTRAINT PK_MSSQueryRuleGroups PRIMARY KEY  CLUSTERED
    (
        [Id]
    )  ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSQueryRuleGroups_Name') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRuleGroups DROP CONSTRAINT UK_MSSQueryRuleGroups_Name END ALTER TABLE dbo.MSSQueryRuleGroups WITH NOCHECK ADD CONSTRAINT UK_MSSQueryRuleGroups_Name UNIQUE (Name, OwnerId)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryRuleGroupMembership') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryRuleGroupMembership(
  [GroupId] [uniqueidentifier] NOT NULL,
  [QueryRuleId] [uniqueidentifier] NOT NULL,
  [OwnerId] [uniqueidentifier] NOT NULL,
  [Order] [tinyint] NOT NULL,
  [ProcessingDirective] [tinyint] NOT NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryRuleGroupMembership') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRuleGroupMembership DROP CONSTRAINT PK_MSSQueryRuleGroupMembership END ALTER TABLE dbo.MSSQueryRuleGroupMembership WITH NOCHECK ADD CONSTRAINT PK_MSSQueryRuleGroupMembership PRIMARY KEY  CLUSTERED
    (
        [GroupId],
        [QueryRuleId]
    )  ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSQueryRuleGroupMembership_Rule') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRuleGroupMembership DROP CONSTRAINT UK_MSSQueryRuleGroupMembership_Rule END ALTER TABLE dbo.MSSQueryRuleGroupMembership WITH NOCHECK ADD CONSTRAINT UK_MSSQueryRuleGroupMembership_Rule UNIQUE (QueryRuleId, OwnerId)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryActions') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryActions(
  [Id] [uniqueidentifier] NOT NULL,
  [QueryRuleId] [uniqueidentifier] NOT NULL,
  [Type] [tinyint] NOT NULL,
  [Order] [tinyint] NOT NULL,
  [AlwaysShow] [bit] NOT NULL default(0),
  [QueryTransformId] [uniqueidentifier] NULL,
  [ResultTitle] [nvarchar] (max) NULL,
  [ResultTitleUrl] [nvarchar] (2048) NULL,
  [GroupTemplateId] [nvarchar] (2048) NULL,
  [ItemTemplateId] [nvarchar] (2048) NULL,
  [Properties] [nvarchar] (max) NULL,
  [ResultTableType]  [nvarchar] (64) NULL,
  [ResultTitleResourceStringName]  [nvarchar] (256) NULL,
  [EnableOnClickThroughOptions] [tinyint] NOT NULL default 0,
  [LicenseRequired] [tinyint] NOT NULL CONSTRAINT [DF_MSSQueryRules_LicenseRequired] default(1)
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryActions') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryActions DROP CONSTRAINT PK_MSSQueryActions END ALTER TABLE dbo.MSSQueryActions WITH NOCHECK ADD CONSTRAINT PK_MSSQueryActions PRIMARY KEY  CLUSTERED
    (
        [Id]
    )  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryActions') AND name = N'IX_MSSQueryActions_QueryRuleId') CREATE NONCLUSTERED INDEX IX_MSSQueryActions_QueryRuleId ON dbo.MSSQueryActions
(
    [QueryRuleId],
    [Order]
)  ON [PRIMARY] 
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryTransforms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryTransforms (
    [Id] [uniqueidentifier] NOT NULL,
    [ParentId] [uniqueidentifier] NULL,
    [ParentType] [tinyint] NOT NULL DEFAULT(0),
    [OwnerId] [uniqueidentifier] NULL,
    [IsSystem] [bit] NOT NULL DEFAULT(0),
    [SourceId] [uniqueidentifier] NULL,
    [QueryLanguage] [tinyint] NOT NULL DEFAULT(0),
    [QueryTemplate] [nvarchar] (2048) NULL,
    [Properties] [nvarchar] (max) NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryTransforms') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryTransforms DROP CONSTRAINT PK_MSSQueryTransforms END ALTER TABLE dbo.MSSQueryTransforms WITH NOCHECK ADD CONSTRAINT PK_MSSQueryTransforms PRIMARY KEY  CLUSTERED
    (
        [Id]
    )  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryTransforms') AND name = N'IX_MSSQueryTransforms_ParentId') CREATE NONCLUSTERED INDEX IX_MSSQueryTransforms_ParentId ON dbo.MSSQueryTransforms ([ParentId])  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryPropertyExpressions') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryPropertyExpressions (
    [Id] [uniqueidentifier] NOT NULL,
    [ParentId] [uniqueidentifier] NOT NULL,
    [PropertyName]      [nvarchar] (256)  NOT NULL,
    [Expression]        [nvarchar] (2048)  NOT NULL,
    [ExpressionFields]  [nvarchar] (max)   NULL,
    [Order]             [tinyint] NOT NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryPropertyExpressions') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryPropertyExpressions DROP CONSTRAINT PK_MSSQueryPropertyExpressions END ALTER TABLE dbo.MSSQueryPropertyExpressions WITH NOCHECK ADD CONSTRAINT PK_MSSQueryPropertyExpressions PRIMARY KEY  CLUSTERED
    (
        [Id]
    )  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryPropertyExpressions') AND name = N'IX_MSSQueryPropertyExpressions_ParentId') CREATE NONCLUSTERED INDEX IX_MSSQueryPropertyExpressions_ParentId ON dbo.MSSQueryPropertyExpressions ([ParentId])  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryParameters') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryParameters (
    [OwnerId] [uniqueidentifier] NOT NULL,
    [ParentId] [uniqueidentifier] NOT NULL,
    [ParameterName] [nvarchar] (256)  NOT NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryParameters') AND name = N'IX_MSSQueryParameters_OwnerId') CREATE CLUSTERED INDEX IX_MSSQueryParameters_OwnerId ON dbo.MSSQueryParameters ([OwnerId], [ParameterName])  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryParameters') AND name = N'IX_MSSQueryParameters_ParentId') CREATE NONCLUSTERED INDEX IX_MSSQueryParameters_ParentId ON dbo.MSSQueryParameters ([ParentId])  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSModifiedQueryParameters') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSModifiedQueryParameters (
    [OwnerId] [uniqueidentifier] NOT NULL,
    [LastModified] [datetime] NOT NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSModifiedQueryParameters') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSModifiedQueryParameters DROP CONSTRAINT PK_MSSModifiedQueryParameters END ALTER TABLE dbo.MSSModifiedQueryParameters WITH NOCHECK ADD CONSTRAINT PK_MSSModifiedQueryParameters PRIMARY KEY CLUSTERED ([OwnerId]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSModifiedQueryParameters') AND name = N'IX_MSSModifiedQueryParameters_LastModified') CREATE NONCLUSTERED INDEX IX_MSSModifiedQueryParameters_LastModified ON dbo.MSSModifiedQueryParameters
(
    [LastModified]
)  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryRuleBestBetMapping') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryRuleBestBetMapping(
  [BestBetId] [uniqueidentifier] NOT NULL,
  [QueryRuleId] [uniqueidentifier] NOT NULL,
  [Order] [tinyint] NOT NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryRuleBestBetMapping') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRuleBestBetMapping DROP CONSTRAINT PK_MSSQueryRuleBestBetMapping END ALTER TABLE dbo.MSSQueryRuleBestBetMapping WITH NOCHECK ADD CONSTRAINT PK_MSSQueryRuleBestBetMapping PRIMARY KEY  CLUSTERED
    (
        [QueryRuleId],
        [BestBetId]
    )  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryRuleBestBetMapping') AND name = N'IX_MSSQueryRuleBestBetMapping_BestBetId') CREATE NONCLUSTERED INDEX IX_MSSQueryRuleBestBetMapping_BestBetId ON dbo.MSSQueryRuleBestBetMapping
(
    [BestBetId]
)  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSContextConditions') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSContextConditions(
    [Id]                [uniqueidentifier] NOT NULL,
    [QueryRuleId]       [uniqueidentifier] NOT NULL,
    [Order]             [tinyint]          NOT NULL,
    [Expression]        [nvarchar] (2048)  NULL,
    [ExpressionFields]  [nvarchar] (max)   NULL,
   	[Type]              [tinyint]          NOT NULL,
    [ExtId1]            [uniqueidentifier] NULL,
    [ExtId2]            [uniqueidentifier] NULL,
    [ExtId3]            [uniqueidentifier] NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSContextConditions') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSContextConditions DROP CONSTRAINT PK_MSSContextConditions END ALTER TABLE dbo.MSSContextConditions WITH NOCHECK ADD CONSTRAINT PK_MSSContextConditions PRIMARY KEY CLUSTERED
(
	[Id]
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSContextConditions') AND name = N'IX_MSSContextConditions_QueryRuleId') CREATE NONCLUSTERED INDEX IX_MSSContextConditions_QueryRuleId ON dbo.MSSContextConditions
(
    [QueryRuleId]
)  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSDeletedQueryRules') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSDeletedQueryRules
(
	[Id]         [uniqueidentifier] NOT NULL,
	[OwnerId]    [uniqueidentifier] NOT NULL,
	[DeleteTime] [datetime] NOT NULL
) 
ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSDeletedQueryRules') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSDeletedQueryRules DROP CONSTRAINT PK_MSSDeletedQueryRules END ALTER TABLE dbo.MSSDeletedQueryRules WITH NOCHECK ADD CONSTRAINT PK_MSSDeletedQueryRules PRIMARY KEY CLUSTERED ([Id]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSDeletedQueryRules') AND name = N'IX_MSSDeletedQueryRules_DeleteTime') CREATE NONCLUSTERED INDEX IX_MSSDeletedQueryRules_DeleteTime ON dbo.MSSDeletedQueryRules
(
    [DeleteTime]
)  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSDeletedSources') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSDeletedSources
(
	[Id]         [uniqueidentifier] NOT NULL,
	[OwnerId]    [uniqueidentifier] NOT NULL,
	[DeleteTime] [datetime] NOT NULL
) 
ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSDeletedSources') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSDeletedSources DROP CONSTRAINT PK_MSSDeletedSources END ALTER TABLE dbo.MSSDeletedSources WITH NOCHECK ADD CONSTRAINT PK_MSSDeletedSources PRIMARY KEY CLUSTERED ([Id]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSDeletedSources') AND name = N'IX_MSSDeletedSources_DeleteTime') CREATE NONCLUSTERED INDEX IX_MSSDeletedSources_DeleteTime ON dbo.MSSDeletedSources
(
    [DeleteTime]
)  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSDeletedResultItemTypes') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSDeletedResultItemTypes
(
	[Id]         [uniqueidentifier] NOT NULL,
	[OwnerId]    [uniqueidentifier] NOT NULL,
	[DeleteTime] [datetime] NOT NULL
) 
ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSDeletedResultItemTypes') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSDeletedResultItemTypes DROP CONSTRAINT PK_MSSDeletedResultItemTypes END ALTER TABLE dbo.MSSDeletedResultItemTypes WITH NOCHECK ADD CONSTRAINT PK_MSSDeletedResultItemTypes PRIMARY KEY CLUSTERED ([Id]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSDeletedResultItemTypes') AND name = N'IX_MSSDeletedResultItemTypes_DeleteTime') CREATE NONCLUSTERED INDEX IX_MSSDeletedResultItemTypes_DeleteTime ON dbo.MSSDeletedResultItemTypes
(
    [DeleteTime]
)  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSOwnersToDelete') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSOwnersToDelete
(
    [Id]          [uniqueidentifier] NOT NULL,
    [ReleaseTime] [datetime] NOT NULL
) 
ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSOwnersToDelete') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSOwnersToDelete DROP CONSTRAINT PK_MSSOwnersToDelete END ALTER TABLE dbo.MSSOwnersToDelete WITH NOCHECK ADD CONSTRAINT PK_MSSOwnersToDelete PRIMARY KEY CLUSTERED ([Id]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSOwnersToDelete') AND name = N'IX_MSSOwnersToDelete_ReleaseTime') CREATE NONCLUSTERED INDEX IX_MSSOwnersToDelete_ReleaseTime ON dbo.MSSOwnersToDelete
(
    [ReleaseTime]
)  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSModifiedQueryRuleOptOuts') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSModifiedQueryRuleOptOuts
(
	[ConsumerId] [uniqueidentifier] NOT NULL,
	[ModifyTime] [datetime] NOT NULL
) 
ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSModifiedQueryRuleOptOuts') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSModifiedQueryRuleOptOuts DROP CONSTRAINT PK_MSSModifiedQueryRuleOptOuts END ALTER TABLE dbo.MSSModifiedQueryRuleOptOuts WITH NOCHECK ADD CONSTRAINT PK_MSSModifiedQueryRuleOptOuts PRIMARY KEY CLUSTERED ([ConsumerId]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSModifiedQueryRuleOptOuts') AND name = N'IX_MSSModifiedQueryRuleOptOuts_ModifyTime') CREATE NONCLUSTERED INDEX IX_MSSModifiedQueryRuleOptOuts_ModifyTime ON dbo.MSSModifiedQueryRuleOptOuts
(
    [ModifyTime]
)  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSOwnersConfigured') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSOwnersConfigured
(
	[OwnerId]        [uniqueidentifier] NOT NULL,
	[CreateTime]     [datetime] NOT NULL
) 
ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSOwnersConfigured') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSOwnersConfigured DROP CONSTRAINT PK_MSSOwnersConfigured END ALTER TABLE dbo.MSSOwnersConfigured WITH NOCHECK ADD CONSTRAINT PK_MSSOwnersConfigured PRIMARY KEY CLUSTERED ([OwnerId]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSImportMap') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSImportMap
(
	[OriginalId]       [uniqueidentifier] NOT NULL,
	[ImportedId]       [uniqueidentifier] NOT NULL,
    [RecordType]       [nvarchar] (16)    NOT NULL,
	[OwnerId]          [uniqueidentifier] NOT NULL
) 
ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSImportMap') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSImportMap DROP CONSTRAINT PK_MSSImportMap END ALTER TABLE dbo.MSSImportMap WITH NOCHECK ADD CONSTRAINT PK_MSSImportMap PRIMARY KEY CLUSTERED ([OriginalId], [OwnerId]) ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UQ_MSSImportMap_ImportedId') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSImportMap DROP CONSTRAINT UQ_MSSImportMap_ImportedId END ALTER TABLE dbo.MSSImportMap WITH NOCHECK ADD CONSTRAINT UQ_MSSImportMap_ImportedId UNIQUE ([ImportedId]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSImportMap') AND name = N'IX_MSSImportMap_OwnerId') CREATE NONCLUSTERED INDEX IX_MSSImportMap_OwnerId ON dbo.MSSImportMap ([OwnerId]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBestBetResults') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSBestBetResults(
  [Id] [uniqueidentifier] NOT NULL,
  [OwnerId] [uniqueidentifier] NOT NULL,
  [Title] [nvarchar] (100) NOT NULL,
  [Url] [nvarchar] (442) NULL,
  [Url2] [nvarchar] (1606) NULL,
  [Description] [nvarchar] (500) NULL,
  [IsVisualBestBet] [bit] NOT NULL,
  [DeleteIfUnused] [bit] NOT NULL default 0,
  [LastModified] [datetime] NOT NULL default GETUTCDATE()
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSBestBetResults') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSBestBetResults DROP CONSTRAINT PK_MSSBestBetResults END ALTER TABLE dbo.MSSBestBetResults WITH NOCHECK ADD CONSTRAINT PK_MSSBestBetResults PRIMARY KEY  CLUSTERED
    (
        [Id]
    )  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSBestBetResults') AND name = N'UK_MSSBestBetResults_Url') CREATE UNIQUE NONCLUSTERED INDEX UK_MSSBestBetResults_Url ON dbo.MSSBestBetResults 
( 
Url, 
OwnerId 
) 
WHERE Url IS NOT NULL 
ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSUserSegments') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSUserSegments(
  [Id] [uniqueidentifier] NOT NULL,
  [OwnerId] [uniqueidentifier] NOT NULL,
  [DisplayName] [nvarchar] (100) NOT NULL,
  [Description] [nvarchar] (500) NULL,
  [DeleteIfUnused] [bit] NOT NULL,
  [LastModified] [datetime] NOT NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSUserSegments') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSUserSegments DROP CONSTRAINT PK_MSSUserSegments END ALTER TABLE dbo.MSSUserSegments WITH NOCHECK ADD CONSTRAINT PK_MSSUserSegments PRIMARY KEY  CLUSTERED
    (
        [Id]
    )  ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSUserSegments_DisplayName') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSUserSegments DROP CONSTRAINT UK_MSSUserSegments_DisplayName END ALTER TABLE dbo.MSSUserSegments WITH NOCHECK ADD CONSTRAINT UK_MSSUserSegments_DisplayName UNIQUE (DisplayName, OwnerId)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSUserSegmentTerms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSUserSegmentTerms(
  [TermId] [uniqueidentifier] NOT NULL,
  [UserSegmentId] [uniqueidentifier] NOT NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSUserSegmentTerms') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSUserSegmentTerms DROP CONSTRAINT PK_MSSUserSegmentTerms END ALTER TABLE dbo.MSSUserSegmentTerms WITH NOCHECK ADD CONSTRAINT PK_MSSUserSegmentTerms PRIMARY KEY  CLUSTERED
    (
        [UserSegmentId],
        [TermId]
    )  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSDeletedUserSegments') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSDeletedUserSegments
(
	[Id]         [uniqueidentifier] NOT NULL,
	[OwnerId]    [uniqueidentifier] NOT NULL,
	[DeleteTime] [datetime] NOT NULL
) 
ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSDeletedUserSegments') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSDeletedUserSegments DROP CONSTRAINT PK_MSSDeletedUserSegments END ALTER TABLE dbo.MSSDeletedUserSegments WITH NOCHECK ADD CONSTRAINT PK_MSSDeletedUserSegments PRIMARY KEY CLUSTERED ([Id]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSDeletedUserSegments') AND name = N'IX_MSSDeletedUserSegments_DeleteTime') CREATE NONCLUSTERED INDEX IX_MSSDeletedUserSegments_DeleteTime ON dbo.MSSDeletedUserSegments
(
    [DeleteTime]
)  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogUrl') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogUrl (
    [urlId] [INT] IDENTITY (1, 1) NOT NULL ,
    [url] [NVARCHAR] (1024) NULL ,
    [urlHash] [INT] NULL ,
    [lastReference] [smalldatetime] NULL,
    [Title] [NVARCHAR] (1500) NULL,
    [TitleHash] [INT] NOT NULL DEFAULT (0)
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogUrl') AND name = N'PK_MSSQLogUrl') CREATE CLUSTERED INDEX PK_MSSQLogUrl ON dbo.MSSQLogUrl([urlId])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogUrl') AND name = N'IX_MSSQLogUrl_Hash') CREATE NONCLUSTERED INDEX IX_MSSQLogUrl_Hash ON dbo.MSSQLogUrl([urlHash])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogUrl') AND name = N'IX_MSSQLogUrl_LastReference') CREATE NONCLUSTERED INDEX IX_MSSQLogUrl_LastReference ON dbo.MSSQLogUrl([lastReference])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogQueryString') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogQueryString (
    [queryId] [INT] IDENTITY (1, 1) NOT NULL ,
    [queryString] [NVARCHAR] (1024)  NULL ,
    [queryStringHash] [INT]  NULL ,
    [lastReference] [smalldatetime] NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogQueryString') AND name = N'PK_MSSQLogQueryString') CREATE CLUSTERED INDEX PK_MSSQLogQueryString ON dbo.MSSQLogQueryString([queryId])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogQueryString') AND name = N'IX_MSSQLogQueryString_Hash') CREATE NONCLUSTERED INDEX IX_MSSQLogQueryString_Hash ON dbo.MSSQLogQueryString([queryStringHash])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogQueryString') AND name = N'IX_MSSQLogQueryString_LastReference') CREATE NONCLUSTERED INDEX IX_MSSQLogQueryString_LastReference ON dbo.MSSQLogQueryString([lastReference])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSAcronyms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSAcronyms(
    [AcronymId] [INT] IDENTITY(1,1) NOT NULL,
    [Definition] [NVARCHAR](1000) NULL,
    [Acronym] [NVARCHAR](50) NULL,
    [Count] [INT] NOT NULL,
    [TermCount] [INT] NULL,
    [AcronymHash] [INT] NULL,
    [DefinitionHash] [INT] NULL,
    [PropertyStoreId] [uniqueidentifier] NULL,
    [IsDeleted] [BIT] NULL,
    [tenantId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000')
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSAcronyms') AND name = N'IX_AcronymAcronym') CREATE NONCLUSTERED INDEX IX_AcronymAcronym ON dbo.MSSAcronyms ([tenantId], [Acronym])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSAcronyms') AND name = N'IX_AcronymDefinitionHash') CREATE NONCLUSTERED INDEX IX_AcronymDefinitionHash ON dbo.MSSAcronyms ([tenantId], [DefinitionHash])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSAcronyms') AND name = N'IX_AcronymHash') CREATE CLUSTERED INDEX IX_AcronymHash ON dbo.MSSAcronyms ([PropertyStoreId], [tenantId], [AcronymHash], [DefinitionHash])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSAcronyms') AND name = N'IX_AcronymId') CREATE NONCLUSTERED INDEX IX_AcronymId ON dbo.MSSAcronyms ([tenantId], [AcronymId])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSAcronyms') AND name = N'IX_MSSAcronyms_AcronymHash') CREATE NONCLUSTERED INDEX IX_MSSAcronyms_AcronymHash ON dbo.MSSAcronyms ([tenantId], [AcronymHash]) INCLUDE ([AcronymId], [Acronym], [TermCount])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSAcronymTerms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSAcronymTerms(
    [AcronymId] [INT] NOT NULL,
    [Term] [NVARCHAR](200) NULL,
    [TermHash] [INT] NULL,
    [tenantId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000')
) 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSAcronymTerms') AND name = N'IX_TermsAcronymId') CREATE CLUSTERED INDEX IX_TermsAcronymId ON dbo.MSSAcronymTerms ([tenantId], [AcronymId])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSessionAcronyms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSessionAcronyms(
    [Definition] [NVARCHAR](1000) NULL,
    [Acronym] [NVARCHAR](50) NULL,
    [Count] [INT] NOT NULL,
    [TermCount] [INT] NULL,
    [AcronymHash] [INT] NULL,
    [DefinitionHash] [INT] NULL,
    [PropertyStoreId] [uniqueidentifier] NULL,
    [Term] [NVARCHAR](200) NULL,
    [TermHash] [INT] NULL,
    [AcronymId] [INT] NULL,
    [tenantId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000')
) 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSessionAcronyms') AND name = N'IX_AcronymHash') CREATE CLUSTERED INDEX IX_AcronymHash ON dbo.MSSSessionAcronyms ([PropertyStoreId], [tenantId], [AcronymHash], [DefinitionHash])
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogSearchCounts') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogSearchCounts(
    [QueryId] [INT] NULL,
    [QueryCount] [INT] NULL,
    [TermCount] [INT] NULL,
    [IsDeleted] [BIT] NULL,
    [QueryString] NVARCHAR(1024) NULL,
    [QueryStringHash] [INT] NULL,
    [OwnerId] [INT] NULL,
    [ClickCount] [INT] DEFAULT(0) NOT NULL,
    [LCID] [INT] DEFAULT(0) NOT NULL,
    [AlwaysSuggest] [BIT] CONSTRAINT DF_MSSQLogSearchCounts_AlwaysSuggest DEFAULT(0) NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogSearchCounts') AND name = N'IX_QueryId') CREATE CLUSTERED INDEX IX_QueryId ON dbo.MSSQLogSearchCounts ([OwnerId], [QueryId])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogSearchCounts') AND name = N'IX_MSSQLogSearchCounts_Hash') CREATE NONCLUSTERED INDEX IX_MSSQLogSearchCounts_Hash ON dbo.MSSQLogSearchCounts ([OwnerId], [QueryStringHash])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogSearchCounts') AND name = N'IX_MSSQLogSearchCounts_QueryCount') CREATE NONCLUSTERED INDEX IX_MSSQLogSearchCounts_QueryCount ON dbo.MSSQLogSearchCounts ([OwnerId], [QueryCount] DESC) INCLUDE ([QueryId], [TermCount], [QueryString])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogClickPropertyStats') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogClickPropertyStats(
    [QueryId] [INT] NULL,
    [Value] [INT] NULL,
    [ClickCount] [REAL] DEFAULT(0.0) NOT NULL,
    [IsDeleted] [BIT] NULL,
    [OwnerId] [INT] NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogClickPropertyStats') AND name = N'IX_QueryId') CREATE UNIQUE CLUSTERED INDEX IX_QueryId ON dbo.MSSQLogClickPropertyStats ([OwnerId], [QueryId], [Value]) WITH (IGNORE_DUP_KEY = ON)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogQueryTerms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogQueryTerms(
    [QueryId] [INT] NOT NULL,
    [QueryTerm] [NVARCHAR](200) NOT NULL,
    [QueryTermHash] [INT] NULL,
    [QueryCount] [INT] NULL,
    [OwnerId] [INT] NULL
) 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogQueryTerms') AND name = N'IX_QLogQueryTerms') CREATE NONCLUSTERED INDEX IX_QLogQueryTerms ON dbo.MSSQLogQueryTerms ([OwnerId], [QueryId])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogQueryTerms') AND name = N'IX_QueryTermHashQueryId') CREATE CLUSTERED INDEX IX_QueryTermHashQueryId ON dbo.MSSQLogQueryTerms ([OwnerId], [QueryTermHash], [QueryId])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogQueryTerms') AND name = N'IX_QueryLogText') CREATE NONCLUSTERED INDEX IX_QueryLogText ON dbo.MSSQLogQueryTerms([OwnerId], [QueryTerm]) INCLUDE ([QueryTermHash])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogSessionSearchCounts') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogSessionSearchCounts(
    [QueryId] [INT] NULL,
    [OwnerId] [INT] NULL,
    [QueryCount] [INT] NULL,
    [ClickCount] [INT] NOT NULL,
    [TermCount] [INT] NULL,
    [QueryTerm] [NVARCHAR](200) NOT NULL,
    [QueryTermHash] [INT] NULL,
    [QueryString] [NVARCHAR] (1024)  NULL ,
    [QueryStringHash] [INT]  NULL ,
    [IsNew] [BIT] NULL,
    [IsNewQuery] [BIT] NULL,
    [LCID] [INT] CONSTRAINT DF_MSSQLogSessionSearchCounts_LCID DEFAULT(0) NOT NULL,
    [TenantId] [UNIQUEIDENTIFIER] CONSTRAINT DF_MSSQLogSessionSearchCounts_TenantId DEFAULT('00000000-0000-0000-0000-000000000000') NOT NULL,
    [SiteId] [UNIQUEIDENTIFIER] CONSTRAINT DF_MSSQLogSessionSearchCounts_SiteId DEFAULT('00000000-0000-0000-0000-000000000000') NOT NULL,
    [WebId] [UNIQUEIDENTIFIER] CONSTRAINT DF_MSSQLogSessionSearchCounts_WebId DEFAULT('00000000-0000-0000-0000-000000000000') NOT NULL,
    [SourceId] [UNIQUEIDENTIFIER] CONSTRAINT DF_MSSQLogSessionSearchCounts_SourceId DEFAULT('00000000-0000-0000-0000-000000000000') NOT NULL,
    [ImportType] [SMALLINT] CONSTRAINT DF_MSSQLogSessionSearchCounts_ImportType DEFAULT(0) NOT NULL,
    [AlwaysSuggest] [BIT] CONSTRAINT DF_MSSQLogSessionSearchCounts_AlwaysSuggest DEFAULT(0) NOT NULL
) 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogSessionSearchCounts') AND name = N'IX_QueryId') CREATE NONCLUSTERED INDEX IX_QueryId ON dbo.MSSQLogSessionSearchCounts ([OwnerId], [QueryId])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogSessionSearchCounts') AND name = N'IX_QueryHash') CREATE CLUSTERED INDEX IX_QueryHash ON dbo.MSSQLogSessionSearchCounts ([TenantId], [SiteId], [WebId], [SourceId], [ImportType], [QueryStringHash])
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogSessionOwners') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogSessionOwners(
    [IsNewOwner] [BIT] NULL,
    [TenantId] [UNIQUEIDENTIFIER] CONSTRAINT DF_MSSQLogSessionOwners_TenantId DEFAULT('00000000-0000-0000-0000-000000000000') NOT NULL ,
    [SiteId] [UNIQUEIDENTIFIER] CONSTRAINT DF_MSSQLogSessionOwners_SiteId DEFAULT('00000000-0000-0000-0000-000000000000') NOT NULL,
    [WebId] [UNIQUEIDENTIFIER] CONSTRAINT DF_MSSQLogSessionOwners_WebId DEFAULT('00000000-0000-0000-0000-000000000000') NOT NULL,
    [SourceId] [UNIQUEIDENTIFIER] CONSTRAINT DF_MSSQLogSessionOwners_SourceId DEFAULT('00000000-0000-0000-0000-000000000000') NOT NULL,
    [OwnerId] [INT] NULL,
    [QueryVolume] [INT] NULL,
    [ImportType] [SMALLINT] CONSTRAINT DF_MSSQLogSessionOwners_ImportType DEFAULT(0) NOT NULL
) 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogSessionOwners') AND name = N'IX_Owner') CREATE CLUSTERED INDEX IX_Owner ON dbo.MSSQLogSessionOwners ([TenantId], [SiteId], [WebId], [SourceId], [ImportType])
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogSessionPropertyStats') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogSessionPropertyStats(
    [QueryString] [NVARCHAR] (1024)  NULL,
    [QueryStringHash] [INT]  NULL ,
    [TenantId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000'),
    [SiteId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000'),
    [WebId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000'),
    [SourceId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000'),
    [IsNewProperty] [BIT] NULL,
    [Value] [INT] NULL,
    [ClickCount] [REAL] NULL,
    [QueryId] [INT] NULL,
    [OwnerId] [INT] NULL
) 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogSessionPropertyStats') AND name = N'IX_QueryId') CREATE NONCLUSTERED INDEX IX_QueryId ON dbo.MSSQLogSessionPropertyStats ([OwnerId], [QueryId])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogSessionPropertyStats') AND name = N'IX_QueryHash') CREATE CLUSTERED INDEX IX_QueryHash ON dbo.MSSQLogSessionPropertyStats ([TenantId], [SiteId], [WebId], [SourceId], [QueryStringHash])
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogPersonalQueries') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogPersonalQueries(
    [OwnerId] [INT] NULL,
    [UserName] [NVARCHAR] (256) NOT NULL,
    [QueryId] [INT] NOT NULL,
    [QueryCount] [INT] NOT NULL,
    [TermCount] [INT] NOT NULL,
    [IsDeleted] [BIT] NOT NULL DEFAULT(0),
    [QueryString] [NVARCHAR](1024) NULL,
    [QueryStringHash] [INT] NULL,
    [SearchTime] [DATETIME] NULL
) 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPersonalQueries') AND name = N'IX_QueryId') CREATE UNIQUE CLUSTERED INDEX IX_QueryId ON dbo.MSSQLogPersonalQueries ([OwnerId], [UserName], [QueryId]) WITH (IGNORE_DUP_KEY = ON)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogPersonalQueryTerms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogPersonalQueryTerms(
    [OwnerId] [INT] NULL,
    [UserName] [NVARCHAR] (256) NOT NULL,
    [QueryId] [INT] NOT NULL,
    [QueryTerm] [NVARCHAR](200) NOT NULL,
    [QueryTermHash] [INT] NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPersonalQueryTerms') AND name = N'IX_QLogQueryTerms') CREATE NONCLUSTERED INDEX IX_QLogQueryTerms ON dbo.MSSQLogPersonalQueryTerms ([OwnerId], [UserName], [QueryId])
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPersonalQueryTerms') AND name = N'IX_QueryTermHashQueryId') CREATE CLUSTERED INDEX IX_QueryTermHashQueryId ON dbo.MSSQLogPersonalQueryTerms ([OwnerId], [UserName], [QueryTermHash], [QueryId])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogSessionPersonalQueries') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogSessionPersonalQueries(
    [UserName] [NVARCHAR] (256) NOT NULL,
    [QueryId] [INT] NULL,
    [QueryCount] [INT] NULL,
    [TermCount] [INT] NULL,
    [QueryTerm] [NVARCHAR](200) NOT NULL,
    [QueryTermHash] [INT] NULL,
    [ClickedUrlId] [INT] NULL,
    [IsBestBet] [BIT] NULL,
    [IsNew] [BIT] NULL,
    [IsNewResult] [BIT] NULL,
    [IsNewQuery] [BIT] NULL,
    [IsNewOwner] [BIT] NULL,
    [IsNewUrl] [BIT] NULL,
    [QueryString] [NVARCHAR] (1024)  NULL,
    [QueryStringHash] [INT]  NULL,
    [TenantId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000'),
    [SiteId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000'),
    [WebId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000'),
    [SourceId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000'),
    [OwnerId] [INT] NULL,
    [ClickedUrl] [NVARCHAR] (1024) NULL ,
    [ClickedUrlHash] [INT] NULL,
    [ClickedUrlTitle] [NVARCHAR] (1500) NULL,
    [ClickedUrlTitleHash] [INT] NOT NULL DEFAULT (0),
    [SearchTime] [DATETIME] NULL
) 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogSessionPersonalQueries') AND name = N'IX_QueryId') CREATE CLUSTERED INDEX IX_QueryId ON dbo.MSSQLogSessionPersonalQueries ([TenantId], [SiteId], [WebId], [SourceId], [QueryId], [UserName])
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogSessionPersonalQueries') AND name = N'IX_Owner') CREATE NONCLUSTERED INDEX IX_Owner ON dbo.MSSQLogSessionPersonalQueries ([OwnerId], [QueryId], [UserName])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogPersonalResults') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogPersonalResults(
    [OwnerId] [INT] NULL,
    [UserName] [NVARCHAR] (256) NOT NULL,
    [QueryId] [INT] NOT NULL,
    [ClickedUrlId] [INT] NULL,
    [IsBestBet] [BIT] NULL,
    [ClickCount] [INT] NULL,
    [IsDeleted] [BIT] NOT NULL DEFAULT(0),
    [SearchTime] [DATETIME] NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogPersonalResults') AND name = N'IX_QueryId') CREATE UNIQUE CLUSTERED INDEX IX_QueryId ON dbo.MSSQLogPersonalResults ([OwnerId], [UserName], [QueryId], [ClickedUrlId]) WITH (IGNORE_DUP_KEY = ON)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogOwner') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogOwner (
    [OwnerId] [INT] IDENTITY (1, 1) NOT NULL, 
    [TenantId] [UNIQUEIDENTIFIER] DEFAULT('00000000-0000-0000-0000-000000000000') NOT NULL,
    [SiteId] [UNIQUEIDENTIFIER] DEFAULT('00000000-0000-0000-0000-000000000000') NOT NULL,
    [WebId] [UNIQUEIDENTIFIER] DEFAULT('00000000-0000-0000-0000-000000000000') NOT NULL,
    [SourceId] [UNIQUEIDENTIFIER] DEFAULT('00000000-0000-0000-0000-000000000000') NOT NULL,
    [QueryVolume] [INT] DEFAULT(0) NOT NULL,
    [LastReference] [SMALLDATETIME] NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogOwner') AND name = N'IX_Owner') CREATE UNIQUE CLUSTERED INDEX IX_Owner ON dbo.MSSQLogOwner ([TenantId], [SiteId], [WebId], [SourceId]) WITH (IGNORE_DUP_KEY = ON)
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogOwner') AND name = N'IX_Owner_id') CREATE UNIQUE NONCLUSTERED INDEX IX_Owner_id ON dbo.MSSQLogOwner ([OwnerId]) 
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogOwner') AND name = N'IX_LastReference') CREATE NONCLUSTERED INDEX IX_LastReference ON dbo.MSSQLogOwner([LastReference])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQuerySuggestionSettings') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQuerySuggestionSettings (
    [TenantId] [UNIQUEIDENTIFIER] NOT NULL,
    [SiteId] [UNIQUEIDENTIFIER] NOT NULL,
    [WebId] [UNIQUEIDENTIFIER] NOT NULL,
    [Enabled] [BIT] NOT NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQuerySuggestionSettings') AND name = N'IX_MSSQuerySuggestionSettings') CREATE UNIQUE CLUSTERED INDEX IX_MSSQuerySuggestionSettings ON dbo.MSSQuerySuggestionSettings([TenantId], [SiteId], [WebId])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogQuerySuggestion') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogQuerySuggestion (
    [queryString] [nvarchar] (1024) NOT NULL,
    [title] [nvarchar](1500) NULL,
    [url] [nvarchar] (1024) NULL,
    [tenantId] [uniqueidentifier] NULL,
    [siteGuid] [uniqueidentifier] NULL,
    [webGuid] [uniqueidentifier] NULL,
    [sourceId] [uniqueidentifier] NULL,
    [userName] [nvarchar] (256) NOT NULL,
    [clickTime] [datetime] NOT NULL,
    [lcid] [int] NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogQuerySuggestion') AND name = N'IX_MSSQLogQuerySuggestion_ClickTime') CREATE CLUSTERED INDEX IX_MSSQLogQuerySuggestion_ClickTime ON dbo.MSSQLogQuerySuggestion([clickTime]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogQuerySuggestion') AND name = N'IX_MSSQLogQuerySuggestion_UserQuery') CREATE NONCLUSTERED INDEX IX_MSSQLogQuerySuggestion_UserQuery ON dbo.MSSQLogQuerySuggestion([tenantId], [siteGuid], [webGuid], [sourceId], [userName]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogNextPageImpressionId') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogNextPageImpressionId (
    [nextId] [bigint] NOT NULL DEFAULT 0,
    [nextDocId] [int] NOT NULL DEFAULT 0
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogNextPageImpressionId') AND name = N'IX_MSSQLogNextPageImpressionId_nextId') CREATE CLUSTERED INDEX IX_MSSQLogNextPageImpressionId_nextId ON dbo.MSSQLogNextPageImpressionId([nextId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogClientType') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogClientType (
    [id] [int] NOT NULL,
    [name] [nvarchar] (100) NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogClientType') AND name = N'IX_MSSQLogClientType_id') CREATE UNIQUE CLUSTERED INDEX IX_MSSQLogClientType_id ON dbo.MSSQLogClientType([id]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQLogClientType') AND name = N'IX_MSSQLogClientType_name') CREATE UNIQUE NONCLUSTERED INDEX IX_MSSQLogClientType_name ON dbo.MSSQLogClientType ([name])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQLogTenantData') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQLogTenantData (
    [tenantId] [UNIQUEIDENTIFIER] NOT NULL,
    [popularQueries] [varbinary] (max) NOT NULL,
    [lastModified]  [datetime] NOT NULL CONSTRAINT [DF_MSSQLogTenantData_lastModified] default (GETUTCDATE())
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQLogTenantData') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQLogTenantData DROP CONSTRAINT PK_MSSQLogTenantData END ALTER TABLE dbo.MSSQLogTenantData WITH NOCHECK ADD CONSTRAINT PK_MSSQLogTenantData PRIMARY KEY CLUSTERED ([tenantId]) ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSResultItemTypes') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) DROP TABLE dbo.MSSResultItemTypes
GO
	IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSResultItemTypes') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSResultItemTypes (
		[ID] [int] IDENTITY(0,1),
		[InternalID] [uniqueidentifier] NOT NULL,
		[Name] [nvarchar] ( 255 ) NOT NULL, 
		[OwnerID] [uniqueidentifier] NOT NULL,
		[Rules] [xml] NOT NULL,
		[RulePriority] [int] NOT NULL,
		[DisplayProperties] [nvarchar] (max) NULL,
        [DisplayTemplateUrl] [nvarchar] (max) NOT NULL,
		[BuiltIn] [bit] NOT NULL,
		[SourceID] [uniqueidentifier] NULL,
		[LastModifiedDate] [datetime] NOT NULL,
        [OptimizeForFrequentUse] [bit] NOT NULL
		)
	GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSResultItemTypes') AND name = N'IX_MSSResultItemTypes') CREATE UNIQUE CLUSTERED INDEX IX_MSSResultItemTypes ON dbo.MSSResultItemTypes ([ID]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSResultItemTypes') AND name = N'IX_MSSResultItemTypesInternalId') CREATE UNIQUE NONCLUSTERED INDEX IX_MSSResultItemTypesInternalId ON dbo.MSSResultItemTypes ([InternalID]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSResultItemTypes') AND name = N'IX_MSSResultItemTypes_OwnerID') CREATE NONCLUSTERED INDEX IX_MSSResultItemTypes_OwnerID ON dbo.MSSResultItemTypes ([OwnerID])  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSchemaHighLevelProps') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSchemaHighLevelProps (
    [pid] [int] NOT NULL ,
    [LastCatChange] [datetime] NOT NULL default CURRENT_TIMESTAMP,
    [LastCPDelete] [datetime] NOT NULL default CURRENT_TIMESTAMP,
    [LastCPAddsBenignModified] [datetime] NOT NULL default CURRENT_TIMESTAMP,
    [LastManagedProp] [datetime] NOT NULL  default CURRENT_TIMESTAMP,
    [LastGlobalProps] [datetime] NOT NULL default CURRENT_TIMESTAMP,
    [LastManagedPropDeleted] [datetime] NOT NULL default CURRENT_TIMESTAMP,	
    [LastForceIndexConfigUpdate] [datetime] NOT NULL default CURRENT_TIMESTAMP,
    [ForceChangeSchemaVersion] [int] NOT NULL CONSTRAINT [DF_MSSSchemaHighLevelProps_ForceChangeSchemaVersion]  default 0
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSchemaHighLevelProps') AND name = N'IX_MSSSchemaHighLevelProps') CREATE CLUSTERED INDEX IX_MSSSchemaHighLevelProps ON dbo.MSSSchemaHighLevelProps([pid])
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSchemaParameters') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSchemaParameters (
    [ParamName] nvarchar (40) NULL ,
    [IsString] bit,
    [strValue] nvarchar(256)  NULL ,
    [fltValue] float NULL 
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSchemaParameters') AND name = N'IX_MSSSchemaParameters') CREATE CLUSTERED INDEX IX_MSSSchemaParameters ON dbo.MSSSchemaParameters([ParamName]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSRankingModels') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSRankingModels (
    [TenantId] [uniqueidentifier] NOT NULL CONSTRAINT [DF_MSSRankingModels_TenantId] DEFAULT ('00000000-0000-0000-0000-000000000000'),
    [ModelId] [uniqueidentifier] NOT NULL,
    [IsDefault] [bit] NOT NULL DEFAULT (0),
    [IsBuiltIn] [bit] NOT NULL DEFAULT (0),
    [ModelXml] [nvarchar] (MAX) NOT NULL,
    [LastModified] [datetime] NOT NULL default CURRENT_TIMESTAMP,
    [IsInternal] [bit] NOT NULL DEFAULT (0)
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSRankingModels') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSRankingModels DROP CONSTRAINT PK_MSSRankingModels END ALTER TABLE dbo.MSSRankingModels WITH NOCHECK ADD CONSTRAINT PK_MSSRankingModels PRIMARY KEY  CLUSTERED 
    (
        [TenantId],
        [ModelId]
    )  ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSSiteCollection_SchemaId') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSSiteCollection DROP CONSTRAINT FK_MSSSiteCollection_SchemaId
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSCrawledPropertyAccess_CrawledPropertyId') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSCrawledPropertyAccess DROP CONSTRAINT FK_MSSCrawledPropertyAccess_CrawledPropertyId
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSCrawledPropertyAccess_SchemaId') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSCrawledPropertyAccess DROP CONSTRAINT FK_MSSCrawledPropertyAccess_SchemaId
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSManagedPropertyAccess_PID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSManagedPropertyAccess DROP CONSTRAINT FK_MSSManagedPropertyAccess_PID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSManagedPropertyAccess_SchemaId') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSManagedPropertyAccess DROP CONSTRAINT FK_MSSManagedPropertyAccess_SchemaId
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSTenant_SchemaId') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSTenant DROP CONSTRAINT FK_MSSTenant_SchemaId
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSManagedProperties_SchemaId') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSManagedProperties DROP CONSTRAINT FK_MSSManagedProperties_SchemaId
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSCrawledProperties_SchemaId') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSCrawledProperties DROP CONSTRAINT FK_MSSCrawledProperties_SchemaId
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSSchemaPropertyMappings_SchemaId') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSSchemaPropertyMappings DROP CONSTRAINT FK_MSSSchemaPropertyMappings_SchemaId
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSSchemaPropertyMappingsPending_SchemaId') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSSchemaPropertyMappingsPending DROP CONSTRAINT FK_MSSSchemaPropertyMappingsPending_SchemaId
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSManagedPropAliases_SchemaId') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSManagedPropAliases DROP CONSTRAINT FK_MSSManagedPropAliases_SchemaId
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSManagedPropOverrides_SchemaId') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSManagedPropOverrides DROP CONSTRAINT FK_MSSManagedPropOverrides_SchemaId
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSchemaOwner') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSchemaOwner (
    [SchemaId] [int] NOT NULL,
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSSchemaOwner') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSSchemaOwner DROP CONSTRAINT PK_MSSSchemaOwner END ALTER TABLE dbo.MSSSchemaOwner WITH NOCHECK ADD CONSTRAINT PK_MSSSchemaOwner PRIMARY KEY CLUSTERED 
    (
        [SchemaId]
    )  ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSSiteCollection_TenantId') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSSiteCollection DROP CONSTRAINT FK_MSSSiteCollection_TenantId
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTenant') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTenant (
    [TenantId] [uniqueidentifier] NOT NULL,
    [SchemaId] [int] NOT NULL,
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSTenant') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSTenant DROP CONSTRAINT PK_MSSTenant END ALTER TABLE dbo.MSSTenant WITH NOCHECK ADD CONSTRAINT PK_MSSTenant PRIMARY KEY CLUSTERED 
    (
        [TenantId]
    )  ON [PRIMARY] 
GO
ALTER TABLE [dbo].[MSSTenant] ADD 
    CONSTRAINT [FK_MSSTenant_SchemaId] FOREIGN KEY 
    (
        [SchemaId]
    ) REFERENCES [dbo].[MSSSchemaOwner] (
        [SchemaId]
    )
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTenant') AND name = N'IX_MSSTenant_SchemaId') CREATE NONCLUSTERED INDEX IX_MSSTenant_SchemaId ON dbo.MSSTenant([SchemaId] ASC) 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSiteCollection') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSiteCollection (
    [SiteCollectionId] [uniqueidentifier] NOT NULL,
    [SchemaId] [int] NOT NULL,
    [TenantId] [uniqueidentifier] NOT NULL,
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSSiteCollection') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSSiteCollection DROP CONSTRAINT PK_MSSSiteCollection END ALTER TABLE dbo.MSSSiteCollection WITH NOCHECK ADD CONSTRAINT PK_MSSSiteCollection PRIMARY KEY CLUSTERED 
    (
        [SiteCollectionId]
    )  ON [PRIMARY] 
GO
ALTER TABLE [dbo].[MSSSiteCollection] ADD 
    CONSTRAINT [FK_MSSSiteCollection_TenantId] FOREIGN KEY 
    (
        [TenantId]
    ) REFERENCES [dbo].[MSSTenant] (
        [TenantId]
    ),
    CONSTRAINT [FK_MSSSiteCollection_SchemaId] FOREIGN KEY 
    (
        [SchemaId]
    ) REFERENCES [dbo].[MSSSchemaOwner] (
        [SchemaId]
    )
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSiteCollection') AND name = N'IX_MSSSiteCollection_SchemaId') CREATE NONCLUSTERED INDEX IX_MSSSiteCollection_SchemaId ON dbo.MSSSiteCollection([SchemaId] ASC) 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSCrawledProperties_Propset') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSCrawledProperties DROP CONSTRAINT FK_MSSCrawledProperties_Propset
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawledPropCategory') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawledPropCategory (
    [Propset] [uniqueidentifier] NOT NULL ,
    [CategoryNameHash] AS (binary_checksum([CategoryName])) ,	
    [CategoryName] [nvarchar] (64) NOT NULL ,
    [SubCategoryName] [nvarchar] (64) NOT NULL ,
    [DiscoverNewProperties] [bit] NOT NULL DEFAULT (1),
    [MapToContents] [bit] NOT NULL  DEFAULT (0),
    [FullTextQueriable] [bit] NOT NULL  DEFAULT (0),
    [Retrievable] [bit] NOT NULL  DEFAULT (0),
    [Queryable] [bit] NOT NULL CONSTRAINT [DF_MSSCrawledPropCategory_Queryable] DEFAULT (0),
    [MultipleValues] [bit] NOT NULL CONSTRAINT [DF_MSSCrawledPropCategory_MultipleValues] DEFAULT(0),
    [URINamespaceHash] AS (binary_checksum([URINamespace])) ,	
    [URINamespace] [nvarchar] (440) NULL ,
    [LastModified] [datetime] NOT NULL default '2000-01-01 01:01:01.000',
    [Scoped] [bit] NOT NULL CONSTRAINT DF_MSSCrawledPropCategory_Scoped  DEFAULT (0),
    [MatchExistingManagedProperty] [bit] NOT NULL CONSTRAINT DF_MSSCrawledPropCategory_MatchExistingManagedProperty DEFAULT(0),
    [MatchIgnorePrefix] [nvarchar] (64) NULL,
    [MatchIgnoreSuffix] [nvarchar] (64) NULL,
    [MaxIndexedStringLength] [int] NOT NULL CONSTRAINT DF_MSSCrawledPropCategory_MaxIndexedStringLength DEFAULT (64), 
    [MaxNonIndexedStringLength] [int] NOT NULL CONSTRAINT DF_MSSCrawledPropCategory_MaxNonIndexedStringLength DEFAULT (32768)
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSCrawledPropCategory') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSCrawledPropCategory DROP CONSTRAINT PK_MSSCrawledPropCategory END ALTER TABLE dbo.MSSCrawledPropCategory WITH NOCHECK ADD CONSTRAINT PK_MSSCrawledPropCategory PRIMARY KEY  CLUSTERED 
    (
        [Propset]
    )  ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSSchemaPropertyMappings_CrawledPropertyID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSSchemaPropertyMappings DROP CONSTRAINT FK_MSSSchemaPropertyMappings_CrawledPropertyID
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawledProperties') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawledProperties (
    [CrawledPropertyId] [int] IDENTITY (1, 1) NOT NULL ,
    [Propset] [uniqueidentifier] NOT NULL ,
    [PropertyName] [nvarchar] (440) NOT NULL ,
    [PropertyNameIsEnum] [bit] NOT NULL ,
    [IsMappedToContent] [bit] NOT NULL ,
    [SchemaId] [int] NOT NULL CONSTRAINT DF_MSSCrawledProperties_SchemaId default 0,
    [URIHash] AS (binary_checksum([URI])),	
    [URI] [nvarchar] (2048) NULL,
    [LastModified] [datetime] default '2000-01-01 01:01:01.000'
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSCrawledProperties') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSCrawledProperties DROP CONSTRAINT PK_MSSCrawledProperties END ALTER TABLE dbo.MSSCrawledProperties WITH NOCHECK ADD CONSTRAINT PK_MSSCrawledProperties PRIMARY KEY  CLUSTERED 
    (
        [Propset],
        [PropertyName],
        [SchemaId]
    )  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawledProperties') AND name = N'IX_MSSCrawledProperties_CID') CREATE UNIQUE INDEX IX_MSSCrawledProperties_CID ON dbo.MSSCrawledProperties([CrawledPropertyId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawledProperties') AND name = N'IX_MSSCrawledProperties_PropName') CREATE  INDEX IX_MSSCrawledProperties_PropName ON dbo.MSSCrawledProperties([PropertyName]) ON [PRIMARY]
GO
ALTER TABLE [dbo].[MSSCrawledProperties]     ADD 
    CONSTRAINT [FK_MSSCrawledProperties_Propset] FOREIGN KEY 
    (
        [Propset]
    ) REFERENCES [dbo].[MSSCrawledPropCategory] (
        [Propset]
    ),
    CONSTRAINT [FK_MSSCrawledProperties_SchemaId] FOREIGN KEY
    (
        [SchemaId]
    ) REFERENCES [dbo].[MSSSchemaOwner] (
        [SchemaId]
    )
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSSchemaPropertyMappings_PID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSSchemaPropertyMappings DROP CONSTRAINT FK_MSSSchemaPropertyMappings_PID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSManagedPropAliases_PID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSManagedPropAliases DROP CONSTRAINT FK_MSSManagedPropAliases_PID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSManagedPropOverrides_PID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSManagedPropOverrides DROP CONSTRAINT FK_MSSManagedPropOverrides_PID
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSManagedProperties') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSManagedProperties (
    [PID] [int] NOT NULL ,
    [FriendlyName] [nvarchar] (64) NOT NULL,
    [PropertyDescription]  [nvarchar] (2048) NULL,
    [ManagedType] [int],
    [SchemaId] [int] NOT NULL CONSTRAINT DF_MSSManagedProperties_SchemaId default 0,
    [FullTextQueriable] bit NOT NULL,
    [Retrievable] bit NOT NULL,
    [Queryable] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_Queryable default 0,
    [Scoped] bit NOT NULL default 0,
    [RespectPriority] bit NOT NULL default 0,
    [RemoveDuplicates] bit NOT NULL default 1,
    [NoDelete] bit NOT NULL default 0,
    [NoMap] bit NOT NULL default 0,
    [IsReadOnly] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_IsReadOnly default 0,
    [Hidden] bit NOT NULL default 0,
    [Refinable] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_Refinable default 0,
    [RefinerType] int NOT NULL CONSTRAINT DF_MSSManagedProperties_RefinerType default 0,
    [Sortable] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_Sortable default 0,
    [UpdateGroup] [nvarchar] (32) NULL,
    [ExtraProperties] [nvarchar] (2048) NULL,
    [Context] smallInt NOT NULL CONSTRAINT DF_MSSManagedProperties_Context default 0,
    [HasMultipleValues] bit NOT NULL default 0,	
    [NoWordBreaker] bit NOT NULL default 0,
    [NameNormalized] bit NOT NULL default 0,
    [IncludeInAlertSignature] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_IncludeInAlertSignature default 0, 
    [Mapped] bit NOT NULL default 0,
    [LastModified] datetime NOT NULL default '2000-01-01 01:01:01.000',
    [MaxIndexedStringLength] [int] NOT NULL CONSTRAINT DF_MSSManagedProperties_MaxIndexedStringLength DEFAULT (64), 
    [MaxRetrievalLength] [int] NOT NULL CONSTRAINT DF_MSSManagedProperties_MaxRetrievalLength DEFAULT (4000),
    [DecimalPlaces] [tinyInt] NOT NULL CONSTRAINT DF_MSSManagedProperties_DecimalPlaces default 0,
    [OverrideHasMultipleValues] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_OverrideHasMultipleValues default 0,  
    [Pronunciation] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_Pronunciation default 0,  
    [NicknameExpansion] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_NicknameExpansion default 0,
    [TokenNormalization] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_TokenNormalization default 1,
    [MaxNumberOfValues] int NOT NULL CONSTRAINT DF_MSSManagedProperties_MaxNumberOfValues default 0,
    [FullTextIndex] [nvarchar] (64) NULL,
    [ResultFallback] int NOT NULL CONSTRAINT DF_MSSManagedProperties_ResultFallback default 0,
    [URLNormalization] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_URLNormalization default 0,
    [RefinerAnchoring] int NOT NULL CONSTRAINT DF_MSSManagedProperties_RefinerAnchoring default 0,
    [RefinerCutoffMaxBuckets] int NOT NULL CONSTRAINT DF_MSSManagedProperties_RefinerCutoffMaxBuckets default 1000,
    [RefinerDivisor] int NOT NULL CONSTRAINT DF_MSSManagedProperties_RefinerDivisor default 1,
    [RefinerIntervals] int NOT NULL CONSTRAINT DF_MSSManagedProperties_RefinerIntervals default 4,
    [RefinerResolution] int NOT NULL CONSTRAINT DF_MSSManagedProperties_RefinerResolution default 1,
    [EntityExtractorBitMap] int NOT NULL CONSTRAINT DF_MSSManagedProperties_EntityExtractorBitMap default 0,
    [SortableType] int NOT NULL CONSTRAINT DF_MSSManagedProperties_SortableType default 0,
    [IndexOptions] int NOT NULL CONSTRAINT DF_MSSManagedProperties_IndexOptions default 0,
    [SafeForAnonymous] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_SafeForAnonymous default 0,
    [IsOOB] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_IsOOB default 0,
    [LanguageNeutralWordBreaker] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_LanguageNeutralWordBreaker default 0,
    [ExpandSegments] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_ExpandSegments default 0
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSManagedProperties') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSManagedProperties DROP CONSTRAINT PK_MSSManagedProperties END ALTER TABLE dbo.MSSManagedProperties WITH NOCHECK ADD CONSTRAINT PK_MSSManagedProperties PRIMARY KEY CLUSTERED 
    (
        [FriendlyName],
        [SchemaId]
    )  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSManagedProperties') AND name = N'IX_MSSManagedProperties') CREATE UNIQUE INDEX IX_MSSManagedProperties ON dbo.MSSManagedProperties([PID]) ON [PRIMARY]
GO
ALTER TABLE [dbo].[MSSManagedProperties]     ADD 
    CONSTRAINT [FK_MSSManagedProperties_SchemaId] FOREIGN KEY
    (
        [SchemaId]
    ) REFERENCES [dbo].[MSSSchemaOwner] (
        [SchemaId]
    )
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSSchemaPropertyMappings_PID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSSchemaPropertyMappings DROP CONSTRAINT FK_MSSSchemaPropertyMappings_PID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSSchemaPropertyMappings_CrawledPropertyID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSSchemaPropertyMappings DROP CONSTRAINT FK_MSSSchemaPropertyMappings_CrawledPropertyID
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSchemaPropertyMappings') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSchemaPropertyMappings (
    [PID] [int] NOT NULL,
    [MappingOrder] [int] NOT NULL,
    [CrawledPropertyId] [int] NOT NULL,
    [SchemaId] [int] NOT NULL CONSTRAINT DF_MSSSchemaPropertyMappings_SchemaId default 0,
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSSchemaPropertyMappings') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSSchemaPropertyMappings DROP CONSTRAINT PK_MSSSchemaPropertyMappings END ALTER TABLE dbo.MSSSchemaPropertyMappings WITH NOCHECK ADD CONSTRAINT PK_MSSSchemaPropertyMappings PRIMARY KEY  CLUSTERED 
    (
        [PID],
        [MappingOrder],
        [SchemaId]
    )  ON [PRIMARY] 
GO
ALTER TABLE [dbo].[MSSSchemaPropertyMappings] ADD 
    CONSTRAINT [FK_MSSSchemaPropertyMappings_PID] FOREIGN KEY 
    (
        [PID]
    ) REFERENCES [dbo].[MSSManagedProperties] (
        [PID]
    ),
    CONSTRAINT [FK_MSSSchemaPropertyMappings_CrawledPropertyID] FOREIGN KEY 
    (
        [CrawledPropertyId]
    ) REFERENCES [dbo].[MSSCrawledProperties] (
        [CrawledPropertyId]
    ),
    CONSTRAINT [FK_MSSSchemaPropertyMappings_SchemaId] FOREIGN KEY
    (
        [SchemaId]
    ) REFERENCES [dbo].[MSSSchemaOwner] (
        [SchemaId]
    )
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSchemaPropertyMappings') AND name = N'IX_MSSSchemaPropertyMappings') CREATE UNIQUE INDEX IX_MSSSchemaPropertyMappings ON dbo.MSSSchemaPropertyMappings([CrawledPropertyId],[PID],[SchemaId]) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSSchemaPropertyMappingsPending_PID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSSchemaPropertyMappingsPending DROP CONSTRAINT FK_MSSSchemaPropertyMappingsPending_PID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSSchemaPropertyMappingsPending_CrawledPropertyID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSSchemaPropertyMappingsPending DROP CONSTRAINT FK_MSSSchemaPropertyMappingsPending_CrawledPropertyID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSSchemaPropertyMappingsPending_SchemaId') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSSchemaPropertyMappingsPending DROP CONSTRAINT FK_MSSSchemaPropertyMappingsPending_SchemaId
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSchemaPropertyMappingsPending') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSchemaPropertyMappingsPending (
    [PID] [int] NOT NULL,
    [MappingOrder] [int] NOT NULL,
    [CrawledPropertyId] [int] NOT NULL,
    [SchemaId] [int] NOT NULL CONSTRAINT DF_MSSSchemaPropertyMappingsPending_SchemaId default 0,
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSchemaPropertyMappingsPending') AND name = N'IX_MSSSchemaPropertyMappingsPending') CREATE UNIQUE INDEX IX_MSSSchemaPropertyMappingsPending ON dbo.MSSSchemaPropertyMappingsPending([CrawledPropertyId],[PID],[SchemaId]) ON [PRIMARY]
GO
ALTER TABLE [dbo].[MSSSchemaPropertyMappingsPending] ADD 
    CONSTRAINT [FK_MSSSchemaPropertyMappingsPending_PID] FOREIGN KEY 
    (
        [PID]
    ) REFERENCES [dbo].[MSSManagedProperties] (
        [PID]
    ),
    CONSTRAINT [FK_MSSSchemaPropertyMappingsPending_CrawledPropertyID] FOREIGN KEY 
    (
        [CrawledPropertyId]
    ) REFERENCES [dbo].[MSSCrawledProperties] (
        [CrawledPropertyId]
    ),
    CONSTRAINT [FK_MSSSchemaPropertyMappingsPending_SchemaId] FOREIGN KEY
    (
        [SchemaId]
    ) REFERENCES [dbo].[MSSSchemaOwner] (
        [SchemaId]
    )
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSManagedPropAliases') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSManagedPropAliases (
    [PID] [int] NOT NULL,
    [AliasHash] AS (binary_checksum([Alias])),
    [Alias] [nvarchar] (2048) NOT NULL,
    [SchemaId] [int] NOT NULL CONSTRAINT DF_MSSManagedPropAliases_SchemaId default 0,
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSManagedPropAliases') AND name = N'IX_MSSManagedPropAliases') CREATE CLUSTERED INDEX IX_MSSManagedPropAliases ON dbo.MSSManagedPropAliases([PID], [SchemaId]) ON [PRIMARY]
GO
ALTER TABLE [dbo].[MSSManagedPropAliases] ADD 
    CONSTRAINT [FK_MSSManagedPropAliases_PID] FOREIGN KEY 
    (
        [PID]
    ) REFERENCES [dbo].[MSSManagedProperties] (
        [PID]
    ),
    CONSTRAINT [FK_MSSManagedPropAliases_SchemaId] FOREIGN KEY
    (
        [SchemaId]
    ) REFERENCES [dbo].[MSSSchemaOwner] (
        [SchemaId]
    )
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSManagedPropOverrides') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSManagedPropOverrides ( 
    [PID] [int] NOT NULL,
    [SchemaId] [int] NOT NULL,
    [Name] [nvarchar] (64) NULL,
    [MappingsOverridden] [bit],
    [AliasesOverridden] [bit],
    [ExtraProperties] [nvarchar] (2048) NULL,
    [Normalization] [bit],
    [EntityExtractorBitMapMask] [int] CONSTRAINT [DF_MSSManagedPropOverrides_EntityExtractorBitMapMask] DEFAULT 0,
    [EntityExtractorBitMap] [int] CONSTRAINT [DF_MSSManagedPropOverrides_EntityExtractorBitMap] DEFAULT 0
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSManagedPropOverrides') AND name = N'IX_MSSManagedPropOverrides') CREATE CLUSTERED INDEX IX_MSSManagedPropOverrides ON dbo.MSSManagedPropOverrides([PID], [SchemaId]) ON [PRIMARY]
GO
ALTER TABLE [dbo].[MSSManagedPropOverrides] ADD 
    CONSTRAINT [FK_MSSManagedPropOverrides_PID] FOREIGN KEY 
    (
        [PID]
    ) REFERENCES [dbo].[MSSManagedProperties] (
        [PID]
    ),
    CONSTRAINT [FK_MSSManagedPropOverrides_SchemaId] FOREIGN KEY
    (
        [SchemaId]
    ) REFERENCES [dbo].[MSSSchemaOwner] (
        [SchemaId]
    )
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSManagedPropertyAccess') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSManagedPropertyAccess ( 
    [PID] [int] NOT NULL,
    [SchemaId] [int] NOT NULL,
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[MSSManagedPropertyAccess] ADD 
    CONSTRAINT [FK_MSSManagedPropertyAccess_PID] FOREIGN KEY 
    (
        [PID]
    ) REFERENCES [dbo].[MSSManagedProperties] (
        [PID]
    ),
    CONSTRAINT [FK_MSSManagedPropertyAccess_SchemaId] FOREIGN KEY
    (
        [SchemaId]
    ) REFERENCES [dbo].[MSSSchemaOwner] (
        [SchemaId]
    )
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSManagedPropertyAccess') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSManagedPropertyAccess DROP CONSTRAINT PK_MSSManagedPropertyAccess END ALTER TABLE dbo.MSSManagedPropertyAccess WITH NOCHECK ADD CONSTRAINT PK_MSSManagedPropertyAccess PRIMARY KEY  CLUSTERED 
    (
        [PID],
        [SchemaId]
    )  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSManagedPropertyAccess') AND name = N'IX_MSSManagedPropertyAccess_SchemaId') CREATE NONCLUSTERED INDEX IX_MSSManagedPropertyAccess_SchemaId ON dbo.MSSManagedPropertyAccess([SchemaId] ASC)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCrawledPropertyAccess') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCrawledPropertyAccess ( 
    [CrawledPropertyId] [int] NOT NULL,
    [SchemaId] [int] NOT NULL,
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[MSSCrawledPropertyAccess] ADD 
    CONSTRAINT [FK_MSSCrawledPropertyAccess_CrawledPropertyId] FOREIGN KEY 
    (
        [CrawledPropertyId]
    ) REFERENCES [dbo].[MSSCrawledProperties] (
        [CrawledPropertyId]
    ),
    CONSTRAINT [FK_MSSCrawledPropertyAccess_SchemaId] FOREIGN KEY
    (
        [SchemaId]
    ) REFERENCES [dbo].[MSSSchemaOwner] (
        [SchemaId]
    )
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSCrawledPropertyAccess') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSCrawledPropertyAccess DROP CONSTRAINT PK_MSSCrawledPropertyAccess END ALTER TABLE dbo.MSSCrawledPropertyAccess WITH NOCHECK ADD CONSTRAINT PK_MSSCrawledPropertyAccess PRIMARY KEY  CLUSTERED 
    (
        [CrawledPropertyId],
        [SchemaId]
    )  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCrawledPropertyAccess') AND name = N'IX_MSSCrawledPropertyAccess_SchemaId') CREATE NONCLUSTERED INDEX IX_MSSCrawledPropertyAccess_SchemaId ON dbo.MSSCrawledPropertyAccess([SchemaId] ASC)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSUserPreference') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSUserPreference (
    [UserID] [varbinary](512) NOT NULL,
    [Preference] [nvarchar](max) NOT NULL,
    [Version] [int] NOT NULL,
    [LastTouch] [datetime] NOT NULL,
    [ClearClickHistory] [DATETIME] NULL,
    [UserName] [NVARCHAR] (420) NULL,
    [EnableQuerySuggestions] BIT NOT NULL DEFAULT(1),
    [EnablePersonalSuggestions] BIT NOT NULL DEFAULT (1),
    [TenantId] [UNIQUEIDENTIFIER] NULL
) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSUserPreference') AND name = N'IX_MSSUserPreference') CREATE CLUSTERED INDEX IX_MSSUserPreference ON dbo.MSSUserPreference  ([TenantId], [UserID]) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSUserPreference') AND name = N'IX_UserName') CREATE NONCLUSTERED INDEX IX_UserName ON dbo.MSSUserPreference([TenantId], [UserName]) 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_Scopes_ConsumerID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSScopes DROP CONSTRAINT FK_Scopes_ConsumerID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_ScopeRules_ScopeID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSScopeRules DROP CONSTRAINT FK_ScopeRules_ScopeID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_ScopeDisplayGroups_ConsumerID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSScopeDisplayGroups DROP CONSTRAINT FK_ScopeDisplayGroups_ConsumerID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_ScopeDisplayGroupMemberships_ScopeID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSScopeDisplayGroupMemberships DROP CONSTRAINT FK_ScopeDisplayGroupMemberships_ScopeID
IF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSScopeDisplayGroupMemberships') AND name = N'IX_ScopeDisplayGroupMemberships_DisplayGroupID') DROP INDEX [IX_ScopeDisplayGroupMemberships_DisplayGroupID] ON [dbo].[MSSScopeDisplayGroupMemberships]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSScopesSystem') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSScopesSystem (
    LastChangeID            int NOT NULL,
    LastCompilationID       int NOT NULL,           
    LastCompilationTime     datetime NOT NULL,      
    CompilationScheduleType smallint NOT NULL,      
    NextCompilationTime     datetime NOT NULL,
    CustomCompilationSchedule nvarchar( 60 ) NOT NULL,
    AverageCompilationDuration int NOT NULL,        
    CompilationState        smallint NOT NULL,      
    CompilationChangeID     int NOT NULL,           
    CompilationStartTime    datetime NOT NULL,      
    CompilationPercentComplete smallint NOT NULL,
    StartCompilation        bit NOT NULL,           
    StopCompilation         bit NOT NULL,           
    QueryServers            int NOT NULL,           
    QueryServersDone        int NOT NULL,           
    LastConsumerChangeID    int NOT NULL,
    CompilationPhase        int                     
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSScopesSystem') AND name = N'IX_MSSScopesSystem') CREATE CLUSTERED INDEX IX_MSSScopesSystem ON dbo.MSSScopesSystem([CompilationChangeID])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSRegisteredConsumers') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSRegisteredConsumers (
    ConsumerName            nvarchar( 60 ) NOT NULL, 
    ConsumerID              int NOT NULL IDENTITY( 0, 1 ),
    LastUpdate              bigint NOT NULL
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSRegisteredConsumers') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSRegisteredConsumers DROP CONSTRAINT PK_MSSRegisteredConsumers END ALTER TABLE dbo.MSSRegisteredConsumers WITH NOCHECK ADD CONSTRAINT PK_MSSRegisteredConsumers PRIMARY KEY CLUSTERED ( ConsumerID ) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UQ_MSSRegisteredConsumers_ConsumerName') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSRegisteredConsumers DROP CONSTRAINT UQ_MSSRegisteredConsumers_ConsumerName END ALTER TABLE dbo.MSSRegisteredConsumers WITH NOCHECK ADD CONSTRAINT UQ_MSSRegisteredConsumers_ConsumerName UNIQUE NONCLUSTERED (ConsumerName)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSScopes') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSScopes (
    ScopeID                 int NOT NULL IDENTITY( 0, 1 ),            
    Name                    nvarchar( 60 ) NOT NULL,
    Description             nvarchar( 300 ) NOT NULL,
    ConsumerID              int NOT NULL,
    DisplayInAdminUI        bit NOT NULL,           
    AlternateResultsPageUrl nvarchar( 2048 ) NULL,
    CompilationType         smallint NOT NULL,      
    CompilationState        smallint NOT NULL,      
    LastCompilationTime     datetime NULL,
    LastModifiedTime        datetime NOT NULL,
    LastModifiedBy          nvarchar( 60 ) NOT NULL,
    LastChangeID            int NOT NULL,
    Filter nvarchar( MAX ) NULL, 
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSScopes') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSScopes DROP CONSTRAINT PK_MSSScopes END ALTER TABLE dbo.MSSScopes WITH NOCHECK ADD CONSTRAINT PK_MSSScopes PRIMARY KEY CLUSTERED ( ScopeID ) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UQ_MSSScopes_Name_ConsumerID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSScopes DROP CONSTRAINT UQ_MSSScopes_Name_ConsumerID END ALTER TABLE dbo.MSSScopes WITH NOCHECK ADD CONSTRAINT UQ_MSSScopes_Name_ConsumerID UNIQUE NONCLUSTERED (Name, ConsumerID)
GO
ALTER TABLE dbo.MSSScopes ADD CONSTRAINT FK_Scopes_ConsumerID 
                          FOREIGN KEY ( ConsumerID )
                          REFERENCES dbo.MSSRegisteredConsumers( ConsumerID ) ON DELETE CASCADE
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSDeletedScopes') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSDeletedScopes (
    ScopeID                 int NOT NULL,
    ChangeID                int NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSDeletedScopes') AND name = N'IX_MSSDeletedScopes') CREATE CLUSTERED INDEX IX_MSSDeletedScopes ON dbo.MSSDeletedScopes([ScopeID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSScopeRules') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSScopeRules (
    RuleID                  int NOT NULL IDENTITY( 0, 1 ),
    ScopeID                 int NOT NULL,
    FilterBehavior          smallint NOT NULL,      
    RuleType                smallint NOT NULL,      
    UrlRuleType             smallint NOT NULL,      
    PropertyID              int NULL, 
    UserValueString         nvarchar( 2048 ) NULL
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSScopeRules') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSScopeRules DROP CONSTRAINT PK_MSSScopeRules END ALTER TABLE dbo.MSSScopeRules WITH NOCHECK ADD CONSTRAINT PK_MSSScopeRules PRIMARY KEY NONCLUSTERED ( RuleID ) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSScopeRules') AND name = N'IX_MSSScopeRules') CREATE CLUSTERED INDEX IX_MSSScopeRules ON dbo.MSSScopeRules([RuleID])
GO
ALTER TABLE dbo.MSSScopeRules ADD CONSTRAINT FK_ScopeRules_ScopeID
                              FOREIGN KEY ( ScopeID )
                              REFERENCES dbo.MSSScopes( ScopeID ) ON DELETE CASCADE
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSScopeDisplayGroups') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSScopeDisplayGroups (
    DisplayGroupID          int NOT NULL IDENTITY( 0, 1 ),            
    Name                    nvarchar( 60 ) NOT NULL,
    Description             nvarchar( 300 ) NOT NULL,
    ConsumerID              int NOT NULL,   
    DisplayInAdminUI        bit NOT NULL,            
    Undeletable             bit NOT NULL,            
    DefaultScopeID          int NOT NULL,
    LastModifiedTime        datetime NOT NULL,
    LastModifiedBy          nvarchar( 60 ) NOT NULL,
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSScopeDisplayGroups') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSScopeDisplayGroups DROP CONSTRAINT PK_MSSScopeDisplayGroups END ALTER TABLE dbo.MSSScopeDisplayGroups WITH NOCHECK ADD CONSTRAINT PK_MSSScopeDisplayGroups PRIMARY KEY CLUSTERED ( DisplayGroupID ) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UQ_MSSScopeDisplayGroups_Name_ConsumerID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSScopeDisplayGroups DROP CONSTRAINT UQ_MSSScopeDisplayGroups_Name_ConsumerID END ALTER TABLE dbo.MSSScopeDisplayGroups WITH NOCHECK ADD CONSTRAINT UQ_MSSScopeDisplayGroups_Name_ConsumerID UNIQUE NONCLUSTERED (Name, ConsumerID)
GO
ALTER TABLE dbo.MSSScopeDisplayGroups ADD CONSTRAINT FK_ScopeDisplayGroups_ConsumerID
                                      FOREIGN KEY ( ConsumerID )
                                      REFERENCES dbo.MSSRegisteredConsumers( ConsumerID ) ON DELETE CASCADE
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSScopeDisplayGroupMemberships') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSScopeDisplayGroupMemberships (
    DisplayGroupID          int NOT NULL, 
    ScopeID                 int NOT NULL,
    Rank                    int NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSScopeDisplayGroupMemberships') AND name = N'IX_ScopeDisplayGroupMemberships_DisplayGroupID') CREATE CLUSTERED INDEX IX_ScopeDisplayGroupMemberships_DisplayGroupID ON dbo.MSSScopeDisplayGroupMemberships( DisplayGroupID )
GO
ALTER TABLE dbo.MSSScopeDisplayGroupMemberships ADD CONSTRAINT FK_ScopeDisplayGroupMemberships_ScopeID 
                                            FOREIGN KEY ( ScopeID )
                                            REFERENCES dbo.MSSScopes( ScopeID ) ON DELETE CASCADE
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSScopesForCompilation') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSScopesForCompilation (
     ScopeID                 int NOT NULL,
     ConsumerID              int NOT NULL,
     Name                    nvarchar( 60 ) NOT NULL,
     CompilationState        smallint NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSScopesForCompilation') AND name = N'IX_MSSScopesForCompilation') CREATE CLUSTERED INDEX IX_MSSScopesForCompilation ON dbo.MSSScopesForCompilation([ScopeID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSScopeRulesForCompilation') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSScopeRulesForCompilation (
    ScopeID                 int NOT NULL,
    FilterBehavior          smallint NOT NULL,
    RuleType                smallint NOT NULL,
    UrlRuleType             smallint NOT NULL,
    PropertyID              int NULL,
    UserValueString         nvarchar( 2048 ) NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSScopeRulesForCompilation') AND name = N'IX_MSSScopeRulesForCompilation') CREATE CLUSTERED INDEX IX_MSSScopeRulesForCompilation ON dbo.MSSScopeRulesForCompilation([ScopeID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSDeletedScopesForCompilation') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSDeletedScopesForCompilation (
    ScopeID                 int NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSDeletedScopesForCompilation') AND name = N'IX_MSSDeletedScopesForCompilation') CREATE CLUSTERED INDEX IX_MSSDeletedScopesForCompilation ON dbo.MSSDeletedScopesForCompilation([ScopeID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCompiledScopes') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCompiledScopes (
     ScopeID                 int NOT NULL,  
     ConsumerID              int NOT NULL,
     Name                    nvarchar( 60 ) NOT NULL,
     CompilationState        smallint NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCompiledScopes') AND name = N'IX_MSSCompiledScopes') CREATE CLUSTERED INDEX IX_MSSCompiledScopes ON dbo.MSSCompiledScopes([ScopeID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCompiledScopeRules') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCompiledScopeRules (
    ScopeID                 int NOT NULL,
    FilterBehavior          smallint NOT NULL,
    RuleType                smallint NOT NULL,
    UrlRuleType             smallint NOT NULL,
    PropertyID              int NULL,
    UserValueString         nvarchar( 2048 ) NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSCompiledScopeRules') AND name = N'IX_MSSCompiledScopeRules') CREATE CLUSTERED INDEX IX_MSSCompiledScopeRules ON dbo.MSSCompiledScopeRules([ScopeID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSScopeCompilationLog') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSScopeCompilationLog (
    Time                    datetime NOT NULL,
    Event                   nvarchar( 10 ),
    ChangeID                int,
    TotalTime               int,
    ScopesToChange          int,
    ScopesToDelete          int,
    CompiledScopes          int,
    RowID                   int NOT NULL IDENTITY(0, 1)
)
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSScopeCompilationLog') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSScopeCompilationLog DROP CONSTRAINT PK_MSSScopeCompilationLog END ALTER TABLE dbo.MSSScopeCompilationLog WITH NOCHECK ADD CONSTRAINT PK_MSSScopeCompilationLog PRIMARY KEY CLUSTERED
(RowID) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSiteCollectionUpgradeStatus') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSiteCollectionUpgradeStatus
(
    [TenantId] [UNIQUEIDENTIFIER] NOT NULL,
    [SiteId] [UNIQUEIDENTIFIER] NOT NULL,
    [UpgradeStatus] [SMALLINT] NOT NULL,
    [StatusChangeTimeStamp] [DATETIME] NOT NULL,
    [StatusChangeSequence] [INT] NOT NULL DEFAULT (0)
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSiteCollectionUpgradeStatus') AND name = N'IX_MSSSiteCollectionUpgradeStatus') CREATE UNIQUE CLUSTERED INDEX IX_MSSSiteCollectionUpgradeStatus ON dbo.MSSSiteCollectionUpgradeStatus([TenantId], [SiteId])
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSBestBetsLink_SpecialTermID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSBestBetsLink DROP CONSTRAINT FK_MSSBestBetsLink_SpecialTermID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSBestBetsLink_BESTBETID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSBestBetsLink DROP CONSTRAINT FK_MSSBestBetsLink_BESTBETID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'U_BestBetLink') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) ALTER TABLE dbo.MSSBestBetsLink DROP CONSTRAINT U_BestBetLink
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSSynonyms_SpecialTermID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSSynonyms DROP CONSTRAINT FK_MSSSynonyms_SpecialTermID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'U_Synonym') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) ALTER TABLE dbo.MSSSynonyms DROP CONSTRAINT U_Synonym
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSConsumerGpLink_SpecialTermID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSConsumerGpLink DROP CONSTRAINT FK_MSSConsumerGpLink_SpecialTermID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'U_ConsumerGp') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) ALTER TABLE dbo.MSSConsumerGpLink DROP CONSTRAINT U_ConsumerGp
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSBBConsumerGpLink_SpecialTermID') AND OBJECTPROPERTY(id, N'IsForeignKey') = 1) ALTER TABLE dbo.MSSBBConsumerGpLink DROP CONSTRAINT FK_MSSBBConsumerGpLink_SpecialTermID
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'U_BB_ConsumerGp') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) ALTER TABLE dbo.MSSBBConsumerGpLink DROP CONSTRAINT U_BB_ConsumerGp
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSpecialTerms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSpecialTerms (
	[SpecialTermID] [int] NOT NULL,
	[Term] [nvarchar] (100) NOT NULL ,
	[Definition] [nvarchar] (500),
	[Contact] [nvarchar] (50),
	[StartDate] [datetime] NOT NULL,
	[EndDate]   [datetime],
    [ReviewDate] [datetime],
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSSpecialTerms') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSSpecialTerms DROP CONSTRAINT PK_MSSSpecialTerms END ALTER TABLE dbo.MSSSpecialTerms WITH NOCHECK ADD CONSTRAINT PK_MSSSpecialTerms PRIMARY KEY CLUSTERED ([SpecialTermID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSpecialTerms') AND name = N'IX_SpecialTerm_Term') CREATE  INDEX IX_SpecialTerm_Term ON dbo.MSSSpecialTerms([Term])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBestBets') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSBestBets (
	[BestBetID] [int] NOT NULL,
	[Title] [nvarchar] (100) NOT NULL ,
	[Url] [nvarchar] (2048) NOT NULL ,
	[Description] [nvarchar] (500),
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSBestBets') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSBestBets DROP CONSTRAINT PK_MSSBestBets END ALTER TABLE dbo.MSSBestBets WITH NOCHECK ADD CONSTRAINT PK_MSSBestBets PRIMARY KEY CLUSTERED ([BestBetID]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBestBetsLink') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSBestBetsLink (
	[SpecialTermID] [int] NOT NULL,
	[BestBetID] [int] NOT NULL,
	[Order] [int] NOT NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSBestBetsLink') AND name = N'IX_TERM_SpecialTermID') CREATE CLUSTERED INDEX IX_TERM_SpecialTermID ON dbo.MSSBestBetsLink([SpecialTermID])
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSBestBetsLink_SpecialTermID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSBestBetsLink DROP CONSTRAINT FK_MSSBestBetsLink_SpecialTermID END ALTER TABLE dbo.MSSBestBetsLink WITH NOCHECK ADD CONSTRAINT FK_MSSBestBetsLink_SpecialTermID FOREIGN KEY 
    (
        [SpecialTermID]
    ) REFERENCES [dbo].[MSSSpecialTerms] (
        [SpecialTermID]
    )
    ON DELETE CASCADE
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSBestBetsLink_BESTBETID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSBestBetsLink DROP CONSTRAINT FK_MSSBestBetsLink_BESTBETID END ALTER TABLE dbo.MSSBestBetsLink WITH NOCHECK ADD CONSTRAINT FK_MSSBestBetsLink_BESTBETID FOREIGN KEY 
    (
        [BestBetID]
    ) REFERENCES [dbo].[MSSBestBets] (
        [BestBetID]
    )
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'U_BestBetLink') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSBestBetsLink DROP CONSTRAINT U_BestBetLink END ALTER TABLE dbo.MSSBestBetsLink WITH NOCHECK ADD CONSTRAINT U_BestBetLink UNIQUE NONCLUSTERED (SpecialTermID, BestBetID)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSynonyms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSynonyms (
	[SpecialTermID] [int] NOT NULL,
	[Term] [nvarchar] (100) NOT NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSynonyms') AND name = N'IX_TERM_SYNONYMS') CREATE CLUSTERED INDEX IX_TERM_SYNONYMS ON dbo.MSSSynonyms([Term])
GO
ALTER TABLE [dbo].[MSSSynonyms] ADD 
    CONSTRAINT [FK_MSSSynonyms_SpecialTermID] FOREIGN KEY 
    (
        [SpecialTermID]
    ) REFERENCES [dbo].[MSSSpecialTerms] (
        [SpecialTermID]
    )
    ON DELETE CASCADE
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'U_Synonym') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSSynonyms DROP CONSTRAINT U_Synonym END ALTER TABLE dbo.MSSSynonyms WITH NOCHECK ADD CONSTRAINT U_Synonym UNIQUE NONCLUSTERED (SpecialTermID, Term)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSConsumerGpLink') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSConsumerGpLink (
	[SpecialTermID] [int] NOT NULL,
	[ConsumerGpId] NVARCHAR(50)
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSConsumerGpLink') AND name = N'IX_SpecialTerm_ConsumerGp') CREATE CLUSTERED INDEX IX_SpecialTerm_ConsumerGp ON dbo.MSSConsumerGpLink([ConsumerGpId])
GO
ALTER TABLE [dbo].[MSSConsumerGpLink] ADD 
    CONSTRAINT [FK_MSSConsumerGpLink_SpecialTermID] FOREIGN KEY 
    (
        [SpecialTermID]
    ) REFERENCES [dbo].[MSSSpecialTerms] (
        [SpecialTermID]
    )
    ON DELETE CASCADE
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'U_ConsumerGp') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSConsumerGpLink DROP CONSTRAINT U_ConsumerGp END ALTER TABLE dbo.MSSConsumerGpLink WITH NOCHECK ADD CONSTRAINT U_ConsumerGp UNIQUE NONCLUSTERED (SpecialTermID, ConsumerGpId)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBBConsumerGpLink') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSBBConsumerGpLink (
	[BestBetID] [int] NOT NULL,
	[ConsumerGpId] NVARCHAR(50)
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSBBConsumerGpLink') AND name = N'IX_MSSBBConsumerGpLink') CREATE CLUSTERED INDEX IX_MSSBBConsumerGpLink ON dbo.MSSBBConsumerGpLink([BestBetID]) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSBBConsumerGpLink_SpecialTermID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSBBConsumerGpLink DROP CONSTRAINT FK_MSSBBConsumerGpLink_SpecialTermID END ALTER TABLE dbo.MSSBBConsumerGpLink WITH NOCHECK ADD CONSTRAINT FK_MSSBBConsumerGpLink_SpecialTermID FOREIGN KEY 
    (
        [BestBetID]
    ) REFERENCES [dbo].[MSSBestBets] (
        [BestBetID]
    )
    ON DELETE CASCADE
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'U_BB_ConsumerGp') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSBBConsumerGpLink DROP CONSTRAINT U_BB_ConsumerGp END ALTER TABLE dbo.MSSBBConsumerGpLink WITH NOCHECK ADD CONSTRAINT U_BB_ConsumerGp UNIQUE NONCLUSTERED (BestBetID, ConsumerGpId)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBBLock') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSBBLock (
	[LockID] [int]
) 
GO
TRUNCATE TABLE MSSBBLock
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSBBLock') AND name = N'IX_MSSBBLock') CREATE CLUSTERED INDEX IX_MSSBBLock ON dbo.MSSBBLock([LockID])
GO
INSERT INTO MSSBBLock(LockID) values (1)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSContentPushCertificates') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSContentPushCertificates (
    [TenantId] [uniqueidentifier] NOT NULL,
    [Version] [bigint] NOT NULL,
    [LastModified] [datetime] NOT NULL,
    [PKPasswordId] [varchar](60) NOT NULL,
    [EncryptionKeyId][varchar](60) NOT NULL,
    [Thumbprint] [varchar](60) NULL,
    [EncryptedCertificate] [varbinary](max) NULL
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSContentPushCertificates') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSContentPushCertificates DROP CONSTRAINT PK_MSSContentPushCertificates END ALTER TABLE dbo.MSSContentPushCertificates WITH NOCHECK ADD CONSTRAINT PK_MSSContentPushCertificates PRIMARY KEY CLUSTERED 
    (
        [TenantId] ASC,
        [Version] ASC
    ) ON [PRIMARY] 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSContentPushCertificates_LastModified') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSContentPushCertificates DROP CONSTRAINT MSSContentPushCertificates_LastModified END ALTER TABLE dbo.MSSContentPushCertificates WITH NOCHECK ADD CONSTRAINT MSSContentPushCertificates_LastModified  DEFAULT (getdate()) FOR [LastModified]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSContentPushCertificates') AND name = N'IX_MSSContentPushCertificates_Thumbprint') CREATE NONCLUSTERED INDEX IX_MSSContentPushCertificates_Thumbprint ON dbo.MSSContentPushCertificates([Thumbprint]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSContentPushTenants') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSContentPushTenants (
    [PushTenantId] [uniqueidentifier] NOT NULL,
	[IndexPartitionId] [uniqueidentifier] NULL,
	[CurrentCertificateThumbprint] [varchar] (60) NULL,
	[Urn] [nvarchar] (128) NULL,
	[AdOU] [nvarchar] (128) NULL,
	[PortalUrl] [nvarchar] (128) NULL,
	[HybridFeatures] [integer] NOT NULL DEFAULT 0
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSContentPushTenants') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSContentPushTenants DROP CONSTRAINT PK_MSSContentPushTenants END ALTER TABLE dbo.MSSContentPushTenants WITH NOCHECK ADD CONSTRAINT PK_MSSContentPushTenants PRIMARY KEY CLUSTERED 
    (
        [PushTenantId] ASC
    ) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSCustomClaimsMapping') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSCustomClaimsMapping (
    [TenantId] [uniqueidentifier] NOT NULL,
    [InputClaimType] [nvarchar] (120) NOT NULL,
    [InputClaimValue] [nvarchar] (120) NOT NULL,
    [InputClaimOriginalIssuer] [nvarchar] (60) NOT NULL,
    [InputClaimValueType] [nvarchar] (60) NOT NULL,
    [InputClaimIssuer] [nvarchar] (60) NOT NULL,
    [OutputClaimType] [nvarchar] (120) NULL,
    [OutputClaimValue] [nvarchar] (120) NULL,
    [OutputClaimOriginalIssuer] [nvarchar] (60) NULL,
    [OutputClaimValueType] [nvarchar] (60) NULL,
    [OutputClaimIssuer] [nvarchar] (60) NULL,
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSCustomClaimsMapping') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSCustomClaimsMapping DROP CONSTRAINT PK_MSSCustomClaimsMapping END ALTER TABLE dbo.MSSCustomClaimsMapping WITH NOCHECK ADD CONSTRAINT PK_MSSCustomClaimsMapping PRIMARY KEY CLUSTERED 
    (
	[TenantId] ASC,
	[InputClaimType] ASC,
	[InputClaimValue] ASC,
	[InputClaimOriginalIssuer] ASC,
	[InputClaimValueType] ASC,
	[InputClaimIssuer] ASC
    ) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSHybridClaimMappingRules') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSHybridClaimMappingRules (
    [TenantId] [uniqueidentifier] NOT NULL,
    [ClaimMatch] [nvarchar] (128) NOT NULL,
    [OutputClaimType] [nvarchar] (120) NULL,
    [OutputClaimValue] [nvarchar] (120) NULL,
    [OutputClaimOriginalIssuer] [nvarchar] (60) NULL,
    [OutputClaimValueType] [nvarchar] (60) NULL,
    [OutputClaimIssuer] [nvarchar] (60) NULL,
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSHybridClaimMappingRules') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSHybridClaimMappingRules DROP CONSTRAINT PK_MSSHybridClaimMappingRules END ALTER TABLE dbo.MSSHybridClaimMappingRules WITH NOCHECK ADD CONSTRAINT PK_MSSHybridClaimMappingRules PRIMARY KEY CLUSTERED 
    (
	[TenantId] ASC,
	[ClaimMatch] ASC
    ) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLanguageResources') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSLanguageResources(
    [Phrase] [nvarchar](128) NOT NULL,
    [Mapping] [nvarchar](128) NOT NULL,
    [Type] [smallint] NOT NULL,
    [Locale] [int] NOT NULL,
    [Author] [nvarchar](256) NOT NULL,
    [Created] [datetime] NOT NULL,
    [TenantId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000'),
    [SiteId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000'),
    [WebId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000'),
    [SourceId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000')
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSLanguageResources') AND name = N'IX_MSSLanguageResources') CREATE CLUSTERED INDEX IX_MSSLanguageResources ON dbo.MSSLanguageResources([Locale], [Type], [TenantId], [SiteId], [WebId], [SourceId], [Phrase], [Mapping])
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSLanguageResourceUSN') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSLanguageResourceUSN
(
    UpdateSequenceNumber int
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSLanguageResourceUSN') AND name = N'IX_MSSLanguageResourceUSN') CREATE CLUSTERED INDEX IX_MSSLanguageResourceUSN ON dbo.MSSLanguageResourceUSN([UpdateSequenceNumber])
GO
IF NOT EXISTS (SELECT UpdateSequenceNumber FROM MSSLanguageResourceUSN)
    INSERT INTO MSSLanguageResourceUSN VALUES(1)
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTenantMoveSidMapping') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTenantMoveSidMapping (
    [TenantId] [uniqueidentifier] NOT NULL,
    [SourceSID] [varchar] (60) NOT NULL,
    [DestinationSID] [varchar] (60) NULL
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSTenantMoveSidMapping') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSTenantMoveSidMapping DROP CONSTRAINT PK_MSSTenantMoveSidMapping END ALTER TABLE dbo.MSSTenantMoveSidMapping WITH NOCHECK ADD CONSTRAINT PK_MSSTenantMoveSidMapping PRIMARY KEY CLUSTERED 
    (
        [TenantId] ASC,
        [SourceSID] ASC
    ) ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTenantMoveTargetEndpoints') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTenantMoveTargetEndpoints (
    [TenantId] [uniqueidentifier] NOT NULL,
    [LastModified] [datetime] NOT NULL,
    [IndexSystem] [varchar] (60) NOT NULL,
    [Endpoint] [varchar] (200) NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTenantMoveTargetEndpoints') AND name = N'IX_MSSTenantMoveTargetEndpoints_TenantId') CREATE CLUSTERED INDEX IX_MSSTenantMoveTargetEndpoints_TenantId ON dbo.MSSTenantMoveTargetEndpoints([TenantId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTenantCustomClassification') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTenantCustomClassification (
    [TenantId] [uniqueidentifier] NOT NULL,
    [RulePackagesFileId] [char] (96) NOT NULL,
    [RulePackagesLastUpdated] [datetime] NULL,
    [RulePackagesContent] [nvarchar] (max) NULL,
    [Disabled] [bit] NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSTenantCustomClassification_TenantId_RulePackagesFileId') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSTenantCustomClassification DROP CONSTRAINT PK_MSSTenantCustomClassification_TenantId_RulePackagesFileId END ALTER TABLE dbo.MSSTenantCustomClassification WITH NOCHECK ADD CONSTRAINT PK_MSSTenantCustomClassification_TenantId_RulePackagesFileId PRIMARY KEY CLUSTERED
    (
        [TenantId] ASC,
		[RulePackagesFileId] ASC
    ) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTenantCustomClassification') AND name = N'IX_MSSTenantCustomClassification_Disabled') CREATE NONCLUSTERED INDEX IX_MSSTenantCustomClassification_Disabled ON dbo.MSSTenantCustomClassification([Disabled]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTenantClassification') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTenantClassification (
    [TenantId] [uniqueidentifier] NOT NULL,
    [SiteSubscriptionId] [uniqueidentifier] NOT NULL,
    [SaveContext] [bit] NOT NULL,
    [LastUpdateTime] [datetime] NOT NULL
) ON [PRIMARY]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSTenantClassification') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSTenantClassification DROP CONSTRAINT PK_MSSTenantClassification END ALTER TABLE dbo.MSSTenantClassification WITH NOCHECK ADD CONSTRAINT PK_MSSTenantClassification PRIMARY KEY CLUSTERED
(
    [TenantId] ASC
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTenantClassification') AND name = N'IX_MSSTenantClassification_SiteSubscriptionId') CREATE UNIQUE NONCLUSTERED INDEX IX_MSSTenantClassification_SiteSubscriptionId ON dbo.MSSTenantClassification([SiteSubscriptionId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSClickDistanceSeeds') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSClickDistanceSeeds (
    [TenantId] [UNIQUEIDENTIFIER] NOT NULL DEFAULT('00000000-0000-0000-0000-000000000000'),
    [DisplayURL] [NVARCHAR] (2048) NULL ,
    [DisplayHash] [INT] NOT NULL ,
    [AuthorityLevel] [INT] NULL,
    [IsDemoted] [BIT] NOT NULL DEFAULT(0)
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSClickDistanceSeeds') AND name = N'IX_MSSClickDistanceSeeds') CREATE CLUSTERED INDEX IX_MSSClickDistanceSeeds ON dbo.MSSClickDistanceSeeds([TenantId], [IsDemoted], [DisplayHash]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBlockRankingModels') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSBlockRankingModels 
(
    [TenantId] [UNIQUEIDENTIFIER] NOT NULL,
    [ModelBinary] [VARBINARY](max) NULL, 
    [UpdateTime] [DATETIME] NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSBlockRankingModels') AND name = N'IX_MSSBlockRankingModels_TenantId') CREATE CLUSTERED INDEX IX_MSSBlockRankingModels_TenantId ON dbo.MSSBlockRankingModels([TenantId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSClientTypeMappings') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSClientTypeMappings 
(
    [TenantId] [uniqueidentifier] NOT NULL,
    [ClientType] [int] NOT NULL,
    [Tier] [int] NOT NULL,
    [IsSystem] [BIT] NOT NULL DEFAULT 0,
    [IsDeleted] [BIT] NOT NULL DEFAULT 0,
    [LastModifiedTime] [DATETIME] NULL
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSClientTypeMappings') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSClientTypeMappings DROP CONSTRAINT PK_MSSClientTypeMappings END ALTER TABLE dbo.MSSClientTypeMappings WITH NOCHECK ADD CONSTRAINT PK_MSSClientTypeMappings PRIMARY KEY CLUSTERED
    (
        [TenantId],
        [ClientType],
        [IsDeleted]
    )  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryThrottlingSettings') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryThrottlingSettings 
(
    [TenantId] [uniqueidentifier] NOT NULL,
    [SettingName] [NVARCHAR] (440) NOT NULL,
    [Value] [int] NOT NULL,
    [IsDeleted] bit NOT NULL,
    [LastModifiedTime] [DATETIME] NOT NULL
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryThrottlingSettings') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryThrottlingSettings DROP CONSTRAINT PK_MSSQueryThrottlingSettings END ALTER TABLE dbo.MSSQueryThrottlingSettings WITH NOCHECK ADD CONSTRAINT PK_MSSQueryThrottlingSettings PRIMARY KEY CLUSTERED
    (
        [TenantId],
        [SettingName],
        [IsDeleted]
    )  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSUrlMappingCache') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSUrlMappingCache
(
    [TenantId]     [uniqueidentifier] NOT NULL,
    [Zone]         [int] NOT NULL,
    [SiteCollectionHash] [nvarchar](44) NOT NULL,
    [LastUpdated]  [DATETIME] NOT NULL,
    [UrlMapping]   [VARBINARY](max) NOT NULL
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSUrlMappingCache') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSUrlMappingCache DROP CONSTRAINT PK_MSSUrlMappingCache END ALTER TABLE dbo.MSSUrlMappingCache WITH NOCHECK ADD CONSTRAINT PK_MSSUrlMappingCache PRIMARY KEY CLUSTERED
(
    [TenantId],
    [Zone],
    [SiteCollectionHash]
)  ON [PRIMARY] 
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningSessions') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningSessions 
(
	[SessionId] [INT] IDENTITY(1,1) NOT NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningSessions') AND name = N'IX_MSSTuningSessions_ID') CREATE UNIQUE CLUSTERED INDEX IX_MSSTuningSessions_ID ON dbo.MSSTuningSessions([SessionId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningRankingModels') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningRankingModels 
(
    [OwnerId] [UNIQUEIDENTIFIER] NOT NULL,
    [SourceId] [UNIQUEIDENTIFIER] NOT NULL,
    [ModelId] [UNIQUEIDENTIFIER] NOT NULL,
    [InternalModelId] [UNIQUEIDENTIFIER] NOT NULL,
    [BaseModelId] [UNIQUEIDENTIFIER] NULL,
    [IsDraftModel] [BIT] NULL,
    [IsBuiltIn] [BIT] NOT NULL,
    [IsDefault] [BIT] NOT NULL,
    [LastSavedModelId] [UNIQUEIDENTIFIER] NULL,
    [StaticFeaturesToTune] NVARCHAR(MAX),
    [DynamicFeaturesToTune] NVARCHAR(MAX),
    [ModelName] NVARCHAR(256),
    [ModelDescription] NVARCHAR(MAX),
	[SessionId] [INT] NULL
) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningRankingModels') AND name = N'IX_MSSTuningRankingModels_ModelId') CREATE UNIQUE CLUSTERED INDEX IX_MSSTuningRankingModels_ModelId ON dbo.MSSTuningRankingModels([OwnerId], [SourceId], [ModelId]) ON [PRIMARY]
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningQuerySets') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningQuerySets
(
    [Id] [INT] IDENTITY(1,1) NOT NULL,
    [Name] [NVARCHAR] (256) NOT NULL,
    [ModelId] [UNIQUEIDENTIFIER] NOT NULL,
    [OwnerId] [UNIQUEIDENTIFIER] NOT NULL
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UQ_MSSTuningQuerySets_Name_ModelId') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSTuningQuerySets DROP CONSTRAINT UQ_MSSTuningQuerySets_Name_ModelId END ALTER TABLE dbo.MSSTuningQuerySets WITH NOCHECK ADD CONSTRAINT UQ_MSSTuningQuerySets_Name_ModelId UNIQUE NONCLUSTERED ([Name], [ModelId])
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningQuerySets') AND name = N'IX_MSSTuningQuerySets_OwnerId_Id') CREATE CLUSTERED INDEX IX_MSSTuningQuerySets_OwnerId_Id ON dbo.MSSTuningQuerySets([OwnerId], [Id]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningQueryContexts') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningQueryContexts
(
    [Id] [INT] IDENTITY(1,1) NOT NULL,
    [Name] [NVARCHAR] (256) NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningQueryContexts') AND name = N'IX_MSSTuningQueryContexts_ID') CREATE CLUSTERED INDEX IX_MSSTuningQueryContexts_ID ON dbo.MSSTuningQueryContexts([Id]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningQueries') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningQueries
(
    [QueryId] [INT] IDENTITY(1,1),
    [UserQuery] [NVARCHAR] (1024) NOT NULL,
    [OwnerId] [UNIQUEIDENTIFIER] NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningQueries') AND name = N'IX_MSSTuningQueries_OwnerId_QueryId') CREATE CLUSTERED INDEX IX_MSSTuningQueries_OwnerId_QueryId ON dbo.MSSTuningQueries([OwnerId], [QueryId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningQueryContextValues') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningQueryContextValues
(
    [QueryId] [INT] NOT NULL,
    [ContextId] [INT] NOT NULL,
    [OwnerId] [UNIQUEIDENTIFIER] NOT NULL,
    [Value] [NVARCHAR] (256) NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningQueryContextValues') AND name = N'IX_MSSTuningQueryContextValues_OwnerId_QueryId') CREATE CLUSTERED INDEX IX_MSSTuningQueryContextValues_OwnerId_QueryId ON dbo.MSSTuningQueryContextValues([OwnerId], [QueryId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningQueryMaps') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningQueryMaps
(
    [QuerySetId] [INT] NOT NULL,
    [QueryId] [INT] NOT NULL,
    [OwnerId] [UNIQUEIDENTIFIER] NOT NULL	
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningQueryMaps') AND name = N'IX_MSSTuningQueryMaps_OwnerId_QuerySetId') CREATE CLUSTERED INDEX IX_MSSTuningQueryMaps_OwnerId_QuerySetId ON dbo.MSSTuningQueryMaps([OwnerId], [QuerySetId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningDocuments') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningDocuments
(
    [DocId] [INT] IDENTITY(1,1),	
    [Url] [NVARCHAR] (1024) NULL,
    [UrlHash] [INT] NULL,
    [OwnerId] [UNIQUEIDENTIFIER] NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningDocuments') AND name = N'IX_MSSTuningDocuments_OwnerId_DocId') CREATE CLUSTERED INDEX IX_MSSTuningDocuments_OwnerId_DocId ON dbo.MSSTuningDocuments([OwnerId], [DocId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningJudgements') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningJudgements
(
    [QueryId] [INT] NOT NULL,
    [DocId] [INT] NOT NULL,
    [LabelId] [smallint] NOT NULL,
    [OwnerId] [UNIQUEIDENTIFIER] NOT NULL, 
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningJudgements') AND name = N'IX_MSSTuningJudgements_OwnerId_QueryId') CREATE CLUSTERED INDEX IX_MSSTuningJudgements_OwnerId_QueryId ON dbo.MSSTuningJudgements([OwnerId], [QueryId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningEvaluations') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningEvaluations
(
    [QueryId] [INT] NOT NULL,
    [ModelId] [UNIQUEIDENTIFIER] NOT NULL,
    [MetricId] [INT] NOT NULL,
    [Value] [FLOAT] NOT NULL,
    [OwnerId] [UNIQUEIDENTIFIER] NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningEvaluations') AND name = N'IX_MSSTuningEvaluations_OwnerId_ModelId') CREATE CLUSTERED INDEX IX_MSSTuningEvaluations_OwnerId_ModelId ON dbo.MSSTuningEvaluations([OwnerId], [ModelId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningEvaluationRuns') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningEvaluationRuns
(
    [ModelId] [UNIQUEIDENTIFIER] NOT NULL,
    [QuerySetId] [INT] NOT NULL,
    [MetricId] [INT] NOT NULL,
    [Value] [FLOAT] NOT NULL,
    [OwnerId] [UNIQUEIDENTIFIER] NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningEvaluationRuns') AND name = N'IX_MSSTuningEvaluationRuns_OwnerId_ModelId') CREATE CLUSTERED INDEX IX_MSSTuningEvaluationRuns_OwnerId_ModelId ON dbo.MSSTuningEvaluationRuns([OwnerId], [ModelId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningFeatures') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningFeatures
(
    [FeatureId] [INT] IDENTITY (0,1),
    [Name] NVARCHAR(128) NOT NULL,
    [IsStatic] [BIT] NOT NULL,
    [PID] [INT] NOT NULL,
    [Default] [FLOAT] NOT NULL,
    [OwnerId] [UNIQUEIDENTIFIER] NOT NULL
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UQ_MSSTuningFeatures_NameOwner') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSTuningFeatures DROP CONSTRAINT UQ_MSSTuningFeatures_NameOwner END ALTER TABLE dbo.MSSTuningFeatures WITH NOCHECK ADD CONSTRAINT UQ_MSSTuningFeatures_NameOwner UNIQUE NONCLUSTERED ([Name], [OwnerId])
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningFeatures') AND name = N'IX_MSSTuningFeatures_OwnerId_FeatureId') CREATE CLUSTERED INDEX IX_MSSTuningFeatures_OwnerId_FeatureId ON dbo.MSSTuningFeatures([OwnerId], [FeatureId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningStaticFeatures') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningStaticFeatures
(
    [DocId] [INT] NOT NULL,
    [FeatureId] [INT] NOT NULL,
    [Value] [FLOAT] NOT NULL,
    [OwnerId] [UNIQUEIDENTIFIER] NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningStaticFeatures') AND name = N'IX_MSSTuningStaticFeatures_OwnerId_DocId') CREATE CLUSTERED INDEX IX_MSSTuningStaticFeatures_OwnerId_DocId ON dbo.MSSTuningStaticFeatures([OwnerId], [DocId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTuningDynamicFeatures') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTuningDynamicFeatures
(
    [QueryId] [INT] NOT NULL,
    [DocId] [INT] NOT NULL,
    [FeatureId] [INT] NOT NULL,
    [Value] [FLOAT] NOT NULL,
    [OwnerId] [UNIQUEIDENTIFIER] NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTuningDynamicFeatures') AND name = N'IX_MSSTuningDynamicFeatures_OwnerId_QueryId_DocId') CREATE CLUSTERED INDEX IX_MSSTuningDynamicFeatures_OwnerId_QueryId_DocId ON dbo.MSSTuningDynamicFeatures([OwnerId], [QueryId], [DocId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSearchSubscriptionSettings') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSearchSubscriptionSettings
(
    [TenantId] [uniqueidentifier] NOT NULL,
    [Settings] [VARBINARY](max) NOT NULL,
    [RealmId] [uniqueidentifier] NOT NULL DEFAULT ((0x0000000000000000)),
    [IsActive] [bit] NOT NULL DEFAULT 0,
    [IsReadonly] [bit] NOT NULL DEFAULT 0,
    [SettingsVersion] [bigint] NOT NULL DEFAULT 0,
    [LastUpdateTimeUtc] [datetime] NOT NULL DEFAULT GETUTCDATE(),
    [QueryState] [bigint] NOT NULL DEFAULT 0, 
    [DrainingState] [bigint] NOT NULL DEFAULT 0, 
    [RollbackState] [int] NOT NULL DEFAULT 0, 
    [SKU] [int] NOT NULL DEFAULT 0, 
    [Bucket] [int] NOT NULL DEFAULT 0,
    [TenantRoutingSettingsLastUpdateTimeUtc] [datetime] NOT NULL DEFAULT GETUTCDATE()
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSearchSubscriptionSettings') AND name = N'IX_MSSSearchSubscriptionSettings_TenantId') CREATE CLUSTERED INDEX IX_MSSSearchSubscriptionSettings_TenantId ON dbo.MSSSearchSubscriptionSettings([TenantId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSearchSubscriptionSettings') AND name = N'IX_MSSSearchSubscriptionSettings_RealmId') CREATE NONCLUSTERED INDEX IX_MSSSearchSubscriptionSettings_RealmId ON dbo.MSSSearchSubscriptionSettings([RealmId]) ON [PRIMARY]
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSearchTaxonomyTerms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSSearchTaxonomyTerms
(
    [TenantId] [uniqueidentifier] NOT NULL,
    [TermSetId] [uniqueidentifier] NOT NULL,
    [LastUpdated] [DATETIME] NOT NULL,
    [Terms] [VARBINARY](max) NOT NULL
)
GO
IF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSearchTaxonomyTerms') AND name = N'IX_MSSSearchTaxonomyTerms_TenantId_TermSetId') CREATE CLUSTERED INDEX IX_MSSSearchTaxonomyTerms_TenantId_TermSetId ON dbo.MSSSearchTaxonomyTerms([TenantId], [TermSetId]) ON [PRIMARY]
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
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddLocationConfigurationOOB' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddLocationConfigurationOOB
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_PutLocationVisualisationOOB' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_PutLocationVisualisationOOB
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateCacheInformation' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateCacheInformation
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetLastLocationConfigUpdate' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetLastLocationConfigUpdate
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetLocationConfigurations' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetLocationConfigurations
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetLocationVisualisations' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetLocationVisualisations
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSharepointLocationVisualisations' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSharepointLocationVisualisations
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetLocationDescription' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetLocationDescription
GO
CREATE PROCEDURE dbo.proc_MSS_GetLastLocationConfigUpdate
 AS
SET NOCOUNT ON
SELECT LastUpdate
FROM dbo.MSSLocationSystem
GO
CREATE PROCEDURE dbo.proc_MSS_GetLocationConfigurations
 AS
SET NOCOUNT ON
select L.Id, L.InternalName, L.DisplayName, L.AdminDescription,
       L.LocationType, L.Author, L.Version, L.IsDeletable, L.IsPrefixPattern, L.QueryReformatPattern, L.PropertySchema, L.QueryRestriction,
       L.KindsOfResults, L.Languages, L.IsRestricted, L.AllowedSiteCollectionGuids, L.CreationDate, L.LastModifiedDate,
       A.Type, A.Data
from dbo.MSSLocations As L
Inner Join dbo.MSSLocationAuthentication As A ON L.Id = A.LocationId
select  L.InternalName, U.LocationId, U.UrlTemplate, U.TemplateType
from dbo.MSSLocationUrlTemplates As U
Inner Join dbo.MSSLocations AS L On L.Id = U.LocationId
select LastUpdate,UseCrawlProxy
from dbo.MSSLocationSystem
SET NOCOUNT OFF
GO
CREATE PROCEDURE dbo.proc_MSS_GetLocationDescription(
    @LocationId int)
 AS
SET NOCOUNT ON
DECLARE @LastError int
BEGIN
    SELECT LocationId, Xml
    FROM dbo.MSSLocationXml
    WHERE LocationId = @LocationId
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN 
        RETURN @LastError
    END
    RETURN 0
END
RETURN 0
GO
CREATE PROCEDURE dbo.proc_MSS_GetLocationVisualisations(
    @LocationId int,
    @VisualisationName nvarchar(60) = NULL)
 AS
SET NOCOUNT ON
DECLARE @LastError int
IF (@VisualisationName IS NULL) Or (datalength(@VisualisationName) = 0)
BEGIN
    -- Get all visualisation for a given location
    SELECT LocationId, VisualisationName, Properties, Xsl, SampleData
    FROM dbo.MSSLocationVisualisations
    WHERE LocationId = @LocationId
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN 
        RETURN @LastError
    END
    RETURN 0
END
--We need to get a particular Visualisation for a given Location
SELECT LocationId, VisualisationName, Properties, Xsl, SampleData
FROM dbo.MSSLocationVisualisations
 WHERE LocationId = @LocationId And VisualisationName = @VisualisationName
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN 
    RETURN @LastError
END
RETURN 0
GO
CREATE PROCEDURE dbo.proc_MSS_GetSharepointLocationVisualisations(
    @LocationId int,
    @FullVisualisationName nvarchar(60) = 'full',
    @SummaryVisualisationName nvarchar(60) = 'summary',
    @TopAnswerVisualisationName nvarchar(60) = 'topanswer')
 AS
SET NOCOUNT ON
DECLARE @LastError int
Exec @LastError = dbo.proc_MSS_GetLocationVisualisations @LocationId, @FullVisualisationName
IF @LastError <> 0
BEGIN 
   RETURN @LastError
END
Exec @LastError = dbo.proc_MSS_GetLocationVisualisations @LocationId, @SummaryVisualisationName
IF @LastError <> 0
BEGIN 
   RETURN @LastError
END
Exec @LastError = dbo.proc_MSS_GetLocationVisualisations @LocationId, @TopAnswerVisualisationName
IF @LastError <> 0
BEGIN 
   RETURN @LastError
END
RETURN 0
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateCacheInformation
 AS
SET NOCOUNT ON
DECLARE @LastError int
SELECT LastUpdate
From dbo.MSSLocationSystem
IF @@Rowcount = 0
BEGIN
   INSERT INTO  dbo.MSSLocationSystem
      (LastUpdate,UseCrawlProxy)
   VALUES
       (0, 0)
   SELECT @LastError = @@ERROR
   IF @LastError <> 0
    BEGIN
       RETURN @LastError
    END
END
ELSE
BEGIN
   UPDATE dbo.MSSLocationSystem
   SET LastUpdate = LastUpdate + 1
   SELECT @LastError = @@ERROR
   IF @LastError <> 0
    BEGIN
       RETURN @LastError
    END
END
RETURN 0
GO
CREATE PROCEDURE dbo.proc_MSS_AddLocationConfigurationOOB(
     @InternalName nvarchar(60),
     @DisplayName nvarchar(60),
     @AdminDescription nvarchar(1024),
     @LocationType tinyint,
     @Author nvarchar(60),
     @Version nvarchar(50),
     @IsDeletable bit,
     @IsPrefixPattern bit,
     @QueryReformatPattern nvarchar(max),
     @PropertySchema nvarchar(max),
     @QueryRestriction nvarchar(512),
     @KindsOfResults nvarchar(max),
     @Languages nvarchar(max),
     @IsRestricted bit,
     @AllowedSiteCollectionGuids nvarchar(max),
     @Type tinyint,
     @Data nvarchar(max),
     @ConnectionUrlTemplate nvarchar(2048),
     @MoreUrlTemplate nvarchar(2048),
     @CreationDate datetime OUTPUT,
     @LastModifiedDate datetime OUTPUT,
     @LocationDescription nvarchar(max),
     @LocationId int OUTPUT
)
AS
SET NOCOUNT ON
DECLARE @Id int
DECLARE @LastError int
DECLARE @IsLongQueryReformatPattern bit
DECLARE @ConnectionUrlType tinyint
DECLARE @MoreUrlType tinyint
DECLARE @ModificationDate datetime
SET @ConnectionUrlType = 0
SET @MoreUrlType = 1
SET @ModificationDate = GETUTCDATE()
SET @CreationDate = @ModificationDate
SET @LastModifiedDate = @ModificationDate
if (datalength(@QueryReformatPattern) > col_length('dbo.MSSLocations', 'QueryReformatPatternl')) set @IsLongQueryReformatPattern = 1 else set @IsLongQueryReformatPattern = 0
BEGIN TRAN
   INSERT INTO dbo.MSSLocations
      (InternalName, DisplayName, AdminDescription, LocationType,
       Author, Version, IsDeletable, IsPrefixPattern,
       QueryReformatPattern,
       QueryReformatPatternBig,
       PropertySchema, QueryRestriction, KindsOfResults, Languages, IsRestricted, AllowedSiteCollectionGuids, CreationDate, LastModifiedDate)
   VALUES
      ( @InternalName, @DisplayName, @AdminDescription, @LocationType,
        @Author, @Version, @IsDeletable, @IsPrefixPattern,
      case when (@IsLongQueryReformatPattern = 0) then  @QueryReformatPattern else null end,
      case when (@IsLongQueryReformatPattern = 1) then  @QueryReformatPattern else null end,
      @PropertySchema, @QueryRestriction,  @KindsOfResults, @Languages, @IsRestricted, @AllowedSiteCollectionGuids,@CreationDate, @LastModifiedDate)
   SELECT @LastError = @@ERROR
   IF (@LastError <> 0) Or (@@Rowcount != 1)
   BEGIN 
        ROLLBACK TRAN
        RETURN @LastError
   END
   SET @LocationId = @@Identity
   INSERT INTO dbo.MSSLocationUrlTemplates
      (LocationId, UrlTemplate, TemplateType)
   VALUES
      (@LocationId, @ConnectionUrlTemplate, @ConnectionUrlType)
   SELECT @LastError = @@ERROR
   IF (@LastError <> 0) Or (@@Rowcount != 1)
   BEGIN 
        ROLLBACK TRAN
        RETURN @LastError
   END
   INSERT INTO dbo.MSSLocationUrlTemplates
      (LocationId, UrlTemplate, TemplateType)
   VALUES
      (@LocationId, @MoreUrlTemplate, @MoreUrlType)
   SELECT @LastError = @@ERROR
   IF (@LastError <> 0) Or (@@Rowcount != 1)
   BEGIN 
        ROLLBACK TRAN
        RETURN @LastError
   END
   INSERT INTO dbo.MSSLocationAuthentication
      (LocationId, Type, Data)
   VALUES
      (@LocationId, @Type, @Data)
   SELECT @LastError = @@ERROR
   IF (@LastError <> 0) Or (@@Rowcount != 1)
   BEGIN 
        ROLLBACK TRAN
        RETURN @LastError
   END
   INSERT INTO dbo.MSSLocationXml
      (LocationId, Xml)
   VALUES
      (@LocationId, @LocationDescription)
   SELECT @LastError = @@ERROR
   IF (@LastError <> 0) Or (@@Rowcount != 1)
   BEGIN 
        ROLLBACK TRAN
        RETURN @LastError
   END
   EXEC @LastError = dbo.proc_MSS_UpdateCacheInformation
   SELECT @LastError = @@ERROR
   IF @LastError <> 0
   BEGIN 
        ROLLBACK TRAN
        RETURN @LastError
   END
COMMIT TRAN
RETURN 0
GO
CREATE PROCEDURE dbo.proc_MSS_PutLocationVisualisationOOB(
   @LocationId int,
   @VisualisationName nvarchar(60),
   @Xsl nvarchar(max),
   @Properties nvarchar(max),
   @SampleData nvarchar(max))
AS
SET NOCOUNT ON
DECLARE @LastError int
BEGIN TRAN
SELECT LocationId
FROM dbo.MSSLocationVisualisations
WHERE LocationId = @LocationId And VisualisationName = @VisualisationName
IF @@Rowcount = 0
BEGIN
    INSERT INTO dbo.MSSLocationVisualisations
       (LocationId, VisualisationName, Xsl, Properties, SampleData)
   VALUES
      (@LocationId,@VisualisationName, @Xsl, @Properties, @SampleData)
    SELECT @LastError = @@ERROR
    IF (@LastError <> 0)  Or (@@Rowcount <> 1)
    BEGIN
        ROLLBACK TRAN
        RETURN @LastError
    END
END
EXEC @LastError = dbo.proc_MSS_UpdateCacheInformation
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN 
    ROLLBACK TRAN
    RETURN @LastError
END
COMMIT TRAN
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryConditions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryConditions
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateContextConditions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateContextConditions
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryConditions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryConditions
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryActions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryActions
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryActions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryActions
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddQueryRule
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryRule
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryRulesForIds' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryRulesForIds
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryRulesForGroups' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryRulesForGroups
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetContextConditions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetContextConditions
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddResultSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddResultSource
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateResultSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateResultSource
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateResultSourceActiveValue' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateResultSourceActiveValue
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteResultSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteResultSource
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetResultSourceList' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetResultSourceList
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetResultSourceListWithDefault' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetResultSourceListWithDefault
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetResultSourceById' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetResultSourceById
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetResultSourceByName' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetResultSourceByName
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetDefaultResultSourceId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetDefaultResultSourceId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetDefaultResultSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetDefaultResultSource
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddOrUpdateDefaultResultSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddOrUpdateDefaultResultSource
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchProviderList' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchProviderList
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBestBetsForQueryRules' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBestBetsForQueryRules
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBestBetsEvaluationsForQueryRules' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBestBetsEvaluationsForQueryRules
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SaveImportMapList' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SaveImportMapList
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SaveImportMapList' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SaveImportMapList
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetUpdatedQueryParameterSpecifications' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetUpdatedQueryParameterSpecifications
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'function_MSS_GetOwnerHierarchyForIds') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.function_MSS_GetOwnerHierarchyForIds
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryConditionsTableType') DROP TYPE dbo.MSSQueryConditionsTableType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSContextConditionsTableType') DROP TYPE dbo.MSSContextConditionsTableType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSKeywordsTableType') DROP TYPE dbo.MSSKeywordsTableType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryActionsTableType') DROP TYPE dbo.MSSQueryActionsTableType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryTransformsTableType') DROP TYPE dbo.MSSQueryTransformsTableType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryPropertyExpressionsTableType') DROP TYPE dbo.MSSQueryPropertyExpressionsTableType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryParametersTableType') DROP TYPE dbo.MSSQueryParametersTableType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSImportMapTableType') DROP TYPE dbo.MSSImportMapTableType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryRuleBestBetMappingTableType') DROP TYPE dbo.MSSQueryRuleBestBetMappingTableType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryRuleIdsTableType') DROP TYPE dbo.MSSQueryRuleIdsTableType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQuerySegmentsTableType') DROP TYPE dbo.MSSQuerySegmentsTableType
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddUserSegment' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddUserSegment
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateUserSegment' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateUserSegment
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSUSerSegmentTermTableType') DROP TYPE dbo.MSSUSerSegmentTermTableType
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSOwnerIdsTableType') DROP TYPE dbo.MSSOwnerIdsTableType
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetResultSourceNamesByIds' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetResultSourceNamesByIds
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSResultSourceIdType') DROP TYPE dbo.MSSResultSourceIdType
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryConditionsTableType') CREATE TYPE dbo.MSSQueryConditionsTableType AS TABLE
(
    [Id] [uniqueidentifier] NOT NULL,
    [QueryRuleId] [uniqueidentifier] NOT NULL,
    [Type] [tinyint] NOT NULL,
    [Order] [tinyint] NOT NULL,
    [SubjectTermsOrigin] [tinyint] NOT NULL,
    [MatchingOptions] [tinyint] NOT NULL,
    [CreatedWithSimpleUI] [bit] NOT NULL,
    [Keyword_LCID] [int] NULL,
    [Keyword_ResourceStringName] [nvarchar] (64) NULL,
    [CommonQuery_SourceId] [uniqueidentifier] NULL,
    [CommonQuery_Threshold] [float] NULL,
    [CommonQuery_Additions] [nvarchar] (4000) NULL,
    [CommonlyClickedProperty_PropertyName] [nvarchar] (64) NULL,
    [CommonlyClickedProperty_PropertyValues] [nvarchar] (4000) NULL,
    [CommonlyClickedProperty_Threshold] [float] NULL,
    [RegularExpression_Pattern] [nvarchar] (512) NULL,
    [TaxonomyDictionary_DisplayName] [nvarchar] (256) NULL,
    [TaxonomyDictionary_TermStoreId] [uniqueidentifier] NULL,
    [TaxonomyDictionary_TermSetId] [uniqueidentifier] NULL,
    [TaxonomyDictionary_TermId] [uniqueidentifier] NULL,
    [TaxonomyDictionary_ServiceTermStoreId] [uniqueidentifier] NULL,
    [TaxonomyDictionary_SiteSubscriptionId] [uniqueidentifier] NULL,
    [TaxonomyDictionary_DictionaryId] [int] NULL
)
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSContextConditionsTableType') CREATE TYPE dbo.MSSContextConditionsTableType AS TABLE
(
    [Id] [uniqueidentifier] NOT NULL,
	[QueryRuleId] [uniqueidentifier] NOT NULL,
	[Order] [tinyint] NOT NULL,
    [Expression]  [nvarchar] (2048)        NULL,
    [ExpressionFields]  [nvarchar] (max)   NULL,
    [Type]              [tinyint]          NOT NULL,
    [ExtId1]            [uniqueidentifier] NULL,
    [ExtId2]            [uniqueidentifier] NULL,
    [ExtId3]            [uniqueidentifier] NULL
)
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSKeywordsTableType') CREATE TYPE dbo.MSSKeywordsTableType AS TABLE
(
    [QueryConditionId] [uniqueidentifier] NOT NULL,
    [Term] [nvarchar] (100)
)
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryActionsTableType') CREATE TYPE dbo.MSSQueryActionsTableType AS TABLE
(
  [Id] [uniqueidentifier] NOT NULL,
  [QueryRuleId] [uniqueidentifier] NOT NULL,
  [Type] [tinyint] NOT NULL,
  [Order] [tinyint] NOT NULL,
  [AlwaysShow] [bit] NOT NULL,
  [QueryTransformId] [uniqueidentifier] NULL,
  [ResultTitle] [nvarchar] (max) NULL,
  [ResultTitleUrl] [nvarchar] (2048) NULL,
  [GroupTemplateId] [nvarchar] (2048) NULL,
  [ItemTemplateId] [nvarchar] (2048) NULL,
  [Properties] [nvarchar] (max) NULL,
  [ResultTableType]  [nvarchar] (64) NULL,
  [ResultTitleResourceStringName] [nvarchar] (256) NULL,
  [EnableOnClickThroughOptions] [tinyint] NOT NULL,
  [LicenseRequired] [tinyint] NOT NULL
)
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryTransformsTableType') CREATE TYPE dbo.MSSQueryTransformsTableType AS TABLE
(
    [Id] [uniqueidentifier] NOT NULL,
    [ParentId] [uniqueidentifier] NULL,
    [SourceId] [uniqueidentifier] NULL,
    [QueryLanguage] [tinyint] NOT NULL DEFAULT(0),
    [QueryTemplate] [nvarchar] (2048) NULL,
    [Properties] [nvarchar] (max) NULL
)
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryPropertyExpressionsTableType') CREATE TYPE dbo.MSSQueryPropertyExpressionsTableType AS TABLE
(
    [Id] [uniqueidentifier] NOT NULL,
    [ParentId] [uniqueidentifier] NOT NULL,
    [PropertyName]      [nvarchar] (256)  NOT NULL,
    [Expression]        [nvarchar] (2048)  NOT NULL,
    [ExpressionFields]  [nvarchar] (max)   NULL,
    [Order] [tinyint] NOT NULL
) 
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryParametersTableType') CREATE TYPE dbo.MSSQueryParametersTableType AS TABLE
(
    [ParentId] [uniqueidentifier] NOT NULL,
    [ParameterName] [nvarchar] (256)  NOT NULL
) 
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSImportMapTableType') CREATE TYPE dbo.MSSImportMapTableType AS TABLE
(
	[OriginalId]       [uniqueidentifier] NOT NULL,
	[ImportedId]       [uniqueidentifier] NOT NULL,
    [RecordType]       [nvarchar] (16)    NOT NULL
) 
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryRuleBestBetMappingTableType') CREATE TYPE dbo.MSSQueryRuleBestBetMappingTableType AS TABLE
(
  [QueryRuleId] [uniqueidentifier] NOT NULL,
  [BestBetId] [uniqueidentifier] NOT NULL,
  [Order] [tinyint] NOT NULL
)
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryRuleIdsTableType') CREATE TYPE dbo.MSSQueryRuleIdsTableType AS TABLE
(
  [QueryRuleId] [uniqueidentifier] NOT NULL,
  [IsActive] [tinyint] NOT NULL,
  OwnerLevel tinyint NOT NULL
)
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQuerySegmentsTableType') CREATE TYPE dbo.MSSQuerySegmentsTableType AS TABLE
(
  [Segment]  [nvarchar] (100) NOT NULL,
  [MatchingOption] [tinyint] NOT NULL
)
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSResultSourceIdType') CREATE TYPE dbo.MSSResultSourceIdType AS TABLE
(
  [Id] [uniqueidentifier] NOT NULL
)
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSUSerSegmentTermTableType') CREATE TYPE dbo.MSSUSerSegmentTermTableType AS TABLE
(
  [UserSegmentId] [uniqueidentifier] NOT NULL,
  [TermId] [uniqueidentifier] NOT NULL
)
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSOwnerIdsTableType') CREATE TYPE dbo.MSSOwnerIdsTableType AS TABLE
(
  [OwnerId] [uniqueidentifier] NOT NULL
)
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'function_MSS_Level') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.function_MSS_Level
GO
CREATE FUNCTION dbo.function_MSS_Level 
(
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier
)
RETURNS int
AS
BEGIN
    IF @SiteId IS NOT NULL 
        RETURN 15
    ELSE IF @SiteCollectionId IS NOT NULL 
        RETURN 10
    ELSE IF @TenantId IS NOT NULL 
        RETURN 5
    RETURN 0 --SSA Case
END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'function_MSS_IsChildOf') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.function_MSS_IsChildOf
GO
CREATE FUNCTION dbo.function_MSS_IsChildOf
(
    @FarmId1 uniqueidentifier,
    @TenantId1 uniqueidentifier,
    @SiteCollectionId1 uniqueidentifier,
    @SiteId1 uniqueidentifier,
    @FarmId2 uniqueidentifier,
    @TenantId2 uniqueidentifier,
    @SiteCollectionId2 uniqueidentifier,
    @SiteId2 uniqueidentifier,
    @StrictEquality bit                 --if 1, will only return true if the owners are the same.
)
RETURNS bit
AS
BEGIN
    IF (@StrictEquality = 1)
        IF ((@SiteId1 = @SiteId2) OR (@SiteId1 is null and @SiteId2 is null)) AND 
            ((@SiteCollectionId1 = @SiteCollectionId2) OR (@SiteCollectionId1 is null and @SiteCollectionId2 is null))  AND 
            ((@TenantId1 = @TenantId2) OR (@TenantId1 is null and @TenantId2 is null)) AND 
            ((@FarmId1 = @FarmId2) OR (@FarmId1 is null and @FarmId2 is null)
        ) --Exact same owner                           
            RETURN 1                                   
        ELSE
            RETURN 0
    DECLARE @Level2 int
    EXEC @Level2 = function_MSS_Level @FarmId2, @TenantId2, @SiteCollectionId2,	@SiteId2
    --If the objects are in the same hierarchy then they will have matching LowestNonNullLevel.
    RETURN CASE
        WHEN @Level2 = 15 THEN CASE WHEN ((@SiteId1 = @SiteId2) OR (@SiteId1 is null and @SiteId2 is null)) AND
                                           ((@FarmId1 = @FarmId2) OR (@FarmId1 is null and @FarmId2 is null)) THEN 1 ELSE 0 END
        WHEN @Level2 = 10 THEN CASE WHEN ((@SiteCollectionId1 = @SiteCollectionId2) OR (@SiteCollectionId1 is null and @SiteCollectionId2 is null)) AND 
                                            ((@FarmId1 = @FarmId2) OR (@FarmId1 is null and @FarmId2 is null)) THEN 1 ELSE 0 END
        WHEN @Level2 = 5  THEN CASE WHEN ((@TenantId1 = @TenantId2) OR (@TenantId1 is null and @TenantId2 is null)) AND
                                            ((@FarmId1 = @FarmId2) OR (@FarmId1 is null and @FarmId2 is null)) THEN 1 ELSE 0 END
        WHEN @Level2 = 0  THEN 1
        ELSE 0
    END
END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'function_MSS_IsRowInRange') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.function_MSS_IsRowInRange
GO
CREATE FUNCTION dbo.function_MSS_IsRowInRange
(
    @RowNumber int, --First row has number 1
    @Length    int, --Zero means an infinite range.
    @Offset    int  --Zero based    
)
RETURNS bit
AS
BEGIN
    DECLARE @Result bit
    SET @Result = 0
    IF @Length = 0 AND @Offset = 0 --No range defined.
    BEGIN
        SET @Result = 1  
    END 
    ELSE IF @Length > 0 AND @Offset > 0
    BEGIN
        IF (@RowNumber-1) >= @Offset AND (@RowNumber-1) <= (@Offset+@Length)
            SET @Result = 1 
        ELSE
            SET @Result = 0
    END
    ELSE IF @Length = 0 AND @Offset > 0
    BEGIN
        IF (@RowNumber-1) >= @Offset
            SET @Result = 1 
        ELSE
            SET @Result = 0
    END
    ELSE IF @Length > 0 AND @Offset = 0
    BEGIN
        IF @RowNumber <= @Length
            SET @Result = 1 
        ELSE
            SET @Result = 0
    END
    RETURN @Result
END
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'function_MSS_EnforceSourceConstraints') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.function_MSS_EnforceSourceConstraints
GO
CREATE FUNCTION dbo.function_MSS_EnforceSourceConstraints(
     @Id                    uniqueidentifier                     ,
     @BuiltIn               bit                                  ,
     @Name                  nvarchar         (64) ,
     @ProviderId            uniqueidentifier
) RETURNS VARCHAR(30)
AS
BEGIN
    --Enforces "Simulated" foreign key on MSSSources.ProviderId -> MSSProviders.Id
    IF NOT EXISTS(SELECT * FROM dbo.MSSProviders WHERE Id = @ProviderId)
    BEGIN
        RETURN 'Search.ForeignKeyViolation'
    END
    RETURN ''
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteResultSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteResultSource
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteResultSource(
     @Name         nvarchar         (64) ,  
     @FarmId                uniqueidentifier,
     @TenantId              uniqueidentifier,
     @SiteCollectionId      uniqueidentifier,
     @SiteId                uniqueidentifier
) AS
    SET NOCOUNT ON
    set xact_abort on
    begin transaction
    DECLARE @OwnerId uniqueidentifier 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId OUTPUT
    IF @OwnerId is null 
    BEGIN 
        rollback transaction
        RETURN 0
    END
    declare @Sources table (Id uniqueidentifier)
    DELETE dbo.MSSSources
    output deleted.Id into @Sources
    WHERE Name = @Name AND OwnerId = @OwnerId
    insert into MSSDeletedSources
    select Id, @OwnerId, GETUTCDATE() from @Sources 
    declare @QueryTransforms table (Id uniqueidentifier)
    delete MSSQueryTransforms
    output deleted.Id into @QueryTransforms
    where ParentId in
    (select Id from @Sources)
    delete MSSQueryPropertyExpressions
    where ParentId in
    (select Id from @QueryTransforms)
    if exists (
        select 1 from MSSQueryParameters
        where ParentId in (select Id from @QueryTransforms))
    begin
        delete MSSQueryParameters
        from MSSQueryParameters
        where ParentId in
        (select Id from @QueryTransforms)
        exec proc_MSS_UpdateQueryParametersTimestampForOwner @OwnerId
    end
    if exists (select 1 from MSSDefaultSources where SourceId in (select Id from @Sources))
    begin
        if exists (select 1 from MSSModifiedDefaultSources where OwnerId = @OwnerId)
        begin
            update MSSModifiedDefaultSources set LastModified = GETUTCDATE()
            where OwnerId = @OwnerId
        end
        else
        begin
            insert into MSSModifiedDefaultSources values (@OwnerId, GETUTCDATE())
        end
        delete MSSDefaultSources
        from MSSDefaultSources
        where SourceId in
        (select Id from @Sources)
    end
    delete MSSImportMap where ImportedId in (select Id from @Sources)
    exec proc_MSS_CheckIfOwnerIsConfigured @OwnerId
    commit transaction
    RETURN 1
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetResultSourceList' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetResultSourceList
GO
CREATE PROCEDURE dbo.proc_MSS_GetResultSourceList(
     @IncludeHigherLevel             bit             ,   
     @Offset                         int             ,  
     @MaximumNumberOfObjectsToReturn int             ,  
     @IncludeLowerLevels             bit             ,  
     @IncludeInactive                bit             ,
     @FarmId                         uniqueidentifier,
     @TenantId                       uniqueidentifier, 
     @SiteCollectionId               uniqueidentifier,
     @SiteId                         uniqueidentifier
) AS
SET NOCOUNT ON;
    declare @SourceIds table (Id uniqueidentifier, FarmId uniqueidentifier, TenantId uniqueidentifier, SiteCollectionId uniqueidentifier, SiteId uniqueidentifier, HasPermissionToReadAuthInfoData bit, DisableInheritance bit)
    declare @IncludeLevels tinyint
    set @IncludeLevels = 
        case 
            when @IncludeHigherLevel = 0 then 0
            else 2 | 4 | 8 | 16
        end
    if @IncludeLowerLevels = 1
        set @IncludeLevels = @IncludeLevels | 32
	;with Owners(Id)
	as
	(
		select Id from function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
	),
    Sources AS
    (
        SELECT 
            MSSSources.Id as Id,  
            MSSOwners.FarmId,
            MSSOwners.TenantId,
            MSSOwners.SiteCollectionId,
            MSSOwners.SiteId, 
            ROW_NUMBER() OVER(ORDER BY Name ASC) AS RowNumber,
            MSSOwners.DisableInheritance
        FROM MSSSources inner join Owners o 
            on MSSSources.OwnerId = o.Id
        inner join MSSOwners 
            on MSSSources.OwnerId = MSSOwners.Id
    )
    insert into @SourceIds
    SELECT
        Id,
        FarmId,
        TenantId,
        SiteCollectionId,
        SiteId,
        dbo.function_MSS_IsChildOf(@FarmId, @TenantId, @SiteCollectionId, @SiteId, FarmId, TenantId, SiteCollectionId, SiteId, 1) AS HasPermissionToReadAuthInfoData,
        DisableInheritance
    FROM Sources WHERE
        dbo.function_MSS_IsRowInRange(RowNumber, @MaximumNumberOfObjectsToReturn, @Offset) = 1
    select Id, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSOwners
    where Id in (select Id from function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels))
    SELECT 
        s.Id                   ,
        s.Active               ,
        s.AuthInfoType         ,
        ids.HasPermissionToReadAuthInfoData,
        CASE WHEN ids.HasPermissionToReadAuthInfoData = 1 THEN s.AuthInfoData ELSE NULL END AS AuthInfoData,
        s.BuiltIn              ,
        s.ConnectionTimeout    ,
        s.ConnectionUrlTemplate,
        s.CreatedDate          ,
        s.Description          ,
        s.IndexOffset          ,
        s.LastModifiedDate     ,
        s.MaximumResponseLength,
        s.Name                 ,
        s.ProviderId           ,
        ids.FarmId             ,
        ids.TenantId           ,
        ids.SiteCollectionId   ,
        ids.SiteId             ,
        ids.DisableInheritance
    FROM MSSSources s
    inner join @SourceIds ids
    on s.Id = ids.Id
    WHERE @IncludeInactive = 1 OR s.Active = 1
    select  qt.Id
            ,qt.SourceId
            ,qt.QueryLanguage
            ,qt.QueryTemplate
            ,qt.Properties
            ,qt.IsSystem
            ,qt.ParentId
            ,qt.ParentType
            ,qt.OwnerId
    from dbo.MSSQueryTransforms qt
    inner join @SourceIds ids
    on qt.ParentId = ids.Id
    select  qex.Id
            ,qex.ParentId
            ,qex.PropertyName
            ,qex.Expression
            ,qex.ExpressionFields
    from dbo.MSSQueryPropertyExpressions qex
    inner join dbo.MSSQueryTransforms qt
    on qex.ParentId = qt.Id
    inner join @SourceIds ids
    on qt.ParentId = ids.Id
    order by qex.ParentId, qex.[Order]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetResultSourceListWithDefault' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetResultSourceListWithDefault
GO
CREATE PROCEDURE dbo.proc_MSS_GetResultSourceListWithDefault(
    @IncludeHigherLevel             bit             ,   
    @Offset                         int             ,  
    @MaximumNumberOfObjectsToReturn int             ,  
    @IncludeLowerLevels             bit             ,  
    @IncludeInactive                bit             ,
    @FarmId                         uniqueidentifier,
    @TenantId                       uniqueidentifier, 
    @SiteCollectionId               uniqueidentifier,
    @SiteId                         uniqueidentifier
) AS
SET NOCOUNT ON;
    EXEC proc_MSS_GetResultSourceList @IncludeHigherLevel, @Offset, @MaximumNumberOfObjectsToReturn, @IncludeLowerLevels, @IncludeInactive, @FarmId, @TenantId, @SiteCollectionId, @SiteId
    EXEC proc_MSS_GetDefaultResultSource @FarmId, @TenantId, @SiteCollectionId, @SiteId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchProviderList' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchProviderList
GO
CREATE PROCEDURE dbo.proc_MSS_GetSearchProviderList AS
SET NOCOUNT ON;
    SELECT * FROM MSSProviders
    ORDER BY DisplayName ASC
GO
CREATE PROCEDURE dbo.proc_MSS_AddResultSource(
     @Id                    uniqueidentifier                           ,
     @Active                bit                                        ,  
     @AuthInfoType          tinyint                                    ,  
     @AuthInfoData          nvarchar         (max)                     ,  
     @BuiltIn               bit                                        ,  
     @ConnectionTimeout     int                                        ,  
     @ConnectionUrlTemplate nvarchar         (max)                     ,  
     @CreatedDate           datetime                                   ,  
     @Description           nvarchar         (1024),  
     @IndexOffset           int                                        ,
     @LastModifiedDate      datetime                                   ,  
     @MaximumResponseLength int                                        ,  
     @Name                  nvarchar         (64)       ,
     @ProviderId            uniqueidentifier,
     @QueryTransforms       dbo.MSSQueryTransformsTableType READONLY,
     @QueryPropertyExpressions dbo.MSSQueryPropertyExpressionsTableType READONLY,
     @QueryParameters       dbo.MSSQueryParametersTableType READONLY,
     @FarmId                uniqueidentifier,
     @TenantId              uniqueidentifier,
     @SiteCollectionId      uniqueidentifier,
     @SiteId                uniqueidentifier
) AS
    SET NOCOUNT ON
    set xact_abort on
    begin transaction
    DECLARE @ErrorCode VARCHAR(30)
    DECLARE @OwnerId uniqueidentifier 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId OUTPUT
    IF @OwnerId is null 
    BEGIN 
        rollback transaction
        RAISERROR ('Search.ConcurrencyConflict', 16 , 0) 
        RETURN 
    END
    SET @ErrorCode = dbo.function_MSS_EnforceSourceConstraints(
         '00000000-0000-0000-0000-000000000000'   , --The id for the source has not been generated yet
         @BuiltIn     ,
         @Name        ,
         @ProviderId
     )
     IF @ErrorCode != ''
     BEGIN
        rollback transaction
        RAISERROR (@ErrorCode, 16 , 0)
        RETURN
     END
    --Table to keep the inserted id.
    DECLARE @InsertedIds TABLE (Id UNIQUEIDENTIFIER, OwnerId UNIQUEIDENTIFIER)
    INSERT INTO dbo.MSSSources(
        Id,
        Active               ,
        AuthInfoType         ,
        AuthInfoData         ,
        BuiltIn              ,
        ConnectionTimeout    ,
        ConnectionUrlTemplate,
        CreatedDate          ,
        Description          ,
        IndexOffset          ,
        LastModifiedDate     ,
        MaximumResponseLength,
        Name                 ,
        ProviderId           ,
        OwnerId
        )
    OUTPUT INSERTED.Id, inserted.OwnerId INTO @InsertedIds --We have to return the generated primary key.
    VALUES(
        @Id,
        @Active               ,
        @AuthInfoType         ,
        @AuthInfoData         ,
        @BuiltIn              ,
        @ConnectionTimeout    ,
        @ConnectionUrlTemplate,
        @CreatedDate          ,
        @Description          ,
        @IndexOffset          ,
        @LastModifiedDate     ,
        @MaximumResponseLength,
        @Name                 ,
        @ProviderId           ,
        @OwnerId
        )
    insert into dbo.MSSQueryTransforms
    (
        [Id],
        [ParentId],
        [ParentType],
        [SourceId],
        [QueryLanguage],
        [QueryTemplate],
        [Properties],
        [OwnerId]
    )
    select  
        s.Id,
        s.ParentId,
		2,
        s.SourceId,
        s.QueryLanguage,
        s.QueryTemplate,
        s.Properties,
        ids.OwnerId
    from @QueryTransforms as s
    inner join @InsertedIds ids
    on s.ParentId = ids.Id
    insert into dbo.MSSQueryPropertyExpressions
    (
        [Id],
        [ParentId],
        [PropertyName],
        [Expression],
        [ExpressionFields],
        [Order]
    )
    select  
        s.Id,
        s.ParentId,
        s.PropertyName,
        s.Expression,
        s.ExpressionFields,
        s.[Order]
    from @QueryPropertyExpressions as s
    if exists (select 1 from @QueryParameters)
    begin
        insert into dbo.MSSQueryParameters
        (
            [OwnerId],
            [ParentId],
            [ParameterName]
        )
        select  
            @OwnerId,
            s.ParentId,
            s.ParameterName
        from @QueryParameters as s
        exec proc_MSS_UpdateQueryParametersTimestampForOwner @OwnerId
    end
    SELECT @Id = Id FROM @InsertedIds
    exec proc_MSS_MarkOwnerAsConfigured @OwnerId
    commit transaction
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateResultSource(
     @Id                    uniqueidentifier                           ,
     @Active                bit                                        ,  
     @AuthInfoType          tinyint                                    ,  
     @AuthInfoData          nvarchar         (max)                     ,  
     @BuiltIn               bit                                        ,  
     @ConnectionTimeout     int                                        ,  
     @ConnectionUrlTemplate nvarchar         (max)                     ,  
     @CreatedDate           datetime                                   ,  
     @Description           nvarchar         (1024),  
     @IndexOffset           int                                        ,
     @LastModifiedDate      datetime                                   ,  
     @MaximumResponseLength int                                        ,  
     @Name                  nvarchar         (64)       ,  
     @ProviderId            uniqueidentifier                           ,
     @QueryTransforms       dbo.MSSQueryTransformsTableType READONLY,
     @QueryPropertyExpressions dbo.MSSQueryPropertyExpressionsTableType READONLY,
     @QueryParameters       dbo.MSSQueryParametersTableType READONLY,
     @FarmId                uniqueidentifier,
     @TenantId              uniqueidentifier,
     @SiteCollectionId      uniqueidentifier,
     @SiteId                uniqueidentifier
) AS
    SET NOCOUNT ON
    DECLARE @ErrorCode VARCHAR(30)
    SET @ErrorCode = dbo.function_MSS_EnforceSourceConstraints(
         @Id          ,
         @BuiltIn     ,
         @Name        ,
         @ProviderId
     )
     IF @ErrorCode != ''
     BEGIN
        RAISERROR (@ErrorCode, 16 , 0)
        RETURN
     END
    --Ensures that the source can only be commited if it has not changed from the last time it was read.
    IF NOT EXISTS (SELECT * FROM MSSSources 
                   WHERE Id = @Id AND LastModifiedDate = @LastModifiedDate)
    BEGIN
        RAISERROR('Search.ConcurrencyConflict', 16, 0)
        RETURN
    END
    set xact_abort on
    begin transaction
    DECLARE @OwnerId uniqueidentifier 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId OUTPUT
    IF @OwnerId is null 
    BEGIN 
        rollback transaction
        RETURN 0
    END
    UPDATE MSSSources SET
        Active                = @Active               ,
        AuthInfoType          = @AuthInfoType         ,
        AuthInfoData          = @AuthInfoData         ,
        BuiltIn               = @BuiltIn              ,
        ConnectionTimeout     = @ConnectionTimeout    ,
        ConnectionUrlTemplate = @ConnectionUrlTemplate,
        CreatedDate           = @CreatedDate          ,
        Description           = @Description          ,
        IndexOffset           = @IndexOffset          ,
        LastModifiedDate      = GETUTCDATE()          ,
        MaximumResponseLength = @MaximumResponseLength,
        Name                  = @Name                 ,
        ProviderId            = @ProviderId
    FROM MSSSources 
    WHERE MSSSources.Id = @Id AND MSSSources.OwnerId = @OwnerId
    merge MSSQueryTransforms as target
    using @QueryTransforms as source
    on target.Id = source.Id
    when matched then
        update set
            SourceId                                 = source.SourceId,
            QueryLanguage                            = source.QueryLanguage,
            QueryTemplate                            = source.QueryTemplate,
            Properties                               = source.Properties
    when not matched by target then
        insert
        (
            [Id],
            [ParentId],
            [ParentType],
            [SourceId],
            [QueryLanguage],
            [QueryTemplate],
            [Properties]
        )
        values 
        (
            source.Id,
            source.ParentId,
            2,
            source.SourceId,
            source.QueryLanguage,
            source.QueryTemplate,
            source.Properties
        )
    when not matched by source and target.ParentId = @Id and target.ParentType = 2 then
        delete
    ;
    delete dbo.MSSQueryPropertyExpressions
    from dbo.MSSQueryPropertyExpressions
    where Id in 
    (select Id from @QueryPropertyExpressions)
    insert into dbo.MSSQueryPropertyExpressions
    (
        [Id],
        [ParentId],
        [PropertyName],
        [Expression],
        [ExpressionFields],
        [Order]
    )
    select  
        s.Id,
        s.ParentId,
        s.PropertyName,
        s.Expression,
        s.ExpressionFields,
        s.[Order]
    from @QueryPropertyExpressions as s
    delete dbo.MSSQueryParameters
    from dbo.MSSQueryParameters
    where ParentId in 
    (select ParentId from @QueryParameters)
    if @@ROWCOUNT != 0 
        exec proc_MSS_UpdateQueryParametersTimestampForOwner @OwnerId
    insert into dbo.MSSQueryParameters
    (
        [OwnerId],
        [ParentId],
        [ParameterName]
    )
    select  
        @OwnerId,
        s.ParentId,
        s.ParameterName
    from @QueryParameters as s
    if @@ROWCOUNT != 0 
        exec proc_MSS_UpdateQueryParametersTimestampForOwner @OwnerId
    SELECT MSSSources.*, SiteId , SiteCollectionId , TenantId , FarmId  
    FROM  MSSSources inner join MSSOwners
    ON MSSSources.OwnerId = MSSOwners.Id
    WHERE MSSSources.Id = @Id
    AND MSSSources.OwnerId = @OwnerId
    commit transaction
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateResultSourceActiveValue' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateResultSourceActiveValue
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateResultSourceActiveValue(
     @Id               uniqueidentifier,
     @Active           bit             ,
     @FarmId           uniqueidentifier,
     @TenantId         uniqueidentifier,
     @SiteCollectionId uniqueidentifier,
     @SiteId           uniqueidentifier
) AS
    SET NOCOUNT ON
    DECLARE @OwnerId uniqueidentifier
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId OUTPUT
    IF @OwnerId is null
    BEGIN
        RETURN 0;
    END
    UPDATE MSSSources SET
        Active           = @Active     ,
        LastModifiedDate = GETUTCDATE()
    FROM MSSSources
    WHERE Id = @Id AND OwnerId = @OwnerId
    SELECT
        Id,
        LastModifiedDate
    FROM MSSSources
    WHERE Id = @Id AND OwnerId = @OwnerId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetResultSourceById' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetResultSourceById
GO
CREATE PROCEDURE dbo.proc_MSS_GetResultSourceById(
     @FarmId uniqueidentifier,
     @TenantId uniqueidentifier, 
     @SiteCollectionId uniqueidentifier,
     @SiteId uniqueidentifier,
     @Id uniqueidentifier
) AS
SET NOCOUNT ON;
   SELECT TOP 1 
        MSSSources.Id        ,
        Active               ,
        AuthInfoType         ,
        dbo.function_MSS_IsChildOf(@FarmId, @TenantId, @SiteCollectionId, @SiteId, FarmId, TenantId, SiteCollectionId, SiteId, 1) AS HasPermissionToReadAuthInfoData,
        CASE WHEN dbo.function_MSS_IsChildOf(@FarmId, @TenantId, @SiteCollectionId, @SiteId, FarmId, TenantId, SiteCollectionId, SiteId, 1) = 1 THEN AuthInfoData ELSE NULL END AS AuthInfoData,
        BuiltIn              ,
        ConnectionTimeout    ,
        ConnectionUrlTemplate,
        CreatedDate          ,
        Description          ,
        IndexOffset          ,
        LastModifiedDate     ,
        MaximumResponseLength,
        Name                 ,
        ProviderId           ,
        FarmId               ,
        TenantId             ,
        SiteCollectionId     ,
        SiteId               ,
        DisableInheritance
    FROM MSSSources INNER JOIN MSSOwners ON MSSSources.OwnerId = MSSOwners.Id
    WHERE 
        dbo.function_MSS_IsChildOf(@FarmId, @TenantId, @SiteCollectionId, @SiteId, FarmId, TenantId, SiteCollectionId, SiteId, 0) = 1 AND 
        @Id = MSSSources.Id
    ORDER BY (CASE WHEN SiteId IS NULL THEN 1 ELSE 0 END), 
             (CASE WHEN SiteCollectionId IS NULL THEN 1 ELSE 0 END),
             (CASE WHEN TenantId IS NULL THEN 1 ELSE 0 END),
              Name
    select  qt.Id
            ,qt.SourceId
            ,qt.QueryLanguage
            ,qt.QueryTemplate
            ,qt.Properties
            ,qt.IsSystem
            ,qt.ParentId
            ,qt.ParentType
            ,qt.OwnerId
    from dbo.MSSQueryTransforms qt
    where ParentId in
    (
    select top 1 MSSSources.Id
        FROM MSSSources INNER JOIN MSSOwners ON MSSSources.OwnerId = MSSOwners.Id
        WHERE 
            dbo.function_MSS_IsChildOf(@FarmId, @TenantId, @SiteCollectionId, @SiteId, FarmId, TenantId, SiteCollectionId, SiteId, 0) = 1 AND 
            @Id = MSSSources.Id
        ORDER BY (CASE WHEN SiteId IS NULL THEN 1 ELSE 0 END), 
                 (CASE WHEN SiteCollectionId IS NULL THEN 1 ELSE 0 END),
                 (CASE WHEN TenantId IS NULL THEN 1 ELSE 0 END),
                  Name
    )
    select  qex.Id
            ,qex.ParentId
            ,qex.PropertyName
            ,qex.Expression
            ,qex.ExpressionFields
    from dbo.MSSQueryPropertyExpressions qex
    inner join dbo.MSSQueryTransforms qt
    on qex.ParentId = qt.Id
    where qt.ParentId in
    (
    select top 1 MSSSources.Id
        FROM MSSSources INNER JOIN MSSOwners ON MSSSources.OwnerId = MSSOwners.Id
        WHERE 
            dbo.function_MSS_IsChildOf(@FarmId, @TenantId, @SiteCollectionId, @SiteId, FarmId, TenantId, SiteCollectionId, SiteId, 0) = 1 AND 
            @Id = MSSSources.Id
        ORDER BY (CASE WHEN SiteId IS NULL THEN 1 ELSE 0 END), 
                 (CASE WHEN SiteCollectionId IS NULL THEN 1 ELSE 0 END),
                 (CASE WHEN TenantId IS NULL THEN 1 ELSE 0 END),
                  Name
    )
    order by qex.ParentId, qex.[Order]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetResultSourceByName' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetResultSourceByName
GO
CREATE PROCEDURE dbo.proc_MSS_GetResultSourceByName(
     @FarmId uniqueidentifier,
     @TenantId uniqueidentifier, 
     @SiteCollectionId uniqueidentifier,
     @SiteId uniqueidentifier,
     @Name nvarchar (64)
) AS
SET NOCOUNT ON;
   SELECT TOP 1 
        MSSSources.Id        ,
        Active               ,
        AuthInfoType         ,
        dbo.function_MSS_IsChildOf(@FarmId, @TenantId, @SiteCollectionId, @SiteId, FarmId, TenantId, SiteCollectionId, SiteId, 1) AS HasPermissionToReadAuthInfoData,
        CASE WHEN dbo.function_MSS_IsChildOf(@FarmId, @TenantId, @SiteCollectionId, @SiteId, FarmId, TenantId, SiteCollectionId, SiteId, 1) = 1 THEN AuthInfoData ELSE NULL END AS AuthInfoData,
        BuiltIn              ,
        ConnectionTimeout    ,
        ConnectionUrlTemplate,
        CreatedDate          ,
        Description          ,
        IndexOffset          ,
        LastModifiedDate     ,
        MaximumResponseLength,
        Name                 ,
        ProviderId           ,
        FarmId               ,
        TenantId             ,
        SiteCollectionId     ,
        SiteId               ,
        DisableInheritance
    FROM MSSSources INNER JOIN MSSOwners ON MSSSources.OwnerId = MSSOwners.Id
    WHERE 
        dbo.function_MSS_IsChildOf(@FarmId, @TenantId, @SiteCollectionId, @SiteId, FarmId, TenantId, SiteCollectionId, SiteId, 0) = 1 AND
        @Name = Name
    ORDER BY (CASE WHEN SiteId IS NULL THEN 1 ELSE 0 END), 
             (CASE WHEN SiteCollectionId IS NULL THEN 1 ELSE 0 END),
             (CASE WHEN TenantId IS NULL THEN 1 ELSE 0 END),
              Name
    select  qt.Id
            ,qt.SourceId
            ,qt.QueryLanguage
            ,qt.QueryTemplate
            ,qt.Properties
            ,qt.IsSystem
            ,qt.ParentId
            ,qt.ParentType
            ,qt.OwnerId
    from dbo.MSSQueryTransforms qt
    where ParentId in
    (
    select top 1 MSSSources.Id
        FROM MSSSources INNER JOIN MSSOwners ON MSSSources.OwnerId = MSSOwners.Id
        WHERE 
            dbo.function_MSS_IsChildOf(@FarmId, @TenantId, @SiteCollectionId, @SiteId, FarmId, TenantId, SiteCollectionId, SiteId, 0) = 1 AND 
            @Name = Name
        ORDER BY (CASE WHEN SiteId IS NULL THEN 1 ELSE 0 END), 
                 (CASE WHEN SiteCollectionId IS NULL THEN 1 ELSE 0 END),
                 (CASE WHEN TenantId IS NULL THEN 1 ELSE 0 END),
                  Name
    )
    select  qex.Id
            ,qex.ParentId
            ,qex.PropertyName
            ,qex.Expression
            ,qex.ExpressionFields
    from dbo.MSSQueryPropertyExpressions qex
    inner join dbo.MSSQueryTransforms qt
    on qex.ParentId = qt.Id
    where qt.ParentId in
    (
    select top 1 MSSSources.Id
        FROM MSSSources INNER JOIN MSSOwners ON MSSSources.OwnerId = MSSOwners.Id
        WHERE 
            dbo.function_MSS_IsChildOf(@FarmId, @TenantId, @SiteCollectionId, @SiteId, FarmId, TenantId, SiteCollectionId, SiteId, 0) = 1 AND 
            @Name = Name
        ORDER BY (CASE WHEN SiteId IS NULL THEN 1 ELSE 0 END), 
                 (CASE WHEN SiteCollectionId IS NULL THEN 1 ELSE 0 END),
                 (CASE WHEN TenantId IS NULL THEN 1 ELSE 0 END),
                  Name
    )
    order by qex.ParentId, qex.[Order]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetResultSourceNamesByIds' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetResultSourceNamesByIds
GO
CREATE PROCEDURE dbo.proc_MSS_GetResultSourceNamesByIds
(
    @Ids dbo.MSSResultSourceIdType READONLY
)
AS
SET NOCOUNT ON;
    SELECT
        Id,
        Name
    FROM MSSSources
    WHERE 
        Id in (SELECT Id FROM @Ids)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetDefaultResultSourceId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetDefaultResultSourceId
GO
CREATE PROCEDURE dbo.proc_MSS_GetDefaultResultSourceId
(
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier,
    @DefaultSourceId uniqueidentifier OUTPUT
)
AS
SET NOCOUNT ON;
    SET @DefaultSourceId = NULL
    DECLARE @ownerId uniqueidentifier
    -- find out if given owner is a site and check if there is a default source set of it?
    IF @SiteId IS NOT NULL
    BEGIN
        EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 0, @ownerId OUTPUT
        IF @ownerId IS NOT NULL
            SELECT @DefaultSourceId = SourceId FROM MSSDefaultSources WHERE OwnerId = @ownerId
    END
    -- find out if given owner is a site collection and check if there is a default source set of it (if no default source is already found)?
    IF @DefaultSourceId IS NULL AND @SiteCollectionId IS NOT NULL
    BEGIN
        EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, NULL, 0, @ownerId OUTPUT
        IF @ownerId IS NOT NULL
            SELECT @DefaultSourceId = SourceId FROM MSSDefaultSources WHERE OwnerId = @ownerId
    END
    -- find out if given owner is a tenant and check if there is a default source set of it (if no default source is already found)?
    IF @DefaultSourceId IS NULL AND @TenantId IS NOT NULL
    BEGIN
        EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, NULL, NULL, 0, @ownerId OUTPUT
        IF @ownerId IS NOT NULL
            SELECT @DefaultSourceId = SourceId FROM MSSDefaultSources WHERE OwnerId = @ownerId
    END
    -- find out if given owner is SSA and check if there is a default source set of it (if no default source is already found)?
    IF @DefaultSourceId IS NULL
    BEGIN
        EXEC proc_MSS_FindOrCreateOwner NULL, NULL, NULL, NULL, 0, @ownerId OUTPUT
        IF @ownerId IS NOT NULL
            SELECT @DefaultSourceId = SourceId FROM MSSDefaultSources WHERE OwnerId = @ownerId
    END
    -- If there is no default source, use Local SharePoint Results as default source
    IF @DefaultSourceId IS NULL
        SET @DefaultSourceId = '8413CD39-2156-4E00-B54D-11EFD9ABDB89'
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetDefaultResultSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetDefaultResultSource
GO
CREATE PROCEDURE dbo.proc_MSS_GetDefaultResultSource
(
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier
)
AS
SET NOCOUNT ON;
    DECLARE @defaultSourceId uniqueidentifier
    EXEC proc_MSS_GetDefaultResultSourceId @FarmId, @TenantId, @SiteCollectionId, @SiteId, @defaultSourceId OUTPUT
    EXEC proc_MSS_GetResultSourceById @FarmId, @TenantId, @SiteCollectionId, @SiteId, @defaultSourceId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddOrUpdateDefaultResultSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddOrUpdateDefaultResultSource
GO
CREATE PROCEDURE dbo.proc_MSS_AddOrUpdateDefaultResultSource
(
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier, 
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier,
    @Id uniqueidentifier    -- SourceId
)
AS
    SET NOCOUNT ON;
    -- find if the given source is visible to the given owner?
    IF NOT EXISTS (SELECT * FROM MSSSources INNER JOIN MSSOwners ON MSSSources.OwnerId = MSSOwners.Id WHERE MSSSources.Id = @Id AND dbo.function_MSS_IsChildOf(@FarmId, @TenantId, @SiteCollectionId, @SiteId, FarmId, TenantId, SiteCollectionId, SiteId, 0) = 1)
    BEGIN
        RAISERROR('Search.InvalidDefaultSource', 16, 0)
        RETURN
    END
    set xact_abort on
    begin transaction
    -- find owner id
    DECLARE @ownerId uniqueidentifier
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @ownerId OUTPUT
    -- find if there is a old default source set in MSSDefaultSources or not? if yes, update; else add
    DECLARE @oldDefaultSourceId uniqueidentifier
    SELECT @oldDefaultSourceId = SourceId FROM MSSDefaultSources WHERE OwnerId = @ownerId
    IF @oldDefaultSourceId IS NULL
    BEGIN
        EXEC proc_MSS_GetDefaultResultSourceId @FarmId, @TenantId, @SiteCollectionId, @SiteId, @oldDefaultSourceId OUTPUT
        INSERT INTO MSSDefaultSources(OwnerId, SourceId) VALUES (@ownerId, @Id)
        exec proc_MSS_MarkOwnerAsConfigured @OwnerId
    END
    ELSE
    BEGIN
        UPDATE MSSDefaultSources SET SourceId = @Id WHERE OwnerId = @ownerId
        exec proc_MSS_MarkOwnerAsConfigured @OwnerId
    END
    if exists (select 1 from MSSModifiedDefaultSources where OwnerId = @ownerId)
    begin
        update MSSModifiedDefaultSources set LastModified = GETUTCDATE()
        where OwnerId = @ownerId
    end
    else
    begin
        insert into MSSModifiedDefaultSources values (@ownerId, GETUTCDATE())
    end
    EXEC proc_MSS_GetResultSourceById @FarmId, @TenantId, @SiteCollectionId, @SiteId, @oldDefaultSourceId
    commit transaction
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteDefaultResultSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteDefaultResultSource
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteDefaultResultSource(
     @FarmId                uniqueidentifier,
     @TenantId              uniqueidentifier,
     @SiteCollectionId      uniqueidentifier,
     @SiteId                uniqueidentifier
) AS
    SET NOCOUNT ON
    set xact_abort on
    begin transaction
    DECLARE @OwnerId uniqueidentifier 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId OUTPUT
    IF @OwnerId is null 
    BEGIN 
        rollback transaction
        RETURN 0
    END
    if exists (select 1 from MSSDefaultSources where OwnerId = @OwnerId)
    begin
        if exists (select 1 from MSSModifiedDefaultSources where OwnerId = @OwnerId)
        begin
            update MSSModifiedDefaultSources set LastModified = GETUTCDATE() where OwnerId = @OwnerId
        end
        else
        begin
            insert into MSSModifiedDefaultSources values (@OwnerId, GETUTCDATE())
        end
        delete MSSDefaultSources where OwnerId = @OwnerId
    end
    commit transaction
    RETURN 0
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'function_MSS_ResolveTaxonomyDictionaryId') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.function_MSS_ResolveTaxonomyDictionaryId
GO
CREATE FUNCTION dbo.function_MSS_ResolveTaxonomyDictionaryId
(
    @DictionaryId int,
    @ServiceTermStoreId uniqueidentifier,
    @SiteSubscriptionId uniqueidentifier,
    @TermSetId uniqueidentifier,
    @TermId uniqueidentifier,
    @TermStoreId uniqueidentifier
)
RETURNS int
AS
BEGIN
    if @DictionaryId is null 
        return null
    else if @DictionaryId >= 0 
        return @DictionaryId
    declare @resolved int
    select @resolved = Id
    from MSSTaxonomyDictionaries
    where [ServiceTermStoreId] = @ServiceTermStoreId
        and [SiteSubscriptionId] = @SiteSubscriptionId
        and  [TermSetId] = @TermSetId
        and [TermId] = @TermId
        and [TermStoreId] = @TermStoreId
    return @resolved
END
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateContextConditions (
    @QueryRuleId uniqueidentifier,
    @ContextConditions dbo.MSSContextConditionsTableType READONLY
)
AS
    set nocount on
    declare @DeletedUserSegmentConditions table (Id uniqueidentifier, Type tinyint)
    declare @DeletedUserSegments table (Id uniqueidentifier, OwnerId uniqueidentifier)
    delete MSSContextConditions
    output deleted.ExtId1, deleted.Type into @DeletedUserSegmentConditions
    where QueryRuleId = @QueryRuleId and Id not in
        (
            select Id from @ContextConditions
        )
    merge MSSContextConditions as target
    using @ContextConditions as source
    on target.Id = source.Id
    when matched then
        update set
            QueryRuleId = source.QueryRuleId,
            [Order]     = source.[Order],
            Expression  = source.Expression,
            ExpressionFields  = source.ExpressionFields,
            Type        = source.Type  ,
            ExtId1      = source.ExtId1,
            ExtId2      = source.ExtId2,
            ExtId3      = source.ExtId3
    when not matched by target then
        insert (
            Id,
            QueryRuleId,
            [Order],
            Expression,
            ExpressionFields,
            Type  ,
            ExtId1,
            ExtId2,
            ExtId3
        )
        values (
            source.Id,
            source.QueryRuleId,
            source.[Order],
            source.Expression,
            source.ExpressionFields,
            source.Type  ,
            source.ExtId1,
            source.ExtId2,
            source.ExtId3
        )
    ;
    insert into @DeletedUserSegments
    select target.Id as Id, target.OwnerId 
    from MSSUserSegments target
    inner join @DeletedUserSegmentConditions source
    on source.Type = 3 and source.Id = target.Id
    where not exists
    (
        select 1 from MSSContextConditions c
        where c.Type = 3 and c.ExtId1 = target.Id
    )
    and target.DeleteIfUnused = 1
    if exists (select 1 from @DeletedUserSegments)
    begin
		-- delete the best bet
		delete MSSUserSegments
		from MSSUserSegments
		where Id in (select Id from @DeletedUserSegments)
		delete MSSImportMap 
		from MSSImportMap
		where ImportedId in (select Id from @DeletedUserSegments)
		delete MSSUserSegmentTerms
		from MSSUserSegmentTerms
		where UserSegmentId in (select Id from @DeletedUserSegments)
		insert into MSSDeletedUserSegments (Id, OwnerId, DeleteTime) 
		select Id, OwnerId, GETUTCDATE()
		from @DeletedUserSegments
		update MSSQueryConfigurationSystem
		set UserSegmentLastModified = GETUTCDATE()
	end
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateQueryConditions (
    @QueryRuleId uniqueidentifier,
    @QueryConditions dbo.MSSQueryConditionsTableType READONLY,
    @Keywords dbo.MSSKeywordsTableType READONLY
)
AS
    set nocount on
    delete MSSKeywords
    from MSSKeywords as ee
    join @QueryConditions as c on ee.QueryConditionId = c.Id
    left outer join @Keywords as e on ee.QueryConditionId = e.QueryConditionId and ee.Term = e.Term
    where e.Term is null
    merge MSSKeywords as target
    using @Keywords as source
    on target.QueryConditionId = source.QueryConditionId and target.Term = source.Term
    when not matched by target then
        insert (QueryConditionId, Term)
        values (source.QueryConditionId, source.Term)
    ;
    delete MSSKeywords
    where QueryConditionId in 
        ( 
            select Id as QueryConditionId
            from MSSQueryConditions
            where QueryRuleId = @QueryRuleId and Id not in
            (
                select Id from @QueryConditions
            )
        )
    delete MSSQueryConditions
    where QueryRuleId = @QueryRuleId and Id not in
        (
            select Id from @QueryConditions
        )
    merge MSSTaxonomyDictionaries as target
    using ( select distinct
                [TaxonomyDictionary_ServiceTermStoreId],
                [TaxonomyDictionary_SiteSubscriptionId],
                [TaxonomyDictionary_TermSetId],
                [TaxonomyDictionary_TermId],
                [TaxonomyDictionary_TermStoreId]
            from @QueryConditions as c
            where c.TaxonomyDictionary_DictionaryId < 0
          ) as source on target.[ServiceTermStoreId] = source.[TaxonomyDictionary_ServiceTermStoreId]
                and target.[SiteSubscriptionId] = source.[TaxonomyDictionary_SiteSubscriptionId]
                and target.[TermSetId] = source.[TaxonomyDictionary_TermSetId]
                and target.[TermId] = source.[TaxonomyDictionary_TermId]
                and target.[TermStoreId] = source.[TaxonomyDictionary_TermStoreId]
    when not matched by target then
        insert ([ServiceTermStoreId], [SiteSubscriptionId], [TermSetId], [TermId], [TermStoreId])
        values ( source.[TaxonomyDictionary_ServiceTermStoreId],
                 source.[TaxonomyDictionary_SiteSubscriptionId],
                 source.[TaxonomyDictionary_TermSetId],
                 source.[TaxonomyDictionary_TermId],
                 source.[TaxonomyDictionary_TermStoreId] )
    when matched then
        update set
            LastUseTime = GETUTCDATE()
    ;
    merge MSSQueryConditions as target
    using @QueryConditions as source
    on target.Id = source.Id
    when matched then
        update set
            QueryRuleId                                 = source.QueryRuleId,
            Type                                        = source.Type,
            [Order]                                     = source.[Order],
            SubjectTermsOrigin                          = source.SubjectTermsOrigin,
            MatchingOptions                             = source.MatchingOptions,
            CreatedWithSimpleUI                         = source.CreatedWithSimpleUI,
            Keyword_LCID                                = source.Keyword_LCID,
            Keyword_ResourceStringName                  = source.Keyword_ResourceStringName, 
            CommonQuery_SourceId                        = source.CommonQuery_SourceId,
            CommonQuery_Threshold                       = source.CommonQuery_Threshold,
            CommonQuery_Additions                       = source.CommonQuery_Additions,
            CommonlyClickedProperty_PropertyName        = source.CommonlyClickedProperty_PropertyName,
            CommonlyClickedProperty_PropertyValues      = source.CommonlyClickedProperty_PropertyValues,
            CommonlyClickedProperty_Threshold           = source.CommonlyClickedProperty_Threshold,
            RegularExpression_Pattern                   = source.RegularExpression_Pattern,
            TaxonomyDictionary_DisplayName              = source.TaxonomyDictionary_DisplayName,
            TaxonomyDictionary_DictionaryId             = dbo.function_MSS_ResolveTaxonomyDictionaryId
                                                          (
                                                            source.TaxonomyDictionary_DictionaryId,
                                                            source.TaxonomyDictionary_ServiceTermStoreId,
                                                            source.TaxonomyDictionary_SiteSubscriptionId,
                                                            source.TaxonomyDictionary_TermSetId,
                                                            source.TaxonomyDictionary_TermId,
                                                            source.TaxonomyDictionary_TermStoreId
                                                          )
    when not matched by target then
        insert (
            Id,
            QueryRuleId,
            Type,
            [Order],
            SubjectTermsOrigin,
            MatchingOptions,
            CreatedWithSimpleUI,
            Keyword_LCID,
            Keyword_ResourceStringName,
            CommonQuery_SourceId,
            CommonQuery_Threshold,
            CommonQuery_Additions,
            CommonlyClickedProperty_PropertyName,
            CommonlyClickedProperty_PropertyValues,
            CommonlyClickedProperty_Threshold,
            RegularExpression_Pattern,
            TaxonomyDictionary_DisplayName,
            TaxonomyDictionary_DictionaryId
        )
        values (
            source.Id,
            source.QueryRuleId,
            source.Type,
            source.[Order],
            source.SubjectTermsOrigin,
            source.MatchingOptions,
            source.CreatedWithSimpleUI,
            source.Keyword_LCID,
            source.Keyword_ResourceStringName,
            source.CommonQuery_SourceId,
            source.CommonQuery_Threshold,
            source.CommonQuery_Additions,
            source.CommonlyClickedProperty_PropertyName,
            source.CommonlyClickedProperty_PropertyValues,
            source.CommonlyClickedProperty_Threshold,
            source.RegularExpression_Pattern,
            source.TaxonomyDictionary_DisplayName,
            dbo.function_MSS_ResolveTaxonomyDictionaryId
                (
                  source.TaxonomyDictionary_DictionaryId,
                  source.TaxonomyDictionary_ServiceTermStoreId,
                  source.TaxonomyDictionary_SiteSubscriptionId,
                  source.TaxonomyDictionary_TermSetId,
                  source.TaxonomyDictionary_TermId,
                  source.TaxonomyDictionary_TermStoreId
                )
        )
    ;
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateQueryActions (
	@QueryRuleId uniqueidentifier,
	@QueryActions dbo.MSSQueryActionsTableType READONLY,
	@QueryTransforms dbo.MSSQueryTransformsTableType READONLY,
    @QueryPropertyExpressions dbo.MSSQueryPropertyExpressionsTableType READONLY,
	@QueryRuleBestBetMapping dbo.MSSQueryRuleBestBetMappingTableType READONLY,
    @OwnerId uniqueidentifier
)
AS
    set nocount on
    -- Beware! This PROC should only be called by procs that handle transactions by themselves.
    declare @DeletedActions table (Id uniqueidentifier, QueryTransformId uniqueidentifier)
    UPDATE qa SET 
            qa.QueryRuleId                                 = q.QueryRuleId,
            qa.Type                                        = q.Type,
            qa.[Order]                                     = q.[Order],
            qa.AlwaysShow                                  = q.AlwaysShow,
            qa.QueryTransformId                            = q.QueryTransformId,
            qa.ResultTitle                                 = q.ResultTitle,
            qa.ResultTitleUrl                              = q.ResultTitleUrl,
            qa.GroupTemplateId                             = q.GroupTemplateId,
            qa.ItemTemplateId                              = q.ItemTemplateId,
            qa.Properties                                  = q.Properties,
            qa.ResultTableType                             = q.ResultTableType,
            qa.ResultTitleResourceStringName               = q.ResultTitleResourceStringName,
            qa.EnableOnClickThroughOptions                 = q.EnableOnClickThroughOptions,
            qa.LicenseRequired                            = q.LicenseRequired
        FROM @QueryActions as q INNER LOOP JOIN MSSQueryActions as qa WITH (INDEX=PK_MSSQueryActions) ON q.Id = qa.Id OPTION (FORCE ORDER)
    INSERT INTO MSSQueryActions([Id],
		    [QueryRuleId],
		    [Type],
		    [Order],
            [AlwaysShow],
            [QueryTransformId],
            [ResultTitle],
            [ResultTitleUrl],
            [GroupTemplateId],
            [ItemTemplateId],
            [Properties],
            [ResultTableType],
            [ResultTitleResourceStringName],
            [EnableOnClickThroughOptions],
            [LicenseRequired])
        SELECT 
            q.Id,
            q.QueryRuleId,
            q.Type,
            q.[Order],
            q.AlwaysShow,
            q.QueryTransformId,
            q.ResultTitle,
            q.ResultTitleUrl,
            q.GroupTemplateId,
            q.ItemTemplateId,
            q.Properties,
            q.ResultTableType,
            q.ResultTitleResourceStringName,
            q.EnableOnClickThroughOptions,
            q.LicenseRequired
        FROM @QueryActions as q LEFT OUTER JOIN MSSQueryActions as qa WITH (INDEX=PK_MSSQueryActions) ON qa.Id = q.Id WHERE qa.Id IS NULL OPTION (FORCE ORDER)
    INSERT INTO @DeletedActions (Id, QueryTransformId)  
        SELECT qa.Id, qa.QueryTransformId 
        FROM MSSQueryActions as qa WITH (INDEX=PK_MSSQueryActions) 
            LEFT OUTER JOIN @QueryActions as q ON q.Id = qa.Id WHERE qa.QueryRuleId = @QueryRuleId AND q.Id IS NULL OPTION (FORCE ORDER)
    DELETE qa FROM @DeletedActions as da INNER LOOP JOIN MSSQueryActions as qa WITH (INDEX=PK_MSSQueryActions) ON da.Id = qa.Id OPTION (FORCE ORDER)
    UPDATE qt SET 
            qt.SourceId                                 = q.SourceId,
            qt.QueryLanguage                            = q.QueryLanguage,
            qt.QueryTemplate                            = q.QueryTemplate,
            qt.Properties                               = q.Properties
        FROM @QueryTransforms as q INNER LOOP JOIN MSSQueryTransforms as qt WITH (INDEX=PK_MSSQueryTransforms) ON q.Id = qt.Id OPTION (FORCE ORDER)
    INSERT INTO MSSQueryTransforms([Id],
            [ParentId],
            [ParentType],
            [SourceId],
            [QueryLanguage],
            [QueryTemplate],
            [Properties])
        SELECT 
            q.Id,
            q.ParentId,
            0,
            q.SourceId,
            q.QueryLanguage,
            q.QueryTemplate,
            q.Properties
        FROM @QueryTransforms as q 
        WHERE NOT EXISTS (SELECT 1 from MSSQueryTransforms as qa WITH (INDEX=PK_MSSQueryTransforms) WHERE qa.Id = q.Id )
    DELETE qt FROM @DeletedActions as del INNER LOOP JOIN 
        MSSQueryTransforms as qt WITH (INDEX=PK_MSSQueryTransforms) ON qt.ParentId = del.Id AND qt.Id = del.QueryTransformId
            LEFT OUTER JOIN @QueryTransforms as q 
            ON q.Id = qt.Id 
            WHERE q.Id IS NULL OPTION (FORCE ORDER)
    delete dbo.MSSQueryPropertyExpressions
    from dbo.MSSQueryPropertyExpressions
    where Id in 
    (select Id from @QueryPropertyExpressions)
    insert into dbo.MSSQueryPropertyExpressions
    (
        [Id],
        [ParentId],
        [PropertyName],
        [Expression],
        [ExpressionFields],
        [Order]
    )
    select  
        s.Id,
        s.ParentId,
        s.PropertyName,
        s.Expression,
        s.ExpressionFields,
        s.[Order]
    from @QueryPropertyExpressions as s
    declare @OldBestBets table (Id uniqueidentifier)
    insert into @OldBestBets (Id) select BestBetId from MSSQueryRuleBestBetMapping where QueryRuleId=@QueryRuleId
    merge MSSQueryRuleBestBetMapping as target
    using @QueryRuleBestBetMapping as source
    on source.BestBetId = target.BestBetId 
       and source.QueryRuleId = target.QueryRuleId 
    when matched then
        update set
            [Order]                                = source.[Order]
    when not matched by target then
        insert
        (
            [BestBetId],
            [QueryRuleId],
            [Order]
        )
        values 
        (
            source.BestBetId,
            source.QueryRuleId,
            source.[Order]
        )
    when not matched by source and target.QueryRuleId = @QueryRuleId then
        delete
    ;
    declare @DeletedBestBets table (Id uniqueidentifier)
    insert into @DeletedBestBets
    select target.Id as Id 
    from MSSBestBetResults target
    inner join @OldBestBets source
    on source.Id = target.Id
    where not exists
    (
        select 1 from MSSQueryRuleBestBetMapping mapping
        where target.Id = mapping.BestBetId 
    )
    and target.DeleteIfUnused = 1
    delete MSSImportMap where ImportedId in (select Id from @DeletedBestBets)
    delete MSSBestBetResults where Id in (select Id from @DeletedBestBets)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ChangeQueryRuleActiveStatus' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ChangeQueryRuleActiveStatus
GO
CREATE PROCEDURE dbo.proc_MSS_ChangeQueryRuleActiveStatus (
    @QueryRuleId uniqueidentifier,
    @ConsumerId uniqueidentifier,
    @IsActive bit	
)
AS
    set nocount on
    merge MSSQueryRuleConsumerOptOut as target
    using (select @ConsumerId, @QueryRuleId) as source(ConsumerId, QueryRuleId)
    on target.ConsumerId = source.ConsumerId And target.QueryRuleId = source.QueryRuleId
    when matched And @IsActive = 1 then
        delete
    when not matched And @IsActive = 0 then
        insert (ConsumerId, QueryRuleId)
        values (source.ConsumerId, source.QueryRuleId);
    merge MSSModifiedQueryRuleOptOuts as target
    using (select @ConsumerId) as source(ConsumerId)
    on target.ConsumerId = source.ConsumerId
    when matched  then
        update set ModifyTime = GETUTCDATE()
    when not matched then
        insert (ConsumerId, ModifyTime)
        values (source.ConsumerId, GETUTCDATE());
    exec proc_MSS_CheckIfOwnerIsConfigured @ConsumerId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ChangeQueryRuleActiveStatusForOwner' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ChangeQueryRuleActiveStatusForOwner
GO
CREATE PROCEDURE dbo.proc_MSS_ChangeQueryRuleActiveStatusForOwner (
    @QueryRuleId uniqueidentifier,
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier,
    @IsActive bit	
)
AS
    set nocount on    
    set xact_abort on
    begin transaction
    declare @OwnerId uniqueidentifier
    exec proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId output
    exec proc_MSS_ChangeQueryRuleActiveStatus @QueryRuleId, @OwnerId, @IsActive
    commit transaction
GO
CREATE PROCEDURE dbo.proc_MSS_AddQueryRule (
	@Id uniqueidentifier,
	@DisplayName nvarchar(64),
	@FarmId uniqueidentifier,
	@TenantId uniqueidentifier,
	@SiteCollectionId uniqueidentifier,
	@SiteId uniqueidentifier,
	@IsSystem bit,
	@IsActive bit,
	@IsBestBetOnly bit,
	@StartDate datetime,
	@EndDate datetime,
	@ReviewDate datetime,
	@Contact nvarchar(256),
	@QueryConditions dbo.MSSQueryConditionsTableType READONLY,
	@ContextConditions dbo.MSSContextConditionsTableType READONLY,
	@Keywords dbo.MSSKeywordsTableType READONLY,
	@QueryActions dbo.MSSQueryActionsTableType READONLY,
	@QueryTransforms dbo.MSSQueryTransformsTableType READONLY,
        @QueryPropertyExpressions dbo.MSSQueryPropertyExpressionsTableType READONLY,
        @QueryParameters dbo.MSSQueryParametersTableType READONLY,
	@QueryRuleBestBetMapping dbo.MSSQueryRuleBestBetMappingTableType READONLY,
	@OwnerId uniqueidentifier OUTPUT,
	@LastModified datetime OUTPUT
)
AS
    set nocount on
    set xact_abort on
    begin transaction
    set @OwnerId = NULL
    set @LastModified = GETUTCDATE()
    declare @ruleCount int
    select @ruleCount=count(*) 
    from MSSQueryRules 
    where OwnerId in (select Id from MSSOwners where SiteCollectionId = @SiteCollectionId)
    if @ruleCount >= 5000
    begin
      raiserror('Search.MaxQueryRuleCountForSiteCollectionReached', 16, 0)
      rollback transaction
      return
    end
    --Find Owner, if owner doesnt exist create one
    exec proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId output
    --Add new rule
    insert into MSSQueryRules
    (
        [Id], [DisplayName], [IsSystem], [IsBestBetOnly], [OwnerId], [StartDate], [EndDate], [ReviewDate], [Contact], [LastModified]
    )
    values
    (
        @Id, @DisplayName, @IsSystem, @IsBestBetOnly, @OwnerId, @StartDate, @EndDate, @ReviewDate, @Contact, @LastModified
    )
    exec proc_MSS_MarkOwnerAsConfigured @OwnerId
    exec proc_MSS_ChangeQueryRuleActiveStatus @Id, @OwnerId, @IsActive
    merge MSSTaxonomyDictionaries as target
    using ( select distinct
                [TaxonomyDictionary_ServiceTermStoreId],
                [TaxonomyDictionary_SiteSubscriptionId],
                [TaxonomyDictionary_TermSetId],
                [TaxonomyDictionary_TermId],
                [TaxonomyDictionary_TermStoreId]
            from @QueryConditions as c
            where c.TaxonomyDictionary_DictionaryId < 0
          ) as source on target.[ServiceTermStoreId] = source.[TaxonomyDictionary_ServiceTermStoreId]
                and target.[SiteSubscriptionId] = source.[TaxonomyDictionary_SiteSubscriptionId]
                and target.[TermSetId] = source.[TaxonomyDictionary_TermSetId]
                and target.[TermId] = source.[TaxonomyDictionary_TermId]
                and target.[TermStoreId] = source.[TaxonomyDictionary_TermStoreId]
    when not matched by target then
        insert ([ServiceTermStoreId], [SiteSubscriptionId], [TermSetId], [TermId], [TermStoreId])
        values ( source.[TaxonomyDictionary_ServiceTermStoreId],
                 source.[TaxonomyDictionary_SiteSubscriptionId],
                 source.[TaxonomyDictionary_TermSetId],
                 source.[TaxonomyDictionary_TermId],
                 source.[TaxonomyDictionary_TermStoreId] )
    when matched then
        update set
            LastUseTime = GETUTCDATE()
    ;
    insert into MSSQueryConditions
    (
        [Id],
        [QueryRuleId],
        [Type],
        [Order],
        [SubjectTermsOrigin],
        [MatchingOptions],
        [CreatedWithSimpleUI],
        [Keyword_LCID],
        [Keyword_ResourceStringName],
        [CommonQuery_SourceId],
        [CommonQuery_Threshold],
        [CommonQuery_Additions],
        [CommonlyClickedProperty_PropertyName],
        [CommonlyClickedProperty_PropertyValues],
        [CommonlyClickedProperty_Threshold],
        [RegularExpression_Pattern],
        [TaxonomyDictionary_DisplayName],
        [TaxonomyDictionary_DictionaryId]
    )
    select
        [Id],
        [QueryRuleId],
        [Type],
        [Order],
        [SubjectTermsOrigin],
        [MatchingOptions],
        [CreatedWithSimpleUI],
        [Keyword_LCID],
        [Keyword_ResourceStringName],
        [CommonQuery_SourceId],
        [CommonQuery_Threshold],
        [CommonQuery_Additions],
        [CommonlyClickedProperty_PropertyName],
        [CommonlyClickedProperty_PropertyValues],
        [CommonlyClickedProperty_Threshold],
        [RegularExpression_Pattern],
        [TaxonomyDictionary_DisplayName],
        dbo.function_MSS_ResolveTaxonomyDictionaryId
            (
              TaxonomyDictionary_DictionaryId,
              TaxonomyDictionary_ServiceTermStoreId,
              TaxonomyDictionary_SiteSubscriptionId,
              TaxonomyDictionary_TermSetId,
              TaxonomyDictionary_TermId,
              TaxonomyDictionary_TermStoreId
            )
    from @QueryConditions
    insert into MSSContextConditions 
    (
        [Id],
        [QueryRuleId],
        [Order],
        [Expression],
        [ExpressionFields],
        [Type]   ,
        [ExtId1] , 
        [ExtId2] ,
        [ExtId3] 
    )
    select
        [Id],
        [QueryRuleId],
        [Order],
        [Expression],
        [ExpressionFields],
        [Type]   ,
        [ExtId1] , 
        [ExtId2] ,
        [ExtId3] 
    from @ContextConditions 
    insert into MSSKeywords ( [QueryConditionId], [Term] )
    select [QueryConditionId], [Term]
    from @Keywords
    insert into MSSQueryActions
    (
        [Id],
        [QueryRuleId],
        [Type],
        [Order],
        [AlwaysShow],
        [QueryTransformId],
        [ResultTitle],
        [ResultTitleUrl],
        [GroupTemplateId],
        [ItemTemplateId],
        [Properties],
        [ResultTableType],
        [ResultTitleResourceStringName],
        [EnableOnClickThroughOptions],
        [LicenseRequired]
	)
	select
		[Id],
		[QueryRuleId],
		[Type],
		[Order],
        [AlwaysShow],
        [QueryTransformId],
        [ResultTitle],
        [ResultTitleUrl],
        [GroupTemplateId],
        [ItemTemplateId],
        [Properties],
        [ResultTableType],
        [ResultTitleResourceStringName],
        [EnableOnClickThroughOptions],
        [LicenseRequired]
	from @QueryActions
    merge MSSQueryTransforms as t
    using @QueryTransforms as s
    on s.Id = t.Id
    when not matched by target then
        insert
        (
            [Id],
            [ParentId],
            [ParentType],
            [SourceId],
            [QueryLanguage],
            [QueryTemplate],
            [Properties]
        )
        values 
        (
            s.Id,
            s.ParentId,
            0,
            s.SourceId,
            s.QueryLanguage,
            s.QueryTemplate,
            s.Properties
        );
    insert into dbo.MSSQueryPropertyExpressions
    (
        [Id],
        [ParentId],
        [PropertyName],
        [Expression],
        [ExpressionFields],
        [Order]
    )
    select  
        s.Id,
        s.ParentId,
        s.PropertyName,
        s.Expression,
        s.ExpressionFields,
        s.[Order]
    from @QueryPropertyExpressions as s
    if exists (select 1 from @QueryParameters)
    begin
        insert into dbo.MSSQueryParameters
        (
            [OwnerId],
            [ParentId],
            [ParameterName]
        )
        select  
            @OwnerId,
            s.ParentId,
            s.ParameterName
        from @QueryParameters as s
        exec proc_MSS_UpdateQueryParametersTimestampForOwner @OwnerId
    end
    insert into MSSQueryRuleBestBetMapping
    (
        [BestBetId],
        [QueryRuleId],
        [Order]
    )
    select
        [BestBetId],
        [QueryRuleId],
        [Order]
    from @QueryRuleBestBetMapping
    update MSSQueryConfigurationSystem
    set QueryRuleLastModified = @LastModified
    commit transaction
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateQueryRule (
	@Id uniqueidentifier,
	@DisplayName nvarchar(64),
	@IsSystem bit,
	@IsActive bit,
	@IsBestBetOnly bit,
	@StartDate datetime,
	@EndDate datetime,
	@ReviewDate datetime,
	@Contact nvarchar(256),
	@QueryConditions dbo.MSSQueryConditionsTableType READONLY,
	@ContextConditions dbo.MSSContextConditionsTableType READONLY,
	@Keywords dbo.MSSKeywordsTableType READONLY,
	@QueryActions dbo.MSSQueryActionsTableType READONLY,
	@QueryTransforms dbo.MSSQueryTransformsTableType READONLY,
        @QueryPropertyExpressions dbo.MSSQueryPropertyExpressionsTableType READONLY,
        @QueryParameters dbo.MSSQueryParametersTableType READONLY,
        @QueryRuleBestBetMapping dbo.MSSQueryRuleBestBetMappingTableType READONLY,
	@SeenLastModified datetime,
	@OwnerId uniqueidentifier,
	@LastModified datetime OUTPUT
)
AS
    set nocount on
    set xact_abort on
    begin transaction
    set @LastModified = GETUTCDATE()
    declare @RowCount int
    update MSSQueryRules
    set
        DisplayName = @DisplayName,
        IsSystem = @IsSystem,
        IsBestBetOnly = @IsBestBetOnly,
        StartDate = @StartDate,
        EndDate = @EndDate,
        ReviewDate = @ReviewDate,
        Contact = @Contact,
        LastModified = @LastModified
    where Id = @Id And OwnerId = @OwnerId And LastModified = @SeenLastModified
    select @RowCount = @@RowCount
    if @RowCount = 0
    begin
        raiserror('Search.ConcurrencyConflict', 16, 0)
        rollback transaction
        return
    end
    exec proc_MSS_ChangeQueryRuleActiveStatus @Id, @OwnerId, @IsActive
    exec proc_MSS_UpdateQueryConditions @Id, @QueryConditions, @Keywords
	exec proc_MSS_UpdateQueryActions @Id, @QueryActions, @QueryTransforms, @QueryPropertyExpressions, @QueryRuleBestBetMapping, @OwnerId
    exec proc_MSS_UpdateContextConditions @Id, @ContextConditions
    delete dbo.MSSQueryParameters
    from dbo.MSSQueryParameters
    where ParentId in 
    (select ParentId from @QueryParameters)
    if @@ROWCOUNT != 0 
        exec proc_MSS_UpdateQueryParametersTimestampForOwner @OwnerId
    insert into dbo.MSSQueryParameters
    (
        [OwnerId],
        [ParentId],
        [ParameterName]
    )
    select  
        @OwnerId,
        s.ParentId,
        s.ParameterName
    from @QueryParameters as s
    if @@ROWCOUNT != 0 
        exec proc_MSS_UpdateQueryParametersTimestampForOwner @OwnerId
    update MSSQueryConfigurationSystem
    set QueryRuleLastModified = @LastModified
    commit transaction
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RemoveQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RemoveQueryRule
GO
CREATE PROCEDURE dbo.proc_MSS_RemoveQueryRule (
    @Id uniqueidentifier,
    @OwnerId uniqueidentifier,
    @SeenLastModified datetime
)
AS
    set nocount on
    set xact_abort on
    begin transaction
    declare @RowCount int
    --save of the group ids which contain this qbr
    declare @GroupsToDelete table ( Id uniqueidentifier not null);
    insert into @GroupsToDelete
    ([Id])
    select GroupId 
    from MSSQueryRuleGroupMembership 
    where QueryRuleId = @Id
    --delete the qbr from groups which contain it
    delete MSSQueryRuleGroupMembership
    where QueryRuleId = @Id
    --remove the groups which still have rules in them from the list of groups to be deleted
    delete @GroupsToDelete
    where Id in (select GroupId as Id from MSSQueryRuleGroupMembership)
    --delete groups which donot have any rules
    delete MSSImportMap where ImportedId in (select Id from @GroupsToDelete)
    delete MSSQueryRuleGroups
    where Id In 
    (
        select Id
        from @GroupsToDelete
    )
    --mark owners as having modified opt-outs
    update MSSModifiedQueryRuleOptOuts set ModifyTime = GETUTCDATE()
    where ConsumerId in ( select distinct ConsumerId from MSSQueryRuleConsumerOptOut where QueryRuleId = @Id)
    --delete the consumer opt out entries for this rule
    delete MSSQueryRuleConsumerOptOut
    where QueryRuleId = @Id
    delete MSSKeywords
    where QueryConditionId in 
        ( 
            select Id as QueryConditionId
            from MSSQueryConditions
            where QueryRuleId = @Id
        )
    delete MSSQueryConditions
    where QueryRuleId = @Id
    declare @QueryActions table (Id uniqueidentifier)
    delete MSSQueryActions
    output deleted.Id into @QueryActions
    where QueryRuleId = @Id
    declare @QueryTransforms table (Id uniqueidentifier)
    declare @QueryParameterParentIds table (ParentId uniqueidentifier)
    delete MSSQueryTransforms
    output deleted.Id into @QueryTransforms
    where ParentId in
    (select Id from @QueryActions)
    insert into @QueryParameterParentIds
    select Id from @QueryTransforms
    insert into @QueryParameterParentIds
    select Id from MSSQueryPropertyExpressions
    where ParentId in
    (select Id from @QueryTransforms)
    delete MSSQueryPropertyExpressions
    where ParentId in
    (select Id from @QueryTransforms)
    insert into @QueryParameterParentIds
    select Id from MSSContextConditions
    where QueryRuleId = @Id
    declare @DeletedUserSegmentConditions table (Id uniqueidentifier, Type tinyint)
    delete MSSContextConditions
    output deleted.ExtId1, deleted.Type into @DeletedUserSegmentConditions
    where QueryRuleId = @Id
    delete MSSQueryParameters
    where ParentId in
    (select ParentId from @QueryParameterParentIds)
    if @@ROWCOUNT != 0 
        exec proc_MSS_UpdateQueryParametersTimestampForOwner @OwnerId
    declare @BestBets table (Id uniqueidentifier)
    delete MSSQueryRuleBestBetMapping
    output deleted.BestBetId into @BestBets
    where QueryRuleId = @Id
    declare @DeletedBestBets table (Id uniqueidentifier)
    insert into @DeletedBestBets
    select target.Id as Id 
    from MSSBestBetResults target
    inner join @BestBets source
    on source.Id = target.Id
    where not exists
    (
        select 1 from MSSQueryRuleBestBetMapping mapping
        where target.Id = mapping.BestBetId 
    )
    delete MSSImportMap where ImportedId in (select Id from @DeletedBestBets)
    delete MSSBestBetResults where Id in (select Id from @DeletedBestBets)
    declare @DeletedUserSegments table (Id uniqueidentifier, OwnerId uniqueidentifier)
	insert into @DeletedUserSegments
    select target.Id as Id, target.OwnerId 
    from MSSUserSegments target
    inner join @DeletedUserSegmentConditions source
    on source.Type = 3 and source.Id = target.Id
    where not exists
    (
        select 1 from MSSContextConditions c
        where c.Type = 3 and c.ExtId1 = target.Id
    )
    and target.DeleteIfUnused = 1
    if exists (select 1 from @DeletedUserSegments)
    begin
		-- delete the best bet
		delete MSSUserSegments
		from MSSUserSegments
		where Id in (select Id from @DeletedUserSegments)
		delete MSSImportMap 
		from MSSImportMap
		where ImportedId in (select Id from @DeletedUserSegments)
		delete MSSUserSegmentTerms
		from MSSUserSegmentTerms
		where UserSegmentId in (select Id from @DeletedUserSegments)
		insert into MSSDeletedUserSegments (Id, OwnerId, DeleteTime) 
		select Id, OwnerId, GETUTCDATE()
		from @DeletedUserSegments
		update MSSQueryConfigurationSystem
		set UserSegmentLastModified = GETUTCDATE()
	end
    delete MSSImportMap where ImportedId = @Id
	-- delete the Query rule
	delete MSSQueryRules
	where Id = @Id And 
	OwnerId = @OwnerId And
	LastModified = @SeenLastModified
	select @RowCount = @@RowCount
	if @RowCount = 0
	begin
		raiserror('Search.ConcurrencyConflict', 16, 0)
		rollback transaction
		return
	end
    exec proc_MSS_CheckIfOwnerIsConfigured @OwnerId
    insert into MSSDeletedQueryRules (Id, OwnerId, DeleteTime) values (@Id, @OwnerId, GETUTCDATE())
    update MSSQueryConfigurationSystem
    set QueryRuleLastModified = GETUTCDATE()
    -- delete the owner if no one else is using it
    commit transaction
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetExistingResultTableTypes' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetExistingResultTableTypes
GO
CREATE PROCEDURE dbo.proc_MSS_GetExistingResultTableTypes (
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier)
AS
    declare @Owners table (Id uniqueidentifier not null, OwnerLevel tinyint);
    declare @IncludeLevels tinyint
    declare @LastError int
    set @IncludeLevels = 2 | 4 | 8 | 16
    insert into @Owners
    select Id, OwnerLevel from function_MSS_GetOwnerHierarchy (@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    select distinct ResultTableType 
    from MSSQueryActions qa 
      join MSSQueryRules qr on qa.QueryRuleId = qr.Id
    where qr.OwnerId in (select Id as OwnerId from @Owners)
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryRules' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryRules
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryRules (
	@FarmId uniqueidentifier,
	@TenantId uniqueidentifier,
	@SiteCollectionId uniqueidentifier,
	@SiteId uniqueidentifier,
	@IncludeInheritedRules bit,
    @IncludeRulesFromLowerLevels bit)
AS
    set nocount on
    declare @LastError int
    declare @QueryRuleIds dbo.MSSQueryRuleIdsTableType
    declare @IncludeLevels tinyint
    set @IncludeLevels = 
        case 
            when @IncludeInheritedRules = 0 then 0
            else 2 | 4 | 8 | 16
        end
    if @IncludeRulesFromLowerLevels = 1
        set @IncludeLevels = @IncludeLevels | 32
	;with Owners(Id, OwnerLevel)
	as
	(
		select Id, OwnerLevel from function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
	)
	insert into @QueryRuleIds
	select distinct r.Id, IsActive = case when c.QueryRuleId is null then 1 else 0 end, o1.OwnerLevel
	from MSSQueryRules as r
	join Owners as o1 on o1.Id = r.OwnerId
	left outer join MSSQueryRuleConsumerOptOut as c on r.Id = c.QueryRuleId And c.ConsumerId in (select Id as ConsumerId from Owners)
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    select Id, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSOwners
    where Id in (select Id from function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels))
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    exec proc_MSS_GetQueryRulesForIds @QueryRuleIds
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryRulesForIds' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryRulesForIds
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryRulesForIds (
    @QueryRuleIds dbo.MSSQueryRuleIdsTableType READONLY)
AS
    set nocount on
    declare @LastError int
    select r.Id, r.DisplayName, r.IsSystem, r.OwnerId, r.StartDate, r.EndDate, r.LastModified, qr.IsActive, r.ReviewDate, r.Contact, r.IsBestBetOnly, r.CreationDate
    from MSSQueryRules as r
    join @QueryRuleIds as qr on r.Id = qr.QueryRuleId
    left outer join MSSQueryRuleGroupMembership as gm on gm.QueryRuleId=r.Id
    order by gm.GroupId desc, gm.[Order], qr.OwnerLevel, r.DisplayName
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    exec proc_MSS_GetQueryConditions @QueryRuleIds
    exec proc_MSS_GetQueryActions @QueryRuleIds
    select qrm.GroupId, qrm.QueryRuleId, qrm.[Order], qrm.ProcessingDirective, qrm.OwnerId
    from MSSQueryRuleGroupMembership qrm
    inner join @QueryRuleIds qr
    on qrm.QueryRuleId = qr.QueryRuleId
    order by qr.OwnerLevel, qrm.GroupId, qrm.[Order]
    exec proc_MSS_GetContextConditions @QueryRuleIds
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    select qr.QueryRuleId, qo.ConsumerId
    from MSSQueryRuleConsumerOptOut as qo
    join @QueryRuleIds as qr on qr.QueryRuleId = qo.QueryRuleId
    join MSSOwners as o on o.Id = qo.ConsumerId
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryRulesForGroups' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryRulesForGroups
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryRulesForGroups (
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier,
    @QueryRulesToFetch dbo.MSSQueryRuleIdsTableType READONLY)
AS
    set nocount on
    declare @LastError int
    declare @Owners table (Id uniqueidentifier not null);
    declare @IncludeLevels tinyint
    set @IncludeLevels = 2 | 4 | 8 | 16
    declare @QueryRuleIds dbo.MSSQueryRuleIdsTableType
    ;with Owners(Id, OwnerLevel)
    as
    (
        select Id, OwnerLevel from function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
    )
    insert into @QueryRuleIds
    select distinct r.Id, IsActive = case when c.QueryRuleId is null then 1 else 0 end, o1.OwnerLevel
    from MSSQueryRules as r
    join Owners as o1 on o1.Id = r.OwnerId
    left outer join MSSQueryRuleConsumerOptOut as c on r.Id = c.QueryRuleId And c.ConsumerId in (select Id as ConsumerId from Owners)
    where r.Id in (select QueryRuleId as Id from @QueryRulesToFetch)
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    exec proc_MSS_GetQueryRulesForIds @QueryRuleIds
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryConditions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryConditions
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryConditions (
    @QueryRuleIds dbo.MSSQueryRuleIdsTableType READONLY)
AS
    set nocount on
    select c.Id, c.QueryRuleId, c.Type, c.[Order], c.SubjectTermsOrigin, c.MatchingOptions, c.CreatedWithSimpleUI, 
        c.Keyword_LCID, c.Keyword_ResourceStringName, 
        c.CommonQuery_SourceId, c.CommonQuery_Threshold, c.CommonQuery_Additions,
        c.CommonlyClickedProperty_PropertyName, c.CommonlyClickedProperty_PropertyValues, c.CommonlyClickedProperty_Threshold,
        c.RegularExpression_Pattern,
        c.TaxonomyDictionary_DisplayName,
        td.TermStoreId, td.TermSetId, td.TermId, td.ServiceTermStoreId, td.SiteSubscriptionId, td.CompiledTermsCount,
        c.TaxonomyDictionary_DictionaryId,
        src.Name as CommonQuery_SourceName
    from MSSQueryConditions as c
    inner join @QueryRuleIds ids    on c.QueryRuleId = ids.QueryRuleId
    left outer join MSSTaxonomyDictionaries as td on c.TaxonomyDictionary_DictionaryId = td.Id
    left outer join MSSSources as src on src.Id = c.CommonQuery_SourceId
    order by ids.OwnerLevel, c.QueryRuleId, c.[Order]
    select k.QueryConditionId, k.Term
    from MSSQueryConditions as c
    join MSSKeywords as k on c.Id = k.QueryConditionId
    where c.QueryRuleId  in ( select QueryRuleId from @QueryRuleIds )
    order by k.QueryConditionId, k.Term
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryActions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryActions
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryActions (
    @QueryRuleIds dbo.MSSQueryRuleIdsTableType READONLY)
AS
    set nocount on
    select  qa.Id
            ,qa.QueryRuleId
            ,qa.Type
            ,qa.QueryTransformId
            ,qa.ResultTitle
            ,qa.GroupTemplateId
            ,qa.ItemTemplateId
            ,qa.Properties
            ,qa.ResultTitleUrl
            ,qa.AlwaysShow
            ,qa.ResultTableType
            ,qa.ResultTitleResourceStringName
            ,qa.EnableOnClickThroughOptions
            ,qa.LicenseRequired
    from dbo.MSSQueryActions qa
    inner join @QueryRuleIds ids
    on qa.QueryRuleId = ids.QueryRuleId
    order by ids.OwnerLevel, qa.QueryRuleId, qa.[Order]
    select  qt.Id
            ,qt.SourceId
            ,qt.QueryLanguage
            ,qt.QueryTemplate
            ,qt.Properties
            ,qt.IsSystem
    from dbo.MSSQueryTransforms qt
    inner join dbo.MSSQueryActions qa
    on qt.Id = qa.QueryTransformId
    inner join @QueryRuleIds ids
    on qa.QueryRuleId = ids.QueryRuleId
    order by ids.OwnerLevel
    select  qex.Id
            ,qex.ParentId
            ,qex.PropertyName
            ,qex.Expression
            ,qex.ExpressionFields
    from dbo.MSSQueryPropertyExpressions qex
    inner join dbo.MSSQueryTransforms qt
    on qex.ParentId = qt.Id
    inner join dbo.MSSQueryActions qa
    on qt.Id = qa.QueryTransformId
    inner join @QueryRuleIds ids
    on qa.QueryRuleId = ids.QueryRuleId
    order by ids.OwnerLevel, qex.ParentId, qex.[Order]
   select mapping.QueryRuleId
           ,mapping.BestBetId
    from MSSQueryRuleBestBetMapping mapping
    inner join @QueryRuleIds ids
    on mapping.QueryRuleId = ids.QueryRuleId
    order by ids.OwnerLevel, mapping.QueryRuleId, mapping.[Order]
    return 0
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'function_MSS_GetOwnerHierarchy') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.function_MSS_GetOwnerHierarchy
GO
CREATE FUNCTION dbo.function_MSS_GetOwnerHierarchy (
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier,
    @IncludeLevels tinyint)
RETURNS TABLE	
AS
RETURN
(
	    select top 10 Id, 
                    case 
                        when @FarmId is not null and @SiteCollectionId is not null and @SiteId is not null then 0
		        when @FarmId is not null and @SiteCollectionId is not null and @SiteId is null then 1
                        when @TenantId is not null then 2
                        else 3
                    end as OwnerLevel
	    from MSSOwners
	        where (SiteId = @SiteId Or (SiteId is null And @SiteId is null))
	         And (SiteCollectionId = @SiteCollectionId Or (SiteCollectionId is null And @SiteCollectionId is null))
	         And (TenantId = @TenantId Or (TenantId is null And @TenantId is null))
	         And (FarmId = @FarmId Or (FarmId is null And @FarmId is null))
        UNION
		select top 100000000 Id, OwnerLevel from
		(
			select Id, 0 as OwnerLevel -- Site level
			from MSSOwners  
			where (@IncludeLevels & 16 = 16) and 
				MSSOwners.FarmId = @FarmId and 
				((MSSOwners.TenantId = @TenantId) OR (MSSOwners.TenantId IS NULL AND @TenantId IS NULL)) and 
				MSSOwners.SiteCollectionId = @SiteCollectionId and 
				MSSOwners.SiteId = @SiteId
			UNION 
			select Id, 1 as OwnerLevel -- Site Collection level
			from MSSOwners 
			where @IncludeLevels & 8 = 8 and 
				MSSOwners.FarmId = @FarmId and 
				((MSSOwners.TenantId = @TenantId) OR (MSSOwners.TenantId IS NULL AND @TenantId IS NULL)) and 
				MSSOwners.SiteCollectionId = @SiteCollectionId and 
				MSSOwners.SiteId is null
			UNION 
			select Id, 2 as OwnerLevel -- Tenant level
			from MSSOwners 
			where @IncludeLevels & 4 = 4 and 
				MSSOwners.FarmId = @FarmId and 
				MSSOwners.TenantId = @TenantId and 
				MSSOwners.SiteCollectionId is null and 
				MSSOwners.SiteId is null
			UNION 
			select Id, 3 as OwnerLevel -- SSA level
			from MSSOwners 
			where @IncludeLevels & 2 = 2 and 
			MSSOwners.FarmId is null and MSSOwners.TenantId is null and MSSOwners.SiteCollectionId is null and MSSOwners.SiteId is null
			UNION 
			select Id, case 
					when MSSOwners.FarmId is not null and MSSOwners.SiteCollectionId is not null and MSSOwners.SiteId is not null then 0
					when MSSOwners.FarmId is not null and MSSOwners.SiteCollectionId is not null and MSSOwners.SiteId is null then 1
					when MSSOwners.TenantId is not null then 2
					else 3
				end as OwnerLevel 
			from MSSOwners 
			where @IncludeLevels & 32 = 32 and @SiteId is null and
			(MSSOwners.FarmId = @FarmId OR @FarmId is null ) and 
				((MSSOwners.TenantId = @TenantId) OR @TenantId IS NULL) and 
				(MSSOwners.SiteCollectionId = @SiteCollectionId or @SiteCollectionId is null) 
		) as h
        order by OwnerLevel		
)
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'function_MSS_GetOwnerHierarchyForIds') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.function_MSS_GetOwnerHierarchyForIds
GO
CREATE FUNCTION dbo.function_MSS_GetOwnerHierarchyForIds (
    @OwnerIds dbo.MSSOwnerIdsTableType READONLY,
    @IncludeLevels tinyint)
RETURNS TABLE	
AS
RETURN
(
        with Owners(Id, FarmId, TenantId, SiteCollectionId, SiteId)
        as
        (
            select Id, FarmId, TenantId, SiteCollectionId, SiteId
            from MSSOwners inner join @OwnerIds o
            on MSSOwners.Id = o.OwnerId
        )
    	select MSSOwners.Id, 
            case 
                when o.FarmId is not null and o.SiteCollectionId is not null and o.SiteId is not null then 0
		        when o.FarmId is not null and o.SiteCollectionId is not null and o.SiteId is null then 1
                when o.TenantId is not null then 2
                else 3
            end as OwnerLevel
	    from MSSOwners inner join Owners o
	        on (MSSOwners.SiteId = o.SiteId Or (MSSOwners.SiteId is null And o.SiteId is null))
	         And (MSSOwners.SiteCollectionId = o.SiteCollectionId Or (MSSOwners.SiteCollectionId is null And o.SiteCollectionId is null))
	         And (MSSOwners.TenantId = o.TenantId Or (MSSOwners.TenantId is null And o.TenantId is null))
	         And (MSSOwners.FarmId = o.FarmId Or (MSSOwners.FarmId is null And o.FarmId is null))
        UNION
		select MSSOwners.Id, 0 as OwnerLevel -- Site level
		from MSSOwners inner join Owners o 
		on (@IncludeLevels & 16 = 16) and 
			MSSOwners.FarmId = o.FarmId and 
			((MSSOwners.TenantId = o.TenantId) OR (MSSOwners.TenantId IS NULL AND o.TenantId IS NULL)) and 
			MSSOwners.SiteCollectionId = o.SiteCollectionId and 
			MSSOwners.SiteId = o.SiteId
		UNION 
		select MSSOwners.Id, 1 as OwnerLevel -- Site Collection level
		from MSSOwners inner join Owners o
		on @IncludeLevels & 8 = 8 and 
			MSSOwners.FarmId = o.FarmId and 
			((MSSOwners.TenantId = o.TenantId) OR (MSSOwners.TenantId IS NULL AND o.TenantId IS NULL)) and 
			MSSOwners.SiteCollectionId = o.SiteCollectionId and 
			MSSOwners.SiteId is null
		UNION 
		select MSSOwners.Id, 2 as OwnerLevel -- Tenant level
		from MSSOwners inner join Owners o
		on @IncludeLevels & 4 = 4 and 
			MSSOwners.FarmId = o.FarmId and 
			MSSOwners.TenantId = o.TenantId and 
			MSSOwners.SiteCollectionId is null and 
			MSSOwners.SiteId is null
		UNION 
		select MSSOwners.Id, 3 as OwnerLevel -- SSA level
		from MSSOwners inner join Owners o
		on @IncludeLevels & 2 = 2 and 
		    MSSOwners.FarmId is null and MSSOwners.TenantId is null and MSSOwners.SiteCollectionId is null and MSSOwners.SiteId is null
)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddOrUpdateQueryRuleGroupMembership' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddOrUpdateQueryRuleGroupMembership
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddQueryRuleGroup' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddQueryRuleGroup
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryRuleGroup' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryRuleGroup
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RemoveQueryRuleGroup' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RemoveQueryRuleGroup
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSGroupMembersType') DROP TYPE dbo.MSSGroupMembersType
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSGroupMembersType') CREATE TYPE dbo.MSSGroupMembersType AS TABLE (
    [GroupId] [uniqueidentifier] NOT NULL,
    [QueryRuleId] [uniqueidentifier] NOT NULL,
    [Order] [tinyint] NOT NULL,
    [ProcessingDirective] [tinyint] NOT NULL)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_FindOrCreateOwner' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_FindOrCreateOwner
GO
CREATE PROCEDURE dbo.proc_MSS_FindOrCreateOwner (
	@FarmId uniqueidentifier,
	@TenantId uniqueidentifier,
	@SiteCollectionId uniqueidentifier,
	@SiteId uniqueidentifier,
    @CreateIfNotFound bit, 
	@OwnerId uniqueidentifier OUTPUT)
AS
	set nocount on
	set @OwnerId = NULL
	--Find Owner, if owner doesnt exist create one
	select @OwnerId = Id
	from MSSOwners
	where (SiteId = @SiteId Or ((SiteId is null OR SiteId = '00000000-0000-0000-0000-000000000000') And (@SiteId is null OR @SiteId = '00000000-0000-0000-0000-000000000000')))
	 And (SiteCollectionId = @SiteCollectionId Or ((SiteCollectionId is null OR SiteCollectionId = '00000000-0000-0000-0000-000000000000') And (@SiteCollectionId is null OR @SiteCollectionId = '00000000-0000-0000-0000-000000000000')))
	 And (TenantId = @TenantId Or ((TenantId is null OR TenantId = '00000000-0000-0000-0000-000000000000') And (@TenantId is null OR @TenantId = '00000000-0000-0000-0000-000000000000')))
	 And (FarmId = @FarmId Or ((FarmId is null OR FarmId = '00000000-0000-0000-0000-000000000000') And (@FarmId is null OR @FarmId = '00000000-0000-0000-0000-000000000000')))
	if @OwnerId is null AND @CreateIfNotFound = 1
	begin
		set @OwnerId = NewId()
		insert into MSSOwners
		(
			[Id], [FarmId], [TenantId], [SiteCollectionId], [SiteId]
		)
		values
		(
			@OwnerId, @FarmId, @TenantId, @SiteCollectionId, @SiteId
		)	
	end
GO
CREATE PROCEDURE dbo.proc_MSS_AddOrUpdateQueryRuleGroupMembership (
    @QueryRules dbo.MSSGroupMembersType READONLY,
    @GroupId uniqueidentifier,
    @OwnerId uniqueidentifier)
AS
    -- process rules which are removed from the group, set IsBestBetOnly to 1 if they are best bet only
    -- while in the group IsBestBetOnly=0
    ;with BestBetOnlyQueryRule(Id)
    as
    (
        select QueryRuleId from MSSQueryRuleGroupMembership as gm 
        where gm.GroupId = @GroupId
            and gm.QueryRuleId not in (select QueryRuleId from @QueryRules)
            and not exists (select 1 from MSSQueryActions as qa where qa.QueryRuleId=gm.QueryRuleId and [Type]!=2)      -- no action other than bestbet
            and not exists (select 1 from MSSQueryConditions as qc where qc.QueryRuleId=gm.QueryRuleId and [Type]!=0)  -- no condition other than keyword
    )
    update MSSQueryRules set IsBestBetOnly=1, LastModified=GETUTCDATE()
    where Id in (select Id from BestBetOnlyQueryRule)
    set nocount on
    merge MSSQueryRuleGroupMembership as t
    using @QueryRules as s
    on t.QueryRuleId = s.QueryRuleId And t.GroupId = s.GroupId
    when matched then
        update set
            [Order] = s.[Order],
            ProcessingDirective = s.ProcessingDirective
    when not matched by target then
        insert
        (GroupId, QueryRuleId, OwnerId, [Order], ProcessingDirective)
        values (@GroupId, s.QueryRuleId, @OwnerId, s.[Order], s.ProcessingDirective)
    when not matched by source And t.GroupId = @GroupId then
        delete;
    --if a rule is in a group, it is not best bet only and must be loaded in the query config cache!
    update MSSQueryRules set IsBestBetOnly=0, LastModified=GETUTCDATE()
    where Id in (select QueryRuleId from @QueryRules)
GO
CREATE PROCEDURE dbo.proc_MSS_AddQueryRuleGroup (
    @Id uniqueidentifier,
    @Name nvarchar(256),
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier,
    @QueryRules dbo.MSSGroupMembersType READONLY,
    @OwnerId uniqueidentifier OUTPUT,
    @LastModified datetime OUTPUT
)
AS
    set nocount on
    set xact_abort on
    begin transaction
    set @OwnerId = NULL
    set @LastModified = GETUTCDATE()
    exec proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId output
    insert into MSSQueryRuleGroups
    (
        [Id], [Name], [OwnerId], [LastModified]
    )
    values
    (
        @Id, @Name, @OwnerId, @LastModified
    )
    --Should this check be done in SQL???
    -- check if we are trying to include any rules that are not at the same owner level
    select top 1 1
                from @QueryRules as m
                join MSSQueryRules as r on r.Id = m.QueryRuleId
                where r.OwnerId <> @OwnerId
    if @@RowCount > 0
    begin
        raiserror('Search.QueryRuleNotAtSameLevel', 16, 0)
        rollback transaction
        return
    end
    --check if another group at the same level already has any of these query rules as members
    select top 1 1
                from @QueryRules as r
                join MSSQueryRuleGroupMembership as m on r.QueryRuleId = m.QueryRuleId
                where m.OwnerId = @OwnerId And r.GroupId <> m.GroupId
    if @@RowCount > 0
    begin
        raiserror('Search.QueryRuleInGroupAtSameLevel', 16, 0)
        rollback transaction
        return
    end
    exec proc_MSS_AddOrUpdateQueryRuleGroupMembership @QueryRules, @Id, @OwnerId
    commit transaction
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateQueryRuleGroup (
    @Id uniqueidentifier,
    @Name nvarchar(256),
    @OwnerId uniqueidentifier,
    @QueryRules dbo.MSSGroupMembersType READONLY,
    @SeenLastModified datetime,
    @LastModified datetime OUTPUT
)
AS
    set nocount on
    set xact_abort on
    begin transaction
    set @LastModified = GETUTCDATE()
    update MSSQueryRuleGroups
    set
        Name = @Name,
        LastModified = @LastModified
    where Id = @Id And LastModified = @SeenLastModified
    if @@RowCount = 0
    begin
        raiserror('Search.ConcurrencyConflict', 16, 0)
        rollback transaction
        return
    end
    --Should this check be done in SQL???
    -- check if we are trying to include any rules that are not at the same owner level
    select top 1 1
                from @QueryRules as m
                join MSSQueryRules as r on r.Id = m.QueryRuleId
                where r.OwnerId <> @OwnerId
    if @@RowCount > 0
    begin
        raiserror('Search.QueryRuleNotAtSameLevel', 16, 0)
        rollback transaction
        return
    end
    --check if another group at the same level already has any of these query rules as members
    select top 1 1
                from @QueryRules as r
                join MSSQueryRuleGroupMembership as m on r.QueryRuleId = m.QueryRuleId
                where m.OwnerId = @OwnerId And r.GroupId <> m.GroupId
    if @@RowCount > 0
    begin
        raiserror('Search.QueryRuleInGroupAtSameLevel', 16, 0)
        rollback transaction
        return
    end
    exec proc_MSS_AddOrUpdateQueryRuleGroupMembership @QueryRules, @Id, @OwnerId
    if not exists (
        select 1 from MSSQueryRuleGroupMembership m
        where m.GroupId = @Id 
        )
    begin
        delete MSSQueryRuleGroups
        where Id = @Id
        delete MSSImportMap where ImportedId = @Id
    end
	commit transaction
GO
CREATE PROCEDURE dbo.proc_MSS_RemoveQueryRuleGroup (
    @Id uniqueidentifier,
    @OwnerId uniqueidentifier,	
    @SeenLastModified datetime
)
AS
    set nocount on
    set xact_abort on
    begin transaction
    declare @QueryRules dbo.MSSGroupMembersType
    --  set IsBestBetOnly to 1 if there is something besides the best bet on the rule
    --  currently all rules in the group have IsBestBetOnly=0
    ;with BestBetOnlyQueryRule(Id)
    as
    (
        select QueryRuleId from MSSQueryRuleGroupMembership as gm
        where gm.GroupId = @Id
            and not exists (select 1 from MSSQueryActions as qa where qa.QueryRuleId=gm.QueryRuleId and [Type]!=2)      -- no action other than bestbet
            and not exists (select 1 from MSSQueryConditions as qc where qc.QueryRuleId=gm.QueryRuleId and [Type]!=0)  -- no condition other than keyword
    )
    update MSSQueryRules set IsBestBetOnly=1, LastModified=GETUTCDATE()
    where Id in (select Id from BestBetOnlyQueryRule)
	delete MSSQueryRuleGroupMembership
	where GroupId = @Id
    delete MSSImportMap where ImportedId = @Id
	delete MSSQueryRuleGroups
	where Id = @Id And LastModified = @SeenLastModified And OwnerId = @OwnerId
	if @@RowCount = 0
	begin
		raiserror('Search.ConcurrencyConflict', 16, 0)
		rollback transaction
		return
	end	
    delete MSSImportMap where ImportedId = @Id
	commit transaction
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryRuleGroups' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryRuleGroups
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryRuleGroups (
	@FarmId uniqueidentifier,
	@TenantId uniqueidentifier,
	@SiteCollectionId uniqueidentifier,
	@SiteId uniqueidentifier,
	@IncludeInheritedGroups bit,
    @IncludeGroupsForLowerLevels bit)
AS
    set nocount on
    declare @LastError int
    declare @Owners table (Id uniqueidentifier not null, OwnerLevel tinyint);
    declare @IncludeLevels tinyint
    set @IncludeLevels = 
        case 
            when @IncludeInheritedGroups = 0 then 0
            else 2 | 4 | 8 | 16
        end
    if @IncludeGroupsForLowerLevels = 1
        set @IncludeLevels = @IncludeLevels | 32
	insert into @Owners
	select Id, OwnerLevel from function_MSS_GetOwnerHierarchy (@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    --get the owners details
    select Id, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSOwners
    where Id in (select Id from @Owners)
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    --get the groups
    select Id, Name, OwnerId, LastModified, CreationDate
    from MSSQueryRuleGroups
    where OwnerId in (select Id as OwnerId from @Owners)
    order by LastModified desc
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    --get the associated rules
    declare @QueryRuleIds dbo.MSSQueryRuleIdsTableType
    insert into @QueryRuleIds
    select m.QueryRuleId, IsActive = 1, o.OwnerLevel
    from MSSQueryRuleGroupMembership as m
    inner join @Owners o
    on m.OwnerId = o.Id
    order by o.OwnerLevel, m.GroupId, m.[Order]
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    exec @LastError = proc_MSS_GetQueryRulesForGroups @FarmId, @TenantId, @SiteCollectionId, @SiteId, @QueryRuleIds
    if @LastError <> 0
    begin 
        return @LastError
    end
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryConfigurationForConsumer' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryConfigurationForConsumer
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryConfigurationForConsumer (
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier,
    @SourceId uniqueidentifier,
    @IncludeLevels tinyint,
    @IncludeInactive bit, 
    @IncludeBestBetOnly bit = 0)
AS
    -- output of this stored proc is processed in at least two places:
    --     QueryPipelineCacheManager.ReadQueryConfigDataFromDb()
    --     ExportImportOperations.LoadQueryConfigurationFromDb()
    -- please update both if this stored proc is modified!
        set nocount on
    declare @LastError int
    declare @Owners table (Id uniqueidentifier not null, OwnerLevel tinyint);
    declare @QueryRuleIds dbo.MSSQueryRuleIdsTableType
    --
    insert into @Owners
    select Id, OwnerLevel from 
    function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
    -- prepare query rule ids
    declare @ActiveQueryRule table( Id uniqueidentifier not null, OwnerLevel tinyint)
    insert into @ActiveQueryRule (Id, OwnerLevel)
    select r.Id, o1.OwnerLevel
    from MSSQueryRules as r
    join @Owners as o1 on o1.Id = r.OwnerId
    where not exists
    (
        select 1 from MSSQueryRuleConsumerOptOut as c 
        where c.QueryRuleId = r.Id And 
        c.ConsumerId in (select Id as ConsumerId from @Owners)
    )
    insert into @QueryRuleIds
    select r.Id, IsActive = 1, ar.OwnerLevel
    from MSSQueryRules as r
    join @ActiveQueryRule ar on ar.Id = r.Id
    where r.IsBestBetOnly = 0
    if @IncludeBestBetOnly = 1
    begin
       insert into @QueryRuleIds
       select r.Id, IsActive = 1, ar.OwnerLevel
       from MSSQueryRules as r
       join @ActiveQueryRule ar on ar.Id = r.Id
       where r.IsBestBetOnly = 1
    end 
    if @IncludeInactive = 1
    begin
        declare @InactiveQueryRule table( Id uniqueidentifier not null, OwnerLevel tinyint)
        insert into @InactiveQueryRule (Id, OwnerLevel)
        select r.Id, o1.OwnerLevel
        from MSSQueryRules as r
        join @Owners as o1 on o1.Id = r.OwnerId
        where exists
        (
           select 1 from MSSQueryRuleConsumerOptOut as c 
           where c.QueryRuleId = r.Id And 
           c.ConsumerId in (select Id as ConsumerId from @Owners)
        )
       insert into @QueryRuleIds
       select r.Id, IsActive = 0, ir.OwnerLevel
       from MSSQueryRules as r
       join @InactiveQueryRule ir on ir.Id = r.Id
       where r.IsBestBetOnly = 0
       if @IncludeBestBetOnly = 1
       begin
          insert into @QueryRuleIds
          select r.Id, IsActive = 0, ir.OwnerLevel
          from MSSQueryRules as r
          join @InactiveQueryRule ir on ir.Id = r.Id
          where r.IsBestBetOnly = 1
       end
    end
    -- Query Rules
    select MSSOwners.Id, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSOwners 
    join @Owners as o on MSSOwners.Id = o.Id
    order by o.OwnerLevel
    exec proc_MSS_GetQueryRulesForIds @QueryRuleIds
    --Sources and Providers
    -- just load all providers, no need to update them later...
    SELECT DISTINCT
        p.Id
        ,p.DisplayName
        ,p.FlowName
        ,p.Name
        ,p.IsRemote
    FROM dbo.MSSProviders p
    SELECT 
        s1.Id                   
        ,s1.Active               
        ,s1.AuthInfoType         
        ,s1.AuthInfoData         
        ,s1.BuiltIn              
        ,s1.ConnectionTimeout
        ,s1.ConnectionUrlTemplate
        ,s1.CreatedDate          
        ,s1.Description          
        ,s1.IndexOffset
        ,s1.LastModifiedDate     
        ,s1.MaximumResponseLength     
        ,s1.Name                        
        ,s1.ProviderId
        ,s1.OwnerId  
        ,MSSOwners.SiteId
        ,MSSOwners.SiteCollectionId
        ,MSSOwners.TenantId
        ,MSSOwners.FarmId
        ,MSSOwners.DisableInheritance
    FROM MSSSources s1
    inner join @Owners o1 on o1.Id = s1.OwnerId
    inner join MSSOwners on MSSOwners.Id = o1.Id
    order by o1.OwnerLevel
    select  qt.Id
        ,qt.SourceId
        ,qt.QueryLanguage
        ,qt.QueryTemplate
        ,qt.Properties
        ,qt.IsSystem
        ,qt.ParentId
        ,qt.ParentType
        ,qt.OwnerId
    from dbo.MSSQueryTransforms qt
    inner join MSSSources s1 on qt.ParentId = s1.Id
    inner join @Owners o1 on o1.Id = s1.OwnerId
    select  qex.Id
            ,qex.ParentId
            ,qex.PropertyName
            ,qex.Expression
            ,qex.ExpressionFields
    from dbo.MSSQueryPropertyExpressions qex
    inner join dbo.MSSQueryTransforms qt
    on qex.ParentId = qt.Id
    inner join MSSSources s1 on qt.ParentId = s1.Id
    inner join @Owners o1 on o1.Id = s1.OwnerId
    order by o1.OwnerLevel, qex.ParentId, qex.[Order]
    -- result types
	SELECT 
		RT.[ID], 
		RT.[InternalID], 
		RT.[Name], 
		RT.[Rules], 
		RT.[RulePriority], 
		RT.[DisplayProperties], 
        RT.[DisplayTemplateUrl],
		RT.[BuiltIn], 
		RT.[SourceID], 
		RT.[LastModifiedDate], 
	    RT.[OptimizeForFrequentUse],
		O.SiteId , O.SiteCollectionId , O.TenantId , O.FarmId , O.DisableInheritance
	FROM [dbo].[MSSResultItemTypes] RT
		INNER JOIN [MSSOwners] O on O.Id = RT.[OwnerID]
		INNER JOIN @Owners o1 on o1.Id = RT.[OwnerID]
	select rm.InternalModelId
		,rm.ModelId
        ,rm.IsDefault
        ,MSSOwners.SiteId
        ,MSSOwners.SiteCollectionId
        ,MSSOwners.TenantId
        ,MSSOwners.FarmId
        ,MSSOwners.DisableInheritance
		FROM MSSTuningRankingModels rm
	inner join @Owners o on o.Id = rm.OwnerId
	inner join MSSOwners on MSSOwners.Id = o.Id
	order by o.OwnerLevel
    -- Consumer opt out
    select QueryRuleId, MSSOwners.Id as OwnerId, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSQueryRuleConsumerOptOut
    join MSSOwners on MSSOwners.Id = MSSQueryRuleConsumerOptOut.ConsumerId
    inner join @Owners o1 on MSSOwners.Id = o1.Id
	select r.Id
            ,r.OwnerId
            ,r.DisplayName
            ,r.Description
            ,r.DeleteIfUnused
            ,r.LastModified
            ,MSSOwners.SiteId
            ,MSSOwners.SiteCollectionId
            ,MSSOwners.TenantId
            ,MSSOwners.FarmId
            ,MSSOwners.DisableInheritance
	from MSSUserSegments as r
	join @Owners as o1 on o1.Id = r.OwnerId
	inner join MSSOwners on MSSOwners.Id = o1.Id
    order by o1.OwnerLevel
	select t.UserSegmentId,  t.TermId
	from MSSUserSegmentTerms as t
    inner join MSSUserSegments r
    on t.UserSegmentId = r.Id
	join @Owners as o1 on o1.Id = r.OwnerId
    order by o1.OwnerLevel, t.UserSegmentId
    SELECT 
        s1.SourceId                   
        ,s1.OwnerId  
        ,MSSOwners.SiteId
        ,MSSOwners.SiteCollectionId
        ,MSSOwners.TenantId
        ,MSSOwners.FarmId
        ,MSSOwners.DisableInheritance
    FROM MSSDefaultSources s1
    inner join @Owners o1 on o1.Id = s1.OwnerId
    inner join MSSOwners on MSSOwners.Id = o1.Id
    order by o1.OwnerLevel
    select MSSOwners.Id as OwnerId, FarmId, TenantId, SiteCollectionId, SiteId, q.LastModified, NULL, DisableInheritance
    from MSSModifiedQueryParameters q
    inner join @Owners o1 on o1.Id = q.OwnerId
    inner join MSSOwners on MSSOwners.Id = q.OwnerId
    order by o1.OwnerLevel
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryParameterSpecification' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryParameterSpecification
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryParameterSpecification (
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier,
    @IncludeHigherLevels tinyint)
AS
    set nocount on
    declare @LastError int
    declare @Owners table (Id uniqueidentifier not null, OwnerLevel tinyint);
    declare @IncludeLevels tinyint
    set @IncludeLevels = 
        case 
            when @IncludeHigherLevels = 0 then 0
            else 2 | 4 | 8 | 16
        end
    --
    insert into @Owners
    select Id, OwnerLevel from 
    function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    --get the owners details
    select Id, FarmId, TenantId, SiteCollectionId, SiteId, q.LastModified, NULL, DisableInheritance 
    from MSSOwners o 
        left outer join MSSModifiedQueryParameters q on o.Id = q.OwnerId 
    where Id in (select Id from @Owners)
    select distinct OwnerId, ParameterName
    from MSSQueryParameters
    where OwnerId in (select Id from @Owners)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryCertParameterSpecification' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryCertParameterSpecification
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryCertParameterSpecification (
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier,
    @IncludeHigherLevels tinyint)
AS
    set nocount on
    declare @LastError int
    declare @Owners table (Id uniqueidentifier not null, OwnerLevel tinyint);
    declare @IncludeLevels tinyint
    set @IncludeLevels = 
        case 
            when @IncludeHigherLevels = 0 then 0
            else 2 | 4 | 8 | 16
        end
    --
    insert into @Owners
    select Id, OwnerLevel from 
    function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    --get the cert parameter details
    select Id, FarmId, TenantId, SiteCollectionId, SiteId, q.LastModified, NULL, DisableInheritance 
    from MSSOwners o 
        left outer join MSSModifiedQueryParameters q on o.Id = q.OwnerId 
    where Id in (select Id from @Owners)
    select distinct OwnerId, AuthInfoData
    from MSSSources
    where OwnerId in (select Id from @Owners) and AuthInfoType = 10
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetUpdatedQueryParameterSpecifications' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetUpdatedQueryParameterSpecifications
GO
CREATE PROCEDURE dbo.proc_MSS_GetUpdatedQueryParameterSpecifications (
    @OwnerIds dbo.MSSOwnerIdsTableType READONLY,
    @FromTimestamp datetime)
AS
    set nocount on
    declare @LastError int
    declare @Owners table (Id uniqueidentifier not null, OwnerLevel tinyint);
    declare @IncludeLevels tinyint
    set @IncludeLevels = 2 | 4 | 8 | 16
    --
    insert into @Owners
    select Id, OwnerLevel from 
    function_MSS_GetOwnerHierarchyForIds(@OwnerIds, @IncludeLevels) o
    inner join MSSModifiedQueryParameters q
    on o.Id = q.OwnerId and q.LastModified > @FromTimestamp
    select @LastError = @@ERROR
    if @LastError <> 0
    begin 
        return @LastError
    end
    --get the owners details
    select o.Id, FarmId, TenantId, SiteCollectionId, SiteId, q.LastModified, case when d.Id is NULL then null else CAST(1 as bit) end as IsDeleted, DisableInheritance
    from MSSOwners o inner join MSSModifiedQueryParameters q
    on o.Id = q.OwnerId 
    left join MSSOwnersToDelete d
    on o.Id = d.Id
    where o.Id in (select Id from @Owners)
    select distinct OwnerId, ParameterName
    from MSSQueryParameters
    where OwnerId in (select Id from @Owners)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetResultItemTypesModifications' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetResultItemTypesModifications
GO
CREATE PROCEDURE dbo.proc_MSS_GetResultItemTypesModifications (@LastTime DateTime)
AS
	SET NOCOUNT ON;
	SELECT 
		RT.[ID], 
		RT.[InternalID], 
		RT.[Name], 
		RT.[Rules], 
		RT.[RulePriority], 
		RT.[DisplayProperties], 
		RT.[BuiltIn], 
		RT.[SourceID], 
		RT.[LastModifiedDate], 
        RT.[OptimizeForFrequentUse],
		RT.[DisplayTemplateUrl],
		O.SiteId , O.SiteCollectionId , O.TenantId , O.FarmId , O.DisableInheritance
	FROM [dbo].[MSSResultItemTypes] RT
		JOIN [MSSOwners] O on O.Id = RT.[OwnerID]
	WHERE RT.[LastModifiedDate] >= @LastTime
	RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetConfiguredOwners' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetConfiguredOwners
GO
CREATE PROCEDURE dbo.proc_MSS_GetConfiguredOwners 
AS
    select FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSOwnersConfigured as oc 
    join MSSOwners as o on oc.OwnerId=o.Id
    UNION
    select FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSOwners
    where DisableInheritance=1
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_MarkOwnerAsConfigured' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_MarkOwnerAsConfigured
GO
CREATE PROCEDURE dbo.proc_MSS_MarkOwnerAsConfigured (@OwnerId uniqueidentifier)
AS
    if not exists (select 1 from MSSOwnersConfigured where OwnerId=@OwnerId)
    begin
        insert into MSSOwnersConfigured (OwnerId, CreateTime) values (@OwnerId, GETUTCDATE())
    end
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_CheckIfOwnerIsConfigured' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_CheckIfOwnerIsConfigured
GO
CREATE PROCEDURE dbo.proc_MSS_CheckIfOwnerIsConfigured (@OwnerId uniqueidentifier)
AS
    -- call this after deletes and updates
    if  not exists (select 1 from MSSQueryRules              where OwnerId=@OwnerId)
    and not exists (select 1 from MSSQueryTransforms         where OwnerId=@OwnerId)
    and not exists (select 1 from MSSSources                 where OwnerId=@OwnerId)
    and not exists (select 1 from MSSQueryRuleConsumerOptOut where ConsumerId=@OwnerId)
    and not exists (select 1 from MSSResultItemTypes         where OwnerID=@OwnerId)
    begin
        delete from MSSOwnersConfigured where (OwnerId = @OwnerId)
    end
    else  
        exec proc_MSS_MarkOwnerAsConfigured @OwnerId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryParametersTimestampForOwner' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryParametersTimestampForOwner
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateQueryParametersTimestampForOwner (@OwnerId uniqueidentifier)
AS
    if not exists (select 1 from MSSModifiedQueryParameters where OwnerId = @OwnerId)
    begin
        insert into MSSModifiedQueryParameters values (@OwnerId, GETUTCDATE())
    end
    else
    begin
        update MSSModifiedQueryParameters set LastModified = GETUTCDATE()
        where OwnerId = @OwnerId
    end
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryConfigurationModifications' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryConfigurationModifications
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryConfigurationModifications (@LastTime DateTime)
AS
    declare @QueryRuleIds dbo.MSSQueryRuleIdsTableType
    select GETUTCDATE()  
    -- Configured Owners
    select FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSOwnersConfigured as oc 
    join MSSOwners as o on oc.OwnerId=o.Id
    where oc.CreateTime >= @LastTime
    UNION
    select FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSOwners 
    where DisableInheritance=1 and LastModified >= @LastTime
    -- Modified owners
    select Id, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSOwners 
    where LastModified >= @LastTime
    -- Added/Updated QueryRules
    insert into @QueryRuleIds
    select r.Id, IsActive = 1, 
                case 
                    when o.FarmId is not null and o.SiteCollectionId is not null and o.SiteId is not null then 0
                    when o.FarmId is not null and o.SiteCollectionId is not null and o.SiteId is null then 1
                    when o.TenantId is not null then 2
                    else 3
                end as OwnerLevel
    from MSSQueryRules as r
    join MSSOwners as o on r.OwnerId=o.Id
    where r.LastModified >= @LastTime
    select distinct MSSOwners.Id, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSOwners 
    join MSSQueryRules on MSSQueryRules.OwnerId=MSSOwners.Id
    join @QueryRuleIds as qr on MSSQueryRules.Id = qr.QueryRuleId
    exec proc_MSS_GetQueryRulesForIds @QueryRuleIds
    -- Deleted Query Rules
    select MSSDeletedQueryRules.Id as RecId, MSSOwners.Id as OwnerId, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSDeletedQueryRules 
    join MSSOwners on MSSOwners.Id = MSSDeletedQueryRules.OwnerId
    where DeleteTime >= @LastTime
    -- Added/Updated Sources
    declare @Sources table (Id uniqueidentifier not null);    
    insert into @Sources
    select Id
    from MSSSources
    where LastModifiedDate >= @LastTime
    SELECT 
        s1.Id                   
        ,s1.Active               
        ,s1.AuthInfoType         
        ,s1.AuthInfoData         
        ,s1.BuiltIn              
        ,s1.ConnectionTimeout
        ,s1.ConnectionUrlTemplate
        ,s1.CreatedDate          
        ,s1.Description          
        ,s1.IndexOffset
        ,s1.LastModifiedDate     
        ,s1.MaximumResponseLength
        ,s1.Name                        
        ,s1.ProviderId
        ,s1.OwnerId  
        ,MSSOwners.SiteId
        ,MSSOwners.SiteCollectionId
        ,MSSOwners.TenantId
        ,MSSOwners.FarmId
        ,MSSOwners.DisableInheritance
    FROM MSSSources s1
    inner join @Sources as s on s.Id=s1.Id
    inner join MSSOwners on MSSOwners.Id = s1.OwnerId
    WHERE s1.LastModifiedDate >= @LastTime
    select  qt.Id
        ,qt.SourceId
        ,qt.QueryLanguage
        ,qt.QueryTemplate
        ,qt.Properties
        ,qt.IsSystem
        ,qt.ParentId
        ,qt.ParentType
        ,qt.OwnerId
    from dbo.MSSQueryTransforms qt
    inner join @Sources as s on qt.ParentId = s.Id
    select  qex.Id
            ,qex.ParentId
            ,qex.PropertyName
            ,qex.Expression
            ,qex.ExpressionFields
    from dbo.MSSQueryPropertyExpressions qex
    inner join dbo.MSSQueryTransforms qt
    on qex.ParentId = qt.Id
    inner join @Sources as s on qt.ParentId = s.Id
    order by qex.ParentId, qex.[Order]
    -- Deleted Sources
    select MSSDeletedSources.Id as RecId, MSSOwners.Id as OwnerId, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSDeletedSources  
    join MSSOwners on MSSOwners.Id = MSSDeletedSources.OwnerId
    where DeleteTime >= @LastTime
    -- Added/Updated ResultItemTypes
    exec proc_MSS_GetResultItemTypesModifications @LastTime
    -- Deleted ResultItemTypes
    select MSSDeletedResultItemTypes.Id as RecId, MSSOwners.Id as OwnerId, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSDeletedResultItemTypes  
    join MSSOwners on MSSOwners.Id = MSSDeletedResultItemTypes.OwnerId
    where DeleteTime >= @LastTime
    select rm.InternalModelId
        ,rm.ModelId
        ,rm.IsDefault
        ,MSSOwners.SiteId
        ,MSSOwners.SiteCollectionId
        ,MSSOwners.TenantId
        ,MSSOwners.FarmId
        ,MSSOwners.DisableInheritance
        FROM MSSTuningRankingModels rm
    inner join MSSOwners on MSSOwners.Id = rm.OwnerId
    inner join MSSRankingModels on MSSRankingModels.ModelId = rm.InternalModelId
    where MSSRankingModels.LastModified >= @LastTime
    -- Consumer Opt out modifications
    select QueryRuleId, MSSOwners.Id as OwnerId, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSModifiedQueryRuleOptOuts moo
    inner join MSSOwners on MSSOwners.Id = moo.ConsumerId
    left outer join MSSQueryRuleConsumerOptOut oo on moo.ConsumerId = oo.ConsumerId
    where moo.ModifyTime >= @LastTime
    select r.Id
            ,r.OwnerId
            ,r.DisplayName
            ,r.Description
            ,r.DeleteIfUnused
            ,r.LastModified
            ,MSSOwners.SiteId
            ,MSSOwners.SiteCollectionId
            ,MSSOwners.TenantId
            ,MSSOwners.FarmId
            ,MSSOwners.DisableInheritance
	from MSSUserSegments as r
	inner join MSSOwners on MSSOwners.Id = r.OwnerId
    WHERE r.LastModified >= @LastTime
	select t.UserSegmentId,  t.TermId
	from MSSUserSegmentTerms as t
    inner join MSSUserSegments r
    on t.UserSegmentId = r.Id
	inner join MSSOwners on MSSOwners.Id = r.OwnerId
    WHERE r.LastModified >= @LastTime
    order by t.UserSegmentId
    select MSSDeletedUserSegments.Id as RecId, MSSOwners.Id as OwnerId, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSDeletedUserSegments  
    join MSSOwners on MSSOwners.Id = MSSDeletedUserSegments.OwnerId
    where DeleteTime >= @LastTime
    -- modified default sources
    select s.SourceId, MSSOwners.Id as OwnerId, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
    from MSSModifiedDefaultSources m
    inner join MSSOwners on MSSOwners.Id = m.OwnerId
    left outer join MSSDefaultSources s on s.OwnerId = m.OwnerId  -- so we get null SourceId for deleted records
    where m.LastModified >= @LastTime
    --modified query parameters
    select MSSOwners.Id as OwnerId, FarmId, TenantId, SiteCollectionId, SiteId, q.LastModified, NULL, DisableInheritance
    from MSSModifiedQueryParameters q
    inner join MSSOwners on MSSOwners.Id = q.OwnerId
    where q.LastModified >= @LastTime
    --updated bloom filters
    SELECT tenantId, popularQueries 
    FROM MSSQLogTenantData
    WHERE lastModified >= @LastTime
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RemoveQueryPipelineConfigurationForTenant' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RemoveQueryPipelineConfigurationForTenant
GO
CREATE PROCEDURE dbo.proc_MSS_RemoveQueryPipelineConfigurationForTenant(
    @TenantToCleanId UNIQUEIDENTIFIER
) AS
    SET NOCOUNT ON
    SET XACT_ABORT ON
    -- Do not continue for NULL, default, or empty tenant
    IF @TenantToCleanId is NULL OR @TenantToCleanId = '0C37852B-34D0-418E-91C6-2AC25AF4BE5B' OR @TenantToCleanId = '00000000-0000-0000-0000-000000000000'
        RETURN
    -- Temporary variables
    DECLARE @RC INT
    DECLARE @IDint INT
    DECLARE @Id UNIQUEIDENTIFIER
    DECLARE @OwnerId UNIQUEIDENTIFIER
    DECLARE @SeenLastModified DATETIME
    DECLARE @Name NVARCHAR(256)
    DECLARE @FarmId UNIQUEIDENTIFIER
    DECLARE @TenantId UNIQUEIDENTIFIER
    DECLARE @SiteCollectionId UNIQUEIDENTIFIER
    DECLARE @SiteId UNIQUEIDENTIFIER
    -- Temporary table to store the details of the owners that will be released
    DECLARE @ReleasedOwners TABLE (Id UNIQUEIDENTIFIER, FarmId UNIQUEIDENTIFIER, TenantId UNIQUEIDENTIFIER, SiteCollectionId UNIQUEIDENTIFIER, SiteId UNIQUEIDENTIFIER)
    INSERT INTO @ReleasedOwners
        SELECT Id, FarmId, TenantId, SiteCollectionId, SiteId
        FROM MSSOwners
        WHERE TenantId = @TenantToCleanId
            AND Id NOT IN (SELECT Id FROM MSSOwnersToDelete)
    IF @@RowCount = 0
        RETURN    -- No Owners to release
    ---- CLEAN RESULT SOURCES ----
    -- Temporary table to store the details of the Result Sources that must be deleted
    DECLARE @SourcesToDelete TABLE (Name NVARCHAR(256), FarmId UNIQUEIDENTIFIER, TenantId UNIQUEIDENTIFIER, SiteCollectionId UNIQUEIDENTIFIER, SiteId UNIQUEIDENTIFIER)
    INSERT INTO @SourcesToDelete
        SELECT s.Name AS Name
              ,o.FarmId AS FarmId
              ,o.TenantId AS TenantId
              ,o.SiteCollectionId AS SiteCollectionId
              ,o.SiteId AS SiteId
        FROM MSSSources s
            INNER JOIN @ReleasedOwners o
            ON s.OwnerId = o.Id
        WHERE s.BuiltIn <> 1    -- Builtin result source must not be deleted
    -- Delete Result Sources (deletes rows from MSSSources and MSSQueryTransforms)
    DECLARE sourcesToDeleteCursor CURSOR READ_ONLY FOR
        SELECT Name, FarmId, TenantId, SiteCollectionId, SiteId
        FROM @SourcesToDelete
    OPEN sourcesToDeleteCursor
    FETCH NEXT FROM sourcesToDeleteCursor INTO @Name, @FarmId, @TenantId, @SiteCollectionId, @SiteId
    WHILE @@FETCH_STATUS = 0
    BEGIN
        EXECUTE @RC = proc_MSS_DeleteResultSource @Name, @FarmId, @TenantId, @SiteCollectionId, @SiteId
        FETCH NEXT FROM sourcesToDeleteCursor INTO @Name, @FarmId, @TenantId, @SiteCollectionId, @SiteId
    END
    CLOSE sourcesToDeleteCursor
    DEALLOCATE sourcesToDeleteCursor
    ---- CLEAN QUERY RULES ----
    -- Temporary table to store the details of the Query Rules that must be deleted
    DECLARE @QueryRulesToDelete TABLE (Id NVARCHAR(256), OwnerId UNIQUEIDENTIFIER, SeenLastModified DATETIME)
    INSERT INTO @QueryRulesToDelete
        SELECT q.Id AS Id
              ,q.OwnerId AS OwnerId
              ,q.LastModified AS SeenLastModified
        FROM MSSQueryRules q
            INNER JOIN @ReleasedOwners o
            ON q.OwnerId = o.Id
        WHERE q.IsSystem <> 1    -- System query rules must not be deleted
    -- Delete Query Rules (deletes rows from MSSQueryRules, MSSBestBetResults, and MSSQueryTransforms)
    DECLARE queryRulesToDeleteCursor CURSOR READ_ONLY FOR
        SELECT Id, OwnerId, SeenLastModified
        FROM @QueryRulesToDelete
    OPEN queryRulesToDeleteCursor
    FETCH NEXT FROM queryRulesToDeleteCursor INTO @Id, @OwnerId, @SeenLastModified
    WHILE @@FETCH_STATUS = 0
    BEGIN
        EXECUTE @RC = proc_MSS_RemoveQueryRule @Id, @OwnerId, @SeenLastModified
        FETCH NEXT FROM queryRulesToDeleteCursor INTO @Id, @OwnerId, @SeenLastModified
    END
    CLOSE queryRulesToDeleteCursor
    DEALLOCATE queryRulesToDeleteCursor
    ---- CLEAN QUERY RULE GROUPS ----
    -- Temporary table to store the details of the Query Rule Groups that must be deleted
    DECLARE @QueryRuleGroupsToDelete TABLE (Id NVARCHAR(256), OwnerId UNIQUEIDENTIFIER, SeenLastModified DATETIME)
    INSERT INTO @QueryRuleGroupsToDelete
        SELECT q.Id AS Id
              ,q.OwnerId AS OwnerId
              ,q.LastModified AS SeenLastModified
        FROM MSSQueryRuleGroups q
            INNER JOIN @ReleasedOwners o
            ON q.OwnerId = o.Id
    -- Delete Query Rule Groups (deletes rows from MSSQueryRuleGroups)
    DECLARE queryRuleGroupsToDeleteCursor CURSOR READ_ONLY FOR
        SELECT Id, OwnerId, SeenLastModified
        FROM @QueryRuleGroupsToDelete
    OPEN queryRuleGroupsToDeleteCursor
    FETCH NEXT FROM queryRuleGroupsToDeleteCursor INTO @Id, @OwnerId, @SeenLastModified
    WHILE @@FETCH_STATUS = 0
    BEGIN
        EXECUTE @RC = proc_MSS_RemoveQueryRuleGroup @Id, @OwnerId, @SeenLastModified
        FETCH NEXT FROM queryRuleGroupsToDeleteCursor INTO @Id, @OwnerId, @SeenLastModified
    END
    CLOSE queryRuleGroupsToDeleteCursor
    DEALLOCATE queryRuleGroupsToDeleteCursor
    ---- CLEAN RESULT ITEM TYPES ----
    -- Temporary table to store the details of the Result Item Types that must be deleted
    DECLARE @ResultItemTypesToDelete TABLE (IDint INT, FarmId UNIQUEIDENTIFIER, TenantId UNIQUEIDENTIFIER, SiteCollectionId UNIQUEIDENTIFIER, SiteId UNIQUEIDENTIFIER)
    INSERT INTO @ResultItemTypesToDelete
        SELECT r.ID AS IDint
              ,o.FarmId AS FarmId
              ,o.TenantId AS TenantId
              ,o.SiteCollectionId AS SiteCollectionId
              ,o.SiteId AS SiteId
        FROM MSSResultItemTypes r
            INNER JOIN @ReleasedOwners o
            ON r.OwnerID = o.Id
        WHERE r.BuiltIn <> 1    -- Builtin result item types must not be deleted
    -- Delete Result Item Types (deletes rows from MSSResultItemTypes)
    DECLARE resultItemTypesToDeleteCursor CURSOR READ_ONLY FOR
        SELECT IDint, FarmId, TenantId, SiteCollectionId, SiteId
        FROM @ResultItemTypesToDelete
    OPEN resultItemTypesToDeleteCursor
    FETCH NEXT FROM resultItemTypesToDeleteCursor INTO @IDint, @FarmId, @TenantId, @SiteCollectionId, @SiteId
    WHILE @@FETCH_STATUS = 0
    BEGIN
        EXECUTE @RC = proc_MSS_DeleteResultItemType @IDint, @SiteId, @SiteCollectionId, @TenantId, @FarmId
        FETCH NEXT FROM resultItemTypesToDeleteCursor INTO @IDint, @FarmId, @TenantId, @SiteCollectionId, @SiteId
    END
    CLOSE resultItemTypesToDeleteCursor
    DEALLOCATE resultItemTypesToDeleteCursor
    ---- CLEAN THROTTLING DATA ----
    -- Mark throttling information to be deleted    
    UPDATE MSSClientTypeMappings
    SET IsDeleted = 1 WHERE TenantId = @TenantToCleanId
    UPDATE MSSQueryThrottlingSettings
    SET IsDeleted = 1 WHERE TenantId = @TenantToCleanId
    ---- STORE INFORMATTION FOR POST-PROCESSING ----
    -- Insert into MSSOwnersToDelete for owner deletion after cache update
    INSERT INTO MSSOwnersToDelete
        SELECT Id, GETUTCDATE()
        FROM @ReleasedOwners
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_CleanupQueryConfigurationOldRecords' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_CleanupQueryConfigurationOldRecords
GO
CREATE PROCEDURE dbo.proc_MSS_CleanupQueryConfigurationOldRecords (@KeepAfter DateTime)
AS
    delete MSSDeletedQueryRules where DeleteTime < @KeepAfter
    delete MSSDeletedSources  where DeleteTime < @KeepAfter
    delete MSSDeletedResultItemTypes  where DeleteTime < @KeepAfter
    delete MSSModifiedQueryRuleOptOuts where ModifyTime < @KeepAfter
    delete MSSOwnersConfigured where OwnerId in (select Id from MSSOwnersToDelete where ReleaseTime < @KeepAfter)
    delete MSSOwners where Id in (select Id from MSSOwnersToDelete where ReleaseTime < @KeepAfter)
    delete MSSDefaultSources where OwnerId in (select Id from MSSOwnersToDelete where ReleaseTime < @KeepAfter)	
    delete MSSOwnersToDelete where ReleaseTime < @KeepAfter
    delete MSSModifiedDefaultSources where LastModified < @KeepAfter 
    delete MSSDeletedUserSegments where DeleteTime < @KeepAfter
    exec proc_MSS_CleanupUnusedTaxonomyDictionaries 10 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_CleanupUnusedTaxonomyDictionaries' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_CleanupUnusedTaxonomyDictionaries
GO
CREATE PROCEDURE dbo.proc_MSS_CleanupUnusedTaxonomyDictionaries (@gracePeriodInMinutes int)
AS
    declare @old datetime
    set @old = DATEADD(minute, -@gracePeriodInMinutes, GETUTCDATE())
    delete MSSTaxonomyDictionaries
    where Id not in
        (
        select TaxonomyDictionary_DictionaryId 
        from MSSQueryConditions
        where TaxonomyDictionary_DictionaryId is not null
        ) 
        and LastUseTime < @old
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetContextConditions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetContextConditions
GO
CREATE PROCEDURE dbo.proc_MSS_GetContextConditions (@QueryRuleIds dbo.MSSQueryRuleIdsTableType READONLY)
AS
    set nocount on
    select Id, QueryRuleId, Expression, ExpressionFields, Type, ExtId1, ExtId2, ExtId3 
    from MSSContextConditions 
    where QueryRuleId in ( select QueryRuleId from @QueryRuleIds )
    order by QueryRuleId, [Order]
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBestBetsForQueryRules' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBestBetsForQueryRules
GO
CREATE PROCEDURE dbo.proc_MSS_GetBestBetsForQueryRules (
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier,
    @SourceId uniqueidentifier,
    @IncludeInherited bit,
    @ExcludeBestBetOnlyRules bit,
    @QueryRuleIds dbo.MSSQueryRuleIdsTableType READONLY,
    @QuerySegments dbo.MSSQuerySegmentsTableType READONLY)
AS
    set nocount on
    declare @LastError int
    declare @Owners table (Id uniqueidentifier not null, OwnerLevel tinyint);
    declare @BestBetQueryRuleIds dbo.MSSQueryRuleIdsTableType
    declare @BestBets table (Title nvarchar(100), Url nvarchar(2048), Description nvarchar(500), IsVisualBestBet bit, QueryRuleId uniqueidentifier, BestBestOrder tinyint identity);
    declare @IncludeLevels tinyint
    set @IncludeLevels =
        case
            when @IncludeInherited = 0 then 0
            else 2 | 4 | 8 | 16
        end
    insert into @Owners
    select Id, OwnerLevel from function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
    ;with ActiveQueryRule(Id, OwnerLevel)
    as
    (
        select r.Id, o1.OwnerLevel
        from @Owners o2
        inner join MssQueryRuleConsumerOptOut c
        on o2.Id = c.ConsumerId
        right outer join
        (MSSQueryRules as r
        inner join @Owners as o1 
        on o1.Id = r.OwnerId)
        on r.Id = c.QueryRuleId
        where c.QueryRuleId is null
    ),
    ActiveBestBetRules(QueryRuleId)
    as
    (
        select r.Id as QueryRuleId
        from MSSQueryRules as r
        join ActiveQueryRule ar on ar.Id = r.Id
        where r.IsBestBetOnly = 1 and
        isnull(r.EndDate, GetUTCDate() + 1) > GetUTCDate() and
        isnull(r.StartDate, GetUTCDate() -1 ) < GetUTCDate()
    ),
    ActiveBestBetRulesExistMatching(QueryRuleId)
    as
    (
        select a.QueryRuleId as QueryRuleId
        from ActiveBestBetRules a INNER JOIN
        (select distinct c.QueryRuleId from MSSQueryConditions c
            inner join MSSKeywords k
            on c.Id = k.QueryConditionId
            inner join @QuerySegments q
            on q.Segment = k.Term
            where (q.MatchingOption = q.MatchingOption & c.MatchingOptions)) AS s
        ON a.QueryRuleId = s.QueryRuleId
    ),
    ActiveBestBetRulesNotExistMatching(QueryRuleId)
    as
    (
        select a.QueryRuleId as QueryRuleId
        from ActiveBestBetRules a
        left outer join
        MSSQueryConditions c on c.QueryRuleId = a.QueryRuleId
        where c.QueryRuleId is null
    ),
    ActiveBestBetRulesWithWrongSourceAndType2(QueryRuleId)
    as
    (
        select a.QueryRuleId from
        (select a.QueryRuleId as QueryRuleId
            from ActiveBestBetRules a, MSSContextConditions cc1
            where @SourceId is not null AND
            cc1.Type = 2 AND
            cc1.QueryRuleId = a.QueryRuleId) AS a
            left outer join
            (select cc2.QueryRuleId AS CQueryRuleId from
            MSSContextConditions cc2
            where @SourceId is not null AND
                cc2.ExtId1 = @SourceId) AS cc
            ON cc.CQueryRuleId = a.QueryRuleId
            where CQueryRuleId is null
    ),
    BestBetRules(QueryRuleId, IsBestBetOnly)
    as
    (
        (select BB.QueryRuleId AS QueryRuleId, 1 as IsBestBetOnly
        from
            ((((select QueryRuleId from ActiveBestBetRulesExistMatching)
            union
            (select QueryRuleId from ActiveBestBetRulesNotExistMatching))
            except
            (select QueryRuleId from ActiveBestBetRulesWithWrongSourceAndType2))
            except
            (select QueryRuleId from @QueryRuleIds)) AS BB)
            union all
            (select distinct CC.QueryRuleId AS QueryRuleId, 0 as IsBestBetOnly
            from @QueryRuleIds AS CC)
    )
    insert into @BestBets (Title, Url, Description, IsVisualBestBet, QueryRuleId)
    select Title, Url+IsNull(Url2,'') as Url, Description, IsVisualBestBet, rules.QueryRuleId
    from MSSBestBetResults bestbets
    inner join MSSQueryRuleBestBetMapping mapping
    on bestbets.Id = mapping.BestBetId
    inner join BestBetRules rules
    on mapping.QueryRuleId = rules.QueryRuleId
    left join MSSQueryRuleGroupMembership groups on
    mapping.QueryRuleId = groups.QueryRuleId
    where (@ExcludeBestBetOnlyRules = 1 and rules.IsBestBetOnly = 0) or @ExcludeBestBetOnlyRules = 0
    order by groups.GroupId, groups.[Order], mapping.[Order]
    select Title, Url, Description, IsVisualBestBet
    from @BestBets bestbets
    group by Title, Url, Description, IsVisualBestBet
    order by min(BestBestOrder)
    select distinct QueryRuleId
    from @BestBets
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetTaxonomyDictionariesForCompilation' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetTaxonomyDictionariesForCompilation
GO
CREATE PROCEDURE dbo.proc_MSS_GetTaxonomyDictionariesForCompilation
AS
    set nocount on
    select case d.SiteSubscriptionId when 'CC456EFE-EAF1-4427-9C80-A83F6CC80971'  then null else d.SiteSubscriptionId end as TenantId, 
       d.TermSetId as TermSetId, 
       case d.TermId when '00000000-0000-0000-0000-000000000000' then null else d.TermId end as TermId, 
       d.Id as DictionaryId
    from MSSTaxonomyDictionaries as d
    where exists ( select top 1 1 from MSSQueryConditions as c where c.TaxonomyDictionary_DictionaryId = d.Id )
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetTaxonomyDictionariesForUpdateCheck' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetTaxonomyDictionariesForUpdateCheck
GO
CREATE PROCEDURE dbo.proc_MSS_GetTaxonomyDictionariesForUpdateCheck (
    @LastUseTime datetime output
)
AS
    set nocount on
    select @LastUseTime = max(LastUseTime)
    from MSSTaxonomyDictionaries
    select distinct case d.SiteSubscriptionId when 'CC456EFE-EAF1-4427-9C80-A83F6CC80971'  then null else d.SiteSubscriptionId end as TenantId,
    d.TermSetId as TermSetId
    from MSSTaxonomyDictionaries as d
    where exists ( select top 1 1 from MSSQueryConditions as c where c.TaxonomyDictionary_DictionaryId = d.Id )
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateTaxonomyDictionarySizes' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateTaxonomyDictionarySizes
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSTaxonomyDictionarySizesTableType') CREATE TYPE dbo.MSSTaxonomyDictionarySizesTableType AS TABLE
(
    [Id] [int] NOT NULL,
    [CompiledTermsCount] [int] NOT NULL
)
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateTaxonomyDictionarySizes (
    @Sizes dbo.MSSTaxonomyDictionarySizesTableType READONLY)
AS
    set nocount on
    merge MSSTaxonomyDictionaries as target
	using @Sizes as source
	on target.Id = source.Id
	when matched then
		update set
			CompiledTermsCount      = source.CompiledTermsCount
    when not matched by source then
		update set
			CompiledTermsCount      = 0
	;
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBestBetsEvaluationsForQueryRules' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBestBetsEvaluationsForQueryRules
GO
CREATE PROCEDURE dbo.proc_MSS_GetBestBetsEvaluationsForQueryRules (
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier,
    @SourceId uniqueidentifier,
    @IncludeInherited bit,
    @QueryRuleIds dbo.MSSQueryRuleIdsTableType READONLY,
  @QuerySegments dbo.MSSQuerySegmentsTableType READONLY)
AS
    set nocount on
    declare @LastError int
    declare @Owners table (Id uniqueidentifier not null, OwnerLevel tinyint);
    declare @BestBetQueryRuleIds dbo.MSSQueryRuleIdsTableType
    declare @IncludeLevels tinyint
    set @IncludeLevels = 
        case 
            when @IncludeInherited = 0 then 0
            else 2 | 4 | 8 | 16
        end
  insert into @Owners
    select Id, OwnerLevel from 
    function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
    ;with BestBetRules(QueryRuleId)
    as
    (
        select r.Id as QueryRuleId
        from MSSQueryRules as r
        where r.IsBestBetOnly = 1 and
        isnull(r.EndDate, GetUTCDate() + 1) > GetUTCDate() and
        isnull(r.StartDate, GetUTCDate() -1 ) < GetUTCDate() and
        r.Id not in (select QueryRuleId from @QueryRuleIds) and 
        (exists(
            select 1 
            from MSSQueryConditions c
            inner join MSSKeywords k
            on c.Id = k.QueryConditionId
            inner join @QuerySegments q
            on q.Segment = k.Term 
            where c.QueryRuleId = r.Id and
            (q.MatchingOption = q.MatchingOption & c.MatchingOptions)) or
            not exists (
            select 1 from MSSQueryConditions c where c.QueryRuleId = r.Id)
        ) and (
            @SourceId is null or (
                @SourceId is not null and (
                    exists (
                        select 1 from MSSContextConditions cc
                        where ExtId1 = @SourceId and cc.QueryRuleId = r.Id
                    ) or
                    not exists (
                    select 1 from MSSContextConditions cc where cc.Type = 2 and cc.QueryRuleId = r.Id)
                )
            )
        ) 
    )
  select QueryRuleId
  from BestBetRules
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBestBetsEvaluationsForQueryRules' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBestBetsEvaluationsForQueryRules
GO
CREATE PROCEDURE dbo.proc_MSS_GetBestBetsEvaluationsForQueryRules (
    @FarmId uniqueidentifier,
    @TenantId uniqueidentifier,
    @SiteCollectionId uniqueidentifier,
    @SiteId uniqueidentifier,
    @IncludeInherited bit,
    @QueryRuleIds dbo.MSSQueryRuleIdsTableType READONLY,
  @QuerySegments dbo.MSSQuerySegmentsTableType READONLY)
AS
    set nocount on
    declare @LastError int
    declare @Owners table (Id uniqueidentifier not null, OwnerLevel tinyint);
    declare @BestBetQueryRuleIds dbo.MSSQueryRuleIdsTableType
    declare @IncludeLevels tinyint
    set @IncludeLevels = 
        case 
            when @IncludeInherited = 0 then 0
            else 2 | 4 | 8 | 16
        end
  insert into @Owners
    select Id, OwnerLevel from 
    function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
    ;with BestBetRules(QueryRuleId)
    as
    (
        select r.Id as QueryRuleId
        from MSSQueryRules as r
        where r.IsBestBetOnly = 1 and
        isnull(r.EndDate, GetUTCDate() + 1) > GetUTCDate() and
        isnull(r.StartDate, GetUTCDate() -1 ) < GetUTCDate() and
        r.Id not in (select QueryRuleId from @QueryRuleIds) and 
        exists(
            select 1 
            from MSSQueryConditions c
            inner join MSSKeywords k
            on c.Id = k.QueryConditionId
            inner join @QuerySegments q
            on q.Segment = k.Term 
            where c.QueryRuleId = r.Id and
            (q.MatchingOption = q.MatchingOption & c.MatchingOptions)
            )
    )
  select QueryRuleId
  from BestBetRules
    return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetImportMapListForOwner' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetImportMapListForOwner
GO
CREATE PROCEDURE dbo.proc_MSS_GetImportMapListForOwner 
(
	@FarmId uniqueidentifier,
	@TenantId uniqueidentifier,
	@SiteCollectionId uniqueidentifier,
	@SiteId uniqueidentifier,
	@IncludeLevels tinyint
)
AS
	set nocount on
	declare @Owners table (Id uniqueidentifier not null, OwnerLevel tinyint);
	insert into @Owners
	select Id, OwnerLevel from function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
    SELECT OriginalId, ImportedId, RecordType, OwnerId 
    FROM MSSImportMap mp join @Owners as o on mp.OwnerId=o.Id
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SaveImportMapList' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SaveImportMapList
GO
CREATE PROCEDURE dbo.proc_MSS_SaveImportMapList 
(
	@FarmId uniqueidentifier,
	@TenantId uniqueidentifier,
	@SiteCollectionId uniqueidentifier,
	@SiteId uniqueidentifier,
    @ImportMap MSSImportMapTableType READONLY
)
AS
	set nocount on
	declare @ConsumerId uniqueidentifier
	exec proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId=@ConsumerId output
    insert into MSSImportMap 
    (
	    [OriginalId],
	    [ImportedId],
        [RecordType],
	    [OwnerId]     
    )
    select 
        [OriginalId], 
        [ImportedId], 
        [RecordType],  
        @ConsumerId 
    from @ImportMap
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBestBetResults' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBestBetResults
GO
CREATE PROCEDURE dbo.proc_MSS_GetBestBetResults (
	@FarmId uniqueidentifier,
	@TenantId uniqueidentifier,
	@SiteCollectionId uniqueidentifier,
	@SiteId uniqueidentifier)
AS
	set nocount on
	declare @LastError int
	declare @IncludeLevels tinyint
	set @IncludeLevels = 0
	select Id, FarmId, TenantId, SiteCollectionId, SiteId, DisableInheritance
	from MSSOwners
	where Id in (select Id from function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels))
	;with Owners(Id, OwnerLevel)
	as
	(
		select Id, OwnerLevel from function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
	)
	select r.Id,  r.OwnerId, r.Title, r.Url+IsNull(r.Url2, '') as Url, r.Description, r.IsVisualBestBet, r.DeleteIfUnused, r.LastModified
	from MSSBestBetResults as r
	join Owners as o1 on o1.Id = r.OwnerId
	select @LastError = @@ERROR
	if @LastError <> 0
	begin 
		return @LastError
	end
	return 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddBestBetResult' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddBestBetResult
GO
CREATE PROCEDURE dbo.proc_MSS_AddBestBetResult (
	@Id uniqueidentifier,
	@FarmId uniqueidentifier,
	@TenantId uniqueidentifier,
	@SiteCollectionId uniqueidentifier,
	@SiteId uniqueidentifier,
	@Title nvarchar(100),
	@Url nvarchar(2048),
	@Description nvarchar(500),
	@IsVisualBestBet bit,
	@DeleteIfUnused bit,
	@OwnerId uniqueidentifier OUTPUT,
	@LastModified datetime OUTPUT
)
AS
	set nocount on
	set xact_abort on
	begin transaction
	set @OwnerId = NULL
	set @LastModified = GETUTCDATE()
	declare @bestBetCount int
  --check if the max objects allowed for the tenant has been reached  
  select @bestBetCount=count(*) 
  from MSSBestBetResults 
  where OwnerId in (select Id from MSSOwners where SiteCollectionId = @SiteCollectionId)
  if @bestBetCount >= 15000
  begin
    raiserror('Search.MaxPromotedResultsCountForSiteCollectionReached', 16, 0)
    rollback transaction
    return
  end
	--Find Owner, if owner doesnt exist create one
	exec proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId output
	--Add new best bet
	insert into MSSBestBetResults
	(
		[Id], [OwnerId], [Title], [Url], [Url2], [Description], [IsVisualBestBet], [DeleteIfUnused], [LastModified]
    )
    values
    (
		@Id, @OwnerId, @Title, left(@Url, 442), case when len(@Url)>442 then right(@Url, len(@Url)-442) else null end, @Description, @IsVisualBestBet, @DeleteIfUnused, @LastModified
    )
    exec proc_MSS_MarkOwnerAsConfigured @OwnerId
	commit transaction
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateBestBetResult' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateBestBetResult
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateBestBetResult (
	@Id uniqueidentifier,
	@Title nvarchar(100),
	@Url nvarchar(2048),
	@Description nvarchar(500),
	@IsVisualBestBet bit,
	@DeleteIfUnused bit,
	@SeenLastModified datetime,
	@OwnerId uniqueidentifier,
	@LastModified datetime OUTPUT
)
AS
	set nocount on
	set xact_abort on
	begin transaction
	set @LastModified = GETUTCDATE()
	declare @RowCount int
	update MSSBestBetResults
	set
		Title = @Title,
		Url = left(@Url, 442),
                Url2 = case when len(@Url)>442 then right(@Url, len(@Url)-442) else null end,
		Description = @Description,
		IsVisualBestBet = @IsVisualBestBet,
		DeleteIfUnused = @DeleteIfUnused,
		LastModified = @LastModified
	where Id = @Id And OwnerId = @OwnerId And LastModified = @SeenLastModified
	select @RowCount = @@RowCount
	if @RowCount = 0
	begin
		raiserror('Search.ConcurrencyConflict', 16, 0)
		rollback transaction
		return
	end
	commit transaction
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RemoveBestBetResult' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RemoveBestBetResult
GO
CREATE PROCEDURE dbo.proc_MSS_RemoveBestBetResult (
	@Id uniqueidentifier,
	@OwnerId uniqueidentifier,
	@SeenLastModified datetime
)
AS
	set nocount on
	set xact_abort on
	begin transaction
	declare @RowCount int
	-- delete the best bet
	delete MSSBestBetResults
	where Id = @Id And 
	OwnerId = @OwnerId And
	LastModified = @SeenLastModified
	select @RowCount = @@RowCount
	if @RowCount = 0
	begin
		raiserror('Search.ConcurrencyConflict', 16, 0)
		rollback transaction
		return
	end
    delete MSSImportMap where ImportedId = @Id
    delete from MSSQueryRuleBestBetMapping
    where BestBetId = @Id
    exec proc_MSS_CheckIfOwnerIsConfigured @OwnerId
	commit transaction
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetUserSegments' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetUserSegments
GO
CREATE PROCEDURE dbo.proc_MSS_GetUserSegments (
	@FarmId uniqueidentifier,
	@TenantId uniqueidentifier,
	@SiteCollectionId uniqueidentifier,
	@SiteId uniqueidentifier)
AS
	set nocount on
	declare @LastError int
	declare @IncludeLevels tinyint
	set @IncludeLevels = 0
	;with Owners(Id, OwnerLevel)
	as
	(
		select Id, OwnerLevel from function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
	)
	select r.Id
           ,r.OwnerId
           ,r.DisplayName
           ,r.Description
           ,r.DeleteIfUnused
           ,r.LastModified
           ,MSSOwners.SiteId
           ,MSSOwners.SiteCollectionId
           ,MSSOwners.TenantId
           ,MSSOwners.FarmId
           ,MSSOwners.DisableInheritance
	from MSSUserSegments as r
	join Owners as o1 on o1.Id = r.OwnerId
    join MSSOwners on o1.Id = MSSOwners.Id
	;with Owners(Id, OwnerLevel)
	as
	(
		select Id, OwnerLevel from function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)
	)
	select t.UserSegmentId,  t.TermId
	from MSSUserSegmentTerms as t
    inner join MSSUserSegments r
    on t.UserSegmentId = r.Id
	join Owners as o1 on o1.Id = r.OwnerId
    order by t.UserSegmentId
	select @LastError = @@ERROR
	if @LastError <> 0
	begin 
		return @LastError
	end
	return 0
GO
CREATE PROCEDURE dbo.proc_MSS_AddUserSegment (
	@Id uniqueidentifier,
	@FarmId uniqueidentifier,
	@TenantId uniqueidentifier,
	@SiteCollectionId uniqueidentifier,
	@SiteId uniqueidentifier,
	@DisplayName nvarchar(100),
	@Description nvarchar(500),
	@DeleteIfUnused bit,
	@Terms dbo.MSSUSerSegmentTermTableType READONLY,
	@OwnerId uniqueidentifier OUTPUT,
	@LastModified datetime OUTPUT
)
AS
	set nocount on
	set xact_abort on
	begin transaction
	set @OwnerId = NULL
	set @LastModified = GETUTCDATE()
	declare @userSegmentsCount int
  --check if the max objects allowed for the tenant has been reached  
  select @userSegmentsCount=count(*) 
  from MSSUserSegments 
  where OwnerId in (select Id from MSSOwners where SiteCollectionId = @SiteCollectionId)
  if @userSegmentsCount >= 1000
  begin
    raiserror('Search.MaxUserSegmentsCountForSiteCollectionReached', 16, 0)
    rollback transaction
    return
  end
	--Find Owner, if owner doesnt exist create one
	exec proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId output
    exec proc_MSS_MarkOwnerAsConfigured @OwnerId
	--Add new rule
	insert into MSSUserSegments
	(
		[Id], [OwnerId], [DisplayName], [Description], [DeleteIfUnused], [LastModified]
    )
    values
    (
		@Id, @OwnerId, @DisplayName, @Description, @DeleteIfUnused, @LastModified
    )
    insert into MSSUserSegmentTerms
	    (
		    [UserSegmentId],
		    [TermId]
	    )
	    select
		    [UserSegmentId],
		    [TermId]
	    from @Terms
    update MSSQueryConfigurationSystem
    set UserSegmentLastModified = @LastModified
	commit transaction
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateUserSegment (
	@Id uniqueidentifier,
	@DisplayName nvarchar(100),
	@Description nvarchar(500),
	@DeleteIfUnused bit,
	@SeenLastModified datetime,
	@OwnerId uniqueidentifier,
	@Terms dbo.MSSUSerSegmentTermTableType READONLY,
	@LastModified datetime OUTPUT
)
AS
	set nocount on
	set xact_abort on
	begin transaction
	set @LastModified = GETUTCDATE()
	declare @RowCount int
	update MSSUserSegments
	set
		DisplayName = @DisplayName,
		Description = @Description,
		DeleteIfUnused = @DeleteIfUnused,
		LastModified = @LastModified
	where Id = @Id And OwnerId = @OwnerId And LastModified = @SeenLastModified
	select @RowCount = @@RowCount
	if @RowCount = 0
	begin
		raiserror('Search.ConcurrencyConflict', 16, 0)
		rollback transaction
		return
	end
    merge MSSUserSegmentTerms as target
	using @Terms as source
	on source.TermId = target.TermId 
       and source.UserSegmentId = target.UserSegmentId 
	when not matched by target then
		insert
	    (
		    [UserSegmentId],
		    [TermId]
	    )
  		values 
        (
		    source.UserSegmentId,
		    source.TermId
        )
	when not matched by source and target.UserSegmentId = @Id then
        delete
	;
    update MSSQueryConfigurationSystem
    set UserSegmentLastModified = @LastModified
	commit transaction
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RemoveUserSegment' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RemoveUserSegment
GO
CREATE PROCEDURE dbo.proc_MSS_RemoveUserSegment (
	@Id uniqueidentifier,
	@OwnerId uniqueidentifier,
	@SeenLastModified datetime
)
AS
	set nocount on
	set xact_abort on
	begin transaction
	declare @RowCount int
	-- delete the best bet
	delete MSSUserSegments
	where Id = @Id And 
	OwnerId = @OwnerId And
	LastModified = @SeenLastModified
	select @RowCount = @@RowCount
	if @RowCount = 0
	begin
		raiserror('Search.ConcurrencyConflict', 16, 0)
		rollback transaction
		return
	end
    delete MSSImportMap where ImportedId = @Id
    delete MSSUserSegmentTerms
    where UserSegmentId = @Id
    exec proc_MSS_CheckIfOwnerIsConfigured @OwnerId
    insert into MSSDeletedUserSegments (Id, OwnerId, DeleteTime) values (@Id, @OwnerId, GETUTCDATE())
    update MSSQueryConfigurationSystem
    set UserSegmentLastModified = GETUTCDATE()
	commit transaction
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateOwner' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateOwner
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateOwner (
	@FarmId uniqueidentifier,
	@TenantId uniqueidentifier,
	@SiteCollectionId uniqueidentifier,
	@SiteId uniqueidentifier,
    @DisableInheritance bit
)
AS
	set nocount on
    set xact_abort on
    begin transaction
    DECLARE @OwnerId uniqueidentifier 
    set @OwnerId = NULL
    exec proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId output
    UPDATE MSSOwners SET 
        DisableInheritance = @DisableInheritance,
        LastModified = GETUTCDATE()
    WHERE Id = @OwnerId
    commit transaction
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RecordScopeCompilationEvent' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RecordScopeCompilationEvent
GO
CREATE PROCEDURE dbo.proc_MSS_RecordScopeCompilationEvent(
    @Event nvarchar(64),
    @TotalTime int)          
AS
    SET NOCOUNT ON
    DECLARE
        @CompilationChangeID int,
        @ScopesForCompilation int,
        @DeletedScopesForCompilation int,
        @CompiledScopes int
    SELECT @CompilationChangeID = CompilationChangeID FROM dbo.MSSScopesSystem
    SELECT @ScopesForCompilation = COUNT(*) FROM dbo.MSSScopesForCompilation
    SELECT @DeletedScopesForCompilation = COUNT(*) FROM dbo.MSSDeletedScopesForCompilation
    SELECT @CompiledScopes = COUNT(*) FROM dbo.MSSCompiledScopes
    INSERT INTO
        dbo.MSSScopeCompilationLog (
            Time,
            ChangeID,
            Event,
            TotalTime,
            ScopesToChange,
            ScopesToDelete,
            CompiledScopes)
    VALUES (
        GETDATE(),
        @CompilationChangeID,
        @Event,
        @TotalTime,
        @ScopesForCompilation,
        @DeletedScopesForCompilation,
        @CompiledScopes)
    DECLARE
        @NewRowID int
    SELECT
        @NewRowID = @@IDENTITY
    IF @NewRowID % 100 = 0
    BEGIN
        DELETE FROM
            dbo.MSSScopeCompilationLog
        WHERE
            RowID <= @NewRowID - 10000
    END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ConsumerHasChanged' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ConsumerHasChanged
GO
CREATE PROCEDURE dbo.proc_MSS_ConsumerHasChanged(
    @ConsumerID int )
AS
    DECLARE @LastError int
    UPDATE
        dbo.MSSScopesSystem
    SET
        LastConsumerChangeID = LastConsumerChangeID + 1
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
        RETURN @LastError
    UPDATE
        dbo.MSSRegisteredConsumers
    SET 
        LastUpdate = ( SELECT LastConsumerChangeID FROM dbo.MSSScopesSystem )
    WHERE
        ConsumerID = @ConsumerID
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopesManagerInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopesManagerInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopesManagerInfo(
    @AverageCompilationDuration int OUTPUT,
    @CompilationScheduleType smallint OUTPUT,
    @CustomCompilationSchedule nvarchar( 60 ) OUTPUT,
    @LastCompilationTime datetime OUTPUT,
    @NextCompilationTime datetime OUTPUT,
    @CompilationState int OUTPUT,
    @CompilationStartTime datetime OUTPUT,
    @CompilationPercentComplete smallint OUTPUT,
    @ScopesNeedingCompilation int OUTPUT )
AS
    SET @ScopesNeedingCompilation = 0
    EXEC
        proc_MSS_CalculateScopeCompilationPercentComplete
    SELECT
        @AverageCompilationDuration = AverageCompilationDuration,
        @CompilationScheduleType = CompilationScheduleType,
        @CustomCompilationSchedule = CustomCompilationSchedule,
        @LastCompilationTime = LastCompilationTime,
        @NextCompilationTime = NextCompilationTime,
        @CompilationState = CompilationState | StartCompilation,
        @CompilationStartTime = CompilationStartTime,
        @CompilationPercentComplete = CompilationPercentComplete
    FROM
        dbo.MSSScopesSystem
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetVolatileScopesManagerInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetVolatileScopesManagerInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetVolatileScopesManagerInfo(
    @AverageCompilationDuration int OUTPUT,
    @LastCompilationTime datetime OUTPUT,
    @NextCompilationTime datetime OUTPUT,
    @CompilationState int OUTPUT,
    @CompilationStartTime datetime OUTPUT,
    @CompilationPercentComplete smallint OUTPUT,
    @ScopesNeedingCompilation int OUTPUT )
AS
    EXEC
        proc_MSS_CalculateScopeCompilationPercentComplete
    SELECT
        @AverageCompilationDuration = AverageCompilationDuration,
        @LastCompilationTime = LastCompilationTime,
        @NextCompilationTime = NextCompilationTime,
        @CompilationState = CompilationState | StartCompilation,
        @CompilationStartTime = CompilationStartTime,
        @CompilationPercentComplete = CompilationPercentComplete
    FROM
        dbo.MSSScopesSystem
    SET @ScopesNeedingCompilation = 0
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetScopesManagerInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetScopesManagerInfo
GO
CREATE PROCEDURE dbo.proc_MSS_SetScopesManagerInfo(
    @CompilationScheduleType smallint,
    @CustomCompilationSchedule nvarchar( 60 ) )
AS
    UPDATE
        dbo.MSSScopesSystem
    SET
        CompilationScheduleType = @CompilationScheduleType,
        CustomCompilationSchedule = @CustomCompilationSchedule
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_StartScopesCompilation' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_StartScopesCompilation
GO
CREATE PROCEDURE dbo.proc_MSS_StartScopesCompilation
AS
    UPDATE
        dbo.MSSScopesSystem
    SET
        StartCompilation = 1
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopesCount' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopesCount
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopesCount(
    @Count int OUTPUT )
AS
    SELECT
        @Count = COUNT(*)
    FROM
        dbo.MSSScopes
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetVisibleScopesCount' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetVisibleScopesCount
GO
CREATE PROCEDURE dbo.proc_MSS_GetVisibleScopesCount(
    @Count int OUTPUT )
AS
    SELECT
        @Count = COUNT(*)
    FROM
        dbo.MSSScopes
    WHERE
        DisplayInAdminUI = 1
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopesInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopesInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopesInfo
AS
    SELECT
        ScopeID,
        Name,
        Description,
        dbo.MSSRegisteredConsumers.ConsumerName,
        DisplayInAdminUI,
        AlternateResultsPageUrl,
        CompilationType,
        CompilationState,
        LastCompilationTime,
        LastModifiedTime,
        LastModifiedBy,
        Filter
    FROM
        dbo.MSSScopes, dbo.MSSRegisteredConsumers
    WHERE
        dbo.MSSScopes.ConsumerID = dbo.MSSRegisteredConsumers.ConsumerID
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopesForConsumer' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopesForConsumer
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopesForConsumer(
    @ConsumerName nvarchar( 60 ) )
AS
    SELECT
        ScopeID,
        Name,
        Description,
        dbo.MSSRegisteredConsumers.ConsumerName,
        DisplayInAdminUI,
        AlternateResultsPageUrl,
        CompilationType,
        CompilationState,
        LastCompilationTime,
        LastModifiedTime,
        LastModifiedBy,
        Filter
    FROM
        dbo.MSSScopes, dbo.MSSRegisteredConsumers
    WHERE
        dbo.MSSScopes.ConsumerID = dbo.MSSRegisteredConsumers.ConsumerID AND
        dbo.MSSRegisteredConsumers.ConsumerName = @ConsumerName
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetUnusedScopesForConsumer' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetUnusedScopesForConsumer
GO
CREATE PROCEDURE dbo.proc_MSS_GetUnusedScopesForConsumer(
    @ConsumerName nvarchar( 60 ) )
AS
    DECLARE
        @ConsumerID int
    SELECT
        @ConsumerID = ConsumerID
    FROM 
        dbo.MSSRegisteredConsumers
    WHERE
        ConsumerName = @ConsumerName
    DECLARE @Temp table(
        ScopeID int
    )
    INSERT INTO
        @Temp
    SELECT DISTINCT
        ScopeID
    FROM 
        dbo.MSSScopeDisplayGroupMemberships AS M,
        dbo.MSSScopeDisplayGroups AS G
    WHERE
        M.DisplayGroupID = G.DisplayGroupID AND
        G.ConsumerID = @ConsumerID
    SELECT
        ScopeID,
        Name,
        Description,
        C.ConsumerName,
        DisplayInAdminUI,
        AlternateResultsPageUrl,
        CompilationType,
        CompilationState,
        LastCompilationTime,
        LastModifiedTime,
        LastModifiedBy,
        Filter
    FROM
        dbo.MSSScopes AS S,
        dbo.MSSRegisteredConsumers AS C
    WHERE
        S.ConsumerID = C.ConsumerID AND
        ( S.ConsumerID = @ConsumerID OR
          S.ConsumerID = 0 ) AND
        ScopeID NOT IN ( SELECT ScopeID
                         FROM @Temp )
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopeIDFromName' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopeIDFromName
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopeIDFromName(
    @ConsumerName nvarchar( 60 ),
    @Name nvarchar( 60 ),
    @ScopeID int OUTPUT )
AS
    SELECT
        @ScopeID = ScopeID
    FROM
        dbo.MSSScopes, dbo.MSSRegisteredConsumers
    WHERE
        dbo.MSSScopes.ConsumerID = dbo.MSSRegisteredConsumers.ConsumerID AND
        ConsumerName = @ConsumerName AND
        Name = @Name
    IF @@ROWCOUNT = 0
        RETURN 1
    ELSE
        RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopeDisplayGroupsCount' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopeDisplayGroupsCount
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopeDisplayGroupsCount(
    @Count int OUTPUT )
AS
    SELECT
        @Count = COUNT(*)
    FROM
        dbo.MSSScopeDisplayGroups
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopeDisplayGroupsInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopeDisplayGroupsInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopeDisplayGroupsInfo
AS
    SELECT
        DisplayGroupID,
        Name,
        Description,
        dbo.MSSRegisteredConsumers.ConsumerName,
        DisplayInAdminUI,
        Undeletable,
        DefaultScopeID,
        LastModifiedTime,
        LastModifiedBy
    FROM
        dbo.MSSScopeDisplayGroups, dbo.MSSRegisteredConsumers
    WHERE
        dbo.MSSScopeDisplayGroups.ConsumerID = dbo.MSSRegisteredConsumers.ConsumerID
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopeDisplayGroupsForConsumer' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopeDisplayGroupsForConsumer
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopeDisplayGroupsForConsumer(
    @ConsumerName nvarchar( 60 ) )
AS
    SELECT
        DisplayGroupID,
        Name,
        Description,
        dbo.MSSRegisteredConsumers.ConsumerName,
        DisplayInAdminUI,
        Undeletable,
        DefaultScopeID,
        LastModifiedTime,
        LastModifiedBy
    FROM
        dbo.MSSScopeDisplayGroups, dbo.MSSRegisteredConsumers
    WHERE
        dbo.MSSScopeDisplayGroups.ConsumerID = dbo.MSSRegisteredConsumers.ConsumerID AND
        dbo.MSSRegisteredConsumers.ConsumerName = @ConsumerName
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopeDisplayGroupIDFromName' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopeDisplayGroupIDFromName
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopeDisplayGroupIDFromName(
    @ConsumerName nvarchar( 60 ),
    @Name nvarchar( 60 ),
    @DisplayGroupID int OUTPUT )
AS
    SELECT
        @DisplayGroupID = DisplayGroupID
    FROM
        dbo.MSSScopeDisplayGroups, dbo.MSSRegisteredConsumers
    WHERE
        dbo.MSSScopeDisplayGroups.ConsumerID = dbo.MSSRegisteredConsumers.ConsumerID AND
        ConsumerName = @ConsumerName AND
        Name = @Name
    IF @@ROWCOUNT = 0
        RETURN 1
    ELSE
        RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ScopeHasChanged' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ScopeHasChanged
GO
CREATE PROCEDURE dbo.proc_MSS_ScopeHasChanged(
    @ScopeID int,
    @ModifierName nvarchar( 60 ) )
AS
    DECLARE @LastError int
    UPDATE
        dbo.MSSScopesSystem
    SET
        LastChangeID = LastChangeID + 1
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
        RETURN @LastError
    DECLARE
        @LastChangeID int
    SELECT 
        @LastChangeID = LastChangeID
    FROM 
        dbo.MSSScopesSystem
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
        RETURN @LastError
    DECLARE
        @ConsumerID int
    SELECT
        @ConsumerID = ConsumerID
    FROM
        dbo.MSSScopes
    WHERE
        ScopeID = @ScopeID
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
        RETURN @LastError
    EXEC @LastError = dbo.proc_MSS_ConsumerHasChanged @ConsumerID
    IF @LastError <> 0
        RETURN @LastError
    UPDATE
        dbo.MSSScopes
    SET
        LastModifiedTime = GETUTCDATE(),
        LastModifiedBy = @ModifierName,
        LastChangeID = @LastChangeID
    WHERE
        ScopeID = @ScopeID
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
        RETURN @LastError
    DECLARE 
        @NumInclusions int
    SELECT
        @NumInclusions = COUNT(*)
    FROM
        dbo.MSSScopeRules
    WHERE
        ScopeID = @ScopeID AND
        ( FilterBehavior = 0 OR
          FilterBehavior = 1 )
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
        RETURN @LastError
    DECLARE @NewCompilationState smallint
    IF ( @NumInclusions = 0 ) 
        SET @NewCompilationState = 0
    ELSE
        SET @NewCompilationState = 4
    UPDATE
        dbo.MSSScopes
    SET
        CompilationState = @NewCompilationState
    WHERE
        ScopeID = @ScopeID
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddScope' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddScope
GO
CREATE PROCEDURE dbo.proc_MSS_AddScope(
    @Name nvarchar( 60 ),
    @Description nvarchar( 300 ),
    @ConsumerName nvarchar( 60 ),   
    @DisplayInAdminUI bit,
    @AlternateResultsPageUrl nvarchar( 2048 ) = NULL,
    @CompilationType smallint,        
    @ModifierName nvarchar( 60 ),
    @ScopeID int OUTPUT,
    @Filter nvarchar( MAX ) = NULL)
AS
    DECLARE @LastError int
    DECLARE
        @ConsumerID int
    SELECT
        @ConsumerID = ConsumerID
    FROM
        dbo.MSSRegisteredConsumers
    WHERE
        ConsumerName = @ConsumerName
    IF @@ROWCOUNT = 0
        RETURN 1
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
        RETURN @LastError
    BEGIN TRAN
    INSERT INTO
        dbo.MSSScopes
    VALUES (
        @Name,
        @Description,
        @ConsumerID,
        @DisplayInAdminUI,
        @AlternateResultsPageUrl,
        @CompilationType,
        4,
        NULL,
        GETUTCDATE(),
        @ModifierName,
        0,
        @Filter
    )
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @LastError
    END
    SET
        @ScopeID = @@IDENTITY
    EXEC
        @LastError = dbo.proc_MSS_ScopeHasChanged @ScopeID, @ModifierName
    IF @LastError <> 0
    BEGIN 
        ROLLBACK TRAN
        RETURN @LastError
    END
    COMMIT TRAN
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DropScope' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DropScope
GO
CREATE PROCEDURE dbo.proc_MSS_DropScope(
    @ScopeID int,
    @ModifierName nvarchar( 300 ) )
AS
    BEGIN TRAN
    DECLARE @LastError int
    DECLARE
        @ChangeID int
    SET 
        @ChangeID = ( SELECT LastChangeID 
                      FROM dbo.MSSScopes
                      WHERE ScopeID = @ScopeID )
    IF ( @ChangeID IS NULL )
    BEGIN
        COMMIT TRAN
        RETURN
    END
    INSERT INTO
        dbo.MSSDeletedScopes
    VALUES (
        @ScopeID,
        @ChangeID
    )
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN 
        ROLLBACK TRAN
        RETURN @LastError
    END
    EXEC
        @LastError = dbo.proc_MSS_ScopeHasChanged @ScopeID, @ModifierName
    IF @LastError <> 0
    BEGIN 
        ROLLBACK TRAN
        RETURN @LastError
    END
    DELETE FROM
        dbo.MSSScopes
    WHERE
        ScopeID = @ScopeID 
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN 
        ROLLBACK TRAN
        RETURN @LastError
    END
    UPDATE
        dbo.MSSScopeDisplayGroups
    SET
        DefaultScopeID = -1
    WHERE
        DefaultScopeID = @ScopeID
    IF @LastError <> 0
    BEGIN 
        ROLLBACK TRAN
        RETURN @LastError
    END
    COMMIT TRAN
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetContainingScopeDisplayGroups' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetContainingScopeDisplayGroups
GO
CREATE PROCEDURE dbo.proc_MSS_GetContainingScopeDisplayGroups(
    @ScopeID int )
AS
    SELECT
        DisplayGroupID
    FROM
        dbo.MSSScopeDisplayGroupMemberships
    WHERE
        ScopeID = @ScopeID
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopeInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopeInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopeInfo(
    @ScopeID int,
    @Name nvarchar( 60 ) OUTPUT,
    @Description nvarchar( 300 ) OUTPUT,
    @ConsumerName nvarchar( 60 ) OUTPUT,
    @DisplayInAdminUI bit OUTPUT,
    @AlternateResultsPageUrl nvarchar( 2048 ) OUTPUT,
    @CompilationType bit OUTPUT,
    @CompilationState smallint OUTPUT,
    @LastCompilationTime datetime OUTPUT,
    @LastModifiedTime datetime OUTPUT,    
    @LastModifiedBy nvarchar( 60 ) OUTPUT, 
    @Filter nvarchar( MAX ) OUTPUT )
AS
    SELECT
        @Name = Name,
        @Description = Description,
        @ConsumerName = dbo.MSSRegisteredConsumers.ConsumerName,
        @DisplayInAdminUI = DisplayInAdminUI,
        @AlternateResultsPageUrl = AlternateResultsPageUrl,
        @CompilationType = CompilationType,
        @CompilationState = CompilationState,
        @LastCompilationTime = LastCompilationTime,
        @LastModifiedTime = LastModifiedTime,
        @LastModifiedBy = LastModifiedBy,
        @Filter = Filter
    FROM
        dbo.MSSScopes, dbo.MSSRegisteredConsumers
    WHERE
        ScopeID = @ScopeID AND
        dbo.MSSScopes.ConsumerID = dbo.MSSRegisteredConsumers.ConsumerID
    IF @@ROWCOUNT = 0
        RETURN 1
    ELSE
        RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetVolatileScopeInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetVolatileScopeInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetVolatileScopeInfo(
    @ScopeID int,
    @CompilationState smallint OUTPUT,
    @LastCompilationTime datetime OUTPUT )
AS
    SELECT
        @CompilationState = CompilationState,
        @LastCompilationTime = LastCompilationTime
    FROM
        dbo.MSSScopes
    WHERE
        ScopeID = @ScopeID
    IF @@ROWCOUNT = 0
        RETURN 1
    ELSE
        RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetScopeInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetScopeInfo
GO
CREATE PROCEDURE dbo.proc_MSS_SetScopeInfo(
    @ScopeID int,
    @Name nvarchar( 60 ),
    @Description nvarchar( 300 ),
    @ConsumerName nvarchar( 60 ),
    @DisplayInAdminUI bit,
    @AlternateResultsPageUrl nvarchar( 2048 ) = NULL,
    @CompilationType smallint,
    @ModifierName nvarchar( 60 ),
    @Filter nvarchar( MAX ) = NULL )
AS
    BEGIN TRAN
    DECLARE @LastError int
    UPDATE
        dbo.MSSScopes
    SET
        Name = @Name,
        Description = @Description,
        ConsumerID = ( SELECT ConsumerID
                       FROM dbo.MSSRegisteredConsumers
                       WHERE ConsumerName = @ConsumerName ),
        DisplayInAdminUI = @DisplayInAdminUI,
        AlternateResultsPageUrl = @AlternateResultsPageUrl,
        CompilationType = @CompilationType,
        Filter = @Filter
    WHERE
        ScopeID = @ScopeID
    IF @@ROWCOUNT = 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN 1
    END
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @LastError
    END
    EXEC
        @LastError = dbo.proc_MSS_ScopeHasChanged @ScopeID, @ModifierName
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRAN
        RETURN @LastError
    END
    COMMIT TRAN
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopeRulesCount' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopeRulesCount
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopeRulesCount(
    @ScopeID int,
    @Count int OUTPUT )
AS
    IF NOT EXISTS ( SELECT * FROM dbo.MSSScopes WHERE ScopeID = @ScopeID )
        RETURN 1
    SELECT
        @Count = COUNT(*)
    FROM
        dbo.MSSScopeRules
    WHERE
        ScopeID = @ScopeID
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddScopeRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddScopeRule
GO
CREATE PROCEDURE dbo.proc_MSS_AddScopeRule(
    @ScopeID  int,
    @FilterBehavior smallint,
    @RuleType smallint,   
    @UrlRuleType smallint,
    @PropertyID int,        
    @UserValueString nvarchar( 2048 ),
    @ModifierName nvarchar( 60 ),
    @RuleID int OUTPUT )
AS
    BEGIN TRAN
    DECLARE @LastError int
    INSERT INTO
        dbo.MSSScopeRules
    VALUES (
        @ScopeID,
        @FilterBehavior,
        @RuleType,
        @UrlRuleType,
        @PropertyID,
        @UserValueString
    )
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @LastError
    END
    SET
        @RuleID = @@IDENTITY
    EXEC
        @LastError = dbo.proc_MSS_ScopeHasChanged @ScopeID, @ModifierName
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRAN
        RETURN @LastError
    END
    COMMIT TRAN
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DropScopeRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DropScopeRule
GO
CREATE PROCEDURE dbo.proc_MSS_DropScopeRule(
    @RuleID int,
    @ModifierName nvarchar( 300 ) )
AS
    BEGIN TRAN
    DECLARE @LastError int
    DECLARE
        @ScopeID int
    SELECT
        @ScopeID = ScopeID
    FROM
        dbo.MSSScopeRules
    WHERE
        RuleID = @RuleID
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @LastError
    END
    DELETE FROM
        dbo.MSSScopeRules
    WHERE
        RuleID = @RuleID
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRAN
        RETURN @LastError
    END
    EXEC
        @LastError = dbo.proc_MSS_ScopeHasChanged @ScopeID, @ModifierName
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRAN
        RETURN @LastError
    END
    COMMIT TRAN
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopeRuleInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopeRuleInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopeRuleInfo(
    @RuleID int,
    @FilterBehavior smallint OUTPUT,
    @RuleType smallint OUTPUT,
    @UrlRuleType smallint OUTPUT,
    @PropertyID int OUTPUT,
    @UserValueString nvarchar( 2048 ) OUTPUT)
AS
    SELECT
        @FilterBehavior = FilterBehavior,
        @RuleType = RuleType,
        @UrlRuleType = UrlRuleType,
        @PropertyID = PropertyID,
        @UserValueString = UserValueString
    FROM
        dbo.MSSScopeRules
    WHERE
        RuleID = @RuleID
    IF @@ROWCOUNT = 0
        RETURN 1
    ELSE
        RETURN @@ERROR
GO      
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopeRulesInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopeRulesInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopeRulesInfo(
    @ScopeID int )
AS
    IF NOT EXISTS ( SELECT * FROM dbo.MSSScopes WHERE ScopeID = @ScopeID )
        RETURN 1
    SELECT
        RuleID,
        FilterBehavior,
        RuleType,
        UrlRuleType,
        PropertyID,
        UserValueString
    FROM
        dbo.MSSScopeRules
    WHERE
        ScopeID = @ScopeID   
    RETURN @@ERROR
GO      
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetScopeRuleInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetScopeRuleInfo
GO
CREATE PROCEDURE dbo.proc_MSS_SetScopeRuleInfo(
    @RuleID int,
    @FilterBehavior smallint,
    @UrlRuleType smallint,
    @PropertyID int,
    @UserValueString nvarchar( 2048 ),
    @ModifierName nvarchar( 60 ) )
AS
    BEGIN TRAN
    DECLARE @LastError int
    DECLARE
        @ScopeID int
    SELECT
        @ScopeID = ScopeID
    FROM
        dbo.MSSScopeRules
    WHERE
        RuleID = @RuleID
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @LastError
    END
    UPDATE
        dbo.MSSScopeRules
    SET
        FilterBehavior = @FilterBehavior,
        UrlRuleType = @UrlRuleType,
        PropertyID = @PropertyID,
        UserValueString = @UserValueString
    WHERE
        RuleID = @RuleID
    IF @@ROWCOUNT = 0
        RETURN 1
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @LastError
    END
    EXEC
        @LastError = dbo.proc_MSS_ScopeHasChanged @ScopeID, @ModifierName
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRAN
        RETURN @LastError
    END
    COMMIT TRAN
    RETURN 0
GO      
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddScopeDisplayGroup' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddScopeDisplayGroup
GO
CREATE PROCEDURE dbo.proc_MSS_AddScopeDisplayGroup(
    @Name nvarchar( 60 ),
    @Description nvarchar( 300 ),
    @ConsumerName nvarchar( 60 ),   
    @DisplayInAdminUI bit,
    @Undeletable bit,
    @DefaultScopeID int,
    @ModifierName nvarchar( 60 ),
    @DisplayGroupID int OUTPUT )
AS
    DECLARE @LastError int
    DECLARE
        @ConsumerID int
    SELECT
        @ConsumerID = ConsumerID
    FROM
        dbo.MSSRegisteredConsumers
    WHERE
        ConsumerName = @ConsumerName
    IF @@ROWCOUNT = 0
        RETURN 1
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    BEGIN TRANSACTION
    INSERT INTO
        dbo.MSSScopeDisplayGroups (
            Name,
            Description,
            ConsumerID,
            DisplayInAdminUI,
            Undeletable,
            DefaultScopeID,
            LastModifiedTime,
            LastModifiedBy )
    VALUES (
        @Name,
        @Description,
        @ConsumerID,
        @DisplayInAdminUI,
        @Undeletable,
        @DefaultScopeID,
        GETUTCDATE(),
        @ModifierName
    )
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @LastError
    END
    SET
        @DisplayGroupID = @@IDENTITY
    EXEC
        @LastError = dbo.proc_MSS_ConsumerHasChanged @ConsumerID
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRAN
        RETURN @LastError
    END
    COMMIT TRAN
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DropScopeDisplayGroup' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DropScopeDisplayGroup
GO
CREATE PROCEDURE dbo.proc_MSS_DropScopeDisplayGroup(
    @DisplayGroupID int )
AS
    BEGIN TRANSACTION
    DECLARE @LastError int
    IF NOT EXISTS ( SELECT * FROM dbo.MSSScopeDisplayGroups WHERE DisplayGroupID = @DisplayGroupID )
        RETURN 1
    DECLARE
        @ConsumerID int
    SET
        @ConsumerID = ( SELECT ConsumerID 
                        FROM dbo.MSSScopeDisplayGroups 
                        WHERE DisplayGroupID = @DisplayGroupID )
    EXEC
        @LastError = dbo.proc_MSS_ConsumerHasChanged @ConsumerID
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @LastError
    END
    DELETE FROM
        dbo.MSSScopeDisplayGroups
    WHERE
        DisplayGroupID = @DisplayGroupID
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN 
        ROLLBACK TRANSACTION
        RETURN @LastError
    END
    DELETE FROM
        dbo.MSSScopeDisplayGroupMemberships
    WHERE
        DisplayGroupID = @DisplayGroupID
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN 
        ROLLBACK TRANSACTION
        RETURN @LastError
    END
    COMMIT TRANSACTION
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopeDisplayGroupInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopeDisplayGroupInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopeDisplayGroupInfo(
    @DisplayGroupID int,
    @Name nvarchar( 60 ) OUTPUT,
    @Description nvarchar( 300 ) OUTPUT,
    @ConsumerName nvarchar( 60 ) OUTPUT,
    @DisplayInAdminUI bit OUTPUT,
    @Undeletable bit OUTPUT,
    @DefaultScopeID int OUTPUT,
    @LastModifiedTime datetime OUTPUT,    
    @LastModifiedBy nvarchar( 60 ) OUTPUT )
AS
    SELECT
        @Name = Name,
        @Description = Description,
        @ConsumerName = dbo.MSSRegisteredConsumers.ConsumerName,
        @DisplayInAdminUI = DisplayInAdminUI,
        @Undeletable = Undeletable,
        @DefaultScopeID = DefaultScopeID,
        @LastModifiedTime = LastModifiedTime,
        @LastModifiedBy = LastModifiedBy
    FROM
        dbo.MSSScopeDisplayGroups, dbo.MSSRegisteredConsumers
    WHERE
        DisplayGroupID = @DisplayGroupID AND
        dbo.MSSScopeDisplayGroups.ConsumerID = dbo.MSSRegisteredConsumers.ConsumerID
    IF @@ROWCOUNT = 0
        RETURN 1
    ELSE
        RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetScopeDisplayGroupInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetScopeDisplayGroupInfo
GO
CREATE PROCEDURE dbo.proc_MSS_SetScopeDisplayGroupInfo(
    @DisplayGroupID int,
    @Name nvarchar( 60 ),
    @Description nvarchar( 300 ),
    @DisplayInAdminUI bit,
    @Undeletable bit,
    @DefaultScopeID int,
    @ModifierName nvarchar( 60 ) )
AS
    BEGIN TRANSACTION
    DECLARE @LastError int
    UPDATE
        dbo.MSSScopeDisplayGroups
    SET
        Name = @Name,
        Description = @Description,
        DisplayInAdminUI = @DisplayInAdminUI,
        Undeletable = @Undeletable,
        DefaultScopeID = @DefaultScopeID,
        LastModifiedTime = GETUTCDATE(),
        LastModifiedBy = @ModifierName
    WHERE
        DisplayGroupID = @DisplayGroupID
    IF @@ROWCOUNT = 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN 1
    END
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN 
        ROLLBACK TRANSACTION
        RETURN @LastError
    END
    DECLARE
        @ConsumerID int
    SET
        @ConsumerID = ( SELECT ConsumerID 
                        FROM dbo.MSSScopeDisplayGroups 
                        WHERE DisplayGroupID = @DisplayGroupID )
    EXEC
        @LastError = dbo.proc_MSS_ConsumerHasChanged @ConsumerID
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @LastError
    END
    COMMIT TRANSACTION
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetScopeDisplayGroupListInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetScopeDisplayGroupListInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetScopeDisplayGroupListInfo(
    @DisplayGroupID int )
AS
    SELECT
        ScopeID
    FROM
        dbo.MSSScopeDisplayGroupMemberships
    WHERE
        DisplayGroupID = @DisplayGroupID AND
        Rank >= 0
    ORDER BY
        Rank
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_BeginScopeDisplayGroupList' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_BeginScopeDisplayGroupList
GO
CREATE PROCEDURE dbo.proc_MSS_BeginScopeDisplayGroupList(
    @DisplayGroupID int )
AS
    DELETE FROM
        dbo.MSSScopeDisplayGroupMemberships
    WHERE
        DisplayGroupID = @DisplayGroupID AND
        Rank < 0
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetScopeDisplayGroupListItem' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetScopeDisplayGroupListItem
GO
CREATE PROCEDURE dbo.proc_MSS_SetScopeDisplayGroupListItem(
    @DisplayGroupID int,
    @ScopeID int,
    @Rank int )
AS
    IF EXISTS (
        SELECT 1 
        FROM MSSScopeDisplayGroups 
        WHERE DisplayGroupID = @DisplayGroupID)
    BEGIN        
        INSERT INTO
            dbo.MSSScopeDisplayGroupMemberships
        VALUES (
            @DisplayGroupID,
            @ScopeID,
            @Rank )
    END            
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_EndScopeDisplayGroupList' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_EndScopeDisplayGroupList
GO
CREATE PROCEDURE dbo.proc_MSS_EndScopeDisplayGroupList(
    @DisplayGroupID int )
AS
    BEGIN TRAN
    DECLARE @LastError int
    DELETE FROM
        dbo.MSSScopeDisplayGroupMemberships
    WHERE
        DisplayGroupID = @DisplayGroupID AND
        Rank >= 0
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @LastError
    END
    UPDATE
        dbo.MSSScopeDisplayGroupMemberships
    SET
        Rank = -1 - Rank
    WHERE
        DisplayGroupID = @DisplayGroupID
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRAN
        RETURN @LastError
    END
    UPDATE
        dbo.MSSScopeDisplayGroups
    SET
        LastModifiedTime = GETUTCDATE()
    WHERE
        DisplayGroupID = @DisplayGroupID
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRAN
        RETURN @LastError
    END
    DECLARE
        @ConsumerID int
    SET
        @ConsumerID = ( SELECT ConsumerID 
                        FROM dbo.MSSScopeDisplayGroups 
                        WHERE DisplayGroupID = @DisplayGroupID )
    EXEC
        @LastError = dbo.proc_MSS_ConsumerHasChanged @ConsumerID
    IF @LastError <> 0
    BEGIN
        ROLLBACK TRAN
        RETURN @LastError
    END
    COMMIT TRAN
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddConsumer' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddConsumer
GO
CREATE PROCEDURE dbo.proc_MSS_AddConsumer(
    @ConsumerName nvarchar( 60 ) )
AS
    IF EXISTS ( SELECT * FROM dbo.MSSRegisteredConsumers WHERE ConsumerName = @ConsumerName )
        RETURN 1
    INSERT INTO
        dbo.MSSRegisteredConsumers
    VALUES (
        @ConsumerName,
        0 )
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DropConsumer' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DropConsumer
GO
CREATE PROCEDURE dbo.proc_MSS_DropConsumer(
    @ConsumerName nvarchar( 60 ) )
AS
    DELETE FROM
        dbo.MSSRegisteredConsumers
    WHERE
        ConsumerName = @ConsumerName 
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetConsumers' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetConsumers
GO
CREATE PROCEDURE dbo.proc_MSS_GetConsumers
AS
    SELECT
        ConsumerName
    FROM
        dbo.MSSRegisteredConsumers
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ScopeCacheGetChangedConsumers' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ScopeCacheGetChangedConsumers
GO
CREATE PROCEDURE dbo.proc_MSS_ScopeCacheGetChangedConsumers(
    @Since bigint )
AS
    SELECT
        ConsumerName
    FROM
        dbo.MSSRegisteredConsumers
    WHERE
        LastUpdate > @Since
    SELECT 
        LastConsumerChangeID 
    FROM 
        dbo.MSSScopesSystem
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ScopeCacheGetChanges' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ScopeCacheGetChanges
GO
CREATE PROCEDURE dbo.proc_MSS_ScopeCacheGetChanges(
    @ConsumerName nvarchar( 60 ) )
AS
    DECLARE
        @ConsumerID int
    SET
        @ConsumerID = ( SELECT ConsumerID 
                        FROM dbo.MSSRegisteredConsumers 
                        WHERE ConsumerName = @ConsumerName )
    SELECT
        ScopeID,
        Name,
        Description,
        AlternateResultsPageUrl,
        CompilationState,
        Filter
    FROM
        dbo.MSSScopes 
    WHERE
        ConsumerID = @ConsumerID
    SELECT
        DisplayGroupID,
        Name,
        DefaultScopeID
    FROM
        dbo.MSSScopeDisplayGroups
    WHERE
        ConsumerID = @ConsumerID
    SELECT
        M.DisplayGroupID,
        M.ScopeID,
        M.Rank
    FROM
        dbo.MSSScopeDisplayGroups AS G
    JOIN
        dbo.MSSScopeDisplayGroupMemberships AS M
    ON
        G.DisplayGroupID = M.DisplayGroupID
    WHERE
        G.ConsumerID = @ConsumerID AND
        M.Rank >= 0
    ORDER BY
        M.Rank
    SELECT
        LastUpdate
    FROM
        dbo.MSSRegisteredConsumers
    WHERE
        ConsumerName = @ConsumerName
    RETURN @@ERROR
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_CalculateScopeCompilationPercentComplete' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_CalculateScopeCompilationPercentComplete
GO
CREATE PROCEDURE dbo.proc_MSS_CalculateScopeCompilationPercentComplete
AS
    SET NOCOUNT ON
    UPDATE
        dbo.MSSScopesSystem
    SET
        CompilationPercentComplete = 100,
        CompilationState = 0
    WHERE
        CompilationPercentComplete <> 100 OR
        CompilationState <> 0
GO        
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_FlushAcronyms' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_FlushAcronyms
GO
CREATE PROCEDURE dbo.proc_MSS_FlushAcronyms
AS
BEGIN
    SET NOCOUNT ON;
    declare @PropStoreId AS UNIQUEIDENTIFIER 
    SET @PropStoreId = (SELECT TOP 1 PropertyStoreId FROM MSSSessionAcronyms)
    UPDATE MSSAcronyms SET IsDeleted = 1 WHERE PropertyStoreId = @PropStoreId
    DECLARE @AcronymsNotModified table (AcronymId int NOT NULL);
    UPDATE MSSSessionAcronyms SET AcronymId = MSSAcronyms.AcronymId 
        OUTPUT MSSAcronyms.AcronymId INTO @AcronymsNotModified
        FROM MSSSessionAcronyms
        JOIN MSSAcronyms on MSSSessionAcronyms.AcronymHash = MSSAcronyms.AcronymHash
                        AND MSSSessionAcronyms.DefinitionHash = MSSAcronyms.DefinitionHash
                        AND MSSSessionAcronyms.Definition = MSSAcronyms.Definition
                        AND MSSSessionAcronyms.Acronym = MSSAcronyms.Acronym
                        AND MSSSessionAcronyms.PropertyStoreId = MSSAcronyms.PropertyStoreId
                        AND MSSSessionAcronyms.tenantId = MSSAcronyms.tenantId
    UPDATE MSSAcronyms SET IsDeleted = 0 WHERE AcronymId IN (SELECT AcronymId FROM @AcronymsNotModified)
    INSERT INTO MSSAcronyms (Definition, Acronym, Count, TermCount, AcronymHash, DefinitionHash, PropertyStoreId, IsDeleted, tenantId)
        SELECT DISTINCT Definition, Acronym, Count, TermCount, AcronymHash, DefinitionHash, PropertyStoreId, 0, tenantId
                FROM MSSSessionAcronyms WHERE AcronymId IS NULL
    DECLARE @NewAcronyms table (AcronymId int NOT NULL);
    UPDATE MSSSessionAcronyms SET AcronymId = MSSAcronyms.AcronymId 
        OUTPUT MSSAcronyms.AcronymId INTO @NewAcronyms
        FROM MSSSessionAcronyms
        JOIN MSSAcronyms on MSSSessionAcronyms.AcronymHash = MSSAcronyms.AcronymHash
                        AND MSSSessionAcronyms.DefinitionHash = MSSAcronyms.DefinitionHash
                        AND MSSSessionAcronyms.Definition = MSSAcronyms.Definition
                        AND MSSSessionAcronyms.Acronym = MSSAcronyms.Acronym
                        AND MSSSessionAcronyms.PropertyStoreId = MSSAcronyms.PropertyStoreId
                        AND MSSSessionAcronyms.tenantId = MSSAcronyms.tenantId
        WHERE MSSSessionAcronyms.AcronymId IS NULL
    INSERT INTO MSSAcronymTerms (AcronymId, Term, TermHash, tenantId)
    SELECT AcronymId, Term, TermHash, tenantId FROM MSSSessionAcronyms
        WHERE AcronymId IN (SELECT AcronymId FROM @NewAcronyms)
    DELETE MSSAcronymTerms FROM MSSAcronyms 
        JOIN MSSAcronymTerms on MSSAcronyms.AcronymId = MSSAcronymTerms.AcronymId
        WHERE IsDeleted = 1
    DELETE MSSAcronyms WHERE IsDeleted = 1
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetPopularQueries' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetPopularQueries
GO
CREATE PROCEDURE dbo.proc_MSS_GetPopularQueries
@QueryFrequencyThreshold int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 0 as QueryCount, 0 As ClickCount, Phrase AS QueryString, Locale AS lcid,
            TenantId AS tenantId, SiteId AS siteId, WebId as webId, SourceId AS sourceId,
            CAST('' AS VARBINARY(MAX)) AS resultTypes, CAST(1 AS BIT) AS alwaysSuggest FROM
        MSSLanguageResources AS t
    WHERE [Type] = 2
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetPopularQueriesWithMaxDop' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetPopularQueriesWithMaxDop
GO
CREATE PROCEDURE dbo.proc_MSS_GetPopularQueriesWithMaxDop
@QueryFrequencyThreshold int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 0 as QueryCount, 0 As ClickCount, Phrase AS QueryString, Locale AS lcid,
            TenantId AS tenantId, SiteId AS siteId, WebId as webId, SourceId AS sourceId,
            CAST('' AS VARBINARY(MAX)) AS resultTypes, CAST(1 AS BIT) AS alwaysSuggest FROM
        MSSLanguageResources AS t
    WHERE [Type] = 2
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetPopularQueryCRCs' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetPopularQueryCRCs
GO
CREATE PROCEDURE dbo.proc_MSS_GetPopularQueryCRCs
AS
BEGIN
    SET NOCOUNT ON;
    SELECT o.TenantId, c.QueryStringHash
    FROM  MSSQLogOwner as o
    JOIN MSSQLogSearchCounts as c ON o.OwnerId = c.OwnerId
    ORDER BY o.TenantId
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateTenantPopularQueriesBloomFilter' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateTenantPopularQueriesBloomFilter
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateTenantPopularQueriesBloomFilter
    @TenantId uniqueidentifier,
    @PopularQueries varbinary(MAX)
AS
BEGIN
    SET NOCOUNT ON
    MERGE MSSQLogTenantData AS target
        USING (SELECT @TenantId, @PopularQueries) AS source (tenantId, popularQueries)
        ON (target.tenantId = source.tenantId)
        WHEN MATCHED AND target.popularQueries <> source.popularQueries THEN
            UPDATE SET lastModified = GETUTCDATE(), popularQueries = source.popularQueries
        WHEN NOT MATCHED THEN
            INSERT (tenantId, popularQueries)
            VALUES (source.tenantId, source.popularQueries)
    ;
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetTenantPopularQueriesBloomFilter' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetTenantPopularQueriesBloomFilter
GO
CREATE PROCEDURE dbo.proc_MSS_GetTenantPopularQueriesBloomFilter
    @TenantId uniqueidentifier,
    @PopularQueries varbinary(MAX) OUTPUT
AS
BEGIN
    SET NOCOUNT ON
    SELECT @PopularQueries = popularQueries 
    FROM MSSQLogTenantData
    WHERE tenantId = @TenantId
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_CleanupPopularQueriesBloomFilters' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_CleanupPopularQueriesBloomFilters
GO
CREATE PROCEDURE dbo.proc_MSS_CleanupPopularQueriesBloomFilters
AS
BEGIN
    SET NOCOUNT ON
    DELETE MSSQLogTenantData
    WHERE tenantId NOT IN
    (
        SELECT distinct o.TenantId
        FROM MSSQLogOwner as o
        JOIN MSSQLogSearchCounts as c ON o.OwnerId = c.OwnerId
    )
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetUniqueAcronyms' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetUniqueAcronyms
GO
CREATE PROCEDURE dbo.proc_MSS_GetUniqueAcronyms
AS
BEGIN
    SELECT DISTINCT tenantId, Acronym FROM MSSAcronyms WHERE LEN(Acronym) < 5
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_FlushQueries' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_FlushQueries
GO
CREATE PROCEDURE dbo.proc_MSS_FlushQueries
WITH RECOMPILE
AS
BEGIN
    SET NOCOUNT ON;
    --update owners
    DECLARE @OwnerNotModified TABLE 
    (
        OwnerId INT NOT NULL,
        QueryVolume INT DEFAULT(0) NOT NULL
    );
    UPDATE MSSQLogSessionOwners SET IsNewOwner = 0, OwnerId = MSSQLogOwner.OwnerId
        OUTPUT MSSQLogOwner.OwnerId, 
                INSERTED.QueryVolume INTO @OwnerNotModified
        FROM MSSQLogSessionOwners
        JOIN MSSQLogOwner ON MSSQLogSessionOwners.TenantId = MSSQLogOwner.TenantId
            AND MSSQLogSessionOwners.SiteId = MSSQLogOwner.SiteId
            AND MSSQLogSessionOwners.WebId = MSSQLogOwner.WebId
            AND MSSQLogSessionOwners.SourceId = MSSQLogOwner.SourceId
    UPDATE MSSQLogOwner SET LastReference = GETDATE(), QueryVolume = o.QueryVolume
        FROM MSSQLogOwner
        JOIN (SELECT OwnerId, SUM(QueryVolume) as QueryVolume FROM @OwnerNotModified GROUP BY OwnerId) o 
        ON MSSQLogOwner.OwnerId = o.OwnerId
    INSERT INTO MSSQLogOwner (TenantId, SiteId, WebId, SourceId, QueryVolume, LastReference)
        SELECT DISTINCT TenantId, SiteId, WebId, SourceId, SUM(QueryVolume), GETDATE()
            FROM MSSQLogSessionOwners WHERE IsNewOwner = 1
            GROUP BY TenantId, SiteId, WebId, SourceId
    UPDATE MSSQLogSessionSearchCounts SET OwnerId = MSSQLogOwner.OwnerId
        FROM MSSQLogSessionSearchCounts
        JOIN MSSQLogOwner ON MSSQLogSessionSearchCounts.TenantId = MSSQLogOwner.TenantId
            AND MSSQLogSessionSearchCounts.SiteId = MSSQLogOwner.SiteId
            AND MSSQLogSessionSearchCounts.WebId = MSSQLogOwner.WebId
            AND MSSQLogSessionSearchCounts.SourceId = MSSQLogOwner.SourceId
    UPDATE MSSQLogSessionPropertyStats SET OwnerId = MSSQLogOwner.OwnerId
        FROM MSSQLogSessionPropertyStats
        JOIN MSSQLogOwner ON MSSQLogSessionPropertyStats.TenantId = MSSQLogOwner.TenantId
            AND MSSQLogSessionPropertyStats.SiteId = MSSQLogOwner.SiteId
            AND MSSQLogSessionPropertyStats.WebId = MSSQLogOwner.WebId
            AND MSSQLogSessionPropertyStats.SourceId = MSSQLogOwner.SourceId
    --update query strings
    DECLARE @QueryStringsNotModified TABLE (QueryId INT NOT NULL);
    UPDATE MSSQLogSessionSearchCounts SET IsNewQuery = 0, MSSQLogSessionSearchCounts.QueryId = MSSQLogQueryString.queryId
        OUTPUT MSSQLogQueryString.queryId AS QueryId INTO @QueryStringsNotModified
        FROM MSSQLogSessionSearchCounts
        JOIN MSSQLogQueryString ON MSSQLogSessionSearchCounts.QueryStringHash = MSSQLogQueryString.queryStringHash
            AND MSSQLogSessionSearchCounts.QueryString = MSSQLogQueryString.queryString
    UPDATE MSSQLogQueryString SET lastReference = GETDATE() WHERE queryId IN (SELECT QueryId FROM @QueryStringsNotModified)
    INSERT INTO MSSQLogQueryString (queryString, queryStringHash, lastReference)
        SELECT DISTINCT QueryString, QueryStringHash, GETDATE()
            FROM MSSQLogSessionSearchCounts WHERE IsNewQuery = 1
    UPDATE MSSQLogSessionSearchCounts SET MSSQLogSessionSearchCounts.QueryId = MSSQLogQueryString.queryId
        FROM MSSQLogSessionSearchCounts
        JOIN MSSQLogQueryString ON MSSQLogSessionSearchCounts.QueryStringHash = MSSQLogQueryString.queryStringHash
            AND MSSQLogSessionSearchCounts.QueryString = MSSQLogQueryString.queryString
        WHERE IsNewQuery = 1
    UPDATE MSSQLogSessionPropertyStats SET MSSQLogSessionPropertyStats.QueryId = MSSQLogQueryString.queryId
        FROM MSSQLogSessionPropertyStats
        JOIN MSSQLogQueryString ON MSSQLogSessionPropertyStats.QueryStringHash = MSSQLogQueryString.queryStringHash
            AND MSSQLogSessionPropertyStats.QueryString = MSSQLogQueryString.queryString
    --update property stats
    UPDATE MSSQLogClickPropertyStats SET IsDeleted = 1 
    DECLARE @PropStatsNotModified TABLE 
    (
        OwnerId INT NOT NULL,
        QueryId INT NOT NULL,
        Value INT NULL,
        ClickCount REAL DEFAULT 0.0 NOT NULL
    );
    UPDATE MSSQLogSessionPropertyStats SET IsNewProperty = 0
        OUTPUT MSSQLogClickPropertyStats.OwnerId, 
                MSSQLogClickPropertyStats.QueryId,
                MSSQLogClickPropertyStats.Value,
                INSERTED.ClickCount INTO @PropStatsNotModified
        FROM MSSQLogSessionPropertyStats
        JOIN MSSQLogClickPropertyStats ON MSSQLogSessionPropertyStats.OwnerId = MSSQLogClickPropertyStats.OwnerId
            AND MSSQLogSessionPropertyStats.QueryId = MSSQLogClickPropertyStats.QueryId
            AND MSSQLogSessionPropertyStats.Value = MSSQLogClickPropertyStats.Value
    UPDATE MSSQLogClickPropertyStats SET ClickCount = ps.ClickCount, IsDeleted = 0
        FROM MSSQLogClickPropertyStats
        JOIN @PropStatsNotModified as ps ON ps.OwnerId = MSSQLogClickPropertyStats.OwnerId
            AND ps.QueryId = MSSQLogClickPropertyStats.QueryId
            AND ps.Value = MSSQLogClickPropertyStats.Value
    INSERT INTO MSSQLogClickPropertyStats (QueryId, Value, ClickCount, IsDeleted, OwnerId)
        SELECT QueryId, Value, ClickCount, 0, OwnerId
            FROM MSSQLogSessionPropertyStats WHERE IsNewProperty = 1
    DELETE MSSQLogClickPropertyStats WHERE IsDeleted = 1
    --update search counts
    UPDATE MSSQLogSearchCounts SET IsDeleted = 1 
    DECLARE @QueriesNotModified table (OwnerId INT NOT NULL,
                                        QueryId INT NOT NULL,
                                        QueryCount INT NOT NULL,
                                        ClickCount INT NOT NULL,
                                        AlwaysSuggest BIT NOT NULL);
    UPDATE MSSQLogSessionSearchCounts SET IsNew = 0 
        OUTPUT MSSQLogSearchCounts.OwnerId, 
                MSSQLogSearchCounts.QueryId,
                INSERTED.QueryCount,
                INSERTED.ClickCount,
                INSERTED.AlwaysSuggest INTO @QueriesNotModified
        FROM MSSQLogSessionSearchCounts
        JOIN MSSQLogSearchCounts on MSSQLogSessionSearchCounts.QueryId = MSSQLogSearchCounts.QueryId
            AND MSSQLogSessionSearchCounts.OwnerId = MSSQLogSearchCounts.OwnerId
    UPDATE MSSQLogSearchCounts SET IsDeleted = 0, QueryCount = Q.QueryCount, ClickCount = Q.ClickCount, AlwaysSuggest = Q.AlwaysSuggest
        FROM MSSQLogSearchCounts
        JOIN (SELECT OwnerId, QueryId, MAX(QueryCount) as QueryCount, MAX(ClickCount) as ClickCount, MAX(CAST(AlwaysSuggest AS INT)) as AlwaysSuggest FROM @QueriesNotModified GROUP BY OwnerId, QueryId) Q 
            ON MSSQLogSearchCounts.OwnerId = Q.OwnerId
            AND MSSQLogSearchCounts.QueryId = Q.QueryId
    INSERT INTO MSSQLogSearchCounts (QueryId, QueryCount, ClickCount, TermCount, IsDeleted, OwnerId, QueryString, QueryStringHash, LCID, AlwaysSuggest)
        SELECT DISTINCT QueryId, MAX(QueryCount), MAX(ClickCount), TermCount, 0, OwnerId, QueryString, QueryStringHash, LCID, MAX(CAST(AlwaysSuggest AS INT))
                FROM MSSQLogSessionSearchCounts WHERE IsNew = 1
                GROUP BY QueryId, TermCount, OwnerId, QueryString, QueryStringHash, LCID
    INSERT INTO MSSQLogQueryTerms (QueryId, QueryTerm, QueryTermHash, QueryCount, OwnerId)
    SELECT DISTINCT QueryId, QueryTerm, QueryTermHash, MAX(QueryCount), OwnerId FROM MSSQLogSessionSearchCounts
        WHERE IsNew = 1
        GROUP BY QueryId, QueryTerm, QueryTermHash, OwnerId
    DELETE MSSQLogQueryTerms FROM MSSQLogSearchCounts 
        JOIN MSSQLogQueryTerms on MSSQLogSearchCounts.QueryId = MSSQLogQueryTerms.QueryId
            AND MSSQLogSearchCounts.OwnerId = MSSQLogQueryTerms.OwnerId
        WHERE IsDeleted = 1
    DELETE MSSQLogSearchCounts WHERE IsDeleted = 1
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_FlushQueriesWithMaxDop' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_FlushQueriesWithMaxDop
GO
CREATE PROCEDURE dbo.proc_MSS_FlushQueriesWithMaxDop
WITH RECOMPILE
AS
BEGIN
	SET NOCOUNT ON;
	--update owners
	DECLARE @OwnerNotModified TABLE 
	(
	OwnerId INT NOT NULL,
	QueryVolume INT DEFAULT(0) NOT NULL
	);
	UPDATE MSSQLogSessionOwners SET IsNewOwner = 0, OwnerId = MSSQLogOwner.OwnerId
	OUTPUT MSSQLogOwner.OwnerId, 
			INSERTED.QueryVolume INTO @OwnerNotModified
	FROM MSSQLogSessionOwners
	JOIN MSSQLogOwner ON MSSQLogSessionOwners.TenantId = MSSQLogOwner.TenantId
		AND MSSQLogSessionOwners.SiteId = MSSQLogOwner.SiteId
		AND MSSQLogSessionOwners.WebId = MSSQLogOwner.WebId
		AND MSSQLogSessionOwners.SourceId = MSSQLogOwner.SourceId
	OPTION (MAXDOP 1)
	UPDATE MSSQLogOwner SET LastReference = GETDATE(), QueryVolume = o.QueryVolume
	FROM MSSQLogOwner
	JOIN (SELECT OwnerId, SUM(QueryVolume) as QueryVolume FROM @OwnerNotModified GROUP BY OwnerId) o 
	ON MSSQLogOwner.OwnerId = o.OwnerId
	OPTION (MAXDOP 1)
	INSERT INTO MSSQLogOwner (TenantId, SiteId, WebId, SourceId, QueryVolume, LastReference)
	SELECT DISTINCT TenantId, SiteId, WebId, SourceId, SUM(QueryVolume), GETDATE()
		FROM MSSQLogSessionOwners WHERE IsNewOwner = 1
		GROUP BY TenantId, SiteId, WebId, SourceId
	OPTION (MAXDOP 1)
	UPDATE MSSQLogSessionSearchCounts SET OwnerId = MSSQLogOwner.OwnerId
	FROM MSSQLogSessionSearchCounts
	JOIN MSSQLogOwner ON MSSQLogSessionSearchCounts.TenantId = MSSQLogOwner.TenantId
		AND MSSQLogSessionSearchCounts.SiteId = MSSQLogOwner.SiteId
		AND MSSQLogSessionSearchCounts.WebId = MSSQLogOwner.WebId
		AND MSSQLogSessionSearchCounts.SourceId = MSSQLogOwner.SourceId
	OPTION (MAXDOP 1)
	UPDATE MSSQLogSessionPropertyStats SET OwnerId = MSSQLogOwner.OwnerId
	FROM MSSQLogSessionPropertyStats
	JOIN MSSQLogOwner ON MSSQLogSessionPropertyStats.TenantId = MSSQLogOwner.TenantId
		AND MSSQLogSessionPropertyStats.SiteId = MSSQLogOwner.SiteId
		AND MSSQLogSessionPropertyStats.WebId = MSSQLogOwner.WebId
		AND MSSQLogSessionPropertyStats.SourceId = MSSQLogOwner.SourceId
	OPTION (MAXDOP 1)
	--update query strings
	DECLARE @QueryStringsNotModified TABLE (QueryId INT NOT NULL);
	UPDATE MSSQLogSessionSearchCounts SET IsNewQuery = 0, MSSQLogSessionSearchCounts.QueryId = MSSQLogQueryString.queryId
	OUTPUT MSSQLogQueryString.queryId AS QueryId INTO @QueryStringsNotModified
	FROM MSSQLogSessionSearchCounts
	JOIN MSSQLogQueryString ON MSSQLogSessionSearchCounts.QueryStringHash = MSSQLogQueryString.queryStringHash
		AND MSSQLogSessionSearchCounts.QueryString = MSSQLogQueryString.queryString
	OPTION (MAXDOP 1)
	UPDATE MSSQLogQueryString SET lastReference = GETDATE() WHERE queryId IN (SELECT QueryId FROM @QueryStringsNotModified)
	OPTION (MAXDOP 1)
	INSERT INTO MSSQLogQueryString (queryString, queryStringHash, lastReference)
	SELECT DISTINCT QueryString, QueryStringHash, GETDATE()
		FROM MSSQLogSessionSearchCounts WHERE IsNewQuery = 1
	OPTION (MAXDOP 1)
	UPDATE MSSQLogSessionSearchCounts SET MSSQLogSessionSearchCounts.QueryId = MSSQLogQueryString.queryId
	FROM MSSQLogSessionSearchCounts
	JOIN MSSQLogQueryString ON MSSQLogSessionSearchCounts.QueryStringHash = MSSQLogQueryString.queryStringHash
		AND MSSQLogSessionSearchCounts.QueryString = MSSQLogQueryString.queryString
	WHERE IsNewQuery = 1
	OPTION (MAXDOP 1)
	UPDATE MSSQLogSessionPropertyStats SET MSSQLogSessionPropertyStats.QueryId = MSSQLogQueryString.queryId
	FROM MSSQLogSessionPropertyStats
	JOIN MSSQLogQueryString ON MSSQLogSessionPropertyStats.QueryStringHash = MSSQLogQueryString.queryStringHash
		AND MSSQLogSessionPropertyStats.QueryString = MSSQLogQueryString.queryString
	OPTION (MAXDOP 1)
	--update property stats
	UPDATE MSSQLogClickPropertyStats SET IsDeleted = 1
	OPTION (MAXDOP 1)
	DECLARE @PropStatsNotModified TABLE 
	(
	OwnerId INT NOT NULL,
	QueryId INT NOT NULL,
	Value INT NULL,
	ClickCount REAL DEFAULT 0.0 NOT NULL
	);
	UPDATE MSSQLogSessionPropertyStats SET IsNewProperty = 0
	OUTPUT MSSQLogClickPropertyStats.OwnerId, 
			MSSQLogClickPropertyStats.QueryId,
			MSSQLogClickPropertyStats.Value,
			INSERTED.ClickCount INTO @PropStatsNotModified
	FROM MSSQLogSessionPropertyStats
	JOIN MSSQLogClickPropertyStats ON MSSQLogSessionPropertyStats.OwnerId = MSSQLogClickPropertyStats.OwnerId
		AND MSSQLogSessionPropertyStats.QueryId = MSSQLogClickPropertyStats.QueryId
		AND MSSQLogSessionPropertyStats.Value = MSSQLogClickPropertyStats.Value
	OPTION (MAXDOP 1)
	UPDATE MSSQLogClickPropertyStats SET ClickCount = ps.ClickCount, IsDeleted = 0
	FROM MSSQLogClickPropertyStats
	JOIN @PropStatsNotModified as ps ON ps.OwnerId = MSSQLogClickPropertyStats.OwnerId
		AND ps.QueryId = MSSQLogClickPropertyStats.QueryId
		AND ps.Value = MSSQLogClickPropertyStats.Value
	OPTION (MAXDOP 1)
	INSERT INTO MSSQLogClickPropertyStats (QueryId, Value, ClickCount, IsDeleted, OwnerId)
	SELECT QueryId, Value, ClickCount, 0, OwnerId
		FROM MSSQLogSessionPropertyStats WHERE IsNewProperty = 1
	OPTION (MAXDOP 1)
	DELETE MSSQLogClickPropertyStats WHERE IsDeleted = 1
	OPTION (MAXDOP 1)
	--update search counts
	UPDATE MSSQLogSearchCounts SET IsDeleted = 1
	OPTION (MAXDOP 1)
	DECLARE @QueriesNotModified table (OwnerId INT NOT NULL,
									QueryId INT NOT NULL,
									QueryCount INT NOT NULL,
									ClickCount INT NOT NULL,
									AlwaysSuggest BIT NOT NULL);
	UPDATE MSSQLogSessionSearchCounts SET IsNew = 0 
	OUTPUT MSSQLogSearchCounts.OwnerId, 
			MSSQLogSearchCounts.QueryId,
			INSERTED.QueryCount,
			INSERTED.ClickCount,
			INSERTED.AlwaysSuggest INTO @QueriesNotModified
	FROM MSSQLogSessionSearchCounts
	JOIN MSSQLogSearchCounts on MSSQLogSessionSearchCounts.QueryId = MSSQLogSearchCounts.QueryId
		AND MSSQLogSessionSearchCounts.OwnerId = MSSQLogSearchCounts.OwnerId
	OPTION (MAXDOP 1)
	UPDATE MSSQLogSearchCounts SET IsDeleted = 0, QueryCount = Q.QueryCount, ClickCount = Q.ClickCount, AlwaysSuggest = Q.AlwaysSuggest
	FROM MSSQLogSearchCounts
	JOIN (SELECT OwnerId, QueryId, MAX(QueryCount) as QueryCount, MAX(ClickCount) as ClickCount, MAX(CAST(AlwaysSuggest AS INT)) as AlwaysSuggest FROM @QueriesNotModified GROUP BY OwnerId, QueryId) Q 
		ON MSSQLogSearchCounts.OwnerId = Q.OwnerId
		AND MSSQLogSearchCounts.QueryId = Q.QueryId
	OPTION (MAXDOP 1)
	INSERT INTO MSSQLogSearchCounts (QueryId, QueryCount, ClickCount, TermCount, IsDeleted, OwnerId, QueryString, QueryStringHash, LCID, AlwaysSuggest)
	SELECT DISTINCT QueryId, MAX(QueryCount), MAX(ClickCount), TermCount, 0, OwnerId, QueryString, QueryStringHash, LCID, MAX(CAST(AlwaysSuggest AS INT))
			FROM MSSQLogSessionSearchCounts WHERE IsNew = 1
			GROUP BY QueryId, TermCount, OwnerId, QueryString, QueryStringHash, LCID
	OPTION (MAXDOP 1)
	INSERT INTO MSSQLogQueryTerms (QueryId, QueryTerm, QueryTermHash, QueryCount, OwnerId)
	SELECT DISTINCT QueryId, QueryTerm, QueryTermHash, MAX(QueryCount), OwnerId FROM MSSQLogSessionSearchCounts
	WHERE IsNew = 1
	GROUP BY QueryId, QueryTerm, QueryTermHash, OwnerId
	OPTION (MAXDOP 1)
	DELETE MSSQLogQueryTerms FROM MSSQLogSearchCounts 
	JOIN MSSQLogQueryTerms on MSSQLogSearchCounts.QueryId = MSSQLogQueryTerms.QueryId
		AND MSSQLogSearchCounts.OwnerId = MSSQLogQueryTerms.OwnerId
	WHERE IsDeleted = 1
	OPTION (MAXDOP 1)
	DELETE MSSQLogSearchCounts WHERE IsDeleted = 1
	OPTION (MAXDOP 1)
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetPopularQueriesInSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetPopularQueriesInSource
GO
CREATE PROCEDURE dbo.proc_MSS_GetPopularQueriesInSource
    @startQuery int,
    @queryCount int,
    @webId uniqueidentifier,
    @sourceId uniqueidentifier
AS
BEGIN
    WITH PopularQueries AS
    (
        SELECT
            QueryString, QueryCount, ClickCount, LCID,
            ROW_NUMBER() OVER (ORDER BY QueryStringHash, QueryString) AS 'RowNumber'
        FROM
            MSSQLogSearchCounts q
        INNER JOIN 
            MSSQLogOwner own
        ON
            q.OwnerId = own.OwnerId
        WHERE
            own.WebId = @webId AND 
            own.SourceId = @sourceId
    )
    SELECT 
        QueryString, QueryCount, ClickCount, LCID
    FROM
        PopularQueries
    WHERE
        RowNumber BETWEEN @startQuery + 1 AND @startQuery + @queryCount
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_FlushPersonalQueries' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_FlushPersonalQueries
GO
CREATE PROCEDURE dbo.proc_MSS_FlushPersonalQueries
WITH RECOMPILE
AS
BEGIN
    SET NOCOUNT ON;
    --update query strings
    DECLARE @QueryStringsNotModified TABLE (QueryId INT NOT NULL);
    UPDATE MSSQLogSessionPersonalQueries SET IsNewQuery = 0, MSSQLogSessionPersonalQueries.QueryId = MSSQLogQueryString.queryId
        OUTPUT MSSQLogQueryString.queryId AS QueryId INTO @QueryStringsNotModified
        FROM MSSQLogSessionPersonalQueries
        JOIN MSSQLogQueryString ON MSSQLogSessionPersonalQueries.QueryStringHash = MSSQLogQueryString.queryStringHash
            AND MSSQLogSessionPersonalQueries.QueryString = MSSQLogQueryString.queryString
    UPDATE MSSQLogQueryString SET lastReference = GETDATE() WHERE queryId IN (SELECT QueryId FROM @QueryStringsNotModified)
    INSERT INTO MSSQLogQueryString (queryString, queryStringHash, lastReference)
        SELECT DISTINCT QueryString, QueryStringHash, GETDATE()
            FROM MSSQLogSessionPersonalQueries WHERE IsNewQuery = 1
    UPDATE MSSQLogSessionPersonalQueries SET MSSQLogSessionPersonalQueries.QueryId = MSSQLogQueryString.queryId
        FROM MSSQLogSessionPersonalQueries
        JOIN MSSQLogQueryString ON MSSQLogSessionPersonalQueries.QueryStringHash = MSSQLogQueryString.queryStringHash
            AND MSSQLogSessionPersonalQueries.QueryString = MSSQLogQueryString.queryString
        WHERE IsNewQuery = 1
    --update urls
    DECLARE @UrlsNotModified TABLE 
    (
        UrlId INT NOT NULL, 
        Title NVARCHAR(1500) NULL,
        TitleHash INT NULL
    );
    UPDATE MSSQLogSessionPersonalQueries SET IsNewUrl = 0, ClickedUrlId = MSSQLogUrl.urlId
        OUTPUT MSSQLogUrl.urlId,
            INSERTED.ClickedUrlTitle,
            INSERTED.ClickedUrlTitleHash INTO @UrlsNotModified
        FROM MSSQLogSessionPersonalQueries
        JOIN MSSQLogUrl ON MSSQLogSessionPersonalQueries.ClickedUrlHash = MSSQLogUrl.urlHash
            AND MSSQLogSessionPersonalQueries.ClickedUrl = MSSQLogUrl.url
    UPDATE MSSQLogUrl SET lastReference = GETDATE() WHERE urlId IN (SELECT UrlId FROM @UrlsNotModified)
    UPDATE MSSQLogUrl SET Title = u.Title, TitleHash = u.TitleHash 
        FROM MSSQLogUrl
        JOIN @UrlsNotModified AS u ON u.UrlId = MSSQLogUrl.urlId
        WHERE MSSQLogUrl.TitleHash <> u.TitleHash
    INSERT INTO MSSQLogUrl (url, urlHash, lastReference, Title, TitleHash)
        SELECT DISTINCT ClickedUrl, ClickedUrlHash, GETDATE(), ClickedUrlTitle, ClickedUrlTitleHash
            FROM MSSQLogSessionPersonalQueries WHERE IsNewUrl = 1
    UPDATE MSSQLogSessionPersonalQueries SET ClickedUrlId = MSSQLogUrl.urlId
        FROM MSSQLogSessionPersonalQueries
        JOIN MSSQLogUrl ON MSSQLogSessionPersonalQueries.ClickedUrlHash = MSSQLogUrl.urlHash
            AND MSSQLogSessionPersonalQueries.ClickedUrl = MSSQLogUrl.url
        WHERE IsNewUrl = 1
    --update owners
    DECLARE @OwnerNotModified TABLE (OwnerId INT NOT NULL);
    UPDATE MSSQLogSessionPersonalQueries SET IsNewOwner = 0, OwnerId = MSSQLogOwner.OwnerId
        OUTPUT MSSQLogOwner.OwnerId INTO @OwnerNotModified
        FROM MSSQLogSessionPersonalQueries
        JOIN MSSQLogOwner ON MSSQLogSessionPersonalQueries.TenantId = MSSQLogOwner.TenantId
            AND MSSQLogSessionPersonalQueries.SiteId = MSSQLogOwner.SiteId
            AND MSSQLogSessionPersonalQueries.WebId = MSSQLogOwner.WebId
            AND MSSQLogSessionPersonalQueries.SourceId = MSSQLogOwner.SourceId
    UPDATE MSSQLogOwner SET LastReference = GETDATE() WHERE OwnerId IN (SELECT OwnerId FROM @OwnerNotModified)
    INSERT INTO MSSQLogOwner (TenantId, SiteId, WebId, SourceId, LastReference)
        SELECT DISTINCT TenantId, SiteId, WebId, SourceId, GETDATE()
            FROM MSSQLogSessionPersonalQueries WHERE IsNewOwner = 1
    UPDATE MSSQLogSessionPersonalQueries SET OwnerId = MSSQLogOwner.OwnerId
        FROM MSSQLogSessionPersonalQueries
        JOIN MSSQLogOwner ON MSSQLogSessionPersonalQueries.TenantId = MSSQLogOwner.TenantId
            AND MSSQLogSessionPersonalQueries.SiteId = MSSQLogOwner.SiteId
            AND MSSQLogSessionPersonalQueries.WebId = MSSQLogOwner.WebId
            AND MSSQLogSessionPersonalQueries.SourceId = MSSQLogOwner.SourceId
        WHERE IsNewOwner = 1
    --update personal queries
    UPDATE MSSQLogPersonalQueries SET IsDeleted = 1 
    UPDATE MSSQLogPersonalResults SET IsDeleted = 1
    DECLARE @QueriesNotModified table 
    (
        OwnerId INT NOT NULL,
        QueryId INT NOT NULL, 
        UserName [NVARCHAR] (256) NOT NULL,
        SearchTime DATETIME NULL
    );
    UPDATE MSSQLogSessionPersonalQueries SET IsNew = 0 
        OUTPUT MSSQLogPersonalQueries.OwnerId, 
                MSSQLogPersonalQueries.QueryId, 
                MSSQLogPersonalQueries.UserName,
                MSSQLogPersonalQueries.SearchTime
            INTO @QueriesNotModified
        FROM MSSQLogSessionPersonalQueries
        JOIN MSSQLogPersonalQueries ON MSSQLogSessionPersonalQueries.QueryId = MSSQLogPersonalQueries.QueryId
            AND MSSQLogSessionPersonalQueries.OwnerId = MSSQLogPersonalQueries.OwnerId
            AND MSSQLogSessionPersonalQueries.UserName = MSSQLogPersonalQueries.UserName
    UPDATE MSSQLogPersonalQueries SET IsDeleted = 0, SearchTime = q.SearchTime FROM MSSQLogPersonalQueries
        JOIN @QueriesNotModified AS q ON q.QueryId = MSSQLogPersonalQueries.QueryId
            AND q.OwnerId = MSSQLogPersonalQueries.OwnerId
            AND q.UserName = MSSQLogPersonalQueries.UserName
    INSERT INTO MSSQLogPersonalQueries (OwnerId, UserName, QueryId, QueryCount, TermCount, IsDeleted, QueryString, QueryStringHash, SearchTime)
        SELECT OwnerId, UserName, QueryId, MAX(QueryCount) AS QueryCount, TermCount, 0 as IsDeleted, MAX(QueryString) AS QueryString, MAX(QueryStringHash) AS QueryStringHash, MAX(SearchTime) AS SearchTime
                FROM MSSQLogSessionPersonalQueries WHERE IsNew = 1
                GROUP BY OwnerId, UserName, QueryId, TermCount
    INSERT INTO MSSQLogPersonalQueryTerms (OwnerId, UserName, QueryId, QueryTerm, QueryTermHash)
    SELECT DISTINCT OwnerId, UserName, QueryId, QueryTerm, QueryTermHash FROM MSSQLogSessionPersonalQueries
        WHERE IsNew = 1
    DELETE MSSQLogPersonalQueryTerms FROM MSSQLogPersonalQueries 
        JOIN MSSQLogPersonalQueryTerms ON MSSQLogPersonalQueries.QueryId = MSSQLogPersonalQueryTerms.QueryId
            AND MSSQLogPersonalQueries.UserName = MSSQLogPersonalQueryTerms.UserName
            AND MSSQLogPersonalQueries.OwnerId= MSSQLogPersonalQueryTerms.OwnerId
        WHERE IsDeleted = 1
    DELETE MSSQLogPersonalQueries WHERE IsDeleted = 1
    --update personal results
    DECLARE @ResultsNotModified table 
    (
        OwnerId INT NOT NULL,
        QueryId INT NOT NULL, 
        UserName [NVARCHAR] (256) NOT NULL,
        QueryCount INT NOT NULL,
        ClickedUrlId INT NOT NULL,
        SearchTime DATETIME NULL
    );
    UPDATE MSSQLogSessionPersonalQueries SET IsNewResult = 0 
        OUTPUT MSSQLogPersonalResults.OwnerId, 
                MSSQLogPersonalResults.QueryId, 
                MSSQLogPersonalResults.UserName,
                MSSQLogPersonalResults.ClickCount,
                MSSQLogPersonalResults.ClickedUrlId,
                MSSQLogPersonalResults.SearchTime
            INTO @ResultsNotModified
        FROM MSSQLogSessionPersonalQueries
        JOIN MSSQLogPersonalResults ON MSSQLogSessionPersonalQueries.QueryId = MSSQLogPersonalResults.QueryId
            AND MSSQLogSessionPersonalQueries.OwnerId = MSSQLogPersonalResults.OwnerId
            AND MSSQLogSessionPersonalQueries.UserName = MSSQLogPersonalResults.UserName
            AND MSSQLogSessionPersonalQueries.ClickedUrlId = MSSQLogPersonalResults.ClickedUrlId;
    UPDATE MSSQLogPersonalResults SET IsDeleted = 0, ClickCount = QueryCount, SearchTime = r.SearchTime 
        FROM MSSQLogPersonalResults
        JOIN @ResultsNotModified as r ON 
            r.QueryId = MSSQLogPersonalResults.QueryId
            AND r.OwnerId = MSSQLogPersonalResults.OwnerId
            AND r.UserName = MSSQLogPersonalResults.UserName
            AND r.ClickedUrlId = MSSQLogPersonalResults.ClickedUrlId
    INSERT INTO MSSQLogPersonalResults (OwnerId, UserName, QueryId, ClickedUrlId, IsBestBet, ClickCount, IsDeleted, SearchTime)
        SELECT DISTINCT OwnerId, UserName, QueryId, ClickedUrlId, IsBestBet, QueryCount, 0, SearchTime
                FROM MSSQLogSessionPersonalQueries WHERE IsNewResult = 1
    DELETE MSSQLogPersonalResults WHERE IsDeleted = 1
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ClearImportedQueriesSession' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ClearImportedQueriesSession
GO
CREATE PROCEDURE dbo.proc_MSS_ClearImportedQueriesSession
    @importType smallint,
    @tenantId uniqueidentifier,
    @siteId uniqueidentifier,
    @webId uniqueidentifier,
    @sourceId uniqueidentifier
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM 
        MSSQLogSessionSearchCounts
    WHERE
        TenantId = @tenantId AND
        SiteId = @siteId AND
        WebId = @webId AND
        SourceId = @sourceId AND
        ImportType = @importType
    DELETE FROM 
        MSSQLogSessionOwners
    WHERE
        TenantId = @tenantId AND
        SiteId = @siteId AND
        WebId = @webId AND
        SourceId = @sourceId AND
        ImportType = @importType
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQuerySuggestions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQuerySuggestions
GO
CREATE PROCEDURE dbo.proc_MSS_GetQuerySuggestions
    -- Add the parameters for the stored procedure here
    @tenantId uniqueidentifier,
    @siteId uniqueidentifier,
    @webId uniqueidentifier,
    @sourceId uniqueidentifier,
    @UserName nvarchar(256),
    @q nvarchar(1024),
    @qHash int,
    @nTerms int,
    @nMaxSuggestions int,
    @nMaxResultSuggestions int,
    @LastTerm nvarchar(256),
    @qHash0 int,
    @qHash1 int,
    @qHash2 int,
    @qHash3 int,
    @qHash4 int,
    @qHash01 int,
    @qHash12 int,
    @qHash23 int,
    @qHash34 int,
    @q0 nvarchar(256),
    @q1 nvarchar(256),
    @q2 nvarchar(256),
    @q3 nvarchar(256),
    @q4 nvarchar(256),
    @QueryFrequencyThreshold int,
    @TermFrequencyCutOff int
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;
    -- get the list of owners
      DECLARE @Owners TABLE (OwnerId INT NOT NULL);
    IF @siteId <> CAST('00000000-0000-0000-0000-000000000000' AS UNIQUEIDENTIFIER)
            IF @webId <> CAST('00000000-0000-0000-0000-000000000000' AS UNIQUEIDENTIFIER)
                  IF @sourceId <> CAST('00000000-0000-0000-0000-000000000000' AS UNIQUEIDENTIFIER)
                        INSERT INTO @Owners SELECT OwnerId FROM MSSQLogOwner 
                              WHERE (TenantId = @tenantId OR 
                            ((TenantId = '0C37852B-34D0-418E-91C6-2AC25AF4BE5B' OR TenantId = '00000000-0000-0000-0000-000000000000') AND
                                              (@tenantId= '00000000-0000-0000-0000-000000000000' OR @tenantId = '0C37852B-34D0-418E-91C6-2AC25AF4BE5B')))
                              AND
                                    (SourceId = @sourceId OR SourceId = CAST('00000000-0000-0000-0000-000000000000' AS UNIQUEIDENTIFIER))
                              AND
                              (SiteId = @siteId AND 
                                    (WebId = @webId OR
                                    WebId = CAST('00000000-0000-0000-0000-000000000000' AS UNIQUEIDENTIFIER))
                              OR SiteId = CAST('00000000-0000-0000-0000-000000000000' AS UNIQUEIDENTIFIER))
                  ELSE
                        INSERT INTO @Owners SELECT OwnerId FROM MSSQLogOwner 
                              WHERE (TenantId = @tenantId OR 
                            ((TenantId = '0C37852B-34D0-418E-91C6-2AC25AF4BE5B' OR TenantId = '00000000-0000-0000-0000-000000000000') AND
                                              (@tenantId= '00000000-0000-0000-0000-000000000000' OR @tenantId = '0C37852B-34D0-418E-91C6-2AC25AF4BE5B'))) 
                                          AND  
                                          (SiteId = @siteId AND (WebId = @webId OR WebId = CAST('00000000-0000-0000-0000-000000000000' AS UNIQUEIDENTIFIER)) OR
                                                SiteId = CAST('00000000-0000-0000-0000-000000000000' AS UNIQUEIDENTIFIER))
            ELSE
                  INSERT INTO @Owners SELECT OwnerId FROM MSSQLogOwner 
                        WHERE (TenantId = @tenantId OR 
                            ((TenantId = '0C37852B-34D0-418E-91C6-2AC25AF4BE5B' OR TenantId = '00000000-0000-0000-0000-000000000000') AND
                                              (@tenantId= '00000000-0000-0000-0000-000000000000' OR @tenantId = '0C37852B-34D0-418E-91C6-2AC25AF4BE5B'))) 
                                    AND  (SiteId = @siteId OR SiteId = CAST('00000000-0000-0000-0000-000000000000' AS UNIQUEIDENTIFIER))
      ELSE
            INSERT INTO @Owners SELECT OwnerId FROM MSSQLogOwner 
                  WHERE (TenantId = @tenantId OR 
                    ((TenantId = '0C37852B-34D0-418E-91C6-2AC25AF4BE5B' OR TenantId = '00000000-0000-0000-0000-000000000000') AND
                                              (@tenantId= '00000000-0000-0000-0000-000000000000' OR @tenantId = '0C37852B-34D0-418E-91C6-2AC25AF4BE5B'))) 
      DECLARE @ClearSearchClicksDate AS DATETIME
    DECLARE @EnableQuerySuggestions AS BIT
    DECLARE @EnablePersonalSuggestions AS BIT
    DECLARE @ReturnResultsOnly AS BIT
    SELECT @EnableQuerySuggestions=MIN(CAST(Enabled AS INT)) FROM MSSQuerySuggestionSettings
        join MSSQLogOwner on MSSQLogOwner.TenantId = MSSQuerySuggestionSettings.TenantId
            AND MSSQLogOwner.SiteId = MSSQuerySuggestionSettings.SiteId
            AND MSSQLogOwner.WebId = MSSQuerySuggestionSettings.WebId
            AND MSSQLogOwner.OwnerId IN (SELECT OwnerId FROM @Owners)
    IF @EnableQuerySuggestions = 0
        RETURN
      SELECT @ClearSearchClicksDate = ClearClickHistory, @EnableQuerySuggestions = EnableQuerySuggestions,  
        @EnablePersonalSuggestions = EnablePersonalSuggestions FROM MSSUserPreference WHERE UserName = @UserName
      IF @ClearSearchClicksDate IS NULL
            SET @ClearSearchClicksDate = '2/12/1996'
      IF @EnablePersonalSuggestions IS NULL
            SET @EnablePersonalSuggestions = 1
      IF @EnableQuerySuggestions IS NULL
            SET @EnableQuerySuggestions = 1
    IF @EnableQuerySuggestions = 0
        RETURN
    IF(LEN(@q) = 0)
            SET @ReturnResultsOnly = 1
      ELSE
            SET @ReturnResultsOnly = 0
    -- Insert statements for procedure here
    -- Handles query broadening/narrowing, acronym expansion/collapsing
    -- No inflection or synonyms
    -- Variables: @q contains the full query; @q0, @q1, etc. contain query terms;
    -- @q12, @q23, etc. contain concatenations of adjacent terms; @qHash, @qHash0, etc.
    -- contain hashes of these strings
    -- Top 20 queries
    --   Primary sort: number of common terms with the original query
    --   Secondary sort: count in the search logs
    CREATE TABLE #TermHashes (TermHash int NOT NULL)
    CREATE UNIQUE CLUSTERED INDEX #IX_TermHashes on #TermHashes (TermHash) WITH (IGNORE_DUP_KEY=ON)
    INSERT INTO #TermHashes VALUES(@qHash0)
    INSERT INTO #TermHashes VALUES(@qHash01)
    IF @qHash1 <> 0 INSERT INTO #TermHashes VALUES(@qHash1)
    IF @qHash2 <> 0 INSERT INTO #TermHashes VALUES(@qHash2)
    IF @qHash3 <> 0 INSERT INTO #TermHashes VALUES(@qHash3)
    IF @qHash4 <> 0 INSERT INTO #TermHashes VALUES(@qHash4)
    IF @qHash12 <> 0 INSERT INTO #TermHashes VALUES(@qHash12)
    IF @qHash23 <> 0 INSERT INTO #TermHashes VALUES(@qHash23)
    IF @qHash34 <> 0 INSERT INTO #TermHashes VALUES(@qHash34)
    DECLARE @TermHashesToInsert TABLE (TermHash int not null)
    IF LEN(@q0) > 0
    BEGIN
        DELETE FROM @TermHashesToInsert
        INSERT INTO @TermHashesToInsert SELECT DISTINCT QueryTermHash FROM MSSQLogQueryTerms where QueryTerm like @q0 + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)
                    UNION ALL SELECT QueryTermHash FROM MSSQLogPersonalQueryTerms WHERE QueryTerm like @q0 + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)
        IF (SELECT COUNT(*) FROM  @TermHashesToInsert) < @TermFrequencyCutOff
            INSERT INTO #TermHashes SELECT TermHash FROM @TermHashesToInsert
    END
    IF LEN(@q1) > 0
    BEGIN
        DELETE FROM @TermHashesToInsert
        INSERT INTO @TermHashesToInsert SELECT DISTINCT QueryTermHash FROM MSSQLogQueryTerms where QueryTerm like @q1 + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)
                    UNION ALL SELECT QueryTermHash FROM MSSQLogPersonalQueryTerms WHERE QueryTerm like @q1 + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)
        IF (SELECT COUNT(*) FROM  @TermHashesToInsert) < @TermFrequencyCutOff
            INSERT INTO #TermHashes SELECT TermHash FROM @TermHashesToInsert
    END
    IF LEN(@q2) > 0
    BEGIN
        DELETE FROM @TermHashesToInsert
        INSERT INTO @TermHashesToInsert SELECT DISTINCT QueryTermHash FROM MSSQLogQueryTerms where QueryTerm like @q2 + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)
                    UNION ALL SELECT QueryTermHash FROM MSSQLogPersonalQueryTerms WHERE QueryTerm like @q2 + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)
        IF (SELECT COUNT(*) FROM  @TermHashesToInsert) < @TermFrequencyCutOff
            INSERT INTO #TermHashes SELECT TermHash FROM @TermHashesToInsert
    END
    IF LEN(@q3) > 0
    BEGIN
        DELETE FROM @TermHashesToInsert
        INSERT INTO @TermHashesToInsert SELECT DISTINCT QueryTermHash FROM MSSQLogQueryTerms where QueryTerm like @q3 + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)
                    UNION ALL SELECT QueryTermHash FROM MSSQLogPersonalQueryTerms WHERE QueryTerm like @q3 + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)
        IF (SELECT COUNT(*) FROM  @TermHashesToInsert) < @TermFrequencyCutOff
            INSERT INTO #TermHashes SELECT TermHash FROM @TermHashesToInsert
    END
    IF LEN(@q4) > 0
    BEGIN
        DELETE FROM @TermHashesToInsert
        INSERT INTO @TermHashesToInsert SELECT DISTINCT QueryTermHash FROM MSSQLogQueryTerms where QueryTerm like @q4 + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)
                    UNION ALL SELECT QueryTermHash FROM MSSQLogPersonalQueryTerms WHERE QueryTerm like @q4 + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)
        IF (SELECT COUNT(*) FROM  @TermHashesToInsert) < @TermFrequencyCutOff
            INSERT INTO #TermHashes SELECT TermHash FROM @TermHashesToInsert
    END
    DECLARE @TermHashesAndOwners TABLE (OwnerId INT NOT NULL, TermHash int NOT NULL);
    DECLARE @Acronyms table (AcronymHash int null,Definition nvarchar(1000) null, Acronym nvarchar(50) null, OwnerId int null)
    INSERT INTO @Acronyms (AcronymHash, Definition, Acronym, o.OwnerId)
    SELECT DISTINCT AcronymHash, Definition, Acronym, o.OwnerId 
    FROM MSSAcronyms 
    CROSS JOIN @Owners o
    WHERE DefinitionHash = @qHash AND Definition = @q AND tenantId = @tenantId        
    DECLARE @TopQueries table 
    (
        QueryString NVARCHAR(1024),
        QueryId INT,
        tcnt INT,
        termToReplace NVARCHAR(256),
        acronymToMatch NVARCHAR(256),
        QueryCount INT,
        zero INT,
        xcnt INT,
        PersonalQuery BIT
    );
    IF(@ReturnResultsOnly = 0)
    BEGIN
        IF(LEN(@LastTerm) > 0) 
        BEGIN
            IF (SELECT COUNT(*) FROM (SELECT DISTINCT TOP (@TermFrequencyCutOff) QueryTermHash FROM MSSQLogQueryTerms where QueryTerm like @LastTerm + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)
                        UNION ALL SELECT DISTINCT TOP (@TermFrequencyCutOff) QueryTermHash FROM MSSQLogPersonalQueryTerms WHERE QueryTerm like @LastTerm + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)) as terms)
                < @TermFrequencyCutOff                        
                INSERT INTO #TermHashes SELECT DISTINCT QueryTermHash FROM MSSQLogQueryTerms where QueryTerm like @LastTerm + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)
                        UNION ALL SELECT DISTINCT QueryTermHash FROM MSSQLogPersonalQueryTerms WHERE QueryTerm like @LastTerm + '%' AND OwnerId IN (SELECT OwnerId FROM @Owners)
            INSERT INTO @TermHashesAndOwners(TermHash, OwnerId)
            SELECT t.TermHash, o.OwnerId
            FROM #TermHashes t CROSS JOIN @Owners o
            INSERT INTO @TopQueries
            SELECT TOP (@nMaxSuggestions) QueryString, QueryId, tcnt, termToReplace,acronymToMatch,QueryCount,0, tcnt AS xcnt, PersonalQuery FROM
                (SELECT MAX(QueryString) AS QueryString, QueryId, MAX(tcnt) AS tcnt, MAX(termToReplace) AS termToReplace,MAX(acronymToMatch) AS acronymToMatch,MAX(QueryCount)AS QueryCount, MAX(PersonalQuery) AS PersonalQuery 
                    FROM (
                        SELECT QueryString, lcounts.QueryId, lcounts.OwnerId, tcnt, termToReplace,acronymToMatch,
                                CASE WHEN AlwaysSuggest = 1 THEN 100000000 ELSE QueryCount END AS QueryCount,
                                0 AS zero,tcnt AS xcnt, 0 As PersonalQuery
                                    FROM (
                                          SELECT s1.QueryId, s1.OwnerId, tcnt,'' AS termToReplace,'' AS acronymToMatch FROM (
                                                SELECT t.QueryId, t.OwnerId, COUNT(DISTINCT t.QueryTermHash) AS tcnt
                                                FROM @TermHashesAndOwners tt
                                                      JOIN MSSQLogQueryTerms AS t ON t.QueryTermHash = tt.TermHash AND t.OwnerId = tt.OwnerId
                                                GROUP BY t.QueryId, t.OwnerId
                                          ) AS s1
                                    ) ss 
                                    INNER JOIN MSSQLogSearchCounts AS lcounts
                                          ON lcounts.QueryId=ss.QueryId AND lcounts.OwnerId = ss.OwnerId
                                    UNION 
                                    SELECT QueryString, pq.QueryId, pq.OwnerId, tcnt,termToReplace,acronymToMatch,10000 AS QueryCount,0 AS zero,tcnt AS xcnt, 1 AS PersonalQuery 
                                    FROM (
                                          SELECT ps1.QueryId, ps1.OwnerId, tcnt,'' AS termToReplace,'' AS acronymToMatch FROM (
                                                SELECT pt.QueryId, pt.OwnerId, COUNT(DISTINCT pt.QueryTermHash) AS tcnt
                                                FROM @TermHashesAndOwners tt1
                                                      JOIN MSSQLogPersonalQueryTerms AS pt ON pt.QueryTermHash = tt1.TermHash 
                                                            AND pt.OwnerId = tt1.OwnerId
                                                            AND pt.UserName = @UserName
                                                            AND @EnablePersonalSuggestions = 1
                                                GROUP BY pt.QueryId, pt.OwnerId HAVING COUNT(DISTINCT pt.QueryTermHash) >= @nTerms
                                          ) AS ps1
                                    ) pss 
                                    INNER JOIN MSSQLogPersonalQueries AS pq
                                          ON pq.QueryId = pss.QueryId AND pq.UserName = @UserName AND pq.OwnerId = pss.OwnerId AND pq.SearchTime > @ClearSearchClicksDate
                                    ) AS SuggestedQueries
                        GROUP BY QueryId) AS SuggestionCandidates
                  ORDER BY xcnt DESC,QueryCount DESC, QueryString ASC;
            END
            ELSE
            BEGIN
            INSERT INTO @TermHashesAndOwners(TermHash, OwnerId)
            SELECT t.TermHash, o.OwnerId
            FROM #TermHashes t CROSS JOIN @Owners o
            INSERT INTO @TopQueries
            SELECT TOP (@nMaxSuggestions) QueryString,QueryId, tcnt, termToReplace, acronymToMatch,QueryCount,0 AS zero, xcnt, PersonalQuery FROM (
                  SELECT MAX(QueryString) AS QueryString,QueryId, MAX(tcnt) AS tcnt, MAX(termToReplace) AS termToReplace,
                              MAX(acronymToMatch) AS acronymToMatch, MAX(QueryCount) AS QueryCount,0 AS zero, MAX(tcnt) AS xcnt, MAX(PersonalQuery) AS PersonalQuery FROM 
                  (
                        SELECT QueryString,lcounts.QueryId,tcnt, termToReplace, acronymToMatch, CASE WHEN AlwaysSuggest = 1 THEN 100000000 ELSE QueryCount END AS QueryCount, 0 AS zero, tcnt AS xcnt, 0 AS PersonalQuery FROM 
                        (
                              SELECT s1.QueryId,s1.OwnerId,tcnt,'' AS termToReplace,'' AS acronymToMatch FROM 
                              (
                                    SELECT t.QueryId, t.OwnerId, COUNT(DISTINCT t.QueryTermHash) AS tcnt
                                    FROM @TermHashesAndOwners tt
                                          JOIN MSSQLogQueryTerms AS t ON t.QueryTermHash = tt.TermHash AND t.OwnerId = tt.OwnerId
                                    GROUP BY t.QueryId, t.OwnerId
                              ) AS s1
                              UNION
                              SELECT QueryId, qqs.OwnerId, @nTerms AS tcnt, Definition AS termToReplace, s1.Acronym AS acronymToMatch 
                              FROM @Acronyms s1
                              JOIN MSSQLogSearchCounts qqs ON qqs.QueryStringHash=BINARY_CHECKSUM(LOWER(s1.Acronym)) AND qqs.OwnerId = s1.OwnerId
                              UNION
                              SELECT qid AS QueryId, OwnerId, @nTerms AS tcnt,termToReplace,'' AS acronymToMatch FROM 
                              (
                                    SELECT qt.QueryId AS qid, qt.OwnerId, aid,x.termCount,termToReplace FROM 
                                    (
                                          -- Replacing the acronym
                                          SELECT a0.AcronymId AS aid, a0.Acronym AS termToReplace, a1.Term AS termToKeep, a1.TermHash AS termToKeepHash, a0.TermCount AS termCount, th.OwnerId as TermHasOwnerId
                                          FROM @TermHashesAndOwners th
                                          INNER LOOP JOIN MSSAcronyms a0 ON AcronymHash = TermHash AND a0.tenantId = @tenantId
                                          JOIN MSSAcronymTerms a1 ON a1.AcronymId = a0.AcronymId AND a1.tenantId = @tenantId
                                          UNION
                                          -- The other terms in the user's query
                                          SELECT a0.AcronymId AS aid, a0.Acronym AS termToReplace, t1.QueryTerm AS termToKeep, t1.QueryTermHash AS termToKeepHash, a0.TermCount AS termCount, th.OwnerId as TermHasOwnerId
                                          FROM @TermHashesAndOwners th
                                          INNER JOIN MSSAcronyms a0 ON a0.AcronymHash = TermHash AND tenantId = @tenantId
                                          INNER JOIN MSSQLogQueryTerms t1 ON th.TermHash = t1.QueryTermHash AND t1.OwnerId = th.OwnerId
                                          WHERE t1.QueryTermHash!=a0.AcronymHash --AND t1.queryTerm!=a0.acronym
                                    ) x 
                                    JOIN MSSQLogQueryTerms qt
                                    ON x.termToKeepHash=qt.QueryTermHash and x.TermHasOwnerId = qt.OwnerId
                                    GROUP BY QueryId,OwnerId, aid,termCount,termToReplace
                                    HAVING COUNT(DISTINCT termToKeepHash)=@nTerms+termCount-1
                              ) xx
                        ) ss 
                        INNER LOOP JOIN MSSQLogSearchCounts AS lcounts
                              ON lcounts.QueryId=ss.QueryId AND lcounts.OwnerId = ss.OwnerId
                  UNION
                        SELECT QueryString, pq.QueryId, tcnt,termToReplace,acronymToMatch,10000 AS QueryCount,0 AS zero,tcnt AS xcnt, 1 AS PersonalQuery 
                        FROM (
                              SELECT ps1.QueryId, ps1.OwnerId, tcnt,'' AS termToReplace,'' AS acronymToMatch FROM (
                                    SELECT pt.QueryId, pt.OwnerId, COUNT(DISTINCT pt.QueryTermHash) AS tcnt
                                    FROM @TermHashesAndOwners tt1
                                          JOIN MSSQLogPersonalQueryTerms AS pt ON pt.QueryTermHash = tt1.TermHash 
                                                AND pt.OwnerId = tt1.OwnerId
                                                AND pt.UserName = @UserName
                                                AND @EnablePersonalSuggestions = 1
                                    GROUP BY pt.QueryId, pt.OwnerId HAVING COUNT(DISTINCT pt.QueryTermHash) >= @nTerms
                              ) AS ps1
                        ) pss 
                        INNER LOOP JOIN MSSQLogPersonalQueries AS pq
                              ON pq.QueryId = pss.QueryId AND pq.UserName = @UserName AND pq.OwnerId = pss.OwnerId AND pq.SearchTime > @ClearSearchClicksDate
                  ) AS SuggestedQueries
                  GROUP BY QueryId
            ) AS UniqueSuggestedQueries
            ORDER BY xcnt DESC,QueryCount DESC, QueryString ASC;
            END
      END
    SELECT * FROM @TopQueries
    SELECT TOP (@nMaxResultSuggestions) QueryId, url, MAX(Title) AS Title, SUM(ClickCount) AS ClickCount, MAX(SearchTime) AS SearchTime, CAST(MAX(CASE WHEN IsBestBet = 1 then 1 ELSE 0 END) AS BIT) AS IsBestBet FROM MSSQLogPersonalResults 
        JOIN MSSQLogUrl ON MSSQLogUrl.urlId = MSSQLogPersonalResults.ClickedUrlId
    WHERE
        OwnerId IN (SELECT OwnerId FROM @Owners)
        AND UserName = @UserName AND
        (QueryId IN (SELECT QueryId from @TopQueries) OR @ReturnResultsOnly = 1)
        AND MSSQLogPersonalResults.SearchTime > @ClearSearchClicksDate
        AND @EnablePersonalSuggestions = 1
    GROUP BY QueryId, url
    ORDER BY ClickCount Desc, SearchTime Desc
      SELECT queryString AS QueryString, url, title as Title, COUNT(*) AS ClickCount, MAX(clickTime) AS SearchTime FROM
            MSSQLogQuerySuggestion
            WHERE tenantId = @tenantId AND siteGuid = @siteId AND webGuid = @webId AND sourceId = @sourceId
                  AND userName = @UserName
                  AND (queryString IN (SELECT QueryString FROM @TopQueries UNION SELECT LOWER(@q) AS QueryString) OR
                 queryString like @q + '%')
            AND @EnablePersonalSuggestions = 1
            AND clickTime > @ClearSearchClicksDate
      GROUP BY queryString, url, title
    HAVING COUNT(*) > @QueryFrequencyThreshold
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryStats' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryStats
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryStringsTableType') DROP TYPE dbo.MSSQueryStringsTableType
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryStringsTableType') CREATE TYPE dbo.MSSQueryStringsTableType AS TABLE
(
    [Idx] [int] NOT NULL PRIMARY KEY,
    [QueryString] [nvarchar] (1024),
    [QueryStringHash] int
)
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryStats (
    @tenantId uniqueidentifier,
    @siteId uniqueidentifier,
    @webId uniqueidentifier,
    @sourceId uniqueidentifier,
    @queries dbo.MSSQueryStringsTableType READONLY
)
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;
    --select query volume for a source 
    SELECT SUM(QueryVolume) AS QueryVolume, SourceId
    FROM MSSQLogOwner 
    WHERE TenantId = @tenantId 
    GROUP BY SourceId
    DECLARE @ownerIds TABLE (OwnerId int, [QueryString] [nvarchar] (1024), [QueryStringHash] int)
    INSERT INTO @ownerIds    
    SELECT OwnerId, qq.QueryString, qq.QueryStringHash 
    FROM MSSQLogOwner CROSS JOIN @queries qq
    WHERE MSSQLogOwner.TenantId = @tenantId
    DECLARE @QueryIds TABLE (Idx int NOT NULL, QueryId int, OwnerId int, TenantId uniqueidentifier, SiteId uniqueidentifier, WebId uniqueidentifier, SourceId uniqueidentifier)
    INSERT @QueryIds
    SELECT Idx, (SELECT TOP 1 QueryId 
                FROM MSSQLogSearchCounts INNER JOIN @ownerIds o
                ON MSSQLogSearchCounts.OwnerId = o.OwnerId 
                AND MSSQLogSearchCounts.QueryStringHash = qq.QueryStringHash AND 
                MSSQLogSearchCounts.QueryString = qq.QueryString) AS QueryId,
                MSSQLogOwner.OwnerId, MSSQLogOwner.TenantId, MSSQLogOwner.SiteId, MSSQLogOwner.WebId, MSSQLogOwner.SourceId
    FROM @queries qq CROSS JOIN MSSQLogOwner
    -- select the query stats
    SELECT DISTINCT ids.Idx, cnts.ClickCount, cnts.QueryCount, ids.SiteId, ids.WebId, ids.SourceId 
    FROM @QueryIds ids
    JOIN MSSQLogSearchCounts cnts ON ids.QueryId = cnts.QueryId
    AND ids.OwnerId = cnts.OwnerId 
    --select the property stats
    SELECT DISTINCT ids.Idx, ClickCount AS SmoothedClickCount, InternalID AS ResultItemTypeId 
    FROM @QueryIds ids
    JOIN MSSQLogClickPropertyStats ON ids.QueryId = MSSQLogClickPropertyStats.QueryId
    AND ids.OwnerId = MSSQLogClickPropertyStats.OwnerId 
    JOIN MSSResultItemTypes ON MSSResultItemTypes.ID = MSSQLogClickPropertyStats.Value
    WHERE 
        ids.TenantId = @tenantId
        AND ids.SiteId = @siteId
        AND ids.WebId = @webId
        AND ids.SourceId = @sourceId
        AND ids.Idx = 0
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetQuerySuggestionsSettings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetQuerySuggestionsSettings
GO
CREATE PROCEDURE dbo.proc_MSS_SetQuerySuggestionsSettings
    @TenantId uniqueidentifier,
    @SiteId uniqueidentifier,
    @WebId uniqueidentifier,
    @Enabled BIT
AS
BEGIN
    IF EXISTS(SELECT 1 FROM MSSQuerySuggestionSettings  
                WHERE TenantId = @TenantId 
                AND SiteId = @SiteId
                AND WebId = @WebId
            )
        UPDATE MSSQuerySuggestionSettings SET Enabled = @Enabled
            WHERE TenantId = @TenantId 
                AND SiteId = @SiteId
                AND WebId = @WebId
    ELSE
        INSERT INTO MSSQuerySuggestionSettings (TenantId, SiteId, WebId, Enabled) 
            VALUES(@TenantId, @SiteId, @WebId, @Enabled)
    IF EXISTS(SELECT 1 FROM MSSQLogOwner
                WHERE TenantId = @TenantId 
                AND SiteId = @SiteId
                AND WebId = @WebId
            )
        UPDATE MSSQLogOwner SET LastReference = GETDATE()
                WHERE TenantId = @TenantId 
                AND SiteId = @SiteId
                AND WebId = @WebId
    ELSE
        INSERT INTO MSSQLogOwner (TenantId, SiteId, WebId, SourceId, QueryVolume, LastReference)
            VALUES (@TenantId, @SiteId, @WebId, CAST('00000000-0000-0000-0000-000000000000' AS UNIQUEIDENTIFIER), 0, GETDATE())
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQuerySuggestionsSettings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQuerySuggestionsSettings
GO
CREATE PROCEDURE dbo.proc_MSS_GetQuerySuggestionsSettings
    @TenantId uniqueidentifier,
    @SiteId uniqueidentifier,
    @WebId uniqueidentifier,
    @Enabled BIT OUTPUT
AS
BEGIN
    SELECT @Enabled = Enabled FROM MSSQuerySuggestionSettings 
        WHERE TenantId = @TenantId 
            AND SiteId = @SiteId
            AND WebId = @WebId
    IF @Enabled IS NULL
        SET @Enabled = 1
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetIdNameMapping_MSSQLogClientType' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetIdNameMapping_MSSQLogClientType
GO
CREATE PROCEDURE dbo.proc_MSS_GetIdNameMapping_MSSQLogClientType
AS
    SELECT
        id,
        name
    FROM
        dbo.MSSQLogClientType
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddIdNameMapping_MSSQLogClientType' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddIdNameMapping_MSSQLogClientType
GO
CREATE PROCEDURE dbo.proc_MSS_AddIdNameMapping_MSSQLogClientType (
     @name nvarchar (max),
     @id int = -1
     )
AS
    IF @id <> -1
    BEGIN
        SELECT TOP 1 * FROM dbo.MSSQLogClientType WITH (TABLOCK, HOLDLOCK) WHERE id = @id AND name = @name
        IF (@@ROWCOUNT > 0)
        BEGIN
            RETURN @id
        END
        SELECT TOP 1 * FROM dbo.MSSQLogClientType WHERE id = @id
        IF (@@ROWCOUNT > 0)
        BEGIN
            RAISERROR
                ('Id %d is already in use in table MSSQLogClientType',
                16, -- Severity.
                1, -- State.
                @id)
        END
        INSERT INTO 
                dbo.MSSQLogClientType
                (name, id)
            VALUES
                (@name, @id)
        RETURN @id
    END
    ELSE
    BEGIN
        DECLARE @assignedId int = -1
        SELECT TOP 1 
            @assignedId=id 
        FROM 
            dbo.MSSQLogClientType WITH (TABLOCK, HOLDLOCK) 
        WHERE 
            name = @name
        IF (@@ROWCOUNT > 0)
        BEGIN
            RETURN @assignedId
        END
        SET @assignedId = 0
        SELECT 
            @assignedId = MAX(id) + 1 
        FROM 
            dbo.MSSQLogClientType
        INSERT INTO 
            dbo.MSSQLogClientType
            (id, name)
        VALUES
            (@assignedId, @name)
        RETURN @assignedId
    END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_AllocatePageImpressionIds' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_AllocatePageImpressionIds
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_AllocatePageImpressionIds
 @numIds int
AS
    DECLARE @nextStartId bigint
    IF (@numIds IS NULL) 
        RETURN
    BEGIN TRANSACTION
    SELECT 
        @nextStartId = nextId 
    FROM 
        dbo.MSSQLogNextPageImpressionId 
    WITH (TABLOCKX,HOLDLOCK)
    IF (@nextStartId IS NULL)
    BEGIN
        INSERT INTO 
            dbo.MSSQLogNextPageImpressionId (nextId)
        VALUES 
            (@numIds)
        SET @nextStartId = 0
    END
    ELSE
    BEGIN
        UPDATE 
            dbo.MSSQLogNextPageImpressionId 
        SET 
            nextId = (@nextStartId + @numIds)
    END
    COMMIT TRANSACTION
    SELECT @nextStartId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_AllocateDocIds' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_AllocateDocIds
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_AllocateDocIds
 @numIds int
AS
    DECLARE @nextStartId int
    IF (@numIds IS NULL) 
        RETURN
    BEGIN TRANSACTION
    SELECT 
        @nextStartId = nextDocId 
    FROM 
        dbo.MSSQLogNextPageImpressionId 
    WITH (TABLOCKX,HOLDLOCK)
    IF (@nextStartId IS NULL)
    BEGIN
        INSERT INTO 
            dbo.MSSQLogNextPageImpressionId (nextDocId)
        VALUES 
            (@numIds)
        SET @nextStartId = 0
    END
    ELSE
    BEGIN
        UPDATE 
            dbo.MSSQLogNextPageImpressionId 
        SET 
            nextDocId = (@nextStartId + @numIds)
    END
    COMMIT TRANSACTION
    SELECT @nextStartId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_GetNextDocId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_GetNextDocId
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_GetNextDocId
AS
    DECLARE @nextDocId int
    BEGIN TRANSACTION
    SELECT 
        @nextDocId = nextDocId
    FROM 
        dbo.MSSQLogNextPageImpressionId 
    WITH (TABLOCKX,HOLDLOCK)
    IF (@nextDocId IS NULL)
    BEGIN
        INSERT INTO 
            dbo.MSSQLogNextPageImpressionId (nextDocId)
        VALUES 
            (0)
        SET @nextDocId = 0
    END
    COMMIT TRANSACTION
    SELECT @nextDocId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_QLog_SetNextDocId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_QLog_SetNextDocId
GO
CREATE PROCEDURE dbo.proc_MSS_QLog_SetNextDocId
 @nextDocId int
AS
    BEGIN TRANSACTION
    IF NOT EXISTS(
        SELECT TOP 1 
            *
        FROM 
            dbo.MSSQLogNextPageImpressionId 
        WITH (TABLOCKX,HOLDLOCK))
    BEGIN
        INSERT INTO 
            dbo.MSSQLogNextPageImpressionId (nextDocId)
        VALUES 
            (@nextDocId)
    END
    BEGIN
        UPDATE 
            dbo.MSSQLogNextPageImpressionId 
        SET 
            nextDocId = @nextDocId
    END
	SELECT @nextDocId
    COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'function_MSS_CompareLevels') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.function_MSS_CompareLevels
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'function_MSS_ValidateOwner') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.function_MSS_ValidateOwner
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddResultItemType' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddResultItemType
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetResultItemTypes' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetResultItemTypes
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateResultItemType' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateResultItemType
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteResultItemType' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteResultItemType
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_IsAnyModifiedResultItemTypeTenantSsaLevel' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_IsAnyModifiedResultItemTypeTenantSsaLevel
GO
CREATE FUNCTION dbo.function_MSS_CompareLevels
(	@dbId uniqueidentifier,
	@externalId uniqueidentifier
) RETURNS int
AS
BEGIN
	IF (@dbId <> @externalId) OR (@dbId is null and @externalId is not null)
			OR (@dbId is not null and @externalId is null)
	BEGIN
		RETURN 0
	END
	RETURN 1
END
GO
CREATE FUNCTION dbo.function_MSS_ValidateOwner
(
	@dbOwnerId uniqueidentifier, 
	@inputSiteId uniqueidentifier,
	@inputSiteCollectionId uniqueidentifier,
	@inputTenantId uniqueidentifier,
	@inputFarmId uniqueidentifier
) RETURNS VARCHAR(30)
AS
BEGIN
	DECLARE @DatabaseSiteId uniqueidentifier
	SELECT @DatabaseSiteId = SiteId FROM [dbo].[MSSOwners] WHERE Id = @dbOwnerId
	DECLARE @DatabaseSiteCollectionId uniqueidentifier
	SELECT @DatabaseSiteCollectionId = SiteCollectionId FROM [dbo].[MSSOwners] WHERE Id = @dbOwnerId
	DECLARE @DatabaseTenantId uniqueidentifier
	SELECT @DatabaseTenantId = TenantId FROM [dbo].[MSSOwners] WHERE Id = @dbOwnerId
	DECLARE @DatabaseFarmId uniqueidentifier
	SELECT @DatabaseFarmId = FarmId FROM [dbo].[MSSOwners] WHERE Id = @dbOwnerId
	DECLARE @equal int
	SET @equal = 0
	SELECT @equal = dbo.function_MSS_CompareLevels(@DatabaseFarmId, @inputFarmId)
	IF @equal = 1
	BEGIN
		SELECT @equal = dbo.function_MSS_CompareLevels(@DatabaseTenantId, @inputTenantId)
		IF @equal = 1
		BEGIN
			SELECT @equal = dbo.function_MSS_CompareLevels(@DatabaseSiteCollectionId, @inputSiteCollectionId)
			IF @equal = 1
			BEGIN
				SELECT @equal = dbo.function_MSS_CompareLevels(@DatabaseSiteId, @inputSiteId)
			END
		END
	END
	IF @equal = 1
		RETURN ''
	RETURN 'Search.InvalidOwner'
END
GO
CREATE PROCEDURE dbo.proc_MSS_AddResultItemType
(@InternalID uniqueidentifier,
 @Name nvarchar(255), 
 @Rules xml,
 @RulePriority int,
 @DisplayProperties nvarchar(max),
 @SourceID uniqueidentifier,
 @BuiltIn bit,
 @DisplayTemplateUrl nvarchar(max),
 @ID int output,
 @OptimizeForFrequentUse bit,
 @SiteId uniqueidentifier, @SiteCollectionId uniqueidentifier, @TenantId uniqueidentifier, @FarmId uniqueidentifier)
AS
BEGIN
	SET NOCOUNT ON;
    DECLARE @OwnerId uniqueidentifier 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 1, @OwnerId OUTPUT
	DECLARE @LastError int
	SELECT @LastError = @@ERROR
    IF @LastError <> 0
        RETURN @LastError
	BEGIN TRAN
	IF @RulePriority is null
		SELECT @RulePriority = isnull((SELECT max([RulePriority]) 
										FROM [MSSResultItemTypes]
										WHERE [OwnerID] = @OwnerId),0) + 1 
	ELSE
	BEGIN
		IF EXISTS (
					SELECT * 
						FROM [MSSResultItemTypes] 
						WHERE 
							[OwnerID] = @OwnerId
							AND [RulePriority] = @RulePriority
					)
			UPDATE [MSSResultItemTypes] SET [RulePriority] = [RulePriority] + 1 
				WHERE 
					[OwnerID] = @OwnerId
					AND [RulePriority] >= @RulePriority
	END
		INSERT INTO [dbo].[MSSResultItemTypes] (
				[InternalID], 
				[Name], 
				[OwnerID],
				[Rules], 
				[RulePriority], 
				[DisplayProperties], 
                [DisplayTemplateUrl],
				[BuiltIn], 
				[SourceID], 
				[LastModifiedDate],
                [OptimizeForFrequentUse]
			)
			VALUES (
				@InternalID, 
				@Name, 
				@OwnerId,
				@Rules, 
				@RulePriority, 
				@DisplayProperties,
                @DisplayTemplateUrl,
				@BuiltIn, 
				@SourceID, 
				getutcdate(),
                @OptimizeForFrequentUse
			)
	SET @ID = @@IDENTITY
	SELECT @LastError = @@ERROR
	IF (@LastError <> 0) Or (@@Rowcount != 1)
	BEGIN 
		ROLLBACK TRAN
		RETURN @LastError
	END
    exec proc_MSS_MarkOwnerAsConfigured @OwnerId
    COMMIT TRAN
    RETURN 0
END
GO
CREATE PROCEDURE dbo.proc_MSS_GetResultItemTypes
(@ID int,
 @InternalID uniqueidentifier,
 @IncludeHigherLevel bit,
 @SiteId uniqueidentifier, @SiteCollectionId uniqueidentifier, @TenantId uniqueidentifier, @FarmId uniqueidentifier)
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @OrderedResultTypes Table(OrderIndex int identity(1,1), ID int)
	IF @ID is not null
	BEGIN
		INSERT INTO @OrderedResultTypes ([ID]) VALUES (@ID)
	END
	ELSE IF @InternalID is not null
	BEGIN
		INSERT INTO @OrderedResultTypes
			SELECT [ID]
				FROM [dbo].[MSSResultItemTypes]
				WHERE
					[InternalID] = @InternalID
	END
	ELSE
	BEGIN		
		SET @IncludeHigherLevel = ISNULL(@IncludeHigherLevel, 1)
		DECLARE @OwnerId uniqueidentifier
		EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteCollectionId, @SiteId, 0, @OwnerId OUTPUT
		IF @IncludeHigherLevel = 1 AND 1 = (SELECT top 1 DisableInheritance FROM MSSOwners WHERE Id=@OwnerId)
        BEGIN
            SELECT @IncludeHigherLevel = 0
		END
		IF @IncludeHigherLevel = 0
		BEGIN
			INSERT INTO @OrderedResultTypes			
				SELECT [ID]
					FROM [dbo].[MSSResultItemTypes]
					WHERE
						[OwnerID] = @OwnerId
					ORDER BY [RulePriority] ASC
		END
		ELSE 
		BEGIN
			DECLARE @WebOwnerID uniqueidentifier
			SELECT @WebOwnerID = Id
				FROM [dbo].[MSSOwners]
				WHERE 
					(SiteId = @SiteId and SiteId is not null)
					AND (SiteCollectionId = @SiteCollectionId)
					AND (TenantId = @TenantId or (TenantId is null and @TenantId is null))
					AND (FarmId = @FarmId and FarmId is not null)
			INSERT INTO @OrderedResultTypes 
				SELECT ID FROM [MSSResultItemTypes]
				WHERE
					[OwnerID] = @WebOwnerID
				ORDER BY [RulePriority] ASC
			DECLARE @SiteOwnerID uniqueidentifier
			SELECT @SiteOwnerID = Id
				FROM [dbo].[MSSOwners]
				WHERE
					(SiteCollectionId = @SiteCollectionId and SiteCollectionId is not null)
					AND SiteId is null
					AND (TenantId = @TenantId or (TenantId is null and @TenantId is null))
					AND (FarmId = @FarmId and FarmId is not null)
			INSERT INTO @OrderedResultTypes 
				SELECT ID FROM [MSSResultItemTypes]
				WHERE
					[OwnerID] = @SiteOwnerID
				ORDER BY [RulePriority] ASC
			DECLARE @TenantOwnerID uniqueidentifier
			SELECT @TenantOwnerID = Id
				FROM [dbo].[MSSOwners]
				WHERE
					(TenantId = @TenantId and TenantId is not null)
					AND SiteCollectionId is null
					AND SiteId is null
					AND (FarmId = @FarmId and FarmId is not null)
			INSERT INTO @OrderedResultTypes 
				SELECT ID FROM [MSSResultItemTypes]
				WHERE
					[OwnerID] = @TenantOwnerID
				ORDER BY [RulePriority] ASC
			DECLARE @ServiceOwner uniqueidentifier
			SELECT @OwnerId = Id 
				FROM [dbo].[MSSOwners]
				WHERE
					TenantId is null
					AND SiteCollectionId is null
					AND SiteId is null
					AND FarmId is null					
			INSERT INTO @OrderedResultTypes 
				SELECT ID FROM [MSSResultItemTypes]
				WHERE
					OwnerID = @OwnerId
				ORDER BY [RulePriority] ASC
		END
	END
	SELECT 
		RT.[ID], 
		RT.[InternalID], 
		RT.[Name], 
		RT.[Rules], 
		RT.[RulePriority], 
		RT.[DisplayProperties], 
        RT.[DisplayTemplateUrl],
		RT.[BuiltIn], 
		RT.[SourceID], 
		RT.[LastModifiedDate], 
	    RT.[OptimizeForFrequentUse],
		O.SiteId , O.SiteCollectionId , O.TenantId , O.FarmId , O.DisableInheritance
				FROM [dbo].[MSSResultItemTypes] RT
					JOIN @OrderedResultTypes ORT on ORT.[ID] = RT.[ID]
					JOIN [MSSOwners] O on O.Id = RT.[OwnerID]
				ORDER BY ORT.OrderIndex ASC
	RETURN @@ERROR
END
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateResultItemType
(
 @ID int,
 @InternalID uniqueidentifier,
 @Name nvarchar(255), 
 @Rules xml,
 @RulePriority int,
 @DisplayProperties nvarchar(max),
 @DisplayTemplateUrl nvarchar(max),
 @SourceID uniqueidentifier,
 @OptimizeForFrequentUse bit,
 @SiteId uniqueidentifier, @SiteCollectionId uniqueidentifier, @TenantId uniqueidentifier, @FarmId uniqueidentifier
 )
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @OwnerId uniqueidentifier
	SELECT @OwnerId = [OwnerID] FROM [MSSResultItemTypes] WHERE [ID] = @ID
	DECLARE @ErrorCode VARCHAR(30)
	SELECT @ErrorCode = [dbo].function_MSS_ValidateOwner(@OwnerId, @SiteId, @SiteCollectionId, @TenantId, @FarmId)
	IF @ErrorCode != ''
     BEGIN
        RAISERROR (@ErrorCode, 16 , 0)
        RETURN
     END
	DECLARE @LastError int
	SELECT @LastError = @@ERROR
    IF @LastError <> 0
        RETURN @LastError
	BEGIN TRAN
	IF @RulePriority is null
		SELECT @RulePriority = isnull((SELECT max([RulePriority]) 
										FROM [MSSResultItemTypes]
										WHERE [OwnerID] = @OwnerId),0) + 1 
	ELSE
	BEGIN
		IF EXISTS (
					SELECT * 
						FROM [MSSResultItemTypes] 
						WHERE 
							[OwnerID] = @OwnerId
							AND [RulePriority] = @RulePriority
					)
			UPDATE [MSSResultItemTypes] SET [RulePriority] = [RulePriority] + 1 
				WHERE 
					[OwnerID] = @OwnerId
					AND [RulePriority] >= @RulePriority
	END
		UPDATE [dbo].[MSSResultItemTypes] 
			SET
				[InternalID] = @InternalID,
				[Name] = @Name,
				[Rules] = @Rules,
				[RulePriority] = @RulePriority,
				[DisplayProperties] = @DisplayProperties, 
                [DisplayTemplateUrl] = @DisplayTemplateUrl,
				[SourceID] = @SourceID,
				[LastModifiedDate] = getutcdate(),
                [OptimizeForFrequentUse] = @OptimizeForFrequentUse
			WHERE
				[ID] = @ID
	SELECT @LastError = @@ERROR
	IF (@LastError <> 0) Or (@@Rowcount != 1)
	BEGIN 
		ROLLBACK TRAN
		RETURN @LastError
	END
	 COMMIT TRAN
	 RETURN 0
END
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteResultItemType
(	
	@ID int,
	@SiteId uniqueidentifier, @SiteCollectionId uniqueidentifier, @TenantId uniqueidentifier, @FarmId uniqueidentifier
)
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @OwnerId uniqueidentifier
	SELECT @OwnerId = [OwnerID] FROM [MSSResultItemTypes] WHERE [ID] = @ID
	DECLARE @ErrorCode VARCHAR(30)
	SELECT @ErrorCode = [dbo].function_MSS_ValidateOwner(@OwnerId, @SiteId, @SiteCollectionId, @TenantId, @FarmId)
	IF @ErrorCode != ''
     BEGIN
        RAISERROR (@ErrorCode, 16 , 0)
        RETURN
     END
	DECLARE @LastError int
	BEGIN TRAN
		DECLARE @InternalID uniqueidentifier
		SELECT @InternalID = InternalID FROM MSSResultItemTypes WHERE ID = @ID
		IF @InternalID is not null
		BEGIN
			INSERT INTO MSSDeletedResultItemTypes (Id, OwnerId, DeleteTime) values (@InternalID, @OwnerId, GETUTCDATE())
		END
        DELETE [dbo].[MSSImportMap] WHERE [ImportedId] = @InternalID
        DELETE [dbo].[MSSResultItemTypes] 
			WHERE [ID] = @ID
		SELECT @LastError = @@ERROR
		IF (@LastError <> 0) OR (@@RowCount != 1)
		BEGIN 
			ROLLBACK TRAN
			RETURN @LastError
		END
        exec proc_MSS_CheckIfOwnerIsConfigured @OwnerId
	 COMMIT TRAN
	 RETURN 0
END
GO
CREATE PROCEDURE dbo.proc_MSS_IsAnyModifiedResultItemTypeTenantSsaLevel
	@Since AS DATETIME,
	@HasAnyModified BIT OUTPUT,
    @NextModification DATETIME OUTPUT
AS
BEGIN
    SET @NextModification = GETUTCDATE()
    IF EXISTS(SELECT 1 FROM MSSResultItemTypes 
				WHERE LastModifiedDate > @Since
					AND OwnerID IN (SELECT Id FROM MSSOwners WHERE SiteCollectionId IS NULL AND SiteId IS NULL)
			  ) OR
	   EXISTS(SELECT 1 FROM MSSDeletedResultItemTypes WHERE DeleteTime > @Since
					AND OwnerId IN (SELECT Id FROM MSSOwners WHERE SiteCollectionId IS NULL AND SiteId IS NULL)
			 )
		SET @HasAnyModified = 1
	ELSE
		SET @HasAnyModified = 0
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'trigger_MSSContentPushCertificatesVersion') AND OBJECTPROPERTY(id, N'IsTrigger') = 1) DROP TRIGGER dbo.trigger_MSSContentPushCertificatesVersion
GO
CREATE TRIGGER dbo.trigger_MSSContentPushCertificatesVersion
ON [MSSContentPushCertificates]
INSTEAD OF INSERT
AS
BEGIN
   DECLARE @NextVersion bigint;
   SELECT @NextVersion = MAX(t.[Version]) + 1
   FROM [dbo].[MSSContentPushCertificates] [t], [inserted] [i]
   WHERE [t].[TenantId] = [i].[TenantId];
   IF @NextVersion IS NULL 
   BEGIN
      SET @NextVersion = 1;
   END
   INSERT INTO [dbo].[MSSContentPushCertificates]
   ([TenantId], [Version], [PKPasswordId], [EncryptionKeyId], [Thumbprint], [EncryptedCertificate])
   SELECT [TenantId], @NextVersion, [PKPasswordId], [EncryptionKeyId], [Thumbprint], [EncryptedCertificate]
   FROM inserted;
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddBestBetLink' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddBestBetLink
GO
CREATE PROCEDURE dbo.proc_MSS_AddBestBetLink
@SpecialTermId INT,
@BestBetId INT,
@Order INT AS
    INSERT INTO MSSBestBetsLink VALUES (@SpecialTermId, @BestBetId, @Order)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddBestBet' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddBestBet
GO
CREATE PROCEDURE dbo.proc_MSS_AddBestBet
@Title NVARCHAR(100),
@Url NVARCHAR(2048),
@Description NVARCHAR(500),
@SpecialTermID INT,
@ConsumerGpId NVARCHAR(50),
@Order INT,
@BestBetId INT OUTPUT  AS
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
    BEGIN TRANSACTION
    Update MSSBBLock set LockID = 1
    DECLARE @RetVal int
    SET @BestBetId = null
    select @BestBetId = a.BestBetID from MSSBestBets a JOIN MSSBBConsumerGpLink b
        ON a.BestBetID = b.BestBetID
        WHERE a.Url = @Url and b.ConsumerGpId = @ConsumerGpId
    IF (@BestBetId IS NULL)
    BEGIN
        SELECT @BestBetId = MAX(BestBetID) from MSSBestBets
        IF (@BestBetId IS NULL)
        BEGIN
            SET @BestBetId = 0
        END
        ELSE
        BEGIN
            SET @BestBetId = @BestBetId + 1
        END
        INSERT INTO MSSBestBets VALUES (@BestBetId,@Title,@Url,@Description)
        SELECT @RetVal = @@ERROR
        IF 0 <> @RetVal  
        BEGIN
            GOTO __CLEANUP__
        END
        EXEC proc_MSS_AddBestBetLink @SpecialTermID, @BestBetId, @Order
        SELECT @RetVal = @@ERROR
        IF 0 <> @RetVal  
        BEGIN
            GOTO __CLEANUP__
        END
        INSERT INTO MSSBBConsumerGpLink VALUES (@BestBetId,@ConsumerGpId)        
        SELECT @RetVal = @@ERROR
        IF 0 <> @RetVal  
        BEGIN
            GOTO __CLEANUP__
        END
    END
    ELSE
    BEGIN
        RAISERROR('SPECIAL TERM ERROR',16,1)
    END
__CLEANUP__:
    IF @RetVal = 0
        COMMIT TRANSACTION
    ELSE
        ROLLBACK TRANSACTION
    SET TRANSACTION ISOLATION LEVEL READ COMMITTED
    RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddSpecialTerm' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddSpecialTerm
GO
CREATE PROCEDURE dbo.proc_MSS_AddSpecialTerm
@Term NVARCHAR(100),
@ConsumerGpId NVARCHAR(50),
@StartDate Datetime,
@SpecialTermId INT OUTPUT  AS
SET @SpecialTermId = null
select @SpecialTermId = a.SpecialTermID from MSSSpecialTerms a JOIN MSSConsumerGpLink b
ON a.SpecialTermID = b.SpecialTermID
WHERE a.Term = @Term and b.ConsumerGpId = @ConsumerGpId
IF (@SpecialTermId IS NULL)
BEGIN
    SELECT @SpecialTermId = MAX(SpecialTermID) from MSSSpecialTerms
    IF (@SpecialTermId IS NULL)
    BEGIN
        SET @SpecialTermId = 0
    END
    ELSE
    BEGIN
        SET @SpecialTermId = @SpecialTermId + 1
    END
    INSERT INTO MSSSpecialTerms VALUES (@SpecialTermId,@Term,null,null,@StartDate,CONVERT(DATETIME, '12/31/9999', 101),CONVERT(DATETIME, '12/31/9999', 101))
    INSERT INTO MSSConsumerGpLink VALUES (@SpecialTermId,@ConsumerGpId)
END
ELSE
BEGIN
    RAISERROR('SPECIAL TERM ERROR',16,1)
END
RETURN @SpecialTermId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddSynonym' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddSynonym
GO
CREATE PROCEDURE dbo.proc_MSS_AddSynonym
@SpecialTermId INT,
@Term NVARCHAR(100) AS
INSERT INTO MSSSynonyms VALUES (@SpecialTermId, @Term)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteBestBetLink' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteBestBetLink
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteBestBetLink
@SpecialTermId INT,
@BestBetID INT
AS
DELETE MSSBestBetsLink where @BestBetID = BestBetID and @SpecialTermId = SpecialTermID
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteSpecialTerm' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteSpecialTerm
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteSpecialTerm
@SpecialTermId INT
AS
DELETE MSSSpecialTerms where SpecialTermID = @SpecialTermId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteSynonym' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteSynonym
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteSynonym
@SpecialTermId INT,
@Term NVARCHAR(100)
AS
DECLARE @TermId INT
SET @TermId = null
select @TermId = a.SpecialTermID from MSSSpecialTerms a 
WHERE a.Term = @Term and a.SpecialTermID = @SpecialTermId
IF (@TermId IS NULL)
BEGIN
    DELETE MSSSynonyms where @SpecialTermId = SpecialTermID and @Term = Term
END
ELSE
BEGIN
    RAISERROR('SPECIAL TERM ERROR',16,1)
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSynonyms' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSynonyms
GO
CREATE PROCEDURE dbo.proc_MSS_GetSynonyms
@SpecialTermId INT
AS
SELECT Term from MSSSynonyms where SpecialTermID = @SpecialTermId and Term not in 
(SELECT Term from MSSSpecialTerms where SpecialTermID = @SpecialTermId)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSynonym' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSynonym
GO
CREATE PROCEDURE dbo.proc_MSS_GetSynonym
@SpecialTermId INT,
@Term NVARCHAR(100)
AS
SELECT Term from MSSSynonyms where SpecialTermID = @SpecialTermId and Term = @Term and Term not in 
(SELECT Term from MSSSpecialTerms where SpecialTermID = @SpecialTermId)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSynonymsCount' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSynonymsCount
GO
CREATE PROCEDURE dbo.proc_MSS_GetSynonymsCount
@SpecialTermId INT,
@Count INT OUTPUT
AS
SELECT @Count = count(*) from MSSSynonyms where SpecialTermID = @SpecialTermId and Term not in 
(SELECT Term from MSSSpecialTerms where SpecialTermID = @SpecialTermId)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBestBets' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBestBets
GO
CREATE PROCEDURE dbo.proc_MSS_GetBestBets
@SpecialTermId INT  AS
SELECT a.BestBetID, Title, Url, Description, b.[Order] FROM MSSBestBets a join MSSBestBetsLink b 
ON a.BestBetID = b.BestBetID
WHERE b.SpecialTermID = @SpecialTermId
order by b.[Order]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBestBetsCount' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBestBetsCount
GO
CREATE PROCEDURE dbo.proc_MSS_GetBestBetsCount
@SpecialTermId INT,
@Count INT  OUTPUT AS
SELECT @Count = count(*) FROM MSSBestBets a join MSSBestBetsLink b 
ON a.BestBetID = b.BestBetID
WHERE b.SpecialTermID = @SpecialTermId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetKeywordInformation' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetKeywordInformation
GO
CREATE PROCEDURE dbo.proc_MSS_GetKeywordInformation
@Term NVARCHAR(100),
@ConsumerGpId NVARCHAR(50),
@Keyword NVARCHAR(100) OUTPUT,
@Definition NVARCHAR(500) OUTPUT AS
DECLARE @SpecialTermId INT 
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE 
SELECT top 1 @SpecialTermId = d.SpecialTermID, @Keyword = b.Term, @Definition = Definition 
FROM MSSSynonyms c, MSSConsumerGpLink d, MSSSpecialTerms b
WHERE d.ConsumerGpId =@ConsumerGpId and c.Term = @Term 
and d.SpecialTermID = c.SpecialTermID and b.SpecialTermID = c.SpecialTermID
and b.EndDate > GetUTCDate() and b.StartDate < GetUTCDate()
SELECT Title, Url, Description, Title as Name, Url as Uri, '' as Keyword, '' as Teaser, '' as TeaserContentType, 1 as position 
FROM MSSBestBets a join MSSBestBetsLink b 
ON a.BestBetID = b.BestBetID
WHERE b.SpecialTermID = @SpecialTermId order by [Order]
SET TRANSACTION ISOLATION LEVEL READ COMMITTED
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetAllBestBets' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetAllBestBets
GO
CREATE PROCEDURE dbo.proc_MSS_GetAllBestBets
@ConsumerGpId NVARCHAR(50),
@Filter int,
@Value NVARCHAR(2048) = null  AS 
declare @strCommand nvarchar(4000)
declare @filterCommand nvarchar (1000)
set @filterCommand = ''
set @strCommand = 'SELECT a.BestBetID, Title, Url, Description FROM MSSBestBets a join MSSBBConsumerGpLink b 
ON a.BestBetID = b.BestBetID
WHERE ConsumerGpId = @ConsumerGpId '
if(@Value is not null)
BEGIN
if (@Filter = 0)
BEGIN
 SET @filterCommand = ' and Title like @value '
END
if (@Filter = 1)
BEGIN
 SET @filterCommand = ' and Url like @value '
END
if (@Filter = 2)
BEGIN
 SET @filterCommand = ' and (Title like @value OR Url like @value) '
END
END
SET @strCommand = @strCommand + @filterCommand + 'order by a.Title'
EXEC sp_executesql @strCommand, N'@consumerGpId NVARCHAR(50), @value NVARCHAR(2048)', @consumerGpId = @ConsumerGpId, @value = @Value
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetAllBestBetsCount' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetAllBestBetsCount
GO
CREATE PROCEDURE dbo.proc_MSS_GetAllBestBetsCount
@ConsumerGpId NVARCHAR(50),
@Filter int,
@Value NVARCHAR(2048) = null,
@Count int OUTPUT  AS 
set @Count = 0
declare @strCommand nvarchar(4000)
declare @filterCommand nvarchar (1000)
set @filterCommand = ''
set @strCommand = 'SELECT @cnt = count(*) FROM MSSBestBets a join MSSBBConsumerGpLink b 
ON a.BestBetID = b.BestBetID
WHERE ConsumerGpId = @ConsumerGpId '
if(@Value is not null)
BEGIN
if (@Filter = 0)
BEGIN
 SET @filterCommand = ' and Title like @value '
END
if (@Filter = 1)
BEGIN
 SET @filterCommand = ' and Url like @value '
END
if (@Filter = 2)
BEGIN
 SET @filterCommand = ' and (Title like @value OR Url like @value) '
END
END
SET @strCommand = @strCommand + @filterCommand 
EXEC sp_executesql @strCommand, N'@cnt int OUTPUT, @consumerGpId NVARCHAR(50), @value NVARCHAR(2048)', @cnt = @Count OUTPUT, @consumerGpId = @ConsumerGpId, @value = @Value
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSpecialTerms' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSpecialTerms
GO
CREATE PROCEDURE dbo.proc_MSS_GetSpecialTerms
@ConsumerGpId NVARCHAR(50),
@View int,
@Filter int,
@Value NVARCHAR(2048) = null  AS
declare @strCommand nvarchar(4000)
declare @viewCommand nvarchar(100)
declare @filterCommand nvarchar (1000)
declare @orderby nvarchar(100)
set @strCommand = '
SELECT a.SpecialTermID, Term, Definition, Contact, StartDate, EndDate, ReviewDate FROM MSSSpecialTerms a join MSSConsumerGpLink b 
ON a.SpecialTermID = b.SpecialTermID
WHERE ConsumerGpId = @consumerGpId '
set @orderby = 'ORDER BY EndDate ASC'
set @viewCommand = ''
set @filterCommand = ''
if (@View = 1)
BEGIN
 SET @viewCommand = 'and EndDate < GETUTCDATE()'
END
else if (@View = 2)
BEGIN
 SET @viewCommand = 'and ReviewDate < GETUTCDATE()'
 set @orderby = 'ORDER BY ReviewDate ASC'
END
if(@Value is not null)
BEGIN
if (@Filter = 0)
BEGIN
 SET @filterCommand = ' and Term like @value '
END
if (@Filter = 1)
BEGIN
 SET @filterCommand = ' and a.SpecialTermID in   
(SELECT SpecialTermID from MSSSynonyms a where Term like @value and Term not in 
(SELECT Term from MSSSpecialTerms b where a.SpecialTermID = b.SpecialTermID) ) '
END
if (@Filter = 2)
BEGIN
 SET @filterCommand = ' and a.SpecialTermID in   
(SELECT SpecialTermID FROM MSSBestBets a join MSSBestBetsLink b 
ON a.BestBetID = b.BestBetID where Title like @value ) '
END
if (@Filter = 3)
BEGIN
 SET @filterCommand = ' and a.SpecialTermID in   
(SELECT SpecialTermID FROM MSSBestBets a join MSSBestBetsLink b 
ON a.BestBetID = b.BestBetID where Url like @value ) '
END
if (@Filter = 4)
BEGIN
 SET @filterCommand = ' and Contact like @value '
END
END
SET @strCommand = @strCommand + @viewCommand + @filterCommand + @orderby
EXEC sp_executesql @strCommand, N'@consumerGpId NVARCHAR(50), @value NVARCHAR(2048)', @consumerGpId = @ConsumerGpId, @value = @Value
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSpecialTermsCount' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSpecialTermsCount
GO
CREATE PROCEDURE dbo.proc_MSS_GetSpecialTermsCount
@ConsumerGpId NVARCHAR(50),
@View int,
@Filter int,
@Value NVARCHAR(2048) = null,
@Count int output   AS
declare @strCommand nvarchar(4000)
declare @viewCommand nvarchar(100)
declare @filterCommand nvarchar (1000)
set @Count = 0
set @strCommand = '
SELECT @cnt = count(*) FROM MSSSpecialTerms a join MSSConsumerGpLink b 
ON a.SpecialTermID = b.SpecialTermID
WHERE ConsumerGpId = @consumerGpId '
set @viewCommand = ''
set @filterCommand = ''
if (@View = 1)
BEGIN
 SET @viewCommand = 'and EndDate < GETUTCDATE()'
END
else if (@View = 2)
BEGIN
 SET @viewCommand = 'and ReviewDate < GETUTCDATE()'
END
if(@Value is not null)
BEGIN
if (@Filter = 0)
BEGIN
 SET @filterCommand = ' and Term like @value '
END
if (@Filter = 1)
BEGIN
 SET @filterCommand = ' and a.SpecialTermID in   
(SELECT SpecialTermID from MSSSynonyms a where Term like @value and Term not in 
(SELECT Term from MSSSpecialTerms b where a.SpecialTermID = b.SpecialTermID) ) '
END
if (@Filter = 2)
BEGIN
 SET @filterCommand = ' and a.SpecialTermID in   
(SELECT SpecialTermID FROM MSSBestBets a join MSSBestBetsLink b 
ON a.BestBetID = b.BestBetID where Title like @value ) '
END
if (@Filter = 3)
BEGIN
 SET @filterCommand = ' and a.SpecialTermID in   
(SELECT SpecialTermID FROM MSSBestBets a join MSSBestBetsLink b 
ON a.BestBetID = b.BestBetID where Url like @value ) '
END
if (@Filter = 4)
BEGIN
 SET @filterCommand = ' and a.Contact like @value '
END
END
SET @strCommand = @strCommand + @viewCommand + @filterCommand 
EXEC sp_executesql @strCommand, N'@cnt int OUTPUT, @consumerGpId NVARCHAR(50), @value NVARCHAR(2048)', @cnt = @Count OUTPUT, @consumerGpId = @ConsumerGpId, @value = @Value
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSpecialTermsForBestBet' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSpecialTermsForBestBet
GO
CREATE PROCEDURE dbo.proc_MSS_GetSpecialTermsForBestBet
@BestBetId int  AS
SELECT a.SpecialTermID, Term, Definition, Contact, StartDate, EndDate, ReviewDate FROM MSSSpecialTerms a join MSSBestBetsLink b 
ON a.SpecialTermID = b.SpecialTermID
WHERE b.BestBetID  = @BestBetId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSpecialTermsCountForBestBet' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSpecialTermsCountForBestBet
GO
CREATE PROCEDURE dbo.proc_MSS_GetSpecialTermsCountForBestBet
@BestBetId int,
@Count int OUTPUT AS
SELECT @Count = count(*) FROM MSSSpecialTerms a join MSSBestBetsLink b 
ON a.SpecialTermID = b.SpecialTermID
WHERE b.BestBetID  = @BestBetId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSpecialTerm' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSpecialTerm
GO
CREATE PROCEDURE dbo.proc_MSS_GetSpecialTerm
@ConsumerGpId NVARCHAR(50),
@Term NVARCHAR(100)  AS
SELECT a.SpecialTermID, Term, Definition, Contact, StartDate, EndDate, ReviewDate FROM MSSSpecialTerms a join MSSConsumerGpLink b 
ON a.SpecialTermID = b.SpecialTermID
WHERE ConsumerGpId = @ConsumerGpId and a.Term = @Term
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBestBet' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBestBet
GO
CREATE PROCEDURE dbo.proc_MSS_GetBestBet
@ConsumerGpId NVARCHAR(50),
@Url NVARCHAR(2048)  AS
DECLARE @NormalizedUrl NVARCHAR(2048)
IF @Url like '%#%'
	SET @NormalizedUrl = LEFT(@Url, (CHARINDEX('#',@Url)-1))
ELSE
	SET @NormalizedUrl = @Url
SELECT a.BestBetID, Title, Url, Description FROM MSSBestBets a join MSSBBConsumerGpLink b 
ON a.BestBetID = b.BestBetID
WHERE ConsumerGpId = @ConsumerGpId
and ((a.Url = @NormalizedUrl) or (a.Url like (@NormalizedUrl+'#%')))
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBestBetForSpecialTerm' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBestBetForSpecialTerm
GO
CREATE PROCEDURE dbo.proc_MSS_GetBestBetForSpecialTerm
@ConsumerGpId NVARCHAR(50),
@Url NVARCHAR(2048),
@SpecialTermId int  AS
SELECT a.BestBetID, Title, Url, Description FROM MSSBestBets a, MSSBBConsumerGpLink b, MSSBestBetsLink c
where a.BestBetID = b.BestBetID and a.BestBetID = c.BestBetID and 
ConsumerGpId = @ConsumerGpId and c.SpecialTermID = @SpecialTermId
and a.Url = @Url
Go
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateSpecialTerm' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateSpecialTerm
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateSpecialTerm
@ConsumerGpId NVARCHAR(50),
@SpecialTermID int,
@Term NVARCHAR(100),
@Definition NVARCHAR(500) = null,
@Contact NVARCHAR(50) = null,
@StartDate DATETIME,
@EndDate DATETIME = null,
@ReviewDate DATETIME = null AS
Update MSSSpecialTerms
set 
Term = @Term,
Definition = @Definition,
Contact = @Contact,
StartDate = @StartDate, 
EndDate = @EndDate,
ReviewDate = @ReviewDate
WHERE SpecialTermID = @SpecialTermID
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateBestBet' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateBestBet
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateBestBet
    @ConsumerGpId NVARCHAR(50),
    @BestBetID int,
    @Title NVARCHAR(100),
    @Url NVARCHAR(2048),
    @Description NVARCHAR(500) AS
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
    BEGIN TRANSACTION
    DECLARE @RetVal INT
    SET @RetVal = 0
    DECLARE @bbid INT
    SET @bbid = NULL
    SELECT @bbid = a.BestBetID FROM MSSBestBets a 
        JOIN MSSBBConsumerGpLink b
        ON a.BestBetID = b.BestBetID
        WHERE a.Url = @Url AND b.ConsumerGpId = @ConsumerGpId AND a.BestBetID <> @BestBetID
    IF (@bbid IS NOT NULL)
    BEGIN
        RAISERROR('SPECIAL TERM ERROR', 16, 1)
        GOTO __CLEANUP__
    END 
    Update MSSBestBets
        set 
        Title = @Title,
        Description = @Description,
        Url = @Url
        WHERE BestBetID = @BestBetID
    SELECT @RetVal = @@ERROR
    IF 0 <> @RetVal  
    BEGIN
        GOTO __CLEANUP__
    END
__CLEANUP__:
    IF @RetVal = 0
        COMMIT TRANSACTION
    ELSE
        ROLLBACK TRANSACTION
    SET TRANSACTION ISOLATION LEVEL READ COMMITTED
    RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateBestBetOrder' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateBestBetOrder
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateBestBetOrder
@SpecialTermId int,
@BestBetId int,
@Order int AS
Update MSSBestBetsLink
set [Order] = @Order
WHERE BestBetID = @BestBetId and SpecialTermID = @SpecialTermId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBestBetsOrder' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBestBetsOrder
GO
CREATE PROCEDURE dbo.proc_MSS_GetBestBetsOrder
@SpecialTermId INT  AS
SELECT b.SpecialTermID, b.BestBetID, b.[Order] FROM MSSBestBetsLink b 
WHERE b.SpecialTermID = @SpecialTermId
order by b.[Order]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'trigger_BestBetDeleteTrig') AND OBJECTPROPERTY(id, N'IsTrigger') = 1) DROP TRIGGER dbo.trigger_BestBetDeleteTrig
GO
CREATE TRIGGER dbo.trigger_BestBetDeleteTrig
ON MSSBestBetsLink AFTER DELETE
AS
DELETE FROM MSSBestBets WHERE BestBetID IN 
(SELECT BestBetID FROM deleted WHERE BestBetID not in 
(SELECT DISTINCT BestBetID FROM MSSBestBetsLink ))
GO 
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'trigger_SpecialTermUpdTrig') AND OBJECTPROPERTY(id, N'IsTrigger') = 1) DROP TRIGGER dbo.trigger_SpecialTermUpdTrig
GO
CREATE TRIGGER dbo.trigger_SpecialTermUpdTrig
ON MSSSpecialTerms
AFTER UPDATE
AS
IF (UPDATE (Term))
BEGIN
Update MSSSynonyms set Term = inserted.Term from inserted, deleted, MSSSynonyms 
where deleted.SpecialTermID = MSSSynonyms.SpecialTermID
and deleted.Term = MSSSynonyms.Term
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'trigger_SynonymsTrig') AND OBJECTPROPERTY(id, N'IsTrigger') = 1) DROP TRIGGER dbo.trigger_SynonymsTrig
GO
CREATE TRIGGER dbo.trigger_SynonymsTrig
ON MSSSynonyms
after INSERT, UPDATE
AS
IF EXISTS 
(SELECT * FROM 
(SELECT count(*) AS cnt, a.Term, ConsumerGpId 
FROM MSSSynonyms a, MSSConsumerGpLink b, inserted c
WHERE a.SpecialTermID = b.SpecialTermID
and a.Term = c.Term 
GROUP BY a.Term, ConsumerGpId) d
WHERE d.cnt > 1 )
BEGIN 
	RAISERROR('SPECIAL TERM ERROR',16,1)
	ROLLBACK TRAN
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'trigger_SpecialTermInsTrig') AND OBJECTPROPERTY(id, N'IsTrigger') = 1) DROP TRIGGER dbo.trigger_SpecialTermInsTrig
GO
CREATE TRIGGER dbo.trigger_SpecialTermInsTrig
ON MSSSpecialTerms
AFTER INSERT
AS
INSERT INTO MSSSynonyms SELECT SpecialTermID, Term from inserted
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddAuthorityPage' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddAuthorityPage
GO
CREATE PROCEDURE dbo.proc_MSS_AddAuthorityPage(
    @TenantId UNIQUEIDENTIFIER,
    @Url NVARCHAR(2048),
    @Hash INT,
    @AuthorityLevel INT )
AS
DECLARE @RetVal int  SET @RetVal = 0
    IF EXISTS (SELECT TOP 1 * FROM dbo.MSSClickDistanceSeeds WHERE TenantId = @TenantId AND IsDemoted = 0 AND @Url = DisplayURL)
        SET @RetVal = 547
    ELSE
        INSERT INTO dbo.MSSClickDistanceSeeds (TenantId, DisplayHash, DisplayURL, AuthorityLevel, IsDemoted) 
            VALUES (@TenantId, @Hash, @Url, @AuthorityLevel, 0 )
    return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteAuthorityPage' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteAuthorityPage
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteAuthorityPage(
    @TenantId UNIQUEIDENTIFIER,
    @Url NVARCHAR(2048) )
AS
    DELETE dbo.MSSClickDistanceSeeds WHERE TenantId = @TenantId AND IsDemoted = 0 AND DisplayURL = @Url
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetAuthorityPages' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetAuthorityPages
GO
CREATE PROCEDURE dbo.proc_MSS_GetAuthorityPages
    @TenantId UNIQUEIDENTIFIER
AS
    SELECT DisplayURL, DisplayHash, AuthorityLevel 
        FROM dbo.MSSClickDistanceSeeds 
        WHERE TenantId = @TenantId AND IsDemoted = 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateAuthorityLevel' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateAuthorityLevel 
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateAuthorityLevel( 
    @TenantId UNIQUEIDENTIFIER,
    @Url NVARCHAR(2048), 
    @AuthorityLevel INT  )
AS
  UPDATE
      dbo.MSSClickDistanceSeeds
   SET
      AuthorityLevel = @AuthorityLevel
   WHERE
      TenantId = @TenantId AND 
      IsDemoted = 0 AND 
      DisplayURL = @Url
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateAuthorityPageUrl' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateAuthorityPageUrl 
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateAuthorityPageUrl( 
    @TenantId UNIQUEIDENTIFIER,
    @OldUrl NVARCHAR(2048), 
    @NewUrl NVARCHAR(2048), 
    @NewHash INT  )
AS
  UPDATE
      dbo.MSSClickDistanceSeeds
   SET
      DisplayURL = @NewUrl,
      DisplayHash = @NewHash
   WHERE
      TenantId = @TenantId AND 
      IsDemoted = 0 AND 
      DisplayURL = @OldUrl
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQuerySuggestionCandidates' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQuerySuggestionCandidates
GO
CREATE PROCEDURE dbo.proc_MSS_GetQuerySuggestionCandidates
    @TenantId UNIQUEIDENTIFIER,
    @SiteId UNIQUEIDENTIFIER,
    @WebId UNIQUEIDENTIFIER,
    @SourceId UNIQUEIDENTIFIER
AS
    SELECT QueryString FROM MSSQLogSearchCounts
        JOIN MSSQLogOwner ON MSSQLogSearchCounts.OwnerId = MSSQLogOwner.OwnerId
        WHERE TenantId = @TenantId AND
            SiteId = @SiteId AND
            WebId = @WebId AND
            SourceId = @SourceId
        ORDER BY QueryString
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddDemotedSite' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddDemotedSite
GO
CREATE PROCEDURE dbo.proc_MSS_AddDemotedSite(
    @TenantId UNIQUEIDENTIFIER,
    @Url NVARCHAR(2048),
    @Hash INT)
AS
    DECLARE @RetVal int  SET @RetVal = 0
    IF EXISTS (SELECT TOP 1 * FROM dbo.MSSClickDistanceSeeds WHERE TenantId = @TenantId AND IsDemoted = 1 AND @Url = DisplayURL)
        SET @RetVal = 547
    ELSE
        INSERT INTO dbo.MSSClickDistanceSeeds (TenantId, DisplayHash, DisplayURL, AuthorityLevel, IsDemoted) 
            VALUES (@TenantId, @Hash, @Url, 255, 1 )
    return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteDemotedSite' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteDemotedSite
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteDemotedSite(
    @TenantId UNIQUEIDENTIFIER,
    @Url NVARCHAR(2048) )
AS
    DELETE dbo.MSSClickDistanceSeeds WHERE TenantId = @TenantId AND IsDemoted = 1 AND DisplayURL = @Url
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetDemotedSites' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetDemotedSites
GO
CREATE PROCEDURE dbo.proc_MSS_GetDemotedSites
    @TenantId UNIQUEIDENTIFIER
AS
    SELECT DisplayURL 
        FROM dbo.MSSClickDistanceSeeds 
        WHERE TenantId = @TenantId AND IsDemoted = 1
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetRankingModels' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetRankingModels
GO
CREATE PROCEDURE dbo.proc_MSS_GetRankingModels
AS
    set nocount on
    select TenantId, ModelId, IsDefault, IsBuiltIn, ModelXml, LastModified
    from MSSRankingModels
    order by TenantId, ModelId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddOobRankingModel' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddOobRankingModel
GO
CREATE PROCEDURE dbo.[proc_MSS_AddOobRankingModel]
@ModelId     UNIQUEIDENTIFIER,
@SourceId	 UNIQUEIDENTIFIER,
@IsDefault   BIT,
@ModelXml    NVARCHAR(MAX),
@ModelName   NVARCHAR(256),
@ModelDescription NVARCHAR(MAX)
AS
    INSERT INTO MSSRankingModels ( [TenantId], [ModelId], [IsDefault], [IsBuiltIn], [ModelXml], [LastModified] ) 
        VALUES( '00000000-0000-0000-0000-000000000000', @ModelId, @IsDefault, 1, @ModelXml, GETUTCDATE() )
    INSERT INTO MSSTuningRankingModels ([OwnerId], [SourceId], [ModelId], [InternalModelId], [BaseModelId], [IsDraftModel], [IsBuiltIn], [IsDefault], [LastSavedModelId], [StaticFeaturesToTune], [DynamicFeaturesToTune], [ModelName], [ModelDescription])
        VALUES( N'487477CC-E580-40B1-A057-0FE89DF972B8', @SourceId, @ModelId, @ModelId, NULL, 0, 1, @IsDefault, NULL, '', '', @ModelName, @ModelDescription)
    UPDATE MSSSchemaHighLevelProps set LastGlobalProps = CURRENT_TIMESTAMP
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetRankingModelsOM' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetRankingModelsOM
GO
CREATE PROCEDURE dbo.proc_MSS_GetRankingModelsOM
@TenantId   UNIQUEIDENTIFIER,
@SiteId		UNIQUEIDENTIFIER,
@WebId		UNIQUEIDENTIFIER,
@FarmId		UNIQUEIDENTIFIER,
@RankingModelFilter INT
AS
    SET NOCOUNT ON
    DECLARE @OwnerId UNIQUEIDENTIFIER
    DECLARE @OwnerIds TABLE (OwnerId UNIQUEIDENTIFIER, Level INT)
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NOT NULL
        INSERT INTO @OwnerIds VALUES(@OwnerId, 1)
    IF @RankingModelFilter = 1
    BEGIN
        IF @WebId IS NOT NULL AND @WebId <> '00000000-0000-0000-0000-000000000000'
        BEGIN
			EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, NULL, 0, @OwnerId OUTPUT
			IF @OwnerId IS NOT NULL
				INSERT INTO @OwnerIds VALUES(@OwnerId, 2)
		END
        IF @SiteId IS NOT NULL AND @SiteId <> '00000000-0000-0000-0000-000000000000'
        BEGIN
			EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, NULL, NULL, 0, @OwnerId OUTPUT
			IF @OwnerId IS NOT NULL
				INSERT INTO @OwnerIds VALUES(@OwnerId, 3)
		END
        IF @TenantId IS NOT NULL AND @TenantId <> '00000000-0000-0000-0000-000000000000'
        BEGIN
			EXEC proc_MSS_FindOrCreateOwner NULL, NULL, NULL, NULL, 0, @OwnerId OUTPUT
			IF @OwnerId IS NOT NULL
				INSERT INTO @OwnerIds VALUES(@OwnerId, 4)
		END
    END
    ELSE IF @RankingModelFilter = 2
    BEGIN
        IF @TenantId IS NOT NULL AND @TenantId <> '00000000-0000-0000-0000-000000000000'
            IF @SiteId IS NOT NULL AND @SiteId <> '00000000-0000-0000-0000-000000000000'
                IF @WebId IS NOT NULL AND @WebId<> '00000000-0000-0000-0000-000000000000'
                    INSERT INTO @OwnerIds SELECT Id, 0 FROM MSSOwners WHERE FarmId = @FarmId AND TenantId = @TenantId AND SiteCollectionId = @SiteId AND SiteId = @WebId
                ELSE
                    INSERT INTO @OwnerIds SELECT Id, 0 FROM MSSOwners WHERE FarmId = @FarmId AND TenantId = @TenantId AND SiteCollectionId = @SiteId 
            ELSE
                INSERT INTO @OwnerIds SELECT Id, 0 FROM MSSOwners WHERE FarmId = @FarmId AND TenantId = @TenantId 
        ELSE
            INSERT INTO @OwnerIds SELECT Id, 0 FROM MSSOwners 
    END
    SELECT MSSTuningRankingModels.ModelId, InternalModelId, SourceId, MSSTuningRankingModels.IsDefault, MSSTuningRankingModels.IsBuiltIn, ModelXml, LastModified, ModelName, ModelDescription, IsInternal
    FROM MSSRankingModels
        JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
        JOIN @OwnerIds o ON MSSTuningRankingModels.OwnerId = o.OwnerId
    WHERE IsDraftModel = 0
    ORDER BY Level, ModelId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddRankingModelOM' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddRankingModelOM
GO
CREATE PROCEDURE dbo.proc_MSS_AddRankingModelOM
@TenantId			UNIQUEIDENTIFIER,
@SiteId				UNIQUEIDENTIFIER,
@WebId				UNIQUEIDENTIFIER,
@FarmId				UNIQUEIDENTIFIER,
@SourceId			UNIQUEIDENTIFIER,
@ModelId			UNIQUEIDENTIFIER,
@InternalModelId	UNIQUEIDENTIFIER,
@ModelXml			NVARCHAR(MAX),
@ModelName			NVARCHAR(256),
@ModelDescription	NVARCHAR(MAX),
@MaxRankingModelsPerTenant INT
AS
    SET NOCOUNT ON
    DECLARE @OwnerId UNIQUEIDENTIFIER
    DECLARE @RetVal INT  
    SET @RetVal = 0
    BEGIN TRANSACTION
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 1, @OwnerId OUTPUT
    IF @OwnerId IS NULL 
    BEGIN 
        SELECT @RetVal = @@ERROR
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    DECLARE @TotalRankingModels INT
    SET @TotalRankingModels = (SELECT COUNT(*) FROM MSSRankingModels WHERE TenantId = @TenantId)
    IF @TotalRankingModels >= @MaxRankingModelsPerTenant
    BEGIN
        SET @RetVal = -1
    END
    IF ( 0 = @RetVal )
    BEGIN
        INSERT INTO MSSRankingModels ( [TenantId], [ModelId], [IsDefault], [IsBuiltIn], [ModelXml], [LastModified] ) 
            VALUES( @TenantId, @InternalModelId, 0, 0, @ModelXml, GETUTCDATE() )
        SELECT @RetVal = @@ERROR
    END
    IF ( 0 = @RetVal )
    BEGIN
        INSERT INTO MSSTuningRankingModels ([OwnerId], [SourceId], [ModelId], [InternalModelId], [BaseModelId], [IsDraftModel], [IsBuiltIn], [IsDefault], [LastSavedModelId], [StaticFeaturesToTune], [DynamicFeaturesToTune], [ModelName], [ModelDescription])
            VALUES( @OwnerId, @SourceId, @ModelId, @InternalModelId, NULL, 0, 0,0, NULL, '', '', @ModelName, @ModelDescription)
        SELECT @RetVal = @@ERROR
        IF ( 0 = @RetVal )
        BEGIN
            UPDATE MSSSchemaHighLevelProps SET LastGlobalProps = CURRENT_TIMESTAMP
            EXEC proc_MSS_MarkOwnerAsConfigured @OwnerId
            SELECT @RetVal = @@ERROR
        END
    END
    IF ( 0 = @RetVal )
        COMMIT TRANSACTION
    ELSE
        ROLLBACK TRANSACTION
   RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateRankingModelOM' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateRankingModelOM
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateRankingModelOM
@TenantId			UNIQUEIDENTIFIER,
@SiteId				UNIQUEIDENTIFIER,
@WebId				UNIQUEIDENTIFIER,
@FarmId				UNIQUEIDENTIFIER,
@SourceId			UNIQUEIDENTIFIER,
@ModelId			UNIQUEIDENTIFIER,
@InternalModelId	UNIQUEIDENTIFIER,
@ModelXml			NVARCHAR(MAX),
@ModelName			NVARCHAR(256),
@ModelDescription	NVARCHAR(MAX)
AS
    SET NOCOUNT ON
    DECLARE @OwnerId UNIQUEIDENTIFIER
    DECLARE @RetVal INT  
    SET @RetVal = 0
    DECLARE @LastModified DATETIME 
    SET @LastModified = GETUTCDATE()
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
        RETURN 1
    BEGIN TRANSACTION
    UPDATE MSSRankingModels SET ModelXml  = @ModelXml, LastModified = @LastModified
    FROM MSSRankingModels
    JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
    WHERE MSSTuningRankingModels.ModelId = @ModelId AND MSSTuningRankingModels.OwnerId = @OwnerId 
        AND MSSRankingModels.ModelId = @InternalModelId
    IF ( 0 = @@ROWCOUNT )
        SET @RetVal = 1
    if ( 0 = @RetVal )
    BEGIN
        UPDATE MSSTuningRankingModels SET SourceId = @SourceId, ModelName = @ModelName, ModelDescription = @ModelDescription
        WHERE ModelId = @ModelId AND OwnerId = @OwnerId
        IF ( 0 = @@ROWCOUNT )
            SET @RetVal = 1
        ELSE
        BEGIN
            UPDATE MSSSchemaHighLevelProps SET LastGlobalProps = CURRENT_TIMESTAMP
            SELECT @RetVal = @@ERROR
        END
    END
    IF ( 0 = @RetVal )
        COMMIT TRANSACTION
    ELSE
        ROLLBACK TRANSACTION
   RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetDefaultRankingModelOM' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetDefaultRankingModelOM
GO
CREATE PROCEDURE dbo.proc_MSS_SetDefaultRankingModelOM
@TenantId			UNIQUEIDENTIFIER,
@SiteId				UNIQUEIDENTIFIER,
@WebId				UNIQUEIDENTIFIER,
@FarmId				UNIQUEIDENTIFIER,
@ModelId			UNIQUEIDENTIFIER,
@InternalModelId	UNIQUEIDENTIFIER
AS
    SET NOCOUNT ON
    DECLARE @OwnerId UNIQUEIDENTIFIER
    DECLARE @RetVal INT  
    SET @RetVal = 0
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId is null 
    BEGIN 
        RETURN 1
    END
    BEGIN TRANSACTION
    DECLARE @UpdatedModels TABLE (InternalModelId UNIQUEIDENTIFIER NOT NULL);
    UPDATE MSSTuningRankingModels SET IsDefault = 0 
    OUTPUT DELETED.InternalModelId INTO @UpdatedModels
    FROM MSSTuningRankingModels
    WHERE  MSSTuningRankingModels.IsDefault = 1
        AND OwnerId = @OwnerId
    UPDATE MSSTuningRankingModels SET IsDefault = 1 
    OUTPUT DELETED.InternalModelId INTO @UpdatedModels
    FROM MSSTuningRankingModels
    WHERE  MSSTuningRankingModels.ModelId = @ModelId 
        AND OwnerId = @OwnerId
    IF ( 0 = @@ROWCOUNT )
    BEGIN
        SET @RetVal = 1
    END
    IF ( 0 = @RetVal )
    BEGIN
        UPDATE MSSRankingModels SET LastModified = GETUTCDATE() WHERE ModelId IN (SELECT InternalModelId FROM @UpdatedModels)
        COMMIT TRANSACTION
    END
    ELSE
        ROLLBACK TRANSACTION
   RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteRankingModelOM' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteRankingModelOM
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteRankingModelOM
@TenantId			UNIQUEIDENTIFIER,
@SiteId				UNIQUEIDENTIFIER,
@WebId				UNIQUEIDENTIFIER,
@FarmId				UNIQUEIDENTIFIER,
@ModelId			UNIQUEIDENTIFIER,
@InternalModelId	UNIQUEIDENTIFIER
AS
    SET NOCOUNT ON
    DECLARE @OwnerId UNIQUEIDENTIFIER
    DECLARE @RetVal INT  
    SET @RetVal = 0
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId is null 
    BEGIN 
        RETURN 1
    END
    BEGIN TRANSACTION
    DELETE MSSRankingModels FROM MSSRankingModels
    JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
    WHERE MSSTuningRankingModels.ModelId = @ModelId AND MSSTuningRankingModels.OwnerId = @OwnerId 
        AND MSSRankingModels.ModelId = @InternalModelId    
        AND MSSRankingModels.IsBuiltIn = 0 AND (TenantId = @TenantId OR TenantId IS NULL AND @TenantId IS NULL)
    IF ( 0 = @@ROWCOUNT )
        SET @RetVal = 1
    ELSE
    BEGIN
        DELETE MSSTuningRankingModels WHERE ModelId = @ModelId AND OwnerId = @OwnerId
                                            AND IsBuiltIn = 0
        IF (0 = @@ROWCOUNT)
            SET @RetVal = 1
    END
    IF ( 0 = @RetVal )
    BEGIN
        UPDATE MSSSchemaHighLevelProps SET LastGlobalProps = CURRENT_TIMESTAMP
        SELECT @RetVal = @@ERROR
    END
    IF ( 0 = @RetVal )
        COMMIT TRANSACTION
    ELSE
        ROLLBACK TRANSACTION
   RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RemoveRelevanceSettingsForTenant' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RemoveRelevanceSettingsForTenant
GO
CREATE PROCEDURE dbo.proc_MSS_RemoveRelevanceSettingsForTenant
@TenantId			UNIQUEIDENTIFIER
AS
DECLARE @OwnerId UNIQUEIDENTIFIER
DECLARE @OwnerIds TABLE (OwnerId UNIQUEIDENTIFIER)
INSERT INTO @OwnerIds
SELECT Id FROM MSSOwners WHERE TenantId = @TenantId
DELETE MSSBlockRankingModels WHERE TenantId = @TenantId
DELETE MSSTuningRankingModels WHERE OwnerId IN (SELECT OwnerId FROM @OwnerIds)
DELETE MSSTuningQuerySets WHERE OwnerId IN (SELECT OwnerId FROM @OwnerIds)
DELETE MSSTuningQueries WHERE OwnerId IN (SELECT OwnerId FROM @OwnerIds)
DELETE MSSTuningQueryContextValues WHERE OwnerId IN (SELECT OwnerId FROM @OwnerIds)
DELETE MSSTuningQueryMaps WHERE OwnerId IN (SELECT OwnerId FROM @OwnerIds)
DELETE MSSTuningDocuments WHERE OwnerId IN (SELECT OwnerId FROM @OwnerIds)
DELETE MSSTuningJudgements WHERE OwnerId IN (SELECT OwnerId FROM @OwnerIds)
DELETE MSSTuningEvaluations WHERE OwnerId IN (SELECT OwnerId FROM @OwnerIds)
DELETE MSSTuningEvaluationRuns WHERE OwnerId IN (SELECT OwnerId FROM @OwnerIds)
DELETE MSSTuningFeatures WHERE OwnerId IN (SELECT OwnerId FROM @OwnerIds)
DELETE MSSTuningStaticFeatures WHERE OwnerId IN (SELECT OwnerId FROM @OwnerIds)
DELETE MSSTuningDynamicFeatures WHERE OwnerId IN (SELECT OwnerId FROM @OwnerIds)
DELETE MSSRankingModels WHERE TenantId = @TenantId
DELETE MSSClickDistanceSeeds WHERE TenantId = @TenantId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBlockRankingModels' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBlockRankingModels
GO
CREATE PROCEDURE dbo.proc_MSS_GetBlockRankingModels
AS
    SELECT TenantId, ModelBinary, UpdateTime FROM dbo.MSSBlockRankingModels 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetBlockRankingModelTimeStamps' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetBlockRankingModelTimeStamps
GO
CREATE PROCEDURE dbo.proc_MSS_GetBlockRankingModelTimeStamps
AS
    SELECT TenantId, UpdateTime FROM dbo.MSSBlockRankingModels 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_WriteBlockRankingModel' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_WriteBlockRankingModel
GO
CREATE PROCEDURE dbo.proc_MSS_WriteBlockRankingModel
@tenantId uniqueidentifier,
@model varbinary(max),
@timestamp datetime	
AS
BEGIN TRANSACTION
    MERGE dbo.MSSBlockRankingModels AS target
    USING (SELECT @tenantId, @model, @timestamp) AS source (TenantId, ModelBinary, UpdateTime)
    ON (target.TenantId = source.TenantId)
    WHEN MATCHED THEN 
        UPDATE SET [ModelBinary] = source.ModelBinary, [UpdateTime]=source.UpdateTime
    WHEN NOT MATCHED THEN	
    INSERT (TenantId, ModelBinary, UpdateTime)
        VALUES (source.TenantId, source.ModelBinary, source.UpdateTime);
COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetHeadQueries' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetHeadQueries
GO
CREATE PROCEDURE dbo.proc_MSS_GetHeadQueries
@minHeadQueryTokenFreq int,
@maxHeadQueryTypes int
AS
    SELECT TOP (@maxHeadQueryTypes) QueryStringHash, TenantId
    FROM dbo.MSSQLogSessionSearchCounts
    GROUP BY QueryStringHash,QueryCount,TenantId
    HAVING QueryCount>= @minHeadQueryTokenFreq
    ORDER BY QueryCount DESC
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetSiteCollectionUpgradeStatus' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetSiteCollectionUpgradeStatus
GO
CREATE PROCEDURE dbo.proc_MSS_SetSiteCollectionUpgradeStatus
    @TenantId UNIQUEIDENTIFIER,
    @SiteId UNIQUEIDENTIFIER,
    @Timeout SMALLINT,
    @NewUpgradeStatus SMALLINT,
    @StatusChangeSequence INT,
    @OriginalUpgradeStatus SMALLINT OUTPUT,
    @NewStatusChangeSequence INT OUTPUT
AS
BEGIN
    SET XACT_ABORT ON
    BEGIN TRANSACTION
    DECLARE @StatusChangeTimeStamp AS DATETIME
    DECLARE @UpgradeStatus SMALLINT
    DECLARE @PreviousStatusChangeSequence INT
    SET @NewStatusChangeSequence = 0
    SELECT @UpgradeStatus = UpgradeStatus, @StatusChangeTimeStamp = StatusChangeTimeStamp,
            @PreviousStatusChangeSequence = StatusChangeSequence FROM MSSSiteCollectionUpgradeStatus 
        WHERE TenantId = @TenantId AND SiteId = @SiteId
    --0 - not upgraded
    --1 - upgrade in progress
    --2 - upgrade completed		
    IF @UpgradeStatus IS NULL
    BEGIN
        --someone wants to upgrade it, so prepare the new record
        SET @UpgradeStatus = 0
        SET @StatusChangeTimeStamp = CURRENT_TIMESTAMP
        SET @PreviousStatusChangeSequence = 0
        INSERT INTO MSSSiteCollectionUpgradeStatus (TenantId, SiteId, UpgradeStatus, StatusChangeTimeStamp)
            VALUES (@TenantId, @SiteId, 0, CURRENT_TIMESTAMP)
    END
    SET @OriginalUpgradeStatus = @UpgradeStatus
    IF @UpgradeStatus = 1 AND DATEADD(MINUTE, @Timeout, @StatusChangeTimeStamp) < CURRENT_TIMESTAMP
    BEGIN
        -- upgrade timed out, reset the state
        SET @UpgradeStatus = 0
        SET @StatusChangeTimeStamp = CURRENT_TIMESTAMP
        SET @StatusChangeSequence = @StatusChangeSequence + 1
        UPDATE MSSSiteCollectionUpgradeStatus 
                SET UpgradeStatus = 0, 
                    StatusChangeTimeStamp = CURRENT_TIMESTAMP, 
                    StatusChangeSequence = @StatusChangeSequence
                WHERE TenantId = @TenantId AND SiteId = @SiteId
    END
    IF @UpgradeStatus = 2 OR
        @UpgradeStatus = 0 AND @NewUpgradeStatus <> 1 OR
        @UpgradeStatus = 1 AND @NewUpgradeStatus = 0
    BEGIN
        -- invalid state transaction
        ROLLBACK TRANSACTION
        RETURN -1
    END
    IF @UpgradeStatus = 0 AND @NewUpgradeStatus = 1
    BEGIN
        --now upgrade in progress
        SET @NewStatusChangeSequence = @PreviousStatusChangeSequence + 1
        UPDATE MSSSiteCollectionUpgradeStatus SET UpgradeStatus = 1, StatusChangeTimeStamp = CURRENT_TIMESTAMP, StatusChangeSequence = @NewStatusChangeSequence
            WHERE TenantId = @TenantId AND SiteId = @SiteId
    END
    ELSE IF @UpgradeStatus = 1 AND @NewUpgradeStatus = 1
            OR @UpgradeStatus = 1 AND @NewUpgradeStatus = 2
    BEGIN
        --continue upgrade or finish
        IF @StatusChangeSequence <> @PreviousStatusChangeSequence
        BEGIN
            --invalid upgrade session, it's the wrong client, who does not own the upgrade
            ROLLBACK TRANSACTION	
            RETURN -1
        END
        SET @NewStatusChangeSequence = @PreviousStatusChangeSequence
        UPDATE MSSSiteCollectionUpgradeStatus SET StatusChangeTimeStamp = CURRENT_TIMESTAMP, UpgradeStatus = @NewUpgradeStatus
            WHERE TenantId = @TenantId AND SiteId = @SiteId
    END
    COMMIT TRANSACTION
    RETURN 0
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSiteCollectionUpgradeStatus' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSiteCollectionUpgradeStatus
GO
CREATE PROCEDURE dbo.proc_MSS_GetSiteCollectionUpgradeStatus
    @TenantId UNIQUEIDENTIFIER,
    @SiteId UNIQUEIDENTIFIER,
    @Timeout SMALLINT,
    @UpgradeStatus SMALLINT OUTPUT
AS
BEGIN
    SET XACT_ABORT ON
    BEGIN TRANSACTION
    DECLARE @StatusChangeTimeStamp AS DATETIME
    SELECT @UpgradeStatus = UpgradeStatus, @StatusChangeTimeStamp = StatusChangeTimeStamp FROM MSSSiteCollectionUpgradeStatus 
        WHERE TenantId = @TenantId AND SiteId = @SiteId
    --0 - not upgraded
    --1 - upgrade in progress
    --2 - upgrade completed		
    IF @UpgradeStatus IS NULL
        SET @UpgradeStatus = 0
    IF @UpgradeStatus = 1 AND DATEADD(MINUTE, @Timeout, @StatusChangeTimeStamp) < CURRENT_TIMESTAMP
    BEGIN
        UPDATE MSSSiteCollectionUpgradeStatus SET UpgradeStatus = 0, StatusChangeTimeStamp = CURRENT_TIMESTAMP
                WHERE TenantId = @TenantId AND SiteId = @SiteId
        SET @UpgradeStatus = 0
    END
    COMMIT TRANSACTION
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetAllRankingModelsForOwner' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetAllRankingModelsForOwner
GO
CREATE PROCEDURE dbo.proc_MSS_GetAllRankingModelsForOwner
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    SET NOCOUNT ON
    DECLARE @OwnerId UNIQUEIDENTIFIER
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    SELECT MSSTuningRankingModels.ModelId, InternalModelId, SourceId, MSSTuningRankingModels.IsDefault, MSSTuningRankingModels.IsBuiltIn, ModelXml, LastModified, ModelName, ModelDescription
    from MSSRankingModels
        JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
    WHERE OwnerId = @OwnerId
    ORDER BY ModelId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetTuningModelCopy' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetTuningModelCopy
GO
CREATE PROCEDURE dbo.proc_MSS_SetTuningModelCopy
@ModelId UNIQUEIDENTIFIER,
@NewModelId UNIQUEIDENTIFIER,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @CSharpNullGuid UNIQUEIDENTIFIER
    SET @CSharpNullGuid = '00000000-0000-0000-0000-000000000000';
    DECLARE @RetVal INT; SET @RetVal = 0
    BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    IF NOT EXISTS (SELECT 1 FROM MSSRankingModels
                    JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
                    WHERE MSSTuningRankingModels.OwnerId = @OwnerId AND 
                          MSSTuningRankingModels.ModelId = @NewModelId) 
    BEGIN
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    IF NOT EXISTS (SELECT 1 FROM MSSRankingModels
                    JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
                    WHERE MSSTuningRankingModels.ModelId = @ModelId) 
    BEGIN
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    UPDATE MSSTuningRankingModels
    SET
        BaseModelId = @ModelId,
        IsDraftModel = 0,
        LastSavedModelId = @CSharpNullGuid
    WHERE MSSTuningRankingModels.ModelId = @NewModelId
    SELECT @RetVal = @@ERROR
    IF @RetVal = 0
    BEGIN
        UPDATE MSSSchemaHighLevelProps SET LastGlobalProps = CURRENT_TIMESTAMP
        SELECT @RetVal = @@ERROR
        COMMIT TRANSACTION
        RETURN @RetVal
    END
    ELSE
    BEGIN
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetDraftTuningModel' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetDraftTuningModel
GO
CREATE PROCEDURE dbo.proc_MSS_SetDraftTuningModel
@ModelId UNIQUEIDENTIFIER,
@DraftModelId UNIQUEIDENTIFIER,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @RetVal INT; SET @RetVal = 0
    BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    IF NOT EXISTS (SELECT 1 FROM MSSRankingModels
                    JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
                    WHERE MSSTuningRankingModels.OwnerId = @OwnerId AND 
                          MSSTuningRankingModels.ModelId = @DraftModelId) 
    BEGIN
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    IF NOT EXISTS (SELECT 1 FROM MSSRankingModels
                    JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
                    WHERE MSSTuningRankingModels.OwnerId = @OwnerId AND 
                          MSSTuningRankingModels.ModelId = @ModelId AND IsDraftModel = 0) 
    BEGIN
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    DECLARE @BaseModelId UNIQUEIDENTIFIER
    SELECT @BaseModelId = BaseModelId FROM MSSTuningRankingModels WHERE ModelId = @ModelId
    UPDATE MSSTuningRankingModels
    SET
        IsDraftModel = 1,
		SessionId = NULL,
        BaseModelId = @BaseModelId,
        LastSavedModelId = @ModelId
    WHERE ModelId = @DraftModelId
    SELECT @RetVal = @@ERROR
    IF @RetVal = 0
    BEGIN
        UPDATE MSSSchemaHighLevelProps SET LastGlobalProps = CURRENT_TIMESTAMP
        SELECT @RetVal = @@ERROR
        COMMIT TRANSACTION
        RETURN @RetVal
    END
    ELSE
    BEGIN
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SaveTuningModel' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SaveTuningModel
GO
CREATE PROCEDURE dbo.proc_MSS_SaveTuningModel
@ModelId UNIQUEIDENTIFIER,
@DraftModelId UNIQUEIDENTIFIER,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT; SET @RetVal = 0
    BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	IF NOT EXISTS (SELECT 1 FROM MSSRankingModels
		                JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
	                WHERE MSSTuningRankingModels.OwnerId = @OwnerId AND 
                          MSSTuningRankingModels.ModelId = @DraftModelId AND IsDraftModel = 1) 
    BEGIN
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    IF NOT EXISTS (SELECT 1 FROM MSSRankingModels
		                JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
	                WHERE MSSTuningRankingModels.OwnerId = @OwnerId AND 
                          MSSTuningRankingModels.ModelId = @ModelId AND IsDraftModel = 0) 
    BEGIN
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    --patch evaluations
    DELETE MSSTuningEvaluations WHERE ModelId = @ModelId AND OwnerId = @OwnerId
    UPDATE MSSTuningEvaluations SET ModelId = @ModelId WHERE ModelId = @DraftModelId AND OwnerId = @OwnerId
    DELETE MSSTuningEvaluationRuns WHERE ModelId = @ModelId AND OwnerId = @OwnerId
    UPDATE MSSTuningEvaluationRuns SET ModelId = @ModelId WHERE ModelId = @DraftModelId AND OwnerId = @OwnerId
	SELECT @RetVal = @@ERROR	
    COMMIT TRANSACTION
    RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_CleanupDraftTuningModelInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_CleanupDraftTuningModelInfo
GO
CREATE PROCEDURE dbo.proc_MSS_CleanupDraftTuningModelInfo
@ModelId UNIQUEIDENTIFIER,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT; SET @RetVal = 0
    BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	IF NOT EXISTS (SELECT 1 FROM MSSRankingModels
		                JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
	                WHERE MSSTuningRankingModels.OwnerId = @OwnerId AND 
                          MSSTuningRankingModels.ModelId = @ModelId AND IsDraftModel = 1) 
    BEGIN
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	DELETE MSSTuningEvaluations WHERE ModelId = @ModelId AND OwnerId = @OwnerId
	DELETE MSSTuningEvaluationRuns WHERE ModelId = @ModelId AND OwnerId = @OwnerId
    DECLARE @InternalModelId UNIQUEIDENTIFIER
    SELECT @InternalModelId = MSSTuningRankingModels.InternalModelId FROM MSSRankingModels
        JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
        WHERE MSSTuningRankingModels.OwnerId = @OwnerId AND 
              MSSTuningRankingModels.ModelId = @ModelId AND IsDraftModel = 1 
    DELETE FROM MSSTuningRankingModels WHERE ModelId = @ModelId
    DELETE FROM MSSRankingModels WHERE ModelId = @InternalModelId
    COMMIT TRANSACTION
    SELECT @RetVal = @@ERROR
    RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteStaleQueries' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteStaleQueries
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteStaleQueries
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
        RETURN
    DECLARE @StaleQueries TABLE (QueryId INT NOT NULL);
    INSERT INTO @StaleQueries 
    SELECT MSSTuningQueries.QueryId FROM MSSTuningQueries
        LEFT OUTER JOIN MSSTuningQueryMaps ON MSSTuningQueryMaps.QueryId = MSSTuningQueries.QueryId AND MSSTuningQueries.OwnerId = MSSTuningQueryMaps.OwnerId
    WHERE MSSTuningQueryMaps.QueryId IS NULL AND MSSTuningQueries.OwnerId = @OwnerId
    IF EXISTS (SELECT 1 FROM @StaleQueries)
    BEGIN
        DELETE MSSTuningJudgements WHERE QueryId IN (SELECT QueryId FROM @StaleQueries) AND OwnerId = @OwnerId
        DELETE MSSTuningEvaluations WHERE QueryId IN (SELECT QueryId FROM @StaleQueries) AND OwnerId = @OwnerId
        DELETE MSSTuningQueries WHERE QueryId IN (SELECT QueryId FROM @StaleQueries) AND OwnerId = @OwnerId
    END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteTuningModel' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteTuningModel
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteTuningModel
@ModelId UNIQUEIDENTIFIER,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT; SET @RetVal = 0
	BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    IF NOT EXISTS (SELECT 1 FROM MSSRankingModels
		                JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
	                WHERE MSSTuningRankingModels.ModelId = @ModelId AND 
                          MSSTuningRankingModels.OwnerId = @OwnerId) 
    BEGIN
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    DELETE MSSTuningQueryMaps FROM MSSTuningQueryMaps
		JOIN MSSTuningQuerySets ON MSSTuningQueryMaps.QuerySetId = MSSTuningQuerySets.Id AND MSSTuningQueryMaps.OwnerId = MSSTuningQuerySets.OwnerId
		WHERE MSSTuningQuerySets.ModelId = @ModelId AND MSSTuningQueryMaps.OwnerId = @OwnerId
	EXEC proc_MSS_DeleteStaleQueries @TenantId, @SiteId,  @WebId, @FarmId
    DELETE MSSTuningQuerySets WHERE ModelId = @ModelId AND OwnerId = @OwnerId
    DELETE MSSTuningEvaluations WHERE ModelId = @ModelId AND OwnerId = @OwnerId
    DELETE MSSTuningEvaluationRuns WHERE ModelId = @ModelId AND OwnerId = @OwnerId
	SELECT @RetVal = @@ERROR	
    COMMIT TRANSACTION
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetTuningModelDetails' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetTuningModelDetails
GO
CREATE PROCEDURE dbo.proc_MSS_GetTuningModelDetails
@ModelId UNIQUEIDENTIFIER,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
        RETURN
    SELECT BaseModelId, ModelName, MSSTuningRankingModels.IsBuiltIn, LastModified, LastSavedModelId,
		    SourceId, StaticFeaturesToTune, DynamicFeaturesToTune, SessionId
		FROM MSSTuningRankingModels
		JOIN MSSRankingModels ON MSSRankingModels.ModelId = MSSTuningRankingModels.InternalModelId
	WHERE MSSTuningRankingModels.ModelId = @ModelId AND MSSTuningRankingModels.OwnerId = @OwnerId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetTuningModelDetails' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetTuningModelDetails
GO
CREATE PROCEDURE dbo.proc_MSS_SetTuningModelDetails
@ModelId UNIQUEIDENTIFIER,
@BaseModelId UNIQUEIDENTIFIER,
@ModelName NVARCHAR(256),
@LastSavedModelId UNIQUEIDENTIFIER,
@SourceId UNIQUEIDENTIFIER,
@StaticFeaturesToTune NVARCHAR(MAX),
@DynamicFeaturesToTune NVARCHAR(MAX),
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT; SET @RetVal = 0
	BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    IF NOT EXISTS( SELECT 1 FROM MSSTuningRankingModels WHERE ModelId = @ModelId AND OwnerId = @OwnerId)
    BEGIN
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	UPDATE MSSTuningRankingModels
	SET BaseModelId = @BaseModelId,
		ModelName = @ModelName,
		LastSavedModelId = @LastSavedModelId,
		SourceId = @SourceId,
		StaticFeaturesToTune = @StaticFeaturesToTune,
		DynamicFeaturesToTune = @DynamicFeaturesToTune
	WHERE ModelId = @ModelId AND OwnerId=@OwnerId
    COMMIT TRANSACTION
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetAllTuningQuerySets' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetAllTuningQuerySets
GO
CREATE PROCEDURE dbo.proc_MSS_GetAllTuningQuerySets
@ModelId UNIQUEIDENTIFIER,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
        RETURN
    SELECT Id, Name FROM MSSTuningQuerySets 
		WHERE ModelId = @ModelId AND OwnerId = @OwnerId
		ORDER BY Id
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetTuningQuerySet' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetTuningQuerySet
GO
CREATE PROCEDURE dbo.proc_MSS_SetTuningQuerySet
@QuerySetId INT,
@Name NVARCHAR(256),
@ModelId UNIQUEIDENTIFIER,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @QuerySetIdResult INT
	DECLARE @QuerySetNameResult NVARCHAR(256)
    BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @QuerySetId = -1
        ROLLBACK TRANSACTION
        RETURN @QuerySetId
    END
    IF @QuerySetId = -1
    BEGIN
		SELECT @QuerySetIdResult=Id FROM MSSTuningQuerySets WHERE Name = @Name AND ModelId = @ModelId AND OwnerId = @OwnerId
		IF @QuerySetIdResult IS NULL
		BEGIN
			INSERT INTO MSSTuningQuerySets ([Name], [ModelId], [OwnerId]) VALUES(@Name, @ModelId, @OwnerId)
			COMMIT TRANSACTION
			RETURN @@IDENTITY
		END
		ELSE
		BEGIN
			ROLLBACK TRANSACTION
			RETURN @QuerySetIdResult
		END
    END
	ELSE
    BEGIN
		SELECT @QuerySetNameResult = Name FROM MSSTuningQuerySets WHERE Id = @QuerySetId AND ModelId = @ModelId AND OwnerId = @OwnerId
		IF @QuerySetNameResult IS NULL
		BEGIN		
			INSERT INTO MSSTuningQuerySets ([Name], [ModelId], [OwnerId]) VALUES(@Name, @ModelId, @OwnerId)
			COMMIT TRANSACTION
			RETURN @@IDENTITY
		END
		ELSE
		BEGIN
			UPDATE MSSTuningQuerySets SET Name = @Name WHERE Id = @QuerySetId AND ModelId = @ModelId AND OwnerId = @OwnerId
			COMMIT TRANSACTION
			RETURN @QuerySetId
		END        
    END    
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddTuningQuery' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddTuningQuery
GO
CREATE PROCEDURE dbo.proc_MSS_AddTuningQuery
@UserQuery NVARCHAR(256),
@QuerySetId INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT; SET @RetVal = 0
	DECLARE @QuerySetIDResult INT
	DECLARE @QueryIDResult INT
	DECLARE @QueryMapResult INT
    BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	SELECT @QuerySetIDResult = @QuerySetId FROM MSSTuningQuerySets WHERE Id = @QuerySetId AND OwnerId = @OwnerId
	IF @QuerySetIDResult IS NULL
		SELECT @RetVal = -1
	ELSE
	BEGIN
		SELECT @QueryIDResult = QueryId FROM MSSTuningQueries WHERE UserQuery = @UserQuery AND OwnerId  = @OwnerId 
		IF @QueryIDResult IS NULL
		BEGIN
			INSERT INTO MSSTuningQueries ([UserQuery], [OwnerId]) VALUES (@UserQuery, @OwnerId)
			SELECT @QueryIDResult = QueryId FROM MSSTuningQueries WHERE UserQuery = @UserQuery AND OwnerId  = @OwnerId 
		END		
		SELECT @QueryMapResult = QuerySetId FROM MSSTuningQueryMaps 
			WHERE QuerySetId = @QuerySetId AND QueryId = @QueryIDResult AND OwnerId  = @OwnerId 
		IF @QueryMapResult IS NULL
		BEGIN
			INSERT INTO MSSTuningQueryMaps ([QuerySetId], [QueryId], [OwnerId]) VALUES(@QuerySetId, @QueryIDResult, @OwnerId)
		END
		SELECT @RetVal = @@ERROR
		IF @RetVal = 0
			SELECT @RetVal = @QueryIDResult
		ELSE
			SELECT @RetVal = -1
	END
    COMMIT TRANSACTION
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetTuningQuery' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetTuningQuery
GO
CREATE PROCEDURE dbo.proc_MSS_GetTuningQuery
@QueryId INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
        RETURN
    SELECT MSSTuningQueries.OwnerId, QuerySetId, UserQuery FROM MSSTuningQueries
	    JOIN MSSTuningQueryMaps ON MSSTuningQueryMaps.QueryId = MSSTuningQueries.QueryId AND MSSTuningQueries.OwnerId = MSSTuningQueryMaps.OwnerId
	    WHERE MSSTuningQueries.QueryId = @QueryId AND MSSTuningQueries.OwnerId  = @OwnerId 
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteTuningQuery' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteTuningQuery
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteTuningQuery
@UserQuery NVARCHAR(256),
@QuerySetId INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT; SET @RetVal = 0
	DECLARE @QuerySetIDResult INT
	DECLARE @QueryIDResult INT
    BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	SELECT @QuerySetIDResult = @QuerySetId FROM MSSTuningQuerySets WHERE Id = @QuerySetId AND OwnerId  = @OwnerId 
	IF @QuerySetIDResult IS NULL
    BEGIN 
		SELECT @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	ELSE
	BEGIN		
		SELECT @QueryIDResult = MSSTuningQueryMaps.QueryId FROM MSSTuningQueryMaps 
			JOIN MSSTuningQueries ON MSSTuningQueries.QueryId = MSSTuningQueryMaps.QueryId AND MSSTuningQueries.OwnerId = MSSTuningQueryMaps.OwnerId
			WHERE QuerySetId = @QuerySetId AND MSSTuningQueries.UserQuery = @UserQuery AND MSSTuningQueries.OwnerId = @OwnerId
		IF @QueryIDResult IS NULL
        BEGIN 
			SELECT @RetVal = -1
            ROLLBACK TRANSACTION
            RETURN @RetVal
        END
		ELSE
		BEGIN
			DELETE FROM MSSTuningQueryContextValues
				WHERE QueryId = @QueryIDResult AND OwnerId  = @OwnerId 
			DELETE FROM MSSTuningQueryMaps 
				WHERE QuerySetId = @QuerySetId AND QueryId = @QueryIDResult AND OwnerId  = @OwnerId 
			SELECT @RetVal = @@ERROR
            IF NOT EXISTS (SELECT 1 FROM MSSTuningQueryMaps WHERE QueryId = @QueryIDResult)
            BEGIN
                DELETE MSSTuningJudgements WHERE QueryId = @QueryIDResult AND OwnerId  = @OwnerId 
                DELETE MSSTuningEvaluations WHERE QueryId = @QueryIDResult AND OwnerId  = @OwnerId 
                DELETE MSSTuningQueries WHERE QueryId = @QueryIDResult AND OwnerId  = @OwnerId 
            END
			IF @RetVal <> 0
            BEGIN 
				SET @RetVal = -1
                ROLLBACK TRANSACTION
                RETURN @RetVal
            END
		END		
	END
    COMMIT TRANSACTION
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteTuningQuerySet' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteTuningQuerySet
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteTuningQuerySet
@QuerySetId INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    BEGIN TRANSACTION
	DECLARE @RetVal INT
	SET @RetVal = 0
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	DELETE FROM MSSTuningQuerySets WHERE Id = @QuerySetId AND OwnerId  = @OwnerId 
	IF @@ROWCOUNT = 0
	BEGIN
		SELECT @RetVal = -1
	END
	ELSE
	BEGIN		
        DELETE MSSTuningQueryMaps FROM MSSTuningQueryMaps WHERE QuerySetId = @QuerySetId AND OwnerId  = @OwnerId 
		EXEC proc_MSS_DeleteStaleQueries @TenantId, @SiteId,  @WebId, @FarmId
    END
    COMMIT TRANSACTION
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueriesInTuningQuerySet' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueriesInTuningQuerySet
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueriesInTuningQuerySet
@QuerySetId INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
        RETURN
    SELECT q.QueryId, q.UserQuery, q.OwnerId FROM MSSTuningQueries q
	    JOIN MSSTuningQueryMaps m ON m.QueryId = q.QueryId AND q.OwnerId = m.OwnerId
	    WHERE m.QuerySetId = @QuerySetId AND q.OwnerId = @OwnerId
	    ORDER BY q.QueryId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddTuningDocument' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddTuningDocument
GO
CREATE PROCEDURE dbo.proc_MSS_AddTuningDocument
@Url NVARCHAR(512),
@UrlHash INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT; SET @RetVal = 0
    BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	DECLARE @DocIDResult INT
	SELECT @DocIDResult = DocId FROM MSSTuningDocuments
	WHERE ((Url = @Url) AND (UrlHash = @UrlHash) AND (OwnerId = @OwnerId))
	IF @DocIDResult IS NULL
	BEGIN
		INSERT INTO MSSTuningDocuments ([Url], [UrlHash], [OwnerId]) VALUES (@Url, @UrlHash, @OwnerId)
		SELECT @DocIDResult = DocId FROM MSSTuningDocuments
		WHERE Url = @Url AND UrlHash = @UrlHash AND OwnerId = @OwnerId
		SELECT @RetVal = @@ERROR
		IF @RetVal = 0
			SELECT @RetVal = @DocIDResult
		ELSE
        BEGIN 
			SELECT @RetVal = -1
            ROLLBACK TRANSACTION
            RETURN @RetVal
        END
	END
	ELSE
		SELECT @RetVal = @DocIDResult
    COMMIT TRANSACTION
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetTuningDocument' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetTuningDocument
GO
CREATE PROCEDURE dbo.proc_MSS_GetTuningDocument
@DocId INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
        RETURN
    SELECT OwnerId, DocId, Url, UrlHash FROM MSSTuningDocuments
	    WHERE MSSTuningDocuments.DocId = @DocId AND OwnerId = @OwnerId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetJudgementsForTuningQuery' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetJudgementsForTuningQuery
GO
CREATE PROCEDURE dbo.proc_MSS_GetJudgementsForTuningQuery
@QueryId INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
        RETURN
	SELECT QueryId, MSSTuningDocuments.DocId, Url, LabelId, MSSTuningJudgements.OwnerId
	FROM MSSTuningJudgements
	JOIN MSSTuningDocuments ON MSSTuningDocuments.DocId = MSSTuningJudgements.DocId AND MSSTuningDocuments.OwnerId = MSSTuningJudgements.OwnerId
	WHERE QueryId = @QueryId AND MSSTuningDocuments.OwnerId = @OwnerId
	ORDER BY DocId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetJudgementsForQuery' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetJudgementsForQuery
GO
CREATE PROCEDURE dbo.proc_MSS_GetJudgementsForQuery
@Query NVARCHAR(256),
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @QueryIDResult INT
    DECLARE @OwnerId UNIQUEIDENTIFIER
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
	IF @OwnerId IS NULL
        RETURN
	SELECT @QueryIDResult = QueryId FROM MSSTuningQueries		
	WHERE UserQuery = @Query AND OwnerId = @OwnerId
	EXEC proc_MSS_GetJudgementsForTuningQuery @QueryIDResult, @TenantId, @SiteId, @WebId, @FarmId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddJudgement' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddJudgement
GO
CREATE PROCEDURE dbo.proc_MSS_AddJudgement
@Query NVARCHAR(256),
@Url NVARCHAR(512),
@UrlHash INT,
@LabelId SMALLINT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @QueryIDResult INT
	DECLARE @DocIDResult INT
	DECLARE @RetVal INT; SET @RetVal = 0
    BEGIN TRANSACTION
	DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	EXEC @DocIDResult = proc_MSS_AddTuningDocument @Url, @UrlHash, @TenantId, @SiteId, @WebId, @FarmId
	IF (@DocIDResult = -1)
	BEGIN
		ROLLBACK TRANSACTION
		RETURN @RetVal
	END
	ELSE
	BEGIN
		SELECT @QueryIDResult = QueryId FROM MSSTuningQueries		
			WHERE UserQuery = @Query AND OwnerId = @OwnerId
		IF @QueryIDResult IS NULL
		BEGIN
			INSERT INTO MSSTuningQueries ([UserQuery], [OwnerId]) VALUES (@Query, @OwnerId)
			SELECT @QueryIDResult = QueryId FROM MSSTuningQueries WHERE UserQuery = @Query AND OwnerId = @OwnerId
			SELECT @RetVal = @@ERROR
		END
		IF ((@QueryIDResult IS NOT NULL) AND (@QueryIDResult <> -1) AND (@RetVal = 0))
		BEGIN
			EXEC @RetVal = proc_MSS_AddTuningJudgement @QueryIDResult, @DocIDResult, @LabelId, @TenantId, @SiteId, @WebId, @FarmId
			IF @RetVal = 0
				COMMIT TRANSACTION			
		END
		ELSE
		BEGIN
			ROLLBACK TRANSACTION
			SET @RetVal = -1
			RETURN @RetVal
		END
	END
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddTuningJudgement' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddTuningJudgement
GO
CREATE PROCEDURE dbo.proc_MSS_AddTuningJudgement
@QueryId INT,
@DocId INT,
@LabelId SMALLINT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @QueryIdResult INT;
	DECLARE @DocIdResult INT;
	DECLARE @LabelIDResult INT;
	DECLARE @RetVal INT; SET @RetVal = -1
    BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	SELECT @QueryIdResult=QueryId FROM MSSTuningQueries WHERE QueryId = @QueryId AND OwnerId = @OwnerId
	SELECT @DocIdResult=DocId FROM MSSTuningDocuments WHERE DocId = @DocId AND OwnerId = @OwnerId
	IF ((@QueryIdResult IS NOT NULL) AND (@DocIdResult IS NOT NULL))
	BEGIN
		SELECT @LabelIDResult = LabelId FROM MSSTuningJudgements
		WHERE ((QueryId = @QueryId) AND (DocId = @DocId) AND (OwnerId = @OwnerId))
		IF @LabelIDResult IS NULL
			INSERT INTO MSSTuningJudgements ([QueryId], [DocId], [LabelId], [OwnerId])
			VALUES (@QueryId, @DocId, @LabelId, @OwnerId)
		ELSE		
			UPDATE MSSTuningJudgements
			SET LabelId = @LabelId
			WHERE ((QueryId = @QueryId) AND (DocId = @DocId) AND (OwnerId = @OwnerId))
		SELECT @RetVal = 0
	END
    COMMIT TRANSACTION
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddTuningEvaluation' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddTuningEvaluation
GO
CREATE PROCEDURE dbo.proc_MSS_AddTuningEvaluation
@QueryId INT,
@ModelId UNIQUEIDENTIFIER,
@MetricId INT,
@Value FLOAT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @ModelIdResult UNIQUEIDENTIFIER;
	DECLARE @QueryIdResult INT;
	DECLARE @RetVal INT; SET @RetVal = -1
	DECLARE @ValueResult FLOAT;
    BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	SELECT @ModelIdResult=ModelId FROM MSSTuningRankingModels WHERE ModelId = @ModelId
	SELECT @QueryIdResult=QueryId FROM MSSTuningQueries WHERE QueryId = @QueryId AND OwnerId = @OwnerId
	IF ((@ModelIdResult IS NOT NULL) AND (@QueryIdResult IS NOT NULL))
	BEGIN
		SELECT @ValueResult = Value FROM MSSTuningEvaluations
		WHERE ((QueryId = @QueryId) AND (ModelId = @ModelId) AND (MetricId = @MetricId) AND (OwnerId = @OwnerId))
		IF @ValueResult IS NULL	
			INSERT INTO MSSTuningEvaluations (QueryId, ModelId, MetricId, Value, [OwnerId])
			VALUES (@QueryId, @ModelId, @MetricId, @Value, @OwnerId)
		ELSE
			UPDATE MSSTuningEvaluations
			SET Value = @Value
			WHERE ((QueryId = @QueryId) AND (ModelId = @ModelId) AND (MetricId = @MetricId) AND (OwnerId = @OwnerId))
		SELECT @RetVal = 0
	END
    COMMIT TRANSACTION
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetTuningEvaluations' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetTuningEvaluations
GO
CREATE PROCEDURE dbo.proc_MSS_GetTuningEvaluations
@ModelId UNIQUEIDENTIFIER,
@QuerySetId INT,
@MetricId INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
        RETURN
	SELECT MSSTuningQueryMaps.QueryId, Value FROM MSSTuningEvaluations
		JOIN MSSTuningQueryMaps ON MSSTuningQueryMaps.QueryId = MSSTuningEvaluations.QueryId AND 
                                   MSSTuningQueryMaps.OwnerId = MSSTuningEvaluations.OwnerId
	WHERE ((MSSTuningQueryMaps.QuerySetId = @QuerySetId) AND (ModelId = @ModelId) AND 
           (MetricId = @MetricId) AND (MSSTuningQueryMaps.OwnerId = @OwnerId))
	ORDER BY MSSTuningQueryMaps.QueryId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddTuningEvaluationRun' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddTuningEvaluationRun
GO
CREATE PROCEDURE dbo.proc_MSS_AddTuningEvaluationRun
@ModelId UNIQUEIDENTIFIER,
@QuerySetId INT,
@MetricId INT,
@Value FLOAT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @ModelIdResult UNIQUEIDENTIFIER;
	DECLARE @ValueResult FLOAT;
	DECLARE @RetVal INT; SET @RetVal = -1
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	SELECT @ModelIdResult=ModelId FROM MSSTuningRankingModels WHERE ModelId = @ModelId
	IF (@ModelIdResult IS NOT NULL)
	BEGIN
		SELECT @ValueResult = Value FROM MSSTuningEvaluationRuns
		WHERE ((ModelId = @ModelId) AND (QuerySetId = @QuerySetId) AND (MetricId = @MetricId) AND (OwnerId = @OwnerId))
		IF @ValueResult IS NULL
			INSERT INTO MSSTuningEvaluationRuns (ModelId, QuerySetId, MetricId, Value, OwnerId)
			VALUES (@ModelId, @QuerySetId, @MetricId, @Value, @OwnerId)
		ELSE
			UPDATE MSSTuningEvaluationRuns
			SET Value = @Value
			WHERE ((ModelId = @ModelId) AND (QuerySetId = @QuerySetId) AND (MetricId = @MetricId) AND (OwnerId = @OwnerId))
		SELECT @RetVal = 0
	END
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetTuningEvaluationRuns' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetTuningEvaluationRuns
GO
CREATE PROCEDURE dbo.proc_MSS_GetTuningEvaluationRuns
@ModelId UNIQUEIDENTIFIER,
@MetricId INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
        RETURN
	SELECT QuerySetId, Value FROM MSSTuningEvaluationRuns
	WHERE ((ModelId = @ModelId) AND (MetricId = @MetricId) AND (OwnerId = @OwnerId))
	ORDER BY QuerySetId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetAllTuningFeatures' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetAllTuningFeatures
GO
CREATE PROCEDURE dbo.proc_MSS_GetAllTuningFeatures
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL    
        RETURN
	SELECT FeatureId, Name, IsStatic, PID, [Default] 
	FROM MSSTuningFeatures
    WHERE OwnerId = @OwnerId
	ORDER BY FeatureId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetTuningFeature' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetTuningFeature
GO 
CREATE PROCEDURE dbo.proc_MSS_SetTuningFeature
@FeatureName NVARCHAR(128),
@IsStatic BIT,
@PID INT,
@DefaultValue FLOAT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT;
	SET @RetVal = -1;
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	DECLARE @IsStaticResult BIT;
	DECLARE @PIDResult INT;
	DECLARE @DefaultValueResult FLOAT;
	BEGIN TRANSACTION
	DECLARE @FeatureIDResult INT;
	SELECT @FeatureIDResult = FeatureId 
	FROM MSSTuningFeatures
	WHERE Name = @FeatureName AND OwnerId = @OwnerId;
	IF @FeatureIDResult IS NULL
	BEGIN
		INSERT INTO MSSTuningFeatures([Name], [IsStatic], [PID], [Default], [OwnerId])
		VALUES (@FeatureName, @IsStatic, @PID, @DefaultValue, @OwnerId)
		COMMIT TRANSACTION
		SELECT @RetVal = @@IDENTITY
	END
	ELSE
	BEGIN
		SELECT @IsStaticResult=IsStatic,
			   @PIDResult=PID,
			   @DefaultValueResult=[Default]
		FROM MSSTuningFeatures
		WHERE FeatureId = @FeatureIDResult AND OwnerId = @OwnerId
		IF ((@IsStaticResult<>@IsStatic) or (@PIDResult<>@PID) )		
		BEGIN
			ROLLBACK TRANSACTION
			RETURN @RetVal
		END
		ELSE
		BEGIN
			COMMIT TRANSACTION
			SELECT @RetVal = @FeatureIDResult
		END
	END
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetStaticFeaturesForTuningDoc' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetStaticFeaturesForTuningDoc
GO
CREATE PROCEDURE dbo.proc_MSS_GetStaticFeaturesForTuningDoc
@DocId INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
        RETURN
	SELECT f.FeatureId, sf.Value
	FROM MSSTuningFeatures f
		JOIN MSSTuningStaticFeatures sf ON sf.FeatureId = f.FeatureId AND sf.OwnerId = f.OwnerId
	WHERE sf.DocId = @DocId AND f.IsStatic = 1 AND f.OwnerId = @OwnerId
	ORDER BY f.FeatureId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetDynamicFeaturesForTuningQDoc' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetDynamicFeaturesForTuningQDoc
GO
CREATE PROCEDURE dbo.proc_MSS_GetDynamicFeaturesForTuningQDoc
@QueryId INT,
@DocId INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
        RETURN
	SELECT f.FeatureId, df.Value
	FROM MSSTuningFeatures f
		JOIN MSSTuningDynamicFeatures df ON df.FeatureId = f.FeatureId AND df.OwnerId = f.OwnerId
	WHERE df.QueryId = @QueryId AND df.DocId = @DocId AND f.IsStatic = 0 AND f.OwnerId = @OwnerId
	ORDER BY f.FeatureId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddStaticFeatureForTuningDocument' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddStaticFeatureForTuningDocument
GO
CREATE PROCEDURE dbo.proc_MSS_AddStaticFeatureForTuningDocument
@DocId INT,
@FeatureId INT,
@Value FLOAT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT;
	SET @RetVal = -1;
	BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	DECLARE @FeatureIDResult INT;
	SELECT @FeatureIDResult = FeatureId 
	FROM MSSTuningFeatures
	WHERE FeatureId = @FeatureId AND IsStatic = 1 AND OwnerId = @OwnerId;
	IF @FeatureIDResult IS NULL
	BEGIN
		ROLLBACK TRANSACTION	
		RETURN @RetVal		
	END
	ELSE
	BEGIN	
		DECLARE @DocIDResult INT;
		SELECT @DocIDResult = DocId 
		FROM MSSTuningDocuments
		WHERE DocId = @DocId AND OwnerId = @OwnerId;
		IF @DocIDResult IS NULL
		BEGIN
			ROLLBACK TRANSACTION
			RETURN @RetVal			
		END
		ELSE
		BEGIN
			IF EXISTS (SELECT * FROM MSSTuningStaticFeatures WHERE ((DocId=@DocId) AND (FeatureId=@FeatureId) AND (OwnerId=@OwnerId)))
				UPDATE MSSTuningStaticFeatures SET Value = (CASE WHEN Value > @Value THEN Value ELSE @Value END)	
					WHERE ((DocId=@DocId) AND (FeatureId=@FeatureId) AND (OwnerId=@OwnerId))
			ELSE
				INSERT INTO MSSTuningStaticFeatures ([DocId], [FeatureId], [Value], [OwnerId]) VALUES (@DocId, @FeatureId, @Value, @OwnerId)
			SELECT @RetVal = @@ERROR
			IF @RetVal = 0
				COMMIT TRANSACTION
			ELSE
			BEGIN
				ROLLBACK TRANSACTION
				SET @RetVal = -1
				RETURN @RetVal
			END
		END
	END
    RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddDynamicFeatureForTuningQDoc' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddDynamicFeatureForTuningQDoc
GO
CREATE PROCEDURE dbo.proc_MSS_AddDynamicFeatureForTuningQDoc
@QueryId INT,
@DocId INT,
@FeatureId INT,
@Value FLOAT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT;
	SET @RetVal = -1;
	BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	DECLARE @FeatureIDResult INT;
	SELECT @FeatureIDResult = FeatureId 
	FROM MSSTuningFeatures
	WHERE FeatureId = @FeatureId AND IsStatic = 0 AND OwnerId = @OwnerId;
	IF @FeatureIDResult IS NULL
	BEGIN
		ROLLBACK TRANSACTION
		RETURN @RetVal			
	END
	ELSE
	BEGIN	
		DECLARE @DocIDResult INT;
		SELECT @DocIDResult = DocId 
		FROM MSSTuningDocuments
		WHERE DocId = @DocId AND OwnerId = @OwnerId;
		IF @DocIDResult IS NULL
		BEGIN
			ROLLBACK TRANSACTION	
			RETURN @RetVal		
		END
		ELSE
		BEGIN
			DECLARE @QueryIDResult INT;
			SELECT @QueryIDResult = QueryId 
			FROM MSSTuningQueries
			WHERE QueryId = @QueryId AND OwnerId = @OwnerId;
			IF @QueryIDResult IS NULL
			BEGIN
				ROLLBACK TRANSACTION	
				RETURN @RetVal		
			END
			ELSE
			BEGIN
				IF EXISTS (SELECT * FROM MSSTuningDynamicFeatures 
						   WHERE ((QueryId=@QueryId) AND (DocId=@DocId) AND (FeatureId=@FeatureId) AND (OwnerId=@OwnerId)))
					UPDATE MSSTuningDynamicFeatures SET Value = (CASE WHEN Value > @Value THEN Value ELSE @Value END)
						   WHERE ((QueryId=@QueryId) AND (DocId=@DocId) AND (FeatureId=@FeatureId) AND (OwnerId=@OwnerId))
				ELSE
					INSERT INTO MSSTuningDynamicFeatures ([QueryId], [DocId], [FeatureId], [Value], [OwnerId]) 
							VALUES (@QueryId, @DocId, @FeatureId, @Value, @OwnerId)
				SELECT @RetVal = @@ERROR
				IF @RetVal = 0
					COMMIT TRANSACTION
				ELSE
				BEGIN
					ROLLBACK TRANSACTION
					SET @RetVal = -1
					RETURN @RetVal
				END
			END
		END
	END
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_TuningToolCleanup' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_TuningToolCleanup
GO
CREATE PROCEDURE dbo.proc_MSS_TuningToolCleanup
@CleanupInterval INT
AS
	DECLARE @RetVal INT;
	SET @RetVal = 0;
	BEGIN TRANSACTION
    DECLARE @Today DATETIME;
	SET @Today = DATEADD(d, 0, DATEDIFF(d, 0, GETDATE()))
	DECLARE @EraStart DATETIME;
	SET @EraStart = DATEADD(DAY, -@CleanupInterval, @Today)
	DECLARE @InternalModelsToDelete table (ModelId UNIQUEIDENTIFIER)
	DECLARE @ModelsToDelete table (ModelId UNIQUEIDENTIFIER)
	INSERT INTO @InternalModelsToDelete
	SELECT DISTINCT ModelId FROM
	(SELECT tm.InternalModelId AS ModelId FROM MSSTuningRankingModels tm
		JOIN MSSRankingModels rm ON rm.ModelId = tm.InternalModelId
		WHERE ((rm.IsBuiltIn = 0) AND (rm.LastModified < @EraStart) AND tm.IsDraftModel = 1)
	UNION
		SELECT InternalModelId AS ModelId FROM MSSTuningRankingModels
		WHERE OwnerId NOT IN (SELECT Id FROM MSSOwners)
	UNION
		SELECT InternalModelId AS ModelId FROM MSSTuningRankingModels
		WHERE ((InternalModelId NOT IN (SELECT ModelId FROM MSSRankingModels)) OR
			   (BaseModelId NOT IN (SELECT ModelId FROM MSSTuningRankingModels)))
	) AS InternalModelsToDelete
	DELETE FROM MSSTuningRankingModels
	WHERE InternalModelId in (SELECT ModelId FROM @InternalModelsToDelete)
	DELETE FROM MSSRankingModels
    WHERE ((IsBuiltIn = 0) AND
              (ModelId in (SELECT ModelId FROM @InternalModelsToDelete)))
	DELETE FROM MSSTuningQuerySets
	WHERE ModelId NOT IN (SELECT ModelId FROM MSSTuningRankingModels)
	DELETE FROM MSSTuningQueryMaps
	WHERE ((QueryId NOT IN (SELECT QueryId FROM MSSTuningQueries)) OR
			(QuerySetId NOT IN (SELECT Id FROM MSSTuningQuerySets)))
	DELETE FROM MSSTuningJudgements
	WHERE  ((QueryId NOT IN (SELECT QueryId FROM MSSTuningQueries)) OR
			(DocId NOT IN (SELECT DocId FROM MSSTuningDocuments)))
	DELETE FROM MSSTuningEvaluations
	WHERE ((QueryId NOT IN (SELECT QueryId FROM MSSTuningQueries)) OR
			(ModelId NOT IN (SELECT ModelId FROM MSSRankingModels)))
	DELETE FROM MSSTuningEvaluationRuns
	WHERE ((QuerySetId NOT IN (SELECT Id FROM MSSTuningQuerySets)) OR
			(ModelId NOT IN (SELECT ModelId FROM MSSRankingModels)))
	DELETE FROM MSSTuningDynamicFeatures
	WHERE FeatureId NOT IN (SELECT FeatureId FROM MSSTuningFeatures)
	DELETE FROM MSSTuningStaticFeatures
	WHERE FeatureId NOT IN (SELECT FeatureId FROM MSSTuningFeatures)
	DELETE FROM MSSTuningQueryContextValues 
	WHERE QueryId NOT IN (SELECT DISTINCT QueryId FROM MSSTuningQueries)
	SELECT @RetVal = @@ERROR
	IF @RetVal = 0
		COMMIT TRANSACTION
	ELSE
	BEGIN
		ROLLBACK TRANSACTION
		SET @RetVal = -1
		RETURN @RetVal
	END
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetClickedUrlsForHeadQueries' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetClickedUrlsForHeadQueries
GO
CREATE PROCEDURE dbo.proc_MSS_GetClickedUrlsForHeadQueries
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@SourceId UNIQUEIDENTIFIER
AS
    SELECT qpq.QueryString as UserQuery, qu.url as Url, qpr.ClickCount as ClickCount
	FROM MSSQLogPersonalQueries qpq
		JOIN MSSQLogOwner qo ON qo.OwnerId = qpq.OwnerId
		JOIN MSSQLogPersonalResults qpr ON qpr.QueryId = qpq.QueryId
		JOIN MSSQLogUrl qu ON qu.urlId = qpr.ClickedUrlId
	WHERE ((qo.TenantId = @TenantId) AND (qo.SiteId = @SiteId) AND
		   (qo.WebId = @WebId) AND (qo.SourceId = @SourceId))
	ORDER BY QueryString, ClickCount
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetContextValuesForTuningQuery' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetContextValuesForTuningQuery
GO
CREATE PROCEDURE dbo.proc_MSS_GetContextValuesForTuningQuery
@QueryId INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
        RETURN
	SELECT Name AS ContextName, Value as ContextValue 
	FROM MSSTuningQueryContextValues
		JOIN MSSTuningQueryContexts ON MSSTuningQueryContexts.Id = MSSTuningQueryContextValues.ContextId
	WHERE MSSTuningQueryContextValues.QueryId = @QueryId AND MSSTuningQueryContextValues.OwnerId = @OwnerId
	ORDER BY MSSTuningQueryContextValues.ContextId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetTuningQueryContextId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetTuningQueryContextId
GO
CREATE PROCEDURE dbo.proc_MSS_GetTuningQueryContextId
@ContextName NVARCHAR(256)
AS
	DECLARE @ContextId INT
    BEGIN TRANSACTION
	SELECT @ContextId = Id FROM MSSTuningQueryContexts
		WHERE Name = @ContextName
	IF @ContextId IS NULL
	BEGIN
		INSERT INTO MSSTuningQueryContexts ([Name])  VALUES ( @ContextName )
		SELECT @ContextId = Id FROM MSSTuningQueryContexts
			WHERE Name = @ContextName
	END
    COMMIT TRANSACTION
	RETURN @ContextId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_WriteTuningQueryContextValue' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_WriteTuningQueryContextValue
GO
CREATE PROCEDURE dbo.proc_MSS_WriteTuningQueryContextValue
@QueryId INT,
@ContextId INT,
@ContextValue NVARCHAR(256),
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT;
	SET @RetVal = 0;
	BEGIN TRANSACTION
    DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	DECLARE @QueryIDResult INT;
	DECLARE @ContextIDResult INT;
	DECLARE @ContextValueResult NVARCHAR(256);
	SELECT @QueryIDResult = QueryId FROM MSSTuningQueries WHERE QueryId = @QueryId AND OwnerId = @OwnerId;
	IF @QueryIDResult IS NULL
	BEGIN
        SET @RetVal = -1
		ROLLBACK TRANSACTION	
		RETURN @RetVal		
	END
	ELSE
	BEGIN
		SELECT @ContextIDResult = Id FROM MSSTuningQueryContexts WHERE Id = @ContextId;
		IF @ContextIDResult IS NULL
		BEGIN
			ROLLBACK TRANSACTION	
			RETURN @RetVal		
		END
		ELSE
		BEGIN
			SELECT @ContextValueResult = Value FROM MSSTuningQueryContextValues 
			WHERE QueryId = @QueryId AND ContextId = @ContextId AND OwnerId = @OwnerId
			IF @ContextValueResult IS NULL
			BEGIN
				INSERT INTO MSSTuningQueryContextValues ( [QueryId], [ContextId], [Value], [OwnerId] )
				VALUES ( @QueryId, @ContextId, @ContextValue, @OwnerId )
			END
			ELSE
			BEGIN
				UPDATE MSSTuningQueryContextValues SET Value = @ContextValue
				WHERE QueryId = @QueryId AND ContextId = @ContextId AND OwnerId = @OwnerId
			END
			SELECT @RetVal = @@ERROR
			IF @RetVal = 0
				COMMIT TRANSACTION
			ELSE
			BEGIN
				ROLLBACK TRANSACTION
				SET @RetVal = -1
				RETURN @RetVal
			END
		END
	END
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_BeginTuningSession' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_BeginTuningSession
GO
CREATE PROCEDURE dbo.proc_MSS_BeginTuningSession
@DraftModelId UNIQUEIDENTIFIER,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT;
	SET @RetVal = 0;
	BEGIN TRANSACTION
	DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	IF NOT EXISTS (SELECT 1 FROM MSSRankingModels
                    JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
                    WHERE MSSTuningRankingModels.OwnerId = @OwnerId AND 
                          MSSTuningRankingModels.ModelId = @DraftModelId AND IsDraftModel = 1) 
    BEGIN
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	DECLARE @CurrSessionId INT;
	SELECT @CurrSessionId = SessionId FROM MSSTuningRankingModels 
	WHERE OwnerId = @OwnerId AND ModelId = @DraftModelId
	INSERT INTO MSSTuningSessions DEFAULT VALUES
	SELECT @RetVal = SCOPE_IDENTITY();
	UPDATE MSSTuningRankingModels
    SET
        SessionId = @RetVal        
    WHERE ModelId = @DraftModelId
	IF (@CurrSessionId IS NOT NULL)
		SET @RetVal = -10011        
	COMMIT TRANSACTION
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_VerifyTuningSession' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_VerifyTuningSession
GO
CREATE PROCEDURE dbo.proc_MSS_VerifyTuningSession
@DraftModelId UNIQUEIDENTIFIER,
@SessionId INT,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT;
	SET @RetVal = 0;
	DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        SET @RetVal = -1
        RETURN @RetVal
    END
	IF NOT EXISTS (SELECT 1 FROM MSSRankingModels
                    JOIN MSSTuningRankingModels ON MSSTuningRankingModels.InternalModelId = MSSRankingModels.ModelId
                    WHERE MSSTuningRankingModels.OwnerId = @OwnerId AND 
                          MSSTuningRankingModels.ModelId = @DraftModelId AND IsDraftModel = 1) 
    BEGIN
        SET @RetVal = -1
        RETURN @RetVal
    END
	DECLARE @CurrSessionId INT;
	SELECT @CurrSessionId = SessionId FROM MSSTuningRankingModels 
	WHERE OwnerId = @OwnerId AND ModelId = @DraftModelId
	IF ((@CurrSessionId IS NULL) OR (@CurrSessionId <> @SessionId))
		SET @RetVal = -1
	ELSE
		SET @RetVal = 0
	RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddFeatureVectorForQDoc' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddFeatureVectorForQDoc
GO
IF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSTuningFeatureSetType') DROP TYPE dbo.MSSTuningFeatureSetType
GO
IF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSTuningFeatureSetType') CREATE TYPE dbo.MSSTuningFeatureSetType AS TABLE
(
  [FeatureId] [INT] NOT NULL,  
  [Value] [FLOAT] NOT NULL  
)
GO
CREATE PROCEDURE dbo.proc_MSS_AddFeatureVectorForQDoc
@QueryId INT,
@DocId INT,
@StaticFtrs MSSTuningFeatureSetType READONLY,
@DynamicFtrs MSSTuningFeatureSetType READONLY,
@TenantId UNIQUEIDENTIFIER,
@SiteId UNIQUEIDENTIFIER,
@WebId UNIQUEIDENTIFIER,
@FarmId UNIQUEIDENTIFIER
AS
	DECLARE @RetVal INT;
	SET @RetVal = -1;
	BEGIN TRANSACTION
	DECLARE @OwnerId UNIQUEIDENTIFIER 
    EXEC proc_MSS_FindOrCreateOwner @FarmId, @TenantId, @SiteId, @WebId, 0, @OwnerId OUTPUT
    IF @OwnerId IS NULL
    BEGIN 
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
	DECLARE @DocIDResult INT;
	SELECT @DocIDResult = DocId 
	FROM MSSTuningDocuments
	WHERE DocId = @DocId AND OwnerId = @OwnerId;
	IF @DocIDResult IS NULL
	BEGIN
		ROLLBACK TRANSACTION	
		RETURN @RetVal		
	END
	DECLARE @QueryIDResult INT;
	SELECT @QueryIDResult = QueryId 
	FROM MSSTuningQueries
	WHERE QueryId = @QueryId AND OwnerId = @OwnerId;
	IF @QueryIDResult IS NULL
	BEGIN
		ROLLBACK TRANSACTION	
		RETURN @RetVal		
	END
	DECLARE @NumInputStaticFeatures INT;
	SELECT @NumInputStaticFeatures = COUNT(DISTINCT FeatureId) FROM @StaticFtrs
	DECLARE @NumInputDynamicFeatures INT;
	SELECT @NumInputDynamicFeatures = COUNT(DISTINCT FeatureId) FROM @DynamicFtrs
	DECLARE @NumKnownInputStaticFeatures INT;
	SELECT @NumKnownInputStaticFeatures = COUNT(*) FROM @StaticFtrs sf 
		JOIN MSSTuningFeatures f on sf.FeatureId = f.FeatureId AND f.OwnerId = @OwnerId
	WHERE f.IsStatic = 1;
	DECLARE @NumKnownInputDynamicFeatures INT;
	SELECT @NumKnownInputDynamicFeatures = COUNT(*) FROM @DynamicFtrs df 
		JOIN MSSTuningFeatures f on df.FeatureId = f.FeatureId AND f.OwnerId = @OwnerId
	WHERE f.IsStatic = 0;
	IF ((@NumInputStaticFeatures <> @NumKnownInputStaticFeatures) OR (@NumInputDynamicFeatures <> @NumKnownInputDynamicFeatures))
	BEGIN
		ROLLBACK TRANSACTION	
		RETURN @RetVal		
	END
	MERGE MSSTuningStaticFeatures AS Target
	USING @StaticFtrs AS Source
	ON Target.DocId = @DocId AND Target.FeatureId = Source.FeatureId AND Target.OwnerId = @OwnerId
	WHEN MATCHED THEN
        UPDATE SET Value = (CASE WHEN Source.Value > Target.Value THEN Source.Value ELSE Target.Value END)	
	WHEN NOT MATCHED THEN
        INSERT ([DocId], [FeatureId], [Value], [OwnerId]) VALUES (@DocId, Source.FeatureId, Source.Value, @OwnerId);
	MERGE MSSTuningDynamicFeatures AS Target
	USING @DynamicFtrs AS Source
	ON Target.QueryId = @QueryId AND Target.DocId = @DocId AND Target.FeatureId = Source.FeatureId AND Target.OwnerId = @OwnerId
	WHEN MATCHED THEN
        UPDATE SET Value = (CASE WHEN Source.Value > Target.Value THEN Source.Value ELSE Target.Value END)			
	WHEN NOT MATCHED THEN
        INSERT ([QueryId], [DocId], [FeatureId], [Value], [OwnerId]) VALUES (@QueryId, @DocId, Source.FeatureId, Source.Value, @OwnerId);
	SELECT @RetVal = @@ERROR
    IF @RetVal = 0
    BEGIN
        COMMIT TRANSACTION
        RETURN @RetVal
    END
    ELSE
    BEGIN
        SET @RetVal = -1
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddLanguageResource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddLanguageResource
GO
CREATE PROCEDURE dbo.proc_MSS_AddLanguageResource
    @TenantId UNIQUEIDENTIFIER,
    @SiteId UNIQUEIDENTIFIER,
    @WebId UNIQUEIDENTIFIER,
    @SourceId UNIQUEIDENTIFIER,
    @Phrase  NVARCHAR(128),
    @Mapping NVARCHAR(128),
    @Type	 SMALLINT,
    @Locale  INT,
    @Author  NVARCHAR(256),
    @Created DATETIME
AS
BEGIN
    INSERT INTO MSSLanguageResources VALUES(@Phrase, @Mapping, @Type, @Locale, @Author, @Created, @TenantId, @SiteId, @WebId, @SourceId)
    UPDATE MSSLanguageResourceUSN SET UpdateSequenceNumber = UpdateSequenceNumber + 1	
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteLanguageResource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteLanguageResource
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteLanguageResource
    @TenantId UNIQUEIDENTIFIER,
    @SiteId UNIQUEIDENTIFIER,
    @WebId UNIQUEIDENTIFIER,
    @SourceId UNIQUEIDENTIFIER,
    @Phrase NVARCHAR(128),
    @Mapping NVARCHAR(128),
    @Type	SMALLINT,
    @Locale INT
AS
BEGIN
    DELETE MSSLanguageResources 
        WHERE Phrase = @Phrase AND [Type] = @Type AND Locale = @Locale AND Mapping = @Mapping AND 
            TenantId = @TenantId AND SiteId = @SiteId AND WebId = @WebId AND SourceId = @SourceId
        UPDATE MSSLanguageResourceUSN SET UpdateSequenceNumber = UpdateSequenceNumber + 1	
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetAllLanguagePhrases' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetAllLanguagePhrases
GO
CREATE PROCEDURE dbo.proc_MSS_GetAllLanguagePhrases
    @Type   SMALLINT,
    @Locale INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Phrase, Mapping, [Type], Locale, Author, Created, TenantId, SiteId, WebId, SourceId FROM MSSLanguageResources WHERE [Type] = @Type AND Locale = @Locale
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetLanguagePhrases' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetLanguagePhrases
GO
CREATE PROCEDURE dbo.proc_MSS_GetLanguagePhrases
    @TenantId UNIQUEIDENTIFIER,
    @SiteId UNIQUEIDENTIFIER,
    @WebId UNIQUEIDENTIFIER,
    @Type   SMALLINT,
    @Locale INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Phrase, Mapping, [Type], Locale, Author, Created, TenantId, SiteId, WebId, SourceId FROM MSSLanguageResources 
        WHERE [Type] = @Type AND Locale = @Locale
            AND TenantId = @TenantId
            AND SiteId = @SiteId
            AND WebId = @WebId
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetLanguageResources' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetLanguageResources
GO
CREATE PROCEDURE dbo.proc_MSS_GetLanguageResources
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DISTINCT Locale FROM MSSLanguageResources 
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetLanguageResourcesByLocaleAndType' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetLanguageResourcesByLocaleAndType
GO
CREATE PROCEDURE dbo.proc_MSS_GetLanguageResourcesByLocaleAndType
    @Locale INT,
    @Type   SMALLINT
AS
BEGIN
    SELECT Phrase, Mapping
    FROM MSSLanguageResources
    WHERE
        (Locale = @Locale OR Locale = (@Locale & 0x3ff)) AND
        [Type] = @Type AND
        Phrase IS NOT NULL AND
        Mapping IS NOT NULL AND
        TenantId = '00000000-0000-0000-0000-000000000000' AND
        SiteId = '00000000-0000-0000-0000-000000000000' AND
        WebId = '00000000-0000-0000-0000-000000000000' AND
        SourceId = '00000000-0000-0000-0000-000000000000' 
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetParameterizedLanguageResources' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetParameterizedLanguageResources
GO
CREATE PROCEDURE dbo.proc_MSS_GetParameterizedLanguageResources
    @Locale INT,
    @Type   SMALLINT,
    @TenantId UNIQUEIDENTIFIER = '00000000-0000-0000-0000-000000000000',
    @SiteId UNIQUEIDENTIFIER = '00000000-0000-0000-0000-000000000000',
    @WebId UNIQUEIDENTIFIER = '00000000-0000-0000-0000-000000000000',
    @SourceId UNIQUEIDENTIFIER = '00000000-0000-0000-0000-000000000000'
AS
BEGIN
    SELECT Phrase, Mapping
    FROM MSSLanguageResources
    WHERE
        ([Locale] = @Locale OR [Locale] = (@Locale & 0x3ff)) AND
        [Type] = @Type AND
        [Phrase] IS NOT NULL AND
        [Mapping] IS NOT NULL AND
        [TenantId] = @TenantId AND
        [SiteId] = @SiteId AND
        [WebId] = @WebId AND
        [SourceId] = @SourceId
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetLanguageResourceUSN' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetLanguageResourceUSN
GO
CREATE PROCEDURE dbo.proc_MSS_GetLanguageResourceUSN
AS
BEGIN
    SELECT UpdateSequenceNumber FROM MSSLanguageResourceUSN
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSpellingSuggestionAlwaysSuggestList' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSpellingSuggestionAlwaysSuggestList
GO
CREATE PROCEDURE dbo.proc_MSS_GetSpellingSuggestionAlwaysSuggestList
AS
BEGIN
    SELECT Phrase, Mapping FROM MSSLanguageResources WHERE Type = 8 AND 
        TenantId = '00000000-0000-0000-0000-000000000000' AND
        SiteId = '00000000-0000-0000-0000-000000000000' AND
        WebId = '00000000-0000-0000-0000-000000000000' AND
        SourceId = '00000000-0000-0000-0000-000000000000' 
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSpellingSuggestionBlockList' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSpellingSuggestionBlockList
GO
CREATE PROCEDURE dbo.proc_MSS_GetSpellingSuggestionBlockList
AS
BEGIN
    SELECT Phrase FROM MSSLanguageResources WHERE Type = 3 AND 
        TenantId = '00000000-0000-0000-0000-000000000000' AND
        SiteId = '00000000-0000-0000-0000-000000000000' AND
        WebId = '00000000-0000-0000-0000-000000000000' AND
        SourceId = '00000000-0000-0000-0000-000000000000' 
END
GO
SET NOCOUNT ON
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SaveCustomSensitiveTypeDefinition' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SaveCustomSensitiveTypeDefinition
GO
CREATE PROCEDURE dbo.proc_MSS_SaveCustomSensitiveTypeDefinition
(
    @TenantId UNIQUEIDENTIFIER,
    @RulePackagesFileId CHAR(96),
    @RulePackagesContent NVARCHAR(max),
    @ForceUpdate BIT
)
AS
BEGIN
    SET NOCOUNT ON
    DECLARE @ErrorCode INT = 0,
            @ErrorMsg VARCHAR(256) = NULL,
            @ActionTaken NVARCHAR(10) = NULL,
            @NewTenantId UNIQUEIDENTIFIER = NULL,
            @NewFileId CHAR(96),
            @NewContent NVARCHAR(max)
    DECLARE @OutputTempTable TABLE
    (
        ActionTaken NVARCHAR(10),
        NewTenantId UNIQUEIDENTIFIER,
        NewFileId CHAR(96),
        NewContent NVARCHAR(max)
    )
    IF (@TenantId IS NULL)
        BEGIN
            SET @ErrorCode = -1
            RAISERROR ('TenantId cannot be null', 16, 0)
            RETURN @ErrorCode
        END
    BEGIN TRANSACTION
        IF (@ForceUpdate = 1)
            BEGIN
                MERGE
                    INTO dbo.MSSTenantCustomClassification AS target
                    USING (SELECT @TenantId) AS source ([TenantId])
                    ON
                        (target.[TenantId] = source.[TenantId])
                    WHEN MATCHED THEN 
                        UPDATE SET
                            [RulePackagesFileId] = @RulePackagesFileId,
                            [RulePackagesContent] = @RulePackagesContent,
                            [RulePackagesLastUpdated] = GETUTCDATE()
                    WHEN NOT MATCHED THEN
                        INSERT ([TenantId], [RulePackagesFileId], [RulePackagesLastUpdated], [RulePackagesContent], [Disabled])
                        VALUES (@TenantId, @RulePackagesFileId, GETUTCDATE(), @RulePackagesContent, 0)
                    OUTPUT
                        $action, INSERTED.[TenantId], INSERTED.[RulePackagesFileId], INSERTED.[RulePackagesContent]
                    INTO @OutputTempTable;
            END
        ELSE
            BEGIN
                MERGE
                    INTO dbo.MSSTenantCustomClassification AS target
                    USING (SELECT @TenantId, @RulePackagesFileId) AS source ([TenantId], [RulePackagesFileId])
                    ON
                        (target.[TenantId] = source.[TenantId])
                    WHEN MATCHED AND target.[RulePackagesFileId] != source.[RulePackagesFileId] THEN 
                        UPDATE SET
                            [RulePackagesFileId] = @RulePackagesFileId,
                            [RulePackagesContent] = @RulePackagesContent,
                            [RulePackagesLastUpdated] = GETUTCDATE()
                    WHEN NOT MATCHED THEN
                        INSERT ([TenantId], [RulePackagesFileId], [RulePackagesLastUpdated], [RulePackagesContent], [Disabled])
                        VALUES (@TenantId, @RulePackagesFileId, GETUTCDATE(), @RulePackagesContent, 0)
                    OUTPUT
                        $action, INSERTED.[TenantId], INSERTED.[RulePackagesFileId], INSERTED.[RulePackagesContent]
                    INTO @OutputTempTable;
            END
        Select @ErrorCode = @@Error
        IF (@ErrorCode != 0)
            BEGIN
                SET @ErrorMsg = 'Save custom sensitive types definition for tenant ' + convert(nvarchar(50), @TenantId) + 
                                ' failed with error code ' + convert(nvarchar(12), @ErrorCode) + '.'
                GOTO CLEANUP
            END
        SELECT TOP 1 @ActionTaken = ActionTaken, @NewTenantId = NewTenantId, @NewFileId = NewFileId, @NewContent = NewContent
            FROM @OutputTempTable
        IF (@ActionTaken IS NOT NULL
            AND (@NewTenantId != @TenantId OR @NewFileId != @RulePackagesFileId OR @NewContent != @RulePackagesContent)
           )
            BEGIN
                SET @ErrorCode = -1
                SET @ErrorMsg = @ActionTaken + ' tenant ' + convert(nvarchar(50), @TenantId) + ' failed. The new values are not same as the input.'
                GOTO CLEANUP
            END
    COMMIT TRANSACTION
    RETURN @ErrorCode
CLEANUP:
    ROLLBACK TRANSACTION
    IF (@ErrorMsg IS NOT NULL)
        BEGIN
            RAISERROR (@ErrorMsg, 16, 0)
        END
    RETURN @ErrorCode
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteCustomSensitiveTypeDefinition' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteCustomSensitiveTypeDefinition
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteCustomSensitiveTypeDefinition
(
    @TenantId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON
    DECLARE @ErrorCode INT = 0, @ErrorMsg VARCHAR(256) = NULL
    IF (@TenantId IS NULL)
        BEGIN
            SET @ErrorCode = -1
            RAISERROR ('TenantId cannot be null', 16, 0)
            RETURN @ErrorCode
        END
    BEGIN TRANSACTION
        DELETE FROM dbo.MSSTenantCustomClassification
        WHERE [TenantId] = @TenantId
        Select @ErrorCode = @@Error        
        IF (@ErrorCode != 0)
            BEGIN
                SET @ErrorMsg = 'Delete custom sensitive types definition for tenant ' + convert(nvarchar(50), @TenantId) +
                                ' failed with error code ' + convert(nvarchar(12), @ErrorCode) + '.'
                GOTO CLEANUP
            END
    COMMIT TRANSACTION
    RETURN @ErrorCode
CLEANUP:
    ROLLBACK TRANSACTION
    IF (@ErrorMsg IS NOT NULL)
        BEGIN
            RAISERROR (@ErrorMsg, 16, 0)
        END
    RETURN @ErrorCode
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetTenantClassification' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetTenantClassification
GO
CREATE PROCEDURE dbo.proc_MSS_GetTenantClassification
(
    @TenantId uniqueidentifier,
    @SiteSubscriptionId uniqueidentifier
)
AS
    SET NOCOUNT ON
    IF @TenantId IS NULL AND @SiteSubscriptionId IS NULL
    BEGIN
       DECLARE @ErrorCode int = -1
       RAISERROR('[dbo].[proc_MSS_GetTenantClassification]: TenantId and SiteSubscriptionId cannot be both NULL.', 16, 1) WITH SETERROR
       RETURN @ErrorCode
    END
    IF (@TenantId IS NOT NULL AND @TenantId <> N'00000000-0000-0000-0000-000000000000') AND
       (@SiteSubscriptionId IS NULL OR @SiteSubscriptionId = N'00000000-0000-0000-0000-000000000000')
    SELECT
        TenantId,
        SiteSubscriptionId,
        SaveContext,
        LastUpdateTime
    FROM dbo.MSSTenantClassification
    WHERE TenantId = @TenantId
    ELSE IF (@SiteSubscriptionId IS NOT NULL AND @SiteSubscriptionId <> N'00000000-0000-0000-0000-000000000000') AND
       (@TenantId IS NULL OR @TenantId = N'00000000-0000-0000-0000-000000000000')
    SELECT
        TenantId,
        SiteSubscriptionId,
        SaveContext,
        LastUpdateTime
    FROM dbo.MSSTenantClassification
    WHERE SiteSubscriptionId = @SiteSubscriptionId
    ELSE
    SELECT
        TenantId,
        SiteSubscriptionId,
        SaveContext,
        LastUpdateTime
    FROM dbo.MSSTenantClassification
    WHERE TenantId = @TenantId AND SiteSubscriptionId = @SiteSubscriptionId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateTenantClassification' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateTenantClassification
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateTenantClassification
(
    @TenantId uniqueidentifier,
    @SiteSubscriptionId uniqueidentifier,
    @SaveContext bit
)
AS
    SET NOCOUNT ON
    DECLARE @ErrorCode int = 0
    IF @TenantId IS NULL OR @SiteSubscriptionId IS NULL
    BEGIN
       SET @ErrorCode = -1
       RAISERROR('[dbo].[proc_MSS_UpdateTenantClassification]: @TenantId and @SiteSubscriptionId must be set.', 16, 1) WITH SETERROR
       RETURN @ErrorCode
    END
    IF @SaveContext IS NULL
    BEGIN
       SET @ErrorCode = -1
       RAISERROR('[dbo].[proc_MSS_UpdateTenantClassification]: SaveContext cannot be NULL.', 16, 1) WITH SETERROR
       RETURN @ErrorCode
    END
    MERGE INTO dbo.MSSTenantClassification AS target
    USING ( SELECT @TenantId, @SiteSubscriptionId, @SaveContext) AS source (TenantId, SiteSubscriptionId, SaveContext)
    ON target.TenantId = source.TenantId AND target.SiteSubscriptionId = source.SiteSubscriptionId
    WHEN MATCHED THEN
        UPDATE SET
           SaveContext = @SaveContext,
           LastUpdateTime = GETUTCDATE()
    WHEN NOT MATCHED THEN
        INSERT ( TenantId, SiteSubscriptionId, SaveContext, LastUpdateTime )
        VALUES ( @TenantId, @SiteSubscriptionId, @SaveContext, GETUTCDATE() );
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteTenantClassification' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteTenantClassification
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteTenantClassification
(
    @TenantId uniqueidentifier,
    @SiteSubscriptionId uniqueidentifier
)
AS
    SET NOCOUNT ON
    IF @TenantId IS NULL AND @SiteSubscriptionId IS NULL
    BEGIN
       DECLARE @ErrorCode int = -1
       RAISERROR('[dbo].[proc_MSS_DeleteTenantClassification]: TenantId and SiteSubscriptionId cannot be both NULL.', 16, 1) WITH SETERROR
       RETURN @ErrorCode
    END
    IF (@TenantId IS NOT NULL AND @TenantId <> N'00000000-0000-0000-0000-000000000000') AND
       (@SiteSubscriptionId IS NULL OR @SiteSubscriptionId = N'00000000-0000-0000-0000-000000000000')
    DELETE
    FROM dbo.MSSTenantClassification
    WHERE TenantId = @TenantId
    ELSE IF (@SiteSubscriptionId IS NOT NULL AND @SiteSubscriptionId <> N'00000000-0000-0000-0000-000000000000') AND
       (@TenantId IS NULL OR @TenantId = N'00000000-0000-0000-0000-000000000000')
    DELETE
    FROM dbo.MSSTenantClassification
    WHERE SiteSubscriptionId = @SiteSubscriptionId
    ELSE
    DELETE
    FROM dbo.MSSTenantClassification
    WHERE TenantId = @TenantId AND SiteSubscriptionId = @SiteSubscriptionId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSiteCollectionOwnerTenantId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSiteCollectionOwnerTenantId
GO
CREATE PROCEDURE dbo.proc_MSS_GetSiteCollectionOwnerTenantId
  @SiteCollectionSchemaId int
AS
  return COALESCE((SELECT t.SchemaId
  FROM [dbo].[MSSSiteCollection] AS sc
  INNER JOIN [dbo].[MSSTenant] AS t
  ON sc.TenantId = t.TenantId
  WHERE sc.SchemaId = @SiteCollectionSchemaId),0)
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetOwnerSchemaId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetOwnerSchemaId
GO
CREATE PROCEDURE dbo.proc_MSS_GetOwnerSchemaId
    @SchemaId int
AS
    DECLARE @OwnerSchemaId int
    IF @SchemaId = 0
        SET @OwnerSchemaId = 0
    ELSE IF EXISTS (SELECT * FROM dbo.MSSTenant WHERE SchemaId = @SchemaId)
        SET @OwnerSchemaId = @SchemaId
    ELSE
        SET @OwnerSchemaId = COALESCE(
            (SELECT t.SchemaId
             FROM [dbo].[MSSSiteCollection] AS sc
             INNER JOIN [dbo].[MSSTenant] AS t
                 ON sc.TenantId = t.TenantId
             WHERE sc.SchemaId = @SchemaId),
        -1)
    RETURN @OwnerSchemaId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_CreateSchemaForSiteCollection' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_CreateSchemaForSiteCollection
GO
CREATE PROCEDURE dbo.proc_MSS_CreateSchemaForSiteCollection
  @SchemaId int OUTPUT,
  @SiteCollectionId uniqueidentifier,
  @TenantId uniqueidentifier = null
AS
  BEGIN TRANSACTION
  DECLARE @RetVal int
  SET @SchemaId = (SELECT SchemaId FROM [dbo].[MSSSiteCollection]
                    WHERE TenantId = @TenantId
                      AND SiteCollectionId = @SiteCollectionId)
  IF @SchemaId > 0
  BEGIN
     ROLLBACK TRANSACTION
     RETURN 0
  END
  SET @SchemaId = (SELECT max(SchemaId)+1 FROM [dbo].[MSSSchemaOwner])
  INSERT INTO [dbo].[MSSSchemaOwner] (
      SchemaId
  ) VALUES(
      @SchemaId
  )
  SELECT @RetVal = @@ERROR
  IF @RetVal <> 0
  BEGIN
      ROLLBACK TRANSACTION
      RETURN @RetVal
  END
  INSERT INTO [dbo].[MSSSiteCollection] (
      SiteCollectionId,
      TenantId,
      SchemaId
  ) VALUES(
      @SiteCollectionId,
      @TenantId,
      @SchemaId
  )
  SELECT @RetVal = @@ERROR
  IF @RetVal <> 0
  BEGIN
      ROLLBACK TRANSACTION
  END ELSE
  BEGIN
      COMMIT TRANSACTION
  END
  RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_CreateSchemaForTenant' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_CreateSchemaForTenant
GO
CREATE PROCEDURE dbo.proc_MSS_CreateSchemaForTenant
  @SchemaId int OUTPUT,
  @TenantId uniqueidentifier
AS
  BEGIN TRANSACTION
  DECLARE @RetVal int
  SET @SchemaId = (SELECT SchemaId FROM [dbo].[MSSTenant]
                    WHERE TenantId = @TenantId)
  IF @SchemaId > 0
  BEGIN
     ROLLBACK TRANSACTION
     RETURN 0
  END
  SET @SchemaId = (SELECT max(SchemaId)+1 FROM [dbo].[MSSSchemaOwner])
  INSERT INTO [dbo].[MSSSchemaOwner] (
      SchemaId
  ) VALUES(
      @SchemaId
  )
  SELECT @RetVal = @@ERROR
  IF @RetVal <> 0
  BEGIN
      ROLLBACK TRANSACTION
      RETURN @RetVal
  END
  INSERT INTO [dbo].[MSSTenant] (
      TenantId,
      SchemaId
  ) VALUES(
      @TenantId,
      @SchemaId
  )
  SELECT @RetVal = @@ERROR
  IF @RetVal <> 0
  BEGIN
      ROLLBACK TRANSACTION
  END ELSE
  BEGIN
      COMMIT TRANSACTION
  END
  RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSchemaIdByTenant' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSchemaIdByTenant
GO
CREATE PROCEDURE dbo.proc_MSS_GetSchemaIdByTenant
    @TenantId uniqueidentifier
AS
    SELECT
        SchemaId
    FROM
        [dbo].[MSSTenant]
    WHERE
        TenantId = @TenantId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSchemaIdBySiteCollection' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSchemaIdBySiteCollection
GO
CREATE PROCEDURE dbo.proc_MSS_GetSchemaIdBySiteCollection
    @SiteCollectionId uniqueidentifier
AS
    SELECT
        sc.SchemaId AS SchemaId,
        sc.TenantId AS TenantId,
        t.SchemaId AS OwnerSchemaId
    FROM
        [dbo].[MSSSiteCollection] AS sc
    LEFT OUTER JOIN
        [dbo].[MSSTenant] AS t
    ON
        sc.TenantId = t.TenantId
    WHERE
        SiteCollectionId = @SiteCollectionId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSiteCollectionSchemasForTenant' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSiteCollectionSchemasForTenant
GO
CREATE PROCEDURE dbo.proc_MSS_GetSiteCollectionSchemasForTenant
    @TenantSchemaId int
AS
    SELECT sc.SchemaId as SchemaId
    FROM dbo.MSSSiteCollection sc, dbo.MSSTenant t
    WHERE sc.TenantId = t.TenantId
      AND t.SchemaId = @TenantSchemaId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteSchema' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteSchema
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteSchema
    @SchemaId int
AS
    DECLARE @RetVal int
    BEGIN TRANSACTION
    DELETE FROM dbo.MSSManagedPropertyAccess WHERE SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF @RetVal <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    DELETE FROM dbo.MSSCrawledPropertyAccess WHERE SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF @RetVal <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    DELETE FROM dbo.MSSManagedPropOverrides WHERE SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF @RetVal <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    DELETE FROM dbo.MSSManagedPropAliases WHERE SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF @RetVal <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    DELETE FROM dbo.MSSSchemaPropertyMappings WHERE SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF @RetVal <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    DELETE FROM dbo.MSSSchemaPropertyMappingsPending WHERE SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF @RetVal <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    DELETE FROM dbo.MSSCrawledProperties WHERE SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF @RetVal <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    DELETE FROM dbo.MSSManagedProperties WHERE SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF @RetVal <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    DELETE FROM dbo.MSSSiteCollection WHERE SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF @RetVal <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    DELETE FROM dbo.MSSTenant WHERE SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF @RetVal <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    DELETE FROM dbo.MSSSchemaOwner WHERE SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF @RetVal <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    UPDATE MSSSchemaHighLevelProps SET LastForceIndexConfigUpdate = CURRENT_TIMESTAMP
    SELECT @RetVal = @@ERROR
    IF @RetVal <> 0
    BEGIN
        ROLLBACK TRANSACTION
        RETURN @RetVal
    END
    COMMIT TRANSACTION
    RETURN @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddManagedPropertyEx' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddManagedPropertyEx
GO
CREATE PROCEDURE dbo.proc_MSS_AddManagedPropertyEx
@PID int OUTPUT,
@Name nvarchar (64),
@PropertyDescription nvarchar(2048),
@ManagedType int,
@SchemaId int,
@FullTextQueriable bit,
@Retrievable bit,
@Queryable bit,
@RespectPriority bit,
@RemoveDuplicates bit,
@MaxIndexedStringLength int,
@MaxRetrievalLength int,
@DecimalPlaces tinyInt,
@Pronunciation bit,
@NicknameExpansion bit,
@Refinable bit,
@Sortable bit,
@Context smallInt,
@Scoped bit,
@TokenNormalization bit,
@MaxNumberOfValues int,
@ResultFallback int,
@URLNormalization bit,
@FullTextIndex nvarchar(64) = NULL,
@UpdateGroup nvarchar(32) = NULL,
@IndexOptions int = 0,
@ExtraProperties nvarchar(2048) = NULL,
@NoWordBreaker bit = 0,
@EntityExtractorBitMap int = 0,
@SortableType int = 0
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime Select @Modified = CURRENT_TIMESTAMP
DECLARE @FromOM bit
BEGIN TRANSACTION
If @PID = -1 or @PID is null
BEGIN
Update dbo.MSSSchemaHighLevelProps Set pid = pid + 1
SELECT @RetVal = @@ERROR
select @PID = pid from MSSSchemaHighLevelProps
select @FromOM = 1
END
ELSE
BEGIN
select @FromOM = 0
END
-- note that if the add is from the OM then we should fail
-- but if it is from setup or upgrade, then we should ignore the already exists condition.
IF ( not exists (select * from dbo.MSSManagedProperties where @PID = PID) ) or @FromOM = 1
Begin
INSERT INTO [dbo].[MSSManagedProperties]
    (
        [PID],
        [FriendlyName],
        [PropertyDescription],
        [ManagedType],
        [SchemaId],
        [FullTextQueriable],
        [Retrievable],
        [Queryable],
        [RespectPriority],
        [RemoveDuplicates],
        [MaxIndexedStringLength],
        [MaxRetrievalLength],
        [DecimalPlaces],
        [Pronunciation],
        [NicknameExpansion],
        [Refinable],
        [Sortable],
        [Context],
        [Scoped],
        [UpdateGroup],
        [IndexOptions],
        [ExtraProperties],
        [TokenNormalization],
        [MaxNumberOfValues],
        [ResultFallback],
        [URLNormalization],
        [FullTextIndex],
        [NoWordBreaker],
        [EntityExtractorBitMap],
    [SortableType]
    )
    VALUES(@PID,
        @Name,
        @PropertyDescription,
        @ManagedType,
        @SchemaId,
        @FullTextQueriable,
        @Retrievable,
        @Queryable,
        @RespectPriority,
        @RemoveDuplicates,
        @MaxIndexedStringLength,
        @MaxRetrievalLength,
        @DecimalPlaces,
        @Pronunciation,
        @NicknameExpansion,
        @Refinable,
        @Sortable,
        @Context,
        @Scoped,
        @UpdateGroup,
        @IndexOptions,
        @ExtraProperties,
        @TokenNormalization,
        @MaxNumberOfValues,
        @ResultFallback,
        @URLNormalization,
        @FullTextIndex,
        @NoWordBreaker,
        @EntityExtractorBitMap,
        @SortableType
     )
End
SELECT @RetVal = @@ERROR
if @FromOM = 1 AND @RetVal = 0
BEGIN
    Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
    SELECT @RetVal = @@ERROR
END
if ( 0 = @RetVal )
     COMMIT TRANSACTION
else
     ROLLBACK TRANSACTION
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddManagedProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddManagedProperty
GO
CREATE PROCEDURE dbo.proc_MSS_AddManagedProperty
@PID int,
@Name nvarchar (64),
@ManagedType int,
@FullTextQueriable bit,
@Retrievable bit,
@Queryable bit,
@RespectPriority bit
as
   DECLARE @RetVal int  SET @RetVal = 0
   exec @RetVal = proc_MSS_AddManagedPropertyEx @PID, @Name, '', @ManagedType, 0,
             @FullTextQueriable, @Retrievable, @Queryable, @RespectPriority,
             1, -- RemoveDuplicates
             64,
             65536,
             3,
             0,0, -- Pronunciation, NicknameExpansion
         0,0, -- Refinable, Sortable
         0,@Queryable, -- Context, Scoped
         1,0,0,0 -- TokenNormalization, MaxValues, ResultFB, URLNormalization
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertyNoDelete' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertyNoDelete
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertyNoDelete
@PID int,
@NoDelete bit
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
Update [dbo].[MSSManagedProperties]
    Set NoDelete = @NoDelete,
        LastModified = @Modified
    where PID = @PID
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertyNameNormalized' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertyNameNormalized
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertyNameNormalized
@PID int,
@NameNormalized bit
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
Update [dbo].[MSSManagedProperties]
        Set NameNormalized = @NameNormalized,
            LastModified = @Modified
        where PID = @PID
    SELECT @RetVal = @@ERROR
    IF @RetVal = 0
    begin
        Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
        SELECT @RetVal = @@ERROR
    end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertyIncludeInAlertSignature' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertyIncludeInAlertSignature
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertyIncludeInAlertSignature
@PID int,
@IncludeInAlertSignature bit
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
Update [dbo].[MSSManagedProperties]
        Set IncludeInAlertSignature = @IncludeInAlertSignature,
            LastModified = @Modified
        where PID = @PID
    SELECT @RetVal = @@ERROR
    IF @RetVal = 0
    begin
        Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
        SELECT @RetVal = @@ERROR
    end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertySafeForAnonymous' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertySafeForAnonymous
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertySafeForAnonymous
@PID int,
@SafeForAnonymous bit
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
Update [dbo].[MSSManagedProperties]
        Set SafeForAnonymous = @SafeForAnonymous,
            LastModified = @Modified
        where PID = @PID
    SELECT @RetVal = @@ERROR
    IF @RetVal = 0
    begin
        Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
        SELECT @RetVal = @@ERROR
    end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertyLanguageNeutralWBExpandSegments' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertyLanguageNeutralWBExpandSegments
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertyLanguageNeutralWBExpandSegments
@PID int,
@LanguageNeutralWordBreaker bit,
@ExpandSegments bit
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
Update [dbo].[MSSManagedProperties]
        Set LanguageNeutralWordBreaker = @LanguageNeutralWordBreaker,
            ExpandSegments = @ExpandSegments,
            LastModified = @Modified
        where PID = @PID
    SELECT @RetVal = @@ERROR
    IF @RetVal = 0
    begin
        Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
        SELECT @RetVal = @@ERROR
    end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertyNicknameExpansion' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertyNicknameExpansion
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertyNicknameExpansion
@PID int,
@NicknameExpansion bit
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
Update [dbo].[MSSManagedProperties]
        Set NicknameExpansion = @NicknameExpansion,
            LastModified = @Modified
        where PID = @PID
    SELECT @RetVal = @@ERROR
    IF @RetVal = 0
    begin
        Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
        SELECT @RetVal = @@ERROR
    end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertyHasMultipleValues' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertyHasMultipleValues
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertyHasMultipleValues
@PID int,
@HasMultipleValues bit,
@OverrideHasMultipleValues bit = 1
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
Update [dbo].[MSSManagedProperties]
        Set HasMultipleValues = @HasMultipleValues,
            OverrideHasMultipleValues = @OverrideHasMultipleValues,
            LastModified = @Modified
        where PID = @PID
    SELECT @RetVal = @@ERROR
    IF @RetVal = 0
    begin
        Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
        SELECT @RetVal = @@ERROR
    end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertyInternalProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertyInternalProperty
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertyInternalProperty
@PID int,
@NoDelete bit,
@NoMap bit,
@Hidden bit,
@IsReadOnly bit = 0
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
Update [dbo].[MSSManagedProperties]
    Set NoDelete = @NoDelete,
        NoMap = @NoMap,
        Hidden = @Hidden,
        IsReadOnly = @IsReadOnly,
        LastModified = @Modified
    where PID = @PID
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertySortableRefinable' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertySortableRefinable
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertySortableRefinable
@PID int,
@Sortable bit,
@Refinable bit,
@RefinerType int
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
Update [dbo].[MSSManagedProperties]
    Set Sortable = @Sortable,
        Refinable = @Refinable,
    RefinerType = @RefinerType,
        LastModified = @Modified
    where PID = @PID
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertyRefinerConfig' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertyRefinerConfig
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertyRefinerConfig
@PID int,
@RefinerType int,
@RefinerAnchoring int,
@RefinerCutoffMaxBuckets int,
@RefinerDivisor int,
@RefinerIntervals int,
@RefinerResolution int
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
Update [dbo].[MSSManagedProperties]
    Set RefinerType = @RefinerType,
    RefinerAnchoring = @RefinerAnchoring,
    RefinerCutoffMaxBuckets = @RefinerCutoffMaxBuckets,
    RefinerDivisor = @RefinerDivisor,
    RefinerIntervals = @RefinerIntervals,
    RefinerResolution = @RefinerResolution,
        LastModified = @Modified
    where PID = @PID
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertyUpdateGroup' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertyUpdateGroup
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertyUpdateGroup
@PID int,
@UpdateGroup nvarchar(32)
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
Update [dbo].[MSSManagedProperties]
    Set UpdateGroup = @UpdateGroup,
        LastModified = @Modified
    where PID = @PID
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertyIndexOptions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertyIndexOptions
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertyIndexOptions
@PID int,
@IndexOptions int
AS
DECLARE @RetVal int SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
Update [dbo].[MSSManagedProperties]
    Set IndexOptions = @IndexOptions,
        LastModified = @Modified
    where PID = @PID
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertyContext' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertyContext
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertyContext
@PID int,
@Context smallint
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
Update [dbo].[MSSManagedProperties]
    Set Context = @Context,
        LastModified = @Modified
    where PID = @PID
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastManagedProp = @Modified
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetSchemaMapped' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetSchemaMapped
GO
CREATE PROCEDURE dbo.proc_MSS_SetSchemaMapped
@PID                                int,
@Mapped   bit
as
DECLARE @RetVal int  SET @RetVal = 0
BEGIN TRANSACTION
update MSSManagedProperties Set Mapped = @Mapped
                    where @PID = PID
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    update MSSSchemaHighLevelProps set LastManagedProp = CURRENT_TIMESTAMP
    SELECT @RetVal = @@ERROR
end
if ( 0 = @RetVal )
     COMMIT TRANSACTION
else
     ROLLBACK TRANSACTION
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertyAllOM' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertyAllOM
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertyAllOM
@PID                       int,
@Name                      nvarchar(64),
@PropertyDescription       nvarchar(2048),
@ManagedType               int,
@SchemaId                  int,
@FullTextQueriable         bit,
@Retrievable               bit,
@Queryable                 bit,
@Scoped                    bit,
@RespectPriority           bit,
@RemoveDuplicates          bit,
@MaxIndexedStringLength    int,
@MaxRetrievalLength        int,
@DecimalPlaces             tinyInt,
@Pronunciation             bit,
@NicknameExpansion         bit,
@Refinable                 bit,
@Sortable                  bit,
@SortableType              int,
@Context                   smallInt,
@TokenNormalization        bit,
@MaxNumberOfValues         int,
@ResultFallback            int,
@URLNormalization          bit,
@FullTextIndex             nvarchar(64) = NULL,
@UpdateGroup               nvarchar(32) = NULL,
@IndexOptions              int = 0,
@ExtraProperties           nvarchar(2048) = NULL,
@NoWordBreaker             bit = 0,
@EntityExtractorBitMap     int = 0
as
SET NOCOUNT ON
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
BEGIN TRANSACTION
 update MSSManagedProperties Set FriendlyName = @Name,
                                 PropertyDescription = @PropertyDescription,
                                 ManagedType = @ManagedType,
                                 SchemaId = @SchemaId,
                                 FullTextQueriable = @FullTextQueriable,
                                 Retrievable = @Retrievable,
                                 Queryable = @Queryable,
                                 RespectPriority = @RespectPriority,
                                 RemoveDuplicates = @RemoveDuplicates,
                                 LastModified = @Modified,
                                 MaxIndexedStringLength = @MaxIndexedStringLength,
                                 MaxRetrievalLength = @MaxRetrievalLength,
                                 DecimalPlaces = @DecimalPlaces,
                                 Pronunciation = @Pronunciation,
                                 NicknameExpansion = @NicknameExpansion,
                                 Refinable = @Refinable,
                                 SortableType = @SortableType,
                                 Sortable = @Sortable,
                                 Context = @Context,
                                 Scoped = @Scoped,
                                 TokenNormalization = @TokenNormalization,
                                 MaxNumberOfValues = @MaxNumberOfValues,
                                 ResultFallback = @ResultFallback,
                                 URLNormalization = @URLNormalization,
                                 FullTextIndex = @FullTextIndex,
                                 UpdateGroup = @UpdateGroup,
                                 IndexOptions = @IndexOptions,
                                 ExtraProperties = @ExtraProperties,
                                 NoWordBreaker = @NoWordBreaker,
                                 EntityExtractorBitMap = @EntityExtractorBitMap
                    where @PID = PID
 SELECT @RetVal = @@ERROR
 IF ( 0 = @RetVal )
 BEGIN
     update MSSSchemaHighLevelProps set LastManagedProp = @Modified
     SELECT @RetVal = @@ERROR
 END
 if ( 0 = @RetVal )
    COMMIT TRANSACTION
 else
    ROLLBACK TRANSACTION
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddManagedPropertyOverride' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddManagedPropertyOverride
GO
CREATE PROCEDURE dbo.proc_MSS_AddManagedPropertyOverride
    @PID                       int,
    @SchemaId                  int,
    @Normalization             bit,
    @AliasesOverridden         bit,
    @MappingsOverridden        bit,
    @EntityExtractorBitMapMask int,
    @EntityExtractorBitMap     int,
    @ExtraProperties           nvarchar(512) = null
AS
DECLARE @RetVal int  SET @RetVal = 0
BEGIN TRANSACTION
INSERT INTO [dbo].MSSManagedPropOverrides
(
    PID,
    SchemaId,
    MappingsOverridden,
    AliasesOverridden,
    ExtraProperties,
    Normalization,
    EntityExtractorBitMapMask,
    EntityExtractorBitMap
)
VALUES(
    @PID,
    @SchemaId,
    @MappingsOverridden,
    @AliasesOverridden,
    @ExtraProperties,
    @Normalization,
    @EntityExtractorBitMapMask,
    @EntityExtractorBitMap
)
SELECT @RetVal = @@ERROR
IF @RetVal = 0
BEGIN
    UPDATE MSSSchemaHighLevelProps SET LastForceIndexConfigUpdate = CURRENT_TIMESTAMP
    SELECT @RetVal = @@ERROR
end
if ( 0 = @RetVal )
   COMMIT TRANSACTION
else
   ROLLBACK TRANSACTION
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateManagedPropertyOverride' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateManagedPropertyOverride
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateManagedPropertyOverride
    @PID                       int,
    @SchemaId                  int,
    @Normalization             bit,
    @AliasesOverridden         bit,
    @MappingsOverridden        bit,
    @EntityExtractorBitMapMask int,
    @EntityExtractorBitMap     int,
    @ExtraProperties           nvarchar(512) = null
AS
DECLARE @RetVal int  SET @RetVal = 0
BEGIN TRANSACTION
UPDATE [dbo].MSSManagedPropOverrides
SET
    MappingsOverridden = @MappingsOverridden,
    AliasesOverridden = @AliasesOverridden,
    ExtraProperties = @ExtraProperties,
    Normalization = @Normalization,
    EntityExtractorBitMapMask = @EntityExtractorBitMapMask,
    EntityExtractorBitMap = @EntityExtractorBitMap
WHERE
    PID = @PID AND SchemaId = @SchemaId
SELECT @RetVal = @@ERROR
IF @RetVal = 0
BEGIN
    UPDATE MSSSchemaHighLevelProps SET LastForceIndexConfigUpdate = CURRENT_TIMESTAMP
    SELECT @RetVal = @@ERROR
end
if ( 0 = @RetVal )
   COMMIT TRANSACTION
else
   ROLLBACK TRANSACTION
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetManagedPropertyLastModified' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetManagedPropertyLastModified
GO
CREATE PROCEDURE dbo.proc_MSS_SetManagedPropertyLastModified
@PID                       int
as
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Modified datetime SET @Modified = CURRENT_TIMESTAMP
BEGIN TRANSACTION
update MSSManagedProperties Set LastModified = @Modified
                    where @PID = PID
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    update MSSSchemaHighLevelProps set LastManagedProp = @Modified
    SELECT @RetVal = @@ERROR
end
if ( 0 = @RetVal )
   COMMIT TRANSACTION
else
   ROLLBACK TRANSACTION
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteManagedProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteManagedProperty
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteManagedProperty
@PID int
as
SET NOCOUNT ON
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @Mappings int Set @Mappings = 0
BEGIN TRANSACTION
Select @Mappings = Count(*) from MSSSchemaPropertyMappings where PID = @PID
if @Mappings > 0
BEGIN
   ROLLBACK TRANSACTION
   return 11
END
delete MSSManagedPropAliases where @PID = PID
delete MSSManagedPropOverrides where @PID = PID
delete MSSManagedProperties  where @PID = PID
SELECT @RetVal = @@ERROR
IF ( 0 = @RetVal )
BEGIN
    update MSSSchemaHighLevelProps set LastManagedPropDeleted = CURRENT_TIMESTAMP
    SELECT @RetVal = @@ERROR
END
if ( 0 = @RetVal )
   COMMIT TRANSACTION
else
   ROLLBACK TRANSACTION
return @RetVal
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'function_MSS_OverrideBitMask') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.function_MSS_OverrideBitMask
GO
CREATE FUNCTION dbo.function_MSS_OverrideBitMask
(
    @OriginalBitMap int,
    @NewBitMap int,
    @BitMapMask int
)
RETURNS int
AS
BEGIN
    RETURN @OriginalBitMap ^ (@BitMapMask & (@OriginalBitMap ^ @NewBitMap))
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetManagedPropertyID' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetManagedPropertyID
GO
CREATE PROCEDURE dbo.proc_MSS_GetManagedPropertyID
@FriendlyName nvarchar(440),
@SchemaId int = 0,
@ldate datetime = N'2000/01/01 01:01:01',
@GetAll bit = 1
AS
if @ldate is null
   select @ldate = N'2000/01/01 01:01:00'
DECLARE @ManagedPropertyId AS int
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @TenantSchemaId as int
EXEC @TenantSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
SELECT @ManagedPropertyId = MP.PID FROM
(
    SELECT
      TOP 1
        MP.PID as PID,
        CASE
            WHEN MP.SchemaId = 0 THEN 2
            WHEN MP.SchemaId = @TenantSchemaId THEN 1
            WHEN MP.SchemaId = @SchemaId THEN 0
        END AS Ordering
      FROM dbo.MSSManagedProperties as MP
     WHERE MP.FriendlyName     = @FriendlyName
       AND MP.SchemaId IN (0, @TenantSchemaId, @SchemaId)
       AND @ldate <= LastModified
       AND (@GetAll = 1 or Hidden = 0)
     ORDER BY Ordering
) AS MP
 RETURN @ManagedPropertyId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetManagedProperties' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetManagedProperties
GO
CREATE PROCEDURE dbo.proc_MSS_GetManagedProperties
@ldate datetime = N'2000/01/01 01:01:01',
@GetAll bit = 1,
@SchemaId int = 0
AS
if @ldate is null
   select @ldate = N'2000/01/01 01:01:00'
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @TenantSchemaId as int
EXEC @TenantSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
Select  m.[PID],
        [FriendlyName],
        [PropertyDescription],
        [ManagedType],
        m.SchemaId AS SchemaId,
        [FullTextQueriable],
        [Retrievable],
        [Queryable],
        [RespectPriority],
        [RemoveDuplicates],
        [NoDelete],
        [NoMap],
        [Hidden],
        [IsReadOnly],
        [HasMultipleValues],
        [NoWordBreaker],
        [NameNormalized],
        [IncludeInAlertSignature],
        [SafeForAnonymous],
        [LanguageNeutralWordBreaker],
        [ExpandSegments],
        [Mapped],
        [LastModified],
        [Refinable],
        [RefinerType],
        [Sortable],
        [Context],
        [Scoped],
        [UpdateGroup],
        CASE
          WHEN o.ExtraProperties IS NOT NULL THEN o.ExtraProperties
          ELSE
            CASE
              WHEN t.ExtraProperties IS NOT NULL THEN t.ExtraProperties
              ELSE m.ExtraProperties
            END
        END AS ExtraProperties,
        MaxIndexedStringLength,
        MaxRetrievalLength,
        Cast(DecimalPlaces as Int) N'DecimalPlaces',
        OverrideHasMultipleValues,
        Pronunciation,
        NicknameExpansion,
        CASE
          WHEN o.Normalization IS NOT NULL THEN o.Normalization
          ELSE
            CASE
              WHEN t.Normalization IS NOT NULL THEN t.Normalization
              ELSE m.TokenNormalization
            END
        END AS TokenNormalization,
        MaxNumberOfValues,
        FullTextIndex,
        IndexOptions,
        ResultFallback,
        URLNormalization,
        SortableType,
        RefinerType,
        RefinerAnchoring,
        RefinerCutoffMaxBuckets,
        RefinerDivisor,
        RefinerIntervals,
        RefinerResolution,
        CASE
          WHEN o.EntityExtractorBitMapMask IS NOT NULL AND o.EntityExtractorBitMap IS NOT NULL THEN
            CASE
              WHEN t.EntityExtractorBitMapMask IS NOT NULL AND t.EntityExtractorBitMap IS NOT NULL THEN
                dbo.function_MSS_OverrideBitMask(dbo.function_MSS_OverrideBitMask(m.EntityExtractorBitMap, t.EntityExtractorBitMap, t.EntityExtractorBitMapMask), o.EntityExtractorBitMap, o.EntityExtractorBitMapMask)
              ELSE
                dbo.function_MSS_OverrideBitMask(m.EntityExtractorBitMap, o.EntityExtractorBitMap, o.EntityExtractorBitMapMask)
            END
          ELSE
            CASE
              WHEN t.EntityExtractorBitMapMask IS NOT NULL AND t.EntityExtractorBitMap IS NOT NULL THEN
                dbo.function_MSS_OverrideBitMask(m.EntityExtractorBitMap, t.EntityExtractorBitMap, t.EntityExtractorBitMapMask)
              ELSE
                m.EntityExtractorBitMap
            END
        END AS EntityExtractorBitMap,
        COALESCE(o.EntityExtractorBitMapMask, 0) as EntityExtractorBitMapMask,
        CASE WHEN o.PID IS NOT NULL THEN CAST (1 AS BIT) ELSE CAST (0 AS BIT) END AS HasOverride,
        COALESCE(o.MappingsOverridden,CAST (0 AS BIT)) as MappingsOverridden,
        COALESCE(o.AliasesOverridden,CAST (0 AS BIT)) as AliasesOverridden
    from [dbo].[MSSManagedProperties] as m
    left outer join [dbo].[MSSManagedPropOverrides] as t
      on m.PID = t.PID
          and t.SchemaId = @TenantSchemaId
    left outer join [dbo].[MSSManagedPropOverrides] as o
      on m.PID = o.PID
          and o.SchemaId = @SchemaId
    where @ldate <= LastModified
          and ( @GetAll = 1 or Hidden = 0 )
          and ( m.SchemaId IN (0, @TenantSchemaId, @SchemaId ))
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetManagedPropertiesEx' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetManagedPropertiesEx
GO
CREATE PROCEDURE dbo.proc_MSS_GetManagedPropertiesEx
@ldate datetime = N'2000/01/01 01:01:01',
@GetAll bit = 1,
@SchemaId int = 0,
@NoDefaultSchema bit = 0
AS
if @ldate is null
   select @ldate = N'2000/01/01 01:01:00'
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @TenantSchemaId as int
EXEC @TenantSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
Select  m.[PID],
        [FriendlyName],
        [PropertyDescription],
        [ManagedType],
        m.SchemaId AS SchemaId,
        [FullTextQueriable],
        [Retrievable],
        [Queryable],
        [RespectPriority],
        [RemoveDuplicates],
        [NoDelete],
        [NoMap],
        [Hidden],
        [IsReadOnly],
        [HasMultipleValues],
        [NoWordBreaker],
        [NameNormalized],
        [IncludeInAlertSignature],
        [SafeForAnonymous],
        [LanguageNeutralWordBreaker],
        [ExpandSegments],
        [Mapped],
        [LastModified],
        [Refinable],
        [RefinerType],
        [Sortable],
        [Context],
        [Scoped],
        [UpdateGroup],
        CASE
          WHEN o.ExtraProperties IS NOT NULL THEN o.ExtraProperties
          ELSE
            CASE
              WHEN t.ExtraProperties IS NOT NULL THEN t.ExtraProperties
              ELSE m.ExtraProperties
            END
        END AS ExtraProperties,
        MaxIndexedStringLength,
        MaxRetrievalLength,
        Cast(DecimalPlaces as Int) N'DecimalPlaces',
        OverrideHasMultipleValues,
        Pronunciation,
        NicknameExpansion,
        CASE
          WHEN o.Normalization IS NOT NULL THEN o.Normalization
          ELSE
            CASE
              WHEN t.Normalization IS NOT NULL THEN t.Normalization
              ELSE m.TokenNormalization
            END
        END AS TokenNormalization,
        MaxNumberOfValues,
        FullTextIndex,
        IndexOptions,
        ResultFallback,
        URLNormalization,
        SortableType,
        RefinerType,
        RefinerAnchoring,
        RefinerCutoffMaxBuckets,
        RefinerDivisor,
        RefinerIntervals,
        RefinerResolution,
        CASE
          WHEN o.EntityExtractorBitMapMask IS NOT NULL AND o.EntityExtractorBitMap IS NOT NULL THEN
            CASE
              WHEN t.EntityExtractorBitMapMask IS NOT NULL AND t.EntityExtractorBitMap IS NOT NULL THEN
                dbo.function_MSS_OverrideBitMask(dbo.function_MSS_OverrideBitMask(m.EntityExtractorBitMap, t.EntityExtractorBitMap, t.EntityExtractorBitMapMask), o.EntityExtractorBitMap, o.EntityExtractorBitMapMask)
              ELSE
                dbo.function_MSS_OverrideBitMask(m.EntityExtractorBitMap, o.EntityExtractorBitMap, o.EntityExtractorBitMapMask)
            END
          ELSE
            CASE
              WHEN t.EntityExtractorBitMapMask IS NOT NULL AND t.EntityExtractorBitMap IS NOT NULL THEN
                dbo.function_MSS_OverrideBitMask(m.EntityExtractorBitMap, t.EntityExtractorBitMap, t.EntityExtractorBitMapMask)
              ELSE
                m.EntityExtractorBitMap
            END
        END AS EntityExtractorBitMap,
        COALESCE(o.EntityExtractorBitMapMask, 0) as EntityExtractorBitMapMask,
        CASE WHEN o.PID IS NOT NULL THEN CAST (1 AS BIT) ELSE CAST (0 AS BIT) END AS HasOverride,
        COALESCE(o.MappingsOverridden,CAST (0 AS BIT)) as MappingsOverridden,
        COALESCE(o.AliasesOverridden,CAST (0 AS BIT)) as AliasesOverridden
    from [dbo].[MSSManagedProperties] as m
    left outer join [dbo].[MSSManagedPropOverrides] as t
      on m.PID = t.PID
          and t.SchemaId = @TenantSchemaId
    left outer join [dbo].[MSSManagedPropOverrides] as o
      on m.PID = o.PID
          and o.SchemaId = @SchemaId
    where @ldate <= LastModified
          and ( @GetAll = 1 or Hidden = 0 )
          and ( ( m.SchemaId = @SchemaId ) or
                ( @TenantSchemaId <> 0 and m.SchemaId = @TenantSchemaId ) or
                ( @NoDefaultSchema = 0 and m.SchemaId = 0 ))
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetManagedPropertiesWithAccessControl' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetManagedPropertiesWithAccessControl
GO
CREATE PROCEDURE dbo.proc_MSS_GetManagedPropertiesWithAccessControl
@ldate datetime = N'2000/01/01 01:01:01',
@GetAll bit = 1,
@SchemaId int = 0
AS
if @ldate is null
   select @ldate = N'2000/01/01 01:01:00'
DECLARE @RetVal int  SET @RetVal = 0
-- Find the schema ID for the tenant that owns this schema
    DECLARE @OwnerSchemaId int
    EXEC @OwnerSchemaId = proc_MSS_GetOwnerSchemaId @SchemaId
Select  m.[PID],
        [FriendlyName],
        [PropertyDescription],
        [ManagedType],
        m.SchemaId AS SchemaId,
        [FullTextQueriable],
        [Retrievable],
        [Queryable],
        [RespectPriority],
        [RemoveDuplicates],
        [NoDelete],
        [NoMap],
        [Hidden],
        [IsReadOnly],
        [HasMultipleValues],
        [NoWordBreaker],
        [NameNormalized],
        [IncludeInAlertSignature],
        [SafeForAnonymous],
        [LanguageNeutralWordBreaker],
        [ExpandSegments],
        [Mapped],
        [LastModified],
        [Refinable],
        [RefinerType],
        [Sortable],
        [Context],
        [Scoped],
        [UpdateGroup],
        CASE
          WHEN o.ExtraProperties IS NOT NULL THEN o.ExtraProperties
          ELSE
            CASE
              WHEN t.ExtraProperties IS NOT NULL THEN t.ExtraProperties
              ELSE m.ExtraProperties
            END
        END AS ExtraProperties,
        MaxIndexedStringLength,
        MaxRetrievalLength,
        Cast(DecimalPlaces as Int) N'DecimalPlaces',
        OverrideHasMultipleValues,
        Pronunciation,
        NicknameExpansion,
        CASE
          WHEN o.Normalization IS NOT NULL THEN o.Normalization
          ELSE
            CASE
              WHEN t.Normalization IS NOT NULL THEN t.Normalization
              ELSE m.TokenNormalization
            END
        END AS TokenNormalization,
        MaxNumberOfValues,
        FullTextIndex,
        IndexOptions,
        ResultFallback,
        URLNormalization,
        SortableType,
        RefinerType,
        RefinerAnchoring,
        RefinerCutoffMaxBuckets,
        RefinerDivisor,
        RefinerIntervals,
        RefinerResolution,
        CASE
          WHEN o.EntityExtractorBitMapMask IS NOT NULL AND o.EntityExtractorBitMap IS NOT NULL THEN
            CASE
              WHEN t.EntityExtractorBitMapMask IS NOT NULL AND t.EntityExtractorBitMap IS NOT NULL THEN
                dbo.function_MSS_OverrideBitMask(dbo.function_MSS_OverrideBitMask(m.EntityExtractorBitMap, t.EntityExtractorBitMap, t.EntityExtractorBitMapMask), o.EntityExtractorBitMap, o.EntityExtractorBitMapMask)
              ELSE
                dbo.function_MSS_OverrideBitMask(m.EntityExtractorBitMap, o.EntityExtractorBitMap, o.EntityExtractorBitMapMask)
            END
          ELSE
            CASE
              WHEN t.EntityExtractorBitMapMask IS NOT NULL AND t.EntityExtractorBitMap IS NOT NULL THEN
                dbo.function_MSS_OverrideBitMask(m.EntityExtractorBitMap, t.EntityExtractorBitMap, t.EntityExtractorBitMapMask)
              ELSE
                m.EntityExtractorBitMap
            END
        END AS EntityExtractorBitMap,
        COALESCE(o.EntityExtractorBitMapMask, 0) as EntityExtractorBitMapMask,
        CASE WHEN o.PID IS NOT NULL THEN CAST (1 AS BIT) ELSE CAST (0 AS BIT) END AS HasOverride,
        COALESCE(o.MappingsOverridden,CAST (0 AS BIT)) as MappingsOverridden,
        COALESCE(o.AliasesOverridden,CAST (0 AS BIT)) as AliasesOverridden
    from [dbo].[MSSManagedProperties] as m
    left outer join [dbo].[MSSManagedPropOverrides] as t
      on m.PID = t.PID
          and t.SchemaId = @OwnerSchemaId
    left outer join [dbo].[MSSManagedPropOverrides] as o
      on m.PID = o.PID
          and o.SchemaId = @SchemaId
    left outer join [dbo].[MSSManagedPropertyAccess] as a
      on m.PID = a.PID
         AND a.SchemaId = @OwnerSchemaId
    where @ldate <= LastModified
          and ( @GetAll = 1 or Hidden = 0 )
          AND (m.SchemaId IN (@OwnerSchemaId, @SchemaId)
               OR (m.SchemaId = 0
                   AND COALESCE(a.SchemaId,0) = @OwnerSchemaId)
               OR m.IsOOB = 1)
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetEffectiveSchemaIdForManagedPropertyAliases' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetEffectiveSchemaIdForManagedPropertyAliases
GO
CREATE PROCEDURE dbo.proc_MSS_GetEffectiveSchemaIdForManagedPropertyAliases
@PID int,
@SchemaId int
AS
DECLARE @PropertyDefinedInSchema AS int;
SELECT @PropertyDefinedInSchema = SchemaId FROM MSSManagedProperties WHERE PID=@PID;
DECLARE @ParentSchemaId AS int;
EXEC @ParentSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId;
DECLARE @AliasesOverridden AS bit;
SELECT @AliasesOverridden = AliasesOverridden FROM MSSManagedPropOverrides
WHERE PID = @PID AND SchemaId = @SchemaId
IF (@AliasesOverridden > 0 OR @SchemaId=0 OR @SchemaId=@PropertyDefinedInSchema)
    -- Aliases are overridden in the requested schema, the global schema is requested, or the property is defined in the schema requested
    return @SchemaId;
ELSE
BEGIN
    SELECT @AliasesOverridden = AliasesOverridden FROM MSSManagedPropOverrides
    WHERE PID = @PID AND SchemaId = @ParentSchemaId
    IF (@AliasesOverridden > 0 OR @ParentSchemaId=0 OR @ParentSchemaId=@PropertyDefinedInSchema)
        -- Aliases are overridden in the parent schema, the parent schema is the global schema, or the property is defined in the parent schema
        return @ParentSchemaId;
    ELSE
        -- Aliases aren't overridden neither in site collection nor tenant, use the global schema
        return 0;
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddManagedPropertyAlias' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddManagedPropertyAlias
GO
CREATE PROCEDURE dbo.proc_MSS_AddManagedPropertyAlias
@PID int,
@Name nvarchar (2048),
@UpdateManagedProperty bit = 1,
@SchemaId int = 0
AS
DECLARE @RetVal int  SET @RetVal = 0
BEGIN TRANSACTION
INSERT INTO dbo.[MSSManagedPropAliases]
    (
        [PID],
        [Alias],
        [SchemaId]
    )
    VALUES(@PID, @Name, @SchemaId)
    SELECT @RetVal = @@ERROR
if @UpdateManagedProperty = 1 AND @RetVal = 0
    exec @RetVal = proc_MSS_SetManagedPropertyLastModified @PID
if ( 0 = @RetVal )
    COMMIT TRANSACTION
else
    ROLLBACK TRANSACTION
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteManagedPropertyAlias' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteManagedPropertyAlias
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteManagedPropertyAlias
@PID int,
@Alias nvarchar (2048),
@SchemaId int = 0
AS
DECLARE @RetVal int  SET @RetVal = 0
BEGIN TRANSACTION
DELETE MSSManagedPropAliases
    WHERE @PID = PID
      AND @Alias = Alias
      AND @SchemaId = SchemaId
SELECT @RetVal = @@ERROR
if ( 0 = @RetVal )
    exec @RetVal = proc_MSS_SetManagedPropertyLastModified @PID
if ( 0 = @RetVal )
   COMMIT TRANSACTION
else
   ROLLBACK TRANSACTION
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetManagedPropertyAliases' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetManagedPropertyAliases
GO
CREATE PROCEDURE dbo.proc_MSS_GetManagedPropertyAliases
@LastModified datetime,
@SchemaId int = 0
as
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @TenantSchemaId as int
EXEC @TenantSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
SELECT al.PID, al.Alias, al.SchemaId, mp.LastModified from MSSManagedPropAliases AS al
    INNER JOIN MSSManagedProperties AS mp
       ON al.PID = mp.PID
    LEFT OUTER JOIN MSSManagedPropOverrides AS teno
        ON al.PID = teno.PID AND teno.SchemaId = @TenantSchemaId
    LEFT OUTER JOIN MSSManagedPropOverrides AS sco
        ON al.PID = sco.PID AND sco.SchemaId = @SchemaId
    WHERE
        ( al.SchemaId IN (0, @TenantSchemaId, @SchemaId) )
        AND ( COALESCE(sco.AliasesOverridden,0) = 0 OR al.SchemaId = @SchemaId )
        AND ( COALESCE(teno.AliasesOverridden,0) = 0 OR al.SchemaId = @TenantSchemaId )
SELECT @RetVal = @@ERROR
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetManagedPropertyAliasesForSchemaAndParents' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetManagedPropertyAliasesForSchemaAndParents
GO
CREATE PROCEDURE dbo.proc_MSS_GetManagedPropertyAliasesForSchemaAndParents
@SchemaId int = 0
as
DECLARE @ParentSchemaId AS int
EXEC @ParentSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
SELECT
    CASE WHEN al.PID IS NULL THEN o.PID ELSE al.PID END AS PID,
    al.Alias,
    CASE WHEN al.SchemaId IS NULL THEN o.SchemaId ELSE al.SchemaId END AS SchemaId
FROM MSSManagedPropAliases AS al
    FULL OUTER JOIN MSSManagedPropOverrides AS o
        ON al.PID = o.PID AND al.SchemaId = o.SchemaId
WHERE
    ( al.SchemaId IN (0, @ParentSchemaId, @SchemaId)
      OR o.SchemaId IN (0, @ParentSchemaId, @SchemaId) )
    AND COALESCE(o.AliasesOverridden, 1) = 1
    ORDER BY SchemaId, PID
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetManagedPropertyAliasesByPid' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetManagedPropertyAliasesByPid
GO
CREATE PROCEDURE dbo.proc_MSS_GetManagedPropertyAliasesByPid
@PID int,
@SchemaId int = 0
AS
DECLARE @EffectiveAliasSchemaId AS int;
EXEC @EffectiveAliasSchemaId = proc_MSS_GetEffectiveSchemaIdForManagedPropertyAliases @PID, @SchemaId;
SELECT Alias FROM MSSManagedPropAliases AS al
WHERE al.PID = @PID AND al.SchemaId = @EffectiveAliasSchemaId;
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ContainsManagedPropertyAlias' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ContainsManagedPropertyAlias
GO
CREATE PROCEDURE dbo.proc_MSS_ContainsManagedPropertyAlias
@PID int,
@Alias nvarchar(2048),
@SchemaId int = 0,
@found bit Output
AS
DECLARE @EffectiveAliasSchemaId AS int;
EXEC @EffectiveAliasSchemaId = proc_MSS_GetEffectiveSchemaIdForManagedPropertyAliases @PID, @SchemaId;
IF EXISTS (SELECT Alias from MSSManagedPropAliases AS al
    WHERE al.PID = @PID AND Alias = @Alias AND al.SchemaId = @EffectiveAliasSchemaId)
SELECT @found = 1
else
SELECT @found = 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddCrawledPropertyCategory' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddCrawledPropertyCategory
GO
CREATE PROCEDURE dbo.proc_MSS_AddCrawledPropertyCategory
@Propset uniqueidentifier,
@DiscoverNewProperties bit,
@MapToContents bit,
@FullTextQueriable bit,
@Retrievable bit,
@CategoryName nvarchar (64),
@SubCategoryName nvarchar(64),
@URINamespace nvarchar (256),
@Scoped bit = 0,
@Queryable bit = 0,
@MatchExistingManagedProperty bit = 0,
@MaxIndexedStringLength int = 0,
@MaxNonIndexedStringLength int = 4000
AS
DECLARE @RetVal int  SET @RetVal = 0
if not exists (select * from MSSCrawledPropCategory where Propset = @Propset )
BEGIN
 Insert into MSSCrawledPropCategory ( Propset,
                            CategoryName,
                            SubCategoryName,
                            DiscoverNewProperties,
                            MapToContents,
                            FullTextQueriable,
                            Retrievable,
                            Scoped,
                            Queryable,
                            MatchExistingManagedProperty,
                            MaxIndexedStringLength,
                            MaxNonIndexedStringLength,
                            URINamespace )
                    Values( @Propset,  @CategoryName, @SubCategoryName, @DiscoverNewProperties, @MapToContents,
                            @FullTextQueriable, @Retrievable, @Scoped, @Queryable,
                            @MatchExistingManagedProperty,
                            @MaxIndexedStringLength, @MaxNonIndexedStringLength, @URINamespace)
 SELECT @RetVal = @@ERROR
END
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastCatChange = CURRENT_TIMESTAMP
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddMultipleValuesToCrawledPropertyCategory' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddMultipleValuesToCrawledPropertyCategory
GO
CREATE PROCEDURE dbo.proc_MSS_AddMultipleValuesToCrawledPropertyCategory
@Propset uniqueidentifier,
@MultipleValues bit = 0
AS
DECLARE @RetVal int  SET @RetVal = 0
if exists (select * from MSSCrawledPropCategory where Propset = @Propset )
BEGIN
 Update dbo.MSSCrawledPropCategory
    set MultipleValues = @MultipleValues
    where Propset = @Propset
SELECT @RetVal = @@ERROR
END
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastCatChange = CURRENT_TIMESTAMP
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddCrawledPropertyCategoryFromOM' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddCrawledPropertyCategoryFromOM
GO
CREATE PROCEDURE dbo.proc_MSS_AddCrawledPropertyCategoryFromOM
@CategoryName         nvarchar(64),
@Propset              uniqueidentifier
as
DECLARE @DiscoverNewProperties bit      select @DiscoverNewProperties = 0
DECLARE @MapToContents bit              select @MapToContents = 0
DECLARE @FullTextQueriable bit          select @FullTextQueriable = 0
DECLARE @Retrievable bit                select @Retrievable = 0
DECLARE @RetVal int                 select @RetVal = 0
BEGIN TRANSACTION
       exec  @RetVal = proc_MSS_AddCrawledPropertyCategory
                            @Propset, @DiscoverNewProperties, @MapToContents,
                            @FullTextQueriable,  @Retrievable,  @CategoryName, ' ', ' '
       if 0 <> @RetVal
       BEGIN
                ROLLBACK TRANSACTION
                return @RetVal
       END
COMMIT TRANSACTION
go
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetCrawledCategoryDiscoverProperties' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetCrawledCategoryDiscoverProperties
GO
CREATE PROCEDURE dbo.proc_MSS_SetCrawledCategoryDiscoverProperties
@Propset uniqueidentifier,
@DiscoverNewProperties bit
AS
DECLARE @RetVal int  SET @RetVal = 0
Update MSSCrawledPropCategory Set DiscoverNewProperties = @DiscoverNewProperties
            where Propset = @Propset
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastCatChange = CURRENT_TIMESTAMP
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetCrawledCategoryMapToContent' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetCrawledCategoryMapToContent
GO
CREATE PROCEDURE dbo.proc_MSS_SetCrawledCategoryMapToContent
@Propset uniqueidentifier,
@MapToContents bit
AS
DECLARE @RetVal int  SET @RetVal = 0
Update MSSCrawledPropCategory Set MapToContents = @MapToContents
            where Propset = @Propset
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastCatChange = CURRENT_TIMESTAMP
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetCrawledCategoryPropertiesAllOM' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetCrawledCategoryPropertiesAllOM
GO
CREATE PROCEDURE dbo.proc_MSS_SetCrawledCategoryPropertiesAllOM
@Name nvarchar(64),
@NewName nvarchar(64),
@DiscoverNewProperties bit,
@MapToContents bit,
@FullTextQueriable bit,
@Retrievable bit,
@Scoped bit,
@Queryable bit,
@MultipleValues bit,
@MatchExistingManagedProperty bit,
@MatchIgnorePrefix nvarchar(64),
@MatchIgnoreSuffix nvarchar(64),
@MaxIndexedStringLength int,
@MaxNonIndexedStringLength int
AS
DECLARE @RetVal int  SET @RetVal = 0
IF (@NewName != @Name) AND (EXISTS (SELECT * FROM MSSCrawledPropCategory WHERE CategoryName = @NewName))
    return 1
Update MSSCrawledPropCategory Set CategoryName = @NewName,
                                  DiscoverNewProperties = @DiscoverNewProperties,
                                  MapToContents = @MapToContents,
                                  FullTextQueriable = @FullTextQueriable,
                                  Retrievable = @Retrievable,
                                  Scoped = @Scoped,
                                  Queryable = @Queryable,
                                  MultipleValues = @MultipleValues,
                                  MatchExistingManagedProperty = @MatchExistingManagedProperty,
                                  MatchIgnorePrefix = @MatchIgnorePrefix,
                                  MatchIgnoreSuffix = @MatchIgnoreSuffix,
                                  MaxIndexedStringLength = @MaxIndexedStringLength,
                                  MaxNonIndexedStringLength = @MaxNonIndexedStringLength
            where CategoryName = @Name
SELECT @RetVal = @@ERROR
Update MSSSchemaHighLevelProps set LastCatChange = CURRENT_TIMESTAMP
if ( 0 != @RetVal )
    SELECT @RetVal = @@ERROR
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteCrawledCategory' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteCrawledCategory
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteCrawledCategory
@Propset uniqueidentifier
AS
DECLARE @RetVal int  SET @RetVal = 0
Delete MSSCrawledPropCategory where Propset = @Propset
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastCatChange = CURRENT_TIMESTAMP
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteCrawledCategoryByName' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteCrawledCategoryByName
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteCrawledCategoryByName
@Name nvarchar(64)
AS
DECLARE @RetVal int  SET @RetVal = 0
Delete MSSCrawledPropCategory where CategoryName = @Name
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastCatChange = CURRENT_TIMESTAMP
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledPropertyCategories' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledPropertyCategories
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledPropertyCategories
  @SchemaId int = 0
AS
SELECT Propset,
             CategoryName,
             DiscoverNewProperties,
             MapToContents,
             FullTextQueriable,
             Retrievable,
             Scoped,
             Queryable,
             MultipleValues,
             MatchExistingManagedProperty,
             MatchIgnorePrefix,
             MatchIgnoreSuffix,
             MaxIndexedStringLength,
             MaxNonIndexedStringLength,
             URINamespace
   FROM MSSCrawledPropCategory as cat
   ORDER BY CategoryName
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledPropertyCount' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledPropertyCount
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledPropertyCount
  @Propset uniqueidentifier,
  @SchemaId int
AS
DECLARE @TenantSchemaId as int
EXEC @TenantSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
SELECT count(*) AS CrawledPropertyCount
FROM MSSCrawledProperties
WHERE SchemaId IN (0, @SchemaId, @TenantSchemaId)
  AND Propset = @Propset
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledPropertyCountWithAccessControl' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledPropertyCountWithAccessControl
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledPropertyCountWithAccessControl
  @Propset uniqueidentifier,
  @SchemaId int
AS
-- Find the schema ID for the tenant that owns this schema
    DECLARE @OwnerSchemaId int
    EXEC @OwnerSchemaId = proc_MSS_GetOwnerSchemaId @SchemaId
    SELECT count(*) AS CrawledPropertyCount
        FROM dbo.MSSCrawledProperties CP
    INNER JOIN dbo.MSSCrawledPropCategory as C
        ON CP.Propset = C.Propset
    LEFT OUTER JOIN dbo.MSSCrawledPropertyAccess A
        ON CP.CrawledPropertyId = A.CrawledPropertyId
    LEFT OUTER JOIN dbo.MSSSchemaPropertyMappings as M
        ON CP.CrawledPropertyId = M.CrawledPropertyId
        AND M.SchemaId = 0
    LEFT OUTER JOIN dbo.MSSManagedProperties MP
        ON M.PID = MP.PID
    WHERE
        CP.Propset = @Propset
        AND (CP.SchemaId IN (@OwnerSchemaId, @SchemaId)
            OR (CP.SchemaId = 0 AND COALESCE(A.SchemaId,0) = @OwnerSchemaId)
            OR (CP.SchemaId = 0 AND C.DiscoverNewProperties = 0)
            OR (MP.IsOOB IS NOT NULL AND MP.IsOOB = 1))
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddCrawledProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddCrawledProperty
GO
CREATE PROCEDURE dbo.proc_MSS_AddCrawledProperty
@Propset uniqueidentifier,
@PropertyName nvarchar (440),
@PropertyNameIsEnum bit,
@SchemaId int,
@IsMappedToContent bit,
@URI nvarchar (2048),
@CrawledPropertyId int OUTPUT
AS
DECLARE @RetVal int   SET @RetVal = 0
IF NOT EXISTS (SELECT * FROM MSSCrawledProperties WHERE Propset = @Propset
                                                   AND PropertyName = @PropertyName
                                                   AND SchemaId = @SchemaId
                                                   )
        BEGIN
            BEGIN TRANSACTION
            Insert into MSSCrawledProperties (Propset,
                                              PropertyName,
                                              PropertyNameIsEnum,
                                              SchemaId,
                                              IsMappedToContent,
                                              URI)
                        Values(@Propset, @PropertyName, @PropertyNameIsEnum, @SchemaId,
                               @IsMappedToContent, @URI)
            Select @RetVal = @@ERROR
            Select @CrawledPropertyId = @@IDENTITY
            if 0 <> @RetVal
            BEGIN
               RollBack Transaction
               return @RetVal
            END
            Commit Transaction
        END
else
    SELECT @CrawledPropertyId = CrawledPropertyId FROM MSSCrawledProperties WHERE Propset = @Propset
                                                   AND PropertyName =  @PropertyName
                                                   AND SchemaId = @SchemaId
        return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddOOBCrawledProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddOOBCrawledProperty
GO
CREATE PROCEDURE dbo.proc_MSS_AddOOBCrawledProperty
@Propset uniqueidentifier,
@PropertyName nvarchar (440),
@PropertyNameIsEnum bit,
@IsMappedToContent bit,
@URI nvarchar (2048)
AS
DECLARE @RetVal int   SET @RetVal = 0
IF NOT EXISTS (SELECT * FROM MSSCrawledProperties WHERE Propset = @Propset
                                                   AND PropertyName = @PropertyName
                                                   AND SchemaId = 0
                                                   )
        BEGIN
            BEGIN TRANSACTION
            Insert into MSSCrawledProperties (Propset,
                                              PropertyName,
                                              PropertyNameIsEnum,
                                              SchemaId,
                                              IsMappedToContent,
                                              URI)
                        Values(@Propset, @PropertyName, @PropertyNameIsEnum, 0,
                               @IsMappedToContent, @URI)
            Select @RetVal = @@ERROR
            if 0 <> @RetVal
            BEGIN
               RollBack Transaction
               return @RetVal
            END
            Commit Transaction
            return @RetVal
        END
ELSE
        BEGIN
            BEGIN TRANSACTION
            UPDATE MSSCrawledProperties SET  
            PropertyNameIsEnum = @PropertyNameIsEnum,
            IsMappedToContent = @IsMappedToContent,
            URI = @URI
            WHERE Propset = @Propset
                AND PropertyName = @PropertyName
                AND SchemaId = 0
            SELECT @RetVal = @@ERROR
            if 0 <> @RetVal
            BEGIN
                RollBack Transaction
                return @RetVal
            END
                Commit Transaction
                return @RetVal
        END
 return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteCrawledProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteCrawledProperty
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteCrawledProperty
@Propset uniqueidentifier,
@PropertyName nvarchar (440),
@SchemaId int
AS
BEGIN TRANSACTION
    Declare @RetVal int
    DELETE MSSSchemaPropertyMappings
    FROM MSSSchemaPropertyMappings INNER JOIN MSSCrawledProperties
       ON MSSSchemaPropertyMappings.CrawledPropertyId = MSSCrawledProperties.CrawledPropertyId
    WHERE @Propset = Propset
      AND @PropertyName = PropertyName
    Select @RetVal = @@ERROR
    if 0 <> @RetVal
    BEGIN
       RollBack Transaction
       return @RetVal
    END
    DELETE MSSCrawledPropertyAccess
    FROM MSSCrawledPropertyAccess INNER JOIN MSSCrawledProperties
       ON MSSCrawledPropertyAccess.CrawledPropertyId = MSSCrawledProperties.CrawledPropertyId
    WHERE @Propset = Propset
      AND @PropertyName = PropertyName
    Select @RetVal = @@ERROR
    if 0 <> @RetVal
    BEGIN
       RollBack Transaction
       return @RetVal
    END
    DELETE MSSCrawledProperties
        WHERE @Propset =  Propset
        AND @PropertyName = PropertyName
        AND @SchemaId = SchemaId
    Select @RetVal = @@ERROR
    if 0 <> @RetVal
    BEGIN
       RollBack Transaction
       return @RetVal
    END
    update MSSSchemaHighLevelProps Set LastCPDelete = CURRENT_TIMESTAMP,
                                       LastManagedPropDeleted = CURRENT_TIMESTAMP
    Select @RetVal = @@ERROR
    if 0 <> @RetVal
    BEGIN
       RollBack Transaction
       return @RetVal
    END
 COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetCrawledPropertyLastModified' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetCrawledPropertyLastModified
GO
CREATE PROCEDURE dbo.proc_MSS_SetCrawledPropertyLastModified
@crawledPropId int
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @DateNow datetime Select @DateNow = CURRENT_TIMESTAMP
Update dbo.MSSCrawledProperties set LastModified = @DateNow
            where CrawledPropertyId = @crawledPropId
SELECT @RetVal = @@ERROR
IF @RetVal = 0
begin
    Update MSSSchemaHighLevelProps set LastCPAddsBenignModified = @DateNow
    SELECT @RetVal = @@ERROR
end
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddPropertyMappingsFromIds' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddPropertyMappingsFromIds
GO
CREATE PROCEDURE dbo.proc_MSS_AddPropertyMappingsFromIds
@PID int,
@CrawledPropertyId int,
@SchemaId int
AS
DECLARE @Order  int  SET @Order = 0
DECLARE @RetVal int  SET @RetVal = 0
IF EXISTS (SELECT * FROM MSSSchemaPropertyMappings
               WHERE @PID = PID
                 AND @CrawledPropertyId = CrawledPropertyId
                 AND @SchemaId = SchemaId)
BEGIN
   return 0
END
BEGIN TRANSACTION
   select @Order = MAX(MappingOrder) from MSSSchemaPropertyMappings where @PID = PID
   if @Order is NULL
       Select @Order = 100
    else
       Select @Order = @Order + 100
    Insert Into MSSSchemaPropertyMappings
           Values(@PID, @Order, @CrawledPropertyId, @SchemaId)
    SELECT @RetVal = @@ERROR
    IF @RetVal = 0
    begin
        execute @RetVal = proc_MSS_SetCrawledPropertyLastModified @CrawledPropertyId
    end
    IF @RetVal = 0
        COMMIT TRANSACTION
    ELSE
    BEGIN
        ROLLBACK TRANSACTION
    END
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeletePropertyMappingsFromIds' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeletePropertyMappingsFromIds
GO
CREATE PROCEDURE dbo.proc_MSS_DeletePropertyMappingsFromIds
@PID int,
@CrawledPropertyId int,
@SchemaId int = 0
AS
DECLARE @Order  int  SET @Order = 0
DECLARE @RetVal int  SET @RetVal = 0
BEGIN TRANSACTION
    delete MSSSchemaPropertyMappings
           where PID = @PID and
                 CrawledPropertyId = @CrawledPropertyId and
                 SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF @RetVal = 0
    begin
        execute @RetVal = proc_MSS_SetCrawledPropertyLastModified @CrawledPropertyId
    end
    IF 0 = @RetVal
        COMMIT TRANSACTION
    ELSE
    BEGIN
        ROLLBACK TRANSACTION
    END
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeletePropertyMapping' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeletePropertyMapping
GO
CREATE PROCEDURE dbo.proc_MSS_DeletePropertyMapping
@FriendlyName nvarchar(64),
@CrawledPropset uniqueIdentifier,
@CrawledPropertyName nvarchar(440),
@SchemaId int = 0
AS
DECLARE @PID    int  SET @PID = 0
DECLARE @CrawledPropertyId int Set @CrawledPropertyId = 0
BEGIN TRANSACTION
    EXEC @PID = proc_MSS_GetManagedPropertyID @FriendlyName, @SchemaId
    if @PID = 0
    BEGIN
        select @FriendlyName, @PID
        ROLLBACK TRANSACTION
        return 11
    END
    EXEC @CrawledPropertyId = proc_MSS_GetCrawledPropertyID @CrawledPropset, @CrawledPropertyName, @SchemaId
    if @CrawledPropertyId = 0
    BEGIN
       select @CrawledPropset, @CrawledPropertyName, @CrawledPropertyId
       ROLLBACK TRANSACTION
       return 13
    END
    exec proc_MSS_DeletePropertyMappingsFromIds @PID, @CrawledPropertyId, @SchemaId
COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetCrawledPropertyMapToContent' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetCrawledPropertyMapToContent
GO
CREATE PROCEDURE dbo.proc_MSS_SetCrawledPropertyMapToContent
@crawledPropId int,
@IsMappedToContent bit
AS
DECLARE @RetVal int  SET @RetVal = 0
Update dbo.MSSCrawledProperties set IsMappedToContent = @IsMappedToContent,
                                    LastModified = CURRENT_TIMESTAMP
        where CrawledPropertyId = @crawledPropId
SELECT @RetVal = @@ERROR
if 0 <> @RetVal
BEGIN
        RollBack Transaction
        return @RetVal
END
Update MSSSchemaHighLevelProps set LastCPAddsBenignModified = CURRENT_TIMESTAMP
SELECT @RetVal = @@ERROR
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteCrawledPropertiesUnmappedForCategory' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteCrawledPropertiesUnmappedForCategory
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteCrawledPropertiesUnmappedForCategory
@CategoryName nvarchar(64),
@SchemaId int
AS
BEGIN TRANSACTION
        Declare @RetVal int
        Delete dbo.MSSCrawledProperties
               Where CrawledPropertyId in
               ( Select CP.CrawledPropertyId
                  From MSSCrawledProperties as CP
                  INNER JOIN dbo.MSSCrawledPropCategory as C
                     on CP.Propset = C.Propset
                  WHERE C.CategoryName = @CategoryName
                    AND CP.SchemaId = @SchemaId
                    AND CP.IsMappedToContent = 0
                    AND NOT EXISTS
                      ( Select * from MSSSchemaPropertyMappings
                        Where CrawledPropertyId = CP.CrawledPropertyId )
               )
    Select @RetVal = @@ERROR
    if 0 <> @RetVal
    BEGIN
       RollBack Transaction
       return @RetVal
    END
    update MSSSchemaHighLevelProps Set LastCPDelete = CURRENT_TIMESTAMP
    Select @RetVal = @@ERROR
    if 0 <> @RetVal
    BEGIN
       RollBack Transaction
       return @RetVal
    END
COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledProperty
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledProperty
@Propset uniqueidentifier,
@PropertyName nvarchar(440),
@SchemaId int = 0
AS
    DECLARE @TenantSchemaId as int
    EXEC @TenantSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
    SELECT Top 1
        CAT.CategoryName,
        CP.Propset,
        CP.PropertyName,
        CP.PropertyNameIsEnum,
        CP.SchemaId AS SchemaId,
        CP.IsMappedToContent,
        CP.CrawledPropertyId
    FROM
        dbo.MSSCrawledProperties as CP
    INNER JOIN dbo.MSSCrawledPropCategory as CAT
        on CP.Propset = CAT.Propset
    WHERE
        CP.Propset = @Propset
        and CP.PropertyName = @PropertyName
        and CP.SchemaId IN (0, @SchemaId, @TenantSchemaId)
    ORDER BY CP.SchemaId DESC
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledPropertyWithAccessControl' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledPropertyWithAccessControl
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledPropertyWithAccessControl
@Propset uniqueidentifier,
@PropertyName nvarchar(440),
@SchemaId int = 0
AS
    -- Find the schema ID for the tenant that owns this schema
    DECLARE @OwnerSchemaId int
    EXEC @OwnerSchemaId = proc_MSS_GetOwnerSchemaId @SchemaId
    SELECT Top 1
        CAT.CategoryName,
        CP.Propset,
        CP.PropertyName,
        CP.PropertyNameIsEnum,
        CP.SchemaId AS SchemaId,
        CP.IsMappedToContent,
        CP.CrawledPropertyId
    FROM
        dbo.MSSCrawledProperties as CP
    INNER JOIN dbo.MSSCrawledPropCategory as CAT
        on CP.Propset = CAT.Propset
    LEFT OUTER JOIN dbo.MSSCrawledPropertyAccess as A
        on CP.CrawledPropertyId = A.CrawledPropertyId
        AND A.SchemaId = @OwnerSchemaId
    LEFT OUTER JOIN dbo.MSSSchemaPropertyMappings as M
        ON CP.CrawledPropertyId = M.CrawledPropertyId
        AND M.SchemaId = 0
    LEFT OUTER JOIN dbo.MSSManagedProperties MP
        ON M.PID = MP.PID
    WHERE
        CP.Propset = @Propset
        and CP.PropertyName = @PropertyName
        AND (CP.SchemaId IN (@OwnerSchemaId, @SchemaId)
                 OR (CP.SchemaId = 0 AND COALESCE(A.SchemaId,0) = @OwnerSchemaId)
                 OR (CP.SchemaId = 0 AND CAT.DiscoverNewProperties = 0)
                 OR (MP.IsOOB IS NOT NULL AND MP.IsOOB = 1))
    ORDER BY CP.SchemaId DESC
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetOOTBCrawledProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetOOTBCrawledProperty
GO
CREATE PROCEDURE dbo.proc_MSS_GetOOTBCrawledProperty
@Propset uniqueidentifier,
@PropertyName nvarchar(440)
AS
    SELECT Top 1
        CAT.CategoryName,
        CP.Propset,
        CP.PropertyName,
        CP.PropertyNameIsEnum,
        CP.SchemaId AS SchemaId,
        CP.IsMappedToContent,
        CP.CrawledPropertyId
    FROM
        dbo.MSSCrawledProperties as CP
    INNER JOIN dbo.MSSCrawledPropCategory as CAT
        ON CP.Propset = CAT.Propset
    LEFT OUTER JOIN dbo.MSSSchemaPropertyMappings as M
        ON CP.CrawledPropertyId = M.CrawledPropertyId
    LEFT OUTER JOIN dbo.MSSManagedProperties as MP
        ON M.PID = MP.PID
    WHERE
        CP.Propset = @Propset
        AND CP.PropertyName = @PropertyName
        AND CP.SchemaId = 0
        AND MP.IsOOB IS NOT NULL AND MP.IsOOB = 1 AND MP.SchemaId = 0 AND M.SchemaId = 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledPropertiesForOM' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledPropertiesForOM
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledPropertiesForOM
@CategoryName nvarchar(64),
@Filter nvarchar(440),
@MaxProps int,
@LastPropset uniqueIdentifier,
@LastPropertyName nvarchar(440),
@ForwardDirection bit,
@SchemaId int = 0
AS
    DECLARE @TenantSchemaId as int
    EXEC @TenantSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
    -- if @MaxProps is <=0 then read all properties
    if @MaxProps > 0
        Set ROWCOUNT @MaxProps
    -- Get indexed name of the last property
    DECLARE @LastPropertyTable table(CategoryName nvarchar(64),Propset uniqueidentifier,PropertyName nvarchar(440),PropertyNameIsEnum bit,SchemaId int,IsMappedToContent bit,CrawledPropertyId int)
    INSERT INTO @LastPropertyTable(CategoryName, Propset, PropertyName, PropertyNameIsEnum, SchemaId, IsMappedToContent, CrawledPropertyId) exec dbo.proc_MSS_GetCrawledProperty @LastPropset, @LastPropertyName, @SchemaId
    DECLARE @LastPropertyIsEnum bit
    if EXISTS (SELECT 1 FROM @LastPropertyTable)
        SET @LastPropertyIsEnum = (SELECT TOP 1 CAST(PropertyNameIsEnum AS bit) FROM @LastPropertyTable)
    else
        SET @LastPropertyIsEnum = 0
    DECLARE @LastPropertyIndexedName nvarchar(478)
    SET @LastPropertyIndexedName = (convert(nvarchar(36), @LastPropset) + ':' + (CASE WHEN @LastPropertyIsEnum = 1 THEN '#' ELSE '' END) + @LastPropertyName)
    if @ForwardDirection = 1
    BEGIN
        if @CategoryName = '%%'
            SELECT
                C.CategoryName,
                CP.Propset,
                CP.PropertyName,
                CP.PropertyNameIsEnum,
                CP.SchemaId AS SchemaId,
                CP.IsMappedToContent,
                CP.CrawledPropertyId
            FROM
                dbo.MSSCrawledProperties as CP
            INNER JOIN dbo.MSSCrawledPropCategory as C
                on CP.Propset = C.Propset
            WHERE
                CP.PropertyName Like(@Filter)
                AND (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) > @LastPropertyIndexedName COLLATE Latin1_General_BIN
                AND CP.SchemaId IN (0, @SchemaId, @TenantSchemaId)
            ORDER BY (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) COLLATE Latin1_General_BIN
        ELSE
            SELECT
                C.CategoryName,
                CP.Propset,
                CP.PropertyName,
                CP.PropertyNameIsEnum,
                CP.SchemaId AS SchemaId,
                CP.IsMappedToContent,
                CP.CrawledPropertyId
            FROM
                dbo.MSSCrawledProperties as CP
            INNER JOIN dbo.MSSCrawledPropCategory as C
                on CP.Propset = C.Propset
            WHERE
                C.CategoryName = @CategoryName
                AND CP.PropertyName Like(@Filter)
                AND (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) > @LastPropertyIndexedName COLLATE Latin1_General_BIN
                AND CP.SchemaId IN (0, @SchemaId, @TenantSchemaId)
            ORDER BY (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) COLLATE Latin1_General_BIN
    END
    else
    BEGIN
        if @CategoryName = '%%'
            SELECT
                C.CategoryName,
                CP.Propset,
                CP.PropertyName,
                CP.PropertyNameIsEnum,
                CP.SchemaId AS SchemaId,
                CP.IsMappedToContent,
                CP.CrawledPropertyId
            FROM
                dbo.MSSCrawledProperties as CP
            INNER JOIN dbo.MSSCrawledPropCategory as C
                on CP.Propset = C.Propset
            WHERE
                CP.PropertyName Like(@Filter)
                AND (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) < @LastPropertyIndexedName COLLATE Latin1_General_BIN
                AND CP.SchemaId IN (0, @SchemaId, @TenantSchemaId)
            ORDER BY (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) COLLATE Latin1_General_BIN DESC
        ELSE
            SELECT
                C.CategoryName,
                CP.Propset,
                CP.PropertyName,
                CP.PropertyNameIsEnum,
                CP.SchemaId AS SchemaId,
                CP.IsMappedToContent,
                CP.CrawledPropertyId
            FROM
                dbo.MSSCrawledProperties as CP
            INNER JOIN dbo.MSSCrawledPropCategory as C
                on CP.Propset = C.Propset
            WHERE
                C.CategoryName = @CategoryName
                AND CP.PropertyName Like(@Filter)
                AND (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) < @LastPropertyIndexedName COLLATE Latin1_General_BIN
                AND CP.SchemaId IN (0, @SchemaId, @TenantSchemaId)
            ORDER BY (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) COLLATE Latin1_General_BIN DESC
    END
        Set ROWCOUNT 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledPropertiesForOMWithAccessControl' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledPropertiesForOMWithAccessControl
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledPropertiesForOMWithAccessControl
    @CategoryName nvarchar(64),
    @Filter nvarchar(440),
    @MaxProps int,
    @LastPropset uniqueIdentifier,
    @LastPropertyName nvarchar(440),
    @ForwardDirection bit,
    @SchemaId int = 0
AS
    -- if @MaxProps is <=0 then read all properties
    if @MaxProps > 0
        Set ROWCOUNT @MaxProps
    -- Find the schema ID for the tenant that owns this schema
    DECLARE @OwnerSchemaId int
    EXEC @OwnerSchemaId = proc_MSS_GetOwnerSchemaId @SchemaId
    -- Get indexed name of the last property
    DECLARE @LastPropertyTable table(CategoryName nvarchar(64),Propset uniqueidentifier,PropertyName nvarchar(440),PropertyNameIsEnum bit,SchemaId int,IsMappedToContent bit,CrawledPropertyId int)
    INSERT INTO @LastPropertyTable(CategoryName, Propset, PropertyName, PropertyNameIsEnum, SchemaId, IsMappedToContent, CrawledPropertyId) exec dbo.proc_MSS_GetCrawledProperty @LastPropset, @LastPropertyName, @SchemaId
    DECLARE @LastPropertyIsEnum bit
    if EXISTS (SELECT 1 FROM @LastPropertyTable)
        SET @LastPropertyIsEnum = (SELECT TOP 1 CAST(PropertyNameIsEnum AS bit) FROM @LastPropertyTable)
    else
        SET @LastPropertyIsEnum = 0
    DECLARE @LastPropertyIndexedName nvarchar(478)
    SET @LastPropertyIndexedName = (convert(nvarchar(36), @LastPropset) + ':' + (CASE WHEN @LastPropertyIsEnum = 1 THEN '#' ELSE '' END) + @LastPropertyName)
    if @ForwardDirection = 1
    BEGIN
        SELECT
            C.CategoryName,
            CP.Propset,
            CP.PropertyName,
            CP.PropertyNameIsEnum,
            CP.SchemaId AS SchemaId,
            CP.IsMappedToContent,
            CP.CrawledPropertyId
        FROM
            dbo.MSSCrawledProperties as CP
        INNER JOIN dbo.MSSCrawledPropCategory as C
            on CP.Propset = C.Propset
        LEFT OUTER JOIN dbo.MSSCrawledPropertyAccess as A
            on CP.CrawledPropertyId = A.CrawledPropertyId
            AND A.SchemaId = @OwnerSchemaId
        WHERE
            (@CategoryName = '%%' OR C.CategoryName = @CategoryName)
            AND CP.PropertyName Like(@Filter)
            AND (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) > @LastPropertyIndexedName COLLATE Latin1_General_BIN
            AND (CP.SchemaId IN (@OwnerSchemaId, @SchemaId)
                 OR (CP.SchemaId = 0 AND COALESCE(A.SchemaId,0) = @OwnerSchemaId)
                 OR (CP.SchemaId = 0 AND C.DiscoverNewProperties = 0)
                 OR (CP.CrawledPropertyId IN
                        (SELECT
                            CrawledPropertyId
                         FROM
                            dbo.MSSSchemaPropertyMappings as M
                         INNER JOIN dbo.MSSManagedProperties as MP
                            ON M.PID = MP.PID
                         WHERE
                            M.SchemaId = 0 AND MP.SchemaId = 0 AND MP.IsOOB IS NOT NULL AND MP.IsOOB = 1)))
        ORDER BY (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) COLLATE Latin1_General_BIN
    END
    else
    BEGIN
        SELECT
            C.CategoryName,
            CP.Propset,
            CP.PropertyName,
            CP.PropertyNameIsEnum,
            CP.SchemaId AS SchemaId,
            CP.IsMappedToContent,
            CP.CrawledPropertyId
        FROM
            dbo.MSSCrawledProperties as CP
        INNER JOIN dbo.MSSCrawledPropCategory as C
            on CP.Propset = C.Propset
        LEFT OUTER JOIN dbo.MSSCrawledPropertyAccess as A
            on CP.CrawledPropertyId = A.CrawledPropertyId
            AND A.SchemaId = @OwnerSchemaId
        WHERE
            (@CategoryName = '%%' OR C.CategoryName = @CategoryName)
            AND CP.PropertyName Like(@Filter)
            AND (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) < @LastPropertyIndexedName COLLATE Latin1_General_BIN
            AND (CP.SchemaId IN (@OwnerSchemaId, @SchemaId)
                 OR (CP.SchemaId = 0 AND COALESCE(A.SchemaId,0) = @OwnerSchemaId)
                 OR (CP.SchemaId = 0 AND C.DiscoverNewProperties = 0)
                 OR (CP.CrawledPropertyId IN
                        (SELECT
                            CrawledPropertyId
                         FROM
                            dbo.MSSSchemaPropertyMappings as M
                         INNER JOIN dbo.MSSManagedProperties as MP
                            ON M.PID = MP.PID
                         WHERE
                            M.SchemaId = 0 AND MP.SchemaId = 0 AND MP.IsOOB IS NOT NULL AND MP.IsOOB = 1)))
        ORDER BY (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) COLLATE Latin1_General_BIN DESC
    END
    Set ROWCOUNT 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetOOTBCrawledPropertiesForOM' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetOOTBCrawledPropertiesForOM
GO
CREATE PROCEDURE dbo.proc_MSS_GetOOTBCrawledPropertiesForOM
    @CategoryName nvarchar(64),
    @Filter nvarchar(440),
    @MaxProps int,
    @LastPropset uniqueIdentifier,
    @LastPropertyName nvarchar(440),
    @ForwardDirection bit
AS
    -- if @MaxProps is <=0 then read all properties
    if @MaxProps > 0
        Set ROWCOUNT @MaxProps
    -- Get indexed name of the last property
    DECLARE @LastPropertyTable table(CategoryName nvarchar(64),Propset uniqueidentifier,PropertyName nvarchar(440),PropertyNameIsEnum bit,SchemaId int,IsMappedToContent bit,CrawledPropertyId int)
    INSERT INTO @LastPropertyTable(CategoryName, Propset, PropertyName, PropertyNameIsEnum, SchemaId, IsMappedToContent, CrawledPropertyId) exec dbo.proc_MSS_GetCrawledProperty @LastPropset, @LastPropertyName, 0
    DECLARE @LastPropertyIsEnum bit
    if EXISTS (SELECT 1 FROM @LastPropertyTable)
        SET @LastPropertyIsEnum = (SELECT TOP 1 CAST(PropertyNameIsEnum AS bit) FROM @LastPropertyTable)
    else
        SET @LastPropertyIsEnum = 0
    DECLARE @LastPropertyIndexedName nvarchar(478)
    SET @LastPropertyIndexedName = (convert(nvarchar(36), @LastPropset) + ':' + (CASE WHEN @LastPropertyIsEnum = 1 THEN '#' ELSE '' END) + @LastPropertyName)
    if @ForwardDirection = 1
    BEGIN
        SELECT
            C.CategoryName,
            CP.Propset,
            CP.PropertyName,
            CP.PropertyNameIsEnum,
            CP.SchemaId AS SchemaId,
            CP.IsMappedToContent,
            CP.CrawledPropertyId
        FROM
            dbo.MSSCrawledProperties as CP
        INNER JOIN dbo.MSSCrawledPropCategory as C
            ON CP.Propset = C.Propset
        WHERE
            (@CategoryName = '%%' OR C.CategoryName = @CategoryName)
            AND CP.PropertyName Like(@Filter)
            AND CP.SchemaId = 0
            AND CP.CrawledPropertyId IN
                (SELECT
                    CrawledPropertyId
                FROM
                    dbo.MSSSchemaPropertyMappings as M
                INNER JOIN dbo.MSSManagedProperties as MP
                    ON M.PID = MP.PID
                WHERE
                    M.SchemaId = 0 AND MP.SchemaId = 0 AND MP.IsOOB IS NOT NULL AND MP.IsOOB = 1)
            AND (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) > @LastPropertyIndexedName COLLATE Latin1_General_BIN
        ORDER BY (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) COLLATE Latin1_General_BIN
    END
    else
    BEGIN
        SELECT
            C.CategoryName,
            CP.Propset,
            CP.PropertyName,
            CP.PropertyNameIsEnum,
            CP.SchemaId AS SchemaId,
            CP.IsMappedToContent,
            CP.CrawledPropertyId
        FROM
            dbo.MSSCrawledProperties as CP
        INNER JOIN dbo.MSSCrawledPropCategory as C
            ON CP.Propset = C.Propset
        WHERE
            (@CategoryName = '%%' OR C.CategoryName = @CategoryName)
            AND CP.PropertyName Like(@Filter)
            AND CP.SchemaId = 0
            AND CP.CrawledPropertyId IN
                (SELECT
                    CrawledPropertyId
                FROM
                    dbo.MSSSchemaPropertyMappings as M
                INNER JOIN dbo.MSSManagedProperties as MP
                    ON M.PID = MP.PID
                WHERE
                    M.SchemaId = 0 AND MP.SchemaId = 0 AND MP.IsOOB IS NOT NULL AND MP.IsOOB = 1)
            AND (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) < @LastPropertyIndexedName COLLATE Latin1_General_BIN
        ORDER BY (convert(NVARCHAR(36), CP.Propset) + ':' + (CASE WHEN CP.PropertyNameIsEnum = 1 THEN '#' ELSE '' END) + CP.PropertyName) COLLATE Latin1_General_BIN DESC
    END
    Set ROWCOUNT 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledPropertiesAllForCategory' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledPropertiesAllForCategory
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledPropertiesAllForCategory
@CategoryName nvarchar(64),
@SchemaId int = 0
AS
DECLARE @TenantSchemaId as int
EXEC @TenantSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
        SELECT
            C.CategoryName,
            CP.Propset,
            CP.PropertyName,
            CP.PropertyNameIsEnum,
            CP.SchemaId AS SchemaId,
            CP.IsMappedToContent,
            CP.CrawledPropertyId
        FROM
            dbo.MSSCrawledProperties as CP
        INNER JOIN dbo.MSSCrawledPropCategory as C
            on CP.Propset = C.Propset
        WHERE
            C.CategoryName = @CategoryName
            AND CP.SchemaId IN (0, @SchemaId, @TenantSchemaId)
        ORDER BY CP.PropertyName, CP.Propset
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledPropertiesAllForCategoryWithAccessControl' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledPropertiesAllForCategoryWithAccessControl
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledPropertiesAllForCategoryWithAccessControl
    @CategoryName nvarchar(64),
    @SchemaId int = 0
AS
    -- Find the schema ID for the tenant that owns this schema
    DECLARE @OwnerSchemaId int
    EXEC @OwnerSchemaId = proc_MSS_GetOwnerSchemaId @SchemaId
        SELECT
            C.CategoryName,
            CP.Propset,
            CP.PropertyName,
            CP.PropertyNameIsEnum,
            CP.SchemaId AS SchemaId,
            CP.IsMappedToContent,
            CP.CrawledPropertyId
        FROM
            dbo.MSSCrawledProperties as CP
        INNER JOIN dbo.MSSCrawledPropCategory as C
            on CP.Propset = C.Propset
        LEFT OUTER JOIN dbo.MSSCrawledPropertyAccess as A
            on CP.CrawledPropertyId = A.CrawledPropertyId
            AND A.SchemaId = @OwnerSchemaId
        LEFT OUTER JOIN dbo.MSSSchemaPropertyMappings as M
            ON CP.CrawledPropertyId = M.CrawledPropertyId
            AND M.SchemaId = 0
        LEFT OUTER JOIN dbo.MSSManagedProperties MP
            ON M.PID = MP.PID
        WHERE
            C.CategoryName = @CategoryName
            AND (CP.SchemaId IN (@OwnerSchemaId, @SchemaId)
                 OR (CP.SchemaId = 0 AND COALESCE(A.SchemaId,0) = @OwnerSchemaId)
                 OR (CP.SchemaId = 0 AND C.DiscoverNewProperties = 0)
                 OR (MP.IsOOB IS NOT NULL AND MP.IsOOB = 1))
        ORDER BY CP.PropertyName, CP.Propset
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetOOTBCrawledPropertiesAllForCategory' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetOOTBCrawledPropertiesAllForCategory
GO
CREATE PROCEDURE dbo.proc_MSS_GetOOTBCrawledPropertiesAllForCategory
@CategoryName nvarchar(64)
AS
    SELECT
        C.CategoryName,
        CP.Propset,
        CP.PropertyName,
        CP.PropertyNameIsEnum,
        CP.SchemaId AS SchemaId,
        CP.IsMappedToContent,
        CP.CrawledPropertyId
    FROM
        dbo.MSSCrawledProperties as CP
    INNER JOIN dbo.MSSCrawledPropCategory as C
        on CP.Propset = C.Propset
    WHERE
        C.CategoryName = @CategoryName
        AND CP.SchemaId = 0
        AND CP.CrawledPropertyId IN
            (SELECT
                CrawledPropertyId
            FROM
                dbo.MSSSchemaPropertyMappings as M
            INNER JOIN dbo.MSSManagedProperties as MP
                ON M.PID = MP.PID
            WHERE
                M.SchemaId = 0 AND MP.SchemaId = 0 AND MP.IsOOB IS NOT NULL AND MP.IsOOB = 1)
    ORDER BY CP.PropertyName, CP.Propset
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledPropertiesUnmappedForCategory' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledPropertiesUnmappedForCategory
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledPropertiesUnmappedForCategory
@CategoryName nvarchar(64),
@SchemaId int = 0
AS
DECLARE @TenantSchemaId as int
EXEC @TenantSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
        SELECT
            C.CategoryName,
            CP.Propset,
            CP.PropertyName,
            CP.PropertyNameIsEnum,
            CP.IsMappedToContent,
            CP.CrawledPropertyId
        FROM
            dbo.MSSCrawledProperties as CP
        INNER JOIN dbo.MSSCrawledPropCategory as C
            on CP.Propset = C.Propset
        WHERE
            C.CategoryName = @CategoryName
            AND CP.SchemaId IN (0, @SchemaId, @TenantSchemaId)
            AND CP.IsMappedToContent = 0
            AND NOT EXISTS
              ( Select * from MSSSchemaPropertyMappings m
                LEFT OUTER JOIN MSSManagedPropOverrides AS teno
                    ON m.PID = teno.PID AND teno.SchemaId = @TenantSchemaId
                LEFT OUTER JOIN MSSManagedPropOverrides AS sco
                    ON m.PID = sco.PID AND sco.SchemaId = @SchemaId
                WHERE m.CrawledPropertyId = CP.CrawledPropertyId
                    AND m.SchemaId IN (0, @SchemaId, @TenantSchemaId)
                    AND ( COALESCE(sco.MappingsOverridden,0) = 0 OR m.SchemaId = @SchemaId )
                    AND ( COALESCE(teno.MappingsOverridden,0) = 0 OR m.SchemaId = @TenantSchemaId )
               )
        ORDER BY CP.PropertyName, CP.Propset
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetLocallyReferencedGlobalCrawledProperties' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetLocallyReferencedGlobalCrawledProperties
GO
CREATE PROCEDURE dbo.proc_MSS_GetLocallyReferencedGlobalCrawledProperties
AS
    SELECT DISTINCT
        c.CategoryName,
        cp.Propset,
        cp.PropertyName,
        cp.PropertyNameIsEnum,
        cp.SchemaId AS SchemaId,
        cp.IsMappedToContent,
        cp.CrawledPropertyId
        FROM MSSCrawledProperties as cp
        INNER JOIN MSSCrawledPropCategory as c
            ON cp.Propset = c.Propset
        INNER JOIN MSSSchemaPropertyMappings as m
            ON m.CrawledPropertyId = cp.CrawledPropertyId
        LEFT OUTER JOIN MSSSchemaPropertyMappings gm
            ON gm.CrawledPropertyId = cp.CrawledPropertyId
                AND gm.SchemaId = 0
        WHERE m.SchemaId != 0
            AND cp.SchemaId = 0
            AND gm.PID is NULL
        ORDER BY cp.PropertyName, cp.Propset
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledPropertyID' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledPropertyID
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledPropertyID
@Propset uniqueidentifier,
@PropertyName nvarchar(440),
@SchemaId int = 0
AS
DECLARE @CrawledPropertyId AS int
DECLARE @TenantSchemaId as int
EXEC @TenantSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
SELECT @CrawledPropertyId = CP.CrawledPropertyId FROM
(
         SELECT TOP 1
           CP.CrawledPropertyId as CrawledPropertyId,
         CASE
            WHEN CP.SchemaId = 0 THEN 2
            WHEN CP.SchemaId = @TenantSchemaId THEN 1
            WHEN CP.SchemaId = @SchemaId THEN 0
          END AS Ordering
        FROM
           dbo.MSSCrawledProperties as CP
        WHERE
           CP.Propset          = @Propset
           AND CP.PropertyName = @PropertyName
           AND CP.SchemaId IN (0, @TenantSchemaId, @SchemaId)
        ORDER BY Ordering
) AS CP
 RETURN @CrawledPropertyId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetEffectiveSchemaIdForManagedPropertyMappings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetEffectiveSchemaIdForManagedPropertyMappings
GO
CREATE PROCEDURE dbo.proc_MSS_GetEffectiveSchemaIdForManagedPropertyMappings
@PID int,
@SchemaId int
AS
DECLARE @PropertyDefinedInSchema AS int;
SELECT @PropertyDefinedInSchema = SchemaId FROM MSSManagedProperties WHERE PID=@PID;
DECLARE @ParentSchemaId AS int;
EXEC @ParentSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId;
DECLARE @MappingsOverridden AS bit;
SELECT @MappingsOverridden = MappingsOverridden FROM MSSManagedPropOverrides
WHERE PID = @PID AND SchemaId = @SchemaId
IF (@MappingsOverridden > 0 OR @SchemaId=0 OR @SchemaId=@PropertyDefinedInSchema)
    -- Mappings are overridden in the requested schema, the global schema is requested, or the property is defined in the schema requested
    return @SchemaId;
ELSE
BEGIN
    SELECT @MappingsOverridden = MappingsOverridden FROM MSSManagedPropOverrides
    WHERE PID = @PID AND SchemaId = @ParentSchemaId
    IF (@MappingsOverridden > 0 OR @ParentSchemaId=0 OR @ParentSchemaId=@PropertyDefinedInSchema)
        -- Mappings are overridden in the parent schema, the parent schema is the global schema, or the property is defined in the parent schema
        return @ParentSchemaId;
    ELSE
        -- Mappings aren't overridden neither in site collection nor tenant, use the global schema
        return 0;
END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddPropertyMapping' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddPropertyMapping
GO
CREATE PROCEDURE dbo.proc_MSS_AddPropertyMapping
@FriendlyName nvarchar(64),
@CrawledPropset uniqueIdentifier,
@CrawledPropertyName nvarchar(440),
@SchemaId int = 0
AS
DECLARE @PID    int  SET @PID = 0
DECLARE @CrawledPropertyId int Set @CrawledPropertyId = 0
BEGIN TRANSACTION
    EXEC @PID = proc_MSS_GetManagedPropertyID @FriendlyName, @SchemaId
    if @PID = 0
    BEGIN
        select @FriendlyName, @PID
        ROLLBACK TRANSACTION
        return 11
    END
    EXEC @CrawledPropertyId = proc_MSS_GetCrawledPropertyID @CrawledPropset, @CrawledPropertyName, @SchemaId
    if @CrawledPropertyId = 0
    BEGIN
       select @CrawledPropset, @CrawledPropertyName, @CrawledPropertyId
       ROLLBACK TRANSACTION
       return 13
    END
    exec proc_MSS_AddPropertyMappingsFromIds @PID, @CrawledPropertyId, @SchemaId
COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddMappingToPendingTable' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddMappingToPendingTable
GO
CREATE PROCEDURE dbo.proc_MSS_AddMappingToPendingTable
@PID int,
@CrawledPropset uniqueIdentifier,
@CrawledPropertyName nvarchar(440),
@SchemaId int
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @CrawledPropertyId int Set @CrawledPropertyId = 0
DECLARE @Order  int  SET @Order = 0
BEGIN TRANSACTION
    EXEC @CrawledPropertyId = proc_MSS_GetCrawledPropertyID @CrawledPropset, @CrawledPropertyName, @SchemaId
    if @CrawledPropertyId = 0
    BEGIN
       select @CrawledPropset, @CrawledPropertyName, @CrawledPropertyId
       ROLLBACK TRANSACTION
       return 13
    END
    select @Order = MAX(MappingOrder) from MSSSchemaPropertyMappingsPending
          where @PID = PID
           AND SchemaId = @SchemaId
    if @Order is NULL
       Select @Order = 100
    else
       Select @Order = @Order + 100
    Insert Into MSSSchemaPropertyMappingsPending
           Values(@PID, @Order, @CrawledPropertyId, @SchemaId)
    SELECT @RetVal = @@ERROR
    IF 0 = @RetVal
        COMMIT TRANSACTION
    ELSE
    BEGIN
        ROLLBACK TRANSACTION
    END
return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetPendingMappings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetPendingMappings
GO
CREATE PROCEDURE dbo.proc_MSS_SetPendingMappings
@PID int,
@SchemaId int
AS
DECLARE @RetVal int  SET @RetVal = 0
BEGIN TRANSACTION
    Delete MSSSchemaPropertyMappings where @PID = PID and SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF 0 != @RetVal
    BEGIN
        ROLLBACK TRANSACTION
        return @RetVal
    END
    Insert Into MSSSchemaPropertyMappings
           select PID, MappingOrder, CrawledPropertyId, SchemaId From MSSSchemaPropertyMappingsPending
           Where @PID = PID AND SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF 0 != @RetVal
    BEGIN
        ROLLBACK TRANSACTION
        return @RetVal
    END
    DECLARE @dtNow datetime Set @dtNow = CURRENT_TIMESTAMP
    Update MSSCrawledProperties
        set LastModified = @dtNow
        where CrawledPropertyId IN
           ( Select CrawledPropertyId
             from MSSSchemaPropertyMappingsPending
             where @PID = PID AND SchemaId = @SchemaId )
    SELECT @RetVal = @@ERROR
    IF 0 != @RetVal
    BEGIN
        ROLLBACK TRANSACTION
        return @RetVal
    END
    Delete MSSSchemaPropertyMappingsPending where @PID = PID AND SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF 0 != @RetVal
    BEGIN
        ROLLBACK TRANSACTION
        return @RetVal
    END
    Update MSSSchemaHighLevelProps set LastCPAddsBenignModified = @dtNow
    SELECT @RetVal = @@ERROR
    if ( 0 != @RetVal )
    BEGIN
        ROLLBACK TRANSACTION
        return @RetVal
    END
    COMMIT Transaction
    return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeletePropertyMappingsPendingForManagedProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeletePropertyMappingsPendingForManagedProperty
GO
CREATE PROCEDURE dbo.proc_MSS_DeletePropertyMappingsPendingForManagedProperty
@PID int,
@SchemaId int
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @DateNow datetime Select @DateNow = CURRENT_TIMESTAMP
BEGIN TRANSACTION
    delete MSSSchemaPropertyMappingsPending
           where PID = @PID
             AND SchemaId = @SchemaId
    SELECT @RetVal = @@ERROR
    IF 0 = @RetVal
    BEGIN
        COMMIT TRANSACTION
    END
    ELSE
    BEGIN
        ROLLBACK TRANSACTION
    END
    return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeletePropertyMappingsForManagedProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeletePropertyMappingsForManagedProperty
GO
CREATE PROCEDURE dbo.proc_MSS_DeletePropertyMappingsForManagedProperty
@PID int,
@SchemaId int
AS
DECLARE @RetVal int  SET @RetVal = 0
DECLARE @DateNow datetime Select @DateNow = CURRENT_TIMESTAMP
BEGIN TRANSACTION
    Update dbo.MSSCrawledProperties set LastModified = @DateNow
           where CrawledPropertyId in
           ( Select CrawledPropertyId
             From   dbo.MSSSchemaPropertyMappings
             Where  PID = @PID
                AND (SchemaId = @SchemaId OR @SchemaId = 0)
            )
    SELECT @RetVal = @@ERROR
    IF 0 != @RetVal
    BEGIN
        ROLLBACK TRANSACTION
        return @RetVal
    END
    delete MSSSchemaPropertyMappings
           where PID = @PID
             AND (SchemaId = @SchemaId OR @SchemaId = 0)
    SELECT @RetVal = @@ERROR
    IF ( 0 != @RetVal )
    BEGIN
        ROLLBACK TRANSACTION
        return @RetVal
    END
    Update MSSSchemaHighLevelProps set LastCPAddsBenignModified = @DateNow
    SELECT @RetVal = @@ERROR
    IF 0 = @RetVal
    BEGIN
        COMMIT TRANSACTION
    END
    ELSE
    BEGIN
        ROLLBACK TRANSACTION
    END
    return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetPropertyMappings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetPropertyMappings
GO
CREATE PROCEDURE dbo.proc_MSS_GetPropertyMappings
@SchemaId int = 0
AS
DECLARE @TenantSchemaId as int
EXEC @TenantSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
select
    cp.Propset,
    cp.PropertyName,
    m.PID,
    m.SchemaId,
    m.MappingOrder
    From MSSSchemaPropertyMappings as m
    Inner Join MSSCrawledProperties as cp
          on m.CrawledPropertyId = cp.CrawledPropertyId
    LEFT OUTER JOIN MSSManagedPropOverrides AS teno
        ON m.PID = teno.PID AND teno.SchemaId = @TenantSchemaId
    LEFT OUTER JOIN MSSManagedPropOverrides AS sco
        ON m.PID = sco.PID AND sco.SchemaId = @SchemaId
    WHERE   m.SchemaId IN (0, @SchemaId, @TenantSchemaId)
        AND cp.SchemaId IN (0, @SchemaId, @TenantSchemaId)
        AND ( COALESCE(sco.MappingsOverridden,0) = 0 OR m.SchemaId = @SchemaId )
        AND ( COALESCE(teno.MappingsOverridden,0) = 0 OR m.SchemaId = @TenantSchemaId )
    Order By m.PID, m.MappingOrder
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetPropertyMappingsForSchemaAndParents' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetPropertyMappingsForSchemaAndParents
GO
CREATE PROCEDURE dbo.proc_MSS_GetPropertyMappingsForSchemaAndParents
@SchemaId int = 0
AS
DECLARE @ParentSchemaId AS int
EXEC @ParentSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
SELECT
    cp.Propset,
    cp.PropertyName,
    CASE WHEN m.PID IS NULL THEN o.PID ELSE m.PID END AS PID,
    CASE WHEN m.SchemaId IS NULL THEN o.SchemaId ELSE m.SchemaId END AS SchemaId,
    m.MappingOrder
FROM MSSSchemaPropertyMappings AS m
    INNER JOIN MSSCrawledProperties AS cp
        ON m.CrawledPropertyId = cp.CrawledPropertyId
    FULL OUTER JOIN MSSManagedPropOverrides AS o
        ON m.PID = o.PID AND m.SchemaId = o.SchemaId
    WHERE
    ( m.SchemaId IN (0, @ParentSchemaId, @SchemaId)
      OR o.SchemaId IN (0, @ParentSchemaId, @SchemaId) )
    AND COALESCE(o.MappingsOverridden,1) = 1
    ORDER BY SchemaId, PID, m.MappingOrder
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSchemaMappings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSchemaMappings
GO
CREATE PROCEDURE dbo.proc_MSS_GetSchemaMappings
AS
SELECT PID, MappingOrder, CrawledPropertyId
FROM MSSSchemaPropertyMappings
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetMappedCrawledProperties' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetMappedCrawledProperties
GO
CREATE PROCEDURE dbo.proc_MSS_GetMappedCrawledProperties
@pid int,
@resultsCount int,
@SchemaId int = 0
AS
DECLARE @EffectiveMappingSchemaId AS int;
EXEC @EffectiveMappingSchemaId = proc_MSS_GetEffectiveSchemaIdForManagedPropertyMappings @pid, @SchemaId;
SET ROWCOUNT @resultsCount
SELECT
    CAT.CategoryName AS CategoryName,
    CP.Propset AS Propset,
    CP.PropertyName AS PropertyName,
    CP.PropertyNameIsEnum AS PropertyNameIsEnum,
    CP.IsMappedToContent AS IsMappedToContent,
    CP.CrawledPropertyId AS CrawledPropertyId,
    CP.SchemaId AS SchemaId
FROM
    dbo.MSSCrawledProperties as CP
INNER JOIN dbo.MSSSchemaPropertyMappings as M
    on M.CrawledPropertyId = CP.CrawledPropertyId
INNER JOIN dbo.MSSCrawledPropCategory as CAT
    on CP.Propset = CAT.Propset
WHERE M.PID = @pid AND M.SchemaId = @EffectiveMappingSchemaId
ORDER BY M.MappingOrder
SET ROWCOUNT 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetMappedCrawledPropertiesWithAccessControl' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetMappedCrawledPropertiesWithAccessControl
GO
CREATE PROCEDURE dbo.proc_MSS_GetMappedCrawledPropertiesWithAccessControl
@pid int,
@resultsCount int,
@SchemaId int = 0
AS
DECLARE @EffectiveMappingSchemaId AS int;
EXEC @EffectiveMappingSchemaId = proc_MSS_GetEffectiveSchemaIdForManagedPropertyMappings @pid, @SchemaId;
-- Find the schema ID for the tenant that owns this schema
    DECLARE @OwnerSchemaId int
    EXEC @OwnerSchemaId = proc_MSS_GetOwnerSchemaId @SchemaId
SET ROWCOUNT @resultsCount
SELECT DISTINCT
    CAT.CategoryName AS CategoryName,
    CP.Propset AS Propset,
    CP.PropertyName AS PropertyName,
    CP.PropertyNameIsEnum AS PropertyNameIsEnum,
    CP.IsMappedToContent AS IsMappedToContent,
    CP.CrawledPropertyId AS CrawledPropertyId,
    CP.SchemaId AS SchemaId,
    M.MappingOrder AS MappingOrder
FROM
    dbo.MSSCrawledProperties as CP
INNER JOIN dbo.MSSSchemaPropertyMappings as M
    on M.CrawledPropertyId = CP.CrawledPropertyId
INNER JOIN dbo.MSSCrawledPropCategory as CAT
    on CP.Propset = CAT.Propset
LEFT OUTER JOIN dbo.MSSCrawledPropertyAccess as A
    on CP.CrawledPropertyId = A.CrawledPropertyId
    AND A.SchemaId = @OwnerSchemaId
LEFT OUTER JOIN dbo.MSSManagedProperties MP
    ON M.PID = MP.PID
LEFT OUTER JOIN dbo.MSSSchemaPropertyMappings OOBMappings
    on OOBMappings.CrawledPropertyId = CP.CrawledPropertyId AND OOBMappings.SchemaId = 0
LEFT OUTER JOIN dbo.MSSManagedProperties OOBMPs
    on OOBMPs.PID = OOBMappings.PID
WHERE M.PID = @pid AND M.SchemaId = @EffectiveMappingSchemaId
    AND (CP.SchemaId IN (@OwnerSchemaId, @SchemaId)
        OR (CP.SchemaId = 0 AND COALESCE(A.SchemaId,0) = @OwnerSchemaId)
        OR (CP.SchemaId = 0 AND CAT.DiscoverNewProperties = 0)
        OR (M.SchemaId = 0 AND MP.IsOOB IS NOT NULL AND MP.IsOOB = 1)
        OR (OOBMPs.IsOOB IS NOT NULL AND OOBMPs.IsOOB = 1))
ORDER BY M.MappingOrder
SET ROWCOUNT 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetMappedOOTBCrawledProperties' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetMappedOOTBCrawledProperties
GO
CREATE PROCEDURE dbo.proc_MSS_GetMappedOOTBCrawledProperties
@pid int,
@resultsCount int
AS
SET ROWCOUNT @resultsCount
SELECT DISTINCT
    CAT.CategoryName AS CategoryName,
    CP.Propset AS Propset,
    CP.PropertyName AS PropertyName,
    CP.PropertyNameIsEnum AS PropertyNameIsEnum,
    CP.IsMappedToContent AS IsMappedToContent,
    CP.CrawledPropertyId AS CrawledPropertyId,
    CP.SchemaId AS SchemaId,
    M.MappingOrder AS MappingOrder
FROM
    dbo.MSSCrawledProperties as CP
INNER JOIN dbo.MSSSchemaPropertyMappings as M
    on M.CrawledPropertyId = CP.CrawledPropertyId
INNER JOIN dbo.MSSCrawledPropCategory as CAT
    on CP.Propset = CAT.Propset
LEFT OUTER JOIN dbo.MSSManagedProperties MP
    ON M.PID = MP.PID
WHERE M.PID = @pid AND M.SchemaId = 0
    AND MP.IsOOB IS NOT NULL AND MP.IsOOB = 1
    AND MP.SchemaId = 0 AND CP.SchemaId = 0
ORDER BY M.MappingOrder
SET ROWCOUNT 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetMappingsForMangedProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetMappingsForMangedProperty  
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetMappingsForManagedProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetMappingsForManagedProperty
GO
CREATE PROCEDURE dbo.proc_MSS_GetMappingsForManagedProperty
@pid int,
@SchemaId int = 0
AS
DECLARE @EffectiveMappingSchemaId AS int;
EXEC @EffectiveMappingSchemaId = proc_MSS_GetEffectiveSchemaIdForManagedPropertyMappings @pid, @SchemaId;
SELECT cp.Propset, cp.PropertyName, m.SchemaId, m.MappingOrder
FROM MSSSchemaPropertyMappings AS m
INNER JOIN MSSCrawledProperties AS cp
    ON m.CrawledPropertyId = cp.CrawledPropertyId
WHERE m.PID = @pid AND m.SchemaId = @EffectiveMappingSchemaId
ORDER BY m.MappingOrder
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetMappingsForCrawledProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetMappingsForCrawledProperty
GO
CREATE PROCEDURE dbo.proc_MSS_GetMappingsForCrawledProperty
@CrawledPropertyId int,
@SchemaId int
AS
DECLARE @TenantSchemaId as int
EXEC @TenantSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
select FriendlyName
    From MSSSchemaPropertyMappings as m
    Inner Join MSSManagedProperties as MP
     on m.PID = MP.PID
    Left Outer Join MSSManagedPropOverrides as o
     on m.PID = o.PID
    Where m.CrawledPropertyId= @CrawledPropertyId
     AND COALESCE(o.SchemaId,0) IN (0, @SchemaId, @TenantSchemaId)
     AND (
       -- Mapping belongs to given schema - always choose
       m.SchemaId = @SchemaId
       -- Global or tenantglobal mapping, and mappings are not overridden for given schema (tenant or site collection)
          OR (m.SchemaId IN (0, @TenantSchemaId) AND COALESCE(o.MappingsOverridden,0) = 0)
     )
    Order By MP.FriendlyName
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetMappingsForCrawledPropertyWithAccessControl' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetMappingsForCrawledPropertyWithAccessControl
GO
CREATE PROCEDURE dbo.proc_MSS_GetMappingsForCrawledPropertyWithAccessControl
@CrawledPropertyId int,
@SchemaId int
AS
DECLARE @TenantSchemaId as int
EXEC @TenantSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId
-- Find the schema ID for the tenant that owns this schema
    DECLARE @OwnerSchemaId int
    EXEC @OwnerSchemaId = proc_MSS_GetOwnerSchemaId @SchemaId
select FriendlyName
    From MSSSchemaPropertyMappings as m
    Inner Join MSSManagedProperties as MP
     on m.PID = MP.PID
    Left Outer Join MSSManagedPropOverrides as o
     on m.PID = o.PID
    LEFT OUTER JOIN dbo.MSSManagedPropertyAccess as A
     on m.PID = A.PID
     AND A.SchemaId = @OwnerSchemaId
    Where m.CrawledPropertyId= @CrawledPropertyId
     AND (
       -- Mapping belongs to given schema - always choose
       m.SchemaId = @SchemaId
       -- Global or tenantglobal mapping, and mappings are not overridden for given schema (tenant or site collection)
          OR (m.SchemaId IN (0, @TenantSchemaId) AND COALESCE(o.MappingsOverridden,0) = 0)
     )
     AND (MP.SchemaId IN (@OwnerSchemaId, @SchemaId)
               OR (MP.SchemaId = 0
                   AND COALESCE(A.SchemaId,0) = @OwnerSchemaId)
               OR MP.IsOOB = 1)
    Order By MP.FriendlyName
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetMappingsForCrawledPropertyInSchemaAndParents' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetMappingsForCrawledPropertyInSchemaAndParents
GO
CREATE PROCEDURE dbo.proc_MSS_GetMappingsForCrawledPropertyInSchemaAndParents
@CrawledPropertyId int,
@SchemaId int
AS
DECLARE @ParentSchemaId AS int;
EXEC @ParentSchemaId = proc_MSS_GetSiteCollectionOwnerTenantId @SchemaId;
SELECT DISTINCT m.PID AS PID
FROM
    MSSSchemaPropertyMappings m
    LEFT OUTER JOIN MSSManagedPropOverrides o
        ON m.PID = o.PID AND m.SchemaId = o.SchemaId
WHERE
    m.CrawledPropertyId = @CrawledPropertyId
    AND m.SchemaId IN (0, @ParentSchemaId, @SchemaId)
    AND COALESCE(o.MappingsOverridden, 1) = 1
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledPropMappingUpdates' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledPropMappingUpdates
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledPropMappingUpdates
@UpDate datetime
AS
    SELECT
        map.PID, map.MappingOrder, map.CrawledPropertyId
    FROM
        dbo.MSSSchemaPropertyMappings AS map
    INNER JOIN
        dbo.MSSCrawledProperties AS cp
    ON
        map.CrawledPropertyId = cp.CrawledPropertyId
    WHERE
        ( cp.LastModified > @UpDate  )
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GrantAccessToCrawledPropertyForTenant' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GrantAccessToCrawledPropertyForTenant
GO
CREATE PROCEDURE dbo.proc_MSS_GrantAccessToCrawledPropertyForTenant
    @CrawledPropertyId int,
    @SchemaId int
AS
    DECLARE @RetVal int = 0
    BEGIN TRANSACTION
    IF NOT EXISTS (
        SELECT * FROM dbo.MSSCrawledPropertyAccess
            WHERE CrawledPropertyId = @CrawledPropertyId
            AND SchemaId = @SchemaID
    )
    BEGIN
        INSERT INTO dbo.MSSCrawledPropertyAccess (CrawledPropertyId, SchemaId)
            VALUES(@CrawledPropertyId, @SchemaId)
        IF @@ERROR = 0
        BEGIN
            SET @RetVal = 1
            COMMIT TRANSACTION
        END
        ELSE
        BEGIN
            ROLLBACK TRANSACTION
        END
    END
    ELSE
        ROLLBACK TRANSACTION
    return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GrantAccessToManagedPropertyForTenant' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GrantAccessToManagedPropertyForTenant
GO
CREATE PROCEDURE dbo.proc_MSS_GrantAccessToManagedPropertyForTenant
    @PID int,
    @SchemaId int
AS
    DECLARE @RetVal int = 0
    BEGIN TRANSACTION
    IF NOT EXISTS (
        SELECT * FROM dbo.MSSManagedPropertyAccess
            WHERE PID = @PID
            AND SchemaId = @SchemaID
    )
    BEGIN
        INSERT INTO dbo.MSSManagedPropertyAccess (PID, SchemaId)
            VALUES(@PID, @SchemaId)
        IF @@ERROR = 0
        BEGIN
            SET @RetVal = 1
            COMMIT TRANSACTION
        END
        ELSE
        BEGIN
            ROLLBACK TRANSACTION
        END
    END
    ELSE
        ROLLBACK TRANSACTION
    return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSchemaParameters' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSchemaParameters
GO
CREATE PROCEDURE dbo.proc_MSS_GetSchemaParameters
AS
select ParamName, IsString, strValue, fltValue from MSSSchemaParameters
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSchemaParameter' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSchemaParameter
GO
CREATE PROCEDURE dbo.proc_MSS_GetSchemaParameter
(
    @ParamName    nvarchar(40),
    @IsString     bit OUTPUT,
    @strValue     nvarchar(256) OUTPUT,
    @fltValue     float OUTPUT
)
AS
    SELECT
        @IsString = IsString, @strValue = strValue, @fltValue = fltValue
    FROM
        dbo.MSSSchemaParameters
    WHERE
        ParamName = @ParamName
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSchemaRankingParameters' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSchemaRankingParameters
GO
CREATE PROCEDURE dbo.proc_MSS_GetSchemaRankingParameters
AS
select ParamName, IsString, strValue, fltValue from MSSSchemaParameters
    WHERE ParamName IN
    ('UseInterSiteAnchorText', 'PrecalcTopSize', 'UsePrecalculation'
    )
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetSchemaParameter' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetSchemaParameter
GO
CREATE PROCEDURE dbo.proc_MSS_SetSchemaParameter
@ParamName nvarchar(40),
@IsString     bit,
@strValue     nvarchar(256),
@fltValue     float
AS
DECLARE @NameResult  nvarchar(40)
DECLARE @RetVal int  SET @RetVal = 0
BEGIN TRANSACTION
   select @NameResult=ParamName from MSSSchemaParameters where @ParamName  = ParamName
   if @NameResult is NULL
        Insert into MSSSchemaParameters Values( @ParamName, @IsString, @strValue, @fltValue )
   else
        Update MSSSchemaParameters Set IsString = @IsString,
                                             strValue = @strValue,
                                             fltValue = @fltValue
                                        where ParamName = @ParamName
   SELECT @RetVal = @@ERROR
   IF @RetVal = 0
   begin
       update MSSSchemaHighLevelProps set LastGlobalProps = CURRENT_TIMESTAMP
       SELECT @RetVal = @@ERROR
   end
   if ( 0 = @RetVal )
          COMMIT TRANSACTION
   else
          ROLLBACK TRANSACTION
   return @RetVal
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSchemaHighLevelInfo' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSchemaHighLevelInfo
GO
CREATE PROCEDURE dbo.proc_MSS_GetSchemaHighLevelInfo
AS
SELECT TOP 1  LastCatChange,
                    LastCPDelete,
                    LastCPAddsBenignModified,
                    LastManagedProp,
                    LastGlobalProps,
                    LastManagedPropDeleted,
                    LastForceIndexConfigUpdate,
                    ForceChangeSchemaVersion
   FROM dbo.MSSSchemaHighLevelProps
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ForceIndexConfigUpdate' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ForceIndexConfigUpdate
GO
CREATE PROCEDURE dbo.proc_MSS_ForceIndexConfigUpdate
AS
UPDATE
    dbo.MSSSchemaHighLevelProps
SET
    LastForceIndexConfigUpdate = CURRENT_TIMESTAMP
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetUserPreference' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetUserPreference
GO
CREATE PROCEDURE dbo.proc_MSS_SetUserPreference
(
    @TenantId    uniqueidentifier,
    @UserID varbinary(512),
    @Preference nvarchar(MAX),
    @UserName NVARCHAR(450),
    @EnableQuerySuggestions BIT,
    @EnablePersonalSuggestions BIT,
    @Version int
)
AS
BEGIN TRANSACTION
    DECLARE @ver int
    --Get current db version
    SELECT @ver = [Version] FROM MSSUserPreference WITH(SERIALIZABLE, XLOCK) WHERE UserID = @UserID AND (TenantId = @TenantId OR (TenantId IS NULL AND @TenantId IS NULL))
    IF @ver is not null
    BEGIN
        IF @Version = @ver
        BEGIN
            --Record exists and version matches, so do the update
            UPDATE MSSUserPreference
            SET Preference = @Preference, EnableQuerySuggestions = @EnableQuerySuggestions, EnablePersonalSuggestions= @EnablePersonalSuggestions,
                [Version] = @Version + 1, LastTouch = GETUTCDATE()
            WHERE UserID = @UserID AND (TenantId = @TenantId OR (TenantId IS NULL AND @TenantId IS NULL))
            --Select the new db version
            SELECT @Version + 1 AS [Version]
        END
        ELSE
        BEGIN
            --Record exists but version does not match, can't do the update.
            --Select the version passed in to singal update error
            SELECT @Version AS [Version]
        END
    END
    ELSE
    BEGIN
        --Record does not exist, so insert it.
        INSERT INTO MSSUserPreference (TenantId, UserID, Preference, [Version], ClearClickHistory, UserName, EnableQuerySuggestions, EnablePersonalSuggestions, LastTouch)
        VALUES (@TenantId, @UserID, @Preference, @Version + 1, '2/12/1996', @UserName, @EnableQuerySuggestions, @EnablePersonalSuggestions, GETUTCDATE())
        --Select the new db version
        SELECT @Version + 1 AS [Version]
    END
COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ClearUserClickHistory' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ClearUserClickHistory
GO
CREATE PROCEDURE dbo.proc_MSS_ClearUserClickHistory
(
    @TenantId    uniqueidentifier,
    @UserID varbinary(512),
    @UserName NVARCHAR(450),
    @Version int
)
AS
BEGIN TRANSACTION
    DECLARE @ver int
    --Get current db version
    SELECT @ver = [Version] FROM MSSUserPreference WITH(SERIALIZABLE, XLOCK) WHERE UserID = @UserID AND (TenantId = @TenantId OR (TenantId IS NULL AND @TenantId IS NULL))
    IF @ver is not null
    BEGIN
        IF @Version = @ver
        BEGIN
            --Record exists and version matches, so do the update
            UPDATE MSSUserPreference
            SET ClearClickHistory = GETUTCDATE(), [Version] = @Version + 1, LastTouch = GETUTCDATE()
            WHERE UserID = @UserID AND (TenantId = @TenantId OR (TenantId IS NULL AND @TenantId IS NULL))
            --Select the new db version
            SELECT @Version + 1 AS [Version]
        END
        ELSE
        BEGIN
            --Record exists but version does not match, can't do the update.
            --Select the version passed in to singal update error
            SELECT @Version AS [Version]
        END
    END
    ELSE
    BEGIN
        --Record does not exist, so insert it.
        INSERT INTO MSSUserPreference (TenantId, UserID, Preference, [Version], ClearClickHistory, UserName, EnableQuerySuggestions, EnablePersonalSuggestions, LastTouch)
        VALUES (@TenantId, @UserID, '<u />', @Version + 1, GETUTCDATE(), @UserName, 1, 1, GETUTCDATE())
        --Select the new db version
        SELECT @Version + 1 AS [Version]
    END
COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetUserPreference' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetUserPreference
GO
CREATE PROCEDURE dbo.proc_MSS_GetUserPreference
(
    @TenantId    uniqueidentifier,
    @UserID varbinary(512)
)
AS
BEGIN TRANSACTION
    UPDATE MSSUserPreference
    SET LastTouch = GETUTCDATE()
    WHERE UserID = @UserID AND (TenantId = @TenantId OR (TenantId IS NULL AND @TenantId IS NULL))
            AND LastTouch < DATEADD(DAY, -1, GETUTCDATE())
    SELECT Preference, [Version] FROM MSSUserPreference WHERE UserID = @UserID AND (TenantId = @TenantId OR (TenantId IS NULL AND @TenantId IS NULL))
COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RemoveStaleUserPreference' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RemoveStaleUserPreference
GO
CREATE PROCEDURE dbo.proc_MSS_RemoveStaleUserPreference
(
    @DaysToKeep int
)
AS
BEGIN TRANSACTION
    DECLARE @cutoff DATETIME
    SET @cutoff = DATEADD(DAY, -@DaysToKeep, GETUTCDATE())
    DELETE FROM MSSUserPreference
    WHERE LastTouch < @cutoff
COMMIT TRANSACTION
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RemoveUserPreferencesForTenant' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RemoveUserPreferencesForTenant
GO
CREATE PROCEDURE dbo.proc_MSS_RemoveUserPreferencesForTenant
(
    @TenantId    uniqueidentifier
)
AS
    IF @TenantId IS NULL OR @TenantId = '0C37852B-34D0-418E-91C6-2AC25AF4BE5B' OR @TenantId = '00000000-0000-0000-0000-000000000000'
        RETURN
    DELETE MSSUserPreference WHERE TenantId = @TenantId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetPrivateCrawledPropertyMappings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetPrivateCrawledPropertyMappings
GO
CREATE PROCEDURE dbo.proc_MSS_GetPrivateCrawledPropertyMappings
(
    @CrawledPropertyId int
)
AS
    SELECT
        m.PID,
        m.MappingOrder
    FROM
        dbo.MSSSchemaPropertyMappings AS m
    WHERE
        m.CrawledPropertyId = @CrawledPropertyId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSpecificManagedProperties' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSpecificManagedProperties
GO
CREATE PROCEDURE dbo.proc_MSS_GetSpecificManagedProperties
AS
    SELECT
        CASE WHEN t.TenantId IS NOT NULL THEN t.TenantId ELSE s.TenantId END AS TenantId,
        s.SiteCollectionId AS SiteCollectionId,
        mp.PID AS PID,
        mp.SchemaId AS SchemaId,
        mp.FriendlyName AS FriendlyName,
        mp.PropertyDescription AS PropertyDescription,
        mp.ManagedType AS ManagedType,
        mp.FullTextQueriable AS FullTextQueriable,
        mp.Retrievable AS Retrievable,
        mp.Queryable AS Queryable,
        mp.Scoped AS Scoped,
        mp.RespectPriority AS RespectPriority,
        mp.RemoveDuplicates AS RemoveDuplicates,
        mp.NoDelete AS NoDelete,
        mp.NoMap AS NoMap,
        mp.Hidden AS Hidden,
        mp.Refinable AS Refinable,
        mp.RefinerType AS RefinerType,
        mp.Sortable AS Sortable,
        mp.UpdateGroup AS UpdateGroup,
        mp.ExtraProperties AS ExtraProperties,
        mp.Context AS Context,
        mp.HasMultipleValues AS HasMultipleValues,
        mp.NoWordBreaker AS NoWordBreaker,
        mp.NameNormalized AS NameNormalized,
        mp.IncludeInAlertSignature AS IncludeInAlertSignature,
        mp.Mapped AS Mapped,
        mp.LastModified AS LastModified,
        mp.MaxIndexedStringLength AS MaxIndexedStringLength,
        mp.MaxRetrievalLength AS MaxRetrievalLength,
        mp.DecimalPlaces AS DecimalPlaces,
        mp.OverrideHasMultipleValues AS OverrideHasMultipleValues,
        mp.Pronunciation AS Pronunciation,
        mp.NicknameExpansion AS NicknameExpansion,
        mp.TokenNormalization AS TokenNormalization,
        mp.MaxNumberOfValues AS MaxNumberOfValues,
        mp.FullTextIndex AS FullTextIndex,
        mp.ResultFallback AS ResultFallback,
        mp.URLNormalization AS URLNormalization,
        mp.RefinerAnchoring AS RefinerAnchoring,
        mp.RefinerCutoffMaxBuckets AS RefinerCutoffMaxBuckets,
        mp.RefinerDivisor AS RefinerDivisor,
        mp.RefinerIntervals AS RefinerIntervals,
        mp.RefinerResolution AS RefinerResolution,
        mp.EntityExtractorBitMap AS EntityExtractorBitMap,
        mp.SortableType AS SortableType,
        mp.IndexOptions AS IndexOptions,
        mp.SafeForAnonymous AS SafeForAnonymous,
        mp.LanguageNeutralWordBreaker AS LanguageNeutralWordBreaker,
        mp.ExpandSegments AS ExpandSegments
    FROM
        dbo.MSSManagedProperties AS mp
    LEFT OUTER JOIN
        dbo.MSSTenant AS t
    ON  mp.SchemaId = t.SchemaId
    LEFT OUTER JOIN
        dbo.MSSSiteCollection AS s
    ON  mp.SchemaId = s.SchemaId
    WHERE mp.SchemaId != 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetOverrideAliases' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetOverrideAliases
GO
CREATE PROCEDURE dbo.proc_MSS_GetOverrideAliases
AS
    SELECT
        CASE WHEN t.TenantId IS NOT NULL THEN t.TenantId ELSE s.TenantId END AS TenantId,
        s.SiteCollectionId AS SiteCollectionId,
        a.PID AS PID,
        a.Alias AS Alias
    FROM
        dbo.MSSManagedPropAliases AS a
    LEFT OUTER JOIN
        dbo.MSSTenant AS t
    ON  a.SchemaId = t.SchemaId
    LEFT OUTER JOIN
        dbo.MSSSiteCollection AS s
    ON  a.SchemaId = s.SchemaId
    WHERE a.SchemaId != 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetCrawledPropertyMappingOverrides' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetCrawledPropertyMappingOverrides
GO
CREATE PROCEDURE dbo.proc_MSS_GetCrawledPropertyMappingOverrides
AS
    SELECT
        CASE WHEN t.TenantId IS NOT NULL THEN t.TenantId ELSE s.TenantId END AS TenantId,
        s.SiteCollectionId AS SiteCollectionId,
        m.PID AS PID,
        m.MappingOrder AS MappingOrder,
        cp.PropertyName AS CrawledProperty,
        cp.Propset as PropSet
    FROM
        dbo.MSSSchemaPropertyMappings AS m
    INNER JOIN
        dbo.MSSCrawledProperties AS cp
    ON  m.CrawledPropertyId = cp.CrawledPropertyId
    LEFT OUTER JOIN
        dbo.MSSTenant AS t
    ON  m.SchemaId = t.SchemaId
    LEFT OUTER JOIN
        dbo.MSSSiteCollection AS s
    ON  m.SchemaId = s.SchemaId
    WHERE m.SchemaId != 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetManagedPropertyOverrides' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetManagedPropertyOverrides
GO
CREATE PROCEDURE dbo.proc_MSS_GetManagedPropertyOverrides
AS
    SELECT
        CASE WHEN t.TenantId IS NOT NULL THEN t.TenantId ELSE s.TenantId END AS TenantId,
        s.SiteCollectionId,
        o.PID,
        o.Name,
        o.MappingsOverridden,
        o.AliasesOverridden,
        o.Normalization,
        o.ExtraProperties,
        o.EntityExtractorBitMapMask,
        o.EntityExtractorBitMap
    FROM
        dbo.MSSManagedPropOverrides AS o
    LEFT OUTER JOIN
        dbo.MSSTenant AS t
    ON  o.SchemaId = t.SchemaId
    LEFT OUTER JOIN
        dbo.MSSSiteCollection AS s
    ON  o.SchemaId = s.SchemaId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetFallbackProperty' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetFallbackProperty
GO
CREATE PROCEDURE dbo.proc_MSS_GetFallbackProperty
(
    @PID int,
    @SchemaId int
)
AS
SET ROWCOUNT 1
(
    SELECT
        mp.FriendlyName AS Name,
        0 as Override
    FROM
        dbo.MSSManagedProperties AS mp
    WHERE
        mp.PID = @PID
    AND mp.SchemaId = @SchemaId
)
    UNION
(
    SELECT
        mpo.Name AS Name,
        1 as Override
    FROM
        MSSManagedPropOverrides as mpo
    WHERE
        mpo.PID = @PID
    AND mpo.SchemaId = @SchemaId
)   ORDER BY Override DESC
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetClientTypeMappingsInternal' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetClientTypeMappingsInternal
GO
CREATE PROCEDURE dbo.proc_MSS_GetClientTypeMappingsInternal
(
    @TenantId uniqueidentifier,
    @ClientTypeId int,
    @ClientTypeName nvarchar(100),
    @Tier int
)
AS
SET NOCOUNT ON
DECLARE @LastError INT
;WITH DefaultTenantMappings AS
(
SELECT
    C.id AS ClientTypeId,
    C.name AS ClientType,
    T.Tier AS Tier,
    T.IsSystem AS IsSystem,
    T.TenantId AS TenantId,
    T.LastModifiedTime AS LastModifiedTime
FROM
    dbo.MSSClientTypeMappings T
INNER JOIN
    dbo.MSSQLogClientType C ON T.ClientType = C.id
WHERE
    T.IsDeleted = 0 AND
    T.TenantId = '0C37852B-34D0-418E-91C6-2AC25AF4BE5B' AND
    (@ClientTypeName IS NULL OR C.name = @ClientTypeName) AND
    (@ClientTypeId IS NULL OR C.id = @ClientTypeId)
),
RequestedTenantMappings AS
(
SELECT
    C.id AS ClientTypeId,
    C.name AS ClientType,
    T.Tier AS Tier,
    T.IsSystem as IsSystem,
    T.TenantId as TenantId,
    T.LastModifiedTime AS LastModifiedTime
FROM
    dbo.MSSClientTypeMappings T
INNER JOIN
    dbo.MSSQLogClientType C ON T.ClientType = C.id
WHERE
    T.IsDeleted = 0 AND
    T.TenantId = @TenantId AND
    (@ClientTypeName IS NULL OR C.name = @ClientTypeName) AND
    (@ClientTypeId IS NULL OR C.id = @ClientTypeId)
)
SELECT COALESCE(T.ClientTypeId, D.ClientTypeId) AS ClientTypeId,
       COALESCE(T.ClientType, D.ClientType) as ClientType,
       COALESCE(T.Tier, D.Tier) AS Tier,
       CASE WHEN (COALESCE(D.IsSystem, T.IsSystem) = 1 OR COALESCE(D.TenantId, T.TenantId) <> @TenantId)
        THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS IsRestricted,
       COALESCE(D.IsSystem, T.IsSystem) AS IsSystem,
       COALESCE(T.LastModifiedTime, D.LastModifiedTime) AS LastModifiedTime
FROM RequestedTenantMappings T
FULL OUTER JOIN DefaultTenantMappings D
ON T.ClientTypeId = D.ClientTypeId
WHERE
    @Tier IS NULL OR COALESCE(T.Tier, D.Tier) = @Tier
ORDER BY
    COALESCE(T.Tier, D.Tier), COALESCE(T.ClientTypeId, D.ClientTypeId)
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetClientTypeMappings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetClientTypeMappings
GO
CREATE PROCEDURE dbo.proc_MSS_GetClientTypeMappings
(
    @TenantId uniqueidentifier
)
AS
SET NOCOUNT ON
DECLARE @LastError INT
EXEC proc_MSS_GetClientTypeMappingsInternal @TenantId, NULL, NULL, NULL
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetClientTypeMappingsById' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetClientTypeMappingsById
GO
CREATE PROCEDURE dbo.proc_MSS_GetClientTypeMappingsById
(
    @TenantId uniqueidentifier,
    @ClientTypeId int
)
AS
SET NOCOUNT ON
DECLARE @LastError INT
EXEC proc_MSS_GetClientTypeMappingsInternal @TenantId, @ClientTypeId, NULL, NULL
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetClientTypeMappingsByName' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetClientTypeMappingsByName
GO
CREATE PROCEDURE dbo.proc_MSS_GetClientTypeMappingsByName
(
    @TenantId uniqueidentifier,
    @ClientTypeName nvarchar(100)
)
AS
SET NOCOUNT ON
DECLARE @LastError INT
EXEC proc_MSS_GetClientTypeMappingsInternal @TenantId, NULL, @ClientTypeName, NULL
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetClientTypeMappingsByTier' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetClientTypeMappingsByTier
GO
CREATE PROCEDURE dbo.proc_MSS_GetClientTypeMappingsByTier
(
    @TenantId uniqueidentifier,
    @Tier int
)
AS
SET NOCOUNT ON
DECLARE @LastError INT
EXEC proc_MSS_GetClientTypeMappingsInternal @TenantId, NULL, NULL, @Tier
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddClientTypeMapping' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddClientTypeMapping
GO
CREATE PROCEDURE dbo.proc_MSS_AddClientTypeMapping
(
    @TenantId uniqueidentifier,
    @ClientTypeName nvarchar(100),
    @Tier int,
    @IsSystem bit,
    @LastModifiedTime datetime OUTPUT,
    @ClientTypeNew int OUTPUT
)
AS
SET NOCOUNT ON
DECLARE @LastError INT
DECLARE @RowCount INT
SET @LastModifiedTime = GETUTCDATE()
IF ( EXISTS ( SELECT TOP 1 C.id FROM dbo.MSSClientTypeMappings T INNER JOIN dbo.MSSQLogClientType C ON T.ClientType = C.id
              WHERE T.IsDeleted = 0 AND T.TenantId = @TenantId AND C.name = @ClientTypeName ) )
BEGIN
    RAISERROR('Search.DuplicateName', 16, 0)
    RETURN -1
END
EXEC @ClientTypeNew = proc_MSS_AddIdNameMapping_MSSQLogClientType @ClientTypeName
IF @ClientTypeNew < 0
BEGIN
    RETURN -1
END
MERGE MSSClientTypeMappings AS Target
USING (SELECT @TenantId, @ClientTypeNew, @Tier, @IsSystem) AS Source(TenantId, ClientType, Tier, IsSystem)
ON Target.TenantId = Source.TenantId AND Target.ClientType = Source.ClientType AND Target.IsDeleted = 0
WHEN MATCHED THEN
        UPDATE SET Tier = Source.Tier,
                   LastModifiedTime = @LastModifiedTime
WHEN NOT MATCHED THEN
        INSERT (TenantId, ClientType, Tier, IsSystem, IsDeleted, LastModifiedTime)
        VALUES (Source.TenantId, Source.ClientType, Source.Tier, Source.IsSystem, 0, @LastModifiedTime);
SELECT @RowCount = @@RowCount
IF @RowCount = 0
BEGIN
    RAISERROR('Search.ConcurrencyConflict', 16, 0)
    RETURN -1
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteClientTypeMapping' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteClientTypeMapping
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteClientTypeMapping
(
    @TenantId uniqueidentifier,
    @ClientType int,
    @SeenLastModifiedTime datetime
)
AS
SET NOCOUNT ON
DECLARE @LastError INT
DECLARE @RowCount INT
UPDATE
    MSSClientTypeMappings
SET
    IsDeleted = 1,
    LastModifiedTime = GETUTCDATE()
WHERE
    IsDeleted = 0 AND TenantId = @TenantId AND ClientType = @ClientType AND LastModifiedTime = @SeenLastModifiedTime
SELECT @RowCount = @@RowCount
IF @RowCount = 0
BEGIN
    RAISERROR('Search.ConcurrencyConflict', 16, 0)
    RETURN -1
END
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateClientTypeMapping' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateClientTypeMapping
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateClientTypeMapping
(
    @TenantId uniqueidentifier,
    @ClientType int,
    @Tier int,
    @SeenLastModifiedTime datetime,
    @LastModifiedTime datetime OUTPUT
)
AS
SET NOCOUNT ON
DECLARE @LastError INT
DECLARE @RowCount INT
SET @LastModifiedTime = GETUTCDATE()
MERGE MSSClientTypeMappings AS Target
USING (SELECT @TenantId, @ClientType, @Tier, @LastModifiedTime) AS Source(TenantId, ClientType, Tier, LastModifiedTime)
ON Target.TenantId = Source.TenantId AND Target.ClientType = Source.ClientType AND Target.IsDeleted = 0
WHEN MATCHED AND Target.LastModifiedTime = @SeenLastModifiedTime THEN
        UPDATE SET Tier = Source.Tier,
                   LastModifiedTime = Source.LastModifiedTime
WHEN NOT MATCHED THEN
        INSERT (TenantId, ClientType, Tier, IsSystem, IsDeleted, LastModifiedTime)
        VALUES (Source.TenantId, Source.ClientType, Source.Tier, 0, 0, Source.LastModifiedTime);
SELECT @RowCount = @@RowCount
IF @RowCount = 0
BEGIN
    RAISERROR('Search.ConcurrencyConflict', 16, 0)
    RETURN -1
END
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RenameClientType' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RenameClientType
GO
CREATE PROCEDURE dbo.proc_MSS_RenameClientType
(
    @TenantId uniqueidentifier,
    @ClientType int,
    @ClientTypeName nvarchar(100),
    @Tier int,
    @SeenLastModifiedTime datetime,
    @LastModifiedTime datetime OUTPUT,
    @ClientTypeNew int OUTPUT
)
AS
SET NOCOUNT ON
SET xact_abort ON
BEGIN TRANSACTION
DECLARE @LastError INT
EXEC proc_MSS_AddClientTypeMapping @TenantId, @ClientTypeName, @Tier, false, @LastModifiedTime OUTPUT, @ClientTypeNew OUTPUT
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    ROLLBACK TRANSACTION
    RETURN @LastError
END
IF (@ClientType <> @ClientTypeNew)
BEGIN
    EXEC proc_MSS_DeleteClientTypeMapping @TenantId, @ClientType, @SeenLastModifiedTime
END
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    ROLLBACK TRANSACTION
    RETURN @LastError
END
COMMIT TRANSACTION
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryThrottlingSettings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryThrottlingSettings
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryThrottlingSettings
(
    @LastUpdateTime DATETIME
)
AS
SET NOCOUNT ON
DECLARE @LastError INT
DELETE
    MSSClientTypeMappings
WHERE
    LastModifiedTime < @LastUpdateTime
    AND IsDeleted = 1
DELETE
    MSSQueryThrottlingSettings
WHERE
    LastModifiedTime < @LastUpdateTime
    AND IsDeleted = 1
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
SELECT
    TenantId,
    ClientType,
    Tier,
    IsDeleted
FROM
    MSSClientTypeMappings
WHERE
    LastModifiedTime >= @LastUpdateTime
ORDER BY
    LastModifiedTime
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
SELECT
    TenantId,
    SettingName,
    Value,
    IsDeleted
FROM
    MSSQueryThrottlingSettings
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryThrottlingSetting' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryThrottlingSetting
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryThrottlingSetting
(
    @TenantId uniqueidentifier,
    @SettingName nvarchar(440),
    @Value int OUTPUT
)
AS
SET NOCOUNT ON
DECLARE @LastError INT
SET @Value = -1
;WITH DefaultSettings AS
(
SELECT
    SettingName,
    Value
FROM
    dbo.MSSQueryThrottlingSettings
WHERE
    TenantId = '0C37852B-34D0-418E-91C6-2AC25AF4BE5B' AND
    SettingName = @SettingName AND
    IsDeleted = 0
),
RequestedTenantSettings AS
(
SELECT
    SettingName,
    Value
FROM
    dbo.MSSQueryThrottlingSettings
WHERE
    TenantId = @TenantId AND
    SettingName = @SettingName AND
    IsDeleted = 0
)
SELECT @Value = COALESCE(T.Value, D.Value)
FROM RequestedTenantSettings T
FULL OUTER JOIN DefaultSettings D
ON T.SettingName = D.SettingName
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryThrottlingSetting' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryThrottlingSetting
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateQueryThrottlingSetting
(
    @TenantId uniqueidentifier,
    @SettingName nvarchar(440),
    @Value int
)
AS
SET NOCOUNT ON
DECLARE @LastError INT
DECLARE @RowCount INT
DECLARE @LastModifiedTime DATETIME
SET @LastModifiedTime = GETUTCDATE()
MERGE MSSQueryThrottlingSettings AS Target
USING (SELECT @TenantId, @SettingName, @Value, @LastModifiedTime) AS Source(TenantId, SettingName, Value, LastModifiedTime)
ON Target.TenantId = Source.TenantId AND Target.SettingName = Source.SettingName AND Target.IsDeleted = 0
WHEN MATCHED THEN
        UPDATE SET Value = Source.Value,
                   LastModifiedTime = Source.LastModifiedTime
WHEN NOT MATCHED THEN
        INSERT (TenantId, SettingName, Value, IsDeleted, LastModifiedTime)
        VALUES (Source.TenantId, Source.SettingName, Source.Value, 0, Source.LastModifiedTime);
SELECT @RowCount = @@RowCount
IF @RowCount = 0
BEGIN
    RAISERROR('Search.ConcurrencyConflict', 16, 0)
    RETURN -1
END
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteQueryThrottlingSetting' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteQueryThrottlingSetting
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteQueryThrottlingSetting
(
    @TenantId uniqueidentifier,
    @SettingName nvarchar(440)
)
AS
SET NOCOUNT ON
DECLARE @LastError INT
DECLARE @RowCount INT
DECLARE @LastModifiedTime DATETIME
SET @LastModifiedTime = GETUTCDATE()
-- wildcard values may be passed in
UPDATE
    MSSQueryThrottlingSettings
SET
    IsDeleted = 1, LastModifiedTime = @LastModifiedTime
WHERE
    TenantId = @TenantId AND TenantId <> '0C37852B-34D0-418E-91C6-2AC25AF4BE5B' AND SettingName LIKE @SettingName
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_DeleteExactQueryThrottlingSetting' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_DeleteExactQueryThrottlingSetting
GO
CREATE PROCEDURE dbo.proc_MSS_DeleteExactQueryThrottlingSetting
(
    @TenantId uniqueidentifier,
    @SettingName nvarchar(440)
)
AS
SET NOCOUNT ON
DECLARE @LastError INT
DECLARE @RowCount INT
DECLARE @LastModifiedTime DATETIME
SET @LastModifiedTime = GETUTCDATE()
-- wildcard values may be passed in
UPDATE
    MSSQueryThrottlingSettings
SET
    IsDeleted = 1, LastModifiedTime = @LastModifiedTime
WHERE
    TenantId = @TenantId AND TenantId <> '0C37852B-34D0-418E-91C6-2AC25AF4BE5B' AND SettingName = @SettingName
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetQueryThrottlingSettingsOverridenTenants' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetQueryThrottlingSettingsOverridenTenants
GO
CREATE PROCEDURE dbo.proc_MSS_GetQueryThrottlingSettingsOverridenTenants
AS
SET NOCOUNT ON
DECLARE @LastError INT
SELECT
    DISTINCT TenantId
FROM
    MSSQueryThrottlingSettings
WHERE
    TenantId <> '0C37852B-34D0-418E-91C6-2AC25AF4BE5B' AND
    IsDeleted = 0
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetUrlMapping' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetUrlMapping
GO
CREATE PROCEDURE dbo.proc_MSS_GetUrlMapping
(
    @TenantId uniqueidentifier,
    @Zone int,
    @SiteCollectionHash nvarchar(44)
)
AS
    SET NOCOUNT ON
    DECLARE @LastError INT
    DECLARE @CurrentDate DATETIME
    SET @CurrentDate = GETUTCDATE()
    DELETE
      MSSUrlMappingCache
    WHERE  
        DATEDIFF(day, LastUpdated, @CurrentDate) >= 30
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    SELECT 
        LastUpdated,
        UrlMapping
    FROM
        MSSUrlMappingCache
    WHERE
        TenantId = @TenantId AND Zone = @Zone AND SiteCollectionHash = @SiteCollectionHash
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddUrlMapping' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddUrlMapping
GO
CREATE PROCEDURE dbo.proc_MSS_AddUrlMapping
(
    @TenantId uniqueidentifier,
    @Zone int,
    @SiteCollectionHash nvarchar(44),
    @UrlMapping varbinary(max)
)
AS
DECLARE @LastError INT
DECLARE @CurrentDate DATETIME
SET @CurrentDate = GETUTCDATE()
SET @CurrentDate = DATEADD(MILLISECOND, -DATEPART(MILLISECOND, @CurrentDate), @CurrentDate)
BEGIN tran
    IF EXISTS (
        SELECT
        TenantId,
        Zone
        FROM
        MSSUrlMappingCache
        WITH (updlock,serializable)
        WHERE TenantId = @TenantId AND Zone = @Zone AND SiteCollectionHash = @SiteCollectionHash)
        BEGIN
            UPDATE
            MSSUrlMappingCache
            SET
            LastUpdated = @CurrentDate,
            UrlMapping = @UrlMapping
            WHERE
            TenantId = @TenantId AND Zone = @Zone AND SiteCollectionHash = @SiteCollectionHash
        END
    ELSE
        BEGIN
            INSERT INTO MSSUrlMappingCache(TenantId, Zone, SiteCollectionHash, LastUpdated, UrlMapping)
            VALUES (@TenantId, @Zone, @SiteCollectionHash, @CurrentDate, @UrlMapping)
        END
COMMIT tran
SELECT @LastError = @@ERROR
IF @LastError <> 0
BEGIN
    RETURN @LastError
END
RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetUrlMappingCacheUpdateInProgress' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetUrlMappingCacheUpdateInProgress
GO
CREATE PROCEDURE dbo.proc_MSS_SetUrlMappingCacheUpdateInProgress
(
    @TenantId uniqueidentifier,
    @Zone int,
    @SiteCollectionHash nvarchar(44)
)
AS
    DECLARE @CurrentDate DATETIME
    DECLARE @STATE_ALLOW_UPDATE INT
    DECLARE @STATE_BLOCK_UPDATE INT
    SET @CurrentDate = GETUTCDATE()
    SET @STATE_ALLOW_UPDATE = 0
    SET @STATE_BLOCK_UPDATE = 250
    BEGIN
        IF EXISTS (SELECT *
            FROM  MSSUrlMappingCache
            WHERE TenantId = @TenantId AND Zone = @Zone AND SiteCollectionHash = @SiteCollectionHash)
            BEGIN           
                SET @CurrentDate = DATEADD(MILLISECOND, -DATEPART(MILLISECOND, @CurrentDate) + @STATE_BLOCK_UPDATE, @CurrentDate)
                UPDATE MSSUrlMappingCache
                SET LastUpdated = @CurrentDate
                WHERE TenantId = @TenantId AND Zone = @Zone AND SiteCollectionHash = @SiteCollectionHash
                RETURN 0
            END
            RETURN -1
    END
    GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchSubscriptionSettings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchSubscriptionSettings
GO
CREATE PROCEDURE dbo.proc_MSS_GetSearchSubscriptionSettings
    @TenantId uniqueidentifier
AS
    SELECT
        [Settings]
    FROM
        [dbo].[MSSSearchSubscriptionSettings]
    WHERE
        TenantId = @TenantId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchSubscriptionSettingsByRealmId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchSubscriptionSettingsByRealmId
GO
CREATE PROCEDURE dbo.proc_MSS_GetSearchSubscriptionSettingsByRealmId
    @RealmId uniqueidentifier
AS
    SELECT
        [TenantId], [Settings]
    FROM
        [dbo].[MSSSearchSubscriptionSettings]
    WHERE
        RealmId = @RealmId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchTenantSettings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchTenantSettings
GO
CREATE PROCEDURE dbo.proc_MSS_GetSearchTenantSettings
   @IncludeInactive bit
AS
    IF @IncludeInactive = 1
    BEGIN
        SELECT [TenantId], [Settings], [RealmId], [IsActive], [IsReadonly], [SettingsVersion], [LastUpdateTimeUtc] FROM [dbo].[MSSSearchSubscriptionSettings]
    END
    ELSE
    BEGIN
        SELECT [TenantId], [Settings], [RealmId], [IsActive], [IsReadonly], [SettingsVersion], [LastUpdateTimeUtc] FROM [dbo].[MSSSearchSubscriptionSettings] WHERE IsActive = 1
    END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchTenantSettingsByTenantId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchTenantSettingsByTenantId
GO
CREATE PROCEDURE dbo.proc_MSS_GetSearchTenantSettingsByTenantId
    @TenantId uniqueidentifier
AS
    SELECT
        [TenantId], [Settings], [RealmId], [IsActive], [IsReadonly], [SettingsVersion], [LastUpdateTimeUtc]
    FROM
        [dbo].[MSSSearchSubscriptionSettings]
    WHERE
        TenantId = @TenantId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchTenantSettingsByRealmId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchTenantSettingsByRealmId
GO
CREATE PROCEDURE dbo.proc_MSS_GetSearchTenantSettingsByRealmId
    @RealmId uniqueidentifier
AS
    SELECT
        [TenantId], [Settings], [RealmId], [IsActive], [IsReadonly], [SettingsVersion], [LastUpdateTimeUtc]
    FROM
        [dbo].[MSSSearchSubscriptionSettings]
    WHERE
        RealmId = @RealmId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchTenantSettingsTenantRoutingSettings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchTenantSettingsTenantRoutingSettings
GO
CREATE PROCEDURE dbo.proc_MSS_GetSearchTenantSettingsTenantRoutingSettings
   @IncludeInactive bit
AS
    IF @IncludeInactive = 1
    BEGIN
        SELECT [TenantId], [Settings], [RealmId], [IsActive], [IsReadonly], [SettingsVersion], [LastUpdateTimeUtc], [QueryState], [DrainingState], [RollbackState], [SKU], [Bucket], [TenantRoutingSettingsLastUpdateTimeUtc] FROM [dbo].[MSSSearchSubscriptionSettings]
    END
    ELSE
    BEGIN
        SELECT [TenantId], [Settings], [RealmId], [IsActive], [IsReadonly], [SettingsVersion], [LastUpdateTimeUtc], [QueryState], [DrainingState], [RollbackState], [SKU], [Bucket], [TenantRoutingSettingsLastUpdateTimeUtc] FROM [dbo].[MSSSearchSubscriptionSettings] WHERE IsActive = 1
    END
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchTenantSettingsTenantRoutingSettingsByTenantId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchTenantSettingsTenantRoutingSettingsByTenantId
GO
CREATE PROCEDURE dbo.proc_MSS_GetSearchTenantSettingsTenantRoutingSettingsByTenantId
    @TenantId uniqueidentifier
AS
    SELECT
        [TenantId], [Settings], [RealmId], [IsActive], [IsReadonly], [SettingsVersion], [LastUpdateTimeUtc], [QueryState], [DrainingState], [RollbackState], [SKU], [Bucket], [TenantRoutingSettingsLastUpdateTimeUtc]
    FROM
        [dbo].[MSSSearchSubscriptionSettings]
    WHERE
        TenantId = @TenantId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddSearchSubscriptionSettings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddSearchSubscriptionSettings
GO
CREATE PROCEDURE dbo.proc_MSS_AddSearchSubscriptionSettings
    @TenantId uniqueidentifier,
    @Settings varbinary(max),
    @RealmId uniqueidentifier = 0x0000000000000000
AS
    DECLARE @LastError INT  
    BEGIN tran
        IF EXISTS (
            SELECT
                TenantId
            FROM
                MSSSearchSubscriptionSettings
            WITH (updlock,serializable)
            WHERE TenantId = @TenantId)
        BEGIN
            UPDATE
                MSSSearchSubscriptionSettings
            SET
                Settings = @Settings,
                RealmId = @RealmId
            WHERE
                TenantId = @TenantId
        END
        ELSE
        BEGIN
            INSERT INTO MSSSearchSubscriptionSettings(TenantId, Settings, RealmId)
            VALUES (@TenantId, @Settings, @RealmId)
        END
    COMMIT tran
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RemoveSearchSubscriptionSettings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RemoveSearchSubscriptionSettings
GO
CREATE PROCEDURE dbo.proc_MSS_RemoveSearchSubscriptionSettings
    @TenantId uniqueidentifier
AS
    DECLARE @LastError INT  
    DELETE FROM 
        [dbo].[MSSSearchSubscriptionSettings]
    WHERE
        TenantId = @TenantId
    SELECT @LastError = @@ERROR  
    IF @LastError <> 0  
    BEGIN  
        RETURN @LastError  
    END
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpsertSearchTenantSettings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpsertSearchTenantSettings
GO
CREATE PROCEDURE dbo.proc_MSS_UpsertSearchTenantSettings
    @TenantId uniqueidentifier,
    @Settings varbinary(max),
    @RealmId uniqueidentifier = 0x0000000000000000,
    @SettingsVersion bigint
AS
    DECLARE @LastError INT
    BEGIN tran
        IF EXISTS (
            SELECT
                TenantId
            FROM
                MSSSearchSubscriptionSettings
            WITH (updlock,serializable)
            WHERE TenantId = @TenantId)
        BEGIN
            DECLARE @originalIsReadonly BIT
            DECLARE @currentVersionNumber BIGINT
            DECLARE @originalRealmId uniqueidentifier
            SELECT @originalIsReadonly = IsReadonly, @currentVersionNumber = SettingsVersion, @originalRealmId = RealmId FROM MSSSearchSubscriptionSettings
                WITH (updlock,serializable)
                WHERE TenantId = @TenantId
            IF @originalRealmId <> @RealmId
                BEGIN
                    SET @LastError = -1
                    RAISERROR('[dbo].[proc_MSS_UpsertSearchTenantSettings]: SearchFarmTenant realm Id does not match, cannot be updated.', 16, 1) WITH SETERROR
                END
            IF @originalIsReadonly = 1
                BEGIN
                    SET @LastError = -1
                    RAISERROR('[dbo].[proc_MSS_UpsertSearchTenantSettings]: Current SearchFarmTenant row is readonly, cannot be updated.', 16, 1) WITH SETERROR
                END
            ELSE
              BEGIN
                IF @currentVersionNumber <> @SettingsVersion
                BEGIN
                    SET @LastError = -1
                    RAISERROR('[dbo].[proc_MSS_UpsertSearchTenantSettings]: SettingsVersion number of the row does not match with database, please retry.', 16, 1) WITH SETERROR
                END
                ELSE
                BEGIN
                    SET @SettingsVersion = @SettingsVersion + 1
                    UPDATE
                        MSSSearchSubscriptionSettings
                        SET
                        Settings = @Settings,
                        RealmId = @RealmId,
                        SettingsVersion = @SettingsVersion,
                        LastUpdateTimeUtc = GETUTCDATE()
                        WHERE
                        TenantId = @TenantId
                END
              END
        END
        ELSE
        BEGIN
            SET @SettingsVersion = @SettingsVersion + 1
            INSERT INTO MSSSearchSubscriptionSettings(TenantId, Settings, RealmId, SettingsVersion, LastUpdateTimeUtc)
            VALUES (@TenantId, @Settings, @RealmId, @SettingsVersion, GETUTCDATE())
        END
    COMMIT tran
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ImportSearchTenantSettings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ImportSearchTenantSettings
GO
CREATE PROCEDURE dbo.proc_MSS_ImportSearchTenantSettings
    @TenantId uniqueidentifier,
    @Settings varbinary(max),
    @RealmId uniqueidentifier = 0x0000000000000000,
    @SettingsVersion bigint
AS
    DECLARE @LastError INT
    BEGIN tran
        IF EXISTS (
            SELECT
                TenantId
            FROM
                MSSSearchSubscriptionSettings
            WITH (updlock,serializable)
            WHERE TenantId = @TenantId)
        BEGIN
            DECLARE @originalIsReadonly BIT
            DECLARE @currentVersionNumber BIGINT
            SELECT @originalIsReadonly = IsReadonly, @currentVersionNumber = SettingsVersion FROM MSSSearchSubscriptionSettings
                WITH (updlock,serializable)
                WHERE TenantId = @TenantId
            IF @originalIsReadonly = 1
                BEGIN
                    SET @LastError = -1
                    RAISERROR('[dbo].[proc_MSS_ImportSearchTenantSettings]: Current SearchFarmTenant row is readonly, cannot be updated.', 16, 1) WITH SETERROR
                END
            ELSE
                BEGIN
                    IF @SettingsVersion >= @currentVersionNumber
                        BEGIN
                            SET @SettingsVersion = @SettingsVersion + 1
                        END
                    ELSE
                        BEGIN
                            SET @SettingsVersion = @currentVersionNumber + 1
                        END
                    UPDATE
                        MSSSearchSubscriptionSettings
                        SET
                        Settings = @Settings,
                        RealmId = @RealmId,
                        SettingsVersion = @SettingsVersion,
                        LastUpdateTimeUtc = GETUTCDATE()
                        WHERE
                        TenantId = @TenantId
                END
        END
        ELSE
        BEGIN
        SET @SettingsVersion = @SettingsVersion + 1
            INSERT INTO MSSSearchSubscriptionSettings(TenantId, Settings, RealmId, SettingsVersion, LastUpdateTimeUtc)
            VALUES (@TenantId, @Settings, @RealmId, @SettingsVersion, GETUTCDATE())
        END
    COMMIT tran
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_ImportSearchTenantSettingsTenantRoutingSettings' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_ImportSearchTenantSettingsTenantRoutingSettings
GO
CREATE PROCEDURE dbo.proc_MSS_ImportSearchTenantSettingsTenantRoutingSettings
    @TenantId uniqueidentifier,
    @Settings varbinary(max),
    @RealmId uniqueidentifier = 0x0000000000000000,
    @SettingsVersion bigint,
    @QueryState bigint,
    @DrainingState bigint,
    @RollbackState bigint,
    @SKU int,
    @Bucket int
AS
    DECLARE @LastError INT
    BEGIN tran
        IF EXISTS (
            SELECT
                TenantId
            FROM
                MSSSearchSubscriptionSettings
            WITH (updlock,serializable)
            WHERE TenantId = @TenantId)
        BEGIN
            DECLARE @originalIsReadonly BIT
            DECLARE @currentVersionNumber BIGINT
            SELECT @originalIsReadonly = IsReadonly, @currentVersionNumber = SettingsVersion FROM MSSSearchSubscriptionSettings
                WITH (updlock,serializable)
                WHERE TenantId = @TenantId
            IF @originalIsReadonly = 1
                BEGIN
                    SET @LastError = -1
                    RAISERROR('[dbo].[proc_MSS_ImportSearchTenantSettingsTenantRoutingSettings]: Current SearchFarmTenant row is readonly, cannot be updated.', 16, 1) WITH SETERROR
                END
            ELSE
                BEGIN
                    IF @SettingsVersion >= @currentVersionNumber
                        BEGIN
                            SET @SettingsVersion = @SettingsVersion + 1
                        END
                    ELSE
                        BEGIN
                            SET @SettingsVersion = @currentVersionNumber + 1
                        END
                    UPDATE
                        MSSSearchSubscriptionSettings
                        SET
                        Settings = @Settings,
                        RealmId = @RealmId,
                        SettingsVersion = @SettingsVersion,
                        LastUpdateTimeUtc = GETUTCDATE(),
                        QueryState = @QueryState,
                        DrainingState = @DrainingState,
                        RollbackState = @RollbackState,
                        SKU = @SKU,
                        Bucket = @Bucket,
                        TenantRoutingSettingsLastUpdateTimeUtc = GETUTCDATE()
                        WHERE
                        TenantId = @TenantId
                END
        END
        ELSE
        BEGIN
            SET @SettingsVersion = @SettingsVersion + 1
            INSERT INTO MSSSearchSubscriptionSettings(TenantId, Settings, RealmId, SettingsVersion, LastUpdateTimeUtc, QueryState, DrainingState, RollbackState, SKU, Bucket, TenantRoutingSettingsLastUpdateTimeUtc)
            VALUES (@TenantId, @Settings, @RealmId, @SettingsVersion, GETUTCDATE(), @QueryState, @DrainingState, @RollbackState, @SKU, @Bucket, GETUTCDATE())
        END
    COMMIT tran
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateSearchTenantSettingsIsActiveFlag' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateSearchTenantSettingsIsActiveFlag
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateSearchTenantSettingsIsActiveFlag
(
    @TenantId uniqueidentifier,
    @IsActive bit
)
AS
    DECLARE @LastError INT
    BEGIN tran
        IF EXISTS (
            SELECT
                TenantId
            FROM
                MSSSearchSubscriptionSettings
            WITH (updlock,serializable)
            WHERE TenantId = @TenantId)
        BEGIN
            BEGIN
                UPDATE
                    MSSSearchSubscriptionSettings
                    SET
                    IsActive = @IsActive,
                    LastUpdateTimeUtc = GETUTCDATE()
                    WHERE
                    TenantId = @TenantId
            END
        END
        ELSE
        BEGIN
            SET @LastError = -1
            RAISERROR('[dbo].[proc_MSS_UpdateSearchTenantSettingsIsActiveFlag]: Cannot find SearchFarmTenant with provided tenant ID.', 16, 1) WITH SETERROR
        END
    COMMIT tran
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateSearchTenantSettingsIsReadonlyFlag' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateSearchTenantSettingsIsReadonlyFlag
GO
CREATE PROCEDURE dbo.proc_MSS_UpdateSearchTenantSettingsIsReadonlyFlag
    @TenantId uniqueidentifier,
    @IsReadonly bit
AS
    DECLARE @LastError INT
    BEGIN tran
        IF EXISTS (
            SELECT
                TenantId
            FROM
                MSSSearchSubscriptionSettings
            WITH (updlock,serializable)
            WHERE TenantId = @TenantId)
        BEGIN            
            UPDATE
            MSSSearchSubscriptionSettings
            SET                        
            IsReadonly = @IsReadonly,
            LastUpdateTimeUtc = GETUTCDATE()
            WHERE
            TenantId = @TenantId
        END
        ELSE
        BEGIN
            SET @LastError = -1
            RAISERROR('[dbo].[proc_MSS_UpdateSearchTenantSettingsIsReadonlyFlag]: Cannot find SearchFarmTenant with provided tenant ID.', 16, 1) WITH SETERROR
        END
    COMMIT tran
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RemoveSearchTenantSettingsProperties' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RemoveSearchTenantSettingsProperties
GO
CREATE PROCEDURE dbo.proc_MSS_RemoveSearchTenantSettingsProperties
    @TenantId uniqueidentifier,
    @Settings varbinary(max),
    @SettingsVersion bigint
AS
    DECLARE @LastError INT
    BEGIN tran
        IF EXISTS (
            SELECT
                TenantId
            FROM
                MSSSearchSubscriptionSettings
            WITH (updlock,serializable)
            WHERE TenantId = @TenantId)
        BEGIN
            DECLARE @originalIsReadonly BIT
            DECLARE @currentVersionNumber BIGINT
            SELECT @originalIsReadonly = IsReadonly, @currentVersionNumber = SettingsVersion FROM MSSSearchSubscriptionSettings
                WITH (updlock,serializable)
                WHERE TenantId = @TenantId
            IF @originalIsReadonly = 1
                BEGIN
                    SET @LastError = -1
                    RAISERROR('[dbo].[proc_MSS_RemoveSearchTenantSettingsProperties]: Current SearchFarmTenant row is readonly, cannot be updated.', 16, 1) WITH SETERROR
                END
            ELSE
              BEGIN
                IF @currentVersionNumber <> @SettingsVersion
                BEGIN
                    SET @LastError = -1
                    RAISERROR('[dbo].[proc_MSS_RemoveSearchTenantSettingsProperties]: SettingsVersion number of the row does not match with database, please retry.', 16, 1) WITH SETERROR
                END
                ELSE
                BEGIN
                    SET @SettingsVersion = @SettingsVersion + 1
                    UPDATE
                        MSSSearchSubscriptionSettings
                        SET
                        Settings = @Settings,
                        SettingsVersion = @SettingsVersion,
                        LastUpdateTimeUtc = GETUTCDATE()
                        WHERE
                        TenantId = @TenantId
                END
              END
        END
        ELSE
        BEGIN
            SET @LastError = -1
            RAISERROR('[dbo].[proc_MSS_RemoveSearchTenantSettingsProperties]: Cannot find SearchFarmTenant with provided tenant ID.', 16, 1) WITH SETERROR
        END
    COMMIT tran
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_InitializeTenant' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_InitializeTenant
GO
CREATE PROCEDURE dbo.proc_MSS_InitializeTenant
    @TenantId uniqueidentifier,
    @Settings varbinary(max),
    @RealmId uniqueidentifier
AS
    DECLARE @LastError INT
    BEGIN tran
        IF EXISTS (
            SELECT
                TenantId
            FROM
                MSSSearchSubscriptionSettings
            WITH (updlock,serializable)
            WHERE TenantId = @TenantId)
        BEGIN
            DECLARE @originalRealmId uniqueidentifier
            SELECT @originalRealmId = RealmId FROM MSSSearchSubscriptionSettings
                WITH (updlock,serializable)
                WHERE TenantId = @TenantId
            IF @originalRealmId <> @RealmId
            BEGIN
                SET @LastError = -1
                RAISERROR('[dbo].[proc_MSS_InitializeTenant]: SearchFarmTenant realm Id does not match, cannot be changed.', 16, 1) WITH SETERROR
            END
        END
        ELSE
        BEGIN
            INSERT INTO MSSSearchSubscriptionSettings(TenantId, Settings, RealmId)
            VALUES (@TenantId, @Settings, @RealmId)
        END
    COMMIT tran
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchTenantSettingsTenantRoutingSettingsByRealmId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchTenantSettingsTenantRoutingSettingsByRealmId
GO
CREATE PROCEDURE dbo.proc_MSS_GetSearchTenantSettingsTenantRoutingSettingsByRealmId
    @RealmId uniqueidentifier
AS
    SELECT
        [TenantId], [Settings], [RealmId], [IsActive], [IsReadonly], [SettingsVersion], [LastUpdateTimeUtc], [QueryState], [DrainingState], [RollbackState], [SKU], [Bucket], [TenantRoutingSettingsLastUpdateTimeUtc]
    FROM
        [dbo].[MSSSearchSubscriptionSettings]
    WHERE
        RealmId = @RealmId
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetSearchTaxonomyTerms' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetSearchTaxonomyTerms
GO
CREATE PROCEDURE dbo.proc_MSS_GetSearchTaxonomyTerms
    @TenantId uniqueidentifier,
    @TermSetId uniqueidentifier
AS
    IF @TenantId = '00000000-0000-0000-0000-000000000000'
        (SELECT
            [Terms]
        FROM
            [dbo].[MSSSearchTaxonomyTerms]
        WHERE
            [TermSetId] = @TermSetId);
    ELSE
        (SELECT
            [Terms]
        FROM
            [dbo].[MSSSearchTaxonomyTerms]
        WHERE
            [TenantId] = @TenantId AND [TermSetId] = @TermSetId);
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetLastSearchTaxonomyTermsChanged' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetLastSearchTaxonomyTermsChanged
GO
CREATE PROCEDURE dbo.proc_MSS_GetLastSearchTaxonomyTermsChanged
AS
    SELECT COALESCE(MAX(LastUpdated), GETUTCDATE()) FROM [dbo].[MSSSearchTaxonomyTerms]
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddSearchTaxonomyTerms' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddSearchTaxonomyTerms
GO
CREATE PROCEDURE dbo.proc_MSS_AddSearchTaxonomyTerms
    @TenantId uniqueidentifier,
    @TermSetId uniqueidentifier,
    @Terms varbinary(max)
AS
    DECLARE @LastError INT
    BEGIN tran
        IF EXISTS (
            SELECT
                TenantId, TermSetId
            FROM
                [dbo].[MSSSearchTaxonomyTerms]
            WITH (updlock,serializable)
            WHERE TenantId = @TenantId AND TermSetId = @TermSetId)
        BEGIN
            UPDATE
                [dbo].[MSSSearchTaxonomyTerms]
            SET
                Terms = @Terms,
                LastUpdated = (GETUTCDATE())
            WHERE
                TenantId = @TenantId AND TermSetId = @TermSetId
        END
        ELSE
        BEGIN
            INSERT INTO MSSSearchTaxonomyTerms(TenantId, TermSetId, Terms, LastUpdated)
            VALUES (@TenantId, @TermSetId, @Terms, GETUTCDATE())
        END
    COMMIT tran
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_RemoveSearchTaxonomyTerms' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_RemoveSearchTaxonomyTerms
GO
CREATE PROCEDURE dbo.proc_MSS_RemoveSearchTaxonomyTerms
AS
    DECLARE @LastError INT
    DELETE FROM
        [dbo].[MSSSearchTaxonomyTerms]
    WHERE
        [LastUpdated] < DATEADD(day, -3, GETUTCDATE())
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_SetTenantRoutingSettingsByTenantId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_SetTenantRoutingSettingsByTenantId
GO
CREATE PROCEDURE dbo.proc_MSS_SetTenantRoutingSettingsByTenantId
    @TenantId uniqueidentifier,
    @QueryState bigint,
    @DrainingState bigint,
    @RollbackState bigint,
    @SKU int,
    @Bucket int
AS
    DECLARE @LastError INT
    DECLARE @originalIsReadonly BIT
    BEGIN tran
        IF @TenantId IS NULL OR @TenantId = CAST(0x0 AS UNIQUEIDENTIFIER)
           BEGIN
               SET @LastError = -1
               RAISERROR('[dbo].[proc_MSS_SetTenantRoutingSettingsByTenantId]: TenantId can not be NULL or empty', 16, 1) WITH SETERROR
           END
        ELSE
        BEGIN
           IF EXISTS (
                SELECT
                   [TenantId]
                FROM
                   MSSSearchSubscriptionSettings
                WITH (updlock,serializable)
                WHERE TenantId = @TenantId)
             BEGIN
                     SELECT @originalIsReadonly = IsReadonly FROM MSSSearchSubscriptionSettings
                          WITH (updlock,serializable)
                     WHERE TenantId = @TenantId
                     IF @originalIsReadonly = 1
                      BEGIN
                          SET @LastError = -1
                          RAISERROR('[dbo].[proc_MSS_SetTenantRoutingSettingsByTenantId]: Current SearchFarmTenant row is readonly, cannot be updated.', 16, 1) WITH SETERROR
                      END                  
                     ELSE
                      BEGIN
                          UPDATE
                               MSSSearchSubscriptionSettings
                          SET
                            QueryState = @QueryState,
                            DrainingState = @DrainingState,
                            RollbackState = @RollbackState,
                            SKU = @SKU,
                            Bucket = @Bucket,
                            TenantRoutingSettingsLastUpdateTimeUtc = GETUTCDATE()
                          WHERE
                            TenantId = @TenantId
                      END
             END
           ELSE --IF EXISTS
           BEGIN
            SET @LastError = -1
            RAISERROR('[dbo].[proc_MSS_SetTenantRoutingSettingsByTenantId]: Cannot find SearchFarmTenant with provided tenant ID.', 16, 1) WITH SETERROR
           END 
        END
    COMMIT tran
    SELECT @LastError = @@ERROR
    IF @LastError <> 0
    BEGIN
        RETURN @LastError
    END
    RETURN 0
GO
IF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetTenantRoutingSettingsByTenantId' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetTenantRoutingSettingsByTenantId
GO
CREATE PROCEDURE dbo.proc_MSS_GetTenantRoutingSettingsByTenantId
    @TenantId uniqueidentifier
AS
    DECLARE @LastError INT
    IF @TenantId IS NULL OR @TenantId = CAST(0x0 AS UNIQUEIDENTIFIER)
        BEGIN
             SET @LastError = -1
             RAISERROR('[dbo].[proc_MSS_GetTenantRoutingSettingsByTenantId]: TenantId can not be NULL or empty.', 16, 1) WITH SETERROR
         END
    SELECT
        [TenantId], [RealmId], [QueryState], [DrainingState], [RollbackState], [SKU], [Bucket], [TenantRoutingSettingsLastUpdateTimeUtc]
    FROM
        [dbo].[MSSSearchSubscriptionSettings]
    WHERE
        TenantId = @TenantId
GO
