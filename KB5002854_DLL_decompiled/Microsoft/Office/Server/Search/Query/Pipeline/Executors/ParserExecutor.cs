using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.Evaluation.Processing.Executor;
using Microsoft.Ceres.InteractionEngine.DataModel.Types;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;
using Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

public class ParserExecutor : QueryPipelineFlowExecutor
{
	public const string DuplicatesQueryFieldName = "DuplicatesQuery";

	public const string TrimDuplicatesIncludeIdFieldName = "TrimDuplicatesIncludeId";

	public const string UseFqlFieldName = "UseFql";

	public const string QueryTreeFieldName = "QueryTree";

	public const string QueryFieldName = "Query";

	public const string SearchTermsFieldName = "SearchTerms";

	public const string CultureFieldName = "Culture";

	public const string LanguageFieldName = "language";

	public const string DetectedLanguageRankingFieldName = "DetectedLanguageRanking";

	public const string SelectPropertiesFieldName = "SelectProperties";

	public const string RefinersListFieldName = "RefinersList";

	public const string RefinersFromSharePointFieldName = "RefinersFromSharePoint";

	public const string CustomRefinementIntervalsFieldName = "CustomRefinementIntervals";

	public const string SearchApplicationIdFieldName = "SearchApplicationId";

	public const string HiddenConstraintsFieldName = "HiddenConstraints";

	public const string CollapseSpecificationFieldName = "CollapseSpecification";

	public const string CorrelationIdFieldName = "CorrelationId";

	public const string TenantIdFieldName = "TenantId";

	public const string SiteIdFieldName = "SiteId";

	public const string IndexSystemFieldName = "IndexSystem";

	public const string ParentCorrelationIdFieldName = "ParentCorrelationId";

	public const string RefinementFiltersFieldName = "RefinementFilters";

	public const string PropertiesFieldName = "PropertyBag";

	private const string DiscoveredTimeFieldName = "DiscoveredTime";

	private const string ContentModifiedTimeFieldName = "ContentModifiedTime";

	private static string[] _multivalueSelectPropertiesArray = new string[13]
	{
		"Author", "Interests", "Memberships", "OrgNames", "OrgParentNames", "OrgParentUrls", "OrgUrls", "PastProjects", "Responsibilities", "Schools",
		"SectionIndexes", "SectionNames", "Skills"
	};

	private static HashSet<string> _multivalueSelectProperties = new HashSet<string>(_multivalueSelectPropertiesArray);

	private static readonly Guid KillSwitchUseFqlInParserExecutor = new Guid("90295919-EF48-40EA-A428-2C0FE8DF4808");

	private KeywordQueryParserOperator _KQLOperator;

	private KeywordQueryParserOperator _ParseHiddenConstraintsOperator;

	private ExternalContentFilterOperator _ExternalContentFilterOperator;

	private DuplicateRetrievalOperator _DuplicateRetrievalOperator;

	private DrillDownOperator _DrillDownOperator;

	private RefinementIntervalSplitOperator _RefinementIntervalSplitOperator;

	private ProducerOperatorExecutor<KeywordQueryParserOperator> _KQLExecutor;

	private ProducerOperatorExecutor<KeywordQueryParserOperator> _ParseHiddenConstraintsExecutor;

	private ProducerOperatorExecutor<ExternalContentFilterOperator> _ExternalContentFilterExecutor;

	private ProducerOperatorExecutor<DuplicateRetrievalOperator> _DuplicateRetrievalExecutor;

	private ProducerOperatorExecutor<DrillDownOperator> _DrillDownExecutor;

	private ProducerOperatorExecutor<RefinementIntervalSplitOperator> _RefinementIntervalSplitExecutor;

	private int _DuplicatesQueryFieldPosition;

	private int _TrimDuplicatesIncludeIdFieldPosition;

	private int _UseFqlFieldPosition;

	private int _QueryFieldPosition;

	private int _QueryTreeFieldPosition;

	private int _SearchTermsFieldPosition;

	private int _CultureFieldPosition;

	private int _languageFieldPosition;

	private int _DetectedLanguageRankingFieldPosition;

	private int _SelectPropertiesFieldPosition;

	private int _RefinersListFieldPosition;

	private int _RefinersFromSharePointFieldPosition;

