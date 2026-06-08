using System;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.Evaluation.Processing.Executor;
using Microsoft.Office.Server.Search.Query.Ims.Security;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal class PostProcessorExecutor : QueryPipelineFlowExecutor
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

	public const string RefinementFiltersFieldName = "RefinementFilters";

	public const string PartitionIdFieldName = "PartitionId";

	public const string MergeWithDefaultPartitionFieldName = "MergeWithDefaultPartition";

	public const string SummaryLengthFieldName = "SummaryLength";

	public const string MaxSnippetLengthFieldName = "MaxSnippetLength";

	public const string DesiredSnippetLengthFieldName = "DesiredSnippetLength";

	public const string ResultTableCollectionFieldName = "result";

	public const string SecurityFieldName = "docacl";

	public const string PluggableSecurityTrimFieldName = "PluggableSecurityTrim";

	public const string PersonalizationDataFieldName = "PersonalizationData";

	public const string SourceIdFieldName = "SourceId";

	public const string PropertiesToBeHitHighlightedFieldName = "HitHighlightedProperties";

	public const string EnableOrderingHitHighlightedPropertyFieldName = "EnableOrderingHitHighlightedProperty";

	public const string HitHighlightedMultivaluePropertyLimitFieldName = "HitHighlightedMultivaluePropertyLimit";

	public const string PropertyBagFieldName = "PropertyBag";

	public const string QueryTokenWeightFieldName = "queryTokenWeight";

	private SecurityTrimmerPostOperator _SecurityTrimmerPostOperator;

	private SecurityTrimmerReduceOperator _SecurityTrimmerReduceOperator;

	private SummarizerOperator _SummarizerOperator;

	private PersonalizationDataInjectionOperator _PersonalizationDataInjectionOperator;

	private DeepLinksTrimmerOperator _DeepLinksTrimmerOperator;

	private ProducerOperatorExecutor<SecurityTrimmerPostOperator> _SecurityTrimmerPostExecutor;

	private ProducerOperatorExecutor<SecurityTrimmerReduceOperator> _SecurityTrimmerReduceExecutor;

	private ProducerOperatorExecutor<SummarizerOperator> _SummarizerExecutor;

	private ProducerOperatorExecutor<PersonalizationDataInjectionOperator> _PersonalizationDataInjectionExecutor;

	private ProducerOperatorExecutor<DeepLinksTrimmerOperator> _DeepLinksTrimmerExecutor;

	private ExecutorHolder _CustomSecurityTrimmingConditionalResultHolder;

	internal PostProcessorExecutor(FlowExecutorDescriptor descriptor, OperatorExecutorFactory operatorExecutorFactory, IQueryPipelineService queryPipelineService)
		: base(descriptor, operatorExecutorFactory, queryPipelineService)
	{
		SetupOperators();
	}

	private void SetupOperators()
	{
		_SecurityTrimmerPostOperator = new SecurityTrimmerPostOperator
		{
			OutputFieldName = "PluggableSecurityTrim"
		};
		_SecurityTrimmerReduceOperator = new SecurityTrimmerReduceOperator
		{
			InputFieldName = "PluggableSecurityTrim"
		};
		_SummarizerOperator = new SummarizerOperator
		{
			SearchApplicationIdFieldName = "SearchApplicationId",
			PartitionIdFieldName = "PartitionId",
			MergeWithDefaultPartitionFieldName = "MergeWithDefaultPartition",
			LanguageFieldName = "language",
			SummaryLengthFieldName = "SummaryLength",
			MaxSnippetLengthFieldName = "MaxSnippetLength",
			DesiredSnippetLengthFieldName = "DesiredSnippetLength",
			PropertiesToBeHitHighlightedFieldName = "HitHighlightedProperties",
			PropertyBagFieldName = "PropertyBag",
			ResultTableCollectionFieldName = "result",
			CorrelationIdFieldName = "CorrelationId",
			QueryTokenWeight = 0.2
		};
		_PersonalizationDataInjectionOperator = new PersonalizationDataInjectionOperator
		{
			SearchApplicationIdFieldName = "SearchApplicationId",
			ResultTableCollectionFieldName = "result",
			CurrentProfileIdFieldName = "PersonalizationData",
			SourceIdField = "SourceId"
		};
		_DeepLinksTrimmerOperator = new DeepLinksTrimmerOperator
		{
			ResultCollectionFieldName = "result",
			SecurityFieldName = "docacl",
			CorrelationIdFieldName = "CorrelationId",
			SourceIdFieldName = "SourceId",
			TenantIdFieldName = "PartitionId",
			PropertyBagFieldName = "PropertyBag"
		};
	}

	protected override TransformationSpecification CreateSpecification(IRecordSetTypeDescriptor inputDescriptor)
	{
		TransformationSpecification transformationSpecification = new TransformationSpecification();
		transformationSpecification.AddAll(0, inputDescriptor);
		if (!inputDescriptor.RecordType.Contains("QueryText"))
		{
			transformationSpecification.AddOwn("QueryText", (ITypeDescriptor)(object)BuiltInTypes.StringType, canBeNull: false);
		}
		if (!inputDescriptor.RecordType.Contains("EnableStemming"))
		{
			transformationSpecification.AddOwn("EnableStemming", (ITypeDescriptor)(object)BuiltInTypes.BooleanType, canBeNull: false);
		}
		if (!inputDescriptor.RecordType.Contains("ResultTypes"))
		{
			transformationSpecification.AddOwn("ResultTypes", (ITypeDescriptor)(object)BuiltInTypes.Int32Type, canBeNull: false);
		}
		if (!inputDescriptor.RecordType.Contains("language"))
		{
			transformationSpecification.AddOwn("language", (ITypeDescriptor)(object)BuiltInTypes.StringType, canBeNull: false);
		}
		if (!inputDescriptor.RecordType.Contains("HitHighlightedProperties"))
		{
			transformationSpecification.AddOwn("HitHighlightedProperties", (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), canBeNull: false);
		}
		return transformationSpecification;
	}

	protected override OperatorGraph SetupGraph()
	{
		OperatorFlow operatorFlow = new OperatorFlow(base.InputOperator, _SecurityTrimmerPostOperator, _SecurityTrimmerReduceOperator, _SummarizerOperator, _PersonalizationDataInjectionOperator, _DeepLinksTrimmerOperator, base.OutputOperator);
		operatorFlow.AddEdge(base.InputOperator, _SecurityTrimmerPostOperator);
		operatorFlow.AddEdge(_SecurityTrimmerPostOperator, _SecurityTrimmerReduceOperator);
		operatorFlow.AddEdge(_SecurityTrimmerReduceOperator, _SummarizerOperator);
		operatorFlow.AddEdge(_SummarizerOperator, _PersonalizationDataInjectionOperator);
		operatorFlow.AddEdge(_PersonalizationDataInjectionOperator, _DeepLinksTrimmerOperator);
		operatorFlow.AddEdge(_DeepLinksTrimmerOperator, base.OutputOperator);
		return operatorFlow;
	}

	protected override void SetupExecutors()
	{
		_SecurityTrimmerPostExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<SecurityTrimmerPostOperator>(_SecurityTrimmerPostOperator, base.InputHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		_SecurityTrimmerReduceExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<SecurityTrimmerReduceOperator>(_SecurityTrimmerReduceOperator, _SecurityTrimmerPostExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_CustomSecurityTrimmingConditionalResultHolder = base.ExecutorFactory.CreateExecutorHolder(_SecurityTrimmerReduceExecutor.OutputProperties.RecordSetType);
		_SummarizerExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<SummarizerOperator>(_SummarizerOperator, _CustomSecurityTrimmingConditionalResultHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		_PersonalizationDataInjectionExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<PersonalizationDataInjectionOperator>(_PersonalizationDataInjectionOperator, _SummarizerExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_DeepLinksTrimmerExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DeepLinksTrimmerOperator>(_DeepLinksTrimmerOperator, _PersonalizationDataInjectionExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		base.OutputProperties = _DeepLinksTrimmerExecutor.OutputProperties;
	}

	protected override IRecord ExecuteCore(KeywordQueryProperties keywordProperties)
	{
		throw new NotImplementedException();
	}

	protected override IRecord ExecuteCore(IRecord inputRecord)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		IRecord val = base.InputHolder.ProcessRecord(inputRecord);
		bool flag = false;
		Guid guid = Guid.Empty;
		if (val["SourceId"] != null)
		{
			guid = ((IGuidField)val["SourceId"]).GuidValue ?? Guid.Empty;
		}
		if (object.Equals(guid, PeoplePreprocessorExecutor.PeopleSourceGuid))
		{
			flag = true;
		}
		StartTimer("CustomSecurityTrimmingPost");
		if (!flag)
		{
			val = _SecurityTrimmerPostExecutor.ProcessProducerRecord(val);
			val = _SecurityTrimmerReduceExecutor.ProcessProducerRecord(val);
		}
		val = _CustomSecurityTrimmingConditionalResultHolder.ProcessRecord(val);
		StopTimer("CustomSecurityTrimmingPost");
		StartTimer("SummaryGeneration");
		val = _SummarizerExecutor.ProcessProducerRecord(val);
		StopTimer("SummaryGeneration");
		StartTimer("PeoplePostProcessing");
		val = _PersonalizationDataInjectionExecutor.ProcessProducerRecord(val);
		StopTimer("PeoplePostProcessing");
		StartTimer("DeepLinksTrimming");
		val = _DeepLinksTrimmerExecutor.ProcessProducerRecord(val);
		StopTimer("DeepLinksTrimming");
		return val;
	}
}
