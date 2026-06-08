using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.Processing;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Services.Diagnostics;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.WordBreaker;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.Tokenizer;

internal sealed class WordBreakerTokenizerProducer : CieSingleOutputProducer<WordBreakerOperator>
{
	internal const string WordBreakerMaxAnnotationsParam = "WordBreakerMaxAnnotations";

	internal const string WordBreakerTimeoutParam = "WordBreakerTimeout";

	internal const string CurrentIterationFieldNameParam = "CurrentIterationFieldName";

	internal const string WordBreakerTruncationErrorTag = "wordbreakertruncated";

	private const int DefaultTimeoutSeconds = 10;

	private static readonly string ComponentName = typeof(WordBreakerTokenizerProducer).FullName;

	private readonly WordBreakerOperator op;

	private static readonly WordBreakerService wbService = WordBreakerService.Instance;

	private WordBreakerContext wbContext;

	private int languageFieldPos;

	private int inputFieldPos;

	private int booleanFieldPos;

	private int propertiesFieldPos;

	private int errorCodeFieldPos = -1;

	private int idFieldPos;

	private IUpdateableRecord holder;

	private WordBreakerOutputConsumer<WordBreakerOperator> consumer;

	private long lastSequenceId;

	private static readonly Guid ScrubUrlKillSwitch = new Guid("6ee33997-ea7d-4eef-8c98-2bfd38abcfab");

	private bool aborted;

	private TimeSpan timeout = TimeSpan.FromSeconds(10.0);

	private readonly Stopwatch watch = new Stopwatch();

	public override bool Aborted
	{
		get
		{
			if (!(watch.Elapsed > timeout))
			{
				return aborted;
			}
			return true;
		}
		set
		{
			aborted = value;
		}
	}

