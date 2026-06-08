using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Office.Server.Search;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Search.Upgrade;

internal class QueryPipelineSqlScripts
{
	private const string CreateTableScript = "IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'{0}') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) \r\nCREATE TABLE dbo.{0} (\r\n{1}\r\n) {2}\r\nGO";

	internal static readonly string CreateOOBOwner = "\r\n\r\ninsert into dbo.MSSOwners ([Id], [FarmId], [TenantId], [SiteCollectionId], [SiteId])\r\nvalues (N'487477CC-E580-40B1-A057-0FE89DF972B8', NULL, NULL, NULL, NULL)\r\n \r\ninsert into dbo.MSSQueryConfigurationSystem ([QueryRuleLastModified], [SourceLastModified], [ResultTypeLastModified], [UserSegmentLastModified])\r\nvalues (GETUTCDATE(), GETUTCDATE(), GETUTCDATE(), GETUTCDATE())\r\n";

	internal static readonly string UpgradeScriptForFederationAndQueryRulesSchema = "\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSResultItemTypes_SourceID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) ALTER TABLE dbo.MSSResultItemTypes DROP CONSTRAINT FK_MSSResultItemTypes_SourceID\r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSResultItemTypes_OwnerID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) ALTER TABLE dbo.MSSResultItemTypes DROP CONSTRAINT FK_MSSResultItemTypes_OwnerID\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSOwners') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSOwners (\r\n    [Id] [uniqueidentifier] NOT NULL DEFAULT(NEWID()),\r\n    SiteId uniqueidentifier NULL, SiteCollectionId uniqueidentifier NULL, TenantId uniqueidentifier NULL, FarmId uniqueidentifier NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSOwners') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSOwners DROP CONSTRAINT PK_MSSOwners END ALTER TABLE dbo.MSSOwners WITH NOCHECK ADD CONSTRAINT PK_MSSOwners PRIMARY KEY  CLUSTERED ([Id]) ON [PRIMARY] \r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UQ_MSSOwners_Owner') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSOwners DROP CONSTRAINT UQ_MSSOwners_Owner END ALTER TABLE dbo.MSSOwners WITH NOCHECK ADD CONSTRAINT UQ_MSSOwners_Owner UNIQUE (TenantId, SiteCollectionId, SiteId, FarmId)\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSources') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) \r\nDROP TABLE dbo.MSSSources\r\nGO\r\n\r\nCREATE TABLE dbo.MSSSources (\r\n    [Id]                    [uniqueidentifier]                             NOT NULL DEFAULT(NEWID()),\r\n    [Active]                [bit]                                          NOT NULL ,\r\n    [AuthInfoType]          [tinyint]                                      NOT NULL ,\r\n    [AuthInfoData]          [nvarchar]         (max)                       NULL     ,\r\n    [BuiltIn]               [bit]                                          NOT NULL ,\r\n    [ConnectionTimeout]     [int]                                          NOT NULL ,\r\n    [ConnectionUrlTemplate] [nvarchar]         (max)                       NULL     ,\r\n    [CreatedDate]           [datetime]                                     NOT NULL ,\r\n    [Description]           [nvarchar]         (1024)                      NULL     ,\r\n    [IndexOffset]           [int]                                          NOT NULL ,\r\n    [LastModifiedDate]      [datetime]                                     NOT NULL ,\r\n    [MaximumResponseLength] [int]                                          NOT NULL ,\r\n    [Name]                  [nvarchar]         (256)                       NOT NULL ,\r\n    [ProviderId]            [uniqueidentifier]                             NOT NULL ,\r\n    [OwnerId]               [uniqueidentifier]                             NOT NULL \r\n) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]\r\nGO            \r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSSources') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSSources DROP CONSTRAINT PK_MSSSources END ALTER TABLE dbo.MSSSources WITH NOCHECK ADD CONSTRAINT PK_MSSSources PRIMARY KEY  CLUSTERED ([Id]) ON [PRIMARY] \r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSSources_Name') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSSources DROP CONSTRAINT UK_MSSSources_Name END ALTER TABLE dbo.MSSSources WITH NOCHECK ADD CONSTRAINT UK_MSSSources_Name UNIQUE (Name, OwnerId)\r\nGO\r\n\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSProviders') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)   \r\n    CREATE TABLE dbo.MSSProviders (\r\n    [Id]          [uniqueidentifier]         NOT NULL DEFAULT(NEWID()),\r\n    [Name]        [nvarchar]         (256)   NOT NULL ,\r\n    [FlowName]    [nvarchar]         (1024)  NOT NULL ,\r\n    [DisplayName] [nvarchar]         (256)   NOT NULL ,\r\n    [IsRemote]    [bit]                      NOT NULL DEFAULT(0),\r\n    CONSTRAINT [PK_MSSProviders] PRIMARY KEY CLUSTERED \r\n    (\r\n\t    [Id] ASC\r\n    ) ON [PRIMARY]\r\n) ON [PRIMARY]\r\nGO\r\n\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryConditions') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryConditions(\r\n    [Id] [uniqueidentifier] NOT NULL,\r\n\t[QueryRuleId] [uniqueidentifier] NOT NULL,\r\n\t[Type] [tinyint] NOT NULL,\r\n\t[Order] [tinyint] NOT NULL,\r\n\t[SubjectTermsOrigin] [tinyint] NOT NULL,\r\n\t[MatchingOptions] [tinyint] NOT NULL,\r\n\t[CreatedWithSimpleUI] [bit] NOT NULL,\r\n\t[Keyword_LCID] [int] NULL,\r\n\t[CommonQuery_SourceId] [uniqueidentifier] NULL,\r\n\t[CommonQuery_Threshold] [float] NULL,\r\n\t[CommonQuery_Additions] [nvarchar] (4000) NULL,\r\n\t[CommonlyClickedProperty_PropertyName] [nvarchar] (64) NULL,\r\n\t[CommonlyClickedProperty_PropertyValues] [nvarchar] (4000) NULL,\r\n\t[CommonlyClickedProperty_Threshold] [float] NULL,\r\n\t[RegularExpression_Pattern] [nvarchar] (512) NULL,\r\n    [TaxonomyDictionary_DisplayName] [nvarchar] (256) NULL,\r\n    [TaxonomyDictionary_DictionaryId] [int] NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryConditions') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryConditions DROP CONSTRAINT PK_MSSQueryConditions END ALTER TABLE dbo.MSSQueryConditions WITH NOCHECK ADD CONSTRAINT PK_MSSQueryConditions PRIMARY KEY CLUSTERED\r\n(\r\n\t[Id]\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryConditions') AND name = N'IX_MSSQueryConditions_QueryRuleId') CREATE UNIQUE NONCLUSTERED INDEX IX_MSSQueryConditions_QueryRuleId ON dbo.MSSQueryConditions\r\n(\r\n\t[QueryRuleId],\r\n    [Order]\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryConditions') AND name = N'IX_MSSQueryConditions_TaxonomyDictionaryId') CREATE NONCLUSTERED INDEX IX_MSSQueryConditions_TaxonomyDictionaryId ON dbo.MSSQueryConditions\r\n(\r\n\t[TaxonomyDictionary_DictionaryId]\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSKeywords') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSKeywords (\r\n\t[QueryConditionId] [uniqueidentifier] NOT NULL,\r\n\t[Term] [nvarchar] (100) NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSKeywords') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSKeywords DROP CONSTRAINT PK_MSSKeywords END ALTER TABLE dbo.MSSKeywords WITH NOCHECK ADD CONSTRAINT PK_MSSKeywords PRIMARY KEY CLUSTERED\r\n(\r\n\t[Term],\r\n    [QueryConditionId]\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSKeywords') AND name = N'IX_MSSKeywords_QueryConditionId') CREATE NONCLUSTERED INDEX IX_MSSKeywords_QueryConditionId ON dbo.MSSKeywords\r\n(\r\n\t[QueryConditionId],\r\n\t[Term]\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSTaxonomyDictionaries') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSTaxonomyDictionaries(\r\n  [Id]                  [int] IDENTITY(100,1) NOT NULL,\r\n  [ServiceTermStoreId]  [uniqueidentifier] NOT NULL,\r\n  [SiteSubscriptionId]  [uniqueidentifier] NOT NULL,\r\n  [TermSetId]           [uniqueidentifier] NOT NULL,\r\n  [TermId]              [uniqueidentifier] NOT NULL,\r\n  [TermStoreId]         [uniqueidentifier] NOT NULL,\r\n  [LastUseTime]         [datetime]         NOT NULL DEFAULT(GETUTCDATE())\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSTaxonomyDictionaries') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSTaxonomyDictionaries DROP CONSTRAINT PK_MSSTaxonomyDictionaries END ALTER TABLE dbo.MSSTaxonomyDictionaries WITH NOCHECK ADD CONSTRAINT PK_MSSTaxonomyDictionaries PRIMARY KEY CLUSTERED\r\n(\r\n\t[Id]\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTaxonomyDictionaries') AND name = N'IX_MSSTaxonomyDictionaries_Ids') CREATE UNIQUE NONCLUSTERED INDEX IX_MSSTaxonomyDictionaries_Ids ON dbo.MSSTaxonomyDictionaries\r\n(\r\n    [ServiceTermStoreId],\r\n    [SiteSubscriptionId],\r\n    [TermSetId],\r\n    [TermId],\r\n    [TermStoreId]\r\n)  ON [PRIMARY] \r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSTaxonomyDictionaries') AND name = N'IX_MSSTaxonomyDictionaries_LastUseTime') CREATE NONCLUSTERED INDEX IX_MSSTaxonomyDictionaries_LastUseTime ON dbo.MSSTaxonomyDictionaries\r\n(\r\n    [LastUseTime]\r\n)  ON [PRIMARY] \r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryConfigurationSystem') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryConfigurationSystem(\r\n  [QueryRuleLastModified] [datetime] NOT NULL,\r\n  [SourceLastModified] [datetime] NOT NULL,\r\n  [ResultTypeLastModified] [datetime] NOT NULL,\r\n  [UserSegmentLastModified] [datetime] NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryRules') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryRules(\r\n  [Id] [uniqueidentifier] NOT NULL,\r\n  [DisplayName] [nvarchar] (256) NOT NULL,\r\n  [IsSystem] [bit] NOT NULL,\r\n  [OwnerId] [uniqueidentifier] NOT NULL,\r\n  [StartDate] [datetime] NULL,\r\n  [EndDate] [datetime] NULL,\r\n  [ReviewDate] [datetime] NULL,\r\n  [Contact] [nvarchar] (256) NULL,\r\n  [IsBestBetOnly] [bit] NOT NULL DEFAULT(0),\r\n  [LastModified] [datetime] NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryRules') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRules DROP CONSTRAINT PK_MSSQueryRules END ALTER TABLE dbo.MSSQueryRules WITH NOCHECK ADD CONSTRAINT PK_MSSQueryRules PRIMARY KEY  CLUSTERED\r\n    (\r\n        [Id]\r\n    )  ON [PRIMARY] \r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSQueryRules_DisplayName') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRules DROP CONSTRAINT UK_MSSQueryRules_DisplayName END ALTER TABLE dbo.MSSQueryRules WITH NOCHECK ADD CONSTRAINT UK_MSSQueryRules_DisplayName UNIQUE (DisplayName, OwnerId)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryRuleConsumerOptOut') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryRuleConsumerOptOut(\r\n  [ConsumerId] [uniqueidentifier] NOT NULL,\r\n  [QueryRuleId] [uniqueidentifier] NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryRuleConsumerOptOut') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRuleConsumerOptOut DROP CONSTRAINT PK_MSSQueryRuleConsumerOptOut END ALTER TABLE dbo.MSSQueryRuleConsumerOptOut WITH NOCHECK ADD CONSTRAINT PK_MSSQueryRuleConsumerOptOut PRIMARY KEY  CLUSTERED\r\n    (\r\n        [ConsumerId],\r\n        [QueryRuleId]\r\n    )  ON [PRIMARY] \r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryRuleGroups') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryRuleGroups(\r\n  [Id] [uniqueidentifier] NOT NULL,\r\n  [Name] [nvarchar] (256) NOT NULL,\r\n  [OwnerId] [uniqueidentifier] NOT NULL,\r\n  [LastModified] [datetime] NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryRuleGroups') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRuleGroups DROP CONSTRAINT PK_MSSQueryRuleGroups END ALTER TABLE dbo.MSSQueryRuleGroups WITH NOCHECK ADD CONSTRAINT PK_MSSQueryRuleGroups PRIMARY KEY  CLUSTERED\r\n    (\r\n        [Id]\r\n    )  ON [PRIMARY] \r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSQueryRuleGroups_Name') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRuleGroups DROP CONSTRAINT UK_MSSQueryRuleGroups_Name END ALTER TABLE dbo.MSSQueryRuleGroups WITH NOCHECK ADD CONSTRAINT UK_MSSQueryRuleGroups_Name UNIQUE (Name, OwnerId)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryRuleGroupMembership') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryRuleGroupMembership(\r\n  [GroupId] [uniqueidentifier] NOT NULL,\r\n  [QueryRuleId] [uniqueidentifier] NOT NULL,\r\n  [OwnerId] [uniqueidentifier] NOT NULL,\r\n  [Order] [tinyint] NOT NULL,\r\n  [ProcessingDirective] [tinyint] NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryRuleGroupMembership') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRuleGroupMembership DROP CONSTRAINT PK_MSSQueryRuleGroupMembership END ALTER TABLE dbo.MSSQueryRuleGroupMembership WITH NOCHECK ADD CONSTRAINT PK_MSSQueryRuleGroupMembership PRIMARY KEY  CLUSTERED\r\n    (\r\n        [GroupId],\r\n        [QueryRuleId]\r\n    )  ON [PRIMARY] \r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSQueryRuleGroupMembership_Rule') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRuleGroupMembership DROP CONSTRAINT UK_MSSQueryRuleGroupMembership_Rule END ALTER TABLE dbo.MSSQueryRuleGroupMembership WITH NOCHECK ADD CONSTRAINT UK_MSSQueryRuleGroupMembership_Rule UNIQUE (QueryRuleId, OwnerId)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryActions') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryActions(\r\n  [Id] [uniqueidentifier] NOT NULL,\r\n  [QueryRuleId] [uniqueidentifier] NOT NULL,\r\n  [Type] [tinyint] NOT NULL,\r\n  [Order] [tinyint] NOT NULL,\r\n  [AlwaysShow] [bit] NOT NULL default(0),\r\n  [QueryTransformId] [uniqueidentifier] NULL,\r\n  [ResultTitle] [nvarchar] (max) NULL,\r\n  [ResultTitleUrl] [nvarchar] (2048) NULL,\r\n  [GroupTemplateId] [nvarchar] (2048) NULL,\r\n  [ItemTemplateId] [nvarchar] (2048) NULL,\r\n  [Properties] [nvarchar] (max) NULL,\r\n  [ResultTableType]  [nvarchar] (64) NULL,\r\n  [ResultTitleResourceStringName] [nvarchar] (256) NULL,\r\n  [EnableOnClickThroughOptions] [tinyint] NOT NULL default(0),\r\n  [LicenseRequired] [tinyint] NOT NULL CONSTRAINT [DF_MSSQueryRules_LicenseRequired] default(1)\r\n\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryActions') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryActions DROP CONSTRAINT PK_MSSQueryActions END ALTER TABLE dbo.MSSQueryActions WITH NOCHECK ADD CONSTRAINT PK_MSSQueryActions PRIMARY KEY  CLUSTERED\r\n    (\r\n        [Id]\r\n    )  ON [PRIMARY] \r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryActions') AND name = N'IX_MSSQueryActions_QueryRuleId') CREATE NONCLUSTERED INDEX IX_MSSQueryActions_QueryRuleId ON dbo.MSSQueryActions\r\n(\r\n    [QueryRuleId],\r\n    [Order]\r\n)  ON [PRIMARY] \r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryTransforms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryTransforms (\r\n[Id] [uniqueidentifier] NOT NULL,\r\n    [ParentId] [uniqueidentifier] NULL,\r\n    [ParentType] [tinyint] NOT NULL DEFAULT(0),\r\n    [OwnerId] [uniqueidentifier] NULL,\r\n    [IsSystem] [bit] NOT NULL DEFAULT(0),\r\n    [SourceId] [uniqueidentifier] NULL,\r\n    [QueryLanguage] [tinyint] NOT NULL DEFAULT(0),\r\n    [QueryTemplate] [nvarchar] (2048) NULL,\r\n    [Properties] [nvarchar] (max) NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryTransforms') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryTransforms DROP CONSTRAINT PK_MSSQueryTransforms END ALTER TABLE dbo.MSSQueryTransforms WITH NOCHECK ADD CONSTRAINT PK_MSSQueryTransforms PRIMARY KEY  CLUSTERED\r\n    (\r\n        [Id]\r\n    )  ON [PRIMARY] \r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBestBetResults') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSBestBetResults(\r\n  [Id] [uniqueidentifier] NOT NULL,\r\n  [OwnerId] [uniqueidentifier] NOT NULL,\r\n  [Title] [nvarchar] (100) NOT NULL,\r\n  [Url] [nvarchar] (2048) NOT NULL,\r\n  [Description] [nvarchar] (500) NULL,\r\n  [IsVisualBestBet] [bit] NOT NULL,\r\n  [DeleteIfUnused] [bit] NOT NULL default 0,\r\n  [LastModified] [datetime] NOT NULL default GETUTCDATE()\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSBestBetResults') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSBestBetResults DROP CONSTRAINT PK_MSSBestBetResults END ALTER TABLE dbo.MSSBestBetResults WITH NOCHECK ADD CONSTRAINT PK_MSSBestBetResults PRIMARY KEY  CLUSTERED\r\n    (\r\n        [Id]\r\n    )  ON [PRIMARY] \r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSBestBetResults_Url') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSBestBetResults DROP CONSTRAINT UK_MSSBestBetResults_Url END ALTER TABLE dbo.MSSBestBetResults WITH NOCHECK ADD CONSTRAINT UK_MSSBestBetResults_Url UNIQUE (Url, OwnerId)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryRuleBestBetMapping') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryRuleBestBetMapping(\r\n  [BestBetId] [uniqueidentifier] NOT NULL,\r\n  [QueryRuleId] [uniqueidentifier] NOT NULL,\r\n  [Order] [tinyint] NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryRuleBestBetMapping') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryRuleBestBetMapping DROP CONSTRAINT PK_MSSQueryRuleBestBetMapping END ALTER TABLE dbo.MSSQueryRuleBestBetMapping WITH NOCHECK ADD CONSTRAINT PK_MSSQueryRuleBestBetMapping PRIMARY KEY  CLUSTERED\r\n    (\r\n        [QueryRuleId],\r\n        [BestBetId]\r\n    )  ON [PRIMARY] \r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryRuleBestBetMapping') AND name = N'IX_MSSQueryRuleBestBetMapping_BestBetId') CREATE NONCLUSTERED INDEX IX_MSSQueryRuleBestBetMapping_BestBetId ON dbo.MSSQueryRuleBestBetMapping\r\n(\r\n    [BestBetId]\r\n)  ON [PRIMARY] \r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSContextConditions') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\n    CREATE TABLE dbo.MSSContextConditions(\r\n        [Id]                [uniqueidentifier] NOT NULL,\r\n        [QueryRuleId]       [uniqueidentifier] NOT NULL,\r\n        [Order]             [tinyint]          NOT NULL,\r\n        [Expression]        [nvarchar] (2048)  NOT NULL,\r\n        [ExpressionFields]  [nvarchar] (max)  NULL,\r\n   \t    [Type]              [tinyint]          NOT NULL,\r\n        [ExtId1]            [uniqueidentifier] NULL,\r\n        [ExtId2]            [uniqueidentifier] NULL,\r\n        [ExtId3]            [uniqueidentifier] NULL,\r\n\r\n        CONSTRAINT [PK_MSSContextConditions] PRIMARY KEY CLUSTERED \r\n        (\r\n\t        [Id] ASC\r\n        ) ON [PRIMARY]\r\n    ) ON [PRIMARY]\r\n\r\n    CREATE NONCLUSTERED INDEX [IX_MSSContextConditions_QueryRuleId] ON [dbo].[MSSContextConditions] \r\n    (\r\n\t    [QueryRuleId] ASC\r\n    ) ON [PRIMARY]\r\nEND\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryConditionsTableType') CREATE TYPE dbo.MSSQueryConditionsTableType AS TABLE\r\n(\r\n    [Id] [uniqueidentifier] NOT NULL,\r\n\t[QueryRuleId] [uniqueidentifier] NOT NULL,\r\n\t[Type] [tinyint] NOT NULL,\r\n\t[Order] [tinyint] NOT NULL,\r\n\t[SubjectTermsOrigin] [tinyint] NOT NULL,\r\n\t[MatchingOptions] [tinyint] NOT NULL,\r\n\t[CreatedWithSimpleUI] [bit] NOT NULL,\r\n\t[Keyword_LCID] [int] NULL,\r\n\t[CommonQuery_SourceId] [uniqueidentifier] NULL,\r\n\t[CommonQuery_Threshold] [float] NULL,\r\n\t[CommonQuery_Additions] [nvarchar] (4000) NULL,\r\n\t[CommonlyClickedProperty_PropertyName] [nvarchar] (64) NULL,\r\n\t[CommonlyClickedProperty_PropertyValues] [nvarchar] (4000) NULL,\r\n\t[CommonlyClickedProperty_Threshold] [float] NULL,\r\n\t[RegularExpression_Pattern] [nvarchar] (512) NULL,\r\n    [TaxonomyDictionary_DisplayName] [nvarchar] (256) NULL,\r\n    [TaxonomyDictionary_TermStoreId] [uniqueidentifier] NULL,\r\n    [TaxonomyDictionary_TermSetId] [uniqueidentifier] NULL,\r\n    [TaxonomyDictionary_TermId] [uniqueidentifier] NULL,\r\n    [TaxonomyDictionary_ServiceTermStoreId] [uniqueidentifier] NULL,\r\n    [TaxonomyDictionary_SiteSubscriptionId] [uniqueidentifier] NULL,\r\n    [TaxonomyDictionary_DictionaryId] [int] NULL\r\n)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSKeywordsTableType') CREATE TYPE dbo.MSSKeywordsTableType AS TABLE\r\n(\r\n\t[QueryConditionId] [uniqueidentifier] NOT NULL,\r\n\t[Term] [nvarchar] (100)\r\n)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryActionsTableType') CREATE TYPE dbo.MSSQueryActionsTableType AS TABLE\r\n(\r\n  [Id] [uniqueidentifier] NOT NULL,\r\n  [QueryRuleId] [uniqueidentifier] NOT NULL,\r\n  [Type] [tinyint] NOT NULL,\r\n  [Order] [tinyint] NOT NULL,\r\n  [AlwaysShow] [bit] NOT NULL,\r\n  [QueryTransformId] [uniqueidentifier] NULL,\r\n  [ResultTitle] [nvarchar] (max) NULL,\r\n  [ResultTitleUrl] [nvarchar] (2048) NULL,\r\n  [GroupTemplateId] [nvarchar] (2048) NULL,\r\n  [ItemTemplateId] [nvarchar] (2048) NULL,\r\n  [Properties] [nvarchar] (max) NULL,\r\n  [ResultTableType]  [nvarchar] (64) NULL,\r\n  [ResultTitleResourceStringName] [nvarchar] (256) NULL,\r\n  [EnableOnClickThroughOptions] [tinyint] NOT NULL\r\n)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryTransformsTableType') CREATE TYPE dbo.MSSQueryTransformsTableType AS TABLE\r\n(\r\n    [Id] [uniqueidentifier] NOT NULL,\r\n    [ParentId] [uniqueidentifier] NULL,\r\n    [SourceId] [uniqueidentifier] NULL,\r\n    [QueryLanguage] [tinyint] NOT NULL DEFAULT(0),\r\n    [QueryTemplate] [nvarchar] (2048) NULL,\r\n    [Properties] [nvarchar] (max) NULL\r\n)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSBestBetsTableType') CREATE TYPE dbo.MSSBestBetsTableType AS TABLE\r\n(\r\n  [Id] [uniqueidentifier] NOT NULL,\r\n  [Title] [nvarchar] (100) NOT NULL,\r\n  [Url] [nvarchar] (2048) NOT NULL,\r\n  [Description] [nvarchar] (500) NULL,\r\n  [IsVisualBestBet] [bit] NOT NULL\r\n)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryRuleBestBetMappingTableType') CREATE TYPE dbo.MSSQueryRuleBestBetMappingTableType AS TABLE\r\n(\r\n  [QueryRuleId] [uniqueidentifier] NOT NULL,\r\n  [BestBetId] [uniqueidentifier] NOT NULL,\r\n  [Order] [tinyint] NOT NULL\r\n)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryRuleIdsTableType') CREATE TYPE dbo.MSSQueryRuleIdsTableType AS TABLE\r\n(\r\n  [QueryRuleId] [uniqueidentifier] NOT NULL,\r\n  [IsActive] [tinyint] NOT NULL,\r\n  OwnerLevel tinyint NOT NULL\r\n)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSResultSourceIdType') CREATE TYPE dbo.MSSResultSourceIdType AS TABLE\r\n(\r\n  [Id] [uniqueidentifier] NOT NULL\r\n)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSGroupMembersType') CREATE TYPE dbo.MSSGroupMembersType AS TABLE (\r\n\t[GroupId] [uniqueidentifier] NOT NULL,\r\n\t[QueryRuleId] [uniqueidentifier] NOT NULL,\r\n\t[Order] [tinyint] NOT NULL,\r\n\t[ProcessingDirective] [tinyint] NOT NULL)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSContextConditionsTableType') CREATE TYPE dbo.MSSContextConditionsTableType AS TABLE\r\n(\r\n    [Id] [uniqueidentifier] NOT NULL,\r\n\t[QueryRuleId] [uniqueidentifier] NOT NULL,\r\n\t[Order] [tinyint] NOT NULL,\r\n    [Expression]  [nvarchar] (2048)   NOT NULL,\r\n    [ExpressionFields]  [nvarchar] (max)   NULL,\r\n   \t[Type]              [tinyint]          NOT NULL,\r\n    [ExtId1]            [uniqueidentifier] NULL,\r\n    [ExtId2]            [uniqueidentifier] NULL,\r\n    [ExtId3]            [uniqueidentifier] NULL\r\n)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQuerySegmentsTableType') CREATE TYPE dbo.MSSQuerySegmentsTableType AS TABLE\r\n(\r\n  [Segment]  [nvarchar] (100) NOT NULL,\r\n  [MatchingOption] [tinyint] NOT NULL\r\n)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryStringsTableType') CREATE TYPE dbo.MSSQueryStringsTableType AS TABLE\r\n(\r\n    [Idx]   [int] NOT NULL PRIMARY KEY,\r\n    [QueryString] [nvarchar] (1024),\r\n    [QueryStringHash] int\r\n)\r\nGO\r\n";

