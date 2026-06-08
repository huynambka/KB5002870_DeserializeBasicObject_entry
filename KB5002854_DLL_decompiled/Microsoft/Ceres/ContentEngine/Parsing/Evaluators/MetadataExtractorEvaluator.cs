using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.ContentEngine.Services.AliasLookupTable;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.WordBreaker;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class MetadataExtractorEvaluator : ProducerEvaluator<MetadataExtractorOperator>
{
	internal sealed class MetadataExtractorProducer : SingleOutputProducer<MetadataExtractorOperator>
	{
		private class WordBreakerConsumer : IWordBreakerConsumer
		{
			private readonly List<Tuple<int, int>> words;

			public IEnumerable<Tuple<int, int>> Words => words;

			public WordBreakerConsumer()
			{
				words = new List<Tuple<int, int>>();
			}

			public bool OnToken(WordBreakerOutput token)
			{
				if (token.WordBreakerOutputType == WordBreakerOutputType.Word)
				{
					words.Add(new Tuple<int, int>(token.Start, token.End));
				}
				return true;
			}

			public bool Flush()
			{
				return true;
			}
		}

		private const int TextLimit = 4096;

		private const int DateLimit = 2048;

		private const string LangForName = "en";

		private static readonly string ComponentName = typeof(MetadataExtractorProducer).FullName;

		private static readonly IDictionary<string, FormatType> SupportedFormatIds = new Dictionary<string, FormatType>
		{
			{
				"PPT",
				FormatType.PowerPoint
			},
			{
				"PPS",
				FormatType.PowerPoint
			},
			{
				"POT",
				FormatType.PowerPoint
			},
			{
				"PPTX",
				FormatType.PowerPointX
			},
			{
				"PPTM",
				FormatType.PowerPointX
			},
			{
				"DOC",
				FormatType.Word
			},
			{
				"DOT",
				FormatType.Word
			},
			{
				"DOCX",
				FormatType.WordX
			},
			{
				"DOCM",
				FormatType.WordX
			}
		};

		private static readonly List<string> ContentClassExclusionList = new List<string> { "STS_ListItem_Announcements", "STS_ListItem_IssueTracking", "STS_ListItem_Tasks", "STS_ListItem_TasksWithTimelineAndHierarchy" };

		private readonly IAliasLookupService aliasLookupService;

		private int[] fieldMap;

		private IUpdateableRecord holder;

		private int tenantIdFieldPos = -1;

		private int bodyFieldPos = -1;

		private int languageFieldPos = -1;

		private int formatIdFieldPos = -1;

		private int idFieldPos = -1;

		private int contentClassFieldPos = -1;

		private readonly Stopwatch clock = new Stopwatch();

		private readonly WordBreakerContext wordbreakerContext;

		private readonly string logPrefix;

		private int propertyBucketFieldPos;

		private string titleProperty;

		private string authorProperty;

		private IUpdateableBucketField propertyBucketHolder;

		internal MetadataExtractorProducer(IEvaluationContext context, IAliasLookupService als)
		{
			aliasLookupService = als;
			wordbreakerContext = WordBreakerService.Instance.CreateWordBreakerContext(context);
			try
			{
				logPrefix = context.GetEvaluationConfig().LogPrefix;
			}
			catch (NotImplementedException)
			{
				logPrefix = "";
			}
		}

		protected override void Initialize()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Expected O, but got Unknown
			((RecordProducerBase<MetadataExtractorOperator>)(object)this).Initialize();
			IRecordTypeDescriptor recordType = ((OperatorBase)(object)((RecordProducerBase<MetadataExtractorOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType;
			IRecordTypeDescriptor recordType2 = ((OperatorBase)(object)((RecordProducerBase<MetadataExtractorOperator>)(object)this).Operator).SingleOutput.RecordSetType.RecordType;
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(recordType2);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<MetadataExtractorOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<MetadataExtractorOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			fieldMap = RecordTypeDescriptors.FindMapTo(recordType2, recordType);
			tenantIdFieldPos = recordType.Position(((RecordProducerBase<MetadataExtractorOperator>)(object)this).Operator.TenantIdField);
			bodyFieldPos = recordType.Position(((RecordProducerBase<MetadataExtractorOperator>)(object)this).Operator.BodyField);
			languageFieldPos = recordType.Position(((RecordProducerBase<MetadataExtractorOperator>)(object)this).Operator.LanguageField);
			formatIdFieldPos = recordType.Position(((RecordProducerBase<MetadataExtractorOperator>)(object)this).Operator.FormatIdField);
			idFieldPos = recordType.Position(((RecordProducerBase<MetadataExtractorOperator>)(object)this).Operator.IdField);
			contentClassFieldPos = recordType.Position(((RecordProducerBase<MetadataExtractorOperator>)(object)this).Operator.ContentClassField);
			propertyBucketFieldPos = recordType2.Position(((RecordProducerBase<MetadataExtractorOperator>)(object)this).Operator.CrawledPropertyBucket);
			propertyBucketHolder = (IUpdateableBucketField)holder[propertyBucketFieldPos];
			titleProperty = string.Join(":", ((RecordProducerBase<MetadataExtractorOperator>)(object)this).Operator.CrawledPropertyCategory, ((RecordProducerBase<MetadataExtractorOperator>)(object)this).Operator.ExtractedTitle);
			authorProperty = string.Join(":", ((RecordProducerBase<MetadataExtractorOperator>)(object)this).Operator.CrawledPropertyCategory, ((RecordProducerBase<MetadataExtractorOperator>)(object)this).Operator.ExtractedAuthor);
		}

		public override void ProcessRecord(IRecord record)
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Expected O, but got Unknown
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Expected O, but got Unknown
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Expected O, but got Unknown
			if (record != null)
			{
				string documentId = GetDocumentId(record);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100) && !string.IsNullOrEmpty(documentId))
				{
					ULS.SendTraceTag(6673349u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, logPrefix + " " + ComponentName + " : MetadataExtractor is starting to process document " + documentId);
					clock.Restart();
				}
				Records.UpdateWithHolesFrom(holder, record, fieldMap);
				holder.Metadata.UpdateFrom(record.Metadata);
				ITextualField body = (ITextualField)((IFieldTuple)record)[bodyFieldPos];
				ITextualField format = (ITextualField)((IFieldTuple)record)[formatIdFieldPos];
				IStringField contentClass = (IStringField)((IFieldTuple)record)[contentClassFieldPos];
				if (ShouldExtractMetadata(body, format, contentClass, out var formatType))
				{
					ProcessRecordMetaData(record, formatType);
				}
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100) && !string.IsNullOrEmpty(documentId))
				{
					clock.Stop();
					ULS.SendTraceTag(6673350u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, logPrefix + " " + ComponentName + " : MetadataExtractor finished to process document {0} (processing time = {1}ms).", new object[2] { documentId, clock.ElapsedMilliseconds });
				}
				base.SetNextRecord((IRecord)(object)holder);
			}
		}

		private bool ShouldExtractMetadata(ITextualField body, ITextualField format, IStringField contentClass, out FormatType formatType)
		{
			formatType = FormatType.Unsupported;
			if (ContentClassExclusionList.Any((string c) => c.Equals(contentClass.StringValue, StringComparison.InvariantCultureIgnoreCase)))
			{
				ULS.SendTraceTag(18384867u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, logPrefix + " " + ComponentName + " : Contentclass is in exclusion list. Skipping metadata extraction.");
				return false;
			}
			if (Fields.IsNull((IField)(object)body))
			{
				ULS.SendTraceTag(6673351u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, logPrefix + " " + ComponentName + " : Input field is null. Skipping metadata extraction.");
				return false;
			}
			if (Fields.IsNull((IField)(object)format))
			{
				ULS.SendTraceTag(6673352u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, logPrefix + " " + ComponentName + " : Format id field is null. Skipping metadata extraction.");
				return false;
			}
			string text = ((TextReader)(object)((IContentReaderCursorField)format).ContentReader).ReadToEnd();
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(6673353u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, logPrefix + " " + ComponentName + " : Format id field is empty. Skipping metadata extraction.");
				return false;
			}
			text = text.ToUpperInvariant();
			if (!SupportedFormatIds.TryGetValue(text, out formatType))
			{
				return false;
			}
			return true;
		}

		private string GetDocumentId(IRecord record)
		{
			if (idFieldPos >= 0)
			{
				IField obj = ((IFieldTuple)record)[idFieldPos];
				IStringField val = (IStringField)(object)((obj is IStringField) ? obj : null);
				if (val != null)
				{
					return val.StringValue;
				}
			}
			return null;
		}

		private void AddWords(TextContent textContent, string lang)
		{
			List<Word> list = new List<Word>();
			foreach (TextMetadata item in textContent.GetMetadataArray(EMetadataType.ELine))
			{
				int lineOffset = item.Offset;
				string text = textContent.GetText().Substring(item.Offset, item.Length);
				list.AddRange(from result in BreakText(lang, text)
					where result.Item2 > result.Item1
					select new Word(result.Item1 + lineOffset, result.Item2 - result.Item1));
			}
			foreach (Word item2 in list)
			{
				textContent.AddMetadata(item2);
			}
		}

		private IEnumerable<Tuple<int, int>> BreakText(string lang, string text)
		{
			WordBreakerConsumer wordBreakerConsumer = new WordBreakerConsumer();
			WordBreakerService.Instance.Tokenize(wordbreakerContext, new StringReader(text), lang, wordBreakerConsumer);
			return wordBreakerConsumer.Words;
		}

		private CultureInfo GetLanguage(IRecord record)
		{
			IField obj = ((IFieldTuple)record)[languageFieldPos];
			IStringField val = (IStringField)(object)((obj is IStringField) ? obj : null);
			if (val != null)
			{
				string stringValue = val.StringValue;
				try
				{
					return stringValue switch
					{
						"nb" => new CultureInfo(1044), 
						"nn" => new CultureInfo(2068), 
						"sr" => new CultureInfo(3098), 
						_ => new CultureInfo(stringValue), 
					};
				}
				catch (Exception ex)
				{
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(6673356u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, logPrefix + " " + ComponentName + " : Couldn't get CultureInfo for language '{0}' ({1}), will use the current culture info instead.", new object[2] { stringValue, ex.Message });
					}
				}
			}
			return CultureInfo.CurrentCulture;
		}

		private static TextContent ReadHeader(ITextualField bodyField, int limit, List<long> cps, HashSet<long> paragraphEnds, Dictionary<long, int> cpmaps)
		{
			TextContent textContent = new TextContent();
			long num = 0L;
			int num2 = 0;
			while (textContent.Length < limit)
			{
				long num3 = ((num2 < cps.Count) ? cps[num2] : bodyField.ContentSize);
				if (num3 - num > limit)
				{
					num3 = num + limit;
				}
				else if (num2 < cps.Count)
				{
					num2++;
				}
				string text = ((IAnnotatableField)bodyField).Read(num, num3);
				if (paragraphEnds.Contains(num3) && (string.IsNullOrEmpty(text) || (text.Last() != '\n' && text.Last() != '\r')))
				{
					text += "\n";
				}
				textContent.AddText(text);
				cpmaps.Add(num3, textContent.Length);
				num = num3;
				if (num3 == bodyField.ContentSize)
				{
					break;
				}
			}
			return textContent;
		}

		private void AddLines(TextContent textContent)
		{
			int num = 0;
			int num2;
			for (int i = 0; i < textContent.Length; i++)
			{
				char c = textContent[i];
				if (c == '\n')
				{
					num2 = i;
					if (num < num2)
					{
						MetaLine textMetadata = new MetaLine(num, num2 - num);
						textContent.AddMetadata(textMetadata);
					}
					num = i + 1;
				}
			}
			num2 = textContent.Length;
			if (num < num2)
			{
				MetaLine textMetadata2 = new MetaLine(num, num2 - num);
				textContent.AddMetadata(textMetadata2);
			}
		}

		private TextContent GetHeader(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0362: Unknown result type (might be due to invalid IL or missing references)
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_039c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0431: Unknown result type (might be due to invalid IL or missing references)
			//IL_0436: Unknown result type (might be due to invalid IL or missing references)
			//IL_044d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0452: Unknown result type (might be due to invalid IL or missing references)
			//IL_0466: Unknown result type (might be due to invalid IL or missing references)
			//IL_046b: Unknown result type (might be due to invalid IL or missing references)
			//IL_047f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0484: Unknown result type (might be due to invalid IL or missing references)
			ITextualField val = (ITextualField)((IFieldTuple)record)[bodyFieldPos];
			HashSet<long> hashSet = new HashSet<long>();
			List<Range> list = new List<Range>();
			HashSet<long> hashSet2 = new HashSet<long>();
			List<IAnnotation> list2 = new List<IAnnotation>();
			List<IAnnotation> list3 = new List<IAnnotation>();
			List<IAnnotation> list4 = new List<IAnnotation>();
			IAnnotationStoreReader val2 = ((IAnnotatableField)val).AnnotationStore.OpenReader();
			try
			{
				HashSet<string> annotationNames = new HashSet<string> { "font", "align", "bold", "token", "paragraph", "embedded" };
				List<IAnnotation> list5 = new List<IAnnotation>();
				long num = 0L;
				bool flag = false;
				foreach (IAnnotation item in val2.Query((Func<IAnnotation, bool>)((IAnnotation annotation) => annotationNames.Contains(annotation.Name)), 0L, 4096L, (SortOrder)0))
				{
					if (string.Equals(item.Name, "embedded"))
					{
						Range range = item.Range;
						if (((Range)(ref range)).Start == num)
						{
							flag = true;
						}
						break;
					}
					Range range2 = item.Range;
					if (((Range)(ref range2)).Start != num)
					{
						ProcessCache(list5, hashSet2, hashSet, list, list2, list3, list4);
						Range range3 = item.Range;
						num = ((Range)(ref range3)).Start;
					}
					list5.Add(item);
				}
				if (!flag)
				{
					ProcessCache(list5, hashSet2, hashSet, list, list2, list3, list4);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			Dictionary<long, int> dictionary = new Dictionary<long, int>();
			List<long> list6 = hashSet2.ToList();
			list6.Sort();
			TextContent textContent = ReadHeader(val, 4096, list6, hashSet, dictionary);
			AddLines(textContent);
			foreach (Range item2 in list)
			{
				Range current2 = item2;
				if (dictionary.ContainsKey(((Range)(ref current2)).Start) && dictionary.ContainsKey(((Range)(ref current2)).End))
				{
					int num2 = dictionary[((Range)(ref current2)).Start];
					int num3 = dictionary[((Range)(ref current2)).End];
					if (num3 <= textContent.Length && num3 > num2)
					{
						textContent.AddMetadata(new Word(num2, num3 - num2));
					}
				}
			}
			foreach (IAnnotation item3 in list4)
			{
				Range range4 = item3.Range;
				if (!dictionary.ContainsKey(((Range)(ref range4)).Start))
				{
					continue;
				}
				Range range5 = item3.Range;
				if (!dictionary.ContainsKey(((Range)(ref range5)).End))
				{
					continue;
				}
				Range range6 = item3.Range;
				int num4 = dictionary[((Range)(ref range6)).Start];
				Range range7 = item3.Range;
				int num5 = dictionary[((Range)(ref range7)).End];
				if (num5 > textContent.Length || num5 <= num4)
				{
					continue;
				}
				string attribute = ((IAnnotationAttributes)item3).GetAttribute("size");
				if (attribute != null)
				{
					try
					{
						int size = int.Parse(attribute) / 2;
						FontSize fontSize = new FontSize(num4, num5 - num4);
						fontSize.Size = size;
						FontSize textMetadata = fontSize;
						textContent.AddMetadata(textMetadata);
					}
					catch (ArgumentException)
					{
					}
					catch (FormatException)
					{
					}
				}
			}
			foreach (IAnnotation item4 in list2)
			{
				Range range8 = item4.Range;
				if (!dictionary.ContainsKey(((Range)(ref range8)).Start))
				{
					continue;
				}
				Range range9 = item4.Range;
				if (dictionary.ContainsKey(((Range)(ref range9)).End))
				{
					Range range10 = item4.Range;
					int num6 = dictionary[((Range)(ref range10)).Start];
					Range range11 = item4.Range;
					int num7 = dictionary[((Range)(ref range11)).End];
					if (num7 <= textContent.Length && num7 > num6)
					{
						TextAlignment textAlignment = new TextAlignment(num6, num7 - num6);
						textAlignment.Alignment = ETextAlignment.EAlignmentCenter;
						TextAlignment textMetadata2 = textAlignment;
						textContent.AddMetadata(textMetadata2);
					}
				}
			}
			foreach (IAnnotation item5 in list3)
			{
				Range range12 = item5.Range;
				if (!dictionary.ContainsKey(((Range)(ref range12)).Start))
				{
					continue;
				}
				Range range13 = item5.Range;
				if (dictionary.ContainsKey(((Range)(ref range13)).End))
				{
					Range range14 = item5.Range;
					int num8 = dictionary[((Range)(ref range14)).Start];
					Range range15 = item5.Range;
					int num9 = dictionary[((Range)(ref range15)).End];
					if (num9 <= textContent.Length && num9 > num8)
					{
						FontStyle fontStyle = new FontStyle(num8, num9 - num8);
						fontStyle.Style = EFontStyles.EStyleBold;
						FontStyle textMetadata3 = fontStyle;
						textContent.AddMetadata(textMetadata3);
					}
				}
			}
			textContent.Sort();
			return textContent;
		}

		private void ProcessCache(List<IAnnotation> itemCache, HashSet<long> cps, HashSet<long> paragraphs, List<Range> tokenRanges, List<IAnnotation> aligns, List<IAnnotation> bolds, List<IAnnotation> fonts)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			foreach (IAnnotation item in itemCache)
			{
				Range range = item.Range;
				cps.Add(((Range)(ref range)).Start);
				Range range2 = item.Range;
				cps.Add(((Range)(ref range2)).End);
				switch (item.Name)
				{
				case "paragraph":
				{
					Range range3 = item.Range;
					paragraphs.Add(((Range)(ref range3)).Start);
					break;
				}
				case "token":
					tokenRanges.Add(item.Range);
					break;
				case "align":
					aligns.Add(item);
					break;
				case "bold":
					bolds.Add(item);
					break;
				case "font":
					fonts.Add(item);
					break;
				}
			}
			itemCache.Clear();
		}

		private string RetrieveTitleChars(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			ITextualField val = (ITextualField)((IFieldTuple)record)[bodyFieldPos];
			if (((IAnnotatableField)val).AnnotationStore.HasAnnotations("style"))
			{
				IAnnotationStoreReader val2 = ((IAnnotatableField)val).AnnotationStore.OpenReader();
				try
				{
					List<string> list = new List<string>();
					bool flag = false;
					long num = 0L;
					foreach (IAnnotation item in val2.Query((Func<IAnnotation, bool>)StyleAndEmbeddedPredicate, (SortOrder)0, true))
					{
						if (string.Equals(item.Name, "embedded"))
						{
							Range range = item.Range;
							if (((Range)(ref range)).Start == num)
							{
								flag = true;
							}
							break;
						}
						Range range2 = item.Range;
						if (((Range)(ref range2)).Start != num)
						{
							if (list.Count > 0)
							{
								return list.First();
							}
							Range range3 = item.Range;
							num = ((Range)(ref range3)).Start;
						}
						Range range4 = item.Range;
						long start = ((Range)(ref range4)).Start;
						Range range5 = item.Range;
						string text = ((IAnnotatableField)val).Read(start, ((Range)(ref range5)).End).Trim();
						if (!string.IsNullOrEmpty(text))
						{
							list.Add(text);
						}
					}
					if (!flag && list.Count > 0)
					{
						return list.First();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			return null;
		}

		private static bool StyleAndEmbeddedPredicate(IAnnotation annotation)
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			if (!annotation.Name.Equals("embedded", StringComparison.InvariantCultureIgnoreCase))
			{
				if (annotation.Name.Equals("style", StringComparison.InvariantCultureIgnoreCase))
				{
					Range range = annotation.Range;
					if (((Range)(ref range)).Length > 0 && !string.IsNullOrEmpty(((IAnnotationAttributes)annotation).GetAttribute("type")))
					{
						return ((IAnnotationAttributes)annotation).GetAttribute("type").Equals("title", StringComparison.InvariantCultureIgnoreCase);
					}
				}
				return false;
			}
			return true;
		}

		private void ProcessRecordMetaData(IRecord record, FormatType formatType)
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Expected O, but got Unknown
			CultureInfo language = GetLanguage(record);
			try
			{
				TextContent header = GetHeader(record);
				if (header == null)
				{
					return;
				}
				string text = RetrieveTitleChars(record);
				if (string.IsNullOrEmpty(text))
				{
					text = TitleExtractor.Classify(header, language.LCID, formatType, null);
				}
				if (!string.IsNullOrEmpty(text))
				{
					IUpdateableStringField val = (IUpdateableStringField)FieldImplRegistry.Singleton.StandardImplementation((ITypeDescriptor)(object)BuiltInTypes.StringType).CreateField();
					val.StringValue = text;
					propertyBucketHolder.AddImmutableField(titleProperty, (IField)(object)val, (ITypeDescriptor)(object)BuiltInTypes.StringType);
				}
				Guid value = ((IGuidField)((IFieldTuple)record)[tenantIdFieldPos]).GuidValue.Value;
				if (aliasLookupService != null)
				{
					TextContent textContent = new TextContent();
					textContent.AddText(header.GetText());
					foreach (TextMetadata item in header.GetMetadataArray(EMetadataType.ELine))
					{
						textContent.AddMetadata(new MetaLine(item.Offset, item.Length));
					}
					AddWords(textContent, "en");
					textContent.Sort();
					string text2 = AuthorClassifier.Classify(value, aliasLookupService, textContent, language.LCID, formatType, null);
					if (!string.IsNullOrEmpty(text2))
					{
						string[] array = text2.Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
						IUpdateableListField<string> val2 = (IUpdateableListField<string>)(object)FieldImplRegistry.Singleton.StandardImplementation((ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType)).CreateField();
						string[] array2 = array;
						foreach (string text3 in array2)
						{
							val2.Add(text3);
						}
						propertyBucketHolder.AddField(authorProperty, (IField)(object)val2, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType));
					}
				}
				else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(6673357u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, logPrefix + " " + ComponentName + " : Couldn't extract author because failed to initialize the name extractor from ALS.");
				}
			}
			catch (ThreadAbortException ex)
			{
				ULS.SendTraceTag(6673358u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, string.Format(CultureInfo.InvariantCulture, "{0} {1} : A timeout occurred in the MetadataExtractor operator while processing document '{2}'. {3}", logPrefix, ComponentName, GetDocumentId(record), ex.StackTrace));
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(6673359u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "{0} {1} : An unexpected error occurred in the MetadataExtractor operator while processing document '{2}'. The record will continue to be processed downflow. {3} {4}", logPrefix, ComponentName, GetDocumentId(record), ex3.Message, ex3.StackTrace));
			}
		}
	}

	private readonly IAliasLookupService aliasLookupService;

	internal MetadataExtractorEvaluator(IAliasLookupService aliasLookupService)
	{
		this.aliasLookupService = aliasLookupService;
	}

	protected override IRecordProducer GetProducer(MetadataExtractorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new MetadataExtractorProducer(context, aliasLookupService);
	}
}
