using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.NlpBase.Transformers;
using Microsoft.Ceres.NlpBase.WordBreaker;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class SummarizerEvaluator : QueryPipelineEvaluatorBase<SummarizerOperator>
{
	internal class HitHighlightedValuesComparer : IComparer<KeyValuePair<int, string>>
	{
		private CultureInfo cult;

		public HitHighlightedValuesComparer(CultureInfo cult)
		{
			this.cult = cult;
		}

		public int Compare(KeyValuePair<int, string> v1, KeyValuePair<int, string> v2)
		{
			if (v1.Key < v2.Key)
			{
				return 1;
			}
			if (v1.Key > v2.Key)
			{
				return -1;
			}
			return string.Compare(v1.Value, v2.Value, cult, CompareOptions.IgnoreCase);
		}
	}

	internal sealed class SummarizerProducer : QueryPipelineProducerBase<SummarizerOperator>
	{
		private const string HIT_HIGHLIGHTED_SUMMARY_COLUMN_NAME = "HitHighlightedSummary";

		private const string HIT_HIGHLIGHTED_PROPERTIES_COLUMN_NAME = "HitHighlightedProperties";

		private const string DOCUMENT_SUMMARY_SIZE_COLUMN_NAME = "DocumentSummarySize";

		private const string DOCUMENT_SUMMARY_COLUMN_NAME = "DocumentSummary";

		private const string TITLE_COLUMN_NAME = "Title";

		private const string PATH_COLUMN_NAME = "Path";

		private const string SECTION_NAMES_COLUMN_NAME = "SectionNames";

		private const string SECTION_INDEXES_COLUMN_NAME = "SectionIndexes";

		private const int INVALID_COLUMN = -1;

		private const int DEFAULT_DECOMPRESSED_SIZE = 4096;

		private const string MULTI_VALUE_PROPERTY_SEPARATOR = ";";

		private const string MULTI_VALUE_PROPERTY_SEPARATOR_INSUMMARY = " ;";

		private const int maxNumberOfMultiValueProperties = 100;

		private static readonly char[] MARKER_C0_BEGIN = new char[4] { '<', 'c', '0', '>' };

		private static readonly char[] MARKER_C0_CLOSE = new char[5] { '<', '/', 'c', '0', '>' };

		private static readonly char[] MARKER_T0 = new char[5] { '<', 't', '0', '/', '>' };

		private static readonly char[] XML_AND = new char[5] { '&', 'a', 'm', 'p', ';' };

		private static readonly char[] XML_GT = new char[4] { '&', 'g', 't', ';' };

		private static readonly char[] XML_QUOT = new char[6] { '&', 'q', 'u', 'o', 't', ';' };

		private static readonly char[] XML_APOS = new char[6] { '&', 'a', 'p', 'o', 's', ';' };

		private static string REPLACE = "'";

		private static string REVERSEREPLACE = "\\\\";

		private static Regex REGEXREPLACE = new Regex(REPLACE, RegexOptions.Compiled);

		private static Regex REGEXNOTREPLACE = new Regex(REVERSEREPLACE, RegexOptions.Compiled);

		private int searchApplicationIdInputFieldPosition;

		private int partitionIdFieldPosition;

		private int mergeWithDefaultPartitionFieldPosition;

		private int languageFieldPosition;

		private int summaryLengthFieldPosition;

		private int maxSnippetLengthFieldPosition;

		private int desiredSnippetLengthFieldPosition;

		private int propertiesToBeHitHighlightedFieldPosition;

		private int propertyBagFieldPosition;

		private int resultTableCollectionFieldPosition;

		private int _CorrelationIdFieldNr;

		private int _ParentCorrelationIdFieldNr;

		private int enableOrderingHitHighlightedPropertyFieldPosition;

		private int hitHighlightedMultivaluePropertyLimitFieldPosition;

		private int cultureFieldPosition;

		private readonly WordBreakerContext WordbreakerContext;

		private readonly HashSet<string> PropertiesNotToHitHighlight;

		private TransformingSeekableTextReader normalizer;

		private Func<SummarizerHelper> summarizeHelperCreator;

		internal SummarizerProducer(IQueryPipelineService service, IEvaluationContext context, Func<SummarizerHelper> summarizeHelperCreator)
			: base(service)
		{
			WordbreakerContext = WordBreakerService.Instance.CreateWordBreakerContext(context);
			PropertiesNotToHitHighlight = new HashSet<string>(new string[4] { "HitHighlightedSummary", "HitHighlightedProperties", "DocumentSummarySize", "DocumentSummary" }, StringComparer.OrdinalIgnoreCase);
			this.summarizeHelperCreator = summarizeHelperCreator;
		}

		internal SummarizerProducer(IQueryPipelineService service, IEvaluationContext context)
			: base(service)
		{
			WordbreakerContext = WordBreakerService.Instance.CreateWordBreakerContext(context);
			PropertiesNotToHitHighlight = new HashSet<string>(new string[4] { "HitHighlightedSummary", "HitHighlightedProperties", "DocumentSummarySize", "DocumentSummary" }, StringComparer.OrdinalIgnoreCase);
			summarizeHelperCreator = SummarizerHelperCreatorSSA;
		}

		protected override void Initialize(TransformationHandler handler)
		{
			IRecordTypeDescriptor recordType = ((RecordProducerBase<SummarizerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType;
			searchApplicationIdInputFieldPosition = recordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.SearchApplicationIdFieldName);
			partitionIdFieldPosition = recordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.PartitionIdFieldName);
			mergeWithDefaultPartitionFieldPosition = recordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.MergeWithDefaultPartitionFieldName);
			languageFieldPosition = recordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.LanguageFieldName);
			summaryLengthFieldPosition = recordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.SummaryLengthFieldName);
			maxSnippetLengthFieldPosition = recordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.MaxSnippetLengthFieldName);
			desiredSnippetLengthFieldPosition = recordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.DesiredSnippetLengthFieldName);
			propertiesToBeHitHighlightedFieldPosition = recordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.PropertiesToBeHitHighlightedFieldName);
			propertyBagFieldPosition = recordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.PropertyBagFieldName);
			resultTableCollectionFieldPosition = recordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.ResultTableCollectionFieldName);
			ref TransformingSeekableTextReader reference = ref normalizer;
			SeekableTextReader obj = TransformerFactory.ChainNormalizingReaders(SeekableTextReader.Null, (ITransformer[])(object)new ITransformer[2]
			{
				TransformerFactory.Instance.Get((Transformation)3),
				TransformerFactory.Instance.Get((Transformation)5)
			});
			reference = (TransformingSeekableTextReader)(object)((obj is TransformingSeekableTextReader) ? obj : null);
			_CorrelationIdFieldNr = recordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.CorrelationIdFieldName);
			_ParentCorrelationIdFieldNr = recordType.Position("ParentCorrelationId");
			enableOrderingHitHighlightedPropertyFieldPosition = recordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.EnableOrderingHitHighlightedPropertyFieldName);
			hitHighlightedMultivaluePropertyLimitFieldPosition = recordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.HitHighlightedMultivaluePropertyLimitFieldName);
			cultureFieldPosition = ((RecordProducerBase<SummarizerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.CultureFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Expected O, but got Unknown
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Expected O, but got Unknown
			ResultTable val = null;
			try
			{
				base.SearchServiceApplicationId = SummarizerProducer.ReadNullable<Guid, IGuidField>(record, searchApplicationIdInputFieldPosition) ?? Guid.Empty;
				val = GetRelevantResults(Read<ResultTableCollection, IResultTableCollectionField>(record, resultTableCollectionFieldPosition));
				if (val != null)
				{
					Guid? partitionId = SummarizerProducer.ReadNullable<Guid, IGuidField>(record, partitionIdFieldPosition);
					bool? mergeWithDefaultPartition = SummarizerProducer.ReadNullable<bool, IBooleanField>(record, mergeWithDefaultPartitionFieldPosition);
					string language = SummarizerProducer.Read<string, IStringField>(record, languageFieldPosition);
					int summaryLength = SummarizerProducer.ReadNullable<int, IInt32Field>(record, summaryLengthFieldPosition) ?? 180;
					int maxSnippetLength = ComputeMaxSnippetLength(summaryLength);
					int desiredSnippetLength = ComputeDesiredSnippetLength(summaryLength);
					IList<string> propertiesToBeHitHighlighted = SummarizerProducer.Read<IList<string>, IListField<string>>(record, propertiesToBeHitHighlightedFieldPosition);
					IField obj = ((IFieldTuple)record)[propertyBagFieldPosition];
					IBucketField propertyBag = (IBucketField)(object)((obj is IBucketField) ? obj : null);
					Guid? guid = SummarizerProducer.ReadNullable<Guid, IGuidField>(record, _CorrelationIdFieldNr);
					Guid? guid2 = SummarizerProducer.ReadNullable<Guid, IGuidField>(record, _ParentCorrelationIdFieldNr);
					bool enableOrderingHitHighlightedProperty = SummarizerProducer.ReadNullable<bool, IBooleanField>(record, enableOrderingHitHighlightedPropertyFieldPosition) ?? false;
					int hitHighlightedMultivaluePropertyLimit = SummarizerProducer.ReadNullable<int, IInt32Field>(record, hitHighlightedMultivaluePropertyLimitFieldPosition) ?? (-1);
					IStringField val2 = (IStringField)((IFieldTuple)record)[cultureFieldPosition];
					QueryExecutionContext queryExecutionContext = base.QueryPipelineService.GetQueryExecutionContext(guid2 ?? guid ?? Guid.Empty);
					if (queryExecutionContext == null)
					{
						ULS.SendTraceTag(2142784u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "SummarizerEvaluator: Cannot retrieve query execution context for CorrelationId={0}.", new object[1] { guid2 });
						((TransformationBasedProducer<SummarizerOperator>)this).SetNextRecord();
						return;
					}
					Version version = new Version(QueryPipelineProducerBase<SummarizerOperator>.GetPropertyValue(null, queryExecutionContext.Configuration.QueryProperties, "PropertiesContractVersion", QueryPipelineConstants.PropertiesContractVersionDefault.ToString()));
					bool o14Mode = SPSearchUtility.IsVersionO14(version) || SPSearchUtility.IsVersionO14point5(version);
					TreeNode val3 = queryExecutionContext.OriginalQueryTree;
					bool queryTermAvailable = true;
					HashSet<string> stopwords = new HashSet<string>();
					if (val3 == null)
					{
						queryTermAvailable = false;
						val3 = (TreeNode)new TokenNode("*");
						propertiesToBeHitHighlighted = new List<string>();
					}
					else
					{
						NormalizeTree(val3);
						stopwords = ReadStopwords(queryExecutionContext.OriginalTextualQuery);
						if (queryExecutionContext.OriginalTextualQuery != null)
						{
							string text = ((object)queryExecutionContext.OriginalTextualQuery).ToString();
							queryTermAvailable = !string.IsNullOrEmpty(text) && !text.Equals("*");
						}
						QueryConfiguration configuration = queryExecutionContext.Configuration;
						if (configuration.HitHighlightedProperties != null)
						{
							propertiesToBeHitHighlighted = configuration.HitHighlightedProperties;
						}
					}
					ProcessCore(partitionId, mergeWithDefaultPartition, language, summaryLength, maxSnippetLength, desiredSnippetLength, propertiesToBeHitHighlighted, enableOrderingHitHighlightedProperty, hitHighlightedMultivaluePropertyLimit, (string)((IField)val2).Value, propertyBag, val3, stopwords, val, o14Mode, queryTermAvailable);
					RemoveFirstSectionNameWhenSameAsTitle(val);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2200153u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Unable to process summaries and/or hit-highlight properties.");
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2200154u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Exception while trying to process summaries and/or hit-highlight properties. " + Logs.ExceptionInfo(ex));
				}
			}
			if (val != null)
			{
				DataColumnCollection columns = val.Table.Columns;
				if (columns.Contains("DocumentSummary"))
				{
					val.RemoveColumn("DocumentSummary");
				}
				if (columns.Contains("DocumentSummarySize"))
				{
					val.RemoveColumn("DocumentSummarySize");
				}
			}
			((TransformationBasedProducer<SummarizerOperator>)this).SetNextRecord();
		}

		private void RemoveFirstSectionNameWhenSameAsTitle(ResultTable relevantResults)
		{
			if (relevantResults == null)
			{
				return;
			}
			DataColumnCollection columns = relevantResults.Table.Columns;
			if (!columns.Contains("Title") || !columns.Contains("SectionNames") || !columns.Contains("SectionIndexes"))
			{
				return;
			}
			DataRowCollection resultRows = relevantResults.ResultRows;
			for (int i = 0; i < resultRows.Count; i++)
			{
				object obj = resultRows[i]["Title"];
				object obj2 = resultRows[i]["SectionNames"];
				if (obj2 == null || obj == null)
				{
					continue;
				}
				string text = obj2.ToString();
				string text2 = text;
				string value = text;
				int num = text.IndexOf(";", StringComparison.Ordinal);
				if (num >= 0)
				{
					text2 = text.Substring(0, num);
					value = text.Substring(num + 1);
				}
				if (text2.IndexOf(obj.ToString().Trim(), StringComparison.InvariantCultureIgnoreCase) < 0)
				{
					continue;
				}
				object obj3 = resultRows[i]["SectionIndexes"];
				if (obj3 == null)
				{
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(5022924u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " :  Failed to remove the first SectionName as the sectionIndexes was NULL");
					}
					continue;
				}
				string text3 = obj3.ToString();
				string value2 = text3;
				num = text3.IndexOf(";", StringComparison.Ordinal);
				if (num >= 0)
				{
					value2 = text3.Substring(num + 1);
				}
				resultRows[i]["SectionNames"] = value;
				resultRows[i]["SectionIndexes"] = value2;
			}
		}

		private SummarizerHelper SummarizerHelperCreatorSSA()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			return new SummarizerHelper(base.SearchServiceApplication);
		}

		private void NormalizeTree(TreeNode root)
		{
			if (root == null)
			{
				return;
			}
			WildcardNode val = (WildcardNode)(object)((root is WildcardNode) ? root : null);
			if (val != null)
			{
				string token = val.Token;
				string token2 = Regex.Replace(token, "\\*", string.Empty);
				val.Token = token2;
			}
			TokenNode val2 = (TokenNode)(object)((root is TokenNode) ? root : null);
			if (val2 != null)
			{
				NormalizeTokenNode(val2);
				return;
			}
			for (TreeNode val3 = root.FirstChild; val3 != null; val3 = val3.NextSibling)
			{
				NormalizeTree(val3);
			}
		}

		private void NormalizeTokenNode(TokenNode token)
		{
			token.Token = normalizer.Normalize(token.Token);
		}

		private void ProcessCore(Guid? partitionId, bool? mergeWithDefaultPartition, string language, int summaryLength, int maxSnippetLength, int desiredSnippetLength, IList<string> propertiesToBeHitHighlighted, bool enableOrderingHitHighlightedProperty, int hitHighlightedMultivaluePropertyLimit, string culture, IBucketField propertyBag, TreeNode queryTree, HashSet<string> stopwords, ResultTable relevantResults, bool O14Mode, bool queryTermAvailable)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2200156u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + new StringBuilder("Trying to process summaries using: ").AppendLine().AppendLine("\tpartitionId = " + partitionId).AppendLine("\tmergeWithDefaultPartition = " + mergeWithDefaultPartition)
					.AppendLine("\tlanguage = " + language)
					.AppendLine("\tculture = " + culture)
					.AppendLine("\tsummaryLength = " + summaryLength)
					.AppendLine("\tmaxSnippetLength = " + maxSnippetLength)
					.AppendLine("\tdesiredSnippetLength = " + desiredSnippetLength)
					.AppendLine("\tpropertiesToBeHitHighlighted = " + ((propertiesToBeHitHighlighted != null) ? ToStringUtils.ConcatenateToString<string>((IEnumerable<string>)propertiesToBeHitHighlighted) : string.Empty))
					.AppendLine("\tqueryTermAvailable = " + queryTermAvailable)
					.AppendLine("\tstopwords = " + ((stopwords != null) ? ToStringUtils.ConcatenateToString<string>((IEnumerable<string>)stopwords) : string.Empty).ToString()));
			}
			ValidateInputParameters(partitionId, mergeWithDefaultPartition, queryTree);
			int columnOrdinal = GetColumnOrdinal(relevantResults, "HitHighlightedSummary");
			int columnOrdinal2 = GetColumnOrdinal(relevantResults, "HitHighlightedProperties");
			int columnOrdinal3 = GetColumnOrdinal(relevantResults, "DocumentSummary");
			Dictionary<string, int> columnOrdinals = GetColumnOrdinals(relevantResults, propertiesToBeHitHighlighted);
			ValidateColumns(columnOrdinal, columnOrdinal2, columnOrdinal3, columnOrdinals, out var mustHighlightSummary, out var mustHighlightProperties);
			if (O14Mode && columnOrdinal2 != -1)
			{
				mustHighlightProperties = true;
			}
			if (!mustHighlightSummary && !mustHighlightProperties)
			{
				return;
			}
			int documentSummarySizeColumn = -1;
			if (mustHighlightSummary)
			{
				documentSummarySizeColumn = GetColumnOrdinal(relevantResults, "DocumentSummarySize");
				if (FixSnippetLengths(summaryLength, ref maxSnippetLength, ref desiredSnippetLength) && ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2200157u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Fixed snippet lengths. Final values: [summaryLength={0}], [maxSnippetLength={1}], [desiredSnippetLength={2}]", new object[3] { summaryLength, maxSnippetLength, desiredSnippetLength });
				}
			}
			int columnOrdinal4 = GetColumnOrdinal(relevantResults, "Title");
			int columnOrdinal5 = GetColumnOrdinal(relevantResults, "Path");
			if (mustHighlightSummary)
			{
				columnOrdinals.Remove("Title");
				columnOrdinals.Remove("Path");
			}
			int num = 50;
			int num2 = 60;
			if (mustHighlightSummary && columnOrdinal4 != -1)
			{
				num = ReadNullable<int>(propertyBag, "HHTitle_WB_Marker1") ?? num;
				num2 = ReadNullable<int>(propertyBag, "HHTitle_WB_Marker2") ?? num2;
			}
			SummarizerHelper val = summarizeHelperCreator();
			DataRowCollection resultRows = relevantResults.ResultRows;
			bool flag = false;
			if (propertyBag != null)
			{
				int num3 = propertyBag.Position("TitleBasedSummaries");
				if (num3 != -1)
				{
					try
					{
						object value = propertyBag[num3].Value;
						if (value != null)
						{
							flag = bool.Parse(value.ToString());
						}
						else
						{
							ULS.SendTraceTag(5014548u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : TitleBasedSummaries property value is NULL");
						}
					}
					catch (ThreadAbortException)
					{
						throw;
					}
					catch (OutOfMemoryException)
					{
						throw;
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(5014549u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Unable to convert the value of TitleBasedSummaries to bool. Exception {0} ", new object[1] { Logs.ExceptionInfo(ex3) });
					}
				}
			}
			if (!queryTermAvailable && flag)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(5014550u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Generating Summaries based on Titles");
				}
				for (int i = 0; i < resultRows.Count; i++)
				{
					SummarizerResult item = ConvertToSummarizerResult(resultRows[i], mustHighlightSummary, mustHighlightProperties, language, columnOrdinal3, documentSummarySizeColumn, columnOrdinals, columnOrdinal4, columnOrdinal5, columnOrdinal, columnOrdinal2, num, num2);
					string title = resultRows[i][columnOrdinal4].ToString();
					TreeNode val2 = CreateMockedQueryTreeFromTitleTokens(title);
					List<SummarizerResult> list = new List<SummarizerResult>(1);
					list.Add(item);
					List<SummarizerResult> list2 = list;
					if (!val.ProcessResults(list2, mustHighlightSummary, mustHighlightProperties, partitionId.Value, mergeWithDefaultPartition.Value, val2, stopwords, (uint)summaryLength, (uint)maxSnippetLength, (uint)desiredSnippetLength))
					{
						throw new Exception("SummarizerHelper was unable to process results.");
					}
					SummarizerResult val3 = list2.First();
					if (mustHighlightSummary)
					{
						string summary = val3.Summary;
						summary = summary.Replace("<c0>", string.Empty).Replace("</c0>", string.Empty);
						resultRows[i][columnOrdinal] = summary;
					}
				}
				return;
			}
			List<SummarizerResult> list3 = new List<SummarizerResult>(resultRows.Count);
			Dictionary<int, Dictionary<string, int>> dictionary = new Dictionary<int, Dictionary<string, int>>();
			Dictionary<string, int> dictionary2 = null;
			for (int j = 0; j < resultRows.Count; j++)
			{
				dictionary2 = new Dictionary<string, int>();
				foreach (KeyValuePair<string, int> item2 in columnOrdinals)
				{
					if (resultRows[j][item2.Value] == null || !(resultRows[j][item2.Value] is string input))
					{
						continue;
					}
					MatchCollection matchCollection = REGEXREPLACE.Matches(input);
					MatchCollection matchCollection2 = REGEXNOTREPLACE.Matches(input);
					if (matchCollection.Count > 0 && matchCollection2.Count == 0)
					{
						resultRows[j][item2.Value] = REGEXREPLACE.Replace(input, "\\");
						dictionary2.Add(item2.Key, item2.Value);
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
						{
							ULS.SendTraceTag(20472081u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Convert to \\ DataRow: [{0}], Field: [{1}]", new object[2] { j, item2.Value });
						}
					}
				}
				if (dictionary2.Count > 0)
				{
					dictionary.Add(j, dictionary2);
				}
				list3.Add(ConvertToSummarizerResult(resultRows[j], mustHighlightSummary, mustHighlightProperties, language, columnOrdinal3, documentSummarySizeColumn, columnOrdinals, columnOrdinal4, columnOrdinal5, columnOrdinal, columnOrdinal2, num, num2));
				foreach (KeyValuePair<int, Dictionary<string, int>> item3 in dictionary)
				{
					foreach (KeyValuePair<string, int> item4 in item3.Value)
					{
						if (resultRows[item3.Key][item4.Value] is string input2)
						{
							resultRows[item3.Key][item4.Value] = REGEXNOTREPLACE.Replace(input2, "'");
							if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
							{
								ULS.SendTraceTag(20472082u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Convert to ' DataRow: [{0}], Field: [{1}]:", new object[2] { item3.Key, item4.Value });
							}
						}
					}
				}
			}
			if (!val.ProcessResults(list3, mustHighlightSummary, mustHighlightProperties, partitionId.Value, mergeWithDefaultPartition.Value, queryTree, stopwords, (uint)summaryLength, (uint)maxSnippetLength, (uint)desiredSnippetLength))
			{
				throw new Exception("SummarizerHelper was unable to process results.");
			}
			for (int k = 0; k < resultRows.Count; k++)
			{
				if (mustHighlightSummary)
				{
					resultRows[k][columnOrdinal] = list3[k].Summary;
				}
				if (mustHighlightProperties)
				{
					resultRows[k][columnOrdinal2] = TranslatePropertiesToXml(list3[k], enableOrderingHitHighlightedProperty, hitHighlightedMultivaluePropertyLimit, culture);
				}
				if (dictionary.ContainsKey(k))
				{
					if (resultRows[k][columnOrdinal2] != null && resultRows[k][columnOrdinal2] is string input3)
					{
						resultRows[k][columnOrdinal2] = REGEXNOTREPLACE.Replace(input3, "'");
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
						{
							ULS.SendTraceTag(20472083u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : hitHighlightedPropertiesColumn Convert to \\ DataRow: [{0}], Field: [{1}]", new object[2] { k, columnOrdinal2 });
						}
					}
				}
				else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(20472084u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : hitHighlightedPropertiesColumn row not converted, DataRow: [{0}], Field: [{1}]", new object[2] { k, columnOrdinal2 });
				}
			}
		}

		private SummarizerResult ConvertToSummarizerResult(DataRow row, bool mustHighlightSummary, bool mustHighlightProperties, string language, int documentSummaryColumn, int documentSummarySizeColumn, Dictionary<string, int> propertyNameOrdinalDictionary, int titleColumn, int pathColumn, int hitHighlightedSummaryColumn, int hitHighlightedPropertiesColumn, int hhTitleWbMarker1, int hhTitleWbMarker2)
		{
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Expected O, but got Unknown
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Expected O, but got Unknown
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Expected O, but got Unknown
			string column = GetColumn<string>(row, titleColumn, "Title");
			string column2 = GetColumn<string>(row, pathColumn, "Path");
			byte[] array = null;
			int titleWbMarker = -1;
			int titleWbMarker2 = -1;
			if (column != null)
			{
				if (hhTitleWbMarker1 <= hhTitleWbMarker2 || hhTitleWbMarker2 < 0)
				{
					titleWbMarker = hhTitleWbMarker1;
					titleWbMarker2 = hhTitleWbMarker2;
				}
				else
				{
					titleWbMarker = hhTitleWbMarker2;
					titleWbMarker2 = hhTitleWbMarker1;
				}
			}
			if (mustHighlightSummary)
			{
				if (!GetColumn<byte[]>(row, documentSummaryColumn, out var value) || value.Length < 1)
				{
					ULS.SendTraceTag(2200158u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Will not compute hit-highlight summary for this result due to null or empty document summary blob: [row={0}], [path=<name>{1}</name>]", new object[2] { row, column2 });
				}
				else
				{
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
					{
						ULS.SendTraceTag(2200159u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Input compressed document summary blob (key={0}): [length={1}]", new object[2] { "DocumentSummary", value.Length });
					}
					int expectedDecompressedBlobLength = GetExpectedDecompressedBlobLength(row, documentSummarySizeColumn);
					DocumentSummaryUtility val = new DocumentSummaryUtility(value, column, column2, true, expectedDecompressedBlobLength);
					if (val.DecompressedBlob != null)
					{
						array = val.DecompressedBlob.ToArray();
					}
					if (array == null || array.Length <= 0)
					{
						ULS.SendTraceTag(2200160u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Shall not compute hit-highlight summary for this result since decompressedBlobArray.Length <= 0: [row={0}], [path=<name>{1}</name>]", new object[2] { row, column2 });
					}
					else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
					{
						DumpBlob(val);
					}
					else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
					{
						ULS.SendTraceTag(2200161u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Decompressed document summary blob: [length={0}], [contentsLength={1}]", new object[2]
						{
							array.Length,
							(val.ContentsLength != 0) ? val.ContentsLength.ToString() : "UNABLE_TO_READ"
						});
					}
					if (column != null && titleWbMarker > -1)
					{
						FixTitleWbMakers(val.TitleWordBreaks, ref titleWbMarker, ref titleWbMarker2);
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
						{
							ULS.SendTraceTag(2200162u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Fixed values for TitleWbMakers: [titleWbMarker1={0}], [titleWbMarker2={1}]", new object[2] { titleWbMarker, titleWbMarker2 });
						}
					}
				}
			}
			SummarizerResultProperty[] array2 = null;
			if (mustHighlightProperties)
			{
				List<SummarizerResultProperty> list = new List<SummarizerResultProperty>(propertyNameOrdinalDictionary.Count);
				foreach (KeyValuePair<string, int> item in propertyNameOrdinalDictionary)
				{
					string column3 = GetColumn<string>(row, item.Value, item.Key);
					if (!string.IsNullOrWhiteSpace(column3))
					{
						column3 = column3.Replace(";", " ;");
						list.Add(new SummarizerResultProperty(item.Key, column3, ConvertToTokens(column3, WordbreakerContext, language)));
					}
				}
				array2 = list.ToArray();
			}
			return new SummarizerResult(array, column, column2, array2, titleWbMarker, titleWbMarker2);
		}

		private static TreeNode CreateMockedQueryTreeFromTitleTokens(string title)
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Expected O, but got Unknown
			string[] array = title.Replace(",", " ").Replace(":", " ").Split(' ');
			OrNode val = new OrNode();
			string[] array2 = array;
			foreach (string text in array2)
			{
				((GroupNode)val).AddNode((TreeNode)new TokenNode(text.ToLower()));
			}
			return (TreeNode)(object)val;
		}

		private static void FixTitleWbMakers(List<ushort> wordBreaksList, ref int titleWbMarker1, ref int titleWbMarker2)
		{
			if (titleWbMarker1 <= -1)
			{
				return;
			}
			if (wordBreaksList != null && wordBreaksList.Count >= 2 && wordBreaksList.Count % 2 == 0)
			{
				bool flag = true;
				int num = 0;
				for (int i = 1; i < wordBreaksList.Count; i += 2)
				{
					ushort num2 = wordBreaksList[i - 1];
					ushort num3 = wordBreaksList[i];
					if ((num2 & 0x8000) != 0 && (num3 & 0x8000) != 0)
					{
						i += 2;
					}
					int num4 = (num3 & 0x7FFF) + (num2 & 0x7FFF);
					if (flag && num4 > titleWbMarker1)
					{
						titleWbMarker1 = num;
						flag = false;
						if (titleWbMarker2 < 0)
						{
							break;
						}
					}
					if (titleWbMarker2 > -1 && num4 > titleWbMarker2)
					{
						titleWbMarker2 = num;
						break;
					}
					num = num4;
				}
			}
			else
			{
				titleWbMarker1 = -1;
				titleWbMarker2 = -1;
			}
		}

		internal static string TranslatePropertiesToXml(SummarizerResult result, bool enableOrderingHitHighlightedProperty, int hitHighlightedMultivaluePropertyLimit, string culture)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(8950664u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " :  Summarizer result Title: enableOrderingHitHighlightedProperty: {0}, hitHighlightedMultivaluePropertyLimit: {1} cultureenable: {2}", new object[3] { enableOrderingHitHighlightedProperty, hitHighlightedMultivaluePropertyLimit, culture });
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(result.Title) && result.Title.Length > 19)
			{
				stringBuilder.AppendFormat("<HHTitle>{0}</HHTitle>", UpdateTitleWithWbMarkers(result.Title.Substring(9, result.Title.Length - 19), result.HHTitleWbMarker1, result.HHTitleWbMarker2));
			}
			if (!string.IsNullOrEmpty(result.Path))
			{
				stringBuilder.Append(result.Path);
			}
			SummarizerResultProperty[] properties = result.GetProperties();
			if (properties != null)
			{
				SummarizerResultProperty[] array = properties;
				foreach (SummarizerResultProperty val in array)
				{
					if (val.Value == null)
					{
						continue;
					}
					int hashh = 0;
					if (val.Value.Contains(" ;"))
					{
						string[] array2 = val.Value.Trim().Split(new string[1] { " ;" }, StringSplitOptions.RemoveEmptyEntries);
						int num = 0;
						List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
						string[] array3 = array2;
						foreach (string value in array3)
						{
							if (num >= 100 || (!enableOrderingHitHighlightedProperty && hitHighlightedMultivaluePropertyLimit >= 0 && num >= hitHighlightedMultivaluePropertyLimit))
							{
								break;
							}
							if (enableOrderingHitHighlightedProperty)
							{
								string value2 = TranslateToXml(val.Name, value, out hashh);
								list.Add(new KeyValuePair<int, string>(hashh, value2));
							}
							else
							{
								stringBuilder.Append(TranslateToXml(val.Name, value, out hashh));
							}
							num++;
						}
						if (!enableOrderingHitHighlightedProperty)
						{
							continue;
						}
						num = 0;
						CultureInfo cult = new CultureInfo(culture);
						foreach (KeyValuePair<int, string> item in list.OrderBy((KeyValuePair<int, string> v) => v, new HitHighlightedValuesComparer(cult)))
						{
							if (hitHighlightedMultivaluePropertyLimit < 0 || num < hitHighlightedMultivaluePropertyLimit)
							{
								stringBuilder.Append(item.Value);
								num++;
								continue;
							}
							break;
						}
					}
					else
					{
						stringBuilder.Append(TranslateToXml(val.Name, val.Value, out hashh));
					}
				}
			}
			return stringBuilder.ToString();
		}

		internal static string UpdateTitleWithWbMarkers(string title, int titleWbMarker1, int titleWbMarker2)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(8950665u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " :  SummarizerEvaluator:UpdateTitleWithWbMarkers");
			}
			if (titleWbMarker1 > -1 && !string.IsNullOrEmpty(title))
			{
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					char[] array = title.ToCharArray();
					int num = 0;
					int num2 = 0;
					while (num2 < array.Length)
					{
						if (MatchesC0Close(array, num2))
						{
							stringBuilder.Append(MARKER_C0_CLOSE);
							num2 += 5;
							continue;
						}
						if (num == titleWbMarker1)
						{
							int num3 = MatchXmlTag(array, array.Length, num2);
							if (num3 > 0)
							{
								while (num3-- > 0)
								{
									stringBuilder.Append(array[num2++]);
									num++;
								}
								stringBuilder.Append(MARKER_T0);
								continue;
							}
							stringBuilder.Append(MARKER_T0);
						}
						if (num == titleWbMarker2)
						{
							int num4 = MatchXmlTag(array, array.Length, num2);
							if (num4 > 0)
							{
								while (num4-- > 0)
								{
									stringBuilder.Append(array[num2++]);
									num++;
								}
								stringBuilder.Append(MARKER_T0);
								continue;
							}
							stringBuilder.Append(MARKER_T0);
						}
						if ((num == titleWbMarker1 && titleWbMarker2 < -1) || num == titleWbMarker2)
						{
							int num5 = array.Length - num2;
							if (num5 > 0)
							{
								stringBuilder.Append(array, num2, num5);
							}
							break;
						}
						if (MatchesC0Begin(array, num2))
						{
							stringBuilder.Append(MARKER_C0_BEGIN);
							num2 += 4;
						}
						else
						{
							stringBuilder.Append(array[num2++]);
							num++;
						}
					}
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
					{
						ULS.SendTraceTag(8950666u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " :  SummarizerEvaluator:UpdateTitleWithWbMarkers modified title.");
					}
					return stringBuilder.ToString();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2233675u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Exception while trying to update wb markers. " + Logs.ExceptionInfo(ex));
				}
			}
			return title;
		}

		private static string TranslateToXml(string name, string value, out int hashh)
		{
			string arg = XmlEscapeExceptC0(value, out hashh);
			if (name == null)
			{
				return string.Empty;
			}
			return string.Format("<{0} hashh=\"{1}\">{2}</{0}>", name.ToLowerInvariant(), hashh, arg);
		}

		private static string XmlEscapeExceptC0(string value, out int c0Count)
		{
			c0Count = 0;
			StringBuilder stringBuilder = new StringBuilder();
			char[] array = value.ToCharArray();
			int num = 0;
			while (num < array.Length)
			{
				if (array[num] == '<')
				{
					if (MatchesC0Close(array, num))
					{
						stringBuilder.Append(MARKER_C0_CLOSE);
						num += 5;
						continue;
					}
					if (MatchesC0Begin(array, num))
					{
						c0Count++;
						stringBuilder.Append(MARKER_C0_BEGIN);
						num += 4;
						continue;
					}
				}
				char c = array[num];
				if (c == '\'')
				{
					stringBuilder.Append("&apos;");
				}
				else
				{
					stringBuilder.Append(array[num]);
				}
				num++;
			}
			return stringBuilder.ToString();
		}

		private static bool MatchesC0Begin(char[] arr, int index)
		{
			if (index + 3 < arr.Length && arr[index] == MARKER_C0_BEGIN[0] && arr[index + 1] == MARKER_C0_BEGIN[1] && arr[index + 2] == MARKER_C0_BEGIN[2])
			{
				return arr[index + 3] == MARKER_C0_BEGIN[3];
			}
			return false;
		}

		private static bool MatchesC0Close(char[] arr, int index)
		{
			if (index + 4 < arr.Length && arr[index] == MARKER_C0_CLOSE[0] && arr[index + 1] == MARKER_C0_CLOSE[1] && arr[index + 2] == MARKER_C0_CLOSE[2] && arr[index + 3] == MARKER_C0_CLOSE[3])
			{
				return arr[index + 4] == MARKER_C0_CLOSE[4];
			}
			return false;
		}

		private static int MatchXmlTag(char[] arr, int arrayLength, int offset)
		{
			if (arr[offset] == XML_AND[0])
			{
				if (offset + 4 > arrayLength)
				{
					return 0;
				}
				if (arr[offset + 2] == XML_GT[2])
				{
					return 4;
				}
				if (offset + 5 > arrayLength)
				{
					return 0;
				}
				if (arr[offset + 2] == XML_AND[2])
				{
					return 5;
				}
				if (offset + 6 > arrayLength)
				{
					return 0;
				}
				if (arr[offset + 2] != XML_QUOT[2] && arr[offset + 2] != XML_APOS[2])
				{
					return 0;
				}
				return 6;
			}
			if (offset - 1 >= 0 && arr[offset - 1] == XML_AND[0])
			{
				if (offset + 3 > arrayLength)
				{
					return 0;
				}
				if (arr[offset + 1] == XML_GT[2])
				{
					return 3;
				}
				if (offset + 4 > arrayLength)
				{
					return 0;
				}
				if (arr[offset + 1] == XML_AND[2])
				{
					return 4;
				}
				if (offset + 5 > arrayLength)
				{
					return 0;
				}
				if (arr[offset + 1] != XML_QUOT[2] && arr[offset + 1] != XML_APOS[2])
				{
					return 0;
				}
				return 5;
			}
			if (offset - 2 >= 0 && arr[offset - 2] == XML_AND[0])
			{
				if (offset + 2 > arrayLength)
				{
					return 0;
				}
				if (arr[offset] == XML_GT[2])
				{
					return 2;
				}
				if (offset + 3 > arrayLength)
				{
					return 0;
				}
				if (arr[offset] == XML_AND[2])
				{
					return 3;
				}
				if (offset + 4 > arrayLength)
				{
					return 0;
				}
				if (arr[offset] != XML_QUOT[2] && arr[offset] != XML_APOS[2])
				{
					return 0;
				}
				return 4;
			}
			if (offset - 3 >= 0 && arr[offset - 3] == XML_AND[0])
			{
				if (offset + 1 > arrayLength)
				{
					return 0;
				}
				if (arr[offset - 1] == XML_GT[2])
				{
					return 1;
				}
				if (offset + 2 > arrayLength)
				{
					return 0;
				}
				if (arr[offset - 1] == XML_AND[2])
				{
					return 2;
				}
				if (offset + 3 > arrayLength)
				{
					return 0;
				}
				if (arr[offset - 1] != XML_QUOT[2] && arr[offset - 1] != XML_APOS[2])
				{
					return 0;
				}
				return 3;
			}
			if (offset - 4 >= 0 && arr[offset - 4] == XML_AND[0])
			{
				if (arr[offset - 2] == XML_GT[2])
				{
					return 0;
				}
				if (offset + 1 > arrayLength)
				{
					return 0;
				}
				if (arr[offset - 2] == XML_AND[2])
				{
					return 1;
				}
				if (offset + 2 > arrayLength)
				{
					return 0;
				}
				if (arr[offset - 2] != XML_QUOT[2] && arr[offset - 2] != XML_APOS[2])
				{
					return 0;
				}
				return 2;
			}
			if (offset - 5 >= 0 && arr[offset - 5] == XML_AND[0])
			{
				if (offset + 1 > arrayLength)
				{
					return 0;
				}
				if (arr[offset - 3] != XML_QUOT[2] && arr[offset - 3] != XML_APOS[2])
				{
					return 0;
				}
				return 1;
			}
			return 0;
		}

		private void ValidateInputParameters(Guid? partitionId, bool? mergeWithDefaultPartition, TreeNode queryTree)
		{
			if (!partitionId.HasValue)
			{
				throw new ArgumentNullException(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.PartitionIdFieldName);
			}
			if (!mergeWithDefaultPartition.HasValue)
			{
				throw new ArgumentNullException(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.MergeWithDefaultPartitionFieldName);
			}
			if (queryTree == null)
			{
				throw new ArgumentNullException("queryTree");
			}
		}

		private void ValidateColumns(int hitHighlightedSummaryColumn, int hitHighlightedPropertiesColumn, int documentSummaryColumn, Dictionary<string, int> propertyNameOrdinalDictionary, out bool mustHighlightSummary, out bool mustHighlightProperties)
		{
			mustHighlightSummary = false;
			mustHighlightProperties = false;
			if (hitHighlightedSummaryColumn == -1 && hitHighlightedPropertiesColumn == -1)
			{
				ULS.SendTraceTag(2200163u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : No hit-highlighting is required since result table does not contain required output columns.");
				return;
			}
			if (documentSummaryColumn == -1)
			{
				ULS.SendTraceTag(2200192u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Unable to compute hit-highlight summary since result table does not contain required input column.");
			}
			else if (hitHighlightedSummaryColumn == -1)
			{
				ULS.SendTraceTag(2200193u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Not computing hit-highlighted summary since result table does not contain required output column.");
			}
			else
			{
				mustHighlightSummary = true;
			}
			if (propertyNameOrdinalDictionary != null && propertyNameOrdinalDictionary.Count > 0)
			{
				if (hitHighlightedPropertiesColumn == -1)
				{
					ULS.SendTraceTag(2200194u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Not computing hit-highlighted properties since result table does not contain required output column.");
					return;
				}
				if (propertyNameOrdinalDictionary.ContainsValue(-1))
				{
					HashSet<string> hashSet = new HashSet<string>();
					foreach (KeyValuePair<string, int> item in propertyNameOrdinalDictionary)
					{
						if (item.Value == -1)
						{
							hashSet.Add(item.Key);
						}
					}
					foreach (string item2 in hashSet)
					{
						propertyNameOrdinalDictionary.Remove(item2);
					}
					ULS.SendTraceTag(2200195u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Unable to hit-highlight some properties since result table does not contain required input columns.");
				}
				if (propertyNameOrdinalDictionary.Count > 0)
				{
					mustHighlightProperties = true;
				}
			}
			else
			{
				ULS.SendTraceTag(2200196u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, componentName + " : Unable to hit-highlight any properties since query property does not contain any column names.");
			}
		}

		private static bool FixSnippetLengths(int summaryLength, ref int maxSnippetLength, ref int desiredSnippetLength)
		{
			bool result = false;
			if (maxSnippetLength > summaryLength)
			{
				maxSnippetLength = ComputeMaxSnippetLength(summaryLength);
				result = true;
			}
			if (desiredSnippetLength > summaryLength)
			{
				desiredSnippetLength = ComputeDesiredSnippetLength(summaryLength);
				result = true;
			}
			if (desiredSnippetLength > maxSnippetLength)
			{
				desiredSnippetLength = ((summaryLength > 200) ? (3 * (maxSnippetLength / 4)) : (maxSnippetLength / 2));
				result = true;
			}
			return result;
		}

		private static int ComputeMaxSnippetLength(int summaryLength)
		{
			return summaryLength;
		}

		private static int ComputeDesiredSnippetLength(int summaryLength)
		{
			return summaryLength / 2;
		}

		private ResultTable GetRelevantResults(ResultTableCollection resultTableCollection)
		{
			if (resultTableCollection == null)
			{
				throw new ArgumentNullException(((RecordProducerBase<SummarizerOperator>)(object)this).Operator.ResultTableCollectionFieldName);
			}
			if (resultTableCollection.Exists(KnownTableTypes.RelevantResults))
			{
				ResultTable val = resultTableCollection.Filter("TableType", KnownTableTypes.RelevantResults).FirstOrDefault();
				if (val != null && val.RowCount > 0)
				{
					return val;
				}
			}
			ULS.SendTraceTag(2200197u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Unable to generate summaries and/or highlight properties since no results were found for '{0}' table.", new object[1] { KnownTableTypes.RelevantResults });
			return null;
		}

		private int GetExpectedDecompressedBlobLength(DataRow row, int column)
		{
			int num;
			if (GetColumn<long>(row, column, out var value))
			{
				if (value <= int.MaxValue)
				{
					num = (int)value;
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
					{
						ULS.SendTraceTag(2200198u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Read expectedDecompressedBlobLength: [name={0}], [ordinal={1}], [value={2}]", new object[3] { "DocumentSummarySize", column, num });
					}
				}
				else
				{
					num = int.MaxValue;
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2200199u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Read value of expectedDecompressedBlobLength (name={0}) is larger than expected: [read={1}], [expected max={2}]. Will use this expected max value.", new object[3]
						{
							"DocumentSummarySize",
							value,
							int.MaxValue
						});
					}
				}
			}
			else
			{
				num = 4096;
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2200200u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Using default value for expectedDecompressedBlobLength (name={0}) = {1}", new object[2] { "DocumentSummarySize", num });
				}
			}
			return num;
		}

		private WordBreakerOutput[] ConvertToTokens(string text, WordBreakerContext context, string language)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			BufferAllTokensWordBreakerConsumer val = new BufferAllTokensWordBreakerConsumer();
			WordBreakerService.Instance.Tokenize(context, new StringReader(text), language, (IWordBreakerConsumer)val);
			return val.Tokens.ToArray();
		}

		private static U ReadField<U>(IRecord record, int position) where U : class, IField
		{
			return ((IFieldTuple)record)[position] as U;
		}

		private static bool TryRead<T, U>(IRecord record, int position, out T value) where U : class, IField
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				if (record != null && record.Descriptor != null && position >= 0 && record.Descriptor.Type[position] != null)
				{
					_ = record.Descriptor.Type[position].Name;
				}
				else
				{
					position.ToString();
				}
			}
			try
			{
				U val = ReadField<U>(record, position);
				if (val != null && !((IField)val/*cast due to .constrained prefix*/).IsNull() && ((IField)val).Value != null)
				{
					if (((IField)val).Value is T)
					{
						value = (T)((IField)val).Value;
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
						{
							ULS.SendTraceTag(2200202u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Read field: [position={0}]", new object[1] { position });
						}
						return true;
					}
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
					{
						ULS.SendTraceTag(2200204u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Type of read value is unexpected: [position={0}], [type={1}]", new object[2]
						{
							position,
							((IField)val).Value.GetType()
						});
					}
				}
				else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2200205u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Unable to read: [position={0}]", new object[1] { position });
				}
			}
			catch (Exception ex)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2200206u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + $"Unable to read: [position={position}]" + " " + Logs.ExceptionInfo(ex));
				}
			}
			value = default(T);
			return false;
		}

		internal static T Read<T, U>(IRecord record, int position) where U : class, IField
		{
			TryRead<T, U>(record, position, out var value);
			return value;
		}

		internal static T? ReadNullable<T, U>(IRecord record, int position) where T : struct where U : class, IField
		{
			if (TryRead<T, U>(record, position, out var value))
			{
				return value;
			}
			return null;
		}

		internal static T? ReadNullable<T>(IBucketField propertyBag, string name) where T : struct
		{
			IField val = propertyBag[name];
			if (val != null && !val.IsNull() && val.Value != null)
			{
				if (val.Value is T)
				{
					return (T)val.Value;
				}
			}
			else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2200209u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Unable to read property");
			}
			return null;
		}

		private HashSet<string> ReadStopwords(ITextualField textualQuery)
		{
			try
			{
				if (textualQuery == null || ((IAnnotatableField)textualQuery).AnnotationStore == null)
				{
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2200210u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Unable to read stopwords because query annotation is not available.");
					}
					return null;
				}
				IAnnotationStoreReader val = ((IAnnotatableField)textualQuery).AnnotationStore.OpenReader();
				return ReadAnnotatedTokens(AnnotationStoreReaderConvenience.Query(val, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "stopword"), false), textualQuery, "Found stopword: [token={0}]");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2200211u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Unable to read stopwords.");
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2200212u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Exception while trying to read stopwords. " + Logs.ExceptionInfo(ex));
				}
			}
			return null;
		}

		private HashSet<string> ReadAnnotatedTokens(IEnumerable<IAnnotation> annotations, ITextualField textualQuery, string logMessage)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			HashSet<string> hashSet = new HashSet<string>();
			foreach (IAnnotation annotation in annotations)
			{
				Range range = annotation.Range;
				long start = ((Range)(ref range)).Start;
				Range range2 = annotation.Range;
				string item = ((TextReader)(object)textualQuery.GetContentReader(start, ((Range)(ref range2)).End)).ReadToEnd();
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2200213u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + logMessage);
				}
				hashSet.Add(item);
			}
			return hashSet;
		}

		private int GetColumnOrdinal(ResultTable resultTable, string columnName)
		{
			if (resultTable.Table.Columns.Contains(columnName))
			{
				int ordinal = resultTable.GetOrdinal(columnName);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2200214u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Found column: [ordinal={0}]", new object[1] { ordinal });
				}
				return ordinal;
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2200215u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Column not available in resultTable.");
			}
			return -1;
		}

		private Dictionary<string, int> GetColumnOrdinals(ResultTable resultTable, IList<string> columnNames)
		{
			if (columnNames != null && columnNames.Count > 0)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>(columnNames.Count);
				{
					foreach (string columnName in columnNames)
					{
						if (!PropertiesNotToHitHighlight.Contains(columnName))
						{
							dictionary.Add(columnName, GetColumnOrdinal(resultTable, columnName));
						}
						else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
						{
							ULS.SendTraceTag(2200216u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Query property contains a property that can not be hit-highlighted.");
						}
					}
					return dictionary;
				}
			}
			return new Dictionary<string, int>();
		}

		private T GetColumn<T>(DataRow row, int columnOrdinal, string columnName)
		{
			T value;
			bool column = GetColumn<T>(row, columnOrdinal, out value);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				if (column)
				{
					ULS.SendTraceTag(2200218u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Read column: [ordinal={0}]", new object[1] { columnOrdinal });
				}
				else
				{
					ULS.SendTraceTag(2200219u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Unable to read column: [ordinal={0}]", new object[1] { columnOrdinal });
				}
			}
			return value;
		}

		private bool GetColumn<T>(DataRow row, int column, out T value)
		{
			value = default(T);
			if (column == -1)
			{
				return false;
			}
			if (row.IsNull(column))
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2200220u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Null column: [ordinal={0}]", new object[1] { column });
				}
				return false;
			}
			object obj = row[column];
			try
			{
				value = (T)obj;
				return true;
			}
			catch (InvalidCastException ex)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2200222u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + $"Invalid column type: [ordinal={column}], [sent type={((value != null) ? value.GetType().ToString() : string.Empty)}], [read type={((obj != null) ? obj.GetType().ToString() : string.Empty)}]]" + " " + ex);
				}
				return false;
			}
		}

		private void DumpOutput(SummarizerResult result, DataRow dataRow, int resultIndex, int dataRowCount, bool mustHighlightSummary, bool mustHighlightProperties, int hitHighlightedSummaryColumn, int hitHighlightedPropertiesColumn, bool enableOrderingHitHighlightedProperty, int hitHighlightedMultivaluePropertyLimit, string culture)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				StringBuilder stringBuilder = new StringBuilder().AppendLine();
				stringBuilder.AppendFormat("Result {0} of {1}", resultIndex, dataRowCount).AppendLine();
				if (mustHighlightSummary)
				{
					stringBuilder.AppendFormat("\t{0} = <name>{1}</name>", "Path", result.Path).AppendLine();
				}
				ULS.SendTraceTag(2200223u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + stringBuilder.ToString());
			}
		}

		private void DumpWords(string text, IList<WordBreakerOutput> tokens)
		{
			if (!ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder($"Tokens fo:").AppendLine();
			foreach (WordBreakerOutput token in tokens)
			{
				stringBuilder.AppendLine($"\t[start={token.Start}], [end={token.End}], [typeMask={token.TypeMask:X}], [wordBreakerOutputType={token.WordBreakerOutputType}], [outputForm={token.OutputForm}]");
			}
			ULS.SendTraceTag(2200224u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + stringBuilder.ToString());
		}

		private void DumpBlob(DocumentSummaryUtility documentSummaryUtility)
		{
			try
			{
				if (documentSummaryUtility != null)
				{
					if (documentSummaryUtility.CompressedBlob != null)
					{
						ULS.SendTraceTag(2200226u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Binary compressedBlob: [length={0}]", new object[1] { documentSummaryUtility.CompressedBlob.Count });
					}
					if (documentSummaryUtility.DecompressedBlob != null)
					{
						ULS.SendTraceTag(2200256u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Binary decompressedBlob: [length={0}]", new object[1] { documentSummaryUtility.DecompressedBlob.Count });
					}
					ULS.SendTraceTag(2200257u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + documentSummaryUtility.ToReadableString(true));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2200258u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Exception in DumpBlob. " + Logs.ExceptionInfo(ex));
			}
		}
	}

	private Func<SummarizerHelper> summarizeHelperCreator;

	private static string componentName = typeof(SummarizerEvaluator).FullName;

	internal SummarizerEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	internal SummarizerEvaluator(IQueryPipelineService service, Func<SummarizerHelper> summarizeHelperCreator)
		: base(service)
	{
		this.summarizeHelperCreator = summarizeHelperCreator;
	}

	protected override IRecordProducer GetProducer(SummarizerOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		if (summarizeHelperCreator == null)
		{
			return (IRecordProducer)(object)new SummarizerProducer(base.QueryPipelineService, context);
		}
		return (IRecordProducer)(object)new SummarizerProducer(base.QueryPipelineService, context, summarizeHelperCreator);
	}
}
