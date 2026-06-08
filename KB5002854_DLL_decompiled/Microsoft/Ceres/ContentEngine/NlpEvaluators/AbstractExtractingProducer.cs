using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Metadata;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

public abstract class AbstractExtractingProducer<TOperator> : SingleOutputProducer<TOperator> where TOperator : AbstractExtractingOperator<TOperator>
{
	private delegate void AppendMethod(object field, string text, long origStart, long origEnd, bool replacement);

	private delegate string SubstringMethod(long start, long end);

	private SafeRecordMaker safeRecordMaker;

	private IUpdateableRecord extractsHolder;

	private readonly MatchOutputMode outputMode;

	private readonly MatchOperatingMode operatingMode;

	private readonly UpdateMode? updateMode;

	private readonly string annotationName;

	private readonly string attributeName;

	private static readonly Regex AnnotationNameRegex = new Regex("^[a-zA-Z]+$");

	private long counter;

	private TransformationHandler transformationHandlerForRewrite;

	protected Exception ThreadException { get; set; }

	protected IEvaluationContext Context { get; private set; }

	protected RequiredContext RequiredContext { get; private set; }

	protected int InputFieldPosition { get; set; }

	protected MatchOutputMode OutputMode => outputMode;

	private Func<IFieldTuple, IAnnotation, bool> CompiledProcessingScope { get; set; }

	private Func<IAnnotation, bool> ProcessingScope { get; set; }

	public override int TransitiveMovePrefix => 0;

	protected AbstractExtractingProducer(IEvaluationContext context, RequiredContext requiredContext, AbstractExtractingOperator<TOperator> op)
	{
		Context = context;
		RequiredContext = requiredContext;
		outputMode = op.OutputMode;
		operatingMode = op.OperatingMode;
		attributeName = op.AttributeName;
		updateMode = null;
		annotationName = string.Empty;
	}

	protected AbstractExtractingProducer(IEvaluationContext context, RequiredContext requiredContext, AbstractExtractingOperator<TOperator> op, UpdateMode? updateMode, string annotationName)
	{
		Context = context;
		RequiredContext = requiredContext;
		outputMode = op.OutputMode;
		operatingMode = op.OperatingMode;
		attributeName = op.AttributeName;
		this.updateMode = updateMode;
		this.annotationName = annotationName;
	}

