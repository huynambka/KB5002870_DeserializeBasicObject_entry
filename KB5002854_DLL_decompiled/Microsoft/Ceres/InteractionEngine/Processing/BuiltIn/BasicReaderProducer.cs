using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

public abstract class BasicReaderProducer<TOperator> : MultiOutputProducer<TOperator> where TOperator : BasicReaderOperator<TOperator>
{
	protected QueryOutputProducer QueryOutputProducer;

	protected int QueryOutputIndex;

	protected BasicReaderProducer()
	{
		QueryOutputProducer = new QueryOutputProducer();
	}

	protected override void Initialize()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		((RecordProducerBase<TOperator>)(object)this).Initialize();
		QueryOutputIndex = ((OperatorBase)(object)((RecordProducerBase<TOperator>)(object)this).Operator).GetOutputPositionForDownstream(((BasicReaderOperator<TOperator>)((RecordProducerBase<TOperator>)(object)this).Operator).QueryRecordOutputLabel);
		Edge edge = ((OperatorBase)((RecordProducerBase<TOperator>)(object)this).Operator).Outputs[QueryOutputIndex];
		IRecordTypeDescriptor recordType = edge.RecordSetType.RecordType;
		QueryOutputProducer.Initialize(((RecordProducerBase<TOperator>)(object)this).InputProperties, recordType, ((BasicReaderOperator<TOperator>)((RecordProducerBase<TOperator>)(object)this).Operator).MetadataOutputFieldName, GetRetainedFields(((RecordProducerBase<TOperator>)(object)this).InputProperties));
		RecordSetProperties val = new RecordSetProperties(edge.RecordSetType, (IRecord)(object)QueryOutputProducer.QueryOutputHolder);
		base.SetOutputProperties(QueryOutputIndex, val);
	}

	protected void ProduceQueryOutput()
	{
		base.SetNextRecord(QueryOutputIndex, (IRecord)(object)QueryOutputProducer.QueryOutputHolder);
	}

	public override void ProcessRecord(IRecord record)
	{
		QueryOutputProducer.TransferQueryRecord(record);
	}

	private IEnumerable<string> GetRetainedFields(RecordSetProperties queryInput)
	{
		TOperator val = ((RecordProducerBase<TOperator>)(object)this).Operator;
		if (((BasicReaderOperator<TOperator>)val).RetainAllFields)
		{
			return ((IEnumerable<FieldOccurrence>)queryInput.RecordSetType.RecordType).Select((FieldOccurrence f) => f.Name);
		}
		return ((BasicReaderOperator<TOperator>)val).RetainFields;
	}
}
