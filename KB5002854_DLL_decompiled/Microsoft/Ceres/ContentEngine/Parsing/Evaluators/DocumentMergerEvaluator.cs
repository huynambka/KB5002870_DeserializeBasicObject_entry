using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.ContentEngine.Processing;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class DocumentMergerEvaluator : ProducerEvaluator<DocumentMergerOperator>
{
	private sealed class DocumentMergerProducer : CieSingleOutputProducer<DocumentMergerOperator>
	{
		private const string docParserErrorTagFieldParam = "Docparsing/ErrorTagsField";

		private readonly char[] buffer = new char[10240];

		private IUpdateableRecord holder;

		private int[] fieldMap;

		private int targetFieldPos;

		private int targetPropertiesFieldPos;

		private int mergedFieldPos;

		private int mergedPropertiesFieldPos;

		private string partialProcessingFieldName;

		private string errorTagFieldName;

		public DocumentMergerProducer(IEvaluationContext context)
			: base(context)
		{
		}

		protected override void Initialize()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			((RecordProducerBase<DocumentMergerOperator>)(object)this).Initialize();
			IRecordTypeDescriptor recordType = ((OperatorBase)(object)((RecordProducerBase<DocumentMergerOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType;
			IRecordTypeDescriptor recordType2 = ((OperatorBase)(object)((RecordProducerBase<DocumentMergerOperator>)(object)this).Operator).SingleOutput.RecordSetType.RecordType;
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(recordType2);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<DocumentMergerOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<DocumentMergerOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			fieldMap = RecordTypeDescriptors.FindMapTo(recordType2, recordType);
			targetFieldPos = recordType2.Position(((RecordProducerBase<DocumentMergerOperator>)(object)this).Operator.TargetField);
			targetPropertiesFieldPos = recordType2.Position(((RecordProducerBase<DocumentMergerOperator>)(object)this).Operator.TargetPropertiesField);
			mergedFieldPos = recordType.Position(((RecordProducerBase<DocumentMergerOperator>)(object)this).Operator.MergedField);
			mergedPropertiesFieldPos = recordType.Position(((RecordProducerBase<DocumentMergerOperator>)(object)this).Operator.MergedPropertiesField);
			partialProcessingFieldName = ((RecordProducerBase<DocumentMergerOperator>)(object)this).Operator.PropertyNamePrefix + "IsPartiallyProcessed";
			errorTagFieldName = base.Context.GetProperty((object)"Docparsing/ErrorTagsField") as string;
		}

		public override void ProcessRecord(IRecord record)
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Expected O, but got Unknown
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Expected O, but got Unknown
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Expected O, but got Unknown
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			if (record == null)
			{
				return;
			}
			Records.UpdateWithHolesFrom(holder, record, fieldMap);
			holder.Metadata.UpdateFrom(record.Metadata);
			IUpdateableTextualField val = (IUpdateableTextualField)holder[targetFieldPos];
			val.Concat((ITextualField)((IFieldTuple)record)[mergedFieldPos]);
			bool flag = false;
			IUpdateableListField<string> val2 = null;
			IUpdateableBucketField val3 = (IUpdateableBucketField)((IFieldTuple)record)[mergedPropertiesFieldPos];
			int num = ((IBucketField)val3).Position(partialProcessingFieldName);
			if (num >= 0)
			{
				IField obj = ((IBucketField)val3)[num];
				IBooleanField val4 = (IBooleanField)(object)((obj is IBooleanField) ? obj : null);
				if (val4 != null)
				{
					flag = val4.BooleanValue;
					if (flag && errorTagFieldName != null)
					{
						val2 = ((IBucketField)val3)[errorTagFieldName] as IUpdateableListField<string>;
					}
				}
			}
			IUpdateableBucketField val5 = (IUpdateableBucketField)holder[targetPropertiesFieldPos];
			num = ((IBucketField)val5).Position(partialProcessingFieldName);
			if (num < 0)
			{
				val5.AddField(partialProcessingFieldName, (IField)(object)StandardFields.GetStandardBooleanField((bool?)flag), (ITypeDescriptor)(object)BuiltInTypes.BooleanType);
			}
			else if (!((IUpdateableBooleanField)((IBucketField)val5)[num]).BooleanValue && flag)
			{
				val5.RemoveField(num);
				val5.AddField(partialProcessingFieldName, (IField)(object)StandardFields.GetStandardBooleanField((bool?)true), (ITypeDescriptor)(object)BuiltInTypes.BooleanType);
			}
			if (flag && val2 != null)
			{
				num = ((IBucketField)val5).Position(errorTagFieldName);
				if (num < 0)
				{
					val5.AddField(errorTagFieldName, (IField)(object)val2, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType));
				}
				else
				{
					IUpdateableListField<string> val6 = ((IBucketField)val5)[errorTagFieldName] as IUpdateableListField<string>;
					foreach (string item in val2.List)
					{
						val6.Add(item);
					}
				}
			}
			((SingleOutputProducer<DocumentMergerOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
		}
	}

	protected override IRecordProducer GetProducer(DocumentMergerOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new DocumentMergerProducer(context);
	}
}
