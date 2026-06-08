using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing.Executor;
using Microsoft.Ceres.InteractionEngine.Component;
using Microsoft.Office.Server.Search.Query.Ims;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal class ExchangeSearchProviderFlowExecutor : QueryPipelineHardWiredFlowExecutor
{
	public const string SearchApplicationIdFieldName = "SearchApplicationId";

	public const string TimeZoneIDFieldName = "TimeZoneID";

	public const string QueryTextFieldName = "QueryText";

	public const string CorrelationIdFieldName = "CorrelationId";

	public const string RefinementFiltersFieldName = "RefinementFilters";

	public const string PropertyBagFieldName = "PropertyBag";

	public const string SourceIdFieldName = "SourceId";

	public const string TrimDuplicatesFieldName = "TrimDuplicates";

	public const string LocaleFieldName = "Locale";

	public const string PartitionIdFieldName = "PartitionId";

	public const string RowLimitFieldName = "RowLimit";

	public const string StartRowFieldName = "StartRow";

	public const string SiteIdFieldName = "SiteId";

	public const string ResultCollectionFieldName = "Result";

	private const string FlowName = "Microsoft.ExchangeSearchProviderFlow";

	private static string componentName = typeof(ExchangeSearchProviderFlowExecutor).FullName;

	private ExchangeReaderOperator _ExchangeReaderOperator;

	private ProducerOperatorExecutor<ExchangeReaderOperator> _ExchangeReaderOperatorExecutor;

	internal ExchangeSearchProviderFlowExecutor(FlowExecutorDescriptor descriptor, OperatorExecutorFactory operatorExecutorFactory, IQueryPipelineService queryPipelineService)
		: base(descriptor, operatorExecutorFactory, queryPipelineService, "Microsoft.ExchangeSearchProviderFlow")
	{
		SetupOperators();
	}

	private void SetupOperators()
	{
		_ExchangeReaderOperator = new ExchangeReaderOperator
		{
			SearchApplicationIdFieldName = "SearchApplicationId",
			TimeZoneIDFieldName = "TimeZoneID",
			QueryTextFieldName = "QueryText",
			CorrelationIdFieldName = "CorrelationId",
			RefinementFiltersFieldName = "RefinementFilters",
			PropertyBagFieldName = "PropertyBag",
			SourceIdFieldName = "SourceId",
			TrimDuplicatesFieldName = "TrimDuplicates",
			LocaleFieldName = "Locale",
			PartitionIdFieldName = "PartitionId",
			RowLimitFieldName = "RowLimit",
			StartRowFieldName = "StartRow",
			SiteIdFieldName = "SiteId",
			ResultCollectionFieldName = "Result"
		};
	}

	protected override OperatorGraph SetupGraph()
	{
		OperatorFlow operatorFlow = new OperatorFlow(base.InputOperator, _ExchangeReaderOperator, base.OutputOperator);
		operatorFlow.AddEdge(base.InputOperator, _ExchangeReaderOperator);
		operatorFlow.AddEdge(_ExchangeReaderOperator, base.OutputOperator);
		return operatorFlow;
	}

	protected override void SetupExecutors()
	{
		_ExchangeReaderOperatorExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<ExchangeReaderOperator>(_ExchangeReaderOperator, base.InputHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		base.OutputProperties = _ExchangeReaderOperatorExecutor.OutputProperties;
	}

	protected override IRecord ExecuteCore(IRecord inputRecord)
	{
		throw new NotImplementedException();
	}

	protected override IRecord ExecuteCore(KeywordQueryProperties keywordProperties)
	{
		IRecord val = PopulateInputRecord(keywordProperties);
		IRecord val2 = base.InputHolder.ProcessRecord(val);
		return _ExchangeReaderOperatorExecutor.ProcessProducerRecord(val2);
	}

	private IRecord PopulateInputRecord(KeywordQueryProperties keywordProperties)
	{
		//IL_0119: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		IUpdateableRecord singleInput = GetSingleInput();
		QueryPropertiesInputData queryPropertiesInputData = new QueryPropertiesInputData(keywordProperties);
		IUpdateableBucketField val = (IUpdateableBucketField)((IEnumerable<IField>)singleInput).FirstOrDefault((IField f) => f is IBucketField);
		IRecordTypeDescriptor type = ((IRecord)singleInput).Descriptor.Type;
		foreach (KeyValuePair<string, object> item in (InputData)queryPropertiesInputData)
		{
			int num = type.Position(item.Key);
			if (num >= 0)
			{
				singleInput[num].Value = item.Value;
			}
			else
			{
				if (val == null || item.Value == null)
				{
					continue;
				}
				Type type2 = item.Value.GetType();
				try
				{
					TypeOccurrence type3 = TypeRegistry.Singleton.GetType(type2);
					IFieldImplDescriptor val2 = FieldImplRegistry.Singleton.PrimitiveImplementation(type3.Type);
					if (val2 != null)
					{
						IUpdateableField val3 = val2.CreateField();
						val3.Value = item.Value;
						if (((IBucketField)val)[item.Key] != null)
						{
							val.RemoveField(item.Key);
						}
						val.AddField(item.Key, (IField)(object)val3, type3.Type);
					}
				}
				catch (TypeNotFoundException ex)
				{
					TypeNotFoundException ex2 = ex;
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2199884u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Type not supported as a bucketable type: " + ((Exception)(object)ex2).Message);
					}
				}
			}
		}
		return (IRecord)(object)singleInput;
	}
}
