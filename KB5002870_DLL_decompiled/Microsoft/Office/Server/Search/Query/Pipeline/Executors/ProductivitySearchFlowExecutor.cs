using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing.Executor;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;
using Microsoft.Ceres.NlpBase.DictionaryInterface.LookupOptions;
using Microsoft.Ceres.NlpBase.DictionaryInterface.Resource;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.Pipeline.Processing;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal class ProductivitySearchFlowExecutor : QueryPipelineHardWiredFlowExecutor
{
	public const string TextualQueryTextFieldName = "TextualQueryText";

	public const string LangFieldName = "lang";

	public const string QueryTreeFieldName = "QueryTree";

	public const string QueryFieldName = "QueryText";

	public const string DuplicatesQueryFieldName = "DuplicatesQuery";

	public const string SearchTermsFieldName = "SearchTerms";

	public const string SearchApplicationIdFieldName = "SearchApplicationId";

	private const string FlowName = "Microsoft.ProductivitySearchFlow";

	private const string PropertyBagFieldName = "PropertyBag";

	private TenantIndexSystemMappingQueryOperator _TenantIndexSystemMappingQueryOperator;

	private KeywordQueryParserOperator _KQLOperator;

	private QueryLanguageDetectionOperator _QueryLanguageDetectionOperator;

	private WordBreakerOperator _WordBreakerOperator;

	private ContextConditionCalculatorOperator _ContextConditionCalculatorOperator;

	private CCAPeopleIntentNameSearchOperator _CCAPeopleIntentNameSearchOperator;

	private DictionaryLookupOperator _DictionaryLookupOperator;

	private QLogStatsReaderOperator _QLogStatsReaderOperator;

	private QueryClassifierOperator _QueryClassifierOperator;

	private WordBreakerOperator _OrigQueryWordBreakerOperator;

	private QueryTransformOperator _QueryTransformOperator;

	private QueryRouterOperator _QueryRouterOperator;

	private ResultsMixerOperator _ResultsMixerOperator;

	private LayoutsSelectorOperator _LayoutsSelectorOperator;

	private ProducerOperatorExecutor<TenantIndexSystemMappingQueryOperator> _TenantIndexSystemMappingQueryExecutor;

	private ProducerOperatorExecutor<KeywordQueryParserOperator> _KQLExecutor;

	private ExecutorHolder _QueryLanguageConditionalResultHolder;

	private ProducerOperatorExecutor<QueryLanguageDetectionOperator> _QueryLanguageDetectionExecutor;

	private ProducerOperatorExecutor<WordBreakerOperator> _WordBreakerExecutor;

	private ProducerOperatorExecutor<ContextConditionCalculatorOperator> _ContextConditionCalculatorExecutor;

	private ExecutorHolder _ContextConditionCalculatorResultHolder;

	private ProducerOperatorExecutor<CCAPeopleIntentNameSearchOperator> _CCAPeopleIntentNameSearchExecutor;

	private ProducerOperatorExecutor<DictionaryLookupOperator> _DictionaryLookupExecutor;

	private ProducerOperatorExecutor<QLogStatsReaderOperator> _QLogStatsReaderExecutor;

	private ProducerOperatorExecutor<QueryClassifierOperator> _QueryClassifierExecutor;

	private ExecutorHolder _QueryRulesConditionalResultHolder;

	private ProducerOperatorExecutor<WordBreakerOperator> _OrigQueryWordBreakerExecutor;

	private ProducerOperatorExecutor<QueryTransformOperator> _QueryTransformExecutor;

	private ProducerOperatorExecutor<QueryRouterOperator> _QueryRouterExecutor;

	private ProducerOperatorExecutor<ResultsMixerOperator> _ResultsMixerExecutor;

	private ProducerOperatorExecutor<LayoutsSelectorOperator> _LayoutsSelectorExecutor;

	private static readonly Guid KillSwitchUseFqlInPSFlowExecutor = new Guid("9D29EBE0-3E73-43EE-86F7-9F9E6C80D967");

	private int _CorrelationIdInputFieldPosition;

	private int _TextualQueryTextFieldPosition;

	private int _LangFieldPosition;

	private int _DuplicatesQueryFieldPosition;

	private int _QueryFieldPosition;

	private int _QueryTreeFieldPosition;

	private int _SearchTermsFieldPosition;

	private int _ResultFieldPos;

	private int _TenantIdFieldPosition;

	private int _SiteIdFieldPosition;

	internal ProductivitySearchFlowExecutor(FlowExecutorDescriptor descriptor, OperatorExecutorFactory operatorExecutorFactory, IQueryPipelineService queryPipelineService)
		: base(descriptor, operatorExecutorFactory, queryPipelineService, "Microsoft.ProductivitySearchFlow")
	{
		SetupOperators();
		_CorrelationIdInputFieldPosition = descriptor.InputDescriptor.RecordType.Position("CorrelationId");
		_TextualQueryTextFieldPosition = descriptor.InputDescriptor.RecordType.Position("TextualQueryText");
		_LangFieldPosition = descriptor.InputDescriptor.RecordType.Position("lang");
		_DuplicatesQueryFieldPosition = base.InputOperator.Descriptor.RecordType.Position("DuplicatesQuery");
		_QueryFieldPosition = base.InputOperator.Descriptor.RecordType.Position("QueryText");
		_QueryTreeFieldPosition = base.InputOperator.Descriptor.RecordType.Position("QueryTree");
		_SearchTermsFieldPosition = base.InputOperator.Descriptor.RecordType.Position("SearchTerms");
		_TenantIdFieldPosition = base.InputOperator.Descriptor.RecordType.Position("TenantId");
		_SiteIdFieldPosition = base.InputOperator.Descriptor.RecordType.Position("SiteId");
		((FlowExecutor)this).inCacheCounters = (Counter[])(object)new Counter[2]
		{
			(Counter)173,
			(Counter)183
		};
		((FlowExecutor)this).inUseCounters = (Counter[])(object)new Counter[2]
		{
			(Counter)174,
			(Counter)184
		};
		((FlowExecutor)this).existsCounters = (Counter[])(object)new Counter[2]
		{
			(Counter)175,
			(Counter)185
		};
		((FlowExecutor)this).createCounters = (Counter[])(object)new Counter[2]
		{
			(Counter)176,
			(Counter)186
		};
		((FlowExecutor)this).destroyCounters = (Counter[])(object)new Counter[2]
		{
			(Counter)177,
			(Counter)187
		};
	}

	private void SetupOperators()
	{
		_TenantIndexSystemMappingQueryOperator = new TenantIndexSystemMappingQueryOperator
		{
			TenantIdField = "TenantId",
			IndexSystemField = "IndexSystem",
			CorrelationIdFieldName = "CorrelationId"
		};
		_KQLOperator = new KeywordQueryParserOperator
		{
			QueryTreeFieldName = "QueryTree",
			QueryTextFieldName = "QueryText",
			SearchApplicationIdFieldName = "SearchApplicationId",
			DuplicatesQueryFieldName = "DuplicatesQuery",
			SearchTermsFieldName = "SearchTerms"
		};
		_QueryLanguageDetectionOperator = new QueryLanguageDetectionOperator();
		_WordBreakerOperator = new WordBreakerOperator
		{
			TokenAnnotationName = "token",
			AltTokenAnnotationName = "token",
			LanguageField = "lang",
			OutputMode = MatchOutputMode.Annotate,
			QueryTokenWeight = 0.2,
			InputField = "TextualQueryText"
		};
		_ContextConditionCalculatorOperator = new ContextConditionCalculatorOperator();
		_CCAPeopleIntentNameSearchOperator = new CCAPeopleIntentNameSearchOperator
		{
			InputField = "TextualQueryText",
			EntityName = "entity",
			AttributeRuleName = "DID",
			AttributeRuleValue = "b8fd3c4e-7360-4db1-85a7-02f774dc1e58"
		};
		_DictionaryLookupOperator = new DictionaryLookupOperator
		{
			DictionaryPackage = "QueryClassificationDictionary",
			OutputAnnotationName = "entity",
			MatchingInput = MatchingInput.Tokens,
			MatchPolicy = (MatchPolicy)1,
			Anchoring = Anchoring.Anywhere,
			InputField = "TextualQueryText"
		};
		_QLogStatsReaderOperator = new QLogStatsReaderOperator
		{
			LanguageFieldName = "lang",
			MaxQueryTextLength = 1000
		};
		_QueryClassifierOperator = new QueryClassifierOperator
		{
			LanguageFieldName = "lang"
		};
		_OrigQueryWordBreakerOperator = new WordBreakerOperator
		{
			TokenAnnotationName = "token",
			AltTokenAnnotationName = "alttoken",
			LanguageField = "language",
			OutputMode = MatchOutputMode.Annotate,
			QueryTokenWeight = Convert.ToDouble(DictionaryFunctions.GetResourceProperty("Microsoft.QuerySpellingCorrectionProperties", "tokenWeights"), CultureInfo.InvariantCulture),
			InputField = "QueryTree"
		};
		_QueryTransformOperator = new QueryTransformOperator();
		_QueryRouterOperator = new QueryRouterOperator();
		_ResultsMixerOperator = new ResultsMixerOperator();
		_LayoutsSelectorOperator = new LayoutsSelectorOperator();
	}

	protected override OperatorGraph SetupGraph()
	{
		OperatorFlow operatorFlow = new OperatorFlow(base.InputOperator, _TenantIndexSystemMappingQueryOperator, _KQLOperator, _QueryLanguageDetectionOperator, _WordBreakerOperator, _ContextConditionCalculatorOperator, _CCAPeopleIntentNameSearchOperator, _DictionaryLookupOperator, _QLogStatsReaderOperator, _QueryClassifierOperator, _OrigQueryWordBreakerOperator, _QueryTransformOperator, _QueryRouterOperator, _ResultsMixerOperator, _LayoutsSelectorOperator, base.OutputOperator);
		operatorFlow.AddEdge(base.InputOperator, _TenantIndexSystemMappingQueryOperator);
		operatorFlow.AddEdge(_TenantIndexSystemMappingQueryOperator, _KQLOperator);
		operatorFlow.AddEdge(_KQLOperator, _QueryLanguageDetectionOperator);
		operatorFlow.AddEdge(_QueryLanguageDetectionOperator, _ContextConditionCalculatorOperator);
		operatorFlow.AddEdge(_ContextConditionCalculatorOperator, _WordBreakerOperator);
		operatorFlow.AddEdge(_WordBreakerOperator, _CCAPeopleIntentNameSearchOperator);
		operatorFlow.AddEdge(_CCAPeopleIntentNameSearchOperator, _DictionaryLookupOperator);
		operatorFlow.AddEdge(_DictionaryLookupOperator, _QLogStatsReaderOperator);
		operatorFlow.AddEdge(_QLogStatsReaderOperator, _QueryClassifierOperator);
		operatorFlow.AddEdge(_QueryClassifierOperator, _OrigQueryWordBreakerOperator);
		operatorFlow.AddEdge(_OrigQueryWordBreakerOperator, _QueryTransformOperator);
		operatorFlow.AddEdge(_QueryTransformOperator, _QueryRouterOperator);
		operatorFlow.AddEdge(_QueryRouterOperator, _ResultsMixerOperator);
		operatorFlow.AddEdge(_ResultsMixerOperator, _LayoutsSelectorOperator);
		operatorFlow.AddEdge(_LayoutsSelectorOperator, base.OutputOperator);
		return operatorFlow;
	}

	protected override void SetupExecutors()
	{
		_TenantIndexSystemMappingQueryExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<TenantIndexSystemMappingQueryOperator>(_TenantIndexSystemMappingQueryOperator, base.InputHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		_KQLExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<KeywordQueryParserOperator>(_KQLOperator, _TenantIndexSystemMappingQueryExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_QueryLanguageConditionalResultHolder = base.ExecutorFactory.CreateExecutorHolder(_KQLExecutor.OutputProperties.RecordSetType);
		_QueryLanguageDetectionExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<QueryLanguageDetectionOperator>(_QueryLanguageDetectionOperator, _QueryLanguageConditionalResultHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		_ContextConditionCalculatorExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<ContextConditionCalculatorOperator>(_ContextConditionCalculatorOperator, _QueryLanguageDetectionExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_ContextConditionCalculatorResultHolder = base.ExecutorFactory.CreateExecutorHolder(_ContextConditionCalculatorExecutor.OutputProperties.RecordSetType);
		_WordBreakerExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<WordBreakerOperator>(_WordBreakerOperator, _ContextConditionCalculatorResultHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		_CCAPeopleIntentNameSearchExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<CCAPeopleIntentNameSearchOperator>(_CCAPeopleIntentNameSearchOperator, _WordBreakerExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_DictionaryLookupExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DictionaryLookupOperator>(_DictionaryLookupOperator, _CCAPeopleIntentNameSearchExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_QLogStatsReaderExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<QLogStatsReaderOperator>(_QLogStatsReaderOperator, _DictionaryLookupExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_QueryClassifierExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<QueryClassifierOperator>(_QueryClassifierOperator, _QLogStatsReaderExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_QueryRulesConditionalResultHolder = base.ExecutorFactory.CreateExecutorHolder(_QueryClassifierExecutor.OutputProperties.RecordSetType);
		_OrigQueryWordBreakerExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<WordBreakerOperator>(_OrigQueryWordBreakerOperator, _QueryRulesConditionalResultHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		_QueryTransformExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<QueryTransformOperator>(_QueryTransformOperator, _OrigQueryWordBreakerExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_QueryRouterExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<QueryRouterOperator>(_QueryRouterOperator, _QueryTransformExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_ResultsMixerExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<ResultsMixerOperator>(_ResultsMixerOperator, _QueryRouterExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_LayoutsSelectorExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<LayoutsSelectorOperator>(_LayoutsSelectorOperator, _ResultsMixerExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_ResultFieldPos = _LayoutsSelectorExecutor.OutputProperties.RecordSetType.RecordType.Position("Result");
		base.OutputProperties = _LayoutsSelectorExecutor.OutputProperties;
	}

	protected override IRecord ExecuteCore(IRecord inputRecord)
	{
		throw new NotImplementedException();
	}

	protected override IRecord ExecuteCore(KeywordQueryProperties keywordProperties)
	{
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		IRecord val = PopulateInputRecord(keywordProperties);
		IRecord val2 = base.InputHolder.ProcessRecord(val);
		QueryExecutionContext queryExecutionContext = GetQueryExecutionContext(val2);
		if (queryExecutionContext == null)
		{
			return null;
		}
		StartTimer("TenantIndexSystemMapping");
		val2 = _TenantIndexSystemMappingQueryExecutor.ProcessProducerRecord(val2);
		StopTimer("TenantIndexSystemMapping");
		IReadOnlyPropertyCollection queryProperties = queryExecutionContext.Configuration.QueryProperties;
		StartTimer("QueryRuleConditionMatching");
		val2 = ParseOriginalQuery(keywordProperties, queryExecutionContext, val2);
		val2 = _QueryLanguageDetectionExecutor.ProcessProducerRecord(val2);
		if (!ApplyQueryTemplate(keywordProperties))
		{
			return null;
		}
		string queryTextForClassification = ((QueryProperties)keywordProperties).OriginalQueryText;
		if (!DisableQueryRules(queryProperties, ref queryTextForClassification))
		{
			val2 = MatchQueryRuleConditions(val2, queryProperties, queryTextForClassification);
		}
		val2 = _QueryRulesConditionalResultHolder.ProcessRecord(val2);
		val2 = ProcessOriginalQueryTree(queryExecutionContext, val2);
		StopTimer("QueryRuleConditionMatching");
		ThrowIfTimedOut();
		StartTimer("QueryTransformer");
		val2 = _QueryTransformExecutor.ProcessProducerRecord(val2);
		StopTimer("QueryTransformer");
		ThrowIfTimedOut();
		DateTime now = DateTime.Now;
		val2 = _QueryRouterExecutor.ProcessProducerRecord(val2);
		StartTimer("QueryRouter", now);
		StopTimer("QueryRouter");
		ThrowIfTimedOut();
		StartTimer("ResultsMixer");
		val2 = _ResultsMixerExecutor.ProcessProducerRecord(val2);
		StopTimer("ResultsMixer");
		ThrowIfTimedOut();
		StartTimer("LayoutsSelector");
		val2 = _LayoutsSelectorExecutor.ProcessProducerRecord(val2);
		StopTimer("LayoutsSelector");
		StartTimer("QueryLogging");
		if (_ResultFieldPos >= 0)
		{
			object value = ((IFieldTuple)val2)[_ResultFieldPos].Value;
			ResultTableCollection val3 = (ResultTableCollection)((value is ResultTableCollection) ? value : null);
			QueryLogProcessor val4 = new QueryLogProcessor(base.QueryPipelineService.SearchApplication);
			QueryProperties val5 = (QueryProperties)(object)((queryProperties is QueryProperties) ? queryProperties : null);
			val4.RecordPageImpression(val5, val3);
		}
		StopTimer("QueryLogging");
		return val2;
	}

	private IRecord PopulateInputRecord(KeywordQueryProperties keywordProperties)
	{
		IUpdateableRecord singleInput = GetSingleInput();
		foreach (FieldOccurrence item in (IEnumerable<FieldOccurrence>)((IRecord)singleInput).Descriptor.Type)
		{
			if (item.Name.Equals("PartitionId", StringComparison.Ordinal) || item.Name.Equals("TenantId", StringComparison.Ordinal))
			{
				Guid guid = Guid.Empty;
				if (((QueryProperties)keywordProperties).ContainsKey("PartitionId"))
				{
					guid = (Guid)((QueryProperties)keywordProperties)["PartitionId"];
				}
				singleInput[item.Position].Value = (guid.Equals(Guid.Empty) ? ((object)QueryPipelineComponent.DefaultTenantId) : ((QueryProperties)keywordProperties)["PartitionId"]);
			}
			else if (item.Name.Equals("Culture", StringComparison.Ordinal))
			{
				object obj = null;
				((QueryProperties)keywordProperties).TryGetValue(item.Name, ref obj);
				singleInput[item.Position].Value = ((obj != null) ? obj.ToString() : obj);
			}
			else if (((QueryProperties)keywordProperties).ContainsKey(item.Name))
			{
				singleInput[item.Position].Value = ((QueryProperties)keywordProperties)[item.Name];
			}
		}
		singleInput["language"].Value = QueryPipelineComponent.MapCultureToLanguage((IReadOnlyPropertyCollection)(object)keywordProperties);
		int num = ((IRecord)singleInput).Descriptor.Type.Position("PropertyBag");
		if (num >= 0)
		{
			IUpdateableField obj2 = singleInput[num];
			IUpdateableBucketField val = (IUpdateableBucketField)(object)((obj2 is IUpdateableBucketField) ? obj2 : null);
			if (val != null)
			{
				if (((QueryProperties)keywordProperties).ContainsKey("QueryDateTimeCulture"))
				{
					ULS.SendTraceTag(18133791u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ProductivitySearchFlowExecutor: Culture Setting {0} to {1}", "QueryDateTimeCulture", ((QueryProperties)keywordProperties)["QueryDateTimeCulture"]);
					val.AddField("QueryDateTimeCulture", (IField)(object)StandardFields.GetPrimitiveInt32Field((int)((QueryProperties)keywordProperties)["QueryDateTimeCulture"]), (ITypeDescriptor)(object)BuiltInTypes.Int32Type);
				}
				if (((QueryProperties)keywordProperties).ContainsKey("FailOnParseException"))
				{
					object value = ((QueryProperties)keywordProperties)["FailOnParseException"];
					bool flag = Convert.ToBoolean(value);
					ULS.SendTraceTag(18360011u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ProductivitySearchFlowExecutor: Setting {0} to {1}", "FailOnParseException", ((QueryProperties)keywordProperties)["FailOnParseException"]);
					val.AddField("FailOnParseException", (IField)(object)StandardFields.GetPrimitiveBooleanField(flag), (ITypeDescriptor)(object)BuiltInTypes.BooleanType);
				}
				if (((QueryProperties)keywordProperties).ContainsKey("HasParseException"))
				{
					ULS.SendTraceTag(18653893u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ProductivitySearchFlowExecutor: Setting {0} to {1}", "HasParseException", ((QueryProperties)keywordProperties)["HasParseException"]);
					val.AddField("HasParseException", (IField)(object)StandardFields.GetPrimitiveBooleanField((bool)((QueryProperties)keywordProperties)["HasParseException"]), (ITypeDescriptor)(object)BuiltInTypes.BooleanType);
				}
				if (((QueryProperties)keywordProperties).ContainsKey("WordBreakerLanguage"))
				{
					ULS.SendTraceTag(20202845u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ProductivitySearchFlowExecutor: Setting {0} to {1}", "WordBreakerLanguage", ((QueryProperties)keywordProperties)["WordBreakerLanguage"]);
					val.AddField("WordBreakerLanguage", (IField)(object)StandardFields.GetStandardStringField(Convert.ToString(((QueryProperties)keywordProperties)["WordBreakerLanguage"])), (ITypeDescriptor)(object)BuiltInTypes.StringType);
				}
			}
		}
		return (IRecord)(object)singleInput;
	}

	private QueryExecutionContext GetQueryExecutionContext(IRecord record)
	{
		Guid correlationId = GetCorrelationId(record);
		if (correlationId == Guid.Empty)
		{
			ULS.SendTraceTag(1437846u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ProductivitySearchFlowExecutor: Cannot retrieve query execution context. CorrelationId is null or empty.");
			return null;
		}
		QueryExecutionContext queryExecutionContext = base.QueryPipelineService.GetQueryExecutionContext(correlationId);
		if (queryExecutionContext == null)
		{
			ULS.SendTraceTag(1437847u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ProductivitySearchFlowExecutor: Cannot retrieve query execution context for CorrelationId={0}.", correlationId);
			return null;
		}
		return queryExecutionContext;
	}

	private Guid GetCorrelationId(IRecord record)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if ((int)(IGuidField)((IFieldTuple)record)[_CorrelationIdInputFieldPosition] != 0)
		{
			Guid? guidValue = ((IGuidField)((IFieldTuple)record)[_CorrelationIdInputFieldPosition]).GuidValue;
			result = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
		}
		return result;
	}

	private IRecord ParseOriginalQuery(KeywordQueryProperties keywordProperties, QueryExecutionContext executionContext, IRecord record)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(((QueryProperties)keywordProperties).OriginalQueryText))
		{
			((QueryProperties)keywordProperties).OriginalQueryText = ((QueryProperties)keywordProperties).QueryText;
		}
		ISearchProvider val = null;
		ISource source = executionContext.Configuration.GetSource(((QueryProperties)keywordProperties).SourceId);
		if (source != null)
		{
			val = (ISearchProvider)(object)executionContext.Configuration.GetSearchProvider(source.ProviderId);
		}
		if (val != null && val.Id != SearchProvider.OpenSearchProviderGuid)
		{
			if (keywordProperties.EnableFQL)
			{
				IField obj = ((IFieldTuple)record)[_QueryTreeFieldPosition];
				IUpdateableTreeNodeField val2 = (IUpdateableTreeNodeField)(object)((obj is IUpdateableTreeNodeField) ? obj : null);
				TreeNode val3 = null;
				if (!SPKillSwitch.IsActivated(KillSwitchUseFqlInPSFlowExecutor, "05/08/2017", "Use FQL parser in ParserExecutor."))
				{
					Guid tenantId = Guid.Empty;
					if (_TenantIdFieldPosition >= 0 && (int)(IGuidField)((IFieldTuple)record)[_TenantIdFieldPosition] != 0)
					{
						Guid? guidValue = ((IGuidField)((IFieldTuple)record)[_TenantIdFieldPosition]).GuidValue;
						tenantId = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
					}
					Guid siteCollectionId = Guid.Empty;
					if (_SiteIdFieldPosition >= 0 && (int)(IGuidField)((IFieldTuple)record)[_SiteIdFieldPosition] != 0)
					{
						Guid? guidValue2 = ((IGuidField)((IFieldTuple)record)[_SiteIdFieldPosition]).GuidValue;
						siteCollectionId = (guidValue2.HasValue ? guidValue2.Value : Guid.Empty);
					}
					string indexSystem = null;
					if ((int)(IStringField)record["IndexSystem"] != 0)
					{
						indexSystem = ((IStringField)record["IndexSystem"]).StringValue;
					}
					ISchemaCatalogLookup schemaLookup = ((ISchemaService)base.QueryPipelineService).GetSchemaLookup();
					FqlParser fqlParser = new FqlParser();
					val3 = fqlParser.Parse(((QueryProperties)keywordProperties).OriginalQueryText, schemaLookup, tenantId, siteCollectionId, indexSystem);
				}
				else
				{
					val3 = TreeNodeFunctions.ParseFql(((QueryProperties)keywordProperties).OriginalQueryText);
				}
				val2.TreeNode = TreeNodeFunctions.NormalizeURLs(val3);
			}
			else
			{
				record = _KQLExecutor.ProcessProducerRecord(record);
			}
		}
		executionContext.OriginalQuery = ((QueryProperties)keywordProperties).OriginalQueryText;
		record = _QueryLanguageConditionalResultHolder.ProcessRecord(record);
		return record;
	}

	private bool ApplyQueryTemplate(KeywordQueryProperties keywordProperties)
	{
		if (!string.IsNullOrEmpty(((QueryProperties)keywordProperties).QueryTemplate))
		{
			string queryTemplate = ((QueryProperties)keywordProperties).QueryTemplate;
			string text = QueryTemplateHelper.ReplaceParametersInTemplate(queryTemplate, (Dictionary<string, object>)null, (IReadOnlyPropertyCollection)(object)keywordProperties, false, (List<string>)null, (Guid?)null);
			if (text == null)
			{
				ULS.SendTraceTag(1888792u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ProductivitySearchFlowExecutor: Unable to apply query template to query.");
				return false;
			}
			ULS.SendTraceTag(2483918u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ProductivitySearchFlowExecutor: New request: Query template transformed query.");
			((QueryProperties)keywordProperties).QueryText = text;
		}
		return true;
	}

	private string ConvertParameterToOptional(string querytemplate, string parameter, string replacement)
	{
		if (string.IsNullOrEmpty(querytemplate) || string.IsNullOrEmpty(parameter))
		{
			return querytemplate;
		}
		int num = 0;
		int length = parameter.Length;
		int num2 = querytemplate.IndexOf(parameter, StringComparison.OrdinalIgnoreCase);
		StringBuilder stringBuilder = new StringBuilder(querytemplate.Length);
		while (num2 >= 0)
		{
			stringBuilder.Append(querytemplate, num, num2 - num);
			stringBuilder.Append(replacement);
			num = num2 + length;
			num2 = querytemplate.IndexOf(parameter, num, StringComparison.OrdinalIgnoreCase);
		}
		stringBuilder.Append(querytemplate, num, querytemplate.Length - num);
		return stringBuilder.ToString();
	}

	private bool DisableQueryRules(IReadOnlyPropertyCollection queryProperties, ref string queryTextForClassification)
	{
		if (queryProperties.ContainsKey("EnableQueryRules") && !(bool)queryProperties["EnableQueryRules"])
		{
			return true;
		}
		if (!queryProperties.ContainsKey("EnableFQL") || !(bool)queryProperties["EnableFQL"])
		{
			queryTextForClassification = QueryPipelineFunctions.TryGetNoSyntaxQueryText(queryTextForClassification);
		}
		else
		{
			queryTextForClassification = null;
		}
		return false;
	}

	private IRecord MatchQueryRuleConditions(IRecord record, IReadOnlyPropertyCollection queryProperties, string queryTextForClassification)
	{
		record = _ContextConditionCalculatorExecutor.ProcessProducerRecord(record);
		IUpdateableRecord holder = _ContextConditionCalculatorResultHolder.Holder;
		record = _ContextConditionCalculatorResultHolder.ProcessRecord(record);
		if (!string.IsNullOrEmpty(queryTextForClassification))
		{
			holder[_TextualQueryTextFieldPosition].Value = TextualFunctions.ToTextual(queryTextForClassification);
			holder[_LangFieldPosition].Value = QueryPipelineComponent.MapCultureToLanguage(queryProperties);
			record = _WordBreakerExecutor.ProcessProducerRecord(record);
			record = _CCAPeopleIntentNameSearchExecutor.ProcessProducerRecord(record);
			record = _DictionaryLookupExecutor.ProcessProducerRecord(record);
			record = _QLogStatsReaderExecutor.ProcessProducerRecord(record);
			record = _QueryClassifierExecutor.ProcessProducerRecord(record);
		}
		else
		{
			holder[_TextualQueryTextFieldPosition].Value = null;
		}
		return record;
	}

	private IRecord ProcessOriginalQueryTree(QueryExecutionContext executionContext, IRecord record)
	{
		record = _OrigQueryWordBreakerExecutor.ProcessProducerRecord(record);
		IRecord val = null;
		QueryPipelineFlowExecutor queryPipelineFlowExecutor = null;
		try
		{
			queryPipelineFlowExecutor = ((QueryPipelineComponent)base.QueryPipelineService).GetExecutorForFlow("LinguisticPSFlowQueryProcessingExecutor");
			if (queryPipelineFlowExecutor != null)
			{
				val = queryPipelineFlowExecutor.Execute(record);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2233674u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ProductivitySearchFlowExecutor. Exception: " + Logs.ExceptionInfo(ex));
			throw;
		}
		finally
		{
			if (queryPipelineFlowExecutor != null)
			{
				((QueryPipelineComponent)base.QueryPipelineService).ReleaseExecutorForFlow("LinguisticPSFlowQueryProcessingExecutor", queryPipelineFlowExecutor);
			}
		}
		if (val != null)
		{
			IField obj = ((IFieldTuple)val)[_QueryTreeFieldPosition];
			ITreeNodeField val2 = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
			executionContext.OriginalQueryTree = val2.TreeNode;
			executionContext.OriginalTextualQuery = val2.TextualView;
		}
		else
		{
			IField obj2 = ((IFieldTuple)record)[_QueryTreeFieldPosition];
			ITreeNodeField val3 = (ITreeNodeField)(object)((obj2 is ITreeNodeField) ? obj2 : null);
			executionContext.OriginalQueryTree = val3.TreeNode;
			executionContext.OriginalTextualQuery = val3.TextualView;
		}
		return record;
	}
}
