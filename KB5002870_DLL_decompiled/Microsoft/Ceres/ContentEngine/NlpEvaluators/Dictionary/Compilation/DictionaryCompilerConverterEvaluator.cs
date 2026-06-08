using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators.Dictionary.Compilation;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.Dictionary.Compilation;

internal sealed class DictionaryCompilerConverterEvaluator : ProducerEvaluator<DictionaryCompilerConverterOperatorInternal>
{
	private sealed class DictionaryCompilerConverterProducer : MultiOutputProducer<DictionaryCompilerConverterOperatorInternal>
	{
		private readonly DictionaryCompilerConverterOperatorInternal op;

		private Encoder converter;

		private IUpdateableRecord holder;

		private IUpdateableRecord propertyHolder;

		private bool propertiesWritten;

		public DictionaryCompilerConverterProducer(DictionaryCompilerConverterOperatorInternal op, IEvaluationContext context, IRecordSetTypeDescriptor type)
		{
			this.op = op;
		}

		protected override void Initialize()
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected O, but got Unknown
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Expected O, but got Unknown
			((RecordProducerBase<DictionaryCompilerConverterOperatorInternal>)(object)this).Initialize();
			propertiesWritten = false;
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(base.OutputType[0].RecordType);
			holder = val.CreateUpdatableRecord();
			base.SetOutputProperties(0, new RecordSetProperties(base.OutputType[0], (IRecord)(object)holder, val));
			converter = PipelineStagesFactory.DeserializeStage((int)op.Converter).GetEncoder(op.KeyField, op.SecondaryKeyFields);
			val = RecordImplDescriptors.StandardImplementation(base.OutputType[1].RecordType);
			propertyHolder = val.CreateUpdatableRecord();
			base.SetOutputProperties(1, new RecordSetProperties(base.OutputType[1], (IRecord)(object)propertyHolder, val));
		}

		public override void ProcessRecord(IRecord record)
		{
			holder.UpdateFrom(record);
			converter.RewriteRecord(holder);
			base.SetNextRecord(0, (IRecord)(object)holder);
		}

		public override void Flush()
		{
			if (!propertiesWritten)
			{
				WritePropertiesRecord();
				propertiesWritten = true;
			}
			((RecordProducerBase<DictionaryCompilerConverterOperatorInternal>)(object)this).Flush();
		}

		private void WritePropertiesRecord()
		{
			IUpdateableBucketField standardBucketField = StandardFields.GetStandardBucketField((IList<KeyValuePair<FieldOccurrence, IField>>)new List<KeyValuePair<FieldOccurrence, IField>>());
			IDictionary<string, string> compilationProperties = converter.GetCompilationProperties();
			if (compilationProperties != null)
			{
				foreach (KeyValuePair<string, string> item in compilationProperties)
				{
					standardBucketField.AddField(item.Key, (IField)(object)StandardFields.GetStandardStringField(item.Value), (ITypeDescriptor)(object)BuiltInTypes.StringType);
				}
			}
			if (!string.IsNullOrWhiteSpace(((RecordProducerBase<DictionaryCompilerConverterOperatorInternal>)(object)this).Operator.CorrelationId))
			{
				standardBucketField.AddField("CorrelationId", (IField)(object)StandardFields.GetStandardStringField(((RecordProducerBase<DictionaryCompilerConverterOperatorInternal>)(object)this).Operator.CorrelationId), (ITypeDescriptor)(object)BuiltInTypes.StringType);
			}
			propertyHolder["CompilationProperties"] = (IUpdateableField)(object)standardBucketField;
			IUpdateableBlobField standardBlobField = StandardFields.GetStandardBlobField(converter.GetCompilationResource());
			propertyHolder["CompilationResource"] = (IUpdateableField)(object)standardBlobField;
			base.SetNextRecord(1, (IRecord)(object)propertyHolder);
		}
	}

	protected override IRecordProducer GetProducer(DictionaryCompilerConverterOperatorInternal op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new DictionaryCompilerConverterProducer(op, context, type);
	}
}
