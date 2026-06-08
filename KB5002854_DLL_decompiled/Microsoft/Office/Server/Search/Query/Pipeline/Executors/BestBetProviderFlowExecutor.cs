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
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Office.Server.Search.Query.Ims;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal class BestBetProviderFlowExecutor : QueryPipelineHardWiredFlowExecutor
{
	public const string UseFqlFieldName = "UseFql";

	public const string QueryTreeFieldName = "QueryTree";

	public const string QueryFieldName = "Query";

	public const string SearchApplicationIdFieldName = "SearchApplicationId";

	public const string HiddenConstraintsFieldName = "HiddenConstraints";

	public const string ResultFieldName = "result";

	public const string TextualQueryTextFieldName = "TextualQueryText";

	public const string FarmIdFieldName = "FarmId";

	public const string PartitionIdFieldName = "PartitionId";

	public const string SiteIdFieldName = "SiteId";

	public const string WebIdFieldName = "WebId";

	public const string SourceIdFieldName = "SourceId";

	public const string TimeZoneIDFieldName = "TimeZoneID";

	public const string QueryRulesFieldName = "QueryRules";

	public const string ResultTypesFieldName = "ResultTypes";

	public const string ParentCorrelationIdFieldName = "ParentCorrelationId";

	private const string FlowName = "Microsoft.BestBetProviderFlow";

	private static string componentName = typeof(BestBetProviderFlowExecutor).FullName;

	private int _UseFqlFieldPosition;

	private int _QueryFieldPosition;

	private int _QueryTreeFieldPosition;

	private TenantIndexSystemMappingQueryOperator _TenantIndexSystemMappingQueryOperator;

	private KeywordQueryParserOperator _KQLOperator;

	private KeywordQueryParserOperator _ParseHiddenConstraintsOperator;

	private BestbetsReader _BestbetsReaderOperator;

	private ProducerOperatorExecutor<TenantIndexSystemMappingQueryOperator> _TenantIndexSystemMappingQueryExecutor;

	private ProducerOperatorExecutor<KeywordQueryParserOperator> _KQLExecutor;

	private ProducerOperatorExecutor<KeywordQueryParserOperator> _ParseHiddenConstraintsExecutor;

	private ProducerOperatorExecutor<BestbetsReader> _BestbetsReaderOperatorExecutor;

	internal BestBetProviderFlowExecutor(FlowExecutorDescriptor descriptor, OperatorExecutorFactory operatorExecutorFactory, IQueryPipelineService queryPipelineService)
		: base(descriptor, operatorExecutorFactory, queryPipelineService, "Microsoft.BestBetProviderFlow")
	{
		SetupOperators();
		_UseFqlFieldPosition = descriptor.InputDescriptor.RecordType.Position("UseFql");
		_QueryFieldPosition = descriptor.InputDescriptor.RecordType.Position("Query");
		_QueryTreeFieldPosition = descriptor.InputDescriptor.RecordType.Position("QueryTree");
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
			QueryTextFieldName = "Query",
			SearchApplicationIdFieldName = "SearchApplicationId"
		};
		_ParseHiddenConstraintsOperator = new KeywordQueryParserOperator
		{
			QueryTreeFieldName = "QueryTree",
			QueryTextFieldName = "HiddenConstraints",
			SearchApplicationIdFieldName = "SearchApplicationId",
			ParseKqlStringNodes = true
		};
		_BestbetsReaderOperator = new BestbetsReader
		{
			ResultCollectionFieldName = "result",
			SearchApplicationIdFieldName = "SearchApplicationId",
			QueryTextFieldName = "TextualQueryText",
			FarmIdFieldName = "FarmId",
			PartitionIdFieldName = "PartitionId",
			SiteIdFieldName = "SiteId",
			WebIdFieldName = "WebId",
			SourceIdFieldName = "SourceId",
			TimeZoneIDFieldName = "TimeZoneID",
			QueryRulesFieldName = "QueryRules",
			ResultTypesFieldName = "ResultTypes",
			ParentCorrelationIdFieldName = "ParentCorrelationId"
		};
	}

	protected override OperatorGraph SetupGraph()
	{
		OperatorFlow operatorFlow = new OperatorFlow(base.InputOperator, _TenantIndexSystemMappingQueryOperator, _KQLOperator, _ParseHiddenConstraintsOperator, _BestbetsReaderOperator, base.OutputOperator);
		operatorFlow.AddEdge(base.InputOperator, _TenantIndexSystemMappingQueryOperator);
		operatorFlow.AddEdge(_TenantIndexSystemMappingQueryOperator, _KQLOperator);
		operatorFlow.AddEdge(_KQLOperator, _ParseHiddenConstraintsOperator);
		operatorFlow.AddEdge(_ParseHiddenConstraintsOperator, _BestbetsReaderOperator);
		operatorFlow.AddEdge(_BestbetsReaderOperator, base.OutputOperator);
		return operatorFlow;
	}

	protected override void SetupExecutors()
	{
		_TenantIndexSystemMappingQueryExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<TenantIndexSystemMappingQueryOperator>(_TenantIndexSystemMappingQueryOperator, base.InputHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		_KQLExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<KeywordQueryParserOperator>(_KQLOperator, _TenantIndexSystemMappingQueryExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_ParseHiddenConstraintsExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<KeywordQueryParserOperator>(_ParseHiddenConstraintsOperator, _KQLExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_BestbetsReaderOperatorExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<BestbetsReader>(_BestbetsReaderOperator, _ParseHiddenConstraintsExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		base.OutputProperties = _BestbetsReaderOperatorExecutor.OutputProperties;
	}

	protected override IRecord ExecuteCore(IRecord inputRecord)
	{
		throw new NotImplementedException();
	}

	protected override IRecord ExecuteCore(KeywordQueryProperties keywordProperties)
	{
		IRecord val = PopulateInputRecord(keywordProperties);
		IRecord record = base.InputHolder.ProcessRecord(val);
		record = RunParserRouter(record);
		record = _ParseHiddenConstraintsExecutor.ProcessProducerRecord(record);
		record = _BestbetsReaderOperatorExecutor.ProcessProducerRecord(record);
		ThrowIfTimedOut();
		return record;
	}

	private IRecord RunParserRouter(IRecord record)
	{
		record = _TenantIndexSystemMappingQueryExecutor.ProcessProducerRecord(record);
		IField obj = ((IFieldTuple)record)[_UseFqlFieldPosition];
		IBooleanField val = (IBooleanField)(object)((obj is IBooleanField) ? obj : null);
		if (val.BooleanValue)
		{
			IField obj2 = ((IFieldTuple)record)[_QueryFieldPosition];
			IStringField val2 = (IStringField)(object)((obj2 is IStringField) ? obj2 : null);
			IField obj3 = ((IFieldTuple)record)[_QueryTreeFieldPosition];
			IUpdateableTreeNodeField val3 = (IUpdateableTreeNodeField)(object)((obj3 is IUpdateableTreeNodeField) ? obj3 : null);
			val3.TreeNode = TreeNodeFunctions.ParseFql(val2.StringValue);
		}
		else
		{
			record = _KQLExecutor.ProcessProducerRecord(record);
		}
		return record;
	}

	private IRecord PopulateInputRecord(KeywordQueryProperties keywordProperties)
	{
		//IL_00fc: Expected O, but got Unknown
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
						val.AddField(item.Key, (IField)(object)val3, type3.Type);
					}
				}
				catch (TypeNotFoundException ex)
				{
					TypeNotFoundException ex2 = ex;
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2199883u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Type not supported as a bucketable type: " + ((Exception)(object)ex2).Message);
					}
				}
			}
		}
		return (IRecord)(object)singleInput;
	}
}