	internal WordBreakerTokenizerProducer(WordBreakerOperator op, IEvaluationContext context)
		: base(context)
	{
		this.op = op;
		wbContext = wbService.CreateWordBreakerContext(context);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2127620u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "WordBreakerTokenizerProducer {0} is using the wordbreaker context {1}.", new object[2]
			{
				((object)this).GetHashCode().ToString("x"),
				wbContext.GetHashCode().ToString("x")
			});
		}
	}

	internal static string GetDocumentId(IRecord record, int idFieldPosition, bool isVerboseLoggingEnabled)
	{
		string text = null;
		if (!isVerboseLoggingEnabled)
		{
			return "<scrubbed url>";
		}
		if (idFieldPosition >= 0)
		{
			text = ((object)((IFieldTuple)record)[idFieldPosition]).ToString();
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = string.Format(CultureInfo.InvariantCulture, "Seq# {0}, Correlation {1}", new object[2]
			{
				record.Metadata.SequenceId,
				DiagnosticsHelper.CurrentCorrelationId
			});
		}
		return "<name>" + text + "</name>";
	}

	internal string GetDocumentId(IRecord record)
	{
		string text = null;
		if (idFieldPos >= 0)
		{
			text = ((object)((IFieldTuple)record)[idFieldPos]).ToString();
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = string.Format(CultureInfo.InvariantCulture, "Seq# {0}, Correlation {1}", new object[2]
			{
				record.Metadata.SequenceId,
				DiagnosticsHelper.CurrentCorrelationId
			});
		}
		return text;
	}

	public override void ProcessRecord(IRecord inputRecord)
	{
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		watch.Restart();
		if (inputRecord == null)
		{
			throw new ArgumentNullException("inputRecord");
		}
		holder.UpdateFrom(inputRecord);
		IUpdateableField obj = holder[inputFieldPos];
		IUpdateableTextualField val = (IUpdateableTextualField)(object)((obj is IUpdateableTextualField) ? obj : null);
		if (val == null)
		{
			throw new EvaluateException(string.Format(CultureInfo.InvariantCulture, "Expected a TextualField for the input field {0}", new object[1] { ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.InputField }));
		}
		if (((IUpdateableField)val).Value == null || WordBreakerHasAlreadyRun(val))
		{
			((SingleOutputProducer<WordBreakerOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
			return;
		}
		WordBreakerUtils.MarkFieldAsWordBroken(val, ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.TokenAnnotationName, ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.AltTokenAnnotationName, ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.AnnotateNGramsForTokenSegments, ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.PrefixAllQueryTerms);
		string text = (string)((IFieldTuple)inputRecord)[languageFieldPos].Value;
		bool flag = booleanFieldPos >= 0 && (bool)((IFieldTuple)inputRecord)[booleanFieldPos].Value;
		if (string.IsNullOrEmpty(text) || flag)
		{
			text = "en";
		}
		if (((IAnnotatableField)val).AnnotationStore != null)
		{
			IAnnotationStoreReadWriter val2 = ((IAnnotatableField)val).AnnotationStore.OpenReadWriter(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.Label);
			try
			{
				consumer.Reset(wbContext, val2, inputRecord);
				consumer.ResetCounter();
				bool flag2 = wbService.Tokenize(wbContext, (TextReader)(object)((IContentReaderCursorField)val).ContentReader, text, consumer) && wbContext.IsRunSatisfactory();
				val2.Checkpoint(Range.MaxRange);
				ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.WordBreakerFieldsProcessed, 1L);
				if (text != wbContext.LastWordBreakerLanguage)
				{
					ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.WordBreakerFieldsByFallback, 1L);
				}
				if (lastSequenceId != inputRecord.Metadata.SequenceId)
				{
					wbContext.IncrementDocumentCounter();
					ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.WordBreakerDocumentsProcessed, 1L);
					lastSequenceId = inputRecord.Metadata.SequenceId;
				}
				if (!flag2)
				{
					string empty = string.Empty;
					empty = (KillSwitch.IsActivated(ScrubUrlKillSwitch, "10/11/2017", "TWSCPTA_ScrubUrlInWBKillSwitch") ? GetDocumentId(inputRecord) : GetDocumentId(inputRecord, idFieldPos, ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200)));
					if (wbContext.LastStatus == WordBreakerProcessingStatus.ConsumerAbort)
					{
						wbContext.IncrementTimeOutCounter();
						ULSEvent.eventLinguisticsWordBreakerTimedOut.Send(ULS.LogSourceName, empty, wbContext.LastWordBreakerDescription, (long)wbContext.LastProcessedInput, ((ITextualField)val).ContentSize, (long)wbContext.LastTokensDelivered);
						ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.WordBreakerDocumentsTimedOut, 1L);
					}
					else if (wbContext.LastStatus == WordBreakerProcessingStatus.AnnotationLimitExceeded || wbContext.LastStatus == WordBreakerProcessingStatus.InputLimitExceeded)
					{
						wbContext.IncrementTruncationCounter();
						ULSEvent.eventLinguisticsWordBreakerExceededProcessingThreshold.Send(ULS.LogSourceName, empty, wbContext.LastWordBreakerDescription, (long)wbContext.LastProcessedInput, ((ITextualField)val).ContentSize, (long)wbContext.LastTokensDelivered);
						ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.WordBreakerDocumentsExceededThreshold, 1L);
					}
					else if (wbContext.LastStatus == WordBreakerProcessingStatus.InternalError)
					{
						ULSEvent.eventLinguisticsWordBreakerInternalError.Send(ULS.LogSourceName, empty, wbContext.LastErrorMessage, wbContext.LastWordBreakerDescription, (long)wbContext.LastProcessedInput, (long)wbContext.LastTokensDelivered);
					}
					else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
					{
						ULS.SendTraceTag(2220040u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": WordBreaker {0} aborted processing {1}, correlation {2}: internal error {3} (processing {4}/{5} characters, {6} tokens in {7} ms).", new object[8]
						{
							wbContext.LastWordBreakerDescription,
							empty,
							DiagnosticsHelper.CurrentCorrelationId,
							wbContext.LastErrorMessage,
							wbContext.LastProcessedInput,
							((ITextualField)val).ContentSize,
							wbContext.LastTokensDelivered,
							wbContext.LastProcessingTime
						});
					}
				}
				IUpdateableBucketField val3;
				if (op.EnablePartialProcessing && wbContext.LastStatus != WordBreakerProcessingStatus.InternalError)
				{
					IField obj2 = ((IFieldTuple)(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.IsIterating ? ((object)inputRecord) : ((object)holder)))[propertiesFieldPos];
					val3 = (IUpdateableBucketField)(object)((obj2 is IUpdateableBucketField) ? obj2 : null);
					if (val3 == null)
					{
						throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Abort processing (Cannot report partial processing status since PropertiesField is not a BucketField): {0}", new object[1] { wbContext.LastErrorMessage ?? "unknown internal error!" }));
					}
					SetPartiallyProcessedState(val3, !flag2);
					if (!flag2 && errorCodeFieldPos >= 0)
					{
						IField obj3 = ((IFieldTuple)(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.IsIterating ? ((object)inputRecord) : ((object)holder)))[errorCodeFieldPos];
						IUpdateableInt32Field val4 = (IUpdateableInt32Field)(object)((obj3 is IUpdateableInt32Field) ? obj3 : null);
						if (val4 == null)
						{
							throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Abort processing (Cannot report error code since ErrorCodeField is not an updatable Int32Field): {0}", new object[1] { wbContext.LastErrorMessage ?? "unknown internal error!" }));
						}
						int? nullableInt32Value = val4.NullableInt32Value;
						if (nullableInt32Value.HasValue)
						{
							int? num = nullableInt32Value;
							if (num.GetValueOrDefault() != 0 || !num.HasValue)
							{
								goto IL_0571;
							}
						}
						val4.Int32Value = ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.ErrorCodeValue;
						goto IL_0571;
					}
				}
				else if (!flag2)
				{
					throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Abort processing: {0}", new object[1] { wbContext.LastErrorMessage ?? "unknown internal error!" }));
				}
				goto end_IL_012a;
				IL_0571:
				if (!string.IsNullOrEmpty(op.ErrorTagsField))
				{
					SetErrorDetail(val3, op.ErrorTagsField, "wordbreakertruncated");
					if (!string.IsNullOrEmpty(op.ErrorPropertiesField))
					{
						string text2 = op.InputField;
						if (((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.IsIterating)
						{
							text2 = ((ITextualField)val).GetProperty("CurrentIterationFieldName");
						}
						if (text2 != null)
						{
							SetErrorDetail(val3, op.ErrorPropertiesField, text2);
						}
					}
				}
				end_IL_012a:;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		((SingleOutputProducer<WordBreakerOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
	}

	private static bool SetPartiallyProcessedState(IUpdateableBucketField propertiesBucket, bool isIndeedPartiallyProcessed)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (propertiesBucket == null)
		{
			throw new ArgumentNullException("propertiesBucket");
		}
		bool result = isIndeedPartiallyProcessed;
		if (((IBucketField)propertiesBucket)["IsPartiallyProcessed"] == null)
		{
			propertiesBucket.AddField("IsPartiallyProcessed", (IField)(object)StandardFields.GetStandardBooleanField((bool?)isIndeedPartiallyProcessed), (ITypeDescriptor)(object)BuiltInTypes.BooleanType);
		}
		else
		{
			IField obj = ((IBucketField)propertiesBucket)["IsPartiallyProcessed"];
			IUpdateableBooleanField val = (IUpdateableBooleanField)(object)((obj is IUpdateableBooleanField) ? obj : null);
			if (val == null)
			{
				throw new EvaluationException("Abort processing (Cannot report partial processing status since the property \"IsPartiallyProcessed\" exists and is not Boolean).");
			}
			if (!val.BooleanValue)
			{
				val.BooleanValue = isIndeedPartiallyProcessed;
			}
			result = val.BooleanValue;
		}
		return result;
	}

	private static void SetErrorDetail(IUpdateableBucketField propertiesBucket, string errorField, string errorValue)
	{
		if (propertiesBucket == null)
		{
			throw new ArgumentNullException("propertiesBucket");
		}
		if (((IBucketField)propertiesBucket)[errorField] == null)
		{
			IUpdateableListField<string> val = ((FieldImplDescriptorBase<ListType>)(object)StandardFields.ListDescriptor<string>((ITypeDescriptor)(object)BuiltInTypes.StringType)).CreateField() as IUpdateableListField<string>;
			val.Add(errorValue);
			propertiesBucket.AddField(errorField, (IField)(object)val, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType));
			return;
		}
		if (!(((IBucketField)propertiesBucket)[errorField] is IUpdateableListField<string> val2))
		{
			throw new EvaluateException(string.Format(CultureInfo.InvariantCulture, "Abort processing (Cannot set error tag since the property \"{0}\" exists and is not is not List<string>)", new object[1] { errorField }));
		}
		if (((IListField)val2).Count == 0 || !val2.List.Contains(errorValue))
		{
			val2.Add(errorValue);
		}
	}

	private bool WordBreakerHasAlreadyRun(IUpdateableTextualField tf)
	{
		if (((ITextualField)tf).GetProperty(TextualFieldPropertyCatalog.WordBreaker.Processed) == "True" && ((ITextualField)tf).GetProperty(TextualFieldPropertyCatalog.WordBreaker.TokenAnnotationName) == op.TokenAnnotationName && ((ITextualField)tf).GetProperty(TextualFieldPropertyCatalog.WordBreaker.AltTokenAnnotationName) == op.AltTokenAnnotationName)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2220041u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": Wordbreaker already run, skip processing.");
			}
			return true;
		}
		return false;
	}

	protected override void Initialize()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		((RecordProducerBase<WordBreakerOperator>)(object)this).Initialize();
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<WordBreakerOperator>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		((RecordProducerBase<WordBreakerOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<WordBreakerOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
		inputFieldPos = ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.InputField);
		if (inputFieldPos < 0)
		{
			throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Cannot locate field {0} in input record.", new object[1] { ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.InputField }));
		}
		languageFieldPos = ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.LanguageField);
		propertiesFieldPos = ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.PropertiesField);
		if (!string.IsNullOrEmpty(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.ErrorCodeField))
		{
			errorCodeFieldPos = ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.ErrorCodeField);
		}
		idFieldPos = ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.IdField);
		booleanFieldPos = ((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<WordBreakerOperator>)(object)this).Operator.BooleanFieldName);
		int? num = (int?)base.Context.GetProperty((object)"WordBreakerTimeout");
		if (num.HasValue && num.Value != 10)
		{
			ULS.SendTraceTag(21038998u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": Parameter {0} overriden to: {1}", new object[2] { "WordBreakerTimeout", num });
		}
		else
		{
			num = 10;
		}
		timeout = TimeSpan.FromSeconds(num.Value);
		int? num2 = (int?)base.Context.GetProperty((object)"WordBreakerMaxAnnotations");
		if (num2.HasValue && num2.Value != op.MaxAnnotations)
		{
			ULS.SendTraceTag(21038999u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": Parameter {0} overriden to: {1}", new object[2] { "WordBreakerMaxAnnotations", num2 });
		}
		else
		{
			num2 = op.MaxAnnotations;
		}
		consumer = new WordBreakerOutputConsumer<WordBreakerOperator>(base.Context, (RecordProducerBase<WordBreakerOperator>)(object)this, op.TokenAnnotationName, op.AltTokenAnnotationName, !op.AnnotateTokenSegments, num2, op.MaxInput);
	}

	protected override void ReleaseManagedResources()
	{
		((RecordProducerBase<WordBreakerOperator>)(object)this).ReleaseManagedResources();
		if (wbContext != null)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2127621u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "Disposing context {0} as part of ReleaseManagedResources of WordBreakerTokenizerProducer {1}.", new object[2]
				{
					wbContext.GetHashCode().ToString("x", CultureInfo.InvariantCulture),
					((object)this).GetHashCode().ToString("x", CultureInfo.InvariantCulture)
				});
			}
			wbContext.Dispose();
			wbContext = null;
		}
	}
}