	private int _HiddenConstraintsFieldPosition;

	private int _ParentCorrelationIdFieldPosition;

	private int _TenantIdFieldPosition;

	private int _SiteIdFieldPosition;

	private int _IndexSystemFieldPosition;

	public string HiddenConstraints { get; set; }

	internal ParserExecutor(FlowExecutorDescriptor descriptor, OperatorExecutorFactory operatorExecutorFactory, IQueryPipelineService queryPipelineService)
		: base(descriptor, operatorExecutorFactory, queryPipelineService)
	{
		SetupOperators();
		_DuplicatesQueryFieldPosition = base.InputOperator.Descriptor.RecordType.Position("DuplicatesQuery");
		_TrimDuplicatesIncludeIdFieldPosition = base.InputOperator.Descriptor.RecordType.Position("TrimDuplicatesIncludeId");
		_UseFqlFieldPosition = base.InputOperator.Descriptor.RecordType.Position("UseFql");
		_QueryFieldPosition = base.InputOperator.Descriptor.RecordType.Position("Query");
		_QueryTreeFieldPosition = base.InputOperator.Descriptor.RecordType.Position("QueryTree");
		_SearchTermsFieldPosition = base.InputOperator.Descriptor.RecordType.Position("SearchTerms");
		_CultureFieldPosition = base.InputOperator.Descriptor.RecordType.Position("Culture");
		_languageFieldPosition = base.InputOperator.Descriptor.RecordType.Position("language");
		_DetectedLanguageRankingFieldPosition = base.InputOperator.Descriptor.RecordType.Position("DetectedLanguageRanking");
		_SelectPropertiesFieldPosition = base.InputOperator.Descriptor.RecordType.Position("SelectProperties");
		_RefinersListFieldPosition = base.InputOperator.Descriptor.RecordType.Position("RefinersList");
		_RefinersFromSharePointFieldPosition = base.InputOperator.Descriptor.RecordType.Position("RefinersFromSharePoint");
		_HiddenConstraintsFieldPosition = base.InputOperator.Descriptor.RecordType.Position("HiddenConstraints");
		_ParentCorrelationIdFieldPosition = base.InputOperator.Descriptor.RecordType.Position("ParentCorrelationId");
		_TenantIdFieldPosition = base.InputOperator.Descriptor.RecordType.Position("TenantId");
		_SiteIdFieldPosition = base.InputOperator.Descriptor.RecordType.Position("SiteId");
		_IndexSystemFieldPosition = base.InputOperator.Descriptor.RecordType.Position("IndexSystem");
	}

