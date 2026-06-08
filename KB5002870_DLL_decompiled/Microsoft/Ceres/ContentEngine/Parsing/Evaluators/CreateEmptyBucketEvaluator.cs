using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.ContentEngine.Processing;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class CreateEmptyBucketEvaluator : ProducerEvaluator<CreateEmptyBucketOperator>
{
	private sealed class CreateEmptyBucketProducer : CieSingleOutputProducer<CreateEmptyBucketOperator>
	{
		private IUpdateableRecord holder;

		private int[] fieldMap;

		public CreateEmptyBucketProducer(IEvaluationContext context)
			: base(context)
		{
		}

		protected override void Initialize()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			((RecordProducerBase<CreateEmptyBucketOperator>)(object)this).Initialize();
			IRecordTypeDescriptor recordType = ((OperatorBase)(object)((RecordProducerBase<CreateEmptyBucketOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType;
			IRecordTypeDescriptor recordType2 = ((OperatorBase)(object)((RecordProducerBase<CreateEmptyBucketOperator>)(object)this).Operator).SingleOutput.RecordSetType.RecordType;
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(recordType2);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<CreateEmptyBucketOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<CreateEmptyBucketOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			fieldMap = RecordTypeDescriptors.FindMapTo(recordType2, recordType);
		}

		public override void ProcessRecord(IRecord record)
		{
			if (record != null)
			{
				Records.UpdateWithHolesFrom(holder, record, fieldMap);
				holder.Metadata.UpdateFrom(record.Metadata);
				((SingleOutputProducer<CreateEmptyBucketOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
			}
		}
	}

	protected override IRecordProducer GetProducer(CreateEmptyBucketOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new CreateEmptyBucketProducer(context);
	}
}