	protected override void Initialize()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Expected O, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected O, but got Unknown
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Expected O, but got Unknown
		TOperator val = ((RecordProducerBase<TOperator>)(object)this).Operator;
		extractsHolder = Extracts.CreateRecord(val.AnnotationDetail);
		IRecordTypeDescriptor recordType = ((RecordProducerBase<TOperator>)(object)this).InputProperties.RecordSetType.RecordType;
		TOperator val2 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		InputFieldPosition = recordType.Position(val2.InputField);
		if (InputFieldPosition < 0)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			object[] array = new object[1];
			TOperator val3 = ((RecordProducerBase<TOperator>)(object)this).Operator;
			array[0] = val3.InputField;
			throw new EvaluationException(string.Format(invariantCulture, "Cannot locate field {0} in input record.", array));
		}
		Regex annotationNameRegex = AnnotationNameRegex;
		TOperator val4 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		if (annotationNameRegex.IsMatch(val4.InternalProcessingScope))
		{
			ProcessingScope = delegate(IAnnotation x)
			{
				string name = x.Name;
				TOperator val11 = ((RecordProducerBase<TOperator>)(object)this).Operator;
				return name == val11.InternalProcessingScope;
			};
		}
		else
		{
			TOperator val5 = ((RecordProducerBase<TOperator>)(object)this).Operator;
			if (!string.IsNullOrEmpty(val5.InternalProcessingScope))
			{
				TOperator val6 = ((RecordProducerBase<TOperator>)(object)this).Operator;
				Func<IFieldTuple, IAnnotation, bool?> func = AnnotationPredicates.ParsePredicate(val6.InternalProcessingScope, Context, ((RecordProducerBase<TOperator>)(object)this).InputProperties.RecordSetType.RecordType);
				NullableConverter val7 = new NullableConverter(func);
				CompiledProcessingScope = val7.Execute;
			}
		}
		switch (outputMode)
		{
		case MatchOutputMode.Annotate:
			if (RequiredContext == RequiredContext.FullRecord && operatingMode == MatchOperatingMode.OnDemand)
			{
				safeRecordMaker = SafeRecordMaker.Full(((RecordProducerBase<TOperator>)(object)this).InputProperties, (SafeRecordMode)1);
				TOperator val10 = ((RecordProducerBase<TOperator>)(object)this).Operator;
				((RecordProducerBase<TOperator>)(object)this).OutputProperties = new RecordSetProperties(val10.Outputs[0].RecordSetType);
			}
			break;
		case MatchOutputMode.Rewrite:
		{
			TransformationSpecification transformationSpecification = new TransformationSpecification();
			if (InputFieldPosition > 0)
			{
				transformationSpecification.AddPrefix(0, ((RecordProducerBase<TOperator>)(object)this).InputProperties.RecordSetType, InputFieldPosition);
			}
			FieldOccurrence val9 = ((RecordProducerBase<TOperator>)(object)this).InputProperties.RecordSetType.RecordType[InputFieldPosition];
			transformationSpecification.AddOwn(val9.Name, val9.Type, canBeNull: true);
			int[] array2 = new int[((RecordProducerBase<TOperator>)(object)this).InputProperties.RecordSetType.RecordType.Count - InputFieldPosition - 1];
			for (int num = 0; num < array2.Length; num++)
			{
				array2[num] = InputFieldPosition + 1 + num;
			}
			transformationSpecification.AddSubset(0, ((RecordProducerBase<TOperator>)(object)this).InputProperties.RecordSetType, array2);
			transformationHandlerForRewrite = new TransformationHandler(transformationSpecification, (RecordSetProperties[])(object)new RecordSetProperties[1] { ((RecordProducerBase<TOperator>)(object)this).InputProperties });
			((RecordProducerBase<TOperator>)(object)this).OutputProperties = transformationHandlerForRewrite.OutputProperties;
			break;
		}
		default:
		{
			((IRecord)(object)extractsHolder).Clear();
			IRecordSetTypeDescriptor outputType = ((RecordProducerBase<TOperator>)(object)this).OutputType;
			IUpdateableRecord obj = extractsHolder;
			TOperator val8 = ((RecordProducerBase<TOperator>)(object)this).Operator;
			((RecordProducerBase<TOperator>)(object)this).OutputProperties = new RecordSetProperties(outputType, (IRecord)(object)obj, Extracts.GetImplementationDescriptor(val8.AnnotationDetail));
			break;
		}
		case MatchOutputMode.Keep:
		case MatchOutputMode.Reject:
			break;
		}
	}

	public override void ProcessRecord(IRecord record)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		if (((IFieldTuple)record)[InputFieldPosition].Value == null)
		{
			switch (outputMode)
			{
			case MatchOutputMode.Annotate:
			case MatchOutputMode.Reject:
				base.SetNextRecord(record);
				break;
			case MatchOutputMode.Rewrite:
				transformationHandlerForRewrite.Update(0, record);
				base.SetNextRecord(transformationHandlerForRewrite.OutputProperties.Holder);
				break;
			default:
				throw new InvalidOperationException($"OutputMode '{Enum.GetName(typeof(MatchOutputMode), outputMode)}' not implemented");
			case MatchOutputMode.Extract:
			case MatchOutputMode.Keep:
				break;
			}
			return;
		}
		switch (outputMode)
		{
		case MatchOutputMode.Annotate:
		{
			IRecord val2 = ((operatingMode != MatchOperatingMode.OnDemand || RequiredContext != RequiredContext.FullRecord) ? record : safeRecordMaker.Backup(record));
			IField val3 = ((IFieldTuple)val2)[InputFieldPosition];
			ITreeNodeField val4 = (ITreeNodeField)(object)((val3 is ITreeNodeField) ? val3 : null);
			ITextualField val5 = (ITextualField)((val4 == null) ? ((object)(ITextualField)val3) : ((object)val4.TextualView));
			IAnnotationStoreReader val6 = ((IAnnotatableField)val5).AnnotationStore.OpenReader();
			try
			{
				IAnnotationStore annotationStore = ((IAnnotatableField)val5).AnnotationStore;
				TOperator val7 = ((RecordProducerBase<TOperator>)(object)this).Operator;
				IAnnotationStoreReadWriter val8 = annotationStore.OpenReadWriter(val7.Label);
				try
				{
					foreach (IAnnotation inputChunk in GetInputChunks(val6, record))
					{
						IEnumerable<IRecord> enumerable = Process((RequiredContext == RequiredContext.FullRecord) ? val2 : null, (IField)(object)val5, extractsHolder, val6, inputChunk);
						if (operatingMode == MatchOperatingMode.OnDemand)
						{
							IEnumerator<IRecord> enumerator2 = enumerable.GetEnumerator();
							TOperator val9 = ((RecordProducerBase<TOperator>)(object)this).Operator;
							val8.PutAnnotationProducer(enumerator2, '/', '/', val9.OutputTextualType, consume: false);
						}
						else
						{
							WriteToAnnotationStore(val8, enumerable);
						}
					}
					val8.Checkpoint(Range.MaxRange);
					if (val4 != null && updateMode.HasValue && !string.IsNullOrEmpty(annotationName) && !string.IsNullOrEmpty(attributeName))
					{
						((TreeNodeField)(object)val4).UpdateTreeNode(updateMode.Value, annotationName, attributeName);
					}
				}
				finally
				{
					((IDisposable)val8)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val6)?.Dispose();
			}
			base.SetNextRecord(record);
			break;
		}
		case MatchOutputMode.Keep:
		case MatchOutputMode.Reject:
		{
			bool flag = GetExtractProducer(record).Any();
			if (outputMode == MatchOutputMode.Reject)
			{
				flag = !flag;
			}
			if (flag)
			{
				base.SetNextRecord(record);
			}
			break;
		}
		case MatchOutputMode.Extract:
		{
			if (Extracts.IsExtractsTypeDescriptor(record.Descriptor.Type))
			{
				((IRecord)(object)extractsHolder).SetDocId(record.GetDocId());
			}
			else
			{
				((IRecord)(object)extractsHolder).SetDocId(record.Metadata.SequenceId);
			}
			IUpdateableRecord record2 = extractsHolder;
			TOperator val = ((RecordProducerBase<TOperator>)(object)this).Operator;
			((IRecord)(object)record2).SetOrigin(val.Label ?? string.Empty);
			((IRecordMetadata)extractsHolder.Metadata).SequenceId = ++counter;
			base.SetNextRecords(GetExtractProducer(record).GetEnumerator());
			break;
		}
		case MatchOutputMode.Rewrite:
		{
			transformationHandlerForRewrite.Update(0, record);
			IUpdateableField holderFor = transformationHandlerForRewrite.GetHolderFor(InputFieldPosition);
			IEnumerable<IRecord> extractProducer = GetExtractProducer(record);
			Rewrite(record, extractProducer, holderFor);
			base.SetNextRecord(transformationHandlerForRewrite.OutputProperties.Holder);
			break;
		}
		default:
			throw new InvalidOperationException($"OutputMode '{Enum.GetName(typeof(MatchOutputMode), outputMode)}' not implemented");
		}
	}

	private IEnumerable<IAnnotation> GetInputChunks(IAnnotationStoreReader reader, IRecord record)
	{
		if (ProcessingScope != null || CompiledProcessingScope != null)
		{
			bool foundScope = false;
			foreach (IAnnotation a in AnnotationStoreReaderConvenience.Query(reader, ProcessingScope ?? AnnotationPredicates.CreateWrapper<bool>(CompiledProcessingScope, (IFieldTuple)(object)record), false))
			{
				foundScope = true;
				yield return a;
			}
			if (foundScope)
			{
			}
		}
		else
		{
			yield return null;
		}
	}

	private void WriteToAnnotationStore(IAnnotationStoreReadWriter writer, IEnumerable<IRecord> producer)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		foreach (IRecord item in producer)
		{
			TOperator val = ((RecordProducerBase<TOperator>)(object)this).Operator;
			writer.AddCommand(Extracts.ToAnnotationCommand(writer, item, (AnnotationDetail)2, '/', '/', val.OutputTextualType));
		}
	}

	private static void AppendToTextual(object field, string text, long origStart, long origEnd, bool replacement)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((IUpdateableTextualField)field).Append(text);
	}

	private static void AppendToString(object field, string text, long origStart, long origEnd, bool replacement)
	{
		((StringBuilder)field).Append(text);
	}

	private void Rewrite(IRecord record, IEnumerable<IRecord> enumerable, IUpdateableField output)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		IField inputField = ((IFieldTuple)record)[InputFieldPosition];
		IUpdateableTextualField val = (IUpdateableTextualField)(object)((output is IUpdateableTextualField) ? output : null);
		AppendMethod appendMethod;
		SubstringMethod substringMethod;
		object obj;
		if (val != null)
		{
			appendMethod = AppendToTextual;
			ITextualField val2 = (ITextualField)inputField;
			substringMethod = ((IAnnotatableField)val2).Read;
			obj = output;
			val.ResetFieldAndAnnotations();
		}
		else
		{
			obj = new StringBuilder();
			appendMethod = AppendToString;
			substringMethod = (long x, long y) => ((IStringField)inputField).StringValue.Substring((int)x, (int)(y - x));
		}
		long num = 0L;
		foreach (IRecord item in enumerable)
		{
			long start = item.GetStart();
			long end = item.GetEnd();
			if (start >= num)
			{
				if (start > num)
				{
					appendMethod(obj, substringMethod(num, start), start, end, replacement: false);
				}
				if (end > start)
				{
					appendMethod(obj, item.GetTextAsString(), start, end, replacement: true);
				}
				num = end;
			}
		}
		if (num < inputField.TextLength())
		{
			appendMethod(obj, substringMethod(num, inputField.TextLength()), num, inputField.TextLength(), replacement: false);
		}
		if (val != null)
		{
			val.Seal();
		}
		else
		{
			((IUpdateableStringField)output).StringValue = obj.ToString();
		}
	}

	private IEnumerable<IRecord> GetExtractProducer(IRecord record)
	{
		IField val = ((IFieldTuple)record)[InputFieldPosition];
		IRecord inputRecord = ((RequiredContext == RequiredContext.FullRecord) ? record : null);
		ITreeNodeField val2 = (ITreeNodeField)(object)((val is ITreeNodeField) ? val : null);
		if (val2 != null)
		{
			ITextualField textualView = val2.TextualView;
			IAnnotationStoreReader reader = ((IAnnotatableField)textualView).AnnotationStore.OpenReader();
			return Process(inputRecord, (IField)(object)textualView, extractsHolder, reader, null);
		}
		ITextualField val3 = (ITextualField)(object)((val is ITextualField) ? val : null);
		if (val3 != null)
		{
			IAnnotationStoreReader reader2 = ((IAnnotatableField)val3).AnnotationStore.OpenReader();
			return Process(inputRecord, val, extractsHolder, reader2, null);
		}
		return Process(inputRecord, val, extractsHolder, null, null);
	}

	public abstract IEnumerable<IRecord> Process(IRecord inputRecord, IField field, IUpdateableRecord holder, IAnnotationStoreReader reader, IAnnotation scopeAnnotation);

	protected override void ReleaseManagedResources()
	{
		if (ThreadException != null)
		{
			HandleException();
		}
	}

	public override void Flush()
	{
		base.Flush();
		counter = 0L;
	}

	protected virtual void HandleException()
	{
		Console.WriteLine(ThreadException);
		throw ThreadException;
	}
}
