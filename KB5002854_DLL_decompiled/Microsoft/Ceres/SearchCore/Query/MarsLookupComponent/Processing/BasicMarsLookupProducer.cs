using System;
using System.Collections.Generic;
using System.Linq;
using BihConsumerInterop;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Services.Diagnostics;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal abstract class BasicMarsLookupProducer<TOperator> : MultiOutputProducer<TOperator> where TOperator : BasicMarsLookupOperator<TOperator>
{
	protected readonly IMarsLookupService LookupService;

	protected readonly Func<ISchemaCatalog> schemaCatalog;

	protected QueryOutputProducer QueryOutputProducer;

	protected int QueryOutputIndex;

	protected LogContext log;

	private static readonly BihConsumerRetail bihConsumerObject = new BihConsumerRetail(string.Empty, "BasicMarsLookupProducer");

	protected BasicMarsLookupProducer(IMarsLookupService lookupService, Func<ISchemaCatalog> schemaCatalog)
	{
		LookupService = lookupService;
		this.schemaCatalog = schemaCatalog;
		QueryOutputProducer = new QueryOutputProducer();
	}

	protected ISchemaCatalog GetSchemaCatalog()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		ISchemaCatalog val = schemaCatalog();
		if (val == null)
		{
			throw new EvaluationException("No schema service is available to the MarsLookup operator. Cannot continue query evaluation.");
		}
		return val;
	}

	protected void CheckSchemaServiceStatus()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		ISchemaCatalog val = schemaCatalog();
		BehaviorPointData behaviorPointData = bihConsumerObject.BehaveAndGetData("BasicMarsLookupProducer::CheckSchemaServiceStatus");
		if (behaviorPointData != null && string.Equals(behaviorPointData.String, "nullSchemaService", StringComparison.InvariantCultureIgnoreCase))
		{
			val = null;
		}
		if (val == null)
		{
			Events.SendSchemaServiceNotAvailableEventForIndexLookup();
			throw new EvaluationException("Index lookup failed to work since schema service was not available.");
		}
	}

	protected override void Initialize()
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		((RecordProducerBase<TOperator>)(object)this).Initialize();
		TOperator val = ((RecordProducerBase<TOperator>)(object)this).Operator;
		string queryRecordOutputLabel = val.QueryRecordOutputLabel;
		TOperator val2 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		QueryOutputIndex = MarsLookupUtils.GetOutput(queryRecordOutputLabel, out var found, val2.Outputs);
		TOperator val3 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		Edge edge = val3.Outputs[QueryOutputIndex];
		TOperator val4 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		IRecordTypeDescriptor recordType = val4.Outputs[QueryOutputIndex].RecordSetType.RecordType;
		QueryOutputProducer queryOutputProducer = QueryOutputProducer;
		RecordSetProperties inputProperties = ((RecordProducerBase<TOperator>)(object)this).InputProperties;
		TOperator val5 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		queryOutputProducer.Initialize(inputProperties, recordType, val5.MetadataOutputFieldName, GetRetainedFields(((RecordProducerBase<TOperator>)(object)this).InputProperties));
		RecordSetProperties val6 = new RecordSetProperties(edge.RecordSetType, (IRecord)(object)QueryOutputProducer.QueryOutputHolder);
		TOperator val7 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		string queryRecordOutputLabel2 = val7.QueryRecordOutputLabel;
		TOperator val8 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		QueryOutputIndex = MarsLookupUtils.GetOutput(queryRecordOutputLabel2, out found, val8.Outputs);
		base.SetOutputProperties(QueryOutputIndex, val6);
	}

	protected void ProduceQueryOutput()
	{
		base.SetNextRecord(QueryOutputIndex, (IRecord)(object)QueryOutputProducer.QueryOutputHolder);
	}

	public override void ProcessRecord(IRecord record)
	{
		QueryOutputProducer.TransferQueryRecord(record);
	}

	protected bool LogCorrelationId(Guid correlationIdToSet)
	{
		bool result = false;
		if (ULS.CorrelationGet() != correlationIdToSet && correlationIdToSet != Guid.Empty)
		{
			ULS.CorrelationStart(correlationIdToSet);
			result = true;
		}
		else if (log.IsVerboseExEnabled())
		{
			ULS.SendTraceTag(6117144u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("MarsLookupProducer::CorrelationStart, Not starting a correlation \r\n                        as either the id for correlation is already set or its value is Guid.Empty", new object[0]));
		}
		return result;
	}

	protected Guid GetCorrelationId(IRecord record)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		TOperator val = ((RecordProducerBase<TOperator>)(object)this).Operator;
		if (Fields.IsFieldNameSet(val.CorrelationIdFieldName))
		{
			TOperator val2 = ((RecordProducerBase<TOperator>)(object)this).Operator;
			Guid? guidValue = ((IGuidField)record[val2.CorrelationIdFieldName]).GuidValue;
			if (guidValue.HasValue)
			{
				result = guidValue.Value;
			}
		}
		return result;
	}

	private IEnumerable<string> GetRetainedFields(RecordSetProperties queryInput)
	{
		TOperator val = ((RecordProducerBase<TOperator>)(object)this).Operator;
		if (val.RetainAllFields)
		{
			return ((IEnumerable<FieldOccurrence>)queryInput.RecordSetType.RecordType).Select((FieldOccurrence f) => f.Name);
		}
		return val.RetainFields;
	}
}