	internal static readonly string CreateTableOwnersToDelete = "\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSOwnersToDelete') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nCREATE TABLE [dbo].[MSSOwnersToDelete]\r\n(\r\n    [Id] [uniqueidentifier] NOT NULL,\r\n    [ReleaseTime] [datetime] NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSOwnersToDelete') AND OBJECTPROPERTY(id, N'IsConstraint') = 1)\r\nBEGIN\r\n    ALTER TABLE dbo.MSSOwnersToDelete DROP CONSTRAINT PK_MSSOwnersToDelete\r\nEND\r\nALTER TABLE dbo.MSSOwnersToDelete WITH NOCHECK ADD CONSTRAINT PK_MSSOwnersToDelete PRIMARY KEY CLUSTERED ([Id]) ON [PRIMARY] \r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSOwnersToDelete') AND name = N'IX_MSSOwnersToDelete_ReleaseTime')\r\nBEGIN\r\n    DROP INDEX dbo.MSSOwnersToDelete.IX_MSSOwnersToDelete_ReleaseTime\r\nEND\r\nCREATE NONCLUSTERED INDEX [IX_MSSOwnersToDelete_ReleaseTime] ON [dbo].[MSSOwnersToDelete]([ReleaseTime])\r\nGO\r\n";

	internal static readonly string CreateTableDefaultSources = "\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSDefaultSources') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nCREATE TABLE [dbo].[MSSDefaultSources]\r\n(\r\n\t[OwnerId]   [uniqueidentifier] NOT NULL,\r\n\t[SourceId]  [uniqueidentifier] NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSDefaultSources') AND OBJECTPROPERTY(id, N'IsConstraint') = 1)\r\nBEGIN\r\n    ALTER TABLE [dbo].[MSSDefaultSources] DROP CONSTRAINT PK_MSSDefaultSources\r\nEND\r\nALTER TABLE [dbo].[MSSDefaultSources] WITH NOCHECK ADD CONSTRAINT PK_MSSDefaultSources PRIMARY KEY CLUSTERED ([OwnerId]) ON [PRIMARY] \r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSDefaultSources') AND name = N'IX_MSSDefaultSources_SourceId')\r\nBEGIN\r\n    DROP INDEX [dbo].[MSSDefaultSources].IX_MSSDefaultSources_SourceId\r\nEND\r\nCREATE NONCLUSTERED INDEX IX_MSSDefaultSources_SourceId ON [dbo].[MSSDefaultSources]([SourceId])\r\nGO\r\n";

	internal static readonly string SplitMSSBestBetResultsUrl = "\r\nALTER TABLE dbo.MSSBestBetResults DROP CONSTRAINT UK_MSSBestBetResults_Url \r\nGO\r\n-- it cannot be longer than 442 because existing index would not allow to add such record\r\nALTER TABLE dbo.MSSBestBetResults ALTER COLUMN Url nvarchar(442) NOT NULL\r\nGO\r\nALTER TABLE dbo.MSSBestBetResults ADD Url2 nvarchar(1606) NULL\r\nGO\r\nALTER TABLE dbo.MSSBestBetResults WITH NOCHECK ADD CONSTRAINT UK_MSSBestBetResults_Url UNIQUE (Url, OwnerId)\r\nGO\r\n";

	internal static readonly string CreateImportMapTableType = "\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSImportMapTableType') CREATE TYPE dbo.MSSImportMapTableType AS TABLE\r\n(\r\n\t[OriginalId]       [uniqueidentifier] NOT NULL,\r\n\t[ImportedId]       [uniqueidentifier] NOT NULL,\r\n    [RecordType]       [nvarchar] (16)    NOT NULL\r\n) \r\nGO\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSImportMap') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSImportMap\r\n(\r\n\t[OriginalId]       [uniqueidentifier] NOT NULL,\r\n\t[ImportedId]       [uniqueidentifier] NOT NULL,\r\n    [RecordType]       [nvarchar] (16)    NOT NULL,\r\n\t[OwnerId]          [uniqueidentifier] NOT NULL\r\n) \r\nON [PRIMARY]\r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSImportMap') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSImportMap DROP CONSTRAINT PK_MSSImportMap END ALTER TABLE dbo.MSSImportMap WITH NOCHECK ADD CONSTRAINT PK_MSSImportMap PRIMARY KEY CLUSTERED ([OriginalId], [OwnerId]) ON [PRIMARY] \r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UQ_MSSImportMap_ImportedId') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSImportMap DROP CONSTRAINT UQ_MSSImportMap_ImportedId END ALTER TABLE dbo.MSSImportMap WITH NOCHECK ADD CONSTRAINT UQ_MSSImportMap_ImportedId UNIQUE ([ImportedId]) ON [PRIMARY] \r\nGO\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSImportMap') AND name = N'IX_MSSImportMap_OwnerId') CREATE NONCLUSTERED INDEX IX_MSSImportMap_OwnerId ON dbo.MSSImportMap ([OwnerId]) ON [PRIMARY] \r\nGO\r\n";

	internal static readonly string UpdatePhoneNumberTransformAction = "\r\n        IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'ResultTitleUrl')\r\n        BEGIN\r\n                UPDATE dbo.MSSQueryActions \r\n                    SET ResultTitleUrl = " + SqlValue("peopleresults.aspx?k=PhoneNumber:{area?}{number1?}{number2?}{extension?}") + "\r\n                WHERE QueryRuleId = N'" + QueryRuleDatabaseManager.PhoneNumberPeopleQueryRuleId + "'\r\n        END\r\n        BEGIN\r\n                UPDATE dbo.MSSQueryActions \r\n                    SET ResultTitleUrl = " + SqlValue("peopleresults.aspx?k=PhoneNumber:{area?}{number1?}{number2?}{extension?}") + "\r\n                WHERE QueryRuleId = N'" + QueryRuleDatabaseManager.PhoneNumberOrganicQueryRuleId + "'\r\n        END\r\n        GO\r\n\r\n        IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryTransforms' AND COLUMN_NAME = 'QueryTemplate')\r\n        BEGIN\r\n                UPDATE dbo.MSSQueryTransforms \r\n                    SET QueryTemplate = " + SqlValue("PhoneNumber:\"{area?}{number1?}{number2?}{extension?}\"") + "\r\n                WHERE Id = N'" + QueryRuleDatabaseManager.PhoneNumberPeopleQueryTransformId + "'\r\n        END\r\n        BEGIN\r\n                UPDATE dbo.MSSQueryTransforms \r\n                    SET QueryTemplate = " + SqlValue("PhoneNumber:\"{area?}{number1?}{number2?}{extension?}\"") + "\r\n                WHERE Id = N'" + QueryRuleDatabaseManager.PhoneNumberOrganicQueryTransformId + "'\r\n        END\r\n        GO\r\n";

	internal static readonly string UpdateOOBQueryActionAlwaysShow = "\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'AlwaysShow')\r\n            BEGIN\r\n                UPDATE dbo.MSSQueryActions \r\n                    SET AlwaysShow = " + SqlValue(true) + "\r\n                WHERE QueryRuleId = N'" + QueryRuleDatabaseManager.LocationPeopleQueryRuleId + "'\r\n\r\n                UPDATE dbo.MSSQueryActions \r\n                    SET AlwaysShow = " + SqlValue(true) + "\r\n                WHERE QueryRuleId = N'" + QueryRuleDatabaseManager.PhoneNumberPeopleQueryRuleId + "'\r\n\r\n                UPDATE dbo.MSSQueryActions \r\n                    SET AlwaysShow = " + SqlValue(true) + "\r\n                WHERE QueryRuleId = N'" + QueryRuleDatabaseManager.PeopleNamePeopleSourceQueryRuleId + "'\r\n\r\n            END\r\n            GO\r\n";

	internal static readonly string MigrateLocationToSource = "\r\nDECLARE @LocationsCount INT\r\nSET @LocationsCount = -1\r\nSELECT @LocationsCount = COUNT(*)\r\nFROM dbo.MSSLocations\r\nWHERE LocationType in (0, 2)\r\n  AND InternalName NOT IN (SELECT Name FROM dbo.MSSSources)\r\n\r\nIF @LocationsCount > 0\r\nBEGIN\r\n    DECLARE @OwnerId UNIQUEIDENTIFIER\r\n    SET @OwnerId = NULL\r\n    SELECT @OwnerId = Id\r\n    FROM dbo.MSSOwners\r\n    WHERE SiteId IS NULL\r\n      AND SiteCollectionId IS NULL\r\n      AND TenantId IS NULL\r\n      AND FarmId IS NULL\r\n\r\n    IF @OwnerId IS NOT NULL\r\n    BEGIN\r\n        INSERT INTO dbo.MSSSources\r\n        (\r\n            [Active],\r\n            [AuthInfoType],\r\n            [AuthInfoData],\r\n            [BuiltIn],\r\n            [ConnectionTimeout],\r\n            [ConnectionUrlTemplate],\r\n            [CreatedDate],\r\n            [Description],\r\n            [IndexOffset],\r\n            [LastModifiedDate],\r\n            [MaximumResponseLength],\r\n            [Name],\r\n            [ProviderId],\r\n            [OwnerId]\r\n        )\r\n        SELECT\r\n            1,\r\n            a.Type,\r\n            a.Data,\r\n            0,\r\n            " + Source.DefaultConnectionTimeout + ",\r\n            u.UrlTemplate,\r\n            GETUTCDATE(),\r\n            l.AdminDescription,\r\n            " + Source.DefaultIndexOffset + ",\r\n            GETUTCDATE(),\r\n            CASE WHEN (l.LocationType = 0)\r\n            THEN\r\n                " + Source.DefaultMaximumResponseLength + "\r\n            ELSE\r\n                " + Source.DefaultResponseLength + "\r\n            END,\r\n            l.InternalName,\r\n            CASE WHEN (l.LocationType = 0)\r\n            THEN\r\n                CASE WHEN (l.QueryRestriction like N'scope:\"" + StringResourceManager.GetString(LocStringId.PeopleSearch_Scope) + "\"' OR l.InternalName like N'LocalPeopleSearchIndex')\r\n                THEN\r\n                    N'" + Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalPeopleProviderId + "'\r\n                ELSE\r\n                    N'" + Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderId + "'\r\n                END\r\n            ELSE\r\n                N'" + Microsoft.Office.Server.Search.Administration.Query.SearchProvider.OpenSearchProviderId + "'\r\n            END,\r\n            @OwnerId\r\n        FROM dbo.MSSLocations AS l\r\n             JOIN dbo.MSSLocationAuthentication AS a ON l.Id = a.LocationId\r\n             JOIN dbo.MSSLocationUrlTemplates AS u ON l.Id = u.LocationId\r\n        WHERE l.LocationType in (0, 2)\r\n          AND l.InternalName NOT IN (SELECT Name FROM dbo.MSSSources)\r\n          AND u.TemplateType = 0\r\n\r\n        IF @@ROWCOUNT <= 0\r\n            RAISERROR('Search.LocationToSourceMigration.Failed', 16, 0)\r\n    END\r\n    ELSE\r\n        RAISERROR('Search.LocationToSourceMigration.OwnerNotConfigured', 16, 0)\r\nEND\r\n";

	internal static string UpgradeUserSegmentAndBestBetSchema = "\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryConfigurationSystem') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) and\r\n    not Exists(select * from sys.columns where Name = N'UserSegmentLastModified' and Object_ID = Object_ID(N'MSSQueryConfigurationSystem')) \r\nalter TABLE dbo.MSSQueryConfigurationSystem ADD [UserSegmentLastModified][datetime] NOT NULL default GETUTCDATE()\r\ngo\r\n\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBestBetResults') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) and\r\n    not Exists(select * from sys.columns where Name = N'DeleteIfUnused' and Object_ID = Object_ID(N'MSSBestBetResults')) \r\nalter TABLE dbo.MSSBestBetResults ADD [DeleteIfUnused] [bit] NOT NULL default 0\r\nGO  \r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBestBetResults') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) and\r\n    not Exists(select * from sys.columns where Name = N'LastModified' and Object_ID = Object_ID(N'MSSBestBetResults')) \r\nalter TABLE dbo.MSSBestBetResults ADD [LastModified] [datetime] NOT NULL default GETUTCDATE()\r\nGO  \r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryActions') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) and\r\n    not Exists(select * from sys.columns where Name = N'EnableOnClickThroughOptions' and Object_ID = Object_ID(N'MSSQueryActions')) \r\nalter table dbo.MSSQueryActions add EnableOnClickThroughOptions tinyint NOT NULL default 0\r\nGO \r\n\r\nupdate dbo.MSSQueryActions set EnableOnClickThroughOptions = 3 where Type != 2\r\nGO\r\n\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSUserSegments') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSUserSegments(\r\n  [Id] [uniqueidentifier] NOT NULL,\r\n  [OwnerId] [uniqueidentifier] NOT NULL,\r\n  [DisplayName] [nvarchar] (100) NOT NULL,\r\n  [Description] [nvarchar] (500) NULL,\r\n  [DeleteIfUnused] [bit] NOT NULL,\r\n  [LastModified] [datetime] NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSUserSegments') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSUserSegments DROP CONSTRAINT PK_MSSUserSegments END ALTER TABLE dbo.MSSUserSegments WITH NOCHECK ADD CONSTRAINT PK_MSSUserSegments PRIMARY KEY  CLUSTERED\r\n    (\r\n        [Id]\r\n    )  ON [PRIMARY] \r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSUserSegments_DisplayName') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN \r\nALTER TABLE dbo.MSSUserSegments DROP CONSTRAINT UK_MSSUserSegments_DisplayName END ALTER TABLE dbo.MSSUserSegments WITH NOCHECK ADD CONSTRAINT UK_MSSUserSegments_DisplayName UNIQUE (DisplayName, OwnerId)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSUserSegmentTerms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSUserSegmentTerms(\r\n  [TermId] [uniqueidentifier] NOT NULL,\r\n  [UserSegmentId] [uniqueidentifier] NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSUserSegmentTerms') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSUserSegmentTerms DROP CONSTRAINT PK_MSSUserSegmentTerms END ALTER TABLE dbo.MSSUserSegmentTerms WITH NOCHECK ADD CONSTRAINT PK_MSSUserSegmentTerms PRIMARY KEY  CLUSTERED\r\n    (\r\n        [UserSegmentId],\r\n        [TermId]\r\n    )  ON [PRIMARY] \r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSDeletedUserSegments') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSDeletedUserSegments\r\n(\r\n\t[Id]         [uniqueidentifier] NOT NULL,\r\n\t[OwnerId]    [uniqueidentifier] NOT NULL,\r\n\t[DeleteTime] [datetime] NOT NULL\r\n) \r\nON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSDeletedUserSegments') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSDeletedUserSegments DROP CONSTRAINT PK_MSSDeletedUserSegments END ALTER TABLE dbo.MSSDeletedUserSegments WITH NOCHECK ADD CONSTRAINT PK_MSSDeletedUserSegments PRIMARY KEY CLUSTERED ([Id]) ON [PRIMARY] \r\nGO\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSDeletedUserSegments') AND name = N'IX_MSSDeletedUserSegments_DeleteTime') CREATE NONCLUSTERED INDEX IX_MSSDeletedUserSegments_DeleteTime ON dbo.MSSDeletedUserSegments\r\n(\r\n    [DeleteTime]\r\n)  ON [PRIMARY] \r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddUserSegment' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddUserSegment\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateUserSegment' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateUserSegment\r\nGO\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSUSerSegmentTermTableType') DROP TYPE dbo.MSSUSerSegmentTermTableType\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSUSerSegmentTermTableType') CREATE TYPE dbo.MSSUSerSegmentTermTableType AS TABLE\r\n(\r\n  [UserSegmentId] [uniqueidentifier] NOT NULL,\r\n  [TermId] [uniqueidentifier] NOT NULL\r\n)\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateContextConditions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateContextConditions\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddQueryRule\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryRule\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryActions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryActions\r\nGO\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryActionsTableType') DROP TYPE dbo.MSSQueryActionsTableType\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryActionsTableType') CREATE TYPE dbo.MSSQueryActionsTableType AS TABLE\r\n(\r\n  [Id] [uniqueidentifier] NOT NULL,\r\n  [QueryRuleId] [uniqueidentifier] NOT NULL,\r\n  [Type] [tinyint] NOT NULL,\r\n  [Order] [tinyint] NOT NULL,\r\n  [AlwaysShow] [bit] NOT NULL,\r\n  [QueryTransformId] [uniqueidentifier] NULL,\r\n  [ResultTitle] [nvarchar] (max) NULL,\r\n  [ResultTitleUrl] [nvarchar] (2048) NULL,\r\n  [GroupTemplateId] [nvarchar] (2048) NULL,\r\n  [ItemTemplateId] [nvarchar] (2048) NULL,\r\n  [Properties] [nvarchar] (max) NULL,\r\n  [ResultTableType]  [nvarchar] (64) NULL,\r\n  [ResultTitleResourceStringName] [nvarchar] (256) NULL,\r\n  [EnableOnClickThroughOptions] [tinyint] NOT NULL\r\n\r\n)\r\nGO\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSContextConditionsTableType') DROP TYPE dbo.MSSContextConditionsTableType\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSContextConditionsTableType') CREATE TYPE dbo.MSSContextConditionsTableType AS TABLE\r\n(\r\n    [Id] [uniqueidentifier] NOT NULL,\r\n\t[QueryRuleId] [uniqueidentifier] NOT NULL,\r\n\t[Order] [tinyint] NOT NULL,\r\n    [Expression]  [nvarchar] (2048)        NULL,\r\n    [ExpressionFields]  [nvarchar] (max)   NULL,\r\n   \t[Type]              [tinyint]          NOT NULL,\r\n    [ExtId1]            [uniqueidentifier] NULL,\r\n    [ExtId2]            [uniqueidentifier] NULL,\r\n    [ExtId3]            [uniqueidentifier] NULL\r\n\r\n)\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSContextConditions') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) \r\nalter TABLE dbo.MSSContextConditions alter column Expression nvarchar(2048) null\r\nGO  \r\n\r\n\r\n        ";

	internal static readonly string GroupTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Group_Default.js";

	internal static readonly string PeopleTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Person.js";

	internal static readonly string PeopleIntentTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Person_CompactHorizontal.js";

	internal static readonly string ConversationsTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_MicroBlog.js";

	internal static readonly string PeopleNameQueryTemplate = string.Format(CultureInfo.InvariantCulture, "{{{0}}} PreferredName:\"{{{0}}}\"", new object[1] { "subjectTerms" });

	internal static readonly string PeopleNameResultTitleUrlTemplate = string.Format(CultureInfo.InvariantCulture, "peopleresults.aspx?k={{{0}}}&rm1=5DF7BA10%2D55D6%2D4da1%2DB55F%2D896F7BCB486B", new object[1] { "subjectTerms" });

	internal static readonly string PeopleExpertiseResultTitleUrlTemplate = string.Format(CultureInfo.InvariantCulture, "peopleresults.aspx?k={{{0}}}&rm1=C8BDD081%2D7379%2D4c71%2DAAC8%2D61B6AA6E25A6&e=1", new object[1] { "searchTerms" });

	internal static readonly string DocumentsByQueryTemplate = string.Format(CultureInfo.InvariantCulture, "{{{0}}} Author:\"{{{0}}}\" XRANK(cb=5000.00) IsDocument=1", new object[1] { "subjectTerms" });

	internal static readonly string DocumentsByResultTitleUrlTemplate = "{resultsurl}?k={subjectTerms} Author:\"{subjectTerms}\"";

	internal static readonly StringCollection DefaultPeopleHitHighlightedProperties = new StringCollection { "AboutMe", "BaseOfficeLocation", "Department", "Interests", "JobTitle", "PastProjects", "PreferredName", "Responsibilities", "Skills", "YomiDisplayName" };

	private static JavaScriptSerializer scriptSerializer = new JavaScriptSerializer();

	internal static string UpdateVideoQueryTransformTemplateToLatest = "\r\n            IF (EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryTransforms' AND COLUMN_NAME = 'QueryTemplate')\r\n            AND EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryTransforms' AND COLUMN_NAME = 'Id'))\r\n            BEGIN\r\n                UPDATE dbo.MSSQueryTransforms \r\n                    SET QueryTemplate = N'" + SearchProvisionUtils.QueryExpressions.VideoQueryTransform + "'\r\n                WHERE Id = N'" + QueryRuleDatabaseManager.VideoSourceQueryTransformId + "'\r\n            END\r\n            GO\r\n            ";

	internal static string UpdateVideoQueryTransformProperties = "\r\n            IF (EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryTransforms' AND COLUMN_NAME = 'Properties')\r\n            AND EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryTransforms' AND COLUMN_NAME = 'Id'))\r\n            BEGIN\r\n                UPDATE dbo.MSSQueryTransforms \r\n                    SET Properties = N'" + QueryTransform.SeralizeQueryProperties(VideoSourceProperties) + "'\r\n                WHERE Id = N'" + QueryRuleDatabaseManager.VideoSourceQueryTransformId + "'\r\n            END\r\n            GO\r\n            ";

	internal static string UpdateVideoItemResultTypeRule = "\r\n            IF (EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSResultItemTypes' AND COLUMN_NAME = 'Rules')\r\n            AND EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSResultItemTypes' AND COLUMN_NAME = 'InternalID'))\r\n            BEGIN\r\n                UPDATE dbo.MSSResultItemTypes \r\n                    SET Rules = N'" + ResultItemTypeFactory.VideoRule.ToXml() + "'\r\n                WHERE InternalID = N'15F4277C-4674-45E8-BFBD-D295D168F725'\r\n            END\r\n            GO\r\n            ";

	internal static string UpdateMicroblogItemResultTypeRule = "\r\n            IF (EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSResultItemTypes' AND COLUMN_NAME = 'Rules')\r\n            AND EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSResultItemTypes' AND COLUMN_NAME = 'InternalID'))\r\n            BEGIN\r\n                UPDATE dbo.MSSResultItemTypes \r\n                    SET Rules = N'" + ResultItemTypeFactory.MicroBlogRule.ToXml() + "'\r\n                WHERE InternalID = N'3301586C-3343-448b-AB24-A0D6A5935795'\r\n            END\r\n            GO\r\n            ";

	internal static string RecentlyChangedItemsQueryTransform = "{?path:{Scope}} {?owstaxIdMetadataAllTagsInfo:{Tag}} (IsDocument:\"True\" OR contentclass:\"STS_ListItem\")";

	internal static string ItemsMatchingATagQueryTransform = "{searchTerms?} {?path:{Scope}} {?owstaxIdMetadataAllTagsInfo:{Tag}} (IsDocument:\"True\" OR contentclass:\"STS_ListItem\")";

	internal static string ItemsMatchingAContentTypeQueryTransform = "{searchTerms?} {?path:{Scope}} {?owstaxIdMetadataAllTagsInfo:{Tag}} {?ContentTypeId:{ContentTypeId}}";

	internal static string ItemsRelatedToCurrentUserQueryTransform = "{?path:{Scope}} {?owstaxIdMetadataAllTagsInfo:{Tag}} {?ContentTypeId:{ContentTypeId}} People:{User} (IsDocument:\"True\" OR contentclass:\"STS_ListItem\")";

	internal static string RecommendedItemsQueryTransform = "{searchTerms?} recommendedfor:{RecsURL} {?path:{Scope}} {?ContentTypeId:{ContentTypeId}} (IsDocument:\"True\" OR contentclass:\"STS_ListItem\")";

	internal static string ItemsWithSameKeywordAsThisItemQueryTransform = "{searchTerms?} (size=-1 {?OR {ListItem.Keyphrases}}) AND (NOT path:{ListItem.QuotedUrl}) {?path:{Scope}} (ContentTypeId:0x01* AND NOT ContentTypeId:0x0120*)";

	internal static string PopularItemsQueryTransform = "{searchTerms?} {?path:{Scope}} {?owstaxIdMetadataAllTagsInfo:{Tag}} {?ContentTypeId:{ContentTypeId}} (IsDocument:\"True\" OR contentclass:\"STS_ListItem\")";

	internal static string PicturesQueryTransform = "{?path:{Scope}} {?owstaxIdMetadataAllTagsInfo:{Tag}} (ContentTypeId:0x0101009148F5A04DDD49cbA7127AADA5FB792B00AADE34325A8B49cdA8BB4DB53328F214* OR ContentTypeId:0x010102*)";

	internal static string PagesQueryTransform = "{?path:{Scope}} {?owstaxIdMetadataAllTagsInfo:{Tag}} ContentTypeId:0x010100C568DB52D9D0A14D9B2FDCC96666E9F2007948130EC3DB064584E219954237AF39* (IsDocument:\"True\" OR contentclass:\"STS_ListItem\")";

	internal static string DocumentsQueryTransform = "{?path:{Scope}} {?owstaxIdMetadataAllTagsInfo:{Tag}} (FileExtension:doc OR FileExtension:docx OR FileExtension:xls OR FileExtension:xlsx OR FileExtension:ppt OR FileExtension:pptx OR FileExtension:pdf) (IsDocument:\"True\" OR contentclass:\"STS_ListItem\")";

	internal static string WikiQueryTransform = "{?path:{Scope}} {?owstaxIdMetadataAllTagsInfo:{Tag}} (ContentTypeId:0x010100C568DB52D9D0A14D9B2FDCC96666E9F2007948130EC3DB064584E219954237AF39004C1F8B46085B4d22B1CDC3DE08CFFB9C* OR ContentTypeId:0x010108*) (IsDocument:\"True\" OR contentclass:\"STS_ListItem\")";

	private static string qtUpgraderTemplate = "IF EXISTS (SELECT * FROM dbo.MSSQueryTransforms WHERE ParentId = '{0}')\r\n                  BEGIN\r\n                    UPDATE dbo.MSSQueryTransforms SET QueryTemplate = '{1}'\r\n                    WHERE ParentId = '{2}'\r\n                  END";

	private static string qtPropertiesUpgraderTemplate = "IF EXISTS (SELECT * FROM dbo.MSSQueryTransforms WHERE ParentId = '{0}')\r\n                  BEGIN\r\n                    UPDATE dbo.MSSQueryTransforms SET Properties = '{1}'\r\n                    WHERE ParentId = '{2}'\r\n                  END";

	private static string resultActionUpgraderTemplate = "IF EXISTS (SELECT * FROM dbo.MSSQueryActions WHERE Id = '{0}')\r\n                  BEGIN\r\n                    UPDATE dbo.MSSQueryActions SET QueryTransformId = '{1}'\r\n                    WHERE Id = '{2}'\r\n                  END";

	private static string queryRuleNameUpgraderTemplate = "IF EXISTS (SELECT * FROM dbo.MSSQueryRules WHERE Id = '{0}')\r\n                  BEGIN\r\n                    UPDATE dbo.MSSQueryRules SET DisplayName = {1}\r\n                    WHERE Id = '{2}'\r\n                  END";

	private static string insertQTStatementPrefix = "IF NOT EXISTS (SELECT * FROM dbo.MSSQueryTransforms WHERE Id = '{0}')\r\n                BEGIN";

	private static string insertQTStatementSuffix = "END";

