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

internal class PersonalFavoritesProviderFlowExecutor : QueryPipelineHardWiredFlowExecutor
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

	public const string EnableStemmingFieldName = "EnableStemming";

	public const string CultureFieldName = "Culture";

	private const string FlowName = "Microsoft.PersonalFavoritesProviderFlow";

	private static string componentName = typeof(PersonalFavoritesProviderFlowExecutor).FullName;

	private PersonalFavoritesOperator _PersonalFavoritesOperator;

	private ProducerOperatorExecutor<PersonalFavoritesOperator> _PersonalFavoritesExecutor;

	internal PersonalFavoritesProviderFlowExecutor(FlowExecutorDescriptor descriptor, OperatorExecutorFactory operatorExecutorFactory, IQueryPipelineService queryPipelineService)
		: base(descriptor, operatorExecutorFactory, queryPipelineService, "Microsoft.PersonalFavoritesProviderFlow")
	{
		SetupOperators();
	}

	private void SetupOperators()
	{
		_PersonalFavoritesOperator = new PersonalFavoritesOperator
		{
			ResultCollectionFieldName = "result",
			ResultTypesFieldName = "ResultTypes",
			QueryTextFieldName = "Query",
			CultureFieldName = "Culture",
			EnableStemmingFieldName = "EnableStemming"
		};
	}

	protected override OperatorGraph SetupGraph()
	{
		OperatorFlow operatorFlow = new OperatorFlow(base.InputOperator, _PersonalFavoritesOperator, base.OutputOperator);
		operatorFlow.AddEdge(base.InputOperator, _PersonalFavoritesOperator);
		operatorFlow.AddEdge(_PersonalFavoritesOperator, base.OutputOperator);
		return operatorFlow;
	}

	protected override void SetupExecutors()
	{
		_PersonalFavoritesExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<PersonalFavoritesOperator>(_PersonalFavoritesOperator, base.InputHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		base.OutputProperties = _PersonalFavoritesExecutor.OutputProperties;
	}

	protected override IRecord ExecuteCore(IRecord inputRecord)
	{
		throw new NotImplementedException();
	}

	protected override IRecord ExecuteCore(KeywordQueryProperties keywordProperties)
	{
		IRecord val = PopulateInputRecord(keywordProperties);
		IRecord val2 = base.InputHolder.ProcessRecord(val);
		val2 = _PersonalFavoritesExecutor.ProcessProducerRecord(val2);
		ThrowIfTimedOut();
		return val2;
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
						ULS.SendTraceTag(2199947u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Type not supported as a bucketable type: " + ((Exception)(object)ex2).Message);
					}
				}
			}
		}
		return (IRecord)(object)singleInput;
	}
}
