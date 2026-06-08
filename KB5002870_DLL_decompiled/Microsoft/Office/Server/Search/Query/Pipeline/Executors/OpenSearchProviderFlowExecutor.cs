using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Core;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing.Executor;
using Microsoft.Ceres.InteractionEngine.Component;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Office.Server.Search.Query.Ims;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.SS14ImsLookup;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal class OpenSearchProviderFlowExecutor : QueryPipelineHardWiredFlowExecutor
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

	public const string TimeZoneIDFieldName = "TimeZoneID";

	public const string QueryRulesFieldName = "QueryRules";

	public const string ResultTypesFieldName = "ResultTypes";

	public const string ParentCorrelationIdFieldName = "ParentCorrelationId";

	public const string CorrelationIdFieldName = "CorrelationId";

	public const string SourceIdFieldName = "SourceId";

	public const string LocaleFieldName = "Locale";

	public const string StartRowFieldName = "StartRow";

	public const string RowLimitFieldName = "RowLimit";

	public const string PropertyBagFieldName = "PropertyBag";

	public const string MetadataOutputFieldName = "Metadata";

	public const string ResultOutputLabel = "ResultOutput";

	public const string QueryRecordOutputLabel = "QueryOutput";

	private const string FlowName = "Microsoft.OpenSearchProviderFlow";

	private int _UseFqlFieldPosition;

	private int _QueryFieldPosition;

	private int _QueryTreeFieldPosition;

	private TenantIndexSystemMappingQueryOperator _TenantIndexSystemMappingQueryOperator;

	private KeywordQueryParserOperator _KeywordQueryParserOperator;

	private KeywordQueryParserOperator _ParseHiddenConstraintsOperator;

	private OpenSearchReaderOperator _OpenSearchReaderOperator;

	private ResultTableCollectionGeneratorOperator _ResultTableCollectionGeneratorOperator;

	private NoOpOperator _MetdataOutputOperator;

	private NoOpOperator _ResultsOutputOperator;

	private ExecutorSink _MetadataOutputSink;

	private Edge _ResultsOutputEdge;

	private ProducerOperatorExecutor<TenantIndexSystemMappingQueryOperator> _TenantIndexSystemMappingQueryExecutor;

	private ProducerOperatorExecutor<KeywordQueryParserOperator> _KeywordQueryParserExecutor;

	private ProducerOperatorExecutor<KeywordQueryParserOperator> _ParseHiddenConstraintsExecutor;

	private MultiOutputProducerOperatorExecutor<OpenSearchReaderOperator> _OpenSearchsReaderExecutor;

	private MultiInputOperatorExecutor _ResultTableCollectionGeneratorExecutor;

	internal OpenSearchProviderFlowExecutor(FlowExecutorDescriptor descriptor, OperatorExecutorFactory operatorExecutorFactory, IQueryPipelineService queryPipelineService)
		: base(descriptor, operatorExecutorFactory, queryPipelineService, "Microsoft.OpenSearchProviderFlow")
	{
		SetupOperators();
		_UseFqlFieldPosition = descriptor.InputDescriptor.RecordType.Position("UseFql");
		_QueryFieldPosition = descriptor.InputDescriptor.RecordType.Position("Query");
		_QueryTreeFieldPosition = descriptor.InputDescriptor.RecordType.Position("QueryTree");
	}

	private void SetupOperators()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		NoOpOperator val = new NoOpOperator();
		((OperatorBase)(object)val).Label = "QueryOutput";
		_MetdataOutputOperator = val;
		NoOpOperator val2 = new NoOpOperator();
		((OperatorBase)(object)val2).Label = "ResultOutput";
		_ResultsOutputOperator = val2;
		_TenantIndexSystemMappingQueryOperator = new TenantIndexSystemMappingQueryOperator
		{
			TenantIdField = "TenantId",
			IndexSystemField = "IndexSystem",
			CorrelationIdFieldName = "CorrelationId"
		};
		_KeywordQueryParserOperator = new KeywordQueryParserOperator();
		_ParseHiddenConstraintsOperator = new KeywordQueryParserOperator
		{
			QueryTextFieldName = "HiddenConstraints"
		};
		_OpenSearchReaderOperator = new OpenSearchReaderOperator
		{
			SearchApplicationIdFieldName = "SearchApplicationId",
			ParentCorrelationIdFieldName = "ParentCorrelationId",
			CorrelationIdFieldName = "CorrelationId",
			SourceIdFieldName = "SourceId",
			LocaleFieldName = "Locale",
			QueryTreeFieldName = "QueryTree",
			StartRowFieldName = "StartRow",
			RowLimitFieldName = "RowLimit",
			PropertyBagFieldName = "PropertyBag",
			MetadataOutputFieldName = "Metadata",
			QueryRecordOutputLabel = "QueryOutput",
			ResultOutputLabel = "ResultOutput"
		};
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["ResultOutput"] = "RelevantResults";
		_ResultTableCollectionGeneratorOperator = new ResultTableCollectionGeneratorOperator
		{
			MetadataInputName = "QueryOutput",
			ResultTableCollectionFieldName = "result",
			InputToTableTypeMap = dictionary
		};
	}

	protected override OperatorGraph SetupGraph()
	{
		OperatorFlow operatorFlow = new OperatorFlow(base.InputOperator, _TenantIndexSystemMappingQueryOperator, _KeywordQueryParserOperator, _ParseHiddenConstraintsOperator, (OperatorBase)(object)_OpenSearchReaderOperator, (OperatorBase)(object)_MetdataOutputOperator, (OperatorBase)(object)_ResultsOutputOperator, _ResultTableCollectionGeneratorOperator, base.OutputOperator);
		operatorFlow.AddEdge(base.InputOperator, _TenantIndexSystemMappingQueryOperator);
		operatorFlow.AddEdge(_TenantIndexSystemMappingQueryOperator, _KeywordQueryParserOperator);
		operatorFlow.AddEdge(_KeywordQueryParserOperator, _ParseHiddenConstraintsOperator);
		operatorFlow.AddEdge(_ParseHiddenConstraintsOperator, (OperatorBase)(object)_OpenSearchReaderOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_OpenSearchReaderOperator, (OperatorBase)(object)_MetdataOutputOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_OpenSearchReaderOperator, (OperatorBase)(object)_ResultsOutputOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_MetdataOutputOperator, _ResultTableCollectionGeneratorOperator);
		operatorFlow.AddEdge((OperatorBase)(object)_ResultsOutputOperator, _ResultTableCollectionGeneratorOperator);
		_ResultsOutputEdge = ((OperatorBase)(object)_ResultsOutputOperator).SingleInput;
		operatorFlow.AddEdge(_ResultTableCollectionGeneratorOperator, base.OutputOperator);
		return operatorFlow;
	}

	protected override void SetupExecutors()
	{
		_TenantIndexSystemMappingQueryExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<TenantIndexSystemMappingQueryOperator>(_TenantIndexSystemMappingQueryOperator, base.InputHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		_KeywordQueryParserExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<KeywordQueryParserOperator>(_KeywordQueryParserOperator, _TenantIndexSystemMappingQueryExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_ParseHiddenConstraintsExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<KeywordQueryParserOperator>(_ParseHiddenConstraintsOperator, _KeywordQueryParserExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_OpenSearchsReaderExecutor = base.ExecutorFactory.CreateMultiOutputProducerExecutor<OpenSearchReaderOperator>(_OpenSearchReaderOperator, _ParseHiddenConstraintsExecutor.OutputProperties, true, (FlowExecutor)(object)this);
		_MetadataOutputSink = base.ExecutorFactory.CreateSink(_OpenSearchsReaderExecutor.MainOutputProperties, (FlowExecutor)(object)this, false);
		List<IRecordSet> list = new List<IRecordSet>(2);
		list.Add((IRecordSet)(object)_MetadataOutputSink);
		list.Add((IRecordSet)(object)_OpenSearchsReaderExecutor.AdditionalOutputs[_ResultsOutputEdge]);
		_ResultTableCollectionGeneratorExecutor = base.ExecutorFactory.CreateMultiInputExecutor<ResultTableCollectionGeneratorOperator>(_ResultTableCollectionGeneratorOperator, (FlowExecutor)(object)this, (IList<IRecordSet>)list);
		base.OutputProperties = _ResultTableCollectionGeneratorExecutor.OutputProperties;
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
		try
		{
			record = _OpenSearchsReaderExecutor.ProcessProducerRecord(record);
			ThrowIfTimedOut();
			_MetadataOutputSink.Put(record);
			record = ((IEnumerable<IRecord>)_ResultTableCollectionGeneratorExecutor).First();
			ThrowIfTimedOut();
			return record;
		}
		catch (Exception)
		{
			SetupExecutors();
			throw;
		}
	}

	private IRecord RunParserRouter(IRecord record)
	{
		record = _TenantIndexSystemMappingQueryExecutor.ProcessProducerRecord(record);
		IField obj = ((IFieldTuple)record)[_UseFqlFieldPosition];
		IBooleanField val = (IBooleanField)(object)((obj is IBooleanField) ? obj : null);
		if (!((IField)val).IsNull() && val.BooleanValue)
		{
			IField obj2 = ((IFieldTuple)record)[_QueryFieldPosition];
			IStringField val2 = (IStringField)(object)((obj2 is IStringField) ? obj2 : null);
			IField obj3 = ((IFieldTuple)record)[_QueryTreeFieldPosition];
			IUpdateableTreeNodeField val3 = (IUpdateableTreeNodeField)(object)((obj3 is IUpdateableTreeNodeField) ? obj3 : null);
			val3.TreeNode = TreeNodeFunctions.ParseFql(val2.StringValue);
		}
		else
		{
			record = _KeywordQueryParserExecutor.ProcessProducerRecord(record);
		}
		return record;
	}

	private IRecord PopulateInputRecord(KeywordQueryProperties keywordProperties)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		IUpdateableRecord singleInput = GetSingleInput();
		IUpdateableBucketField val = (IUpdateableBucketField)((IEnumerable<IField>)singleInput).FirstOrDefault((IField f) => f is IBucketField);
		IRecordTypeDescriptor type = ((IRecord)singleInput).Descriptor.Type;
		QueryPropertiesInputData queryPropertiesInputData = new QueryPropertiesInputData(keywordProperties);
		foreach (KeyValuePair<string, object> item in (InputData)queryPropertiesInputData)
		{
			int num = type.Position(item.Key);
			if (num >= 0)
			{
				if (item.Key.Equals("PartitionId", StringComparison.Ordinal))
				{
					singleInput[num].Value = (Guid.Empty.Equals((Guid)item.Value) ? ((object)QueryPipelineComponent.DefaultTenantId) : item.Value);
				}
				else if (item.Key.Equals("Culture", StringComparison.Ordinal))
				{
					object obj = null;
					((QueryProperties)keywordProperties).TryGetValue(item.Key, ref obj);
					singleInput[num].Value = ((obj != null) ? obj.ToString() : obj);
				}
				else
				{
					singleInput[num].Value = item.Value;
				}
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
				catch (TypeNotFoundException)
				{
				}
			}
		}
		return (IRecord)(object)singleInput;
	}
}
