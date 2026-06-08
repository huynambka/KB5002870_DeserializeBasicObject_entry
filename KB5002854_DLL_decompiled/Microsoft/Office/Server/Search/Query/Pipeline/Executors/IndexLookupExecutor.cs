using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.Operators.Security;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.BuiltIn.Basic;
using Microsoft.Ceres.Evaluation.Operators.Core;
using Microsoft.Ceres.Evaluation.Operators.Executor;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing.Executor;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.DataLossPrevention.Query;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Ims.Security;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.SS14ImsLookup;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal class IndexLookupExecutor : QueryPipelineFlowExecutor
{
	private class AlternateAccessMapper
	{
		private ZoneBasedUriLookup _AlternateUriLookup = new ZoneBasedUriLookup(null, null);

		internal IField HandleResultTranslation(IField mappingField, int urlZone, string fieldName)
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			IStringField val = (IStringField)(object)((mappingField is IStringField) ? mappingField : null);
			ITextualField val2 = (ITextualField)(object)((mappingField is ITextualField) ? mappingField : null);
			IUpdateableField val3 = (IUpdateableField)(object)((mappingField is IUpdateableField) ? mappingField : null);
			bool escape = string.Compare(fieldName, "ServerRedirectedURL", StringComparison.Ordinal) == 0 || string.Compare(fieldName, "ServerRedirectedEmbedURL", StringComparison.Ordinal) == 0 || string.Compare(fieldName, "ServerRedirectedPreviewURL", StringComparison.Ordinal) == 0;
			if (val != null)
			{
				((IUpdateableStringField)val3).StringValue = _AlternateUriLookup.LookupAlternateUri(val.StringValue, GetUrlZone(urlZone), escape);
			}
			else if (val2 != null)
			{
				((IUpdateableTextualField)val3).ResetFieldAndAnnotations(_AlternateUriLookup.LookupAlternateUri(((object)val2).ToString(), GetUrlZone(urlZone), escape));
			}
			return (IField)(object)val3;
		}

		private SPUrlZone GetUrlZone(int urlZone)
		{
			Enum.IsDefined(typeof(SPUrlZone), urlZone);
			return (SPUrlZone)urlZone;
		}

		public void UpdateMapper(IDictionary<string, string> urlMapping, IDictionary<string, string> reverseUrlMapping)
		{
			_AlternateUriLookup = new ZoneBasedUriLookup(urlMapping, reverseUrlMapping);
		}

		internal void ProcessResultField(ManagedPropertyInfo property, IField mappingField, int urlZone, string fieldName)
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			if (ShouldProcessProperty(property))
			{
				IStringField val = (IStringField)(object)((mappingField is IStringField) ? mappingField : null);
				ITextualField val2 = (ITextualField)(object)((mappingField is ITextualField) ? mappingField : null);
				IUpdateableField val3 = (IUpdateableField)(object)((mappingField is IUpdateableField) ? mappingField : null);
				bool escape = string.Compare(fieldName, "ServerRedirectedURL", StringComparison.Ordinal) == 0 || string.Compare(fieldName, "ServerRedirectedEmbedURL", StringComparison.Ordinal) == 0 || string.Compare(fieldName, "ServerRedirectedPreviewURL", StringComparison.Ordinal) == 0;
				if (val != null)
				{
					((IUpdateableStringField)val3).StringValue = _AlternateUriLookup.LookupAlternateUri(val.StringValue, GetUrlZone(urlZone), escape);
				}
				else if (val2 != null)
				{
					((IUpdateableTextualField)val3).ResetFieldAndAnnotations(_AlternateUriLookup.LookupAlternateUri(((object)val2).ToString(), GetUrlZone(urlZone), escape));
				}
			}
		}

		private static bool ShouldProcessProperty(ManagedPropertyInfo managedProperty)
		{
			return managedProperty?.UseAamMapping ?? false;
		}
	}

	private class ResultUrlIdnToUnicodeConverter
	{
		private readonly IdnMapping idnMapping;

		internal ResultUrlIdnToUnicodeConverter()
		{
			idnMapping = new IdnMapping();
		}

		internal void ProcessResultField(ManagedPropertyInfo property, IField field, string fieldName)
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			if (!ShouldProcessProperty(property))
			{
				return;
			}
			IStringField val = (IStringField)(object)((field is IStringField) ? field : null);
			ITextualField val2 = (ITextualField)(object)((field is ITextualField) ? field : null);
			IUpdateableField val3 = (IUpdateableField)(object)((field is IUpdateableField) ? field : null);
			bool uriEscaping = string.Compare(fieldName, "ServerRedirectedURL", StringComparison.Ordinal) == 0 || string.Compare(fieldName, "ServerRedirectedEmbedURL", StringComparison.Ordinal) == 0 || string.Compare(fieldName, "ServerRedirectedPreviewURL", StringComparison.Ordinal) == 0;
			if (val3 != null)
			{
				if (val != null)
				{
					((IUpdateableStringField)val3).StringValue = ConvertUrlHostToUnicode(val.StringValue, uriEscaping, property.SpSiteUrl);
				}
				else if (val2 != null)
				{
					((IUpdateableTextualField)val3).ResetFieldAndAnnotations(ConvertUrlHostToUnicode(((object)val2).ToString(), uriEscaping, property.SpSiteUrl));
				}
			}
		}

		private static bool ShouldProcessProperty(ManagedPropertyInfo managedProperty)
		{
			if (managedProperty != null)
			{
				if (!managedProperty.UrlNormalization && !managedProperty.UseAamMapping)
				{
					return managedProperty.SpSiteUrl;
				}
				return true;
			}
			return false;
		}

		private string ConvertUrlHostToUnicode(string input, bool uriEscaping, bool removeAppendedSlash)
		{
			if (input == null)
			{
				return input;
			}
			try
			{
				Uri uri = new Uri(input);
				string text = (uriEscaping ? uri.GetComponents(UriComponents.Host, UriFormat.UriEscaped) : uri.GetComponents(UriComponents.Host, UriFormat.SafeUnescaped));
				string unicode = idnMapping.GetUnicode(text);
				string text2 = (uriEscaping ? uri.GetComponents(UriComponents.Scheme, UriFormat.UriEscaped) : uri.GetComponents(UriComponents.Scheme, UriFormat.SafeUnescaped));
				if (text.Equals(unicode, StringComparison.OrdinalIgnoreCase))
				{
					return (removeAppendedSlash && (text2.Equals(Uri.UriSchemeHttp) || text2.Equals(Uri.UriSchemeHttps))) ? input.TrimEnd('/') : input;
				}
				string path = (uriEscaping ? uri.GetComponents(UriComponents.Path, UriFormat.UriEscaped) : uri.GetComponents(UriComponents.Path, UriFormat.SafeUnescaped));
				string query = (uriEscaping ? uri.GetComponents(UriComponents.Query, UriFormat.UriEscaped) : uri.GetComponents(UriComponents.Query, UriFormat.SafeUnescaped));
				string fragment = (uriEscaping ? uri.GetComponents(UriComponents.Fragment, UriFormat.UriEscaped) : uri.GetComponents(UriComponents.Fragment, UriFormat.SafeUnescaped));
				UriBuilder uriBuilder = new UriBuilder(uri);
				uriBuilder.Scheme = text2;
				uriBuilder.Host = unicode;
				uriBuilder.Path = path;
				uriBuilder.Query = query;
				uriBuilder.Fragment = fragment;
				UriBuilder uriBuilder2 = uriBuilder;
				return uriBuilder2.Uri.ToString().TrimEnd('/');
			}
			catch (ArgumentException)
			{
				return input;
			}
			catch (UriFormatException)
			{
				return input;
			}
		}
	}

	internal class ManagedPropertyInfo
	{
		internal bool UseAamMapping;

		internal bool UrlNormalization;

		internal bool SpSiteUrl;

		internal ManagedPropertyInfo(bool useAamMapping, bool urlNormalization, bool spSiteUrl)
		{
			UseAamMapping = useAamMapping;
			UrlNormalization = urlNormalization;
			SpSiteUrl = spSiteUrl;
		}
	}

	private const int DocumentSummaryRemoved = 0;

	private const int DocumentSummarySizeRemoved = 1;

	private const int DocumentSummaryAdded = 2;

	private const int DocumentSummarySizeAdded = 3;

	private const string HitHighlightedSummaryName = "HitHighlightedSummary";

	public const string SortListFieldName = "SortList";

	public const string TenantIdFieldName = "PartitionId";

	public const string CultureFieldName = "Culture";

	public const string UrlZoneFieldName = "UrlZone";

	public const string RealmBucketFieldName = "PropertyBag<Guid>.Realm";

	public const string RealmFieldName = "Realm";

	public const string BucketFieldName = "PropertyBag";

	public const string DocAclFieldName = "docacl";

	public const string DocAclHashFieldName = "docaclhash";

	public const string PolicyAclFieldName = "policyacl";

	public const string PolicyAcl2FieldName = "policyacl2";

	public const string ContentClassFieldName = "contentclass";

	public const string ClaimsIdentitiesFieldName = "ClaimsIdentities";

	public const string SourceIdFieldName = "SourceId";

	public const string TrimOffsetFieldName = "TrimOffset";

	public const string TrimHitsFieldName = "TrimHits";

	public const string TotalRowsExactMinimumFieldName = "TotalRowsExactMinimum";

	public const string RankingModelIdFieldName = "RankingModelId";

	public const string MetadataFieldName = "Metadata";

	public const string CollapseEstimateTotalFieldName = "CollapseEstimateTotal";

	public const string TimeoutFieldName = "Timeout";

	public const string IndexScopeFieldName = "IndexScope";

	public const string CollapseSpecificationFieldName = "CollapseSpecification";

	public const string CachePreWarmingFieldName = "CacheWarmup";

	public const string UserNameProperty = "UserName";

	public const string PropertyBagFieldName = "PropertyBag";

	public const string GenerationIdFieldName = "GenerationId";

	public const string DetectedLanguageRankingFieldName = "DetectedLanguageRanking";

	public const string RefinerOutputNameFieldName = "Name";

	public const string RefinerOutputEntryNameFieldName = "EntryName";

	public const string RefinerOutputEntryModifierFieldName = "EntryModifier";

	public const string RefinerOutputEntryCountFieldName = "EntryCount";

	public const string RefinerNameFieldName = "RefinerName";

	public const string RefinementNameFieldName = "RefinementName";

	public const string RefinementValueFieldName = "RefinementValue";

	public const string RefinementTokenFieldName = "RefinementToken";

	public const string RefinementCountFieldName = "RefinementCount";

	public const string SearchTermsFieldName = "SearchTerms";

	public const string QuerySuggestionFieldName = "QuerySuggestion";

	public const string AnchorTextCompleteFieldName = "AnchortextCompleteQueryProperty";

	public const string RecommendedforFieldName = "RecommendedforQueryProperty";

	public const string SecondLevelColleaguesFieldName = "SecondLevelColleaguesQueryProperty";

	public const string CurrentProfileIdFieldName = "PersonalizationData";

	public const string MetadataOutputLabel = "MetadataOutput";

	public const string MetadataOutputLabelForResultTypeCalculator = "MetadataOutputForResultTypeCalculator";

	public const string MetadataOutputLabelForRefiners = "MetadataOutputForRefiners";

	public const string MetadataOutputLabelForResultTableGenerator = "MetadataOutputForResultTableGenerator";

	public const string ResultOutputLabel = "HitsOutput";

	public const string RefinerOutputLabel = "RefinerOutput";

	public const string RefinerInputLabel = "RefinerInput";

	public const string DataMergerHitsInput = "DataMergerHitsInput";

	public const string DataMergerRefinersInput = "DataMergerRefinersInput";

	private const string DocumentSummarySizeFieldName = "DocumentSummarySize";

	private const string DocumentSummaryFieldName = "DocumentSummary";

	private const string ResultTableCollectionFieldName = "result";

	private const string SiteCollectionIdFieldName = "SiteId";

	private const string IndexSystemFieldName = "IndexSystem";

	private const string TotalHitsFieldName = "TotalHits";

	private const string TotalHitsIncludingDuplicatesFieldName = "TotalHitsIncludingDuplicates";

	private const string PathPropertyName = "Path";

	private const string OriginalPathPropertyname = "OriginalPath";

	private QueryRewriteOperator _QueryRewriteOperator;

	private DLPQuerySecurityOperator _DLPSecurityTrimmerOperator;

	private SiteGroupQueryTranslationOperator _SiteGroupQueryTranslationOperator;

	private DLPQuerySensitiveTypeTranslationOperator _DLPQuerySensitiveTypeTranslationOperator;

	private QueryParameterNormalizerOperator _QueryParameterNormalizerOperator;

	private AnchorTextQueryPropertiesOperator _AnchorTextQueryPropertiesOperator;

	private QueryScopeNormalizerOperator _QueryScopeNormalizerOperator;

	private AlternateAccessMapperOperator _QueryScopeMapperOperator;

	private URLNormalizationOperator _QueryURLNormalizationOperator;

	private RecommendationQueryPropertyOperator _RecommendationQueryPropertyOperator;

	private SecondLevelColleaguesQueryPropertyOperator _SecondLevelColleaguesQueryPropertyOperator;

	private QueryIndexTokenizerOperator _QueryIndexTokenizerOperator;

	private SecurityTrimmerPreOperator _SecurityTrimmerPreOperator;

	private ClaimsConverterOperator _ClaimsConverterOperator;

	private ClaimsHashingOperator _ClaimsHashingOperator;

	private SecurityPreFilterOperator _SecurityPreFilterOperator;

	private DomainPolicyPreFilterOperator _DomainPolicyPreFilterOperator;

	private DenyGuestPolicyPreFilterOperator _DenyGuestPolicyPreFilterOperator;

	private PeopleSearchPreFilterOperator _PeopleSearchPreFilterOperator;

	private PeopleExpertiseOperator _PeopleExpertiseOperator;

	private ResultTypeFieldsOperator _ResultTypeFieldsOperator;

	private PeopleUpnDocIdMappingOperator _PeopleUpnDocIdMappingOperator;

	private IndexLookupTemplateExpansionOperator _IndexLookupTemplateExpansionOperator;

	private MarsLookupOperator _MarsLookupOperator;

	private ResultTypeCalculatorOperator _ResultTypeCalculatorOperator;

	private ProducerOperatorExecutor<QueryRewriteOperator> _QueryRewriteExecutor;

	private ProducerOperatorExecutor<DLPQuerySecurityOperator> _DLPSecurityTrimmerExecutor;

	private ProducerOperatorExecutor<SiteGroupQueryTranslationOperator> _SiteGroupQueryTranslationExecutor;

	private ProducerOperatorExecutor<DLPQuerySensitiveTypeTranslationOperator> _DLPQuerySensitiveTypeTranslationExecutor;

	private ProducerOperatorExecutor<QueryParameterNormalizerOperator> _QueryParameterNormalizerExecutor;

	private ProducerOperatorExecutor<AnchorTextQueryPropertiesOperator> _AnchorTextQueryPropertiesExecutor;

	private ProducerOperatorExecutor<QueryScopeNormalizerOperator> _QueryScopeNormalizerExecutor;

	private ProducerOperatorExecutor<AlternateAccessMapperOperator> _QueryScopeMapperExecutor;

	private ProducerOperatorExecutor<URLNormalizationOperator> _QueryURLNormalizationExecutor;

	private ProducerOperatorExecutor<RecommendationQueryPropertyOperator> _RecommendationQueryPropertiesExecutor;

	private ProducerOperatorExecutor<SecondLevelColleaguesQueryPropertyOperator> _SecondLevelColleaguesQueryPropertiesExecutor;

	private ProducerOperatorExecutor<QueryIndexTokenizerOperator> _QueryIndexTokenizerExecutor;

	private ProducerOperatorExecutor<SecurityTrimmerPreOperator> _SecurityTrimmerPreExecutor;

	private ProducerOperatorExecutor<ClaimsConverterOperator> _ClaimsConverterExecutor;

	private ProducerOperatorExecutor<ClaimsHashingOperator> _ClaimsHashingExecutor;

	private ProducerOperatorExecutor<SecurityPreFilterOperator> _SecurityPreFilterExecutor;

	private ProducerOperatorExecutor<DomainPolicyPreFilterOperator> _DomainPolicyPreFilterExecutor;

	private ProducerOperatorExecutor<DenyGuestPolicyPreFilterOperator> _DenyGuestPolicyPreFilterExecutor;

	private ProducerOperatorExecutor<PeopleSearchPreFilterOperator> _PeopleSearchPreFilterExecutor;

	private ProducerOperatorExecutor<PeopleExpertiseOperator> _PeopleExpertiseExecutor;

	private ProducerOperatorExecutor<ResultTypeFieldsOperator> _ResultTypeFieldsExecutor;

	private ProducerOperatorExecutor<PeopleUpnDocIdMappingOperator> _PeopleUpnDocIdMappingExecutor;

	private ProducerOperatorExecutor<IndexLookupTemplateExpansionOperator> _indexLookupTemplateExpansionExecutor;

	private MultiOutputProducerOperatorExecutor<MarsLookupOperator> _MarsLookupExecutor;

	private NoOpOperator _ResultsOutputOperator;

	private MultiInputOperatorExecutor _ResultTypeCalculatorExecutor;

	private FragmentEndOperator _RenameRefinersOutput;

	private FragmentStartOperator _RenameRefinersInput;

	private RefinementIntervalMergeOperator _RefinementIntervalMergeOperator;

	private MultiInputOperatorExecutor _RefinementIntervalMergeExecutor;

	private ExecutorHolder _ResultTypeCalculatorHolder;

	private DLPQuerySensitiveResultTranslationOperator _DLPQuerySensitiveResultTranslationOperator;

	private ProducerOperatorExecutor<DLPQuerySensitiveResultTranslationOperator> _DLPQuerySensitiveResultTranslationExecutor;

	private SiteGroupResultTranslationOperator _SiteGroupResultTranslationOperator;

	private ProducerOperatorExecutor<SiteGroupResultTranslationOperator> _SiteGroupResultTranslationExecutor;

	private ResultTableCollectionGeneratorOperator _ResultTableCollectionGeneratorOperator;

	private MultiInputOperatorExecutor _ResultTableCollectionGeneratorExecutor;

	private ExecutorSink _MetadataOutputSink;

	private ExecutorSink _RefinersInputSink;

	private ExecutorSink _DataMergerHitsInputSink;

	private ExecutorSink _DataMergerRefinersInputSink;

	private Edge _RefinersOutputEdge;

	private Edge _RefinersInputEdge;

	private Edge _ResultsOutputEdge;

	private IRecordSetTypeDescriptor _RefinersOutputDescriptor;

	private IRecordSetTypeDescriptor _RemappedRefinersDescriptor;

	private List<int> _RemappedRefinersFields = new List<int>();

	private int _RefinementNameFieldPos = -1;

	private int _RefinementValueFieldPos = -1;

	private int _SelectPropertiesFieldPos = -1;

	private int _RankingModelIdFieldPos = -1;

	private int _CorrelationIdFieldPos = -1;

	private int _ParentCorrelationIdFieldPos = -1;

	private int _ResultTableCollectionFieldPosAfterRTCGE = -1;

	private int _TenantIdFieldPosAfterRTCGE = -1;

	private int _SiteIdFieldPosAfterRTCGE = -1;

	private int _IndexSystemFieldPosAfterRTCGE = -1;

	private int _CorrelationIdFieldLastPosAfterRTCGE = -1;

	private int _ParentCorrelationIdFieldLastPosAfterRTCGE = -1;

	private AlternateAccessMapper _AlternateAccessMapper = new AlternateAccessMapper();

	private ResultUrlIdnToUnicodeConverter _ResultUrlIdnToUnicodeConverter = new ResultUrlIdnToUnicodeConverter();

	private readonly ConcurrentDictionary<Guid, bool> _cstPostTrimmerRegistered = new ConcurrentDictionary<Guid, bool>();

	private static readonly Guid ReplaceCollapseSpecForPeopleQueryKillSwitch = new Guid("AD02B498-3BBE-45DB-9FF3-0836431BA5A0");

	private static string componentName = typeof(IndexLookupExecutor).FullName;

	internal IndexLookupExecutor(FlowExecutorDescriptor descriptor, OperatorExecutorFactory operatorExecutorFactory, IQueryPipelineService queryPipelineService)
		: base(descriptor, operatorExecutorFactory, queryPipelineService)
	{
		SetupOperators();
	}

	private void SetupOperators()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Expected O, but got Unknown
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Expected O, but got Unknown
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Expected O, but got Unknown
		//IL_0873: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Expected O, but got Unknown
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0903: Expected O, but got Unknown
		_QueryRewriteOperator = new QueryRewriteOperator();
		_DLPSecurityTrimmerOperator = new DLPQuerySecurityOperator();
		_SiteGroupQueryTranslationOperator = new SiteGroupQueryTranslationOperator();
		_DLPQuerySensitiveTypeTranslationOperator = new DLPQuerySensitiveTypeTranslationOperator();
		QueryParameterNormalizerOperator val = new QueryParameterNormalizerOperator();
		((ScopeIteratorOperatorBase<QueryParameterNormalizerOperator>)(object)val).OperatorMode = "Standalone";
		val.RefinersSpecFieldName = "RefinersList";
		val.SortSpecFieldName = "SortList";
		((QueryNormalizerOperator<QueryParameterNormalizerOperator>)(object)val).TenantIdFieldName = "PartitionId";
		((QueryNormalizerOperator<QueryParameterNormalizerOperator>)(object)val).SiteCollectionIdFieldName = "SiteId";
		((QueryNormalizerOperator<QueryParameterNormalizerOperator>)(object)val).IndexSystemFieldName = "IndexSystem";
		val.BucketFieldName = "PropertyBag";
		val.CollapseSpecificationFieldName = "CollapseSpecification";
		_QueryParameterNormalizerOperator = val;
		_AnchorTextQueryPropertiesOperator = new AnchorTextQueryPropertiesOperator
		{
			QueryTreeField = "QueryTree",
			AnchorTextCompleteField = "AnchortextCompleteQueryProperty"
		};
		QueryScopeNormalizerOperator val2 = new QueryScopeNormalizerOperator();
		((ScopeIteratorOperatorBase<QueryScopeNormalizerOperator>)(object)val2).QueryTreeFieldName = "QueryTree";
		((QueryNormalizerOperator<QueryScopeNormalizerOperator>)(object)val2).TenantIdFieldName = "PartitionId";
		((QueryNormalizerOperator<QueryScopeNormalizerOperator>)(object)val2).SiteCollectionIdFieldName = "SiteId";
		((QueryNormalizerOperator<QueryScopeNormalizerOperator>)(object)val2).IndexSystemFieldName = "IndexSystem";
		((ScopeIteratorOperatorBase<QueryScopeNormalizerOperator>)(object)val2).ScopeNodeProcessMode = "ScopeNode";
		_QueryScopeNormalizerOperator = val2;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("ScopeFilter", "UseAAMapping");
		dictionary.Add("TenantIdFieldName", "PartitionId");
		dictionary.Add("SiteCollectionIdFieldName", "SiteId");
		dictionary.Add("IndexSystemFieldName", "IndexSystem");
		_QueryScopeMapperOperator = new AlternateAccessMapperOperator
		{
			QueryTreeFieldName = "QueryTree",
			ScopesProvider = "Schema",
			SchemaProviderArguments = dictionary,
			UrlZoneFieldName = "UrlZone",
			BucketFieldName = "PropertyBag",
			UnEscapeScopeList = new List<string> { "DocumentLink", "ParentLink" }
		};
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		dictionary2.Add("ScopeFilter", "URLNormalization OR Name=\"SPSiteURL\"");
		dictionary2.Add("TenantIdFieldName", "PartitionId");
		dictionary2.Add("SiteCollectionIdFieldName", "SiteId");
		dictionary2.Add("IndexSystemFieldName", "IndexSystem");
		_QueryURLNormalizationOperator = new URLNormalizationOperator
		{
			QueryTreeFieldName = "QueryTree",
			ScopesProvider = "Schema",
			SchemaProviderArguments = dictionary2
		};
		_RecommendationQueryPropertyOperator = new RecommendationQueryPropertyOperator
		{
			QueryTreeFieldName = "QueryTree",
			Scopes = new List<string> { "recommendedfor" },
			ScopesProvider = "Property",
			RecommendedforField = "RecommendedforQueryProperty"
		};
		_SecondLevelColleaguesQueryPropertyOperator = new SecondLevelColleaguesQueryPropertyOperator
		{
			QueryTreeFieldName = "QueryTree",
			Scopes = new List<string> { "SecondLevelColleagues" },
			ScopesProvider = "Property",
			SecondLevelColleaguesField = "SecondLevelColleaguesQueryProperty"
		};
		Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
		dictionary3.Add("ScopeFilter", "NOT TokenNormalization");
		dictionary3.Add("ProcessAllButSpecifiedScopes", "true");
		dictionary3.Add("TenantIdFieldName", "PartitionId");
		dictionary3.Add("SiteCollectionIdFieldName", "SiteId");
		dictionary3.Add("IndexSystemFieldName", "IndexSystem");
		_QueryIndexTokenizerOperator = new QueryIndexTokenizerOperator
		{
			QueryTreeFieldName = "QueryTree",
			ScopesProvider = "Schema",
			SchemaProviderArguments = dictionary3,
			LanguageField = "language",
			ProcessScopes = true
		};
		_SecurityTrimmerPreOperator = new SecurityTrimmerPreOperator
		{
			TenantIdFieldName = "PartitionId",
			OutputFieldName = "docacl",
			PropertyBagFieldName = "PropertyBag"
		};
		ClaimsConverterOperator val3 = new ClaimsConverterOperator();
		((AbstractClaimsConverterOperator<ClaimsConverterOperator>)(object)val3).InputFieldName = "ClaimsIdentities";
		((AbstractClaimsConverterOperator<ClaimsConverterOperator>)(object)val3).OutputFieldName = "docacl";
		((AbstractClaimsConverterOperator<ClaimsConverterOperator>)(object)val3).FallbackAcl = true;
		((AbstractClaimsConverterOperator<ClaimsConverterOperator>)(object)val3).PropertyBagFieldName = "PropertyBag";
		((AbstractClaimsConverterOperator<ClaimsConverterOperator>)(object)val3).WasGroupRestrictedFieldName = "WasGroupRestricted";
		((AbstractClaimsConverterOperator<ClaimsConverterOperator>)(object)val3).RestrictToGroupsPropertyName = "RestrictToGroups";
		((AbstractClaimsConverterOperator<ClaimsConverterOperator>)(object)val3).EnablePerformanceLogging = true;
		_ClaimsConverterOperator = val3;
		ClaimsHashingOperator val4 = new ClaimsHashingOperator();
		val4.ProcessedFieldName = "docacl";
		val4.OutputFieldName = "docaclhash";
		_ClaimsHashingOperator = val4;
		SecurityPreFilterOperator val5 = new SecurityPreFilterOperator();
		val5.QueryTreeFieldName = "QueryTree";
		val5.SecurityFieldName = "docacl";
		val5.SchemaTenantFieldName = "HostingPartition";
		val5.PropertyBagFieldName = "PropertyBag";
		_SecurityPreFilterOperator = val5;
		_DomainPolicyPreFilterOperator = new DomainPolicyPreFilterOperator
		{
			ClaimSetFieldName = "ClaimsIdentities",
			TenantIdFieldName = "PartitionId",
			QueryTreeFieldName = "QueryTree",
			PolicyFieldName = "policyacl",
			PropertyBagFieldName = "PropertyBag"
		};
		_DenyGuestPolicyPreFilterOperator = new DenyGuestPolicyPreFilterOperator
		{
			ClaimSetFieldName = "ClaimsIdentities",
			TenantIdFieldName = "PartitionId",
			QueryTreeFieldName = "QueryTree",
			PolicyFieldName = "policyacl2",
			PropertyBagFieldName = "PropertyBag"
		};
		_PeopleSearchPreFilterOperator = new PeopleSearchPreFilterOperator
		{
			ClaimSetFieldName = "ClaimsIdentities",
			TenantIdFieldName = "PartitionId",
			QueryTreeFieldName = "QueryTree",
			PolicyFieldName = "contentclass",
			PropertyBagFieldName = "PropertyBag"
		};
		_PeopleExpertiseOperator = new PeopleExpertiseOperator
		{
			InputField = "QueryTree",
			RefinementFiltersField = "RefinementFilters",
			IndexSystemField = "IndexSystem"
		};
		_ResultTypeFieldsOperator = new ResultTypeFieldsOperator
		{
			CorrelationIdFieldName = "CorrelationId",
			SourceIdFieldName = "SourceId"
		};
		_PeopleUpnDocIdMappingOperator = new PeopleUpnDocIdMappingOperator
		{
			TenantIdFieldName = "PartitionId",
			IndexSystemFieldName = "IndexSystem",
			SiteCollectionIdFieldName = "SiteId",
			GenerationIdFieldName = "GenerationId",
			TimeoutFieldName = "Timeout",
			CorrelationIdFieldName = "CorrelationId",
			UserNameProperty = "UserName",
			PropertyBagFieldName = "PropertyBag"
		};
		_IndexLookupTemplateExpansionOperator = new IndexLookupTemplateExpansionOperator
		{
			TenantIdFieldName = "PartitionId",
			IndexSystemFieldName = "IndexSystem",
			SiteCollectionIdFieldName = "SiteId",
			CorrelationIdFieldName = "CorrelationId",
			LanguageFieldName = "language",
			PropertyBagFieldName = "PropertyBag",
			TimeoutFieldName = "Timeout",
			QueryFieldName = "QueryTree",
			SecurityTrimmingScope = "docacl"
		};
		_MarsLookupOperator = new MarsLookupOperator
		{
			QueryTreeFieldName = "QueryTree",
			IndexSystemFieldName = "IndexSystem",
			TenantIdFieldName = "PartitionId",
			SiteCollectionIdFieldName = "SiteId",
			TrimHitsFieldName = "TrimHits",
			TrimOffsetFieldName = "TrimOffset",
			TotalRowsExactMinimumFieldName = "TotalRowsExactMinimum",
			RankingModelIdFieldName = "RankingModelId",
			MetadataOutputFieldName = "Metadata",
			QueryRecordOutputLabel = "MetadataOutput",
			ResultOutputLabel = "HitsOutput",
			RefinerOutputLabel = "RefinerOutput",
			ExtraFieldsFieldName = "SelectProperties",
			SortFieldName = "SortList",
			ExtraRefinersFieldName = "RefinersList",
			CorrelationIdFieldName = "CorrelationId",
			CollapseSpecificationFieldName = "CollapseSpecification",
			ForwardToResultsFields = new List<string> { "PartitionId", "UrlZone", "Culture", "PropertyBag<Guid>.Realm" },
			ForwardToRefinersFields = new List<string> { "PartitionId", "UrlZone", "Culture" },
			GenerationIdFieldName = "GenerationId",
			QueryContextFields = new List<string> { "DetectedLanguageRanking", "AnchortextCompleteQueryProperty", "RecommendedforQueryProperty", "PersonalizationData", "SecondLevelColleaguesQueryProperty" },
			TimeoutFieldName = "Timeout",
			IndexScopeFieldName = "IndexScope",
			PropertyBagFieldName = "PropertyBag",
			CachePreWarmingFieldName = "CacheWarmup",
			ClaimSetFieldName = "docacl",
			LogPrivateDocumentsInResult = true
		};
		_ResultsOutputOperator = new NoOpOperator();
		_ResultTypeCalculatorOperator = new ResultTypeCalculatorOperator
		{
			CorrelationIdFieldName = "CorrelationId",
			TenantIdFieldName = "TenantId",
			SiteCollectionIdFieldName = "SiteId",
			IndexSystemFieldName = "IndexSystem",
			SourceIdFieldName = "SourceId",
			MetadataInputFieldName = "MetadataOutputForResultTypeCalculator",
			SearchApplicationIdFieldName = "SearchApplicationId"
		};
		_RenameRefinersOutput = new FragmentEndOperator();
		_RenameRefinersInput = new FragmentStartOperator(InputRecordDescriptors.CreateRecordDescriptorForRenameRefinersFragment());
		RefinementIntervalMergeOperator val6 = new RefinementIntervalMergeOperator();
		val6.CustomRefinersField = "CustomRefinementIntervals";
		val6.MetadataInputName = "MetadataOutputForRefiners";
		val6.RefinerInputName = "RefinerInput";
		val6.RefinerNameField = "RefinerName";
		val6.RefinementNameField = "RefinementName";
		val6.RefinementValueField = "RefinementValue";
		val6.RefinementTokenField = "RefinementToken";
		val6.RefinementCountField = "RefinementCount";
		_RefinementIntervalMergeOperator = val6;
		_DLPQuerySensitiveResultTranslationOperator = new DLPQuerySensitiveResultTranslationOperator();
		_SiteGroupResultTranslationOperator = new SiteGroupResultTranslationOperator();
		Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
		dictionary4.Add("DataMergerHitsInput", "RelevantResults");
		dictionary4.Add("DataMergerRefinersInput", "RefinementResults");
		_ResultTableCollectionGeneratorOperator = new ResultTableCollectionGeneratorOperator
		{
			MetadataInputName = "MetadataOutputForResultTableGenerator",
			ResultTableCollectionFieldName = "result",
			InputToTableTypeMap = dictionary4,
			SearchTermsFieldName = "SearchTerms",
			QuerySuggestionFieldName = "QuerySuggestion",
			ExtraRefinersFieldName = "RefinersList",
			WasGroupRestrictedFieldName = "WasGroupRestricted",
			FilteredProperties = new List<string> { "PartitionId", "UrlZone", "Realm" },
			BypassResultTypesFieldName = "BypassResultTypes"
		};
	}

	protected override OperatorGraph SetupGraph()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		NoOpOperator val = new NoOpOperator();
		((OperatorBase)(object)val).Label = "MetadataOutputForResultTypeCalculator";
		NoOpOperator val2 = new NoOpOperator();
		((OperatorBase)(object)val2).Label = "MetadataOutputForRefiners";
		NoOpOperator val3 = new NoOpOperator();
		((OperatorBase)(object)val3).Label = "MetadataOutputForResultTableGenerator";
		CopyOperator val4 = new CopyOperator();
		((OperatorBase)(object)val4).Label = "MetadataOutput";
		((OperatorBase)(object)_ResultsOutputOperator).Label = "HitsOutput";
		_RenameRefinersOutput.Label = "RefinerOutput";
		_RenameRefinersInput.Label = "RefinerInput";
		_ResultTypeCalculatorOperator.Label = "DataMergerHitsInput";
		((OperatorBase)(object)_RefinementIntervalMergeOperator).Label = "DataMergerRefinersInput";
		OperatorFlow operatorFlow = new OperatorFlow(base.InputOperator, (OperatorBase)(object)_QueryRewriteOperator, _DLPSecurityTrimmerOperator, _SiteGroupQueryTranslationOperator, _DLPQuerySensitiveTypeTranslationOperator, (OperatorBase)(object)_QueryParameterNormalizerOperator, _AnchorTextQueryPropertiesOperator, (OperatorBase)(object)_QueryScopeNormalizerOperator, _QueryScopeMapperOperator, _QueryURLNormalizationOperator, _RecommendationQueryPropertyOperator, _SecondLevelColleaguesQueryPropertyOperator, _QueryIndexTokenizerOperator, _SecurityTrimmerPreOperator, (OperatorBase)(object)_ClaimsConverterOperator, (OperatorBase)(object)_ClaimsHashingOperator, (OperatorBase)(object)_SecurityPreFilterOperator, _DomainPolicyPreFilterOperator, _DenyGuestPolicyPreFilterOperator, _PeopleSearchPreFilterOperator, _PeopleExpertiseOperator, _ResultTypeFieldsOperator, _PeopleUpnDocIdMappingOperator, _IndexLookupTemplateExpansionOperator, _MarsLookupOperator, (OperatorBase)(object)val4, (OperatorBase)(object)val, (OperatorBase)(object)val2, (OperatorBase)(object)val3, (OperatorBase)(object)_ResultsOutputOperator, _ResultTypeCalculatorOperator, _DLPQuerySensitiveResultTranslationOperator, _SiteGroupResultTranslationOperator, _RenameRefinersOutput, _RenameRefinersInput, (OperatorBase)(object)_RefinementIntervalMergeOperator, _ResultTableCollectionGeneratorOperator, base.OutputOperator);
		operatorFlow.AddEdge(base.InputOperator, (OperatorBase)(object)_QueryRewriteOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_QueryRewriteOperator, _DLPSecurityTrimmerOperator);
		operatorFlow.AddEdge(_DLPSecurityTrimmerOperator, _SiteGroupQueryTranslationOperator);
		operatorFlow.AddEdge(_SiteGroupQueryTranslationOperator, _DLPQuerySensitiveTypeTranslationOperator);
		operatorFlow.AddEdge(_DLPQuerySensitiveTypeTranslationOperator, (OperatorBase)(object)_QueryParameterNormalizerOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_QueryParameterNormalizerOperator, _AnchorTextQueryPropertiesOperator);
		operatorFlow.AddEdge(_AnchorTextQueryPropertiesOperator, (OperatorBase)(object)_QueryScopeNormalizerOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_QueryScopeNormalizerOperator, _QueryScopeMapperOperator);
		operatorFlow.AddEdge(_QueryScopeMapperOperator, _QueryURLNormalizationOperator);
		operatorFlow.AddEdge(_QueryURLNormalizationOperator, _RecommendationQueryPropertyOperator);
		operatorFlow.AddEdge(_RecommendationQueryPropertyOperator, _SecondLevelColleaguesQueryPropertyOperator);
		operatorFlow.AddEdge(_SecondLevelColleaguesQueryPropertyOperator, _QueryIndexTokenizerOperator);
		operatorFlow.AddEdge(_QueryIndexTokenizerOperator, _SecurityTrimmerPreOperator);
		operatorFlow.AddEdge(_SecurityTrimmerPreOperator, (OperatorBase)(object)_ClaimsConverterOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_ClaimsConverterOperator, (OperatorBase)(object)_ClaimsHashingOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_ClaimsHashingOperator, (OperatorBase)(object)_SecurityPreFilterOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_SecurityPreFilterOperator, _DomainPolicyPreFilterOperator);
		operatorFlow.AddEdge(_DomainPolicyPreFilterOperator, _DenyGuestPolicyPreFilterOperator);
		operatorFlow.AddEdge(_DenyGuestPolicyPreFilterOperator, _PeopleSearchPreFilterOperator);
		operatorFlow.AddEdge(_PeopleSearchPreFilterOperator, _PeopleExpertiseOperator);
		operatorFlow.AddEdge(_PeopleExpertiseOperator, _ResultTypeFieldsOperator);
		operatorFlow.AddEdge(_ResultTypeFieldsOperator, _PeopleUpnDocIdMappingOperator);
		operatorFlow.AddEdge(_PeopleUpnDocIdMappingOperator, _IndexLookupTemplateExpansionOperator);
		operatorFlow.AddEdge(_IndexLookupTemplateExpansionOperator, _MarsLookupOperator);
		operatorFlow.AddEdge(_MarsLookupOperator, (OperatorBase)(object)val4);
		operatorFlow.AddEdge(_MarsLookupOperator, (OperatorBase)(object)_ResultsOutputOperator);
		operatorFlow.AddEdge(_MarsLookupOperator, _RenameRefinersOutput);
		operatorFlow.AddEdge((OperatorBase)(object)val4, (OperatorBase)(object)val);
		operatorFlow.AddEdge((OperatorBase)(object)val4, (OperatorBase)(object)val2);
		operatorFlow.AddEdge((OperatorBase)(object)val4, (OperatorBase)(object)val3);
		operatorFlow.AddEdge((OperatorBase)(object)val, _ResultTypeCalculatorOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_ResultsOutputOperator, _ResultTypeCalculatorOperator);
		operatorFlow.AddEdge((OperatorBase)(object)val2, (OperatorBase)(object)_RefinementIntervalMergeOperator);
		operatorFlow.AddEdge(_RenameRefinersInput, (OperatorBase)(object)_RefinementIntervalMergeOperator);
		_ResultsOutputEdge = ((OperatorBase)(object)_ResultsOutputOperator).SingleInput;
		_RefinersOutputEdge = _RenameRefinersOutput.SingleInput;
		_RefinersInputEdge = _RenameRefinersInput.SingleOutput;
		operatorFlow.AddEdge((OperatorBase)(object)val3, _ResultTableCollectionGeneratorOperator);
		operatorFlow.AddEdge(_ResultTypeCalculatorOperator, _DLPQuerySensitiveResultTranslationOperator);
		operatorFlow.AddEdge(_DLPQuerySensitiveResultTranslationOperator, _SiteGroupResultTranslationOperator);
		operatorFlow.AddEdge(_SiteGroupResultTranslationOperator, _ResultTableCollectionGeneratorOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_RefinementIntervalMergeOperator, _ResultTableCollectionGeneratorOperator);
		operatorFlow.AddEdge(_ResultTableCollectionGeneratorOperator, base.OutputOperator);
		return operatorFlow;
	}

	protected override void SetupExecutors()
	{
		_CorrelationIdFieldPos = base.InputHolder.OutputProperties.RecordSetType.RecordType.Position("CorrelationId");
		_ParentCorrelationIdFieldPos = base.InputHolder.OutputProperties.RecordSetType.RecordType.Position("ParentCorrelationId");
		_QueryRewriteExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<QueryRewriteOperator>(_QueryRewriteOperator, base.InputHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		_DLPSecurityTrimmerExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DLPQuerySecurityOperator>(_DLPSecurityTrimmerOperator, _QueryRewriteExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_SiteGroupQueryTranslationExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<SiteGroupQueryTranslationOperator>(_SiteGroupQueryTranslationOperator, _DLPSecurityTrimmerExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_DLPQuerySensitiveTypeTranslationExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DLPQuerySensitiveTypeTranslationOperator>(_DLPQuerySensitiveTypeTranslationOperator, _SiteGroupQueryTranslationExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_QueryParameterNormalizerExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<QueryParameterNormalizerOperator>(_QueryParameterNormalizerOperator, _DLPQuerySensitiveTypeTranslationExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_AnchorTextQueryPropertiesExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<AnchorTextQueryPropertiesOperator>(_AnchorTextQueryPropertiesOperator, _QueryParameterNormalizerExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_QueryScopeNormalizerExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<QueryScopeNormalizerOperator>(_QueryScopeNormalizerOperator, _AnchorTextQueryPropertiesExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_QueryScopeMapperExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<AlternateAccessMapperOperator>(_QueryScopeMapperOperator, _QueryScopeNormalizerExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_QueryURLNormalizationExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<URLNormalizationOperator>(_QueryURLNormalizationOperator, _QueryScopeMapperExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_RecommendationQueryPropertiesExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<RecommendationQueryPropertyOperator>(_RecommendationQueryPropertyOperator, _QueryURLNormalizationExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_SecondLevelColleaguesQueryPropertiesExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<SecondLevelColleaguesQueryPropertyOperator>(_SecondLevelColleaguesQueryPropertyOperator, _RecommendationQueryPropertiesExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_QueryIndexTokenizerExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<QueryIndexTokenizerOperator>(_QueryIndexTokenizerOperator, _SecondLevelColleaguesQueryPropertiesExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_SecurityTrimmerPreExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<SecurityTrimmerPreOperator>(_SecurityTrimmerPreOperator, _QueryIndexTokenizerExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_ClaimsConverterExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<ClaimsConverterOperator>(_ClaimsConverterOperator, _SecurityTrimmerPreExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_ClaimsHashingExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<ClaimsHashingOperator>(_ClaimsHashingOperator, _ClaimsConverterExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_SecurityPreFilterExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<SecurityPreFilterOperator>(_SecurityPreFilterOperator, _ClaimsHashingExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_DomainPolicyPreFilterExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DomainPolicyPreFilterOperator>(_DomainPolicyPreFilterOperator, _SecurityPreFilterExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_DenyGuestPolicyPreFilterExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DenyGuestPolicyPreFilterOperator>(_DenyGuestPolicyPreFilterOperator, _DomainPolicyPreFilterExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_PeopleSearchPreFilterExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<PeopleSearchPreFilterOperator>(_PeopleSearchPreFilterOperator, _DenyGuestPolicyPreFilterExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_PeopleExpertiseExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<PeopleExpertiseOperator>(_PeopleExpertiseOperator, _PeopleSearchPreFilterExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_SelectPropertiesFieldPos = _PeopleSearchPreFilterExecutor.OutputProperties.RecordSetType.RecordType.Position("SelectProperties");
		_RankingModelIdFieldPos = _PeopleSearchPreFilterExecutor.OutputProperties.RecordSetType.RecordType.Position("RankingModelId");
		_ResultTypeFieldsExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<ResultTypeFieldsOperator>(_ResultTypeFieldsOperator, _PeopleExpertiseExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_PeopleUpnDocIdMappingExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<PeopleUpnDocIdMappingOperator>(_PeopleUpnDocIdMappingOperator, _ResultTypeFieldsExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_indexLookupTemplateExpansionExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<IndexLookupTemplateExpansionOperator>(_IndexLookupTemplateExpansionOperator, _PeopleUpnDocIdMappingExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		SetupNonResettableExecutors(resetOnError: false);
		base.OutputProperties = _ResultTableCollectionGeneratorExecutor.OutputProperties;
		_ResultTableCollectionFieldPosAfterRTCGE = base.OutputProperties.RecordSetType.RecordType.Position("result");
		_TenantIdFieldPosAfterRTCGE = base.OutputProperties.RecordSetType.RecordType.Position("PartitionId");
		_SiteIdFieldPosAfterRTCGE = base.OutputProperties.RecordSetType.RecordType.Position("SiteId");
		_IndexSystemFieldPosAfterRTCGE = base.OutputProperties.RecordSetType.RecordType.Position("IndexSystem");
		_CorrelationIdFieldLastPosAfterRTCGE = base.OutputProperties.RecordSetType.RecordType.Position("CorrelationId");
		_ParentCorrelationIdFieldLastPosAfterRTCGE = base.OutputProperties.RecordSetType.RecordType.Position("ParentCorrelationId");
	}

	private void SetupNonResettableExecutors(bool resetOnError)
	{
		((FlowExecutor)this).RemoveExecutor((OperatorExecutor)(object)_MarsLookupExecutor);
		_MarsLookupExecutor = base.ExecutorFactory.CreateMultiOutputProducerExecutor<MarsLookupOperator>(_MarsLookupOperator, _indexLookupTemplateExpansionExecutor.OutputProperties, true, (FlowExecutor)(object)this);
		((FlowExecutor)this).RemoveExecutor((OperatorExecutor)(object)_MetadataOutputSink);
		_MetadataOutputSink = base.ExecutorFactory.CreateSink(_MarsLookupExecutor.MainOutputProperties, (FlowExecutor)(object)this, false);
		List<IRecordSet> list = new List<IRecordSet>(2);
		list.Add((IRecordSet)(object)_MetadataOutputSink);
		list.Add((IRecordSet)(object)_MarsLookupExecutor.AdditionalOutputs[_ResultsOutputEdge]);
		((FlowExecutor)this).RemoveExecutor((OperatorExecutor)(object)_ResultTypeCalculatorExecutor);
		_ResultTypeCalculatorExecutor = base.ExecutorFactory.CreateMultiInputExecutor<ResultTypeCalculatorOperator>(_ResultTypeCalculatorOperator, (FlowExecutor)(object)this, (IList<IRecordSet>)list);
		if (!resetOnError)
		{
			_RefinersOutputDescriptor = _MarsLookupExecutor.AdditionalOutputs[_RefinersOutputEdge].Properties.RecordSetType;
			_RemappedRefinersDescriptor = RemapRefinersDescriptor(_RefinersOutputDescriptor);
			_RenameRefinersInput.Descriptor = _RemappedRefinersDescriptor;
			_RefinementNameFieldPos = _RemappedRefinersDescriptor.RecordType.Position("RefinementName");
			_RefinementValueFieldPos = _RemappedRefinersDescriptor.RecordType.Position("RefinementValue");
		}
		_MarsLookupExecutor.AdditionalOutputs[_RefinersOutputEdge].RemapExecutorSink(_RemappedRefinersDescriptor, _RemappedRefinersFields.ToArray());
		((FlowExecutor)this).RemoveExecutor((OperatorExecutor)(object)_RefinersInputSink);
		_RefinersInputSink = base.ExecutorFactory.CreateSink(_MarsLookupExecutor.AdditionalOutputs[_RefinersOutputEdge].Properties, (FlowExecutor)(object)this, false);
		List<IRecordSet> list2 = new List<IRecordSet>(2);
		list2.Add((IRecordSet)(object)_MetadataOutputSink);
		list2.Add((IRecordSet)(object)_RefinersInputSink);
		((FlowExecutor)this).RemoveExecutor((OperatorExecutor)(object)_RefinementIntervalMergeExecutor);
		_RefinementIntervalMergeExecutor = base.ExecutorFactory.CreateMultiInputExecutor<RefinementIntervalMergeOperator>(_RefinementIntervalMergeOperator, (FlowExecutor)(object)this, (IList<IRecordSet>)list2);
		_ResultTypeCalculatorHolder = base.ExecutorFactory.CreateExecutorHolder(_ResultTypeCalculatorExecutor.OutputProperties.RecordSetType);
		((FlowExecutor)this).RemoveExecutor((OperatorExecutor)(object)_DLPQuerySensitiveResultTranslationExecutor);
		_DLPQuerySensitiveResultTranslationExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DLPQuerySensitiveResultTranslationOperator>(_DLPQuerySensitiveResultTranslationOperator, _ResultTypeCalculatorHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		((FlowExecutor)this).RemoveExecutor((OperatorExecutor)(object)_SiteGroupResultTranslationExecutor);
		_SiteGroupResultTranslationExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<SiteGroupResultTranslationOperator>(_SiteGroupResultTranslationOperator, _DLPQuerySensitiveResultTranslationExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		((FlowExecutor)this).RemoveExecutor((OperatorExecutor)(object)_DataMergerHitsInputSink);
		_DataMergerHitsInputSink = base.ExecutorFactory.CreateSink(_SiteGroupResultTranslationExecutor.OutputProperties, (FlowExecutor)(object)this, true);
		((FlowExecutor)this).RemoveExecutor((OperatorExecutor)(object)_DataMergerRefinersInputSink);
		_DataMergerRefinersInputSink = base.ExecutorFactory.CreateSink(_RefinementIntervalMergeExecutor.OutputProperties, (FlowExecutor)(object)this, false);
		List<IRecordSet> list3 = new List<IRecordSet>(3);
		list3.Add((IRecordSet)(object)_MetadataOutputSink);
		list3.Add((IRecordSet)(object)_DataMergerHitsInputSink);
		list3.Add((IRecordSet)(object)_DataMergerRefinersInputSink);
		((FlowExecutor)this).RemoveExecutor((OperatorExecutor)(object)_ResultTableCollectionGeneratorExecutor);
		_ResultTableCollectionGeneratorExecutor = base.ExecutorFactory.CreateMultiInputExecutor<ResultTableCollectionGeneratorOperator>(_ResultTableCollectionGeneratorOperator, (FlowExecutor)(object)this, (IList<IRecordSet>)list3);
	}

	private bool IsUserAnonymous(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Guid correlationId = Guid.Empty;
		int num = ((_ParentCorrelationIdFieldLastPosAfterRTCGE >= 0) ? _ParentCorrelationIdFieldLastPosAfterRTCGE : _CorrelationIdFieldLastPosAfterRTCGE);
		if (num >= 0)
		{
			if ((int)(IGuidField)((IFieldTuple)record)[num] != 0)
			{
				Guid? guidValue = ((IGuidField)((IFieldTuple)record)[num]).GuidValue;
				correlationId = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
			}
			QueryExecutionContext queryExecutionContext = base.QueryPipelineService.GetQueryExecutionContext(correlationId);
			if (queryExecutionContext != null)
			{
				return queryExecutionContext.IsAnonymousAccess;
			}
		}
		return true;
	}

	private void SecurityTrimmingForAnonymous(IRecord record)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		if (!IsUserAnonymous(record))
		{
			return;
		}
		ULS.SendTraceTag(2484353u, ULSCat.msoulscat_SEARCH_Query_Processor, ULSTraceLevel.VerboseEx, componentName + " : " + $"SecurityTrimmingForAnonymous. {_correlationId.ToString()}");
		StartTimer("SafeForAnonymousPostProcessing");
		Guid siteId = Guid.Empty;
		if (_SiteIdFieldPosAfterRTCGE > 0)
		{
			IGuidField val = (IGuidField)((IFieldTuple)record)[_SiteIdFieldPosAfterRTCGE];
			if (val != null)
			{
				Guid? guidValue = val.GuidValue;
				siteId = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
			}
		}
		Guid tenantId = Guid.Empty;
		if (_TenantIdFieldPosAfterRTCGE > 0)
		{
			IGuidField val2 = (IGuidField)((IFieldTuple)record)[_TenantIdFieldPosAfterRTCGE];
			if (val2 != null)
			{
				Guid? guidValue2 = val2.GuidValue;
				tenantId = (guidValue2.HasValue ? guidValue2.Value : Guid.Empty);
			}
		}
		string indexSystem = null;
		if (_IndexSystemFieldPosAfterRTCGE > 0)
		{
			IStringField val3 = (IStringField)((IFieldTuple)record)[_IndexSystemFieldPosAfterRTCGE];
			if (val3 != null)
			{
				indexSystem = val3.StringValue;
			}
		}
		HashSet<string> unsafeForAnonymousProperties = ((QueryPipelineComponent)base.QueryPipelineService).GetUnsafeForAnonymousProperties(tenantId, siteId, indexSystem);
		if (unsafeForAnonymousProperties == null)
		{
			throw new ArgumentNullException("unsafeForAnonymousSchemaFields", "cannot perform Anonymous security trimming");
		}
		ResultTableCollection resultTableCollectionValue = ((IResultTableCollectionField)((IFieldTuple)record)[_ResultTableCollectionFieldPosAfterRTCGE]).ResultTableCollectionValue;
		foreach (ResultTable item in resultTableCollectionValue)
		{
			if (string.Equals(item.TableType, KnownTableTypes.RefinementResults, StringComparison.OrdinalIgnoreCase))
			{
				List<DataRow> list = new List<DataRow>();
				foreach (DataRow row in item.Table.Rows)
				{
					if (unsafeForAnonymousProperties.Contains(row["RefinerName"]))
					{
						list.Add(row);
					}
				}
				if (list.Count <= 0)
				{
					continue;
				}
				foreach (DataRow item2 in list)
				{
					ULS.SendTraceTag(2495306u, ULSCat.msoulscat_SEARCH_Query_Processor, ULSTraceLevel.VerboseEx, componentName + " : " + $"For Refinement ResulTable removing record for the unsafe (for anonymous) refiner. {_correlationId.ToString()}");
					item.Table.Rows.Remove(item2);
				}
				item.RowCount -= list.Count;
				item.TotalRows -= list.Count;
				item.TotalRowsIncludingDuplicates -= list.Count;
				continue;
			}
			DataColumnCollection columns = item.Table.Columns;
			List<int> list2 = new List<int>();
			for (int i = 0; i < columns.Count; i++)
			{
				if (unsafeForAnonymousProperties.Contains(columns[i].ColumnName))
				{
					ULS.SendTraceTag(2495307u, ULSCat.msoulscat_SEARCH_Query_Processor, ULSTraceLevel.VerboseEx, componentName + " : " + $"For table result <{item.TableType}> masking column <{columns[i].ColumnName}> as unsafe for anonymous. {_correlationId.ToString()}");
					list2.Add(i);
				}
			}
			if (list2.Count <= 0)
			{
				continue;
			}
			foreach (DataRow row2 in item.Table.Rows)
			{
				foreach (int item3 in list2)
				{
					row2[item3] = DBNull.Value;
				}
			}
		}
		StopTimer("SafeForAnonymousPostProcessing");
	}

	protected override IRecord ExecuteCore(IRecord inputRecord)
	{
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Expected O, but got Unknown
		IRecord val = base.InputHolder.ProcessRecord(inputRecord);
		QueryExecutionContext queryExecutionContext = GetQueryExecutionContext(val, (_ParentCorrelationIdFieldPos >= 0) ? _ParentCorrelationIdFieldPos : _CorrelationIdFieldPos);
		StartTimer("IndexLookupPreProcessing");
		val = _QueryRewriteExecutor.ProcessProducerRecord(val);
		val = _DLPSecurityTrimmerExecutor.ProcessProducerRecord(val);
		val = _SiteGroupQueryTranslationExecutor.ProcessProducerRecord(val);
		val = _DLPQuerySensitiveTypeTranslationExecutor.ProcessProducerRecord(val);
		val = _QueryParameterNormalizerExecutor.ProcessProducerRecord(val);
		val = _AnchorTextQueryPropertiesExecutor.ProcessProducerRecord(val);
		val = _QueryScopeNormalizerExecutor.ProcessProducerRecord(val);
		val = _QueryScopeMapperExecutor.ProcessProducerRecord(val);
		val = _QueryURLNormalizationExecutor.ProcessProducerRecord(val);
		val = _RecommendationQueryPropertiesExecutor.ProcessProducerRecord(val);
		val = _SecondLevelColleaguesQueryPropertiesExecutor.ProcessProducerRecord(val);
		val = _QueryIndexTokenizerExecutor.ProcessProducerRecord(val);
		StopTimer("IndexLookupPreProcessing");
		StartTimer("CustomSecurityTrimmingPre");
		val = _SecurityTrimmerPreExecutor.ProcessProducerRecord(val);
		StopTimer("CustomSecurityTrimmingPre");
		StartTimer("SecurityPreProcessing");
		val = _ClaimsConverterExecutor.ProcessProducerRecord(val);
		val = _ClaimsHashingExecutor.ProcessProducerRecord(val);
		val = _SecurityPreFilterExecutor.ProcessProducerRecord(val);
		val = _DomainPolicyPreFilterExecutor.ProcessProducerRecord(val);
		val = _DenyGuestPolicyPreFilterExecutor.ProcessProducerRecord(val);
		val = _PeopleSearchPreFilterExecutor.ProcessProducerRecord(val);
		StopTimer("SecurityPreProcessing");
		StartTimer("PeopleExpertise");
		val = _PeopleExpertiseExecutor.ProcessProducerRecord(val);
		StopTimer("PeopleExpertise");
		StartTimer("ResultsRetrieval");
		bool[] modifications = null;
		try
		{
			AddCSTSelectProperties(val, _SelectPropertiesFieldPos);
			ReplaceCollapseSpecForPeopleQuery(val);
			ReplaceRankingModelid(val, queryExecutionContext);
			val = _ResultTypeFieldsExecutor.ProcessProducerRecord(val);
			val = _PeopleUpnDocIdMappingExecutor.ProcessProducerRecord(val);
			val = _indexLookupTemplateExpansionExecutor.ProcessProducerRecord(val);
			modifications = PreMarsLookupEditSelectProperties(val, _SelectPropertiesFieldPos);
			if (queryExecutionContext != null && queryExecutionContext.DebugMode)
			{
				ULS.SendTraceTag(2488350u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "Sending record to MLO:");
				DumpRecord(val);
			}
			val = _MarsLookupExecutor.ProcessProducerRecord(val);
			StringBuilder stringBuilder = new StringBuilder("Result Numbers: ");
			AppendMetadataResultNumbers(stringBuilder, val, "ResultTypeCalculator");
			_MetadataOutputSink.Put(val);
			StopTimer("ResultsRetrieval");
			StartTimer("ResultTypeCalculation");
			Dictionary<string, ManagedPropertyInfo> managedPropertyInfos = new Dictionary<string, ManagedPropertyInfo>();
			IRecord[] array = ((IEnumerable<IRecord>)_ResultTypeCalculatorExecutor).ToArray();
			IRecord[] array2 = array;
			foreach (IRecord val2 in array2)
			{
				ProcessResultUrlFields(val, val2, managedPropertyInfos);
				IRecord val3 = _ResultTypeCalculatorHolder.ProcessRecord(val2);
				IRecord val4 = _DLPQuerySensitiveResultTranslationExecutor.ProcessProducerRecord(val3);
				IRecord val5 = _SiteGroupResultTranslationExecutor.ProcessProducerRecord(val4);
				_DataMergerHitsInputSink.Put(val5);
			}
			StopTimer("ResultTypeCalculation");
			StartTimer("RefinementPostProcessing");
			((OperatorExecutor)_MetadataOutputSink).Reset();
			AppendMetadataResultNumbers(stringBuilder, val, "Refinement");
			_MetadataOutputSink.Put(val);
			ExecutorSink val6 = _MarsLookupExecutor.AdditionalOutputs[_RefinersOutputEdge];
			foreach (IRecord item in val6)
			{
				IUpdateableField val7 = (IUpdateableField)((IFieldTuple)item)[_RefinementValueFieldPos];
				val7.Value = ((IFieldTuple)item)[_RefinementNameFieldPos].Value;
				_RefinersInputSink.Put(item);
			}
			IRecord[] array3 = ((IEnumerable<IRecord>)_RefinementIntervalMergeExecutor).ToArray();
			IRecord[] array4 = array3;
			foreach (IRecord val8 in array4)
			{
				ProcessFieldIteratorPatternForAlternateAccessMapper(val, val8);
				ProcessRefinerUrlFields(val, val8, managedPropertyInfos);
				_DataMergerRefinersInputSink.Put(val8);
			}
			((OperatorExecutor)_MetadataOutputSink).Reset();
			AppendMetadataResultNumbers(stringBuilder, val, "ResultTableCollectionGenerator");
			_MetadataOutputSink.Put(val);
			val = ((IEnumerable<IRecord>)_ResultTableCollectionGeneratorExecutor).First();
			AppendMetadataResultNumbers(stringBuilder, val, "ResultTableCollectionGeneratorOutput");
			StopTimer("RefinementPostProcessing");
			SecurityTrimmingForAnonymous(val);
			AppendMetadataResultNumbers(stringBuilder, val, "SecurityTrimmingOutput");
			ULS.SendTraceTag(4543953u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, stringBuilder.ToString());
		}
		catch (Exception)
		{
			SetupNonResettableExecutors(resetOnError: true);
			throw;
		}
		finally
		{
			PostMarsLookupEditSelectProperties(val, _SelectPropertiesFieldPos, modifications);
		}
		return val;
	}

	private static void AppendMetadataResultNumbers(StringBuilder stringBuilder, IRecord record, string stringStart)
	{
		stringBuilder.Append("(metadata for ");
		stringBuilder.Append(stringStart);
		foreach (IField item in (IEnumerable<IField>)record)
		{
			IBucketField val = (IBucketField)(object)((item is IBucketField) ? item : null);
			if (val != null && val.Position("TotalHits") >= 0)
			{
				IField obj = val["TotalHits"];
				IInt64Field val2 = (IInt64Field)(object)((obj is IInt64Field) ? obj : null);
				if (val2 != null)
				{
					stringBuilder.Append(" TotalHits=");
					stringBuilder.Append(val2.Int64Value);
				}
				IField obj2 = val["TotalHitsIncludingDuplicates"];
				IInt64Field val3 = (IInt64Field)(object)((obj2 is IInt64Field) ? obj2 : null);
				if (val3 != null)
				{
					stringBuilder.Append(" TotalHitsIncludingDuplicates=");
					stringBuilder.Append(val3.Int64Value);
				}
			}
		}
		stringBuilder.Append(") ");
	}

	protected override IRecord ExecuteCore(KeywordQueryProperties keywordProperties)
	{
		throw new NotImplementedException();
	}

	public override void Abort()
	{
		((FlowExecutor)this).Abort();
		SetupNonResettableExecutors(resetOnError: true);
	}

	private void EnsurePathHandling(IUpdateableListField<string> selectPropertiesField)
	{
		bool flag = false;
		bool flag2 = false;
		IList<string> list = selectPropertiesField.List;
		if (list == null)
		{
			return;
		}
		foreach (string item in list)
		{
			if ("Path".Equals(item, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			else if ("OriginalPath".Equals(item, StringComparison.OrdinalIgnoreCase))
			{
				flag2 = true;
			}
		}
		if (flag && !flag2)
		{
			selectPropertiesField.Add("OriginalPath");
		}
	}

	private bool[] PreMarsLookupEditSelectProperties(IRecord record, int selectPropertiesFieldPos)
	{
		bool[] array = new bool[4];
		if (selectPropertiesFieldPos < 0)
		{
			return array;
		}
		if (((IFieldTuple)record)[selectPropertiesFieldPos] is IUpdateableListField<string> val && !((IField)val).IsNull())
		{
			EnsurePathHandling(val);
			IList<string> list = val.List;
			if (list != null)
			{
				if (!list.Contains("HitHighlightedSummary"))
				{
					if (list.Contains("DocumentSummary"))
					{
						val.Remove("DocumentSummary");
						ULS.SendTraceTag(4321422u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, "Removing DocumentSummary from SelectProperties");
						array[0] = true;
					}
					if (list.Contains("DocumentSummarySize"))
					{
						val.Remove("DocumentSummarySize");
						ULS.SendTraceTag(4321423u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, "Removing DocumentSummarySize from SelectProperties");
						array[1] = true;
					}
				}
				else
				{
					if (!list.Contains("DocumentSummary"))
					{
						val.Add("DocumentSummary");
						ULS.SendTraceTag(4321424u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, "Adding DocumentSummary to SelectProperties");
						array[2] = true;
					}
					if (!list.Contains("DocumentSummarySize"))
					{
						val.Add("DocumentSummarySize");
						ULS.SendTraceTag(4321425u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, "Adding DocumentSummarySize to SelectProperties");
						array[3] = true;
					}
				}
			}
		}
		return array;
	}

	private void PostMarsLookupEditSelectProperties(IRecord record, int selectPropertiesFieldPos, IList<bool> modifications)
	{
		if (selectPropertiesFieldPos < 0 || modifications.All((bool modification) => !modification) || !(((IFieldTuple)record)[selectPropertiesFieldPos] is IUpdateableListField<string> val) || ((IField)val).IsNull())
		{
			return;
		}
		IList<string> list = val.List;
		if (list == null)
		{
			return;
		}
		if (!list.Contains("HitHighlightedSummary"))
		{
			if (modifications[0] && !list.Contains("DocumentSummary"))
			{
				val.Add("DocumentSummary");
				ULS.SendTraceTag(4321426u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, "Add DocumentSummary back to SelectProperties");
			}
			if (modifications[1] && !list.Contains("DocumentSummarySize"))
			{
				val.Add("DocumentSummarySize");
				ULS.SendTraceTag(4321427u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, "Add DocumentSummarySize back to SelectProperties");
			}
		}
		else
		{
			if (modifications[2] && list.Contains("DocumentSummary"))
			{
				val.Remove("DocumentSummary");
				ULS.SendTraceTag(4321428u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, "Remove DocumentSummary from SelectProperties");
			}
			if (modifications[3] && list.Contains("DocumentSummarySize"))
			{
				val.Remove("DocumentSummarySize");
				ULS.SendTraceTag(4321429u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, "Remove DocumentSummarySize from SelectProperties");
			}
		}
	}

	private void AddCSTSelectProperties(IRecord record, int selectPropertiesFieldPos)
	{
		if (selectPropertiesFieldPos < 0)
		{
			return;
		}
		SearchServiceApplication searchApplication = ((QueryPipelineComponent)base.QueryPipelineService).SearchApplication;
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null || !PostTrimmerRegistered(searchApplication) || !(((IFieldTuple)record)[selectPropertiesFieldPos] is IUpdateableListField<string> val) || ((IField)val).IsNull())
		{
			return;
		}
		IList<string> list = val.List;
		if (list != null)
		{
			if (!list.Contains("PluggableSecurityTrimmerId"))
			{
				val.Add("PluggableSecurityTrimmerId");
				ULS.SendTraceTag(2888608u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, "Adding PluggableSecurityTrimmerId to SelectProperties");
			}
			if (!list.Contains("CrawlUrl"))
			{
				val.Add("CrawlUrl");
				ULS.SendTraceTag(2888609u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, "Adding CrawlUrl to SelectProperties");
			}
			if (!list.Contains("docaclmeta"))
			{
				val.Add("docaclmeta");
				ULS.SendTraceTag(2888610u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, "Adding docaclmeta to SelectProperties");
			}
		}
	}

	private bool PostTrimmerRegistered(SearchServiceApplication searchApp)
	{
		Guid id = ((SPPersistedObject)searchApp).Id;
		if (!_cstPostTrimmerRegistered.TryGetValue(id, out var hasPostTrimmer))
		{
			ISearchServiceApplicationAccessor ssaAccessor = ((QueryPipelineComponent)base.QueryPipelineService).SsaFactoryMethod(id);
			SecurityTrimmerSetup.TrimmerData[] array = SecurityTrimmerSetup.SetupTrimmers(setupPreTrimmers: false, ssaAccessor);
			hasPostTrimmer = array != null && array.Length > 0;
			_cstPostTrimmerRegistered.AddOrUpdate(id, hasPostTrimmer, (Guid key, bool oldValue) => hasPostTrimmer);
		}
		return hasPostTrimmer;
	}

	private void ReplaceCollapseSpecForPeopleQuery(IRecord record)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		if (KillSwitch.IsActivated(ReplaceCollapseSpecForPeopleQueryKillSwitch, "02/01/2018", "ReplaceCollapseSpecForPeopleQueryKillSwitch."))
		{
			return;
		}
		string text = (((IGuidField)record["SourceId"]).GuidValue ?? Guid.Empty).ToString();
		if (text.Equals("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31", StringComparison.OrdinalIgnoreCase) && Fields.IsFieldNameSet("CollapseSpecification"))
		{
			IUpdateableStringField val = (IUpdateableStringField)record["CollapseSpecification"];
			if (string.IsNullOrWhiteSpace(val.StringValue) || val.StringValue.Equals("DocumentSignature", StringComparison.OrdinalIgnoreCase) || val.StringValue.Equals("DocumentSignature:1", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(36234132u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "Replacing default collapse specification with AADObjectID");
				val.StringValue = "AADObjectID";
			}
		}
	}

	private void ReplaceRankingModelid(IRecord record, QueryExecutionContext executionContext)
	{
		if (_RankingModelIdFieldPos < 0 || executionContext == null)
		{
			return;
		}
		bool flag = true;
		IField obj = ((IFieldTuple)record)[_RankingModelIdFieldPos];
		IStringField val = (IStringField)(object)((obj is IStringField) ? obj : null);
		if (val == null || ((IField)val).IsNull())
		{
			return;
		}
		if (Guid.TryParse(val.StringValue, out var result))
		{
			flag = false;
			RankingModelMapping rankingModelMapping = executionContext.Configuration.GetRankingModelMapping(result);
			if (rankingModelMapping != null)
			{
				IUpdateableStringField val2 = (IUpdateableStringField)(object)((val is IUpdateableStringField) ? val : null);
				val2.StringValue = rankingModelMapping.InternalModelId.ToString();
			}
		}
		if (flag)
		{
			RankingModelMapping defaultRankingModelMapping = executionContext.Configuration.GetDefaultRankingModelMapping();
			if (defaultRankingModelMapping != null)
			{
				IUpdateableStringField val3 = (IUpdateableStringField)(object)((val is IUpdateableStringField) ? val : null);
				val3.StringValue = defaultRankingModelMapping.InternalModelId.ToString();
			}
		}
	}

	private void PostMarsLookupAddFieldsIfNeeded(bool update)
	{
		if (update)
		{
			if (!_MarsLookupOperator.Fields.Contains("DocumentSummarySize"))
			{
				_MarsLookupOperator.Fields.Add("DocumentSummarySize");
			}
			if (!_MarsLookupOperator.Fields.Contains("DocumentSummary"))
			{
				_MarsLookupOperator.Fields.Add("DocumentSummary");
			}
		}
	}

	private IRecordSetTypeDescriptor RemapRefinersDescriptor(IRecordSetTypeDescriptor refinersDescriptor)
	{
		IRecordSetTypeDescriptor val = null;
		RecordTypeDescriptorBuilder val2 = RecordTypeDescriptors.Builder();
		foreach (FieldOccurrence item in (IEnumerable<FieldOccurrence>)refinersDescriptor.RecordType)
		{
			if (string.Equals(item.Name, "Name", StringComparison.Ordinal))
			{
				val2.AddField("RefinerName", (ITypeDescriptor)(object)BuiltInTypes.StringType, true);
			}
			else if (string.Equals(item.Name, "EntryName", StringComparison.Ordinal))
			{
				val2.AddField("RefinementName", (ITypeDescriptor)(object)BuiltInTypes.StringType, true);
				val2.AddField("RefinementValue", (ITypeDescriptor)(object)BuiltInTypes.StringType, true);
				_RemappedRefinersFields.Add(item.Position);
			}
			else if (string.Equals(item.Name, "EntryModifier", StringComparison.Ordinal))
			{
				val2.AddField("RefinementToken", (ITypeDescriptor)(object)BuiltInTypes.StringType, true);
			}
			else if (string.Equals(item.Name, "EntryCount", StringComparison.Ordinal))
			{
				val2.AddField("RefinementCount", (ITypeDescriptor)(object)BuiltInTypes.Int64Type, true);
			}
			else
			{
				val2.AddField(item);
			}
			_RemappedRefinersFields.Add(item.Position);
		}
		return RecordSetTypeDescriptors.Create(val2.Build());
	}

	internal void ProcessFieldIteratorPatternForAlternateAccessMapper(IRecord metadataRecord, IRecord record)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected O, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		IBucketField val = (IBucketField)((IFieldTuple)metadataRecord)[metadataRecord.Descriptor.Type.Position("PropertyBag")];
		IDictionaryField<string, string> val2 = val["defaultUrl"] as IDictionaryField<string, string>;
		IDictionaryField<string, string> val3 = val["zoneUrl"] as IDictionaryField<string, string>;
		if (val2 == null || val3 == null)
		{
			return;
		}
		Guid id = ((SPPersistedObject)((QueryPipelineComponent)base.QueryPipelineService).SearchApplication).Id;
		HashSet<string> aAMEnabledProperties = ((QueryPipelineComponent)base.QueryPipelineService).GetAAMEnabledProperties(id);
		List<int> list = new List<int>();
		Guid guid = (Guid)metadataRecord["PartitionId"].Value;
		Guid guid2 = (Guid)metadataRecord["SiteId"].Value;
		string text = (string)metadataRecord["IndexSystem"].Value;
		ISchemaCatalogLookup schemaLookup = ((ISchemaService)base.QueryPipelineService).GetSchemaLookup();
		int schemaId = schemaLookup.GetSchemaId(guid, guid2, text);
		for (int i = 0; i < record.Descriptor.Type.Count; i++)
		{
			if (aAMEnabledProperties.Contains(schemaLookup.GetPhysicalFieldName(schemaId, record.Descriptor.Type.Name(i))))
			{
				list.Add(i);
			}
		}
		IInt32Field val4 = (IInt32Field)((IFieldTuple)metadataRecord)[metadataRecord.Descriptor.Type.Position("UrlZone")];
		IDictionary<string, string> dictionary = val2.Dictionary;
		IDictionary<string, string> dictionary2 = val3.Dictionary;
		_AlternateAccessMapper.UpdateMapper(dictionary, dictionary2);
		for (int j = 0; j < list.Count; j++)
		{
			IField val5 = _AlternateAccessMapper.HandleResultTranslation(((IFieldTuple)record)[list[j]], val4.Int32Value, record.Descriptor.Type[list[j]].Name);
			if (val5 == null)
			{
				return;
			}
		}
		for (int k = 0; k < record.Descriptor.Type.Count; k++)
		{
			if ((object)record.Descriptor.Type[k].Type == (AbstractTypeDescriptor)(object)BuiltInTypes.BucketType)
			{
				ProcessBucket(record, (IBucketField)((IFieldTuple)record)[k], aAMEnabledProperties, val4.Int32Value, schemaLookup, schemaId);
			}
		}
	}

	private void ProcessBucket(IRecord record, IBucketField bucketField, HashSet<string> filteredSchemaFields, int urlZone, ISchemaCatalogLookup schemaCatalogLookup, int schemaId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		if (Fields.IsNull((IField)(object)bucketField))
		{
			return;
		}
		for (int i = 0; i < bucketField.FieldCount; i++)
		{
			string physicalFieldName = schemaCatalogLookup.GetPhysicalFieldName(schemaId, bucketField.Name(i));
			ITypeDescriptor type = bucketField.GetType(i);
			if ((object)type == (AbstractTypeDescriptor)(object)BuiltInTypes.BucketType)
			{
				ProcessBucket(record, (IBucketField)bucketField[i], filteredSchemaFields, urlZone, schemaCatalogLookup, schemaId);
			}
			else if (string.Equals("String", type.TypeName) && filteredSchemaFields.Contains(physicalFieldName))
			{
				_AlternateAccessMapper.HandleResultTranslation(bucketField[i], urlZone, physicalFieldName);
			}
		}
	}

	internal void ProcessResultUrlFields(IRecord metadataRecord, IRecord record, IDictionary<string, ManagedPropertyInfo> managedPropertyInfos)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		Guid guid = (Guid)metadataRecord["PartitionId"].Value;
		Guid guid2 = (Guid)metadataRecord["SiteId"].Value;
		string text = (string)metadataRecord["IndexSystem"].Value;
		ISchemaCatalogLookup schemaLookup = ((ISchemaService)base.QueryPipelineService).GetSchemaLookup();
		int schemaId = schemaLookup.GetSchemaId(guid, guid2, text);
		IInt32Field val = (IInt32Field)((IFieldTuple)metadataRecord)[metadataRecord.Descriptor.Type.Position("UrlZone")];
		IBucketField val2 = (IBucketField)((IFieldTuple)metadataRecord)[metadataRecord.Descriptor.Type.Position("PropertyBag")];
		IDictionaryField<string, string> val3 = val2["defaultUrl"] as IDictionaryField<string, string>;
		IDictionaryField<string, string> val4 = val2["zoneUrl"] as IDictionaryField<string, string>;
		bool flag = val3 != null && val4 != null;
		if (flag)
		{
			IDictionary<string, string> dictionary = val3.Dictionary;
			IDictionary<string, string> dictionary2 = val4.Dictionary;
			_AlternateAccessMapper.UpdateMapper(dictionary, dictionary2);
		}
		for (int i = 0; i < record.Descriptor.Type.Count; i++)
		{
			if ((object)record.Descriptor.Type[i].Type == (AbstractTypeDescriptor)(object)BuiltInTypes.BucketType)
			{
				ProcessResultUrlBucketField((IBucketField)((IFieldTuple)record)[i], schemaLookup, schemaId, managedPropertyInfos, flag, val.Int32Value);
				continue;
			}
			string fieldPropertyName = record.Descriptor.Type.Name(i);
			ProcessResultUrlField(((IFieldTuple)record)[i], fieldPropertyName, schemaLookup, schemaId, managedPropertyInfos, flag, val.Int32Value);
		}
	}

	private void ProcessResultUrlField(IField field, string fieldPropertyName, ISchemaCatalogLookup schemaCatalogLookup, int schemaId, IDictionary<string, ManagedPropertyInfo> managedPropertyInfos, bool useAlternateAccessMapping, int urlZone)
	{
		if (string.IsNullOrEmpty(fieldPropertyName))
		{
			return;
		}
		if (field == null)
		{
			ULS.SendTraceTag(5900055u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "ProcessResultUrlField: Input field is null for field.");
			return;
		}
		ManagedPropertyInfo managedPropertyInfo;
		if (managedPropertyInfos.ContainsKey(fieldPropertyName))
		{
			managedPropertyInfo = managedPropertyInfos[fieldPropertyName];
			if (managedPropertyInfo == null)
			{
				return;
			}
		}
		else
		{
			if (schemaCatalogLookup == null)
			{
				ULS.SendTraceTag(5900056u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "ProcessResultUrlField: Schema catalog lookup is null. Result URL handling is skipped for field.");
				return;
			}
			IndexSystemField indexField = schemaCatalogLookup.GetIndexField(schemaId, fieldPropertyName);
			if (indexField == null)
			{
				managedPropertyInfos.Add(fieldPropertyName, null);
				return;
			}
			managedPropertyInfo = new ManagedPropertyInfo(indexField.UseAAMapping, indexField.URLNormalization, indexField.Name.Equals("SPSiteURL", StringComparison.OrdinalIgnoreCase));
			managedPropertyInfos.Add(fieldPropertyName, managedPropertyInfo);
		}
		if (useAlternateAccessMapping)
		{
			_AlternateAccessMapper.ProcessResultField(managedPropertyInfo, field, urlZone, fieldPropertyName);
		}
		_ResultUrlIdnToUnicodeConverter.ProcessResultField(managedPropertyInfo, field, fieldPropertyName);
	}

	internal void ProcessResultUrlBucketField(IBucketField bucketField, ISchemaCatalogLookup schemaCatalogLookup, int schemaId, IDictionary<string, ManagedPropertyInfo> managedPropertyInfos, bool useAlternateAccessMapping, int urlZone)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		if (Fields.IsNull((IField)(object)bucketField))
		{
			return;
		}
		for (int i = 0; i < bucketField.FieldCount; i++)
		{
			ITypeDescriptor type = bucketField.GetType(i);
			if ((object)type == (AbstractTypeDescriptor)(object)BuiltInTypes.BucketType)
			{
				ProcessResultUrlBucketField((IBucketField)bucketField[i], schemaCatalogLookup, schemaId, managedPropertyInfos, useAlternateAccessMapping, urlZone);
			}
			else if (string.Equals("String", type.TypeName))
			{
				string fieldPropertyName = bucketField.Name(i);
				ProcessResultUrlField(bucketField[i], fieldPropertyName, schemaCatalogLookup, schemaId, managedPropertyInfos, useAlternateAccessMapping, urlZone);
			}
		}
	}

	internal void ProcessRefinerUrlFields(IRecord metadataRecord, IRecord record, IDictionary<string, ManagedPropertyInfo> managedPropertyInfos)
	{
		Guid guid = (Guid)metadataRecord["PartitionId"].Value;
		Guid guid2 = (Guid)metadataRecord["SiteId"].Value;
		string text = (string)metadataRecord["IndexSystem"].Value;
		ISchemaCatalogLookup schemaLookup = ((ISchemaService)base.QueryPipelineService).GetSchemaLookup();
		int schemaId = schemaLookup.GetSchemaId(guid, guid2, text);
		int num = record.Descriptor.Type.Position("RefinerName");
		if (num > -1)
		{
			string fieldPropertyName = ((IFieldTuple)record)[num].Value as string;
			int num2 = record.Descriptor.Type.Position("RefinementName");
			if (num2 > -1)
			{
				ProcessResultUrlField(((IFieldTuple)record)[num2], fieldPropertyName, schemaLookup, schemaId, managedPropertyInfos, useAlternateAccessMapping: false, 0);
			}
		}
	}

	private QueryExecutionContext GetQueryExecutionContext(IRecord record, int iCorrelationIdFieldPos)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		QueryExecutionContext result = null;
		Guid correlationId = Guid.Empty;
		if (iCorrelationIdFieldPos >= 0)
		{
			if ((int)(IGuidField)((IFieldTuple)record)[iCorrelationIdFieldPos] != 0)
			{
				Guid? guidValue = ((IGuidField)((IFieldTuple)record)[iCorrelationIdFieldPos]).GuidValue;
				correlationId = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
			}
			result = base.QueryPipelineService.GetQueryExecutionContext(correlationId);
		}
		return result;
	}

	private void DumpRecord(IRecord record)
	{
	}
}