	private void SetupOperators()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		_KQLOperator = new KeywordQueryParserOperator
		{
			QueryTreeFieldName = "QueryTree",
			QueryTextFieldName = "Query",
			SearchApplicationIdFieldName = "SearchApplicationId",
			DuplicatesQueryFieldName = "DuplicatesQuery",
			SearchTermsFieldName = "SearchTerms"
		};
		_ParseHiddenConstraintsOperator = new KeywordQueryParserOperator
		{
			QueryTreeFieldName = "QueryTree",
			QueryTextFieldName = "HiddenConstraints",
			SearchApplicationIdFieldName = "SearchApplicationId",
			DuplicatesQueryFieldName = "DuplicatesQuery",
			SearchTermsFieldName = "SearchTerms"
		};
		ExternalContentFilterOperator val = new ExternalContentFilterOperator();
		val.QueryTreeFieldName = "QueryTree";
		val.PropertiesFieldName = "PropertyBag";
		_ExternalContentFilterOperator = val;
		_DuplicateRetrievalOperator = new DuplicateRetrievalOperator
		{
			QueryTreeFieldName = "QueryTree",
			DuplicatesQueryFieldName = "DuplicatesQuery",
			CollapseSpecificationFieldName = "CollapseSpecification",
			TrimDuplicatesIncludeIdFieldName = "TrimDuplicatesIncludeId",
			CorrelationIdFieldName = "CorrelationId",
			TenantIdFieldName = "TenantId",
			IndexSystemFieldName = "IndexSystem",
			SearchApplicationIdFieldName = "SearchApplicationId",
			LanguageField = "language"
		};
		DrillDownOperator val2 = new DrillDownOperator();
		val2.QueryTreeField = "QueryTree";
		val2.RefinementFiltersField = "RefinementFilters";
		_DrillDownOperator = val2;
		RefinementIntervalSplitOperator val3 = new RefinementIntervalSplitOperator();
		val3.CustomRefinersField = "CustomRefinementIntervals";
		val3.RefinersField = "RefinersList";
		_RefinementIntervalSplitOperator = val3;
	}

	protected override OperatorGraph SetupGraph()
	{
		OperatorFlow operatorFlow = new OperatorFlow(base.InputOperator, _KQLOperator, _ParseHiddenConstraintsOperator, (OperatorBase)(object)_ExternalContentFilterOperator, _DuplicateRetrievalOperator, (OperatorBase)(object)_DrillDownOperator, (OperatorBase)(object)_RefinementIntervalSplitOperator, base.OutputOperator);
		operatorFlow.AddEdge(base.InputOperator, _KQLOperator);
		operatorFlow.AddEdge(_KQLOperator, _ParseHiddenConstraintsOperator);
		operatorFlow.AddEdge(_ParseHiddenConstraintsOperator, (OperatorBase)(object)_ExternalContentFilterOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_ExternalContentFilterOperator, _DuplicateRetrievalOperator);
		operatorFlow.AddEdge(_DuplicateRetrievalOperator, (OperatorBase)(object)_DrillDownOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_DrillDownOperator, (OperatorBase)(object)_RefinementIntervalSplitOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_RefinementIntervalSplitOperator, base.OutputOperator);
		return operatorFlow;
	}

	protected override TransformationSpecification CreateSpecification(IRecordSetTypeDescriptor inputDescriptor)
	{
		TransformationSpecification transformationSpecification = new TransformationSpecification();
		transformationSpecification.AddAll(0, inputDescriptor);
		if (!inputDescriptor.RecordType.Contains("SelectProperties"))
		{
			transformationSpecification.AddOwn("SelectProperties", (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), canBeNull: false);
		}
		if (!inputDescriptor.RecordType.Contains("language"))
		{
			transformationSpecification.AddOwn("language", (ITypeDescriptor)(object)BuiltInTypes.StringType, canBeNull: false);
		}
		if (!inputDescriptor.RecordType.Contains("Culture"))
		{
			transformationSpecification.AddOwn("Culture", (ITypeDescriptor)(object)BuiltInTypes.StringType, canBeNull: false);
		}
		if (!inputDescriptor.RecordType.Contains("DetectedLanguageRanking"))
		{
			transformationSpecification.AddOwn("DetectedLanguageRanking", (ITypeDescriptor)(object)BuiltInTypes.Int32Type, canBeNull: false);
		}
		if (!inputDescriptor.RecordType.Contains("SearchTerms"))
		{
			transformationSpecification.AddOwn("SearchTerms", (ITypeDescriptor)(object)BuiltInTypes.StringType, canBeNull: false);
		}
		if (!inputDescriptor.RecordType.Contains("RefinersList"))
		{
			transformationSpecification.AddOwn("RefinersList", (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), canBeNull: false);
		}
		if (!inputDescriptor.RecordType.Contains("DuplicatesQuery"))
		{
			transformationSpecification.AddOwn("DuplicatesQuery", (ITypeDescriptor)(object)BuiltInTypes.BooleanType, canBeNull: false);
		}
		if (!inputDescriptor.RecordType.Contains("CustomRefinementIntervals"))
		{
			transformationSpecification.AddOwn("CustomRefinementIntervals", (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)ProcessingEngineTypes.CustomRefinerType), canBeNull: false);
		}
		if (!inputDescriptor.RecordType.Contains("TrimDuplicatesIncludeId"))
		{
			transformationSpecification.AddOwn("TrimDuplicatesIncludeId", (ITypeDescriptor)(object)BuiltInTypes.Int64Type, canBeNull: false);
		}
		return transformationSpecification;
	}

	protected override void SetupExecutors()
	{
		_KQLExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<KeywordQueryParserOperator>(_KQLOperator, base.InputHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		_ParseHiddenConstraintsExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<KeywordQueryParserOperator>(_ParseHiddenConstraintsOperator, _KQLExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_ExternalContentFilterExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<ExternalContentFilterOperator>(_ExternalContentFilterOperator, _ParseHiddenConstraintsExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_DuplicateRetrievalExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DuplicateRetrievalOperator>(_DuplicateRetrievalOperator, _ExternalContentFilterExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_DrillDownExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DrillDownOperator>(_DrillDownOperator, _DuplicateRetrievalExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_RefinementIntervalSplitExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<RefinementIntervalSplitOperator>(_RefinementIntervalSplitOperator, _DrillDownExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		base.OutputProperties = _RefinementIntervalSplitExecutor.OutputProperties;
	}

	protected override IRecord ExecuteCore(KeywordQueryProperties keywordProperties)
	{
		throw new NotImplementedException();
	}

	protected override IRecord ExecuteCore(IRecord inputRecord)
	{
		IRecord val = base.InputHolder.ProcessRecord(inputRecord);
		StartTimer("Parsing");
		SetHiddenConstraints(val);
		val = RunInputAdapter(val);
		val = RunLanguageCodeMapper(val);
		val = RunParserRouter(val);
		val = _ParseHiddenConstraintsExecutor.ProcessProducerRecord(val);
		val = _ExternalContentFilterExecutor.ProcessProducerRecord(val);
		ValidateQueryNotEmpty(val);
		CheckAlertsQuery(val);
		val = RunDuplicateRetrievalRouter(val);
		val = _DrillDownExecutor.ProcessProducerRecord(val);
		val = RunFixRefinerFieldName(val);
		val = _RefinementIntervalSplitExecutor.ProcessProducerRecord(val);
		StopTimer("Parsing");
		return val;
	}

	private TreeNode AlertTreeNodeTime(AlertChangeType alertType, DateTime lastUpdateTime)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		ScopeNode val = new ScopeNode(((int)alertType == 2) ? "ContentModifiedTime" : "DiscoveredTime");
		RangeNode<DateTime> val2 = new RangeNode<DateTime>();
		val2.Start = lastUpdateTime;
		val2.End = DateTime.MaxValue;
		val2.StartInclusive = false;
		val2.EndInclusive = true;
		RangeNode<DateTime> node = val2;
		((UnaryNode)val).Node = (TreeNode)(object)node;
		return (TreeNode)(object)val;
	}

	private TreeNode AlertTreeNode(AlertChangeType alertType, DateTime lastUpdateTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		TreeNode val = null;
		if ((int)alertType == 3)
		{
			TreeNode val2 = AlertTreeNodeTime((AlertChangeType)1, lastUpdateTime);
			TreeNode val3 = AlertTreeNodeTime((AlertChangeType)2, lastUpdateTime);
			GroupNode val4 = (GroupNode)new OrNode();
			val4.AddNode(val2);
			val4.AddNode(val3);
			return (TreeNode)(object)val4;
		}
		return AlertTreeNodeTime(alertType, lastUpdateTime);
	}

	private void CheckAlertsQuery(IRecord record)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		QueryExecutionContext queryExecutionContext = GetQueryExecutionContext(record);
		if (queryExecutionContext == null)
		{
			return;
		}
		IReadOnlyPropertyCollection queryProperties = queryExecutionContext.Configuration.QueryProperties;
		KeywordQueryProperties val = (KeywordQueryProperties)(object)((queryProperties is KeywordQueryProperties) ? queryProperties : null);
		if (((QueryProperties)val).ContainsKey(SearchAlert.PropBagKey_AlertBaselineTime))
		{
			DateTime lastUpdateTime = (DateTime)((QueryProperties)val)[SearchAlert.PropBagKey_AlertBaselineTime];
			if (lastUpdateTime.CompareTo(DateTime.MinValue) == 1)
			{
				IField obj = ((IFieldTuple)record)[_QueryTreeFieldPosition];
				IUpdateableTreeNodeField val2 = (IUpdateableTreeNodeField)(object)((obj is IUpdateableTreeNodeField) ? obj : null);
				AlertChangeType alertType = (AlertChangeType)((QueryProperties)val)[SearchAlert.PropBagKey_ChangeType];
				TreeNode val3 = AlertTreeNode(alertType, lastUpdateTime);
				GroupNode val4 = (GroupNode)new AndNode();
				val4.AddNode(val3);
				val4.AddNode(val2.TreeNode);
				val2.TreeNode = (TreeNode)(object)val4;
			}
		}
	}

	private void SetHiddenConstraints(IRecord record)
	{
		if (HiddenConstraints != null)
		{
			IField obj = ((IFieldTuple)record)[_HiddenConstraintsFieldPosition];
			IUpdateableStringField val = (IUpdateableStringField)(object)((obj is IUpdateableStringField) ? obj : null);
			val.StringValue = HiddenConstraints;
		}
	}

	private void ValidateQueryNotEmpty(IRecord record)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		IField obj = ((IFieldTuple)record)[_QueryTreeFieldPosition];
		ITreeNodeField val = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
		if (val.TreeNode == null)
		{
			throw new CommonEvaluationException((Exception)new QueryEmptyException());
		}
	}

	private IRecord RunFixRefinerFieldName(IRecord record)
	{
		IUpdateableListField<string> val = ((IFieldTuple)record)[_RefinersListFieldPosition] as IUpdateableListField<string>;
		IField obj = ((IFieldTuple)record)[_RefinersFromSharePointFieldPosition];
		IStringField val2 = (IStringField)(object)((obj is IStringField) ? obj : null);
		val.List = StringFunctions.Matches(val2.StringValue, "[^,(]+(\\(([^)]+)\\))?");
		return record;
	}

	private IRecord RunDuplicateRetrievalRouter(IRecord record)
	{
		IField obj = ((IFieldTuple)record)[_DuplicatesQueryFieldPosition];
		IBooleanField val = (IBooleanField)(object)((obj is IBooleanField) ? obj : null);
		IField obj2 = ((IFieldTuple)record)[_TrimDuplicatesIncludeIdFieldPosition];
		IInt64Field val2 = (IInt64Field)(object)((obj2 is IInt64Field) ? obj2 : null);
		if (val.BooleanValue || val2.Int64Value > 0)
		{
			record = _DuplicateRetrievalExecutor.ProcessProducerRecord(record);
		}
		return record;
	}

	private IRecord RunParserRouter(IRecord record)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		QueryExecutionContext queryExecutionContext = GetQueryExecutionContext(record);
		if (queryExecutionContext != null)
		{
			IField obj = ((IFieldTuple)record)[_QueryFieldPosition];
			IStringField val = (IStringField)(object)((obj is IStringField) ? obj : null);
			if (!string.IsNullOrEmpty(queryExecutionContext.OriginalQuery) && queryExecutionContext.OriginalQueryTree != null && string.Compare(queryExecutionContext.OriginalQuery, val.StringValue, StringComparison.OrdinalIgnoreCase) == 0)
			{
				IField obj2 = ((IFieldTuple)record)[_QueryTreeFieldPosition];
				IUpdateableTreeNodeField val2 = (IUpdateableTreeNodeField)(object)((obj2 is IUpdateableTreeNodeField) ? obj2 : null);
				val2.TreeNode = queryExecutionContext.OriginalQueryTree;
				return record;
			}
		}
		IField obj3 = ((IFieldTuple)record)[_UseFqlFieldPosition];
		IBooleanField val3 = (IBooleanField)(object)((obj3 is IBooleanField) ? obj3 : null);
		if (val3.BooleanValue)
		{
			ULS.SendTraceTag(21538579u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FQL query");
			IField obj4 = ((IFieldTuple)record)[_QueryFieldPosition];
			IStringField val4 = (IStringField)(object)((obj4 is IStringField) ? obj4 : null);
			IField obj5 = ((IFieldTuple)record)[_QueryTreeFieldPosition];
			IUpdateableTreeNodeField val5 = (IUpdateableTreeNodeField)(object)((obj5 is IUpdateableTreeNodeField) ? obj5 : null);
			TreeNode val6 = null;
			if (!SPKillSwitch.IsActivated(KillSwitchUseFqlInParserExecutor, "05/08/2017", "Use FQL parser in ParserExecutor."))
			{
				Guid tenantId = Guid.Empty;
				if ((int)(IGuidField)((IFieldTuple)record)[_TenantIdFieldPosition] != 0)
				{
					Guid? guidValue = ((IGuidField)((IFieldTuple)record)[_TenantIdFieldPosition]).GuidValue;
					tenantId = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
				}
				Guid siteCollectionId = Guid.Empty;
				if ((int)(IGuidField)((IFieldTuple)record)[_SiteIdFieldPosition] != 0)
				{
					Guid? guidValue2 = ((IGuidField)((IFieldTuple)record)[_SiteIdFieldPosition]).GuidValue;
					siteCollectionId = (guidValue2.HasValue ? guidValue2.Value : Guid.Empty);
				}
				string indexSystem = null;
				if ((int)(IStringField)((IFieldTuple)record)[_IndexSystemFieldPosition] != 0)
				{
					indexSystem = ((IStringField)((IFieldTuple)record)[_IndexSystemFieldPosition]).StringValue;
				}
				ISchemaCatalogLookup schemaLookup = ((ISchemaService)base.QueryPipelineService).GetSchemaLookup();
				FqlParser fqlParser = new FqlParser();
				val6 = fqlParser.Parse(val4.StringValue, schemaLookup, tenantId, siteCollectionId, indexSystem);
			}
			else
			{
				val6 = TreeNodeFunctions.ParseFql(val4.StringValue);
			}
			val5.TreeNode = TreeNodeFunctions.NormalizeURLs(val6);
			IField obj6 = ((IFieldTuple)record)[_SearchTermsFieldPosition];
			IUpdateableStringField val7 = (IUpdateableStringField)(object)((obj6 is IUpdateableStringField) ? obj6 : null);
			val7.StringValue = "";
		}
		else
		{
			record = _KQLExecutor.ProcessProducerRecord(record);
		}
		return record;
	}

	private IRecord RunLanguageCodeMapper(IRecord record)
	{
		IField obj = ((IFieldTuple)record)[_CultureFieldPosition];
		IStringField val = (IStringField)(object)((obj is IStringField) ? obj : null);
		string stringValue = val.StringValue;
		IField obj2 = ((IFieldTuple)record)[_languageFieldPosition];
		IUpdateableStringField val2 = (IUpdateableStringField)(object)((obj2 is IUpdateableStringField) ? obj2 : null);
		val2.StringValue = LanguageFunctions.ToLanguageCode(stringValue);
		IField obj3 = ((IFieldTuple)record)[_DetectedLanguageRankingFieldPosition];
		IUpdateableInt32Field val3 = (IUpdateableInt32Field)(object)((obj3 is IUpdateableInt32Field) ? obj3 : null);
		if (stringValue == null || stringValue.Length == 0)
		{
			val3.Int32Value = LanguageFunctions.ToCultureIdentifier("en");
		}
		else
		{
			val3.Int32Value = LanguageFunctions.ToCultureIdentifier(val2.StringValue);
		}
		return record;
	}

	private IRecord RunInputAdapter(IRecord record)
	{
		if (!(((IFieldTuple)record)[_SelectPropertiesFieldPosition] is IUpdateableListField<string> val) || val.List == null)
		{
			return record;
		}
		for (int i = 0; i < val.List.Count; i++)
		{
			if (_multivalueSelectProperties.Contains(val.List[i]))
			{
				val.List[i] = val.List[i] + "[]";
			}
		}
		return record;
	}

	private QueryExecutionContext GetQueryExecutionContext(IRecord record)
	{
		Guid correlationId = GetCorrelationId(record);
		if (correlationId == Guid.Empty)
		{
			ULS.SendTraceTag(1888790u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ProductivitySearchFlowExecutor: Cannot retrieve query execution context. ParentCorrelationId is null or empty.");
			return null;
		}
		QueryExecutionContext queryExecutionContext = base.QueryPipelineService.GetQueryExecutionContext(correlationId);
		if (queryExecutionContext == null)
		{
			ULS.SendTraceTag(1888791u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ParserExecutor: Cannot retrieve query execution context for ParentCorrelationId={0}.", correlationId);
			return null;
		}
		return queryExecutionContext;
	}

	private Guid GetCorrelationId(IRecord record)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if ((int)(IGuidField)((IFieldTuple)record)[_ParentCorrelationIdFieldPosition] != 0)
		{
			Guid? guidValue = ((IGuidField)((IFieldTuple)record)[_ParentCorrelationIdFieldPosition]).GuidValue;
			result = (guidValue.HasValue ? guidValue.Value : Guid.Empty);
		}
		return result;
	}
}
