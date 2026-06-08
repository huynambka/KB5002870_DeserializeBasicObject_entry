using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal sealed class CrawlerLanguageDetectorProducer : SingleOutputProducer<CrawlerLanguageDetectorOperator>
{
	internal const string LanguageUnknown = "unknown";

	internal const string DefaultFallback = "en";

	private char[] cBuffer;

	private List<KeyValuePair<string, IField>> inputs;

	private int? languageHintField;

	private int? secondaryLanguageHintField;

	private int? fileExtensionField;

	private int? titleField;

	private int contentClassField;

	private int externalIdField;

	private int? processingOutputField;

	private int? rankingOutputField;

	private int? languagesOutputField;

	private readonly IRecordSetTypeDescriptor type;

	private IUpdateableRecord holder;

	private readonly CrawlerLanguageDetectorOperator op;

	private static readonly string[] CjkLanguagesList = new string[5] { "zh-tw", "zh-cn", "ja", "ko", "th" };

	private static readonly string[] ContentClassDiscardList = new string[1] { "urn:content-class:SPSPeople" };

	internal byte[] Buffer;

	private string languageHint;

	private string secondaryLanguageHint;

	private string processingLanguage;

	private int? rankingLanguageCode;

	private string fileExtension;

	private string title;

	private string[] docLanguages;

	private string fallback;

	private HashSet<string> resultRefiners = new HashSet<string>();

	private int logCounter = -1;

	private readonly string externalIdFieldName = "externalId";

	private readonly string contentClassFieldName = "contentclass";

	internal CrawlerLanguageDetectorProducer(CrawlerLanguageDetectorOperator op, IRecordSetTypeDescriptor inputType)
	{
		type = inputType;
		this.op = op;
	}

	public CrawlerLanguageDetectorProducer()
	{
		languageHint = string.Empty;
		secondaryLanguageHint = string.Empty;
		processingLanguage = string.Empty;
		rankingLanguageCode = null;
		fallback = string.Empty;
		docLanguages = null;
		resultRefiners = null;
		inputs = null;
	}

	protected override void Initialize()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		((RecordProducerBase<CrawlerLanguageDetectorOperator>)(object)this).Initialize();
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<CrawlerLanguageDetectorOperator>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		((RecordProducerBase<CrawlerLanguageDetectorOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<CrawlerLanguageDetectorOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
		inputs = new List<KeyValuePair<string, IField>>();
		foreach (string inputField in op.InputFields)
		{
			if (type.RecordType[inputField] == null)
			{
				continue;
			}
			if (type.RecordType[inputField].Type is TextualType)
			{
				List<KeyValuePair<string, IField>> list = inputs;
				IUpdateableField obj = holder[inputField];
				list.Add(new KeyValuePair<string, IField>(inputField, (IField)(object)((obj is ITextualField) ? obj : null)));
				continue;
			}
			if (!(type.RecordType[inputField].Type is StringType))
			{
				throw new EvaluationException("Invalid input field type: " + type.RecordType[inputField].Type);
			}
			List<KeyValuePair<string, IField>> list2 = inputs;
			IUpdateableField obj2 = holder[inputField];
			list2.Add(new KeyValuePair<string, IField>(inputField, (IField)(object)((obj2 is IStringField) ? obj2 : null)));
		}
		contentClassField = type.RecordType.Position(contentClassFieldName);
		externalIdField = type.RecordType.Position(externalIdFieldName);
		languageHintField = null;
		if (op.LanguageHintField != null)
		{
			languageHintField = type.RecordType.Position(op.LanguageHintField);
		}
		secondaryLanguageHintField = null;
		if (op.SecondaryLanguageHintField != null)
		{
			secondaryLanguageHintField = type.RecordType.Position(op.SecondaryLanguageHintField);
		}
		fileExtensionField = null;
		if (op.FileExtensionField != null)
		{
			fileExtensionField = type.RecordType.Position(op.FileExtensionField);
		}
		titleField = null;
		if (op.TitleField != null)
		{
			titleField = type.RecordType.Position(op.TitleField);
		}
		processingOutputField = null;
		if (op.ProcessingOutputField != null)
		{
			processingOutputField = ((RecordProducerBase<CrawlerLanguageDetectorOperator>)(object)this).OutputType.RecordType.Position(op.ProcessingOutputField);
		}
		rankingOutputField = null;
		if (op.RankingOutputField != null)
		{
			rankingOutputField = ((RecordProducerBase<CrawlerLanguageDetectorOperator>)(object)this).OutputType.RecordType.Position(op.RankingOutputField);
		}
		languagesOutputField = null;
		if (op.LanguagesOutputField != null)
		{
			languagesOutputField = ((RecordProducerBase<CrawlerLanguageDetectorOperator>)(object)this).OutputType.RecordType.Position(op.LanguagesOutputField);
		}
		Buffer = new byte[Encoding.UTF8.GetMaxByteCount(op.MaximumCharacters)];
		cBuffer = new char[op.MaximumCharacters];
	}

	public override void ProcessRecord(IRecord record)
	{
		string fingerPrints = "";
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		holder.UpdateFrom(record, record.Descriptor.Count);
		GetInputFields(record);
		string text = ((contentClassField >= 0 && !((IFieldTuple)record)[contentClassField].IsNull()) ? ((IFieldTuple)record)[contentClassField].Value.ToString() : string.Empty);
		bool flag = IsLanguageDetectionApplicable(text);
		string text2 = languageHint;
		text2 = LanguageFunctions.ToCountryCode(languageHint);
		docLanguages = (flag ? TryDetectLanguage(text2, out fingerPrints) : new string[0]);
		fallback = "unknown";
		string text3 = SetDetectedLanguage(docLanguages, fallback, processingLanguage);
		rankingLanguageCode = GetRankingOutput(text3);
		fallback = GetFallback(text3, languageHint, secondaryLanguageHint);
		string text4 = processingLanguage;
		processingLanguage = GetProcessingLanguageOutput(text3, fallback, processingLanguage);
		resultRefiners = SetRefinersOutput(docLanguages, processingLanguage);
		SetOutputFields(rankingLanguageCode, processingLanguage, resultRefiners);
		bool flag2 = false;
		logCounter = (logCounter + 1) % 100;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100) || logCounter == 0)
		{
			flag2 = true;
		}
		if (flag2)
		{
			string text5 = ((externalIdField >= 0 && !((IFieldTuple)record)[externalIdField].IsNull()) ? ((IFieldTuple)record)[externalIdField].Value.ToString() : string.Empty);
			string text6 = (flag ? "B" : "NA");
			string text7 = string.Format(CultureInfo.InvariantCulture, "ID:{0} | LD:{1} | IL:{2} | H1:{3} | H2:{4} | CC:{5} | DLs:{6} | FB:{7} | DL:{8} | PL:{9} | FP:{10}", text5, text6, text4, languageHint, secondaryLanguageHint, text, string.Join(",", docLanguages), fallback, text3, processingLanguage, fingerPrints);
			ULS.SendTraceTag(8982529u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "LanguageDetection: {0}", new object[1] { text7 });
		}
		base.SetNextRecord((IRecord)(object)holder);
	}

	private bool IsLanguageDetectionApplicable(string contentClass)
	{
		string[] contentClassDiscardList = ContentClassDiscardList;
		foreach (string value in contentClassDiscardList)
		{
			if (contentClass.Contains(value))
			{
				return false;
			}
		}
		return true;
	}

	private void GetInputFields(IRecord record)
	{
		if (processingOutputField.HasValue)
		{
			processingLanguage = ((IFieldTuple)record)[processingOutputField.Value].Value as string;
		}
		if (languageHintField.HasValue)
		{
			languageHint = (((IFieldTuple)record)[languageHintField.Value].Value as string) ?? string.Empty;
		}
		if (secondaryLanguageHintField.HasValue)
		{
			secondaryLanguageHint = (((IFieldTuple)record)[secondaryLanguageHintField.Value].Value as string) ?? string.Empty;
		}
		if (fileExtensionField.HasValue)
		{
			fileExtension = (((IFieldTuple)record)[fileExtensionField.Value].Value as string) ?? string.Empty;
		}
		if (titleField.HasValue)
		{
			title = (((IFieldTuple)record)[titleField.Value].Value as string) ?? string.Empty;
		}
	}

	private string[] TryDetectLanguage(string countryHint, out string fingerPrints)
	{
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		string[] array = new string[0];
		int num = 0;
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, IField> input in inputs)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string key = input.Key;
			IField value = input.Value;
			long num2 = -1L;
			bool flag = true;
			ITextualField val = (ITextualField)(object)((value is ITextualField) ? value : null);
			string text;
			int charCount;
			if (val != null)
			{
				text = "Textual";
				if (!((IField)val).IsNull())
				{
					flag = false;
					try
					{
						SeekableTextReader contentReader = val.GetContentReader(0L, (long)op.MaximumCharacters);
						try
						{
							charCount = ((TextReader)(object)contentReader).Read(cBuffer, 0, op.MaximumCharacters);
						}
						finally
						{
							((IDisposable)contentReader)?.Dispose();
						}
						num = GetBytes(cBuffer, charCount, ref Buffer);
					}
					catch (Exception ex)
					{
						if (ex is ArgumentNullException || ex is ArgumentOutOfRangeException || ex is ArgumentException || ex is ObjectDisposedException || ex is IOException)
						{
							ULS.SendTraceTag(3981453u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, string.Format(CultureInfo.InvariantCulture, "CrawlerLanguageDetectorEvaluator.TryDetectLanguage- Exception occured while reading a Textual input: <name>{0}</name>", new object[1] { ex.Message }));
							throw;
						}
					}
					((IAnnotatableField)val).Read(0L, (long)op.MaximumCharacters);
					num2 = ((IField)(object)val).TextLength();
				}
			}
			else
			{
				IStringField val2 = (IStringField)(object)((value is IStringField) ? value : null);
				if (val2 == null)
				{
					throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Unexpected internal type error of input {0} : {1}", new object[2] { key, value }));
				}
				text = "String";
				if (!((IField)val2).IsNull())
				{
					flag = false;
					try
					{
						SeekableTextReader contentReader2 = ((IField)(object)val2).GetContentReader();
						try
						{
							charCount = ((TextReader)(object)contentReader2).Read(cBuffer, 0, op.MaximumCharacters);
						}
						finally
						{
							((IDisposable)contentReader2)?.Dispose();
						}
						num = GetBytes(cBuffer, charCount, ref Buffer);
					}
					catch (Exception ex2)
					{
						if (ex2 is ArgumentNullException || ex2 is ArgumentOutOfRangeException || ex2 is ArgumentException || ex2 is ObjectDisposedException || ex2 is IOException)
						{
							ULS.SendTraceTag(3981454u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, string.Format(CultureInfo.InvariantCulture, "CrawlerLanguageDetectorEvaluator.TryDetectLanguage- Exception occured while reading a string input: {0}. StackTrace {1}", new object[2]
							{
								ex2.GetType(),
								ex2.StackTrace
							}));
							throw;
						}
					}
					((IField)(object)val2).GetSubstring(new Range(0L, (long)op.MaximumCharacters));
					num2 = ((IField)(object)val2).TextLength();
				}
			}
			if (num == 0 && !string.IsNullOrEmpty(title))
			{
				byte[] bytes = Encoding.UTF8.GetBytes(title);
				array = BlingLanguageDetector.IdentifyLanguage(bytes, title.Length, countryHint, int.MaxValue).ToArray();
				ULS.SendTraceTag(520373387u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Use title for detect : {0}, detector language with title is {1}, file extension is : {2}", new object[3] { title, array, fileExtension });
			}
			else
			{
				array = BlingLanguageDetector.IdentifyLanguage(Buffer, num, countryHint, int.MaxValue).ToArray();
			}
			stringBuilder.Append(string.Join(",", key, text, num2));
			if (flag)
			{
				stringBuilder.Append(",NULL");
			}
			list.Add(stringBuilder.ToString());
			if (array.Length > 0)
			{
				break;
			}
		}
		fingerPrints = string.Join(" # ", list);
		return array;
	}

	internal static int GetBytes(char[] cbuffer, int charCount, ref byte[] byteBuffer)
	{
		int bytes;
		try
		{
			bytes = Encoding.UTF8.GetBytes(cbuffer, 0, charCount, byteBuffer, 0);
		}
		catch (ArgumentException ex)
		{
			byteBuffer = new byte[byteBuffer.Length + cbuffer.Length];
			bytes = Encoding.UTF8.GetBytes(cbuffer, 0, charCount, byteBuffer, 0);
			ULS.SendTraceTag(3981455u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, string.Format(CultureInfo.InvariantCulture, "CLD/LanguageDetectorEvaluator.GetBytes- ArgumentException occured in Encoding.UTF8.GetBytes. Byte buffer created with new byte size [MaxCharacters + charArray length]. Actual exception: {0}. StackTrace: {1}", new object[2]
			{
				ex.GetType(),
				ex.StackTrace
			}));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(3981456u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)20, string.Format(CultureInfo.InvariantCulture, "CLD/LanguageDetectorEvaluator.GetBytes- Exception occured in Encoding.UTF8.GetBytes: {0}. StackTrace: {1}", new object[2]
			{
				ex2.GetType(),
				ex2.StackTrace
			}));
			throw;
		}
		return bytes;
	}

	internal static string GetFallback(string detectedLanguage, string langHint, string secLangHint)
	{
		string text;
		if (detectedLanguage == "unknown" && !string.IsNullOrEmpty(langHint))
		{
			text = LanguageFunctions.ToLanguageCode(langHint);
			if (string.IsNullOrEmpty(text))
			{
				text = "en";
			}
		}
		else if (!(detectedLanguage == "unknown") || string.IsNullOrEmpty(secLangHint))
		{
			text = ((!(detectedLanguage == "unknown")) ? "en" : "en");
		}
		else
		{
			text = LanguageFunctions.ToLanguageCode(secLangHint);
			if (string.IsNullOrEmpty(text))
			{
				text = "en";
			}
		}
		return text;
	}

	internal static string SetDetectedLanguage(string[] doclangs, string fallbackLanguage, string procLanguage)
	{
		string result = null;
		if (string.IsNullOrEmpty(procLanguage))
		{
			if (doclangs != null)
			{
				result = ((doclangs.Count() != 0) ? doclangs[0] : fallbackLanguage);
			}
		}
		else
		{
			result = LanguageFunctions.ToLanguageCode(procLanguage);
		}
		return result;
	}

	internal static int? GetRankingOutput(string detectedlanguage)
	{
		int? num = null;
		if (!string.IsNullOrEmpty(detectedlanguage))
		{
			if (detectedlanguage == "zh-tw" || detectedlanguage == "zh-cn")
			{
				detectedlanguage = "zh-cn";
			}
			num = LanguageFunctions.ToCultureIdentifier(detectedlanguage);
			int? num2 = num;
			if (num2.GetValueOrDefault() == 0 && num2.HasValue)
			{
				num = null;
			}
		}
		return num;
	}

	internal string GetProcessingLanguageOutput(string detectedLanguage, string fallbackLanguage, string processingLanguageOverride)
	{
		string text = LanguageFunctions.ToLanguageCode(processingLanguageOverride);
		if (string.IsNullOrEmpty(text) || text == "unknown")
		{
			text = ((detectedLanguage == "unknown" || string.IsNullOrEmpty(detectedLanguage)) ? fallbackLanguage : detectedLanguage);
			if (languagesOutputField.HasValue && docLanguages != null)
			{
				if (docLanguages.Count() == 1)
				{
					text = docLanguages[0];
				}
				else if (docLanguages.Count() > 1 && !CjkLanguagesList.Contains(docLanguages[0]) && CjkLanguagesList.Contains(docLanguages[1]))
				{
					text = docLanguages[1];
				}
			}
		}
		return text;
	}

	internal HashSet<string> SetRefinersOutput(string[] docLangsList, string procLanguage)
	{
		resultRefiners.Clear();
		if (languagesOutputField.HasValue)
		{
			if (docLangsList != null && docLangsList.Count() != 0)
			{
				foreach (string item in docLangsList)
				{
					resultRefiners.Add(item);
				}
				CheckForLanguageExceptions(docLangsList);
			}
			else
			{
				resultRefiners.Add(procLanguage);
			}
		}
		return resultRefiners;
	}

	private void CheckForLanguageExceptions(string[] docLangsList)
	{
		if (docLangsList.Contains("hr"))
		{
			resultRefiners.Add("sr");
			resultRefiners.Add("bs");
		}
		if (docLanguages.Contains("sr"))
		{
			resultRefiners.Add("bs");
		}
	}

	private void SetOutputFields(int? rankingCode, string procLanguage, IEnumerable<string> resultRefinersList)
	{
		if (rankingOutputField.HasValue)
		{
			holder[rankingOutputField.Value].Value = rankingCode;
		}
		if (processingOutputField.HasValue)
		{
			holder[processingOutputField.Value].Value = procLanguage;
		}
		if (languagesOutputField.HasValue)
		{
			holder[languagesOutputField.Value].Value = resultRefinersList.ToList();
		}
	}
}
