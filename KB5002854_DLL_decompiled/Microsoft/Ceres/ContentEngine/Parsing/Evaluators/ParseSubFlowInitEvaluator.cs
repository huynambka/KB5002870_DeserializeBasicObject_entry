using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.ContentEngine.Processing;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class ParseSubFlowInitEvaluator : ProducerEvaluator<ParseSubFlowInitOperator>
{
	private sealed class ParseSubFlowInitProducer : CieSingleOutputProducer<ParseSubFlowInitOperator>
	{
		private IUpdateableRecord holder;

		private int[] fieldMap;

		public ParseSubFlowInitProducer(IEvaluationContext context)
			: base(context)
		{
		}

		protected override void Initialize()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			((RecordProducerBase<ParseSubFlowInitOperator>)(object)this).Initialize();
			IRecordTypeDescriptor recordType = ((OperatorBase)(object)((RecordProducerBase<ParseSubFlowInitOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType;
			IRecordTypeDescriptor recordType2 = ((OperatorBase)(object)((RecordProducerBase<ParseSubFlowInitOperator>)(object)this).Operator).SingleOutput.RecordSetType.RecordType;
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(recordType2);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<ParseSubFlowInitOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<ParseSubFlowInitOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			fieldMap = RecordTypeDescriptors.FindMapTo(recordType2, recordType);
		}

		public override void ProcessRecord(IRecord record)
		{
			if (record != null)
			{
				Records.UpdateWithHolesFrom(holder, record, fieldMap);
				holder.Metadata.UpdateFrom(record.Metadata);
				((SingleOutputProducer<ParseSubFlowInitOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
			}
		}
	}

	protected override IRecordProducer GetProducer(ParseSubFlowInitOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ParseSubFlowInitProducer(context);
	}
}
