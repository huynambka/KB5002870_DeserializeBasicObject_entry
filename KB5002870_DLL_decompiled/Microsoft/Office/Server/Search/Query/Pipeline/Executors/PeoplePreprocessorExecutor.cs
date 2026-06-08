using System;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing.Executor;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal class PeoplePreprocessorExecutor : QueryPipelineFlowExecutor
{
	public const string DuplicatesQueryFieldName = "DuplicatesQuery";

	public const string TrimDuplicatesIncludeIdFieldName = "TrimDuplicatesIncludeId";

	public const string UseFqlFieldName = "UseFql";

	public const string QueryTreeFieldName = "QueryTree";

	public const string QueryFieldName = "Query";

	public const string SearchTermsFieldName = "SearchTerms";

	public const string CultureFieldName = "Culture";

	public const string EnablePhoneticFieldName = "EnablePhonetic";

	public const string EnableNicknamesFieldName = "EnableNicknames";

	public const string LanguageFieldName = "language";

	public const string DetectedLanguageRankingFieldName = "DetectedLanguageRanking";

	public const string SelectPropertiesFieldName = "SelectProperties";

	public const string RankingModelIdFieldName = "RankingModelId";

	public const string RefinersListFieldName = "RefinersList";

	public const string RefinersFromSharePointFieldName = "RefinersFromSharePoint";

	public const string CustomRefinementIntervalsFieldName = "CustomRefinementIntervals";

	public const string SearchApplicationIdFieldName = "SearchApplicationId";

	public const string HiddenConstraintsFieldName = "HiddenConstraints";

	public const string CollapseSpecificationFieldName = "CollapseSpecification";

	public const string CorrelationIdFieldName = "CorrelationId";

	public const string ParentCorrelationIdFieldName = "ParentCorrelationId";

	public const string RefinementFiltersFieldName = "RefinementFilters";

	public const string PartitionIdFieldName = "PartitionId";

	public const string MergeWithDefaultPartitionFieldName = "MergeWithDefaultPartition";

	public const string SummaryLengthFieldName = "SummaryLength";

	public const string MaxSnippetLengthFieldName = "MaxSnippetLength";

	public const string DesiredSnippetLengthFieldName = "DesiredSnippetLength";

	public const string ResultTableCollectionFieldName = "result";

	public const string SecurityFieldName = "docacl";

	public const string PluggableSecurityTrimFieldName = "PluggableSecurityTrim";

	public static readonly Guid PeopleSourceGuid = new Guid("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31");

	private int _ParentCorrelationIdFieldPos = -1;

	private CCAPeopleCoreNameSearchOperator _CCAPeopleCoreNameSearchOperator;

	private PeopleNickNamesOperator _PeopleNickNamesOperator;

	private PeopleRecallOperator _PeopleRecallOperator;

	private ProducerOperatorExecutor<CCAPeopleCoreNameSearchOperator> _CCAPeopleCoreNameSearchExecutor;

	private ProducerOperatorExecutor<PeopleNickNamesOperator> _PeopleNickNamesExecutor;

	private ProducerOperatorExecutor<PeopleRecallOperator> _PeopleRecallExecutor;

	internal PeoplePreprocessorExecutor(FlowExecutorDescriptor descriptor, OperatorExecutorFactory operatorExecutorFactory, IQueryPipelineService queryPipelineService)
		: base(descriptor, operatorExecutorFactory, queryPipelineService)
	{
		SetupOperators();
	}

	private void SetupOperators()
	{
		_CCAPeopleCoreNameSearchOperator = new CCAPeopleCoreNameSearchOperator
		{
			InputField = "QueryTree",
			EnablePhoneticsField = "EnablePhonetic"
		};
		_PeopleNickNamesOperator = new PeopleNickNamesOperator
		{
			InputField = "QueryTree",
			SearchApplicationIdField = "SearchApplicationId",
			LanguageField = "Culture",
			EnableNicknamesField = "EnableNicknames",
			TenantIdField = "TenantId",
			RankingModelIdField = "RankingModelId",
			CorrelationIdField = "CorrelationId",
			ParentCorrelationIdField = "ParentCorrelationId",
			AnnotationName = "token",
			EntityName = "PeopleNickNames",
			EntityType = "semantic",
			AttributeName = "Pronunciations"
		};
		_PeopleRecallOperator = new PeopleRecallOperator
		{
			InputField = "QueryTree"
		};
	}

	protected override OperatorGraph SetupGraph()
	{
		OperatorFlow operatorFlow = new OperatorFlow(base.InputOperator, _CCAPeopleCoreNameSearchOperator, _PeopleNickNamesOperator, _PeopleRecallOperator, base.OutputOperator);
		operatorFlow.AddEdge(base.InputOperator, _CCAPeopleCoreNameSearchOperator);
		operatorFlow.AddEdge(_CCAPeopleCoreNameSearchOperator, _PeopleNickNamesOperator);
		operatorFlow.AddEdge(_PeopleNickNamesOperator, _PeopleRecallOperator);
		operatorFlow.AddEdge(_PeopleRecallOperator, base.OutputOperator);
		return operatorFlow;
	}

	protected override void SetupExecutors()
	{
		_ParentCorrelationIdFieldPos = base.InputHolder.OutputProperties.RecordSetType.RecordType.Position("ParentCorrelationId");
		_CCAPeopleCoreNameSearchExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<CCAPeopleCoreNameSearchOperator>(_CCAPeopleCoreNameSearchOperator, base.InputHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		_PeopleNickNamesExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<PeopleNickNamesOperator>(_PeopleNickNamesOperator, _CCAPeopleCoreNameSearchExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_PeopleRecallExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<PeopleRecallOperator>(_PeopleRecallOperator, _PeopleNickNamesExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		base.OutputProperties = _PeopleRecallExecutor.OutputProperties;
	}

	protected override IRecord ExecuteCore(KeywordQueryProperties keywordProperties)
	{
		throw new NotImplementedException();
	}

	private bool IsUserAnonymous(IRecord record)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (record != null && _ParentCorrelationIdFieldPos >= 0)
		{
			Guid correlationId = Guid.Empty;
			if ((int)(IGuidField)((IFieldTuple)record)[_ParentCorrelationIdFieldPos] != 0)
			{
				Guid? guidValue = ((IGuidField)((IFieldTuple)record)[_ParentCorrelationIdFieldPos]).GuidValue;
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

	protected override IRecord ExecuteCore(IRecord inputRecord)
	{
		IRecord val = base.InputHolder.ProcessRecord(inputRecord);
		if (IsUserAnonymous(val))
		{
			throw new UnauthorizedAccessException();
		}
		StartTimer("PeoplePreProcessing");
		val = _CCAPeopleCoreNameSearchExecutor.ProcessProducerRecord(val);
		val = _PeopleNickNamesExecutor.ProcessProducerRecord(val);
		val = _PeopleRecallExecutor.ProcessProducerRecord(val);
		StopTimer("PeoplePreProcessing");
		return val;
	}
}
