using System;
using Microsoft.Office.Server.Search.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal static class QueryPipelineConstants
{
	public const string CorrelationIdFieldName = "CorrelationId";

	public const string QueryIdFieldName = "Id";

	public const string SourceIdFieldName = "SourceId";

	public const string ResultTypeIdFieldName = "ResultTypeId";

	public const string ResultTypeIdListFieldName = "ResultTypeIdList";

	public const string HitHighlightedPropertiesFieldName = "HitHighlightedProperties";

	public const string EnableOrderingHitHighlightedPropertyFieldName = "EnableOrderingHitHighlightedProperty";

	public const string HitHighlightedMultivaluePropertyLimitFieldName = "HitHighlightedMultivaluePropertyLimit";

	public const string BoundVariableNameForQuery = "Query";

	public const string AnnotationAttributeNameForDictionaryId = "DID";

	public const string AnnotationAttributeNameForMatchValue = "altname";

	public const int MaxNumberOfQueriesToInterleaveDefault = 5;

	public const string MaxNumberOfQueriesToInterleavePropertyName = "MaxNumberOfQueriesToInterleave";

	public const bool EnableHighConfidenceModeDefault = true;

	public const string EnableHighConfidenceModePropertyName = "EnableHighConfidenceMode";

	public const int HighConfidenceSplitDefault = 50;

	public const string HighConfidenceSplitPropertyName = "HighConfidenceSplit";

	public const bool EnableInterleavingDefault = true;

	public const string EnableInterleavingPropertyName = "EnableInterleaving";

	public const bool EnableQueryRules = true;

	public const string EnableQueryRulesPropertyName = "EnableQueryRules";

	public const string EnableResultBlocksOnAllPagesPropertyName = "EnableResultBlocksOnAllPages";

	public const string EnableResultBlocksOnRefinementPropertyName = "EnableResultBlocksOnRefinement";

	public const bool ProcessBestBetsDefault = true;

	public const string ProcessBestBetsPropertyName = "ProcessBestBets";

	public const bool ProcessPersonalFavoritesDefault = true;

	public const string ProcessPersonalFavoritesPropertyName = "ProcessPersonalFavorites";

	public const int RowLimitInterleavedDefault = 2;

	public const string RowLimitInterleavedPropertyName = "RowLimitInterleaved";

	public const string AllowPartialResultsPropertyName = "AllowPartialResults";

	public const string InterleavedResultsTableName = "InterleavedResults";

	public const string InterleavedResultsQueryIdColumnName = "QueryId";

	public const string InterleavedResultsQueryIdColumnType = "System.String";

	public const string InterleavedResultsTableTypeColumnName = "ResultsTableType";

	public const string InterleavedResultsTableTypeColumnType = "System.String";

	public const string InterleavedResultsIncludeAllRecordsColumnName = "IncludeAllRecords";

	public const string InterleavedResultsIncludeAllRecordsColumnType = "System.Boolean";

	public const string InterleavedResultsStartRecordColumnName = "StartRecord";

	public const string InterleavedResultsStartRecordColumnType = "System.Int32";

	public const string InterleavedResultsNumRecordsColumnName = "NumberOfRecords";

	public const string InterleavedResultsNumRecordsColumnType = "System.Int32";

	public const string InterleavedResultsIsFirstBlockInSubstrateColumnName = "IsFirstBlockInSubstrate";

	public const string InterleavedResultsIsFirstBlockInSubstrateColumnType = "System.Boolean";

	public const string InterleavedResultsIsLastBlockInSubstrateColumnName = "IsLastBlockInSubstrate";

	public const string InterleavedResultsIsLastBlockInSubstrateColumnType = "System.Boolean";

	public const string InterleavedResultsMeanProbClickColumnName = "MeanProbClick";

	public const string InterleavedResultsMeanProbClickColumnType = "System.Double";

	public const string InterleavedResultsBlockSlotColumnName = "BlockSlot";

	public const string InterleavedResultsBlockSlotColumnType = "System.String";

	public const string BestBetQueryId = "BestBet Query";

	public const string SqlExecutionTimeMs = "SqlExecutionTimeMs";

	public const string EvaluationResultsTableName = "EvaluationResults";

	public const string EvaluationQueryId = "Evaluation Results";

	public const string PersonalFavoriteQueryId = "PersonalFavorite Query";

	public const string AcronymDefinitionQueryId = "AcronymDefinition Query";

	public const string IsExternalSource = "IsExternalSource";

	public const string ExtNovelDupeName = "ExtNovelDupe";

	public const string BlockRankLog = "BlockRankLog";

	public const string BlockDedupeMode = "BlockDedupeMode";

	public const string GenerateBlockRankLog = "GenerateBlockRankLog";

	public const string EnableResultTableStackingPropertyName = "EnableStacking";

	public const bool EnableResultTableStackingDefault = false;

	public const string StackedResultsTableName = "StackedResults";

	public const string RestrictToGroupsPropertyName = "RestrictToGroups";

	public const string WasGroupRestrictedPropertyName = "WasGroupRestricted";

	public const string IsPartialPropertyName = "IsPartial";

	public const string MultiGeoSearchStatusPropertyName = "MultiGeoSearchStatus";

	public const string HasParseExceptionPropertyName = "HasParseException";

	public const string WordBreakerLanguageName = "WordBreakerLanguage";

	public const string IsMissingUnifiedGroupsPropertyName = "IsMissingUnifiedGroups";

	public const string EnableCustomResultTableTypesPropertyName = "EnableCustomTableTypes";

	public const bool EnableCustomResultTableTypesDefault = false;

	public const string PropertiesContractVersionPropertyName = "PropertiesContractVersion";

	public const string IsFirstBlockInSubstratePropertyName = "IsFirstBlockInSubstrate";

	public const bool IsFirstBlockInSubstrateDefault = false;

	public const string IsLastBlockInSubstratePropertyName = "IsLastBlockInSubstrate";

	public const bool IsLastBlockInSubstrateDefault = false;

	public const string IsPinnedResultBlockPropertyName = "IsPinnedResultBlock";

	public const bool IsPinnedResultBlockDefault = false;

	public const string CategoryIdPropertyName1 = "Term.Id";

	public const string CategoryIdPropertyName2 = "TermId";

	public const string TermSetIdPropertyName1 = "TermSet.Id";

	public const string TermSetIdPropertyName2 = "TermSetId";

	public const string UserSegmentTermsPropertyName = "UserSegmentTerms";

	public const string DefaultGroupTemplateURL = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Group_Default.js";

	public const string DefaultItemTemplateURL = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js";

	public const string BestBetItemTemplateURL = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_BestBet.js";

	public const string PersonalResultItemTemplateURL = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_PersonalFavorite.js";

	public const string PSF_QueryRuleConditionMatchingCategoryName = "QueryRuleConditionMatching";

	public const string PSF_QueryTransformerCategoryName = "QueryTransformer";

	public const string PSF_QueryRouterCategoryName = "QueryRouter";

	public const string PSF_ResultsMixerCategoryName = "ResultsMixer";

	public const string PSF_LayoutsSelectorCategoryName = "LayoutsSelector";

	public const string PSF_QueryLoggingCategoryName = "QueryLogging";

	public const string IL_IndexLookupPreProcessingCategoryName = "IndexLookupPreProcessing";

	public const string IL_CustomSecurityTrimmingPreCategoryName = "CustomSecurityTrimmingPre";

	public const string IL_SecurityPreProcessingCategoryName = "SecurityPreProcessing";

	public const string IL_PeopleExpertiseCategoryName = "PeopleExpertise";

	public const string IL_ResultsRetrievalCategoryName = "ResultsRetrieval";

	public const string IL_ResultTypeCalculationCategoryName = "ResultTypeCalculation";

	public const string IL_RefinementPostProcessingCategoryName = "RefinementPostProcessing";

	public const string IL_SafeForAnonymousPostProcessingCategoryName = "SafeForAnonymousPostProcessing";

	public const string IL_TenantIndexSystemMappingCategoryName = "TenantIndexSystemMapping";

	public const string PE_ParsingCategoryName = "Parsing";

	public const string PP_CustomSecurityTrimmingPostCategoryName = "CustomSecurityTrimmingPost";

	public const string PP_SummarizerCategoryName = "SummaryGeneration";

	public const string PP_PeoplePostProcessingCategoryName = "PeoplePostProcessing";

	public const string PP_DeepLinksTrimmingCategoryName = "DeepLinksTrimming";

	public const string PPP_PeoplePreProcessingCategoryName = "PeoplePreProcessing";

	public const string RECS_RecommendationsSecurityTrimmingCategoryName = "RecommendationsSecurityTrimming";

	public const string ExecuteFlowDelegateTimeProperty = "ExecuteFlowMs";

	public const int ExecuteFlowDelegateOverheadThreshold = 300;

	public const string SourceIdPropertyName = "SourceId";

	public const string OverrideExpandedTokensPropertyName = "OverrideExpandedTokens";

	public const string DebugModePropertyName = "DebugMode";

	public const string SpSiteUrlPropertyName = "SPSiteURL";

	public static readonly Guid BestBetsSourceId = new Guid("88279E87-6B55-4CD7-99A3-2CC5CC2E4924");

	internal static readonly Guid ExtendedBestBetSourceKillswitch = new Guid("7094BB4C-C0EE-41C1-B1C7-C8FC3DA6AC05");

	public static Guid PersonalFavoriteQueryRuleId = new Guid("563B0322-36AF-4BCD-A400-00E5E81E0B31");

	public static readonly Version PropertiesContractVersionDefault = SPSearchUtility.O15ContractVersion;
}
