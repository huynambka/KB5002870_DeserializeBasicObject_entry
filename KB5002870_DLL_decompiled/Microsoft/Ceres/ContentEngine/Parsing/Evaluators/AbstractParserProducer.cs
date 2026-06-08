using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.ContentEngine.Processing;
using Microsoft.Ceres.ContentEngine.Types;
using Microsoft.Ceres.DocParsing.Runtime.Client;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal abstract class AbstractParserProducer<TParserOperator> : CieSingleOutputProducer<TParserOperator> where TParserOperator : AbstractParserOperator<TParserOperator>
{
	private int[] fieldMap;

	private int inputBucketPosition;

	protected IUpdateableBucketField PropertiesField { get; private set; }

	protected bool Annotate { get; private set; }

	protected InputFieldReader InputFieldReader { get; private set; }

	protected AbstractParserProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override void Initialize()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		((RecordProducerBase<TParserOperator>)(object)this).Initialize();
		IUpdateableRecord val = base.CreateOutputRecord();
		((RecordProducerBase<TParserOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<TParserOperator>)(object)this).OutputType, (IRecord)(object)val, base.OutputImplDescriptor);
		IRecordTypeDescriptor recordType = ((RecordProducerBase<TParserOperator>)(object)this).InputProperties.RecordSetType.RecordType;
		InputFieldReader = new InputFieldReader(recordType, ((AbstractParserOperator<TParserOperator>)((RecordProducerBase<TParserOperator>)(object)this).Operator).InputField, (long)((AbstractParserOperator<TParserOperator>)((RecordProducerBase<TParserOperator>)(object)this).Operator).MaxContentSize * 1024L, base.Context.Logger);
		IRecordTypeDescriptor recordType2 = ((RecordProducerBase<TParserOperator>)(object)this).OutputProperties.RecordSetType.RecordType;
		fieldMap = RecordTypeDescriptors.FindMapTo(recordType2, ((OperatorBase)((RecordProducerBase<TParserOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType);
		if (((AbstractParserOperator<TParserOperator>)((RecordProducerBase<TParserOperator>)(object)this).Operator).IsUsingBucket)
		{
			PropertiesField = (IUpdateableBucketField)val[((AbstractParserOperator<TParserOperator>)((RecordProducerBase<TParserOperator>)(object)this).Operator).BucketFieldName];
			inputBucketPosition = recordType.Position(((AbstractParserOperator<TParserOperator>)((RecordProducerBase<TParserOperator>)(object)this).Operator).BucketFieldName);
			Annotate = ((AbstractParserOperator<TParserOperator>)((RecordProducerBase<TParserOperator>)(object)this).Operator).Annotate;
		}
	}

	public override void ProcessRecord(IRecord record)
	{
		//IL_0043: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (record == null)
		{
			return;
		}
		IUpdateableRecord val = (IUpdateableRecord)((RecordProducerBase<TParserOperator>)(object)this).OutputProperties.Holder;
		Records.UpdateWithHolesFrom(val, record, fieldMap);
		val.Metadata.UpdateFrom(record.Metadata);
		try
		{
			((SingleOutputProducer<TParserOperator>)(object)this).SetNextRecords(ProcessInputRecord(record));
		}
		catch (ParsingException ex)
		{
			ParsingException ex2 = ex;
			string text = string.Empty;
			IField inputField = InputFieldReader.GetInputField(record);
			IStreamField val2 = (IStreamField)(object)((inputField is IStreamField) ? inputField : null);
			if (val2 != null)
			{
				text = val2.Uri.ToString();
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "Parsing error in document '{0}'.", new object[1] { text });
			throw new EvaluationException(text2, (Exception)(object)ex2);
		}
	}

	protected abstract IEnumerator<IRecord> ProcessInputRecord(IRecord inputRecord);

	protected void ResetBucketField(IRecord record)
	{
		if (((AbstractParserOperator<TParserOperator>)((RecordProducerBase<TParserOperator>)(object)this).Operator).IsUsingBucket)
		{
			PropertiesField.Clear();
			if (inputBucketPosition >= 0)
			{
				((IUpdateableField)PropertiesField).UpdateFrom(((IFieldTuple)record)[inputBucketPosition]);
			}
		}
	}
}