	internal static readonly string UpgradeOOBResultTypes = "\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSResultTypeMapping_ResultItemTypeID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) \r\n    ALTER TABLE dbo.MSSResultTypeMapping DROP CONSTRAINT FK_MSSResultTypeMapping_ResultItemTypeID\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSResultTypeMapping_DisplayTemplateID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) \r\n    ALTER TABLE dbo.MSSResultTypeMapping DROP CONSTRAINT FK_MSSResultTypeMapping_DisplayTemplateID\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSResultItemTypes_SourceID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) \r\n    ALTER TABLE dbo.MSSResultItemTypes DROP CONSTRAINT FK_MSSResultItemTypes_SourceID\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSResultItemTypes_OwnerID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) \r\n    ALTER TABLE dbo.MSSResultItemTypes DROP CONSTRAINT FK_MSSResultItemTypes_OwnerID\r\nGO\r\n\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'Unique_MSSResultTypeMapping') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) \r\n    ALTER TABLE dbo.MSSResultTypeMapping DROP CONSTRAINT Unique_MSSResultTypeMapping\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'Unique_MSSResultItemTypes') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) \r\n    ALTER TABLE dbo.MSSResultItemTypes DROP CONSTRAINT Unique_MSSResultItemTypes\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSResultTypeMapping') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) \r\nDROP TABLE dbo.MSSResultTypeMapping\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSDisplayTemplates') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) \r\nDROP TABLE dbo.MSSDisplayTemplates\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSResultItemTypes') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) \r\nDROP TABLE dbo.MSSResultItemTypes\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSResultItemTypes') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) \r\nCREATE TABLE dbo.MSSResultItemTypes (\r\n\t[ID] [int] IDENTITY(0,1),\r\n\t[InternalID] [uniqueidentifier] NOT NULL,\r\n\t[Name] [nvarchar] ( 255 ) NOT NULL, \r\n\t[OwnerID] [uniqueidentifier] NOT NULL,\r\n\t[Rules] [xml] NOT NULL,\r\n\t[RulePriority] [int] NOT NULL,\r\n\t[DisplayProperties] [nvarchar] (max) NULL,\r\n\t[BuiltIn] [bit] NOT NULL,\r\n\t[SourceID] [uniqueidentifier] NULL,\r\n\t[LastModifiedDate] [datetime] NOT NULL,\r\n\t[OptimizeForFrequentUse] [bit] NOT NULL,\r\n\t[DisplayTemplateUrl] [nvarchar] (max) NOT NULL\r\n\t)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSResultItemTypes') AND name = N'IX_MSSResultItemTypes') \r\n    CREATE UNIQUE CLUSTERED INDEX IX_MSSResultItemTypes ON dbo.MSSResultItemTypes ([ID]) ON [PRIMARY]\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSResultItemTypes') AND name = N'IX_MSSResultItemTypesInternalId') \r\n    CREATE UNIQUE NONCLUSTERED INDEX IX_MSSResultItemTypesInternalId ON dbo.MSSResultItemTypes ([InternalID]) ON [PRIMARY]\r\nGO" + Environment.NewLine + ProvisionOOBResultTypes + Environment.NewLine;

	internal static readonly string UpdateResultTypeDisplayPropertiesAndRules = "UPDATE [dbo].MSSResultItemTypes SET DisplayProperties = DisplayProperties + 'SecondaryFileExtension,DisplayAuthor'\r\n                WHERE DisplayTemplateUrl in (\r\n                    " + SqlValue("~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js") + ",\r\n                    " + SqlValue("~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Word.js") + ",\r\n                    " + SqlValue("~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_PowerPoint.js") + ",\r\n                    " + SqlValue("~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_PDF.js") + ",\r\n                    " + SqlValue("~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Excel.js") + ",\r\n                    " + SqlValue("~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_OfficeDocument.js") + ",\r\n                    " + SqlValue("~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Picture.js") + ",\r\n                    " + SqlValue("~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_OneNote.js") + ")\r\n                    AND BuiltIn=1\r\n            UPDATE [dbo].MSSResultItemTypes SET Rules = " + SqlValue(ResultItemTypeFactory.ListItemRule.ToXml()) + " WHERE Id = " + SqlValue(6) + "\r\n\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSResultItemTypes_SourceID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) \r\n                ALTER TABLE dbo.MSSResultItemTypes DROP CONSTRAINT FK_MSSResultItemTypes_SourceID\r\n            GO\r\n\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'FK_MSSResultItemTypes_OwnerID') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) \r\n                ALTER TABLE dbo.MSSResultItemTypes DROP CONSTRAINT FK_MSSResultItemTypes_OwnerID\r\n            GO";

