using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal sealed class LanguageDetectorProducer : SingleOutputProducer<LanguageDetectorOperator>
{
	private static readonly string ComponentName = typeof(LanguageDetectorEvaluator).FullName;

	private int inputField;

	private char[] cBuffer;

	private KeyValuePair<string, ITextualField> inputFieldPair;

	private int? fallbackLanguageField;

	private int? languageHintField;

	private int? documentLanguageOutputField;

	private int? languagesOutputField;

	private readonly IRecordSetTypeDescriptor type;

	private IUpdateableRecord holder;

	private readonly LanguageDetectorOperator op;

	internal byte[] Buffer;

	internal LanguageDetectorProducer(LanguageDetectorOperator op, IRecordSetTypeDescriptor inputType)
	{
		type = inputType;
		this.op = op;
	}

	protected override void Initialize()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		((RecordProducerBase<LanguageDetectorOperator>)(object)this).Initialize();
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<LanguageDetectorOperator>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		((RecordProducerBase<LanguageDetectorOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<LanguageDetectorOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
		inputField = type.RecordType.Position(op.InputField);
		if (!(type.RecordType[inputField].Type is TextualType))
		{
			throw new EvaluateException("Invalid input field type: " + type.RecordType[inputField].Type);
		}
		ref KeyValuePair<string, ITextualField> reference = ref inputFieldPair;
		string key = op.InputField;
		IUpdateableField obj = holder[inputField];
		reference = new KeyValuePair<string, ITextualField>(key, (ITextualField)(object)((obj is ITextualField) ? obj : null));
		fallbackLanguageField = null;
		if (op.FallbackLanguageField != null)
		{
			fallbackLanguageField = type.RecordType.Position(op.FallbackLanguageField);
		}
		languageHintField = null;
		if (op.LanguageHintField != null)
		{
			languageHintField = type.RecordType.Position(op.LanguageHintField);
		}
		documentLanguageOutputField = null;
		if (op.DocumentLanguageOutputField != null)
		{
			documentLanguageOutputField = ((RecordProducerBase<LanguageDetectorOperator>)(object)this).OutputType.RecordType.Position(op.DocumentLanguageOutputField);
		}
		languagesOutputField = null;
		if (op.LanguagesOutputField != null)
		{
			languagesOutputField = ((RecordProducerBase<LanguageDetectorOperator>)(object)this).OutputType.RecordType.Position(op.LanguagesOutputField);
		}
		Buffer = new byte[Encoding.UTF8.GetMaxByteCount(op.MaximumCharacters)];
		cBuffer = new char[op.MaximumCharacters];
	}

	public override void ProcessRecord(IRecord record)
	{
		int lengthOfBytes = 0;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Clear();
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		holder.UpdateFrom(record, record.Descriptor.Count);
		ITextualField value = inputFieldPair.Value;
		if (value != null)
		{
			if (!((IField)value).IsNull())
			{
				try
				{
					SeekableTextReader contentReader = value.GetContentReader(0L, (long)op.MaximumCharacters);
					try
					{
						int charCount = ((TextReader)(object)contentReader).Read(cBuffer, 0, op.MaximumCharacters);
						lengthOfBytes = CrawlerLanguageDetectorProducer.GetBytes(cBuffer, charCount, ref Buffer);
					}
					finally
					{
						((IDisposable)contentReader)?.Dispose();
					}
				}
				catch (Exception ex)
				{
					if (ex is ArgumentNullException || ex is ArgumentOutOfRangeException || ex is ArgumentException || ex is ObjectDisposedException || ex is IOException)
					{
						ULS.SendTraceTag(3981457u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, string.Format(CultureInfo.InvariantCulture, "LanguageDetectorEvaluator.ProcessRecord- Exception occured while reading the input stream: {0}. StackTrace: {1}", new object[2]
						{
							ex.GetType(),
							ex.StackTrace
						}));
						throw;
					}
				}
				string text = ((IAnnotatableField)value).Read(0L, (long)op.MaximumCharacters);
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Input {0} type=<Textual>(starting like \"{1}\"), length={2}", new object[3]
				{
					inputFieldPair.Key,
					(text.Trim().Length > 20) ? text.Trim().Substring(0, 20) : text.Trim(),
					((IField)(object)inputFieldPair.Value).TextLength()
				}));
			}
			else
			{
				stringBuilder.Append("InputField is <null>");
			}
		}
		string text2 = string.Empty;
		if (languageHintField.HasValue)
		{
			text2 = ((((IFieldTuple)record)[languageHintField.Value].Value as string) ?? string.Empty).Trim();
		}
		string text3 = "unknown";
		if (fallbackLanguageField.HasValue)
		{
			text3 = (((IFieldTuple)record)[fallbackLanguageField.Value].Value as string) ?? text3;
		}
		string[] array = new string[0];
		array = BlingLanguageDetector.IdentifyLanguage(Buffer, lengthOfBytes, text2, int.MaxValue).ToArray();
		if (documentLanguageOutputField.HasValue)
		{
			if (array == null || array.Length < 1 || string.IsNullOrEmpty(array[0]))
			{
				ULS.SendTraceTag(2218142u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": Document language could not be detected (hint was \"{0}\"): Setting fallback \"{1}\".", new object[2] { text2, text3 });
				holder[documentLanguageOutputField.Value].Value = text3;
				ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.LangIdFallBack, 1L);
			}
			else
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2218143u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": Document language detected as \"{0}\" of [{1}] (hint was \"{2}\").", new object[3]
					{
						array[0],
						string.Join(", ", array),
						text2
					});
				}
				holder[documentLanguageOutputField.Value].Value = array[0];
			}
		}
		if (languagesOutputField.HasValue)
		{
			if (array == null || array.Length < 1 || string.IsNullOrEmpty(array[0]))
			{
				List<string> list = new List<string>();
				list.Add(text3);
				holder[languagesOutputField.Value].Value = list;
			}
			else
			{
				holder[languagesOutputField.Value].Value = new List<string>(array);
			}
		}
		base.SetNextRecord((IRecord)(object)holder);
	}
}