	internal static readonly string ProvisionOOBResultTypes = "SET IDENTITY_INSERT dbo.MSSResultItemTypes ON" + Environment.NewLine + ProvisionStatementForResultTypes(9, 1, "36560553-ADF2-409f-B1B7-462F04DA4A8B", LocStringId.RichResults_ResultItemType_DefaultPeople_DisplayName, ResultItemTypeFactory.DefaultRule, "AboutMe,AccountName,Department,HitHighlightedProperties,Interests,JobTitle,LastModifiedTime,Memberships,PastProjects,Path,PictureURL,PreferredName,Responsibilities,Schools,SipAddress,Skills,WorkEmail,YomiDisplayName", PeopleTemplate, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(26, 2, "AB0150DD-86D7-4661-ADA0-A5FB7A3422C4", LocStringId.RichResults_ResultItemType_Access_Name, ResultItemTypeFactory.AccessRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta,ServerRedirectedURL", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_OfficeDocument.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(3, 3, "A17E459C-877A-4867-A7CA-F097816EBCBA", LocStringId.RichResults_ResultItemType_Excel_Name, ResultItemTypeFactory.ExcelRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta,ServerRedirectedURL,ServerRedirectedEmbedURL,ServerRedirectedPreviewURL", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Excel.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(12, 4, "DEE0DAC8-0057-4004-948B-9706A1E699BE", LocStringId.RichResults_ResultItemType_OneNote_Name, ResultItemTypeFactory.OneNoteRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta,ServerRedirectedURL", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_OneNote.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(2, 5, "AEFCB9D6-76A1-4B66-A030-35DBB5C6EABB", LocStringId.RichResults_ResultItemType_PowerPoint_Name, ResultItemTypeFactory.PowerPointRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta,ServerRedirectedURL,SectionNames,SectionIndexes,ServerRedirectedEmbedURL,ServerRedirectedPreviewURL", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_PowerPoint.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(13, 6, "A155A6CA-F29B-4F61-ACEB-7CC177F377A8", LocStringId.RichResults_ResultItemType_Publisher_Name, ResultItemTypeFactory.PublisherRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta,ServerRedirectedURL", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_OfficeDocument.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(14, 7, "A930B5DE-A256-4334-A326-7C982B15A6EA", LocStringId.RichResults_ResultItemType_Visio_Name, ResultItemTypeFactory.VisioRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta,ServerRedirectedURL", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_OfficeDocument.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(1, 8, "ABB82DEA-ADF3-4F5E-A284-4C899B1E8F2C", LocStringId.RichResults_ResultItemType_Word_Name, ResultItemTypeFactory.WordRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta,ServerRedirectedURL,SectionNames,SectionIndexes,ServerRedirectedEmbedURL,ServerRedirectedPreviewURL", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Word.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(29, 9, "A03551C7-F530-49EF-B5B0-56AFF721D36F", LocStringId.RichResults_ResultItemType_Discussion_Name, ResultItemTypeFactory.DiscussionRule, "Title,AuthorOWSUSER,Path,SiteLogo,SiteDescription,CollapsingStatus,DocId,HitHighlightedProperties,ViewsLifeTime,ViewsRecent,FileExtension,deeplinks,importance,FileType,ReplyCount,LikesCount,DiscussionBestAnswerID,DiscussionCategory,DiscussionPost,Created,DiscussionLikesCount", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Discussion.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(30, 10, "AA208D92-34B3-4DDC-809E-B84704B86D2F", LocStringId.RichResults_ResultItemType_Reply_Name, ResultItemTypeFactory.ReplyRule, "Title,AuthorOWSUSER,Path,SiteLogo,SiteDescription,CollapsingStatus,DocId,HitHighlightedProperties,ViewsLifeTime,ViewsRecent,FileExtension,deeplinks,importance,FileType,ReplyCount,LikesCount,DiscussionBestAnswerID,DiscussionCategory,DiscussionPost,Created", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Reply.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(7, 11, "AE8B2141-926F-4A66-A438-6B8F24154164", LocStringId.RichResults_ResultItemType_Email_Name, ResultItemTypeFactory.EmailRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(8, 12, "AD8CD13E-DA4A-4EEC-B1E2-D449ECDD46CA", LocStringId.RichResults_ResultItemType_Image_Name, ResultItemTypeFactory.ImageRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta,PictureHeight,PictureWidth,ImageDateCreated,PictureThumbnailURL,PictureURL", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Picture.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(15, 13, "AE2C0893-FFA0-4676-A98F-FA0EC5F71CE7", LocStringId.RichResults_ResultItemType_PDF_Name, ResultItemTypeFactory.PDFRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_PDF.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(5, 14, "A57A0853-2F0C-4DF4-B533-C3C8BAE221FE", LocStringId.RichResults_ResultItemType_Text_Name, ResultItemTypeFactory.TextRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(10, 15, "15F4277C-4674-45E8-BFBD-D295D168F725", LocStringId.RichResults_ResultItemType_Video_DisplayName, ResultItemTypeFactory.VideoRule, "Title,Author,Created,Path,Description,PictureThumbnailURL,PeopleInMedia,MediaDuration,ViewsLifeTime,PictureWidth,PictureHeight,DefaultEncodingURL,ExternalMediaURL,UserEncodingURL,SecondaryFileExtension", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Video.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(4, 16, "A1AEAA99-B48F-43D9-BDD1-E7AAAE8E389F", LocStringId.Type_XML, ResultItemTypeFactory.XMLRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(17, 17, "A601A69D-4E6C-482A-BE1B-6E916FABE44E", LocStringId.RichResults_ResultItemType_ZIP_Name, ResultItemTypeFactory.ZipRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(18, 18, "A70BDE36-16C2-467E-A78F-3651D7D10E9A", LocStringId.RichResults_ResultItemType_Blog_Name, ResultItemTypeFactory.BlogRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(28, 19, "AEBA7107-5F66-4180-8EDB-40122D5FDB70", LocStringId.RichResults_ResultItemType_Community_Name, ResultItemTypeFactory.CommunityRule, "Title,Path,SiteLogo,SiteDescription,CollapsingStatus,DocId,HitHighlightedProperties,ViewsLifeTime,ViewsRecent,FileExtension,deeplinks,importance,FileType,CommunityMembersCount,CommunityRepliesCount,CommunityTopicsCount", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Community.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(19, 20, "AD8029F3-E4A0-4E7B-8511-54D1E42ABEFA", LocStringId.RichResults_ResultItemType_DiscussionBoard_Name, ResultItemTypeFactory.DiscussionBoardRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(20, 21, "A12CA4E2-F368-4C14-B461-A121022F49A4", LocStringId.RichResults_ResultItemType_DocumentLibrary_Name, ResultItemTypeFactory.DocLibRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(21, 22, "ACEF916D-0900-413D-91E9-9A9E706CD595", LocStringId.RichResults_ResultItemType_List_Name, ResultItemTypeFactory.ListRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(27, 23, "3301586C-3343-448b-AB24-A0D6A5935795", LocStringId.RichResults_ResultItemType_MicroBlog_Name, ResultItemTypeFactory.MicroBlogRule, "Title,Write,Author,ListItemID,FullPostBody,PostAuthor,RootPostOwnerID,RootPostID,AttachmentType,AttachmentURI,ReplyCount,LikesCount,MicroBlogType,Created,ModifiedBy,RootPostUniqueID,Tags,", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_MicroBlog.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(22, 24, "A07D6A4E-626F-4CC4-B484-BEFEE8B01DE0", LocStringId.RichResults_ResultItemType_PictureLibrary_Name, ResultItemTypeFactory.PictureLibraryRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(11, 25, "A61ABC7C-1CF5-49FB-8865-1F14DC0D8612", LocStringId.RichResults_ResultItemType_Site_Name, ResultItemTypeFactory.SiteRule, "Title,Path,SiteLogo,SiteDescription,CollapsingStatus,DocId,HitHighlightedProperties,ViewsLifeTime,ViewsRecent,FileExtension,deeplinks,importance,FileType", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Site.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(24, 26, "AA8C0F7F-427F-4746-87AF-D759D2EA98C7", LocStringId.RichResults_ResultItemType_Survey_Name, ResultItemTypeFactory.SurveyRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(25, 27, "A7ED2E4C-FAC6-435A-B372-870D756B2B88", LocStringId.RichResults_ResultItemType_Wiki_Name, ResultItemTypeFactory.WikiRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_WebPage.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(23, 28, "AE82048F-B1B4-4785-B737-C33E006C369F", LocStringId.RichResults_ResultItemType_PictureLibraryListItem_Name, ResultItemTypeFactory.PictureLibraryListItemRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta,PictureHeight,PictureWidth,ImageDateCreated,PictureThumbnailURL,PictureURL", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Picture.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(6, 29, "A1FDC5D6-6C9D-458B-B776-8802659FA65B", LocStringId.RichResults_ResultItemType_ListItem_Name, ResultItemTypeFactory.ListItemRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(16, 30, "A8037D72-E453-44A4-98DC-9B3929C3DA6D", LocStringId.RichResults_ResultItemType_Webpage_Name, ResultItemTypeFactory.WebpageRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_WebPage.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + ProvisionStatementForResultTypes(0, 31, "5A9777A0-6311-4039-8813-4D641F0FA2CE", LocStringId.RichResults_ResultItemType_Default_DisplayName, ResultItemTypeFactory.DefaultRule, "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta", "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js", null, "487477CC-E580-40B1-A057-0FE89DF972B8") + "SET IDENTITY_INSERT dbo.MSSResultItemTypes OFF" + Environment.NewLine;

	internal static string UpdateThrottlingAndClientTypes = "\r\n            -- Throttling Settings\r\n            -- add the table\r\n            IF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryThrottlingSettings') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryThrottlingSettings \r\n            (\r\n                [TenantId] [uniqueidentifier] NOT NULL,\r\n                [SettingName] [NVARCHAR] (100) NOT NULL,\r\n                [Value] [int] NOT NULL,\r\n                [IsDeleted] bit NOT NULL,\r\n                [LastModifiedTime] [DATETIME] NOT NULL\r\n            )\r\n            GO\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryThrottlingSettings') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryThrottlingSettings DROP CONSTRAINT PK_MSSQueryThrottlingSettings END ALTER TABLE dbo.MSSQueryThrottlingSettings WITH NOCHECK ADD CONSTRAINT PK_MSSQueryThrottlingSettings PRIMARY KEY CLUSTERED\r\n                (\r\n                    [TenantId],\r\n                    [SettingName],\r\n                    [IsDeleted]\r\n                )  ON [PRIMARY] \r\n            GO\r\n\r\n            -- insert default values\r\n            INSERT INTO dbo.MSSQueryThrottlingSettings(TenantId, SettingName, Value, IsDeleted, LastModifiedTime) VALUES ('0C37852B-34D0-418E-91C6-2AC25AF4BE5B', 'CpuThreshold', 98, 0, GETUTCDATE())\r\n            INSERT INTO dbo.MSSQueryThrottlingSettings(TenantId, SettingName, Value, IsDeleted, LastModifiedTime) VALUES ('0C37852B-34D0-418E-91C6-2AC25AF4BE5B', 'LatencyGoal', 2, 0, GETUTCDATE())\r\n            INSERT INTO dbo.MSSQueryThrottlingSettings(TenantId, SettingName, Value, IsDeleted, LastModifiedTime) VALUES ('0C37852B-34D0-418E-91C6-2AC25AF4BE5B', 'LatencyMultiplier-Top', 10, 0, GETUTCDATE())\r\n            INSERT INTO dbo.MSSQueryThrottlingSettings(TenantId, SettingName, Value, IsDeleted, LastModifiedTime) VALUES ('0C37852B-34D0-418E-91C6-2AC25AF4BE5B', 'LatencyMultiplier-Middle', 16, 0, GETUTCDATE())\r\n            INSERT INTO dbo.MSSQueryThrottlingSettings(TenantId, SettingName, Value, IsDeleted, LastModifiedTime) VALUES ('0C37852B-34D0-418E-91C6-2AC25AF4BE5B', 'LatencyMultiplier-Bottom', 26, 0, GETUTCDATE())\r\n            INSERT INTO dbo.MSSQueryThrottlingSettings(TenantId, SettingName, Value, IsDeleted, LastModifiedTime) VALUES ('0C37852B-34D0-418E-91C6-2AC25AF4BE5B', 'LoadThreshold', 50, 0, GETUTCDATE())\r\n            GO\r\n\r\n            -- Client Type Mappings\r\n            -- update table name\r\n            IF EXISTS (SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'MSSThrottlingTiers')\r\n            BEGIN\r\n                exec sp_rename 'dbo.MSSThrottlingTiers', 'MSSClientTypeMappings', 'OBJECT'\r\n            END\r\n            GO\r\n\r\n            -- add new columns\r\n            IF EXISTS (SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'MSSClientTypeMappings')\r\n            BEGIN\r\n                IF NOT EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSClientTypeMappings' AND COLUMN_NAME = 'IsSystem')\r\n                BEGIN\r\n                    ALTER TABLE dbo.MSSClientTypeMappings\r\n                        ADD IsSystem BIT NOT NULL DEFAULT 0\r\n                END\r\n\r\n                IF NOT EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSClientTypeMappings' AND COLUMN_NAME = 'IsDeleted')\r\n                BEGIN\r\n                    ALTER TABLE dbo.MSSClientTypeMappings\r\n                        ADD IsDeleted BIT NOT NULL DEFAULT 0\r\n                END\r\n\r\n                IF NOT EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSClientTypeMappings' AND COLUMN_NAME = 'LastModifiedTime')\r\n                BEGIN\r\n                    ALTER TABLE dbo.MSSClientTypeMappings\r\n                        ADD LastModifiedTime DATETIME NULL\r\n                END\r\n            END\r\n            GO\r\n\r\n            -- update new columns\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSClientTypeMappings' AND COLUMN_NAME = 'IsSystem')\r\n            BEGIN\r\n                UPDATE dbo.MSSClientTypeMappings SET IsSystem=1 WHERE ClientType IN (0, 1, 2, 3, 4, 5, 6)\r\n            END\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSClientTypeMappings' AND COLUMN_NAME = 'LastModifiedTime')\r\n            BEGIN\r\n                UPDATE dbo.MSSClientTypeMappings SET LastModifiedTime=GETUTCDATE()\r\n            END\r\n            GO\r\n\r\n            -- update constraint name\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSThrottlingTiers') AND OBJECTPROPERTY(id, N'IsConstraint') = 1)\r\n            BEGIN\r\n                ALTER TABLE dbo.MSSClientTypeMappings\r\n                    DROP CONSTRAINT PK_MSSThrottlingTiers\r\n            END\r\n            ALTER TABLE dbo.MSSClientTypeMappings WITH NOCHECK ADD CONSTRAINT PK_MSSClientTypeMappings PRIMARY KEY CLUSTERED\r\n            (\r\n                [TenantId],\r\n                [ClientType],\r\n                [IsDeleted]\r\n            )\r\n            GO\r\n\r\n            -- update default tenant id\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSClientTypeMappings' AND COLUMN_NAME = 'TenantId')\r\n            BEGIN\r\n                UPDATE dbo.MSSClientTypeMappings SET TenantId='0C37852B-34D0-418E-91C6-2AC25AF4BE5B' WHERE TenantId = '6FBCC377-10E7-45E7-BA83-8D4DBC036A21'\r\n            END\r\n            GO\r\n\r\n            -- update ids\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSClientTypeMappings' AND COLUMN_NAME = 'ClientType')\r\n            BEGIN\r\n                IF EXISTS (SELECT TOP 1 * FROM dbo.MSSClientTypeMappings WHERE ClientType >= 7)\r\n                BEGIN\r\n                    UPDATE dbo.MSSClientTypeMappings SET ClientType = ClientType + 1000 WHERE ClientType >= 7\r\n                END\r\n            END\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQLogClientType' AND COLUMN_NAME = 'id')\r\n            BEGIN\r\n                IF EXISTS (SELECT TOP 1 * FROM dbo.MSSQLogClientType WHERE id >= 7)\r\n                BEGIN\r\n                    UPDATE dbo.MSSQLogClientType SET id = id + 1000 WHERE id >= 7\r\n                END\r\n            END\r\n            GO\r\n            ";

	internal static readonly string UpgradeForLocalizationOfQueryRules = "\r\n\r\nIF NOT EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryConditions' AND COLUMN_NAME = 'Keyword_ResourceStringName')\r\nALTER TABLE dbo.MSSQueryConditions ADD [Keyword_ResourceStringName] [nvarchar] (64) NULL\r\nGO\r\n\r\nupdate dbo.MSSQueryConditions set Keyword_ResourceStringName = N'SiteQueryConditionKeywords' \r\nwhere Id = N'D3BD6976-C8FD-4DA0-8525-85AFAA7F459E' --SiteQueryConditionKeywordId\r\n\r\nupdate dbo.MSSQueryConditions set Keyword_ResourceStringName = N'WordQueryConditionKeywords' \r\nwhere Id = N'DC97C144-7634-4CC8-9E09-673FD57D6F95' --WordQueryConditionId\r\n\r\nupdate dbo.MSSQueryConditions set Keyword_ResourceStringName = N'PowerPointQueryConditionKeywords' \r\nwhere Id = N'7552D2E7-C0F2-44CC-BDCE-5E4B4C197BAA' --PowerPointQueryConditionId\r\n\r\nupdate dbo.MSSQueryConditions set Keyword_ResourceStringName = N'ExceldQueryConditionKeywords' \r\nwhere Id = N'D8CF7710-1C28-445B-A75B-9F2BD74E64D7' --ExcelQueryConditionId\r\n\r\n\r\ndelete dbo.MSSKeywords\r\nwhere QueryConditionId in \r\n(\r\n        N'D3BD6976-C8FD-4DA0-8525-85AFAA7F459E',\r\n        N'DC97C144-7634-4CC8-9E09-673FD57D6F95',\r\n        N'7552D2E7-C0F2-44CC-BDCE-5E4B4C197BAA',\r\n        N'D8CF7710-1C28-445B-A75B-9F2BD74E64D7'\r\n)\r\n\r\nGO\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryConditionsTableType') \r\nBEGIN\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryConditions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryConditions\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddQueryRule\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryRule\r\nDROP TYPE dbo.MSSQueryConditionsTableType\r\nEND\r\nGO\r\n\r\nCREATE TYPE dbo.MSSQueryConditionsTableType AS TABLE\r\n(\r\n    [Id] [uniqueidentifier] NOT NULL,\r\n    [QueryRuleId] [uniqueidentifier] NOT NULL,\r\n    [Type] [tinyint] NOT NULL,\r\n    [Order] [tinyint] NOT NULL,\r\n    [SubjectTermsOrigin] [tinyint] NOT NULL,\r\n    [MatchingOptions] [tinyint] NOT NULL,\r\n    [CreatedWithSimpleUI] [bit] NOT NULL,\r\n    [Keyword_LCID] [int] NULL,\r\n    [Keyword_ResourceStringName] [nvarchar] (64) NULL,\r\n    [CommonQuery_SourceId] [uniqueidentifier] NULL,\r\n    [CommonQuery_Threshold] [float] NULL,\r\n    [CommonQuery_Additions] [nvarchar] (4000) NULL,\r\n    [CommonlyClickedProperty_PropertyName] [nvarchar] (64) NULL,\r\n    [CommonlyClickedProperty_PropertyValues] [nvarchar] (4000) NULL,\r\n    [CommonlyClickedProperty_Threshold] [float] NULL,\r\n    [RegularExpression_Pattern] [nvarchar] (512) NULL,\r\n    [TaxonomyDictionary_DisplayName] [nvarchar] (256) NULL,\r\n    [TaxonomyDictionary_TermStoreId] [uniqueidentifier] NULL,\r\n    [TaxonomyDictionary_TermSetId] [uniqueidentifier] NULL,\r\n    [TaxonomyDictionary_TermId] [uniqueidentifier] NULL,\r\n    [TaxonomyDictionary_ServiceTermStoreId] [uniqueidentifier] NULL,\r\n    [TaxonomyDictionary_SiteSubscriptionId] [uniqueidentifier] NULL,\r\n    [TaxonomyDictionary_DictionaryId] [int] NULL\r\n)\r\nGO\r\n";

	internal static readonly string UpdateQueryActionsForMultiLingualSupport = "\r\n   IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'ResultTitle' AND CHARACTER_MAXIMUM_LENGTH <> -1)\r\n   BEGIN\r\n      ALTER TABLE dbo.MSSQueryActions ALTER COLUMN [ResultTitle] [nvarchar](max)\r\n   END\r\n   GO\r\n   UPDATE dbo.MSSQueryActions\r\n     SET ResultTitle = N'<?xml version=\"1.0\" encoding=\"utf-16\"?><LanguageStrings><LanguageString lcid=\"" + SPRegionalSettings.GlobalServerLanguage.LCID + "\" default=\"true\">' + ResultTitle + N'</LanguageString></LanguageStrings>'\r\n   WHERE ResultTitle IS NOT NULL AND ResultTitle NOT LIKE '<?xml version=\"1.0\" encoding=\"utf-16\"?><LanguageStrings>%'\r\n   GO\r\n\r\n   IF NOT EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'ResultTitleResourceStringName')\r\n   BEGIN\r\n      ALTER TABLE dbo.MSSQueryActions ADD [ResultTitleResourceStringName] nvarchar(256) NULL\r\n   END\r\n   GO\r\n   IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'ResultTitleResourceStringName')     \r\n   BEGIN\r\n   " + GetQueryActionResultTitleResourceStringProvisioningScript() + "\r\n   END\r\nGO\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryActionsTableType') \r\nBEGIN\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryActions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryActions\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddQueryRule\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryRule\r\nDROP TYPE dbo.MSSQueryActionsTableType\r\nEND\r\nGO\r\n\r\nCREATE TYPE dbo.MSSQueryActionsTableType AS TABLE\r\n(\r\n  [Id] [uniqueidentifier] NOT NULL,\r\n  [QueryRuleId] [uniqueidentifier] NOT NULL,\r\n  [Type] [tinyint] NOT NULL,\r\n  [Order] [tinyint] NOT NULL,\r\n  [AlwaysShow] [bit] NOT NULL,\r\n  [QueryTransformId] [uniqueidentifier] NULL,\r\n  [ResultTitle] [nvarchar] (256) NULL,\r\n  [ResultTitleUrl] [nvarchar] (2048) NULL,\r\n  [GroupTemplateId] [nvarchar] (2048) NULL,\r\n  [ItemTemplateId] [nvarchar] (2048) NULL,\r\n  [Properties] [nvarchar] (max) NULL,\r\n  [ResultTableType]  [nvarchar] (64) NULL,\r\n  [ResultTitleResourceStringName] [nvarchar] (256) NULL,\r\n  [EnableOnClickThroughOptions] [tinyint] NOT NULL\r\n)\r\nGO\r\n";

	internal static readonly string UpgradeForTaxonomyDictionarySize = "\r\n\r\nIF NOT EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSTaxonomyDictionaries' AND COLUMN_NAME = 'CompiledTermsCount')\r\nALTER TABLE dbo.MSSTaxonomyDictionaries ADD [CompiledTermsCount] [int] NOT NULL DEFAULT(0)\r\nGO\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSTaxonomyDictionarySizesTableType') \r\nBEGIN\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateTaxonomyDictionarySizes' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateTaxonomyDictionarySizes\r\nDROP TYPE dbo.MSSTaxonomyDictionarySizesTableType\r\nEND\r\nGO\r\n\r\nCREATE TYPE dbo.MSSTaxonomyDictionarySizesTableType AS TABLE\r\n(\r\n  [Id] [int] NOT NULL,\r\n  [CompiledTermsCount] [int] NOT NULL\r\n)\r\nGO";

	internal static readonly string AddQueryConfigIndexes = "\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryRules') AND name = N'IX_MSSQueryRules_OwnerId') CREATE NONCLUSTERED INDEX IX_MSSQueryRules_OwnerId ON dbo.MSSQueryRules ([OwnerId])  ON [PRIMARY] \r\nGO\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryTransforms') AND name = N'IX_MSSQueryTransforms_ParentId') CREATE NONCLUSTERED INDEX IX_MSSQueryTransforms_ParentId ON dbo.MSSQueryTransforms ([ParentId])  ON [PRIMARY] \r\nGO\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSResultItemTypes') AND name = N'IX_MSSResultItemTypes_OwnerID') CREATE NONCLUSTERED INDEX IX_MSSResultItemTypes_OwnerID ON dbo.MSSResultItemTypes ([OwnerID])  ON [PRIMARY] \r\nGO\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSSources') AND name = N'IX_MSSSources_OwnerId') CREATE NONCLUSTERED INDEX IX_MSSSources_OwnerId ON dbo.MSSSources ([OwnerId])  ON [PRIMARY] \r\nGO\r\n";

	internal static readonly string UpdateDefaultConstraintsMSSQueryConfigurationSystem = "\r\nDECLARE defaults_list CURSOR FOR\r\nSELECT name FROM dbo.sysobjects WHERE parent_obj=OBJECT_ID(N'[dbo].[MSSQueryConfigurationSystem]') AND type = 'D'\r\nDECLARE @Name nvarchar(255)\r\nDECLARE @sql nvarchar(255) \r\nOPEN defaults_list\r\nFETCH NEXT FROM defaults_list INTO @Name;\r\nWHILE @@FETCH_STATUS = 0\r\nBEGIN\r\n   SELECT @sql = 'ALTER TABLE [dbo].[MSSQueryConfigurationSystem] DROP CONSTRAINT ' + @Name\r\n   exec sp_executesql @sql \r\n   FETCH NEXT FROM defaults_list  INTO @Name;\r\nEND\r\nCLOSE defaults_list\r\nDEALLOCATE defaults_list\r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'DF_MSSQueryConfigurationSystem_QueryRule') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryConfigurationSystem DROP CONSTRAINT DF_MSSQueryConfigurationSystem_QueryRule END ALTER TABLE dbo.MSSQueryConfigurationSystem WITH NOCHECK ADD CONSTRAINT DF_MSSQueryConfigurationSystem_QueryRule DEFAULT (getutcdate()) FOR [QueryRuleLastModified]\r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'DF_MSSQueryConfigurationSystem_Source') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryConfigurationSystem DROP CONSTRAINT DF_MSSQueryConfigurationSystem_Source END ALTER TABLE dbo.MSSQueryConfigurationSystem WITH NOCHECK ADD CONSTRAINT DF_MSSQueryConfigurationSystem_Source DEFAULT (getutcdate()) FOR [SourceLastModified] \r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'DF_MSSQueryConfigurationSystem_ResultType') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryConfigurationSystem DROP CONSTRAINT DF_MSSQueryConfigurationSystem_ResultType END ALTER TABLE dbo.MSSQueryConfigurationSystem WITH NOCHECK ADD CONSTRAINT DF_MSSQueryConfigurationSystem_ResultType DEFAULT (getutcdate()) FOR [ResultTypeLastModified]\r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'DF_MSSQueryConfigurationSystem_UserSegment') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSQueryConfigurationSystem DROP CONSTRAINT DF_MSSQueryConfigurationSystem_UserSegment END ALTER TABLE dbo.MSSQueryConfigurationSystem WITH NOCHECK ADD CONSTRAINT DF_MSSQueryConfigurationSystem_UserSegment DEFAULT (getutcdate()) FOR [UserSegmentLastModified]\r\nGO\r\n";

	internal static readonly string RemoveStackedRelevantResultsFromActions = "\r\nupdate [dbo].[MSSQueryActions] set [ResultTableType]='RelevantResults'\r\nwhere [Id] = '" + QueryRuleDatabaseManager.RecommendedForResultBlockId + "' and [ResultTableType]='StackedRelevantResults'\r\nGO\r\n";

	internal static string UpdatePeopleItemTemplateId = "\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'ItemTemplateId')\r\n            BEGIN\r\n                UPDATE [dbo].[MSSQueryActions]\r\n                    SET [ItemTemplateId] = " + SqlValue(PeopleTemplate) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleNamePeopleSourceResultBlockId + "'\r\n\r\n                UPDATE [dbo].[MSSQueryActions] \r\n                    SET [ItemTemplateId] = " + SqlValue(PeopleTemplate) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleExpertisePeopleSourceResultBlockId + "'\r\n\r\n            END\r\n            GO\r\n            ";

	internal static string UpdatePeopleQueryTemplate = "\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryTransforms' AND COLUMN_NAME = 'QueryTemplate') \r\n            BEGIN \r\n                UPDATE [dbo].[MSSQueryTransforms] \r\n                    SET [QueryTemplate] = " + SqlValue(PeopleNameQueryTemplate) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleNameQueryTransformId + "' \r\n\r\n                UPDATE [dbo].[MSSQueryTransforms] \r\n                    SET [QueryTemplate] = " + SqlValue(PeopleNameQueryTemplate) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleNamePeopleSourceQueryTransformId + "' \r\n            END \r\n            GO \r\n            ";

	internal static string UpdatePeopleResultTitleUrlTemplate = "\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'ResultTitleUrl') \r\n            BEGIN \r\n                UPDATE [dbo].[MSSQueryActions] \r\n                    SET [ResultTitleUrl] = " + SqlValue(PeopleNameResultTitleUrlTemplate) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleNameResultBlockId + "' \r\n\r\n                UPDATE [dbo].[MSSQueryActions] \r\n                    SET [ResultTitleUrl] = " + SqlValue(PeopleNameResultTitleUrlTemplate) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleNamePeopleSourceResultBlockId + "' \r\n            END \r\n            GO \r\n            ";

	internal static string UpdatePeopleQueryProperties = "\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryTransforms' AND COLUMN_NAME = 'Properties') \r\n            BEGIN \r\n                UPDATE [dbo].[MSSQueryTransforms] \r\n                    SET [Properties] = " + SqlValue(GenerateQueryTransformProperties(new Dictionary<string, object>
	{
		{ "RankingModelId", "5DF7BA10-55D6-4da1-B55F-896F7BCB486B" },
		{ "HitHighlightedProperties", DefaultPeopleHitHighlightedProperties },
		{ "RowLimitInterleaved", 4 }
	})) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleNameQueryTransformId + "' \r\n\r\n                UPDATE [dbo].[MSSQueryTransforms] \r\n                    SET [Properties] = " + SqlValue(GenerateQueryTransformProperties(new Dictionary<string, object>
	{
		{ "RankingModelId", "5DF7BA10-55D6-4da1-B55F-896F7BCB486B" },
		{ "HitHighlightedProperties", DefaultPeopleHitHighlightedProperties },
		{ "RowLimitInterleaved", 2 }
	})) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleNamePeopleSourceQueryTransformId + "' \r\n\r\n                UPDATE [dbo].[MSSQueryTransforms] \r\n                    SET [Properties] = " + SqlValue(GenerateQueryTransformProperties(new Dictionary<string, object>
	{
		{ "RankingModelId", "C8BDD081-7379-4c71-AAC8-61B6AA6E25A6" },
		{ "HitHighlightedProperties", DefaultPeopleHitHighlightedProperties },
		{ "RowLimitInterleaved", 2 }
	})) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleExpertisePeopleSourceQueryTransformId + "' \r\n            END \r\n            GO \r\n            ";

	internal static string UpgradeQueryTemplatesToIncludeOptionalSearchTerms = "\r\nupdate dbo.MSSQueryTransforms set QueryTemplate = '{?' + QueryTemplate + '}'\r\nwhere QueryTemplate like '%{searchTerms}%' \r\nand QueryTemplate != '{searchTerms}'\r\nand QueryTemplate not like '%{?{searchTerms}%'\r\nGO\r\n";

	internal static string UpdateResultBlockTitleUrlTemplate = "\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'ResultTitleUrl') \r\n            BEGIN \r\n                update dbo.MSSQueryActions \r\n                    set ResultTitleUrl = replace(ResultTitleUrl, 'results.aspx', '{resultsurl}') where ResultTitleUrl like 'results.aspx?%'\r\n            END \r\n            GO \r\n            ";

	internal static readonly string UpdatePeopleLocationXSL = "\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = N'MSSLocations' AND COLUMN_NAME = N'InternalName') \r\n            BEGIN\r\n                DECLARE @LocationId int \r\n                SELECT @LocationId = Id FROM dbo.MSSLocations WHERE InternalName = '" + "LocalPeopleSearchIndex".Replace("'", "''") + "'\r\n                IF @@ROWCOUNT = 0\r\n                    RETURN\r\n                IF EXISTS (SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'MSSLocationVisualisations')\r\n                BEGIN\r\n                    UPDATE dbo.MSSLocationVisualisations\r\n                    SET Xsl = '" + FederationUtility.SharePointPeopleCoreResultsXSL.Replace("'", "''") + "'\r\n                    WHERE LocationId = @LocationId AND VisualisationName='" + "full".Replace("'", "''") + "'\r\n\r\n                    UPDATE dbo.MSSLocationVisualisations\r\n                    SET Xsl = '" + FederationUtility.SharePointPeopleTopAnswerXSL.Replace("'", "''") + "'\r\n                    WHERE LocationId = @LocationId AND VisualisationName='" + "topanswer".Replace("'", "''") + "'\r\n                END\r\n            END\r\n            GO";

	internal static readonly string UpgradeQueryTransforms = "\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryTransforms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) and\r\n    Exists(select * from sys.columns where Name = N'TransformExpression' and Object_ID = Object_ID(N'MSSQueryTransforms')) \r\nalter TABLE dbo.MSSQueryTransforms drop column TransformExpression\r\nGO \r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryTransforms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) and\r\n    Exists(select * from sys.columns where Name = N'ExpressionFields' and Object_ID = Object_ID(N'MSSQueryTransforms')) \r\nalter TABLE dbo.MSSQueryTransforms drop column [ExpressionFields]\r\nGO    \r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddResultSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddResultSource\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateResultSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateResultSource\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryActions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryActions\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddQueryRule\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryRule\r\nGO\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryTransformsTableType') DROP TYPE dbo.MSSQueryTransformsTableType\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryTransformsTableType') CREATE TYPE dbo.MSSQueryTransformsTableType AS TABLE\r\n(\r\n    [Id] [uniqueidentifier] NOT NULL,\r\n    [ParentId] [uniqueidentifier] NULL,\r\n    [SourceId] [uniqueidentifier] NULL,\r\n    [QueryLanguage] [tinyint] NOT NULL DEFAULT(0),\r\n    [QueryTemplate] [nvarchar] (2048) NULL,\r\n    [Properties] [nvarchar] (max) NULL\r\n)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryPropertyExpressions') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryPropertyExpressions(\r\n    [Id] [uniqueidentifier] NOT NULL,\r\n    [ParentId] [uniqueidentifier] NOT NULL,\r\n    [PropertyName]      [nvarchar] (256)  NOT NULL,\r\n    [Expression]        [nvarchar] (2048)  NOT NULL,\r\n    [ExpressionFields]  [nvarchar] (max)   NULL,\r\n    [Order]             [tinyint] NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSQueryPropertyExpressions') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) \r\nBEGIN ALTER TABLE dbo.MSSQueryPropertyExpressions DROP CONSTRAINT PK_MSSQueryPropertyExpressions END \r\nALTER TABLE dbo.MSSQueryPropertyExpressions WITH NOCHECK ADD CONSTRAINT PK_MSSQueryPropertyExpressions PRIMARY KEY  CLUSTERED\r\n    (\r\n        [Id]\r\n    )  ON [PRIMARY] \r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryPropertyExpressions') AND name = N'IX_MSSQueryPropertyExpressions_ParentId') \r\nCREATE NONCLUSTERED INDEX IX_MSSQueryPropertyExpressions_ParentId ON dbo.MSSQueryPropertyExpressions\r\n(\r\n    [ParentId]\r\n)  ON [PRIMARY] \r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryPropertyExpressionsTableType') CREATE TYPE dbo.MSSQueryPropertyExpressionsTableType AS TABLE\r\n(\r\n    [Id] [uniqueidentifier] NOT NULL,\r\n    [ParentId] [uniqueidentifier] NOT NULL,\r\n    [PropertyName]      [nvarchar] (256)  NOT NULL,\r\n    [Expression]        [nvarchar] (2048)  NOT NULL,\r\n    [ExpressionFields]  [nvarchar] (max)   NULL,\r\n    [Order] [tinyint] NOT NULL\r\n)\r\nGO\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryActionsTableType') DROP TYPE dbo.MSSQueryActionsTableType\r\nGO\r\n\r\nCREATE TYPE dbo.MSSQueryActionsTableType AS TABLE\r\n(\r\n  [Id] [uniqueidentifier] NOT NULL,\r\n  [QueryRuleId] [uniqueidentifier] NOT NULL,\r\n  [Type] [tinyint] NOT NULL,\r\n  [Order] [tinyint] NOT NULL,\r\n  [AlwaysShow] [bit] NOT NULL,\r\n  [QueryTransformId] [uniqueidentifier] NULL,\r\n  [ResultTitle] [nvarchar] (max) NULL,\r\n  [ResultTitleUrl] [nvarchar] (2048) NULL,\r\n  [GroupTemplateId] [nvarchar] (2048) NULL,\r\n  [ItemTemplateId] [nvarchar] (2048) NULL,\r\n  [Properties] [nvarchar] (max) NULL,\r\n  [ResultTableType]  [nvarchar] (64) NULL,\r\n  [ResultTitleResourceStringName] [nvarchar] (256) NULL,\r\n  [EnableOnClickThroughOptions] [tinyint] NOT NULL,\r\n  [LicenseRequired] [tinyint] NOT NULL   \r\n)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSModifiedDefaultSources') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSModifiedDefaultSources\r\n(\r\n\t[OwnerId] [uniqueidentifier] NOT NULL,\r\n\t[LastModified] [datetime] NOT NULL\r\n) \r\nON [PRIMARY]\r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSModifiedDefaultSources') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSModifiedDefaultSources DROP CONSTRAINT PK_MSSModifiedDefaultSources END ALTER TABLE dbo.MSSModifiedDefaultSources WITH NOCHECK ADD CONSTRAINT PK_MSSModifiedDefaultSources PRIMARY KEY CLUSTERED ([OwnerId]) ON [PRIMARY] \r\nGO\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSModifiedDefaultSources') AND name = N'IX_MSSModifiedDefaultSources_LastModified') CREATE NONCLUSTERED INDEX IX_MSSModifiedDefaultSources_LastModified ON dbo.MSSModifiedDefaultSources\r\n(\r\n    [LastModified]\r\n)  ON [PRIMARY] \r\nGO\r\n";

	internal static readonly string UpdateQueryRulesAndGroupsCreationDate = "\r\n   IF NOT EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryRules' AND COLUMN_NAME = 'CreationDate')\r\n   BEGIN\r\n      ALTER TABLE dbo.MSSQueryRules ADD [CreationDate] [datetime] NOT NULL CONSTRAINT [DF_MSSQueryRules_CreationDate] default (GETUTCDATE())\r\n   END\r\n   GO\r\n   IF NOT EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryRuleGroups' AND COLUMN_NAME = 'CreationDate')\r\n   BEGIN\r\n      ALTER TABLE dbo.MSSQueryRuleGroups ADD [CreationDate] [datetime] NOT NULL CONSTRAINT [DF_MSSQueryRuleGroups_CreationDate] default (GETUTCDATE())\r\n   END\r\n   GO";

	internal static readonly string ChangeNameColumnSizeForResultSources = "\r\nUPDATE dbo.MSSSources\r\nSET [Name] = SUBSTRING(Name, 1, 64)\r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSSources_Name') AND OBJECTPROPERTY(id, N'IsConstraint') = 1)\r\nBEGIN\r\n   ALTER TABLE dbo.MSSSources DROP CONSTRAINT UK_MSSSources_Name\r\nEND \r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSSources') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\n   ALTER TABLE dbo.MSSSources ALTER COLUMN Name nvarchar(64) NOT NULL\r\nEND\r\nGO\r\nALTER TABLE dbo.MSSSources WITH NOCHECK ADD CONSTRAINT UK_MSSSources_Name UNIQUE (Name, OwnerId)\r\nGO";

	internal static readonly string ChangeDisplayNameColumnSizeForQueryRules = "\r\nUPDATE dbo.MSSQueryRules\r\nSET [DisplayName] = SUBSTRING(DisplayName, 1, 64)\r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSQueryRules_DisplayName') AND OBJECTPROPERTY(id, N'IsConstraint') = 1)\r\nBEGIN\r\n   ALTER TABLE dbo.MSSQueryRules DROP CONSTRAINT UK_MSSQueryRules_DisplayName\r\nEND \r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryRules') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\nBEGIN\r\n   ALTER TABLE dbo.MSSQueryRules ALTER COLUMN DisplayName nvarchar(64) NOT NULL\r\nEND\r\nGO\r\nALTER TABLE dbo.MSSQueryRules WITH NOCHECK ADD CONSTRAINT UK_MSSQueryRules_DisplayName UNIQUE (DisplayName, OwnerId)\r\nGO";

	internal static readonly string AddLicenseRequiredColumnToQueryActions = "\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddQueryRule\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryRule\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryActions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryActions\r\nGO\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryActionsTableType') DROP TYPE dbo.MSSQueryActionsTableType\r\nGO\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryActionsTableType') CREATE TYPE dbo.MSSQueryActionsTableType AS TABLE\r\n(\r\n  [Id] [uniqueidentifier] NOT NULL,\r\n  [QueryRuleId] [uniqueidentifier] NOT NULL,\r\n  [Type] [tinyint] NOT NULL,\r\n  [Order] [tinyint] NOT NULL,\r\n  [AlwaysShow] [bit] NOT NULL,\r\n  [QueryTransformId] [uniqueidentifier] NULL,\r\n  [ResultTitle] [nvarchar] (256) NULL,\r\n  [ResultTitleUrl] [nvarchar] (2048) NULL,\r\n  [GroupTemplateId] [nvarchar] (2048) NULL,\r\n  [ItemTemplateId] [nvarchar] (2048) NULL,\r\n  [Properties] [nvarchar] (max) NULL,\r\n  [ResultTableType]  [nvarchar] (64) NULL,\r\n  [ResultTitleResourceStringName] [nvarchar] (256) NULL,\r\n  [EnableOnClickThroughOptions] [tinyint] NOT NULL,\r\n  [LicenseRequired] [tinyint] NOT NULL\r\n\r\n)\r\nGO\r\n\r\nIF NOT EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'LicenseRequired')\r\nBEGIN\r\n  ALTER TABLE dbo.MSSQueryActions ADD [LicenseRequired] [tinyint] NOT NULL CONSTRAINT [DF_MSSQueryRules_LicenseRequired] default(1)\r\nEND\r\nGO\r\n\r\nUPDATE MSSQueryActions\r\n  SET LicenseRequired = 0\r\nWhere Id IN (\r\n  N'EFDE70E1-EC22-42D3-B657-20480DF36EBF',\r\n  N'06F50DA4-B0F0-448D-8CBD-35CD5625B907',\r\n  N'06F50DA4-B0F0-448D-8CBD-35CD5625B907',\r\n  N'F0FB24B1-E305-4A7C-9A8C-37841DC12CB1',\r\n  N'12076E59-B9ED-4B35-93C5-385BE5375086',\r\n  N'8C0B4D9F-13E2-4006-B348-3BF2D856BDC3',\r\n  N'2BCC03EE-9E45-471D-86FB-3FB24C9D697D',\r\n  N'135719AC-D0B6-4959-86FB-4126919A7CFE',\r\n  N'5BA70DFF-18E6-43BF-9DEE-42056F07F154',\r\n  N'4F92494D-1E5B-491C-A159-45AFA4128C34',\r\n  N'BC949C61-8426-4F4B-BC92-5A75CC8055BE',\r\n  N'8DBF2474-7CFC-49E5-8FCE-7BB12C32A354',\r\n  N'19A375C6-9680-4017-9A19-7E8DB65BFC13',\r\n  N'F12102ED-9C4F-4C72-8BB9-80CF6084C7DA',\r\n  N'47531FBC-1BAE-4FD8-8F33-92010AA04843',\r\n  N'8FF260FE-30BB-4A89-A3D5-937995AF29C5',\r\n  N'CC34F4A8-ADBE-4033-94EC-B477174EB201',\r\n  N'CC90AE28-391A-42D2-B678-D94785C2EEA3',\r\n  N'26BC9ABC-B979-4205-B365-E6C6DFDB998F',\r\n  N'D8C4D96A-CA53-4F1E-9608-F11B5685D73C',\r\n  N'C62D7E12-4283-45B4-BBC6-F766D97B2AF9',\r\n  N'DB723493-668D-45F1-84ED-FDDB3B1E52CE'\r\n)\r\n";

	internal static readonly string RenameContextTermsToActionTerms = "\r\n            update MSSQueryActions\r\n            set ResultTitleUrl = REPLACE(REPLACE(ResultTitleUrl, N'{contextTerms}', N'{actionTerms}'), N'{contextTerms?}', N'{actionTerms?}'),\r\n            ResultTitle = REPLACE(REPLACE(ResultTitle, N'{contextTerms}', N'{actionTerms}'), N'{contextTerms?}', N'{actionTerms?}')\r\n\r\n            update MSSQueryTransforms\r\n            set QueryTemplate = REPLACE(REPLACE(QueryTemplate, N'{contextTerms}', N'{actionTerms}'), N'{contextTerms?}', N'{actionTerms?}')\r\n            GO\r\n            ";

	internal static string UpdatePeopleResultTypeAndNameActionBlock = "\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSResultItemTypes' AND COLUMN_NAME = 'DisplayProperties')\r\n            BEGIN\r\n                UPDATE [dbo].[MSSResultItemTypes]\r\n                    SET [DisplayProperties] = " + SqlValue("AboutMe,AccountName,Department,HitHighlightedProperties,Interests,JobTitle,LastModifiedTime,Memberships,PastProjects,Path,PictureURL,PreferredName,Responsibilities,Schools,SipAddress,Skills,WorkEmail,YomiDisplayName") + " \r\n                WHERE [DisplayTemplateUrl] = " + SqlValue("~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Person.js") + " AND BuiltIn=1\r\n            END\r\n            GO\r\n\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'AlwaysShow')\r\n            BEGIN\r\n                UPDATE dbo.MSSQueryActions \r\n                    SET AlwaysShow = " + SqlValue(true) + "\r\n                WHERE QueryRuleId = N'" + QueryRuleDatabaseManager.PeopleNameQueryRuleId + "'\r\n            END\r\n            GO\r\n            ";

	internal static readonly string UpgradeQueryParameters = "\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryParameters') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSQueryParameters (\r\n    [OwnerId] [uniqueidentifier] NOT NULL,\r\n    [ParentId] [uniqueidentifier] NOT NULL,\r\n    [ParameterName] [nvarchar] (256)  NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryParameters') AND name = N'IX_MSSQueryParameters_OwnerId') CREATE CLUSTERED INDEX IX_MSSQueryParameters_OwnerId ON dbo.MSSQueryParameters ([OwnerId], [ParameterName])  ON [PRIMARY] \r\nGO\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSQueryParameters') AND name = N'IX_MSSQueryParameters_ParentId') CREATE NONCLUSTERED INDEX IX_MSSQueryParameters_ParentId ON dbo.MSSQueryParameters ([ParentId])  ON [PRIMARY] \r\nGO\r\nIF NOT EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSModifiedQueryParameters') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) CREATE TABLE dbo.MSSModifiedQueryParameters (\r\n    [OwnerId] [uniqueidentifier] NOT NULL,\r\n    [LastModified] [datetime] NOT NULL\r\n) ON [PRIMARY]\r\nGO\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'PK_MSSModifiedQueryParameters') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) BEGIN ALTER TABLE dbo.MSSModifiedQueryParameters DROP CONSTRAINT PK_MSSModifiedQueryParameters END ALTER TABLE dbo.MSSModifiedQueryParameters WITH NOCHECK ADD CONSTRAINT PK_MSSModifiedQueryParameters PRIMARY KEY CLUSTERED ([OwnerId]) ON [PRIMARY] \r\nGO\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSModifiedQueryParameters') AND name = N'IX_MSSModifiedQueryParameters_LastModified') CREATE NONCLUSTERED INDEX IX_MSSModifiedQueryParameters_LastModified ON dbo.MSSModifiedQueryParameters\r\n(\r\n    [LastModified]\r\n)  ON [PRIMARY] \r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddResultSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddResultSource\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateResultSource' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateResultSource\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_AddQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_AddQueryRule\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryRule' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryRule\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_UpdateQueryActions' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_UpdateQueryActions\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE name = 'proc_MSS_GetUpdatedQueryParameterSpecifications' AND type = 'P') DROP PROCEDURE dbo.proc_MSS_GetUpdatedQueryParameterSpecifications\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].'+N'function_MSS_GetOwnerHierarchyForIds') AND type in (N'FN', N'IF', N'TF', N'FS', N'FT')) DROP FUNCTION dbo.function_MSS_GetOwnerHierarchyForIds\r\nGO\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryParametersTableType') DROP TYPE dbo.MSSQueryParametersTableType\r\nGO\r\n\r\nCREATE TYPE dbo.MSSQueryParametersTableType AS TABLE\r\n(\r\n    [ParentId] [uniqueidentifier] NOT NULL,\r\n    [ParameterName] [nvarchar] (256)  NOT NULL\r\n)\r\nGO\r\n\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSQueryPropertyExpressionsTableType') DROP TYPE dbo.MSSQueryPropertyExpressionsTableType\r\nGO\r\n\r\nCREATE TYPE dbo.MSSQueryPropertyExpressionsTableType AS TABLE\r\n(\r\n    [Id] [uniqueidentifier] NOT NULL,\r\n    [ParentId] [uniqueidentifier] NOT NULL,\r\n    [PropertyName]      [nvarchar] (256)  NOT NULL,\r\n    [Expression]        [nvarchar] (2048)  NOT NULL,\r\n    [ExpressionFields]  [nvarchar] (max)   NULL,\r\n    [Order] [tinyint] NOT NULL\r\n)\r\nGO\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSOwnerIdsTableType') DROP TYPE dbo.MSSOwnerIdsTableType\r\nGO\r\n\r\nCREATE TYPE dbo.MSSOwnerIdsTableType AS TABLE\r\n(\r\n  [OwnerId] [uniqueidentifier] NOT NULL\r\n)\r\nGO\r\n\r\n        ";

	internal static readonly string UpgradeBestBetIndex = "\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'UK_MSSBestBetResults_Url') AND OBJECTPROPERTY(id, N'IsConstraint') = 1) \r\n\tALTER TABLE dbo.MSSBestBetResults DROP CONSTRAINT UK_MSSBestBetResults_Url\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSBestBetResults') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) and\r\n    Exists(select * from sys.columns where Name = N'Url' and Object_ID = Object_ID(N'MSSBestBetResults')) \r\nALTER TABLE dbo.MSSBestBetResults alter column Url [nvarchar] (442) NULL\r\nGO  \r\n\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSBestBetResults') AND name = N'UK_MSSBestBetResults_Url') \r\nCREATE UNIQUE NONCLUSTERED INDEX UK_MSSBestBetResults_Url ON dbo.MSSBestBetResults\r\n( \r\n    Url, \r\n    OwnerId \r\n) \r\nWHERE Url IS NOT NULL \r\nON [PRIMARY] \r\nGO\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.table_types WHERE name='MSSBestBetsTableType') DROP TYPE dbo.MSSBestBetsTableType\r\nGO\r\n";

	internal static string UpdatePeopleExpertiseResultTitleUrlTemplate = "\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'ResultTitleUrl') \r\n            BEGIN \r\n                UPDATE [dbo].[MSSQueryActions] \r\n                    SET [ResultTitleUrl] = " + SqlValue(PeopleExpertiseResultTitleUrlTemplate) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleExpertisePeopleSourceResultBlockId + "' \r\n            END \r\n            GO \r\n            ";

	internal static string UpdatePeopleAndDocumentsByQueryTemplate = "\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryTransforms' AND COLUMN_NAME = 'QueryTemplate') \r\n            BEGIN \r\n                UPDATE [dbo].[MSSQueryTransforms] \r\n                    SET [QueryTemplate] = " + SqlValue(PeopleNameQueryTemplate) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleNameQueryTransformId + "' \r\n\r\n                UPDATE [dbo].[MSSQueryTransforms] \r\n                    SET [QueryTemplate] = " + SqlValue(DocumentsByQueryTemplate) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.DocumentsByPeopleQueryTransformId + "' \r\n\r\n            END \r\n            GO \r\n            ";

	internal static string UpdatePeopleAndDocumentsByResultTitleUrlTemplate = "\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'ResultTitleUrl') \r\n            BEGIN \r\n                UPDATE [dbo].[MSSQueryActions] \r\n                    SET [ResultTitleUrl] = " + SqlValue(PeopleNameResultTitleUrlTemplate) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleNameResultBlockId + "' \r\n\r\n                UPDATE [dbo].[MSSQueryActions] \r\n                    SET [ResultTitleUrl] = " + SqlValue(DocumentsByResultTitleUrlTemplate) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.DocumentsByPeopleResultBlockId + "' \r\n            END \r\n            GO \r\n            ";

	internal static string Extend_MSSOwners_Add_DisableInheritance = "\r\nALTER TABLE dbo.MSSOwners \r\n   ADD \r\n    [DisableInheritance] [bit]   NOT NULL CONSTRAINT [DF_MSSOwners_DisableInheritance] DEFAULT(0),\r\n    [LastModified] [datetime]    NOT NULL CONSTRAINT [DF_MSSOwners_LastModified]       DEFAULT GetUTCDate()\r\nGO\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSOwners') AND name = N'IX_MSSOwners_DisableInheritance') \r\nCREATE NONCLUSTERED INDEX IX_MSSOwners_DisableInheritance ON dbo.MSSOwners \r\n(\r\n    [DisableInheritance]\r\n)  ON [PRIMARY] \r\nGO\r\nIF NOT EXISTS (SELECT * FROM sysindexes WHERE id = object_id(N'dbo.' + N'MSSOwners') AND name = N'IX_MSSOwners_LastModified') \r\nCREATE NONCLUSTERED INDEX IX_MSSOwners_LastModified ON dbo.MSSOwners \r\n(\r\n    [LastModified]\r\n)  ON [PRIMARY] \r\nGO\r\n";

	internal static string UpdatePeopleAndAuthoredDocumentsQueryTemplate = "\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'ResultTitleUrl') \r\n            BEGIN \r\n                UPDATE [dbo].[MSSQueryActions] \r\n                    SET [ResultTitleUrl] = " + SqlValue(PeopleNameResultTitleUrlTemplate) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleNameResultBlockId + "' \r\n            END \r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryTransforms' AND COLUMN_NAME = 'QueryTemplate') \r\n            BEGIN \r\n                UPDATE [dbo].[MSSQueryTransforms] \r\n                    SET [QueryTemplate] = " + SqlValue(DocumentsByQueryTemplate) + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.DocumentsByPeopleQueryTransformId + "' \r\n            END \r\n            GO \r\n            ";

	internal static string UpdateSharePointAndPeopleSourceTransformQueryTemplate = "\r\n            IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryTransforms' AND COLUMN_NAME = 'QueryTemplate') \r\n            BEGIN \r\n                UPDATE [dbo].[MSSQueryTransforms] \r\n                    SET [QueryTemplate] = " + SqlValue("{?{searchTerms} -ContentClass=urn:content-class:SPSPeople}") + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.SharePointSourceQueryTransformId + "' \r\n\r\n                UPDATE [dbo].[MSSQueryTransforms] \r\n                    SET [QueryTemplate] = " + SqlValue("{?{searchTerms} ContentClass=urn:content-class:SPSPeople}") + " \r\n                WHERE [Id] = N'" + QueryRuleDatabaseManager.PeopleSourceQueryTransformId + "' \r\n\r\n            END \r\n            GO \r\n            ";

	internal static string ImproveBestbetsRetrievalScalability = "\r\nALTER PROCEDURE [dbo].[proc_MSS_GetBestBetsForQueryRules] (\r\n    @FarmId uniqueidentifier,\r\n    @TenantId uniqueidentifier,\r\n    @SiteCollectionId uniqueidentifier,\r\n    @SiteId uniqueidentifier,\r\n    @SourceId uniqueidentifier,\r\n    @IncludeInherited bit,\r\n    @ExcludeBestBetOnlyRules bit,\r\n    @QueryRuleIds dbo.MSSQueryRuleIdsTableType READONLY,\r\n    @QuerySegments dbo.MSSQuerySegmentsTableType READONLY)\r\nAS\r\n    set nocount on\r\n    declare @LastError int\r\n    declare @Owners table (Id uniqueidentifier not null, OwnerLevel tinyint);\r\n    declare @BestBetQueryRuleIds dbo.MSSQueryRuleIdsTableType\r\n    declare @BestBets table (Title nvarchar(100), Url nvarchar(2048), Description nvarchar(500), IsVisualBestBet bit, QueryRuleId uniqueidentifier, BestBestOrder tinyint identity);\r\n    declare @IncludeLevels tinyint\r\n    set @IncludeLevels =\r\n        case\r\n            when @IncludeInherited = 0 then 0\r\n            else 2 | 4 | 8 | 16\r\n        end\r\n    insert into @Owners\r\n    select Id, OwnerLevel from function_MSS_GetOwnerHierarchy(@FarmId, @TenantId, @SiteCollectionId, @SiteId, @IncludeLevels)\r\n    ;with ActiveQueryRule(Id, OwnerLevel)\r\n    as\r\n    (\r\n        select r.Id, o1.OwnerLevel\r\n        from MSSQueryRules as r\r\n        join @Owners as o1 on o1.Id = r.OwnerId\r\n        where not exists\r\n        (\r\n            select 1 from MSSQueryRuleConsumerOptOut as c\r\n            where c.QueryRuleId = r.Id And\r\n            c.ConsumerId in (select Id as ConsumerId from @Owners)\r\n        )\r\n    ),\r\n    ActiveBestBetRules(QueryRuleId)\r\n    as\r\n    (\r\n        select r.Id as QueryRuleId\r\n        from MSSQueryRules as r\r\n        join ActiveQueryRule ar on ar.Id = r.Id\r\n        where r.IsBestBetOnly = 1 and\r\n        isnull(r.EndDate, GetUTCDate() + 1) > GetUTCDate() and\r\n        isnull(r.StartDate, GetUTCDate() -1 ) < GetUTCDate()\r\n    ),\r\n    ActiveBestBetRulesExistMatching(QueryRuleId)\r\n    as\r\n    (\r\n        select a.QueryRuleId as QueryRuleId\r\n        from ActiveBestBetRules a INNER JOIN\r\n        (select distinct c.QueryRuleId from MSSQueryConditions c\r\n            inner join MSSKeywords k\r\n            on c.Id = k.QueryConditionId\r\n            inner join @QuerySegments q\r\n            on q.Segment = k.Term\r\n            where (q.MatchingOption = q.MatchingOption & c.MatchingOptions)) AS s\r\n        ON a.QueryRuleId = s.QueryRuleId\r\n    ),\r\n    ActiveBestBetRulesNotExistMatching(QueryRuleId)\r\n    as\r\n    (\r\n        select a.QueryRuleId as QueryRuleId\r\n        from ActiveBestBetRules a\r\n        left outer join\r\n        MSSQueryConditions c on c.QueryRuleId = a.QueryRuleId\r\n        where c.QueryRuleId is null\r\n    ),\r\n    ActiveBestBetRulesWithWrongSourceAndType2(QueryRuleId)\r\n    as\r\n    (\r\n        select a.QueryRuleId from\r\n        (select a.QueryRuleId as QueryRuleId\r\n            from ActiveBestBetRules a, MSSContextConditions cc1\r\n            where @SourceId is not null AND\r\n            cc1.Type = 2 AND\r\n            cc1.QueryRuleId = a.QueryRuleId) AS a\r\n            left outer join\r\n            (select cc2.QueryRuleId AS CQueryRuleId from\r\n            MSSContextConditions cc2\r\n            where @SourceId is not null AND\r\n                cc2.ExtId1 = @SourceId) AS cc\r\n            ON cc.CQueryRuleId = a.QueryRuleId\r\n            where CQueryRuleId is null\r\n    ),\r\n    BestBetRules(QueryRuleId, IsBestBetOnly)\r\n    as\r\n    (\r\n        (select BB.QueryRuleId AS QueryRuleId, 1 as IsBestBetOnly\r\n        from\r\n            ((((select QueryRuleId from ActiveBestBetRulesExistMatching)\r\n            union\r\n            (select QueryRuleId from ActiveBestBetRulesNotExistMatching))\r\n            except\r\n            (select QueryRuleId from ActiveBestBetRulesWithWrongSourceAndType2))\r\n            except\r\n            (select QueryRuleId from @QueryRuleIds)) AS BB)\r\n            union all\r\n            (select distinct CC.QueryRuleId AS QueryRuleId, 0 as IsBestBetOnly\r\n            from @QueryRuleIds AS CC)\r\n    )\r\n    insert into @BestBets (Title, Url, Description, IsVisualBestBet, QueryRuleId)\r\n    select Title, Url+IsNull(Url2,'') as Url, Description, IsVisualBestBet, rules.QueryRuleId\r\n    from MSSBestBetResults bestbets\r\n    inner join MSSQueryRuleBestBetMapping mapping\r\n    on bestbets.Id = mapping.BestBetId\r\n    inner join BestBetRules rules\r\n    on mapping.QueryRuleId = rules.QueryRuleId\r\n    left join MSSQueryRuleGroupMembership groups on\r\n    mapping.QueryRuleId = groups.QueryRuleId\r\n    where (@ExcludeBestBetOnlyRules = 1 and rules.IsBestBetOnly = 0) or @ExcludeBestBetOnlyRules = 0\r\n    order by groups.GroupId, groups.[Order], mapping.[Order]\r\n    select Title, Url, Description, IsVisualBestBet\r\n    from @BestBets bestbets\r\n    group by Title, Url, Description, IsVisualBestBet\r\n    order by min(BestBestOrder)\r\n    select distinct QueryRuleId\r\n    from @BestBets\r\n    return 0\r\nGO";

	internal static QueryTransformProperties VideoSourceProperties
	{
		get
		{
			QueryTransformProperties queryTransformProperties = new QueryTransformProperties();
			StringCollection stringCollection = new StringCollection();
			stringCollection.AddRange(Configuration.VideoProperties);
			queryTransformProperties["SelectProperties"] = stringCollection;
			queryTransformProperties["RowLimit"] = 24;
			queryTransformProperties["RowsPerPage"] = 24;
			return queryTransformProperties;
		}
	}

	internal static QueryTransformProperties ConversationsSourceProperties
	{
		get
		{
			QueryTransformProperties queryTransformProperties = new QueryTransformProperties();
			StringCollection stringCollection = new StringCollection();
			stringCollection.AddRange(Configuration.ConversationsProperties);
			queryTransformProperties["SelectProperties"] = stringCollection;
			queryTransformProperties["RowLimit"] = 50;
			queryTransformProperties["RowsPerPage"] = 50;
			return queryTransformProperties;
		}
	}

	internal static string UpdatePeopleQueryRules()
	{
		StringBuilder stringBuilder = new StringBuilder();
		DeletionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.JobTitlePeopleQueryTransformId);
		DeletionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.JobTitlePeopleResultBlockId);
		DeletionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.JobTitlePeopleContextConditionId);
		DeletionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.JobTitlePeopleQueryConditionId);
		DeletionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.JobTitlePeopleQueryRuleId);
		DeletionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.JobTitleOrganicQueryTransformId);
		DeletionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.JobTitleOrganicResultBlockId);
		DeletionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.JobTitleOrganicContextConditionId);
		DeletionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.JobTitleOrganicQueryConditionId);
		DeletionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.JobTitleOrganicQueryRuleId);
		DeletionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.DepartmentPeopleQueryTransformId);
		DeletionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.DepartmentPeopleResultBlockId);
		DeletionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.DepartmentPeopleContextConditionId);
		DeletionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.DepartmentPeopleQueryConditionId);
		DeletionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.DepartmentPeopleQueryRuleId);
		DeletionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.DepartmentOrganicQueryTransformId);
		DeletionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.DepartmentOrganicResultBlockId);
		DeletionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.DepartmentOrganicContextConditionId);
		DeletionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.DepartmentOrganicQueryConditionId);
		DeletionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.DepartmentOrganicQueryRuleId);
		UpdateStatementForRegularExpressionCondition(stringBuilder, QueryRuleDatabaseManager.PhoneNumberPeopleQueryConditionId, QueryRuleDatabaseManager.PhoneNumberRegex);
		UpdateStatementForRegularExpressionCondition(stringBuilder, QueryRuleDatabaseManager.PhoneNumberOrganicQueryConditionId, QueryRuleDatabaseManager.PhoneNumberRegex);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string GetFederationOobDataProvisioningScript(int version)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderName, LocStringId.Search_Federation_Provider_LocalSharePoint, isRemote: false);
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalPeopleProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalPeopleProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalPeopleProviderName, LocStringId.Search_Federation_Provider_LocalPeople, isRemote: false);
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.OpenSearchProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.OpenSearchProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.OpenSearchProviderName, LocStringId.Search_Federation_Provider_OpenSearch, isRemote: false);
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.ExchangeSearchProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.ExchangeSearchProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.ExchangeSearchProviderName, LocStringId.Search_Federation_Provider_ExchangeSearch, isRemote: false);
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.BestBetProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.BestBetProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.BestBetProviderName, LocStringId.Search_Federation_Provider_BestBet, isRemote: false);
		ProvisionStatementForSource(stringBuilder, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", active: true, LocStringId.Search_Federation_Source_LocalSharePoint_Description, Source.LocalSharePointSourceName, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderId, "487477CC-E580-40B1-A057-0FE89DF972B8", Source.DefaultConnectionTimeout, Source.DefaultMaximumResponseLength);
		ProvisionStatementForSource(stringBuilder, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", active: true, LocStringId.Search_Federation_Source_LocalPeople_Description, Source.LocalPeopleSourceName, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalPeopleProviderId, "487477CC-E580-40B1-A057-0FE89DF972B8", Source.DefaultConnectionTimeout, Source.DefaultMaximumResponseLength);
		ProvisionStatementForSource(stringBuilder, "88279E87-6B55-4CD7-99A3-2CC5CC2E4924", active: true, LocStringId.Search_Federation_Source_BestBet_Description, Source.BestBetSourceName, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.BestBetProviderId, "487477CC-E580-40B1-A057-0FE89DF972B8", Source.DefaultConnectionTimeout, Source.DefaultMaximumResponseLength);
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.PersonalFavoritesProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.PersonalFavoritesProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.PersonalFavoritesProviderName, LocStringId.Search_Federation_Provider_PersonalFavorites, isRemote: false);
		ProvisionStatementForSource(stringBuilder, "CD0B4EA8-749C-4bcb-9C27-3CD8355BB774", active: true, LocStringId.Search_Federation_Source_PersonalFavorites_Description, Source.PersonalFavoritesSourceName, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.PersonalFavoritesProviderId, "487477CC-E580-40B1-A057-0FE89DF972B8", Source.DefaultConnectionTimeout, Source.DefaultMaximumResponseLength);
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemoteSharePointProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemoteSharePointProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemoteSharePointProviderName, LocStringId.Search_Federation_Provider_RemoteSharePoint, isRemote: true);
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemotePeopleProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemotePeopleProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemotePeopleProviderName, LocStringId.Search_Federation_Provider_RemotePeople, isRemote: true);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string GetFederationOobDataProvisioningScriptForUpgrade(int version)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (version == 0)
		{
			ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderName, LocStringId.Search_Federation_Provider_LocalSharePoint, isRemote: false);
			ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalPeopleProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalPeopleProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalPeopleProviderName, LocStringId.Search_Federation_Provider_LocalPeople, isRemote: false);
			ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.OpenSearchProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.OpenSearchProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.OpenSearchProviderName, LocStringId.Search_Federation_Provider_OpenSearch, isRemote: false);
		}
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemoteSharePointProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemoteSharePointProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemoteSharePointProviderName, LocStringId.Search_Federation_Provider_RemoteSharePoint, isRemote: true);
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemotePeopleProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemotePeopleProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.RemotePeopleProviderName, LocStringId.Search_Federation_Provider_RemotePeople, isRemote: true);
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.ExchangeSearchProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.ExchangeSearchProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.ExchangeSearchProviderName, LocStringId.Search_Federation_Provider_ExchangeSearch, isRemote: false);
		ProvisionStatementForSource(stringBuilder, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", active: true, LocStringId.Search_Federation_Source_LocalSharePoint_Description, Source.LocalSharePointSourceName, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderId, "487477CC-E580-40B1-A057-0FE89DF972B8", Source.DefaultConnectionTimeout, Source.DefaultMaximumResponseLength);
		ProvisionStatementForSource(stringBuilder, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", active: true, LocStringId.Search_Federation_Source_LocalPeople_Description, Source.LocalPeopleSourceName, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalPeopleProviderId, "487477CC-E580-40B1-A057-0FE89DF972B8", Source.DefaultConnectionTimeout, Source.DefaultMaximumResponseLength);
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.BestBetProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.BestBetProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.BestBetProviderName, LocStringId.Search_Federation_Provider_BestBet, isRemote: false);
		ProvisionStatementForSource(stringBuilder, "88279E87-6B55-4CD7-99A3-2CC5CC2E4924", active: true, LocStringId.Search_Federation_Source_BestBet_Description, Source.BestBetSourceName, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.BestBetProviderId, "487477CC-E580-40B1-A057-0FE89DF972B8", Source.DefaultConnectionTimeout, Source.DefaultMaximumResponseLength);
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.PersonalFavoritesProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.PersonalFavoritesProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.PersonalFavoritesProviderName, LocStringId.Search_Federation_Provider_PersonalFavorites, isRemote: false);
		ProvisionStatementForSource(stringBuilder, "CD0B4EA8-749C-4bcb-9C27-3CD8355BB774", active: true, LocStringId.Search_Federation_Source_PersonalFavorites_Description, Source.PersonalFavoritesSourceName, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.PersonalFavoritesProviderId, "487477CC-E580-40B1-A057-0FE89DF972B8", Source.DefaultConnectionTimeout, Source.DefaultMaximumResponseLength);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string GetFederatioTablesProvisioningScript(int version)
	{
		throw new NotImplementedException("v" + version.ToString(CultureInfo.InvariantCulture));
	}

	internal static void ProvisionStatementForProvider(StringBuilder script, string id, string flowName, string name, LocStringId displayName, bool isRemote)
	{
		script.AppendLine("if not exists (select 1 from dbo.MSSProviders where Id = ");
		script.Append(SqlValue(id));
		script.Append(")");
		script.AppendLine("insert into dbo.MSSProviders ([Id], [FlowName], [Name], [DisplayName], [IsRemote] )");
		script.Append("values (");
		script.Append(string.Join(" ,", SqlValue(id), SqlValue(flowName), SqlValue(name), SqlValue(displayName), SqlValue(isRemote)));
		script.AppendLine(")");
	}

	private static void ProvisionStatementForSource(StringBuilder script, string id, bool active, LocStringId description, string name, string providerId, string ownerId, int connectionTimeout, int maximumResponseLength)
	{
		string text = ((byte)0).ToString(CultureInfo.InvariantCulture);
		script.AppendLine("DELETE dbo.MSSSources where Id = ");
		script.AppendLine(SqlValue(id));
		script.AppendLine("insert into dbo.MSSSources ([Id], [Active], [AuthInfoType], [AuthInfoData], [BuiltIn], [ConnectionTimeout], [ConnectionUrlTemplate], [CreatedDate], [Description], [IndexOffset],[LastModifiedDate], [MaximumResponseLength], [Name], [ProviderId], [OwnerId])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(id), SqlValue(active), text, SqlValue(null), SqlValue(true), SqlValue(connectionTimeout), SqlValue(null), "GETUTCDATE()", SqlValue(description), SqlValue(Source.DefaultIndexOffset), "GETUTCDATE()", SqlValue(maximumResponseLength), SqlValue(name), SqlValue(providerId), SqlValue(ownerId)));
		script.AppendLine(")");
	}

	private static string SqlValue(object o)
	{
		if (o == null)
		{
			return "NULL";
		}
		if (o is string)
		{
			return "N'" + SearchAdminUtils.GetSanitizedStringForSql((string)o) + "'";
		}
		if (o is bool)
		{
			if (!(bool)o)
			{
				return "0";
			}
			return "1";
		}
		if (o is LocStringId)
		{
			return "N'" + SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString((LocStringId)o)) + "'";
		}
		if (o is int num)
		{
			return num.ToString(CultureInfo.InvariantCulture);
		}
		if (o is double num2)
		{
			return num2.ToString(CultureInfo.InvariantCulture);
		}
		_ = o is DateTime;
		throw new InvalidOperationException();
	}

	private static string SqlValue(object o, bool shouldGetResourceValue)
	{
		if (o is LocStringId && !shouldGetResourceValue)
		{
			return "N'" + SearchAdminUtils.GetSanitizedStringForSql(o.ToString()) + "'";
		}
		return SqlValue(o);
	}

	internal static string GetSharePointSourceQueryTransformProvisioningScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.SharePointSourceQueryTransformId, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", QueryTransformParentType.Source, null, 0, "{?{searchTerms} -ContentClass=urn:content-class:SPSPeople}", null, null);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string GetPeopleSourceQueryTransformProvisioningScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.PeopleSourceQueryTransformId, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", QueryTransformParentType.Source, null, 0, "{?{searchTerms} ContentClass=urn:content-class:SPSPeople}", null, null);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	private static string GenerateQueryTransformProperties(Dictionary<string, object> propertyCollection)
	{
		if (propertyCollection == null || propertyCollection.Count == 0)
		{
			return null;
		}
		QueryTransformProperties queryTransformProperties = new QueryTransformProperties();
		foreach (string key in propertyCollection.Keys)
		{
			object obj = propertyCollection[key];
			if (obj != null)
			{
				queryTransformProperties[key] = obj;
			}
		}
		return QueryTransform.SeralizeQueryProperties(queryTransformProperties);
	}

	internal static string GenerateScriptForOOBQueryRulesConfiguration()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.PeopleNameQueryRuleId, LocStringId.QueryRule_PeopleName, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.PeopleNameQueryConditionId, QueryRuleDatabaseManager.PeopleNameQueryRuleId, 1, 0, 1, 1, createdWithSimpleUI: true, null, null, null, null, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.PeopleNameContextConditionId, QueryRuleDatabaseManager.PeopleNameQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.PeopleNameResultBlockId, QueryRuleDatabaseManager.PeopleNameQueryRuleId, 0, 0, QueryRuleDatabaseManager.PeopleNameQueryTransformId, LocStringId.PeopleNameResultTitle, PeopleNameResultTitleUrlTemplate, null, PeopleIntentTemplate, KnownTableTypes.RelevantResults, alwaysShow: true);
		QueryTransformProperties queryTransformProperties = new QueryTransformProperties();
		queryTransformProperties["RankingModelId"] = "5DF7BA10-55D6-4da1-B55F-896F7BCB486B";
		queryTransformProperties["HitHighlightedProperties"] = DefaultPeopleHitHighlightedProperties;
		queryTransformProperties["RowLimitInterleaved"] = 4;
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.PeopleNameQueryTransformId, QueryRuleDatabaseManager.PeopleNameResultBlockId, QueryTransformParentType.Action, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", 0, PeopleNameQueryTemplate, null, queryTransformProperties);
		QueryTransformProperties queryTransformProperties2 = new QueryTransformProperties();
		queryTransformProperties2["RankingModelId"] = "D4AC6500-D1D0-48AA-86D4-8FE9A57A74AF";
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.FillInQueryTransformId, null, QueryTransformParentType.UserDefined, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", 0, "{searchTerms}", "QueryTransformFunctions.SubstituteRecommendedforFields(QueryText)", queryTransformProperties2);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.DocumentsByPeopleResultBlockId, QueryRuleDatabaseManager.PeopleNameQueryRuleId, 0, 0, QueryRuleDatabaseManager.DocumentsByPeopleQueryTransformId, LocStringId.DocumentByPeopleResultTitle, DocumentsByResultTitleUrlTemplate, GroupTemplate, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.DocumentsByPeopleQueryTransformId, QueryRuleDatabaseManager.DocumentsByPeopleResultBlockId, QueryTransformParentType.Action, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", 0, DocumentsByQueryTemplate, null, null);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.SiteQueryRuleId, LocStringId.QueryRule_Site, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.SiteQueryConditionKeywordId, QueryRuleDatabaseManager.SiteQueryRuleId, 0, 0, 3, 4, createdWithSimpleUI: false, 127, "SiteQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.SiteQueryConditionBeginKeywordId, QueryRuleDatabaseManager.SiteQueryRuleId, 0, 1, 3, 2, createdWithSimpleUI: false, 127, "SiteQueryConditionBeginKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.SiteQueryConditionPropertyId, QueryRuleDatabaseManager.SiteQueryRuleId, 3, 2, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "A61ABC7C-1CF5-49FB-8865-1F14DC0D8612", 1.0, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.SiteContextConditionId, QueryRuleDatabaseManager.SiteQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.SiteResultBlockId, QueryRuleDatabaseManager.SiteQueryRuleId, 0, 0, QueryRuleDatabaseManager.SiteQueryTransformId, LocStringId.SitesResultTitle, GetEncodedRefiner("{subjectTerms}", "contentclass", new string[2] { "equals(\"STS_Site\")", "equals(\"STS_Web\")" }), GroupTemplate, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.SiteQueryTransformId, QueryRuleDatabaseManager.SiteResultBlockId, QueryTransformParentType.Action, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", 0, "{subjectTerms} (ContentClass=STS_Site OR ContentClass=STS_Web)", null, null);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.ImagesQueryRuleId, LocStringId.RefinementPanel_OOBConfig_DocumentType_Images, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ImagesQueryConditionKeywordId, QueryRuleDatabaseManager.ImagesQueryRuleId, 0, 0, 3, 4, createdWithSimpleUI: false, 127, "ImagesQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ImagesQueryConditionBeginKeywordId, QueryRuleDatabaseManager.ImagesQueryRuleId, 0, 1, 3, 2, createdWithSimpleUI: false, 127, "ImagesQueryConditionBeginKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ImagesQueryConditionPropertyId, QueryRuleDatabaseManager.ImagesQueryRuleId, 3, 2, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "AD8CD13E-DA4A-4EEC-B1E2-D449ECDD46CA", 1.0, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.ImagesContextConditionId, QueryRuleDatabaseManager.ImagesQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.ImagesResultBlockId, QueryRuleDatabaseManager.ImagesQueryRuleId, 0, 0, QueryRuleDatabaseManager.ImagesQueryTransformId, LocStringId.ImagesResultTitle, GetEncodedRefiner("{subjectTerms}", "FileType", new string[11]
		{
			"equals(\"bmp\")", "equals(\"jpeg\")", "equals(\"png\")", "equals(\"tiff\")", "equals(\"gif\")", "equals(\"rle\")", "equals(\"wmf\")", "equals(\"dib\")", "equals(\"ico\")", "equals(\"wpd\")",
			"equals(\"odg\")"
		}), GroupTemplate, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.ImagesQueryTransformId, QueryRuleDatabaseManager.ImagesResultBlockId, QueryTransformParentType.Action, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", 0, "{subjectTerms} InternalFileType=" + 8, null, null);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.WordQueryRuleId, LocStringId.QueryRule_Word, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.WordQueryConditionKeywordId, QueryRuleDatabaseManager.WordQueryRuleId, 0, 0, 3, 4, createdWithSimpleUI: false, 127, "WordQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.WordQueryConditionBeginKeywordId, QueryRuleDatabaseManager.WordQueryRuleId, 0, 1, 3, 2, createdWithSimpleUI: false, 127, "WordQueryConditionBeginKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.WordQueryConditionPropertyId, QueryRuleDatabaseManager.WordQueryRuleId, 3, 2, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "ABB82DEA-ADF3-4F5E-A284-4C899B1E8F2C", 1.0, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.WordContextConditionId, QueryRuleDatabaseManager.WordQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.WordResultBlockId, QueryRuleDatabaseManager.WordQueryRuleId, 0, 0, QueryRuleDatabaseManager.WordQueryTransformId, LocStringId.WordResultTitle, GetEncodedRefiner("{subjectTerms}", "FileType", new string[6] { "equals(\"docx\")", "equals(\"doc\")", "equals(\"docm\")", "equals(\"dot\")", "equals(\"nws\")", "equals(\"dotx\")" }), GroupTemplate, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.WordQueryTransformId, QueryRuleDatabaseManager.WordResultBlockId, QueryTransformParentType.Action, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", 0, "{subjectTerms} (fileextension=doc OR fileextension=docm OR fileextension=docx OR fileextension=dot OR fileextension=dotx)", null, null);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.PowerPointQueryRuleId, LocStringId.QueryRule_PowerPoint, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.PowerPointQueryConditionKeywordId, QueryRuleDatabaseManager.PowerPointQueryRuleId, 0, 0, 3, 4, createdWithSimpleUI: false, 127, "PowerPointQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.PowerPointQueryConditionBeginKeywordId, QueryRuleDatabaseManager.PowerPointQueryRuleId, 0, 1, 3, 2, createdWithSimpleUI: false, 127, "PowerPointQueryConditionBeginKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.PowerPointQueryConditionPropertyId, QueryRuleDatabaseManager.PowerPointQueryRuleId, 3, 2, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "AEFCB9D6-76A1-4B66-A030-35DBB5C6EABB", 1.0, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.PowerPointContextConditionId, QueryRuleDatabaseManager.PowerPointQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.PowerPointResultBlockId, QueryRuleDatabaseManager.PowerPointQueryRuleId, 0, 0, QueryRuleDatabaseManager.PowerPointQueryTransformId, LocStringId.PowerPointResultTitle, GetEncodedRefiner("{subjectTerms}", "FileType", new string[9] { "equals(\"odp\")", "equals(\"ppt\")", "equals(\"pptm\")", "equals(\"pptx\")", "equals(\"potm\")", "equals(\"potx\")", "equals(\"ppam\")", "equals(\"ppsm\")", "equals(\"ppsx\")" }), GroupTemplate, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.PowerPointQueryTransformId, QueryRuleDatabaseManager.PowerPointResultBlockId, QueryTransformParentType.Action, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", 0, "{subjectTerms} (fileextension=odp OR fileextension=ppt OR fileextension=pptm OR fileextension=pptx OR fileextension=potm OR fileextension=potx OR fileextension=ppam OR fileextension=ppsm OR fileextension=ppsx)", null, null);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.ExcelQueryRuleId, LocStringId.QueryRule_Excel, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ExcelQueryConditionKeywordId, QueryRuleDatabaseManager.ExcelQueryRuleId, 0, 0, 3, 4, createdWithSimpleUI: false, 127, "ExcelQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ExcelQueryConditionBeginKeywordId, QueryRuleDatabaseManager.ExcelQueryRuleId, 0, 1, 3, 2, createdWithSimpleUI: false, 127, "ExcelQueryConditionBeginKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ExcelQueryConditionPropertyId, QueryRuleDatabaseManager.ExcelQueryRuleId, 3, 2, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "A17E459C-877A-4867-A7CA-F097816EBCBA", 1.0, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.ExcelContextConditionId, QueryRuleDatabaseManager.ExcelQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.ExcelResultBlockId, QueryRuleDatabaseManager.ExcelQueryRuleId, 0, 0, QueryRuleDatabaseManager.ExcelQueryTransformId, LocStringId.ExcelResultTitle, GetEncodedRefiner("{subjectTerms}", "FileType", new string[9] { "equals(\"odc\")", "equals(\"ods\")", "equals(\"xls\")", "equals(\"xlsb\")", "equals(\"xlsm\")", "equals(\"xlsx\")", "equals(\"xltm\")", "equals(\"xltx\")", "equals(\"xlam\")" }), GroupTemplate, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.ExcelQueryTransformId, QueryRuleDatabaseManager.ExcelResultBlockId, QueryTransformParentType.Action, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", 0, "{subjectTerms} (fileextension=odc OR fileextension=ods OR fileextension=xls OR fileextension=xlsb OR fileextension=xlsm OR fileextension=xlsx OR fileextension=xltm OR fileextension=xltx OR fileextension=xlam)", null, null);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.OneNoteQueryRuleId, LocStringId.RefinementPanel_OOBConfig_DocumentType_OneNote, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.OneNoteQueryConditionKeywordId, QueryRuleDatabaseManager.OneNoteQueryRuleId, 0, 0, 3, 4, createdWithSimpleUI: false, 127, "OneNoteQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.OneNoteQueryConditionBeginKeywordId, QueryRuleDatabaseManager.OneNoteQueryRuleId, 0, 1, 3, 2, createdWithSimpleUI: false, 127, "OneNoteQueryConditionBeginKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.OneNoteQueryConditionPropertyId, QueryRuleDatabaseManager.OneNoteQueryRuleId, 3, 2, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "DEE0DAC8-0057-4004-948B-9706A1E699BE", 1.0, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.OneNoteContextConditionId, QueryRuleDatabaseManager.OneNoteQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.OneNoteResultBlockId, QueryRuleDatabaseManager.OneNoteQueryRuleId, 0, 0, QueryRuleDatabaseManager.OneNoteQueryTransformId, LocStringId.OneNoteResultTitle, GetEncodedRefiner("{subjectTerms}", "FileType", new string[1] { "equals(\"one\")" }), GroupTemplate, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.OneNoteQueryTransformId, QueryRuleDatabaseManager.OneNoteResultBlockId, QueryTransformParentType.Action, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", 0, "{subjectTerms} fileextension=one", null, null);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.PdfQueryRuleId, LocStringId.RefinementPanel_OOBConfig_DocumentType_AdobePDF, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.PdfQueryConditionKeywordId, QueryRuleDatabaseManager.PdfQueryRuleId, 0, 0, 3, 4, createdWithSimpleUI: false, 127, "PdfQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.PdfQueryConditionBeginKeywordId, QueryRuleDatabaseManager.PdfQueryRuleId, 0, 1, 3, 2, createdWithSimpleUI: false, 127, "PdfQueryConditionBeginKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.PdfQueryConditionPropertyId, QueryRuleDatabaseManager.PdfQueryRuleId, 3, 2, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "AE2C0893-FFA0-4676-A98F-FA0EC5F71CE7", 1.0, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.PdfContextConditionId, QueryRuleDatabaseManager.PdfQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.PdfResultBlockId, QueryRuleDatabaseManager.PdfQueryRuleId, 0, 0, QueryRuleDatabaseManager.PdfQueryTransformId, LocStringId.PdfResultTitle, GetEncodedRefiner("{subjectTerms}", "FileType", new string[1] { "equals(\"pdf\")" }), GroupTemplate, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.PdfQueryTransformId, QueryRuleDatabaseManager.PdfResultBlockId, QueryTransformParentType.Action, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", 0, "{subjectTerms} fileextension=pdf", null, null);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.VisioQueryRuleId, LocStringId.RefinementPanel_OOBConfig_DocumentType_Visio, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.VisioQueryConditionKeywordId, QueryRuleDatabaseManager.VisioQueryRuleId, 0, 0, 3, 4, createdWithSimpleUI: false, 127, "VisioQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.VisioQueryConditionBeginKeywordId, QueryRuleDatabaseManager.VisioQueryRuleId, 0, 1, 3, 2, createdWithSimpleUI: false, 127, "VisioQueryConditionBeginKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.VisioQueryConditionPropertyId, QueryRuleDatabaseManager.VisioQueryRuleId, 3, 2, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "A930B5DE-A256-4334-A326-7C982B15A6EA", 1.0, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.VisioContextConditionId, QueryRuleDatabaseManager.VisioQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.VisioResultBlockId, QueryRuleDatabaseManager.VisioQueryRuleId, 0, 0, QueryRuleDatabaseManager.VisioQueryTransformId, LocStringId.VisioResultTitle, GetEncodedRefiner("{subjectTerms}", "FileType", new string[2] { "equals(\"vsd\")", "equals(\"vsx\")" }), GroupTemplate, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.VisioQueryTransformId, QueryRuleDatabaseManager.VisioResultBlockId, QueryTransformParentType.Action, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", 0, "{subjectTerms} (fileextension=vsd OR fileextension=vsx)", null, null);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.ZipQueryRuleId, LocStringId.RefinementPanel_OOBConfig_DocumentType_Zip, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ZipQueryConditionKeywordId, QueryRuleDatabaseManager.ZipQueryRuleId, 0, 0, 3, 4, createdWithSimpleUI: false, 127, "ZipQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ZipQueryConditionBeginKeywordId, QueryRuleDatabaseManager.ZipQueryRuleId, 0, 1, 3, 2, createdWithSimpleUI: false, 127, "ZipQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ZipQueryConditionPropertyId, QueryRuleDatabaseManager.ZipQueryRuleId, 3, 2, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "A601A69D-4E6C-482A-BE1B-6E916FABE44E", 1.0, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.ZipContextConditionId, QueryRuleDatabaseManager.ZipQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.ZipResultBlockId, QueryRuleDatabaseManager.ZipQueryRuleId, 0, 0, QueryRuleDatabaseManager.ZipQueryTransformId, LocStringId.ZipResultTitle, GetEncodedRefiner("{subjectTerms}", "FileType", new string[1] { "equals(\"zip\")" }), GroupTemplate, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.ZipQueryTransformId, QueryRuleDatabaseManager.ZipResultBlockId, QueryTransformParentType.Action, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", 0, "{subjectTerms} fileextension=zip", null, null);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.BlogQueryRuleId, LocStringId.RichResults_ResultItemType_Blog_Name, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.BlogQueryConditionKeywordId, QueryRuleDatabaseManager.BlogQueryRuleId, 0, 0, 3, 4, createdWithSimpleUI: false, 127, "BlogQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.BlogQueryConditionBeginKeywordId, QueryRuleDatabaseManager.BlogQueryRuleId, 0, 1, 3, 2, createdWithSimpleUI: false, 127, "BlogQueryConditionBeginKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.BlogQueryConditionPropertyId, QueryRuleDatabaseManager.BlogQueryRuleId, 3, 2, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "A70BDE36-16C2-467E-A78F-3651D7D10E9A", 1.0, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.BlogContextConditionId, QueryRuleDatabaseManager.BlogQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.BlogResultBlockId, QueryRuleDatabaseManager.BlogQueryRuleId, 0, 0, QueryRuleDatabaseManager.BlogQueryTransformId, LocStringId.BlogResultTitle, GetEncodedRefiner("{subjectTerms}", "WebTemplate", new string[1] { "equals(\"blog\")" }), GroupTemplate, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.BlogQueryTransformId, QueryRuleDatabaseManager.BlogResultBlockId, QueryTransformParentType.Action, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", 0, "{subjectTerms} WebTemplate=blog", null, null);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.WikiQueryRuleId, LocStringId.RichResults_ResultItemType_Wiki_Name, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.WikiQueryConditionKeywordId, QueryRuleDatabaseManager.WikiQueryRuleId, 0, 0, 3, 4, createdWithSimpleUI: false, 127, "WikiQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.WikiQueryConditionBeginKeywordId, QueryRuleDatabaseManager.WikiQueryRuleId, 0, 1, 3, 2, createdWithSimpleUI: false, 127, "WikiQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.WikiQueryConditionPropertyId, QueryRuleDatabaseManager.WikiQueryRuleId, 3, 2, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "A7ED2E4C-FAC6-435A-B372-870D756B2B88", 1.0, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.WikiContextConditionId, QueryRuleDatabaseManager.WikiQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.WikiResultBlockId, QueryRuleDatabaseManager.WikiQueryRuleId, 0, 0, QueryRuleDatabaseManager.WikiQueryTransformId, LocStringId.WikiResultTitle, GetEncodedRefiner("{subjectTerms}", "ContentTypeId", new string[2] { "0x010100C568DB52D9D0A14D9B2FDCC96666E9F2007948130EC3DB064584E219954237AF39004C1F8B46085B4d22B1CDC3DE08CFFB9C*", "0x010108*" }), GroupTemplate, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.WikiQueryTransformId, QueryRuleDatabaseManager.WikiResultBlockId, QueryTransformParentType.Action, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", 0, "{subjectTerms} (ContentTypeId:0x010100C568DB52D9D0A14D9B2FDCC96666E9F2007948130EC3DB064584E219954237AF39004C1F8B46085B4d22B1CDC3DE08CFFB9C* OR ContentTypeId:0x010108*)", null, null);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.ConversationsQueryRuleId, LocStringId.QueryRule_Conversations, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ConversationsQueryConditionKeywordId, QueryRuleDatabaseManager.ConversationsQueryRuleId, 0, 0, 3, 4, createdWithSimpleUI: false, 127, "ConversationsQueryConditionKeywords", null, null, null, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ConversationsQueryConditionPropertyMicroBlogId, QueryRuleDatabaseManager.ConversationsQueryRuleId, 3, 1, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "3301586C-3343-448b-AB24-A0D6A5935795", 1.0, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ConversationsQueryConditionPropertyDiscussionId, QueryRuleDatabaseManager.ConversationsQueryRuleId, 3, 2, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "A03551C7-F530-49EF-B5B0-56AFF721D36F", 1.0, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ConversationsQueryConditionPropertyReplyId, QueryRuleDatabaseManager.ConversationsQueryRuleId, 3, 3, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "AA208D92-34B3-4DDC-809E-B84704B86D2F", 1.0, null, null, null);
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.ConversationsQueryConditionPopularId, QueryRuleDatabaseManager.ConversationsQueryRuleId, 2, 4, 1, 1, createdWithSimpleUI: false, null, null, null, null, Source.ConversationsSourceGuid, 1.0, string.Empty);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.ConversationsContextConditionId, QueryRuleDatabaseManager.ConversationsQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.ConversationsResultBlockId, QueryRuleDatabaseManager.ConversationsQueryRuleId, 0, 0, QueryRuleDatabaseManager.ConversationsQueryTransformId, LocStringId.ConversationsResultTitle, string.Format(CultureInfo.InvariantCulture, "conversationresults.aspx?k={{{0}}}", new object[1] { "subjectTerms" }), null, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.ConversationsQueryTransformId, QueryRuleDatabaseManager.ConversationsResultBlockId, QueryTransformParentType.Action, Source.ConversationsSourceGuid, 0, "{subjectTerms}", null, null);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string GenerateScriptForOOBPeopleQueryRulesConfiguration()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionTaxonomyDictionary(stringBuilder, QueryRuleDatabaseManager.JobTitleTaxonomyDictionaryId, SearchProvisionUtils.GlobalSearchPeopleTermSetGUID_JobTitle.ToString());
		ProvisionTaxonomyDictionary(stringBuilder, QueryRuleDatabaseManager.LocationTaxonomyDictionaryId, SearchProvisionUtils.GlobalSearchPeopleTermSetGUID_Location.ToString());
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.LocationOrganicQueryRuleId, LocStringId.QueryRule_LocationOrganic, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForTaxonomyDictionaryCondition(stringBuilder, QueryRuleDatabaseManager.LocationOrganicQueryConditionId, QueryRuleDatabaseManager.LocationOrganicQueryRuleId, 0, 3, 7, createdWithSimpleUI: false, LocStringId.DictionaryName_Location, QueryRuleDatabaseManager.LocationTaxonomyDictionaryId);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.LocationOrganicContextConditionId, QueryRuleDatabaseManager.LocationOrganicQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.LocationOrganicResultBlockId, QueryRuleDatabaseManager.LocationOrganicQueryRuleId, 0, 0, QueryRuleDatabaseManager.LocationOrganicQueryTransformId, LocStringId.LocationResultTitle, string.Format(CultureInfo.InvariantCulture, "peopleresults.aspx?k={{{0}}}%20BaseOfficeLocation=\"{{{1}}}\"", new object[2] { "subjectTerms", "actionTerms" }), null, PeopleIntentTemplate, KnownTableTypes.RelevantResults, alwaysShow: false);
		QueryTransformProperties queryTransformProperties = new QueryTransformProperties();
		queryTransformProperties["RankingModelId"] = "D9BFB1A1-9036-4627-83B2-BBD9983AC8A1";
		queryTransformProperties["RowLimitInterleaved"] = 4;
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.LocationOrganicQueryTransformId, QueryRuleDatabaseManager.LocationOrganicResultBlockId, QueryTransformParentType.Action, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", 0, "{subjectTerms} BaseOfficeLocation=\"{actionTerms}\"", null, queryTransformProperties);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.LocationPeopleQueryRuleId, LocStringId.QueryRule_LocationPeople, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForTaxonomyDictionaryCondition(stringBuilder, QueryRuleDatabaseManager.LocationPeopleQueryConditionId, QueryRuleDatabaseManager.LocationPeopleQueryRuleId, 0, 3, 7, createdWithSimpleUI: false, LocStringId.DictionaryName_Location, QueryRuleDatabaseManager.LocationTaxonomyDictionaryId);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.LocationPeopleContextConditionId, QueryRuleDatabaseManager.LocationPeopleQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31".ToLower()), null, ContextConditionType.Source, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.LocationPeopleResultBlockId, QueryRuleDatabaseManager.LocationPeopleQueryRuleId, 0, 0, QueryRuleDatabaseManager.LocationPeopleQueryTransformId, LocStringId.LocationResultTitle, string.Format(CultureInfo.InvariantCulture, "peopleresults.aspx?k={{{0}}}%20BaseOfficeLocation=\"{{{1}}}\"", new object[2] { "subjectTerms", "actionTerms" }), null, PeopleTemplate, KnownTableTypes.RelevantResults, alwaysShow: true);
		QueryTransformProperties queryTransformProperties2 = new QueryTransformProperties();
		queryTransformProperties2["RankingModelId"] = "D9BFB1A1-9036-4627-83B2-BBD9983AC8A1";
		queryTransformProperties2["RowLimitInterleaved"] = 2;
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.LocationPeopleQueryTransformId, QueryRuleDatabaseManager.LocationPeopleResultBlockId, QueryTransformParentType.Action, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", 0, "{subjectTerms} BaseOfficeLocation=\"{actionTerms}\"", null, queryTransformProperties2);
		ProvisionTaxonomyDictionary(stringBuilder, QueryRuleDatabaseManager.DepartmentTaxonomyDictionaryId, SearchProvisionUtils.GlobalSearchPeopleTermSetGUID_Department.ToString());
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.PhoneNumberOrganicQueryRuleId, LocStringId.QueryRule_PhoneNumberOrganic, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForRegularExpressionCondition(stringBuilder, QueryRuleDatabaseManager.PhoneNumberOrganicQueryConditionId, QueryRuleDatabaseManager.PhoneNumberOrganicQueryRuleId, 0, 1, 1, createdWithSimpleUI: false, QueryRuleDatabaseManager.PhoneNumberRegex);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.PhoneNumberOrganicContextConditionId, QueryRuleDatabaseManager.PhoneNumberOrganicQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.PhoneNumberOrganicResultBlockId, QueryRuleDatabaseManager.PhoneNumberOrganicQueryRuleId, 0, 0, QueryRuleDatabaseManager.PhoneNumberOrganicQueryTransformId, LocStringId.PhoneNumberResultTitle, "peopleresults.aspx?k=PhoneNumber:{area?}{number1?}{number2?}{extension?}", null, PeopleIntentTemplate, KnownTableTypes.RelevantResults, alwaysShow: false);
		QueryTransformProperties queryTransformProperties3 = new QueryTransformProperties();
		queryTransformProperties3["RowLimitInterleaved"] = 4;
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.PhoneNumberOrganicQueryTransformId, QueryRuleDatabaseManager.PhoneNumberOrganicResultBlockId, QueryTransformParentType.Action, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", 0, "PhoneNumber:\"{area?}{number1?}{number2?}{extension?}\"", null, queryTransformProperties3);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.PhoneNumberPeopleQueryRuleId, LocStringId.QueryRule_PhoneNumberPeople, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForRegularExpressionCondition(stringBuilder, QueryRuleDatabaseManager.PhoneNumberPeopleQueryConditionId, QueryRuleDatabaseManager.PhoneNumberPeopleQueryRuleId, 0, 1, 1, createdWithSimpleUI: false, QueryRuleDatabaseManager.PhoneNumberRegex);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.PhoneNumberPeopleContextConditionId, QueryRuleDatabaseManager.PhoneNumberPeopleQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31".ToLower()), null, ContextConditionType.Source, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.PhoneNumberPeopleResultBlockId, QueryRuleDatabaseManager.PhoneNumberPeopleQueryRuleId, 0, 0, QueryRuleDatabaseManager.PhoneNumberPeopleQueryTransformId, LocStringId.PhoneNumberResultTitle, "peopleresults.aspx?k=PhoneNumber:{area?}{number1?}{number2?}{extension?}", null, PeopleTemplate, KnownTableTypes.RelevantResults, alwaysShow: true);
		QueryTransformProperties queryTransformProperties4 = new QueryTransformProperties();
		queryTransformProperties4["RowLimitInterleaved"] = 2;
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.PhoneNumberPeopleQueryTransformId, QueryRuleDatabaseManager.PhoneNumberPeopleResultBlockId, QueryTransformParentType.Action, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", 0, "PhoneNumber:\"{area?}{number1?}{number2?}{extension?}\"", null, queryTransformProperties4);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.PopularPeopleSearchQueryRuleId, LocStringId.QueryRule_PopularPeopleSearch, "487477CC-E580-40B1-A057-0FE89DF972B8");
		StringBuilder stringBuilder2 = new StringBuilder();
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.PopularPeopleSearchQueryConditionId, QueryRuleDatabaseManager.PopularPeopleSearchQueryRuleId, 2, 0, 1, 1, createdWithSimpleUI: false, null, null, null, null, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", 1.0, stringBuilder2.ToString());
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.PopularPeopleSearchContextConditionId, QueryRuleDatabaseManager.PopularPeopleSearchQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.PopularPeopleSearchResultBlockId, QueryRuleDatabaseManager.PopularPeopleSearchQueryRuleId, 0, 0, QueryRuleDatabaseManager.PopularPeopleSearchQueryTransformId, LocStringId.PopularSearchResultTitle, string.Format(CultureInfo.InvariantCulture, "peopleresults.aspx?k={{{0}}}", new object[1] { "subjectTerms" }), null, PeopleIntentTemplate, KnownTableTypes.RelevantResults, alwaysShow: false);
		QueryTransformProperties queryTransformProperties5 = new QueryTransformProperties();
		queryTransformProperties5["RankingModelId"] = "D9BFB1A1-9036-4627-83B2-BBD9983AC8A1";
		queryTransformProperties5["RowLimitInterleaved"] = 4;
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.PopularPeopleSearchQueryTransformId, QueryRuleDatabaseManager.PopularPeopleSearchResultBlockId, QueryTransformParentType.Action, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", 0, "{subjectTerms}", null, queryTransformProperties5);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string GenerateScriptForAdditionalOOBPeopleQueryRuleGroups()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForQueryRuleGroups(stringBuilder, QueryRuleDatabaseManager.OrganicSourceNamePopularQueryRuleGroupId, LocStringId.QueryRuleGroup_PeopleNamePopular, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryRuleGroupMembership(stringBuilder, QueryRuleDatabaseManager.OrganicSourceNamePopularQueryRuleGroupId, QueryRuleDatabaseManager.PeopleNameQueryRuleId, "487477CC-E580-40B1-A057-0FE89DF972B8", 0, 0);
		ProvisionStatementForQueryRuleGroupMembership(stringBuilder, QueryRuleDatabaseManager.OrganicSourceNamePopularQueryRuleGroupId, QueryRuleDatabaseManager.PopularPeopleSearchQueryRuleId, "487477CC-E580-40B1-A057-0FE89DF972B8", 1, 0);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string GenerateScriptForAdditionalOOBPeopleQueryRulesConfiguration()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForQueryRuleGroups(stringBuilder, QueryRuleDatabaseManager.PeopleSourceNameExpertiseQueryRuleGroupId, LocStringId.QueryRuleGroup_PeopleNameExpertise, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.PeopleNamePeopleSourceQueryRuleId, LocStringId.QueryRule_PeopleName_PeopleSource, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.PeopleNamePeopleSourceQueryConditionId, QueryRuleDatabaseManager.PeopleNamePeopleSourceQueryRuleId, 1, 0, 1, 1, createdWithSimpleUI: true, null, null, null, null, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.PeopleNamePeopleSourceContextConditionId, QueryRuleDatabaseManager.PeopleNamePeopleSourceQueryRuleId, 0, string.Format(CultureInfo.InvariantCulture, "SourceId == ConversionFunctions.ToGuid(\"{0}\")", new object[1] { "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31".ToLower(CultureInfo.InvariantCulture) }), null, ContextConditionType.Source, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", null, null);
		ProvisionStatementForQueryRuleGroupMembership(stringBuilder, QueryRuleDatabaseManager.PeopleSourceNameExpertiseQueryRuleGroupId, QueryRuleDatabaseManager.PeopleNamePeopleSourceQueryRuleId, "487477CC-E580-40B1-A057-0FE89DF972B8", 0, 0);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.PeopleExpertisePeopleSourceQueryRuleId, LocStringId.QueryRule_PeopleExpertise_PeopleSource, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForRegularExpressionCondition(stringBuilder, QueryRuleDatabaseManager.PeopleExpertisePeopleSourceQueryConditionId, QueryRuleDatabaseManager.PeopleExpertisePeopleSourceQueryRuleId, 0, 1, 1, createdWithSimpleUI: false, "(^(?:(?![:=]).)+$)");
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.PeopleExpertisePeopleSourceContextConditionId, QueryRuleDatabaseManager.PeopleExpertisePeopleSourceQueryRuleId, 0, string.Format(CultureInfo.InvariantCulture, "SourceId == ConversionFunctions.ToGuid(\"{0}\")", new object[1] { "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31".ToLower(CultureInfo.InvariantCulture) }), null, ContextConditionType.Source, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.PeopleExpertisePeopleSourceResultBlockId, QueryRuleDatabaseManager.PeopleExpertisePeopleSourceQueryRuleId, 0, 0, QueryRuleDatabaseManager.PeopleExpertisePeopleSourceQueryTransformId, LocStringId.PeopleExpertiseResultTitle, PeopleExpertiseResultTitleUrlTemplate, null, PeopleTemplate, KnownTableTypes.RelevantResults, alwaysShow: false);
		QueryTransformProperties queryTransformProperties = new QueryTransformProperties();
		queryTransformProperties["RankingModelId"] = "C8BDD081-7379-4c71-AAC8-61B6AA6E25A6";
		queryTransformProperties["HitHighlightedProperties"] = DefaultPeopleHitHighlightedProperties;
		queryTransformProperties["RowLimitInterleaved"] = 2;
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.PeopleExpertisePeopleSourceQueryTransformId, QueryRuleDatabaseManager.PeopleExpertisePeopleSourceResultBlockId, QueryTransformParentType.Action, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", 0, "{searchTerms}", null, queryTransformProperties);
		ProvisionStatementForQueryRuleGroupMembership(stringBuilder, QueryRuleDatabaseManager.PeopleSourceNameExpertiseQueryRuleGroupId, QueryRuleDatabaseManager.PeopleExpertisePeopleSourceQueryRuleId, "487477CC-E580-40B1-A057-0FE89DF972B8", 1, 0);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string GenerateScriptForOOBConversationsQueryRulesConfiguration()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.TagsOrganicQueryRuleId, LocStringId.QueryRule_TagsOrganic, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForRegularExpressionCondition(stringBuilder, QueryRuleDatabaseManager.TagsOrganicQueryConditionId, QueryRuleDatabaseManager.TagsOrganicQueryRuleId, 0, 1, 1, createdWithSimpleUI: false, QueryRuleDatabaseManager.ConversationsTagsRegex);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.TagsOrganicContextConditionId, QueryRuleDatabaseManager.TagsOrganicQueryRuleId, 0, string.Format("SourceId == ConversionFunctions.ToGuid(\"{0}\")", "8413CD39-2156-4E00-B54D-11EFD9ABDB89".ToLower()), null, ContextConditionType.Source, "8413CD39-2156-4E00-B54D-11EFD9ABDB89", null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.TagsOrganicResultBlockId, QueryRuleDatabaseManager.TagsOrganicQueryRuleId, 0, 0, QueryRuleDatabaseManager.TagsOrganicQueryTransformId, LocStringId.TagsResultTitle, "conversationresults.aspx?k={before?}Tags:\"%23{tagname?}\"{after?}", null, ConversationsTemplate, KnownTableTypes.RelevantResults, alwaysShow: false);
		QueryTransformProperties queryTransformProperties = new QueryTransformProperties();
		queryTransformProperties["RowLimitInterleaved"] = 2;
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.TagsOrganicQueryTransformId, QueryRuleDatabaseManager.TagsOrganicResultBlockId, QueryTransformParentType.Action, Source.ConversationsSourceGuid, 0, "{before?}Tags:\"#{tagname?}\"{after?}", null, queryTransformProperties);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.TagsConversationsQueryRuleId, LocStringId.QueryRule_TagsConversations, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForRegularExpressionCondition(stringBuilder, QueryRuleDatabaseManager.TagsConversationsQueryConditionId, QueryRuleDatabaseManager.TagsConversationsQueryRuleId, 0, 1, 1, createdWithSimpleUI: false, QueryRuleDatabaseManager.ConversationsTagsRegex);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.TagsConversationsContextConditionId, QueryRuleDatabaseManager.TagsConversationsQueryRuleId, 0, $"SourceId == ConversionFunctions.ToGuid(\"{Source.ConversationsSourceGuid.ToLower()}\")", null, ContextConditionType.Source, Source.ConversationsSourceGuid, null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.TagsConversationsResultBlockId, QueryRuleDatabaseManager.TagsConversationsQueryRuleId, 1, 0, QueryRuleDatabaseManager.TagsConversationsQueryTransformId, LocStringId.TagsResultTitle, "conversationresults.aspx?k={before?}Tags:\"%23{tagname?}\"{after?}", null, ConversationsTemplate, KnownTableTypes.RelevantResults, alwaysShow: true);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.TagsConversationsQueryTransformId, QueryRuleDatabaseManager.TagsConversationsResultBlockId, QueryTransformParentType.Action, Source.ConversationsSourceGuid, 0, "{before?}Tags:\"#{tagname?}\"{after?}", null, null);
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.PeopleNameConversationsSourceQueryRuleId, LocStringId.QueryRule_PeopleNameConversations, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.PeopleNameConversationsSourceQueryConditionId, QueryRuleDatabaseManager.PeopleNameConversationsSourceQueryRuleId, 1, 0, 1, 1, createdWithSimpleUI: true, null, null, null, null, null, null, null);
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.PeopleNameConversationsSourceContextConditionId, QueryRuleDatabaseManager.PeopleNameConversationsSourceQueryRuleId, 0, $"SourceId == ConversionFunctions.ToGuid(\"{Source.ConversationsSourceGuid.ToLower()}\")", null, ContextConditionType.Source, Source.ConversationsSourceGuid, null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.PeopleNameConversationsSourceResultBlockId, QueryRuleDatabaseManager.PeopleNameConversationsSourceQueryRuleId, 0, 0, QueryRuleDatabaseManager.PeopleNameConversationsSourceQueryTransformId, LocStringId.PeopleNameResultTitle, PeopleNameResultTitleUrlTemplate, null, PeopleIntentTemplate, KnownTableTypes.RelevantResults, alwaysShow: true);
		QueryTransformProperties queryTransformProperties2 = new QueryTransformProperties();
		queryTransformProperties2["RankingModelId"] = "0BBA4D7D-4F2C-4086-975A-8F9D2B6C6D53";
		queryTransformProperties2["HitHighlightedProperties"] = DefaultPeopleHitHighlightedProperties;
		queryTransformProperties2["RowLimitInterleaved"] = 4;
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.PeopleNameConversationsSourceQueryTransformId, QueryRuleDatabaseManager.PeopleNameConversationsSourceResultBlockId, QueryTransformParentType.Action, "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", 0, PeopleNameQueryTemplate, null, queryTransformProperties2);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	private static void ProvisionStatementForQueryRule(StringBuilder script, string id, LocStringId displayName, string ownerId)
	{
		((byte)0).ToString(CultureInfo.InvariantCulture);
		script.AppendLine("delete from dbo.MSSQueryRules WHERE [Id] = " + SqlValue(id));
		script.AppendLine("insert into dbo.MSSQueryRules ([Id], [DisplayName], [IsSystem], [OwnerId], [StartDate], [EndDate], [ReviewDate], [Contact], [LastModified])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(id), SqlValue(displayName), SqlValue(true), SqlValue(ownerId), SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(null), "GETUTCDATE()"));
		script.AppendLine(")");
	}

	private static void DeletionStatementForQueryRule(StringBuilder script, string id)
	{
		script.AppendLine("if exists (select * from dbo.MSSQueryRules where [Id] = " + SqlValue(id) + ")delete from dbo.MSSQueryRules where [Id] = " + SqlValue(id));
	}

	private static void ProvisionStatementForQueryRuleGroups(StringBuilder script, string groupId, LocStringId groupName, string ownerId)
	{
		script.AppendLine("delete from dbo.MSSQueryRuleGroups WHERE [Id] = " + SqlValue(groupId));
		script.AppendLine("insert into dbo.MSSQueryRuleGroups ([Id], [Name], [OwnerId], [LastModified])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(groupId), SqlValue(groupName), SqlValue(ownerId), "GETUTCDATE()"));
		script.AppendLine(")");
	}

	private static void ProvisionStatementForQueryRuleGroupMembership(StringBuilder script, string queryGroupId, string queryRuleId, string ownerId, int order, int processingDirective)
	{
		script.AppendLine("delete from dbo.MSSQueryRuleGroupMembership WHERE [GroupId] = " + SqlValue(queryGroupId) + " AND [QueryRuleId] = " + SqlValue(queryRuleId) + " AND [OwnerId] = " + SqlValue(ownerId));
		script.AppendLine("insert into dbo.MSSQueryRuleGroupMembership ([GroupId], [QueryRuleId], [OwnerId], [Order], [ProcessingDirective])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(queryGroupId), SqlValue(queryRuleId), SqlValue(ownerId), SqlValue(order), SqlValue(processingDirective)));
		script.AppendLine(")");
	}

	private static void ProvisionStatementForQueryCondition(StringBuilder script, string id, string queryRuleId, int type, int order, int subjectTermsOrigin, int matchingOptions, bool createdWithSimpleUI, int? keyword_LCID, string commonlyClickedProperty_PropertyName, string commonlyClickedProperty_PropertyValues, double? commonlyClickedProperty_Threshold, string commonQuerySourceId, double? commonQueryThreshold, string commonQueryAdditions)
	{
		script.AppendLine("delete from dbo.MSSQueryConditions WHERE [Id] = " + SqlValue(id));
		script.AppendLine("delete from dbo.MSSQueryConditions WHERE [QueryRuleId] = " + SqlValue(queryRuleId) + " AND [Order] = " + SqlValue(order));
		script.AppendLine("insert into dbo.MSSQueryConditions ([Id], [QueryRuleId], [Type], [Order], [SubjectTermsOrigin], [MatchingOptions], [CreatedWithSimpleUI], [Keyword_LCID], [CommonQuery_SourceId], [CommonQuery_Threshold], [CommonQuery_Additions], [CommonlyClickedProperty_PropertyName], [CommonlyClickedProperty_PropertyValues], [CommonlyClickedProperty_Threshold], [RegularExpression_Pattern], [TaxonomyDictionary_DisplayName], [TaxonomyDictionary_DictionaryId])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(id), SqlValue(queryRuleId), SqlValue(type), SqlValue(order), SqlValue(subjectTermsOrigin), SqlValue(matchingOptions), SqlValue(createdWithSimpleUI), keyword_LCID.HasValue ? SqlValue(keyword_LCID.Value) : SqlValue(null), SqlValue(commonQuerySourceId), commonQueryThreshold.HasValue ? SqlValue(commonQueryThreshold) : SqlValue(null), SqlValue(commonQueryAdditions), SqlValue(commonlyClickedProperty_PropertyName), SqlValue(commonlyClickedProperty_PropertyValues), commonlyClickedProperty_Threshold.HasValue ? SqlValue(commonlyClickedProperty_Threshold) : SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(null)));
		script.AppendLine(")");
	}

	private static void ProvisionStatementForQueryCondition(StringBuilder script, string id, string queryRuleId, int type, int order, int subjectTermsOrigin, int matchingOptions, bool createdWithSimpleUI, int? keyword_LCID, string keyword_ResourceStringName, string commonlyClickedProperty_PropertyName, string commonlyClickedProperty_PropertyValues, double? commonlyClickedProperty_Threshold, string commonQuerySourceId, double? commonQueryThreshold, string commonQueryAdditions)
	{
		script.AppendLine("delete from dbo.MSSQueryConditions WHERE [Id] = " + SqlValue(id));
		script.AppendLine("delete from dbo.MSSQueryConditions WHERE [QueryRuleId] = " + SqlValue(queryRuleId) + " AND [Order] = " + SqlValue(order));
		script.AppendLine("insert into dbo.MSSQueryConditions ([Id], [QueryRuleId], [Type], [Order], [SubjectTermsOrigin], [MatchingOptions], [CreatedWithSimpleUI], [Keyword_LCID], [Keyword_ResourceStringName], [CommonQuery_SourceId], [CommonQuery_Threshold], [CommonQuery_Additions], [CommonlyClickedProperty_PropertyName], [CommonlyClickedProperty_PropertyValues], [CommonlyClickedProperty_Threshold], [RegularExpression_Pattern], [TaxonomyDictionary_DisplayName], [TaxonomyDictionary_DictionaryId])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(id), SqlValue(queryRuleId), SqlValue(type), SqlValue(order), SqlValue(subjectTermsOrigin), SqlValue(matchingOptions), SqlValue(createdWithSimpleUI), keyword_LCID.HasValue ? SqlValue(keyword_LCID.Value) : SqlValue(null), SqlValue(keyword_ResourceStringName), SqlValue(commonQuerySourceId), commonQueryThreshold.HasValue ? SqlValue(commonQueryThreshold) : SqlValue(null), SqlValue(commonQueryAdditions), SqlValue(commonlyClickedProperty_PropertyName), SqlValue(commonlyClickedProperty_PropertyValues), commonlyClickedProperty_Threshold.HasValue ? SqlValue(commonlyClickedProperty_Threshold) : SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(null)));
		script.AppendLine(")");
	}

	private static void ProvisionStatementForRegularExpressionCondition(StringBuilder script, string id, string queryRuleId, int order, int subjectTermsOrigin, int matchingOptions, bool createdWithSimpleUI, string regexPattern)
	{
		script.AppendLine("delete from dbo.MSSQueryConditions WHERE [Id] = " + SqlValue(id));
		script.AppendLine("delete from dbo.MSSQueryConditions WHERE [QueryRuleId] = " + SqlValue(queryRuleId) + " AND [Order] = " + SqlValue(order));
		script.AppendLine("insert into dbo.MSSQueryConditions ([Id], [QueryRuleId], [Type], [Order], [SubjectTermsOrigin], [MatchingOptions], [CreatedWithSimpleUI], [Keyword_LCID], [CommonQuery_SourceId], [CommonQuery_Threshold], [CommonQuery_Additions], [CommonlyClickedProperty_PropertyName], [CommonlyClickedProperty_PropertyValues], [CommonlyClickedProperty_Threshold], [RegularExpression_Pattern], [TaxonomyDictionary_DisplayName], [TaxonomyDictionary_DictionaryId])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(id), SqlValue(queryRuleId), SqlValue(4), SqlValue(order), SqlValue(subjectTermsOrigin), SqlValue(matchingOptions), SqlValue(createdWithSimpleUI), SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(regexPattern), SqlValue(null), SqlValue(null)));
		script.AppendLine(")");
	}

	private static void UpdateStatementForRegularExpressionCondition(StringBuilder script, string id, string regexPattern)
	{
		script.AppendLine("update dbo.MSSQueryConditions set [RegularExpression_Pattern] = " + SqlValue(regexPattern) + "where [Id] = " + SqlValue(id));
	}

	private static void ProvisionStatementForTaxonomyDictionaryCondition(StringBuilder script, string id, string queryRuleId, int order, int subjectTermsOrigin, int matchingOptions, bool createdWithSimpleUI, LocStringId DictionaryName, int DictionaryId)
	{
		script.AppendLine("delete from dbo.MSSQueryConditions WHERE [Id] = " + SqlValue(id));
		script.AppendLine("delete from dbo.MSSQueryConditions WHERE [QueryRuleId] = " + SqlValue(queryRuleId) + " AND [Order] = " + SqlValue(order));
		script.AppendLine("insert into dbo.MSSQueryConditions ([Id], [QueryRuleId], [Type], [Order], [SubjectTermsOrigin], [MatchingOptions], [CreatedWithSimpleUI], [Keyword_LCID], [CommonQuery_SourceId], [CommonQuery_Threshold], [CommonQuery_Additions], [CommonlyClickedProperty_PropertyName], [CommonlyClickedProperty_PropertyValues], [CommonlyClickedProperty_Threshold], [RegularExpression_Pattern], [TaxonomyDictionary_DisplayName], [TaxonomyDictionary_DictionaryId])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(id), SqlValue(queryRuleId), SqlValue(5), SqlValue(order), SqlValue(subjectTermsOrigin), SqlValue(matchingOptions), SqlValue(createdWithSimpleUI), SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(null), SqlValue(DictionaryName), SqlValue(DictionaryId)));
		script.AppendLine(")");
	}

	private static void DeletionStatementForQueryCondition(StringBuilder script, string id)
	{
		script.AppendLine("if exists (select * from dbo.MSSQueryConditions where [Id] = " + SqlValue(id) + ")delete from dbo.MSSQueryConditions where [Id] = " + SqlValue(id));
	}

	private static void ProvisionStatementForKeywords(StringBuilder script, string queryConditionId, LocStringId keywordDictionary)
	{
		script.AppendLine("delete from dbo.MSSKeywords WHERE [QueryConditionId] = " + SqlValue(queryConditionId));
		string sanitizedStringForSql = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(keywordDictionary));
		string[] array = sanitizedStringForSql.Split(';');
		string[] array2 = array;
		foreach (string o in array2)
		{
			script.AppendLine("insert into dbo.MSSKeywords ([QueryConditionId], [Term])");
			script.Append("values (");
			script.Append(string.Join(", ", SqlValue(queryConditionId), SqlValue(o)));
			script.AppendLine(")");
		}
	}

	private static void ProvisionStatementForContextCondition(StringBuilder script, string id, string queryRuleId, int order, string expression, string expressionFields, ContextConditionType type, string extId1, string extId2, string extId3)
	{
		script.AppendLine("delete from dbo.MSSContextConditions WHERE [Id] = " + SqlValue(id));
		script.AppendLine("insert into dbo.MSSContextConditions ([Id], [QueryRuleId], [Order], [Expression], [ExpressionFields], [Type]  , [ExtId1], [ExtId2], [ExtId3] )");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(id), SqlValue(queryRuleId), SqlValue(order), SqlValue(expression), SqlValue(expressionFields), SqlValue((int)type), SqlValue(extId1), SqlValue(extId2), SqlValue(extId3)));
		script.AppendLine(")");
	}

	private static void DeletionStatementForContextCondition(StringBuilder script, string id)
	{
		script.AppendLine("delete from dbo.MSSContextConditions where [Id] = " + SqlValue(id));
	}

	private static void ProvisionStatementForResultBlockAction(StringBuilder script, string id, string queryRuleId, int type, int order, string queryTransformId, LocStringId resultTitle, string resultTitleUrl, string groupTemplateId, string itemTemplateId, string resultTableType, bool alwaysShow, LicenseType licenseRequired = LicenseType.Standard)
	{
		QueryActionType queryActionType = (QueryActionType)type;
		QueryActionEnableOnClickThroughOptions enableOnClickThroughOptions = QueryActionEnableOnClickThroughOptions.None;
		if (queryActionType == QueryActionType.CreateResultBlock || queryActionType == QueryActionType.ChangeQuery)
		{
			enableOnClickThroughOptions = QueryActionEnableOnClickThroughOptions.NextPage | QueryActionEnableOnClickThroughOptions.Refinement;
		}
		script.AppendLine("delete from dbo.MSSQueryActions WHERE [Id] = " + SqlValue(id));
		ProvisiontResultBlockWithoutLicenseRequiredColumn(script, id, queryRuleId, type, order, queryTransformId, resultTitle, resultTitleUrl, groupTemplateId, itemTemplateId, resultTableType, alwaysShow, enableOnClickThroughOptions);
		ProvisionResultBlockWithLicenseRequiredColumn(script, id, queryRuleId, type, order, queryTransformId, resultTitle, resultTitleUrl, groupTemplateId, itemTemplateId, resultTableType, alwaysShow, licenseRequired, enableOnClickThroughOptions);
	}

	private static void ProvisionResultBlockWithLicenseRequiredColumn(StringBuilder script, string id, string queryRuleId, int type, int order, string queryTransformId, LocStringId resultTitle, string resultTitleUrl, string groupTemplateId, string itemTemplateId, string resultTableType, bool alwaysShow, LicenseType licenseRequired, QueryActionEnableOnClickThroughOptions enableOnClickThroughOptions)
	{
		script.AppendLine("IF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'LicenseRequired')BEGIN");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("insert into dbo.MSSQueryActions ([Id], [QueryRuleId], [Type], [Order], [QueryTransformId], [ResultTitle], [ResultTitleUrl], [GroupTemplateId], [ItemTemplateId], [ResultTableType],[ResultTitleResourceStringName],[EnableOnClickThroughOptions],[AlwaysShow],[LicenseRequired])");
		stringBuilder.Append("values (");
		stringBuilder.Append(string.Join(", ", SqlValue(id), SqlValue(queryRuleId), SqlValue(type), SqlValue(order), SqlValue(queryTransformId), SqlValue(null), SqlValue(resultTitleUrl), SqlValue(groupTemplateId), SqlValue(itemTemplateId), SqlValue(resultTableType), SqlValue(resultTitle, shouldGetResourceValue: false), SqlValue((int)enableOnClickThroughOptions), SqlValue(alwaysShow), SqlValue((int)licenseRequired)));
		stringBuilder.AppendLine(")");
		script.AppendLine("exec sp_executesql " + SqlValue(stringBuilder.ToString()));
		script.AppendLine("END");
	}

	private static void ProvisiontResultBlockWithoutLicenseRequiredColumn(StringBuilder script, string id, string queryRuleId, int type, int order, string queryTransformId, LocStringId resultTitle, string resultTitleUrl, string groupTemplateId, string itemTemplateId, string resultTableType, bool alwaysShow, QueryActionEnableOnClickThroughOptions enableOnClickThroughOptions)
	{
		script.AppendLine("IF NOT EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSQueryActions' AND COLUMN_NAME = 'LicenseRequired')BEGIN");
		script.AppendLine("insert into dbo.MSSQueryActions ([Id], [QueryRuleId], [Type], [Order], [QueryTransformId], [ResultTitle], [ResultTitleUrl], [GroupTemplateId], [ItemTemplateId], [ResultTableType],[ResultTitleResourceStringName],[EnableOnClickThroughOptions],[AlwaysShow])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(id), SqlValue(queryRuleId), SqlValue(type), SqlValue(order), SqlValue(queryTransformId), SqlValue(null), SqlValue(resultTitleUrl), SqlValue(groupTemplateId), SqlValue(itemTemplateId), SqlValue(resultTableType), SqlValue(resultTitle, shouldGetResourceValue: false), SqlValue((int)enableOnClickThroughOptions), SqlValue(alwaysShow)));
		script.AppendLine(")");
		script.AppendLine("END");
	}

	private static void DeletionStatementForResultBlockAction(StringBuilder script, string id)
	{
		script.AppendLine("delete from dbo.MSSQueryActions where [Id] = " + SqlValue(id));
	}

	private static void ProvisionStatementForQueryTransform(StringBuilder script, string id, string queryActionId, QueryTransformParentType parentType, string sourceId, int queryLanguage, string queryTemplate, string transformExpression, QueryTransformProperties properties)
	{
		string o = null;
		if (properties != null)
		{
			o = QueryTransform.SeralizeQueryProperties(properties);
		}
		script.AppendLine("delete from dbo.MSSQueryTransforms WHERE [Id] = " + SqlValue(id));
		script.AppendLine("insert into dbo.MSSQueryTransforms ([Id], [ParentId], [ParentType], [OwnerId], [IsSystem], [SourceId], [QueryLanguage], [QueryTemplate], [Properties])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(id), SqlValue(queryActionId), SqlValue((int)parentType), SqlValue("487477CC-E580-40B1-A057-0FE89DF972B8"), SqlValue(true), SqlValue(sourceId), SqlValue(queryLanguage), SqlValue(queryTemplate), SqlValue(o)));
		script.AppendLine(")");
	}

	private static void DeletionStatementForQueryTransform(StringBuilder script, string id)
	{
		script.AppendLine("delete from dbo.MSSQueryTransforms where [Id] = " + SqlValue(id));
	}

	private static void ProvisionStatementForQueryPropertyExpression(StringBuilder script, string id, string parentId, string propertyName, string expression, Dictionary<string, string> expressionFields, int order)
	{
		string o = null;
		if (expressionFields != null)
		{
			o = PropertyBasedExpressionHelper.SerializeExpressionFields(expressionFields);
		}
		script.AppendLine("IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryPropertyExpressions') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) BEGIN");
		script.AppendLine("delete from dbo.MSSQueryPropertyExpressions WHERE [Id] = " + SqlValue(id));
		script.AppendLine("insert into dbo.MSSQueryPropertyExpressions ([Id], [ParentId], [PropertyName], [Expression], [ExpressionFields], [Order])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(id), SqlValue(parentId), SqlValue(propertyName), SqlValue(expression), SqlValue(o), SqlValue(order)));
		script.AppendLine(") END");
	}

	private static void ProvisionStatementForQueryParameters(StringBuilder script, string ownerId, string parentId, string parameterName)
	{
		script.AppendLine("IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSQueryParameters')) BEGIN");
		script.AppendLine("insert into dbo.MSSQueryParameters ([OwnerId], [ParentId], [ParameterName])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(ownerId), SqlValue(parentId), SqlValue(parameterName)));
		script.AppendLine(") END");
	}

	private static void ProvisionStatementForModifiedQueryParameters(StringBuilder script, string ownerId)
	{
		script.AppendLine("IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'dbo.' + N'MSSModifiedQueryParameters')) BEGIN");
		script.AppendLine("delete from dbo.MSSModifiedQueryParameters WHERE [OwnerId] = " + SqlValue(ownerId));
		script.AppendLine("insert into dbo.MSSModifiedQueryParameters ([OwnerId], [LastModified])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(ownerId), "GETUTCDATE()"));
		script.AppendLine(") END");
	}

	private static void ProvisionTaxonomyDictionary(StringBuilder script, int id, string termSetId)
	{
		string o = "00000000-0000-0000-0000-000000000000";
		string o2 = "00000000-0000-0000-0000-000000000000";
		string o3 = "00000000-0000-0000-0000-000000000000";
		script.AppendLine("set identity_insert dbo.MSSTaxonomyDictionaries on");
		script.AppendLine("delete from dbo.MSSTaxonomyDictionaries WHERE [Id] = " + SqlValue(id));
		script.AppendLine("insert into dbo.MSSTaxonomyDictionaries ([Id], [ServiceTermStoreId], [SiteSubscriptionId], [TermSetId], [TermId], [TermStoreId])");
		script.Append("values (");
		script.Append(string.Join(", ", SqlValue(id), SqlValue(o), SqlValue("CC456EFE-EAF1-4427-9C80-A83F6CC80971"), SqlValue(termSetId), SqlValue(o2), SqlValue(o3)));
		script.AppendLine(")");
		script.AppendLine("set identity_insert dbo.MSSTaxonomyDictionaries off");
	}

	private static string GetEncodedRefiner(string query, string refinerCategory, string[] refinerValues)
	{
		string oldValue = SPHttpUtility.UrlKeyValueEncode(query);
		QueryState queryState = new QueryState();
		queryState.k = query;
		queryState.r = new List<Microsoft.Office.Server.Search.WebControls.RefinementCategory>
		{
			new Microsoft.Office.Server.Search.WebControls.RefinementCategory
			{
				n = refinerCategory,
				t = refinerValues,
				o = "or",
				k = false
			}
		};
		return "{resultsurl}#__=" + SPHttpUtility.UrlKeyValueEncode(scriptSerializer.Serialize(queryState)).Replace(oldValue, query);
	}

	internal static string GetVideoOobDataProvisioningScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForSource(stringBuilder, "78B793CE-7956-4669-AA3B-451FC5DEFEBF", active: true, LocStringId.Search_Federation_Source_LocalVideo_Description, Source.LocalSharePointVideoSourceName, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderId, "487477CC-E580-40B1-A057-0FE89DF972B8", Source.DefaultConnectionTimeout, Source.DefaultMaximumResponseLength);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.VideoSourceQueryTransformId, "78B793CE-7956-4669-AA3B-451FC5DEFEBF", QueryTransformParentType.Source, null, 0, SearchProvisionUtils.QueryExpressions.VideoQueryTransform, null, VideoSourceProperties);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	public static string GetGraphOobDataProvisioningScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForProvider(stringBuilder, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.GraphProviderId, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.GraphProviderFlow, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.GraphProviderName, LocStringId.Search_Federation_Provider_Graph, isRemote: false);
		ProvisionStatementForSource(stringBuilder, Source.GraphSourceGuid, active: true, LocStringId.Search_Source_Graph_Description, Source.GraphSourceName, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.GraphProviderId, "487477CC-E580-40B1-A057-0FE89DF972B8", Source.DefaultConnectionTimeout, Source.DefaultMaximumResponseLength);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.GraphSourceQueryTransformId, Source.GraphSourceGuid, QueryTransformParentType.Source, null, 0, "{searchTerms}", null, null);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string GetConversationsOobDataProvisioningScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForSource(stringBuilder, Source.ConversationsSourceGuid, active: true, LocStringId.Search_Source_Conversations_Description, Source.ConversationsSourceName, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderId, "487477CC-E580-40B1-A057-0FE89DF972B8", Source.DefaultConnectionTimeout, Source.DefaultMaximumResponseLength);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.ConversationsSourceQueryTransformId, Source.ConversationsSourceGuid, QueryTransformParentType.Source, null, 0, SearchProvisionUtils.QueryExpressions.ConversationsQueryTransform, null, ConversationsSourceProperties);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	private static QueryTransformProperties CreatePopularItemsProperties()
	{
		QueryTransformProperties queryTransformProperties = new QueryTransformProperties();
		SortCollection sortCollection = new SortCollection();
		sortCollection.Add("ViewsRecent", SortDirection.Descending);
		queryTransformProperties["SortList"] = sortCollection;
		return queryTransformProperties;
	}

	internal static string GetEditorialControlDataProvisioningScript()
	{
		QueryTransformProperties queryTransformProperties = new QueryTransformProperties();
		SortCollection sortCollection = new SortCollection();
		sortCollection.Add("LastModifiedTime", SortDirection.Descending);
		queryTransformProperties["SortList"] = sortCollection;
		QueryTransformProperties queryTransformProperties2 = new QueryTransformProperties();
		queryTransformProperties2["RankingModelId"] = "B63AD0FD-3AB4-490D-B556-379DC4A52422";
		QueryTransformProperties properties = CreatePopularItemsProperties();
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForQueryRule(stringBuilder, QueryRuleDatabaseManager.RecommendedForQueryRuleId, LocStringId.QueryRule_Recommendedfor_RecommendationSource, "487477CC-E580-40B1-A057-0FE89DF972B8");
		ProvisionStatementForContextCondition(stringBuilder, QueryRuleDatabaseManager.RecommendedForContextConditionId, QueryRuleDatabaseManager.RecommendedForQueryRuleId, 0, $"FillIn == \"true\"", "<ArrayOfKeyValueOfstringstring xmlns=\"http://schemas.microsoft.com/2003/10/Serialization/Arrays\" xmlns:i=\"http://www.w3.org/2001/XMLSchema-instance\"><KeyValueOfstringstring><Key>FillIn</Key><Value>System.String</Value></KeyValueOfstringstring></ArrayOfKeyValueOfstringstring>", ContextConditionType.Generic, null, null, null);
		ProvisionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.RecommendedForResultBlockId, QueryRuleDatabaseManager.RecommendedForQueryRuleId, 0, 0, QueryRuleDatabaseManager.QueryTransformForRecommendationsFillInId, LocStringId.QueryRule_Recommendedfor_Title, string.Empty, null, null, KnownTableTypes.RelevantResults, alwaysShow: false);
		ProvisionStatementForQueryPropertyExpression(stringBuilder, QueryRuleDatabaseManager.FillInQueryPropertyExpressionId, QueryRuleDatabaseManager.QueryTransformForRecommendationsFillInId, "SourceId", "ConversionFunctions.ToGuid(RecsSourceId)", new Dictionary<string, string> { 
		{
			"RecsSourceId",
			typeof(string).ToString()
		} }, 0);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.QueryTransformForRecommendationsFillInId, QueryRuleDatabaseManager.RecommendedForResultBlockId, QueryTransformParentType.Action, Source.RecommendedItemsSourceGuid, 0, null, null, null);
		ProvisionSource(stringBuilder, Source.RecentlyChangedItemsSourceGuid, LocStringId.Search_Source_RecentlyChangedItems_Description, Source.RecentlyChangedItemsSourceName);
		ProvisionQueryTransform(stringBuilder, QueryRuleDatabaseManager.RecentlyChangedItemsSourceQueryTransformId, Source.RecentlyChangedItemsSourceGuid, RecentlyChangedItemsQueryTransform, queryTransformProperties);
		ProvisionSource(stringBuilder, Source.ItemsMatchingATagSourceGuid, LocStringId.Search_Source_Items_Matching_A_Tag_Description, Source.ItemsMatchingATagSourceName);
		ProvisionQueryTransform(stringBuilder, QueryRuleDatabaseManager.ItemsMatchingATagSourceQueryTransformId, Source.ItemsMatchingATagSourceGuid, ItemsMatchingATagQueryTransform, null);
		ProvisionSource(stringBuilder, Source.ItemsMatchingAContentTypeSourceGuid, LocStringId.Search_Source_Items_Matching_A_Content_Type_Description, Source.ItemsMatchingAContentTypeSourceName);
		ProvisionQueryTransform(stringBuilder, QueryRuleDatabaseManager.ItemsMatchingAContentTypeSourceQueryTransformId, Source.ItemsMatchingAContentTypeSourceGuid, ItemsMatchingAContentTypeQueryTransform, null);
		ProvisionSource(stringBuilder, Source.ItemsRelatedToCurrentUserSourceGuid, LocStringId.Search_Source_Items_Related_To_Current_User_Description, Source.ItemsRelatedToCurrentUserSourceName);
		ProvisionQueryTransform(stringBuilder, QueryRuleDatabaseManager.ItemsRelatedToCurrentUserQueryTransformId, Source.ItemsRelatedToCurrentUserSourceGuid, ItemsRelatedToCurrentUserQueryTransform, queryTransformProperties);
		ProvisionStatementForQueryParameters(stringBuilder, "487477CC-E580-40B1-A057-0FE89DF972B8", QueryRuleDatabaseManager.ItemsRelatedToCurrentUserQueryTransformId, "User");
		ProvisionSource(stringBuilder, Source.RecommendedItemsSourceGuid, LocStringId.Search_Source_Recommended_Items_Description, Source.RecommendedItemsSourceName);
		ProvisionQueryTransform(stringBuilder, QueryRuleDatabaseManager.RecommendedItemsQueryTransformId, Source.RecommendedItemsSourceGuid, RecommendedItemsQueryTransform, queryTransformProperties2);
		ProvisionSource(stringBuilder, Source.ItemsWithSameKeywordSourceGuid, LocStringId.Search_Source_Items_With_Same_Keyword_Description, Source.ItemsWithSameKeywordSourceName);
		ProvisionQueryTransform(stringBuilder, QueryRuleDatabaseManager.ItemsWithSameKeywordsSourceQueryTransformId, Source.ItemsWithSameKeywordSourceGuid, ItemsWithSameKeywordAsThisItemQueryTransform, null);
		ProvisionStatementForQueryParameters(stringBuilder, "487477CC-E580-40B1-A057-0FE89DF972B8", QueryRuleDatabaseManager.ItemsWithSameKeywordsSourceQueryTransformId, "ListItem.Keyphrases");
		ProvisionStatementForQueryParameters(stringBuilder, "487477CC-E580-40B1-A057-0FE89DF972B8", QueryRuleDatabaseManager.ItemsWithSameKeywordsSourceQueryTransformId, "ListItem.QuotedUrl");
		ProvisionSource(stringBuilder, Source.PopularItemsSourceGuid, LocStringId.Search_Source_Popular_Description, Source.PopularItemsSourceName);
		ProvisionQueryTransform(stringBuilder, QueryRuleDatabaseManager.PopularItemsSourceQueryTransformId, Source.PopularItemsSourceGuid, PopularItemsQueryTransform, properties);
		ProvisionSource(stringBuilder, Source.PicturesSourceGuid, LocStringId.Search_Source_Pictures_Description, Source.PicturesSourceName);
		ProvisionQueryTransform(stringBuilder, QueryRuleDatabaseManager.PictureItemsSourceQueryTransformId, Source.PicturesSourceGuid, PicturesQueryTransform, null);
		ProvisionSource(stringBuilder, Source.PagesSourceGuid, LocStringId.Search_Source_Pages_Description, Source.PagesSourceName);
		ProvisionQueryTransform(stringBuilder, QueryRuleDatabaseManager.PagesItemsSourceQueryTransformId, Source.PagesSourceGuid, PagesQueryTransform, null);
		ProvisionSource(stringBuilder, Source.DocumentsSourceGuid, LocStringId.Search_Source_Documents_Description, Source.DocumentsSourceName);
		ProvisionQueryTransform(stringBuilder, QueryRuleDatabaseManager.DocumentItemsSourceQueryTransformId, Source.DocumentsSourceGuid, DocumentsQueryTransform, queryTransformProperties);
		ProvisionSource(stringBuilder, Source.WikiSourceGuid, LocStringId.Search_Source_Wiki_Description, Source.WikiSourceName);
		ProvisionQueryTransform(stringBuilder, QueryRuleDatabaseManager.WikiItemsSourceQueryTransformId, Source.WikiSourceGuid, WikiQueryTransform, null);
		ProvisionStatementForModifiedQueryParameters(stringBuilder, "487477CC-E580-40B1-A057-0FE89DF972B8");
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string UpgradeEditorialControlVersion1()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.RecentlyChangedItemsSourceGuid,
			RecentlyChangedItemsQueryTransform,
			Source.RecentlyChangedItemsSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.ItemsMatchingATagSourceGuid,
			ItemsMatchingATagQueryTransform,
			Source.ItemsMatchingATagSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.ItemsMatchingAContentTypeSourceGuid,
			ItemsMatchingAContentTypeQueryTransform,
			Source.ItemsMatchingAContentTypeSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.ItemsRelatedToCurrentUserSourceGuid,
			ItemsRelatedToCurrentUserQueryTransform,
			Source.ItemsRelatedToCurrentUserSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.RecommendedItemsSourceGuid,
			RecommendedItemsQueryTransform,
			Source.RecommendedItemsSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.ItemsWithSameKeywordSourceGuid,
			ItemsWithSameKeywordAsThisItemQueryTransform,
			Source.ItemsWithSameKeywordSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.PopularItemsSourceGuid,
			PopularItemsQueryTransform,
			Source.PopularItemsSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.PicturesSourceGuid,
			PicturesQueryTransform,
			Source.PicturesSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.PagesSourceGuid,
			PagesQueryTransform,
			Source.PagesSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.DocumentsSourceGuid,
			DocumentsQueryTransform,
			Source.DocumentsSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.WikiSourceGuid,
			WikiQueryTransform,
			Source.WikiSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, insertQTStatementPrefix, new object[1] { QueryRuleDatabaseManager.QueryTransformForRecommendationsFillInId }));
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.QueryTransformForRecommendationsFillInId, QueryRuleDatabaseManager.RecommendedForResultBlockId, QueryTransformParentType.Action, Source.RecommendedItemsSourceGuid, 0, "{searchTerms}", null, null);
		stringBuilder.AppendLine(insertQTStatementSuffix);
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, resultActionUpgraderTemplate, new object[3]
		{
			QueryRuleDatabaseManager.RecommendedForResultBlockId,
			QueryRuleDatabaseManager.QueryTransformForRecommendationsFillInId,
			QueryRuleDatabaseManager.RecommendedForResultBlockId
		}));
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string UpgradeEditorialControlVersion2()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.PagesSourceGuid,
			PagesQueryTransform,
			Source.PagesSourceGuid
		}));
		string format = "IF EXISTS (SELECT * FROM dbo.MSSSources WHERE Id = '{0}')\r\n                  BEGIN\r\n                    UPDATE dbo.MSSSources SET Name = '{1}', Description = '{2}'\r\n                    WHERE Id = '{0}'\r\n                  END";
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, format, new object[3]
		{
			Source.PagesSourceGuid,
			Source.PagesSourceName,
			SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetString(LocStringId.Search_Source_Pages_Description))
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.ItemsMatchingAContentTypeSourceGuid,
			ItemsMatchingAContentTypeQueryTransform,
			Source.ItemsMatchingAContentTypeSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.ItemsWithSameKeywordSourceGuid,
			ItemsWithSameKeywordAsThisItemQueryTransform,
			Source.ItemsWithSameKeywordSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.RecentlyChangedItemsSourceGuid,
			RecentlyChangedItemsQueryTransform,
			Source.RecentlyChangedItemsSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.ItemsMatchingATagSourceGuid,
			ItemsMatchingATagQueryTransform,
			Source.ItemsMatchingATagSourceGuid
		}));
		string format2 = "IF EXISTS (SELECT * FROM dbo.MSSQueryActions WHERE Id = '{0}')\r\n                  BEGIN\r\n                    UPDATE dbo.MSSQueryActions SET ResultTableType = 'RelevantResults'\r\n                    WHERE Id = '{0}'\r\n                  END";
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, format2, new object[1] { QueryRuleDatabaseManager.RecommendedForResultBlockId }));
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string UpgradeEditorialControlVersion3()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.ItemsWithSameKeywordSourceGuid,
			ItemsWithSameKeywordAsThisItemQueryTransform,
			Source.ItemsWithSameKeywordSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.RecentlyChangedItemsSourceGuid,
			RecentlyChangedItemsQueryTransform,
			Source.RecentlyChangedItemsSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.RecommendedItemsSourceGuid,
			RecommendedItemsQueryTransform,
			Source.RecommendedItemsSourceGuid
		}));
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string UpgradeEditorialControlVersion4()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForQueryPropertyExpression(stringBuilder, QueryRuleDatabaseManager.FillInQueryPropertyExpressionId, QueryRuleDatabaseManager.QueryTransformForRecommendationsFillInId, "SourceId", "ConversionFunctions.ToGuid(RecsSourceId)", new Dictionary<string, string> { 
		{
			"RecsSourceId",
			typeof(string).ToString()
		} }, 0);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string UpgradeItemsWithSameKeywordResultSource()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.ItemsWithSameKeywordSourceGuid,
			ItemsWithSameKeywordAsThisItemQueryTransform,
			Source.ItemsWithSameKeywordSourceGuid
		}));
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string UpgradeQueryTemplateParameters()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForQueryParameters(stringBuilder, "487477CC-E580-40B1-A057-0FE89DF972B8", QueryRuleDatabaseManager.ItemsWithSameKeywordsSourceQueryTransformId, "ListItem.Keyphrases");
		ProvisionStatementForQueryParameters(stringBuilder, "487477CC-E580-40B1-A057-0FE89DF972B8", QueryRuleDatabaseManager.ItemsWithSameKeywordsSourceQueryTransformId, "ListItem.QuotedUrl");
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string UpgradeEditorialControlVersion5()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.RecommendedItemsSourceGuid,
			RecommendedItemsQueryTransform,
			Source.RecommendedItemsSourceGuid
		}));
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, queryRuleNameUpgraderTemplate, new object[3]
		{
			QueryRuleDatabaseManager.RecommendedForQueryRuleId,
			SqlValue(LocStringId.QueryRule_Recommendedfor_RecommendationSource),
			QueryRuleDatabaseManager.RecommendedForQueryRuleId
		}));
		QueryTransformProperties properties = CreatePopularItemsProperties();
		string text = QueryTransform.SeralizeQueryProperties(properties);
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtPropertiesUpgraderTemplate, new object[3]
		{
			Source.PopularItemsSourceGuid,
			text,
			Source.PopularItemsSourceGuid
		}));
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string UpgradeQueryTemplateParametersVersion2()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForQueryParameters(stringBuilder, "487477CC-E580-40B1-A057-0FE89DF972B8", QueryRuleDatabaseManager.ItemsRelatedToCurrentUserQueryTransformId, "User");
		ProvisionStatementForModifiedQueryParameters(stringBuilder, "487477CC-E580-40B1-A057-0FE89DF972B8");
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string UpgradeEditorialControlVersion6()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string format = "IF EXISTS (SELECT * FROM dbo.MSSQueryTransforms WHERE Id = '{0}')\r\n                  BEGIN\r\n                    UPDATE dbo.MSSQueryTransforms SET QueryTemplate = NULL\r\n                    WHERE Id = '{0}'\r\n                  END";
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, format, new object[1] { QueryRuleDatabaseManager.QueryTransformForRecommendationsFillInId }));
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string UpgradeEditorialControlVersion7()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, qtUpgraderTemplate, new object[3]
		{
			Source.PopularItemsSourceGuid,
			PopularItemsQueryTransform,
			Source.PopularItemsSourceGuid
		}));
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	private static void ProvisionSource(StringBuilder script, string id, LocStringId description, string name)
	{
		ProvisionStatementForSource(script, id, active: true, description, name, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderId, "487477CC-E580-40B1-A057-0FE89DF972B8", Source.DefaultConnectionTimeout, Source.DefaultMaximumResponseLength);
	}

	private static void ProvisionQueryTransform(StringBuilder script, string id, string queryActionId, string queryTemplate, QueryTransformProperties properties)
	{
		ProvisionStatementForQueryTransform(script, id, queryActionId, QueryTransformParentType.Source, null, 0, queryTemplate, null, properties);
	}

	internal static string GetReportsAndDataProvisioningScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForSource(stringBuilder, Source.LocalSharePointReportsAndDataSourceGuid, active: true, LocStringId.Search_Federation_Source_LocalReportsAndData_Description, Source.LocalSharePointReportsAndDataSourceName, Microsoft.Office.Server.Search.Administration.Query.SearchProvider.LocalSharePointProviderId, "487477CC-E580-40B1-A057-0FE89DF972B8", Source.DefaultConnectionTimeout, Source.DefaultMaximumResponseLength);
		ProvisionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.ReportsAndDataSourceQueryTransformId, Source.LocalSharePointReportsAndDataSourceGuid, QueryTransformParentType.Source, null, 0, "{?{searchTerms} (fileextension=xlsx OR fileextension=xls OR fileextension=xlsb OR fileextension=xlsm OR fileextension=odc OR fileextension=rdl OR IsReport=1 OR IsData=1)}", null, null);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	private static string ProvisionStatementForResultTypes(int internalCompactId, int rulePriority, string internalID, LocStringId name, PropertyRuleCollection rules, string displayProperties, string displayTemplateUrl, string sourceID, string ownerId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("DELETE [dbo].[MSSResultItemTypes] WHERE [ID] = " + SqlValue(internalCompactId));
		stringBuilder.AppendLine("DELETE [dbo].[MSSResultItemTypes] WHERE [InternalID] = " + SqlValue(internalID));
		stringBuilder.Append("INSERT INTO [dbo].[MSSResultItemTypes] (\r\n                                    [ID],\r\n                                    [InternalID], \r\n                                    [Name], \r\n                                    [OwnerID],\r\n                                    [Rules], \r\n                                    [RulePriority], \r\n                                    [DisplayProperties], \r\n                                    [BuiltIn], \r\n                                    [SourceID], \r\n                                    [LastModifiedDate],\r\n                                    [OptimizeForFrequentUse],\r\n                                    [DisplayTemplateUrl]\r\n                                )\r\n                                VALUES (");
		stringBuilder.Append(string.Join(" ,", SqlValue(internalCompactId), SqlValue(internalID), SqlValue(name), SqlValue(ownerId), SqlValue(rules.ToXml()), SqlValue(rulePriority), SqlValue(displayProperties), SqlValue(1), SqlValue(sourceID), "GETUTCDATE()", SqlValue(1), SqlValue(displayTemplateUrl)));
		stringBuilder.AppendLine(")");
		return stringBuilder.ToString();
	}

	private static string GetQueryActionResultTitleResourceStringProvisioningScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string format = "  UPDATE dbo.MSSQueryActions SET ResultTitleResourceStringName = N'{0}', ResultTitle = NULL WHERE Id = N'{1}' AND ResultTitleResourceStringName IS NULL";
		stringBuilder.Append(string.Format(format, LocStringId.PeopleNameResultTitle.ToString(), QueryRuleDatabaseManager.PeopleNameResultBlockId));
		stringBuilder.Append(string.Format(format, LocStringId.PeopleNameResultTitle.ToString(), QueryRuleDatabaseManager.PeopleNamePeopleSourceResultBlockId));
		stringBuilder.Append(string.Format(format, LocStringId.DocumentByPeopleResultTitle.ToString(), QueryRuleDatabaseManager.DocumentsByPeopleResultBlockId));
		stringBuilder.Append(string.Format(format, LocStringId.SitesResultTitle.ToString(), QueryRuleDatabaseManager.SiteResultBlockId));
		stringBuilder.Append(string.Format(format, LocStringId.WordResultTitle.ToString(), QueryRuleDatabaseManager.WordResultBlockId));
		stringBuilder.Append(string.Format(format, LocStringId.PowerPointResultTitle.ToString(), QueryRuleDatabaseManager.PowerPointResultBlockId));
		stringBuilder.Append(string.Format(format, LocStringId.ExcelResultTitle.ToString(), QueryRuleDatabaseManager.ExcelResultBlockId));
		stringBuilder.Append(string.Format(format, LocStringId.LocationResultTitle.ToString(), QueryRuleDatabaseManager.LocationOrganicResultBlockId));
		stringBuilder.Append(string.Format(format, LocStringId.LocationResultTitle.ToString(), QueryRuleDatabaseManager.LocationPeopleResultBlockId));
		stringBuilder.Append(string.Format(format, LocStringId.PhoneNumberResultTitle.ToString(), QueryRuleDatabaseManager.PhoneNumberOrganicResultBlockId));
		stringBuilder.Append(string.Format(format, LocStringId.PhoneNumberResultTitle.ToString(), QueryRuleDatabaseManager.PhoneNumberPeopleResultBlockId));
		stringBuilder.Append(string.Format(format, LocStringId.PeopleExpertiseResultTitle.ToString(), QueryRuleDatabaseManager.PeopleExpertisePeopleSourceResultBlockId));
		stringBuilder.Append(string.Format(format, LocStringId.PopularSearchResultTitle.ToString(), QueryRuleDatabaseManager.PopularPeopleSearchResultBlockId));
		return stringBuilder.ToString();
	}

	internal static string GetScriptForUpdatingOrderOfSitePropertyQueryCondition()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ProvisionStatementForQueryCondition(stringBuilder, QueryRuleDatabaseManager.SiteQueryConditionPropertyId, QueryRuleDatabaseManager.SiteQueryRuleId, 3, 2, 1, 1, createdWithSimpleUI: false, null, "ResultItemType", "A61ABC7C-1CF5-49FB-8865-1F14DC0D8612", 1.0, null, null, null);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string UpdatePeopleNameQueryRuleInPeopleSource()
	{
		StringBuilder stringBuilder = new StringBuilder();
		DeletionStatementForQueryTransform(stringBuilder, QueryRuleDatabaseManager.PeopleNamePeopleSourceQueryTransformId);
		DeletionStatementForResultBlockAction(stringBuilder, QueryRuleDatabaseManager.PeopleNamePeopleSourceResultBlockId);
		stringBuilder.AppendLine("GO");
		return stringBuilder.ToString();
	}

	internal static string UpdateResultSourceDescriptions()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string format = "  UPDATE dbo.MSSSources SET Description = {0} WHERE Id = N'{1}'";
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Source_Documents_Description), Source.DocumentsSourceGuid));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Source_RecentlyChangedItems_Description), Source.RecentlyChangedItemsSourceGuid));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Source_Items_Matching_A_Tag_Description), Source.ItemsMatchingATagSourceGuid));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Source_Items_Matching_A_Content_Type_Description), Source.ItemsMatchingAContentTypeSourceGuid));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Source_Items_Related_To_Current_User_Description), Source.ItemsRelatedToCurrentUserSourceGuid));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Source_Recommended_Items_Description), Source.RecommendedItemsSourceGuid));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Source_Items_With_Same_Keyword_Description), Source.ItemsWithSameKeywordSourceGuid));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Source_Popular_Description), Source.PopularItemsSourceGuid));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Source_Pictures_Description), Source.PicturesSourceGuid));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Source_Pages_Description), Source.PagesSourceGuid));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Source_Wiki_Description), Source.WikiSourceGuid));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Source_Conversations_Description), Source.ConversationsSourceGuid));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Federation_Source_LocalReportsAndData_Description), Source.LocalSharePointReportsAndDataSourceGuid));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Federation_Source_LocalSharePoint_Description), "8413CD39-2156-4E00-B54D-11EFD9ABDB89"));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Federation_Source_LocalPeople_Description), "B09A7990-05EA-4AF9-81EF-EDFAB16C4E31"));
		stringBuilder.Append(string.Format(format, SqlValue(LocStringId.Search_Federation_Source_LocalVideo_Description), "78B793CE-7956-4669-AA3B-451FC5DEFEBF"));
		return stringBuilder.ToString();
	}

	internal static string GetInvariantPeopleScopeProvisioningScript()
	{
		string sanitizedStringForSql = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetInvariantCultureString(LocStringId.PeopleSearch_Scope));
		return "IF ((SELECT COUNT(*) FROM dbo.MSSScopes WHERE Name = '" + sanitizedStringForSql + "') = 0)BEGIN      DECLARE @id int, @id2 int      EXEC dbo.proc_MSS_AddScope N'" + sanitizedStringForSql + "', N'" + SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetInvariantCultureString(LocStringId.Search_DatabaseManage_SearchForPeople)) + "', N'shared', 1, N'peopleresults.aspx', 1, N'system', @id OUTPUT      EXEC dbo.proc_MSS_AddScopeRule @id, 0, 2, 0, 261, N'urn:content-class:SPSPeople', N'system', @id2 OUTPUT  END\r\nGO";
	}

	internal static string ExpandSettingNameColumnSizeInThrottlingRulesTable()
	{
		return "BEGIN\r\nALTER TABLE dbo.MSSQueryThrottlingSettings DROP CONSTRAINT PK_MSSQueryThrottlingSettings\r\nALTER TABLE dbo.MSSQueryThrottlingSettings ALTER COLUMN SettingName nvarchar(440) NOT NULL\r\nALTER TABLE dbo.MSSQueryThrottlingSettings ADD CONSTRAINT PK_MSSQueryThrottlingSettings PRIMARY KEY CLUSTERED (TenantId,SettingName,IsDeleted) ON [PRIMARY]\r\nEND\r\nGO";
	}
}
