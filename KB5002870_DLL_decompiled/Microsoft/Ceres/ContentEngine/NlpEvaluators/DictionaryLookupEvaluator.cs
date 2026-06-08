using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Metadata;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Ceres.NlpBase.Dictionaries;
using Microsoft.Ceres.NlpBase.Dictionaries.Util;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.DictionaryInterface.LookupOptions;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichFields.TextualAnalysis;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.StringDistance;
using Microsoft.Ceres.NlpBase.Transformers;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

public class DictionaryLookupEvaluator<TOperator> : ProducerEvaluator<TOperator> where TOperator : DictionaryLookupOperatorBase<TOperator>
{
	private sealed class DictionaryLookupProducer<TOperator2> : AbstractExtractingProducer<TOperator2> where TOperator2 : DictionaryLookupOperatorBase<TOperator2>
	{
		private const int MaxInputLengthForFuzzyMatching = 1000;

		private readonly TOperator2 op;

		private IStringDictionary dictionary;

		private string dictionaryPackage;

		private string dictionarySource;

		private string outputAnnotationName;

		private string inputAnnotationName;

		private string inputAnnotationAttribute;

		private MatchPolicy matchPolicy;

		private CharacterLevelAnchoring characterLevelAnchoring;

		private StringLevelAnchoring stringLevelAnchoring;

		private Transformation transformation;

		private MatchingInput matchingInput;

		private bool caseSensitive;

		private Anchoring anchoring;

		private string processingScope;

		private bool multipleMatching;

		private bool firstRun = true;

		private Version dictionaryVersion;

		private FuzzyMatchAlgorithm fuzzyMatchAlgorithm;

		private double similarityThreshold;

		private int? limitForFuzzyMatches;

		private int editDistanceBoundary;

		private List<FuzzyDictionaryMatch> fuzzyMatchCandidates;

		private long maxOutputCount;

		private TransformingSeekableTextReader transformer;

		public DictionaryLookupProducer(TOperator2 op, IEvaluationContext context)
			: base(context, RequiredContext.FullRecord, (AbstractExtractingOperator<TOperator2>)op)
		{
			this.op = op;
		}

		public override IEnumerable<IRecord> Process(IRecord inputRecord, IField field, IUpdateableRecord holder, IAnnotationStoreReader reader, IAnnotation scopeAnnotation)
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_025b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			if (firstRun)
			{
				HandleDictionary();
				if (dictionary != null)
				{
					transformer = TransformerFunctions.GetNormalizingReader(TransformerFactory.Instance.Get(dictionary.Properties.Transformation));
				}
			}
			FuzzyDictionaryMatch fuzzyMatchHolder = null;
			IEnumerable<DictionaryMatch> matchResults = null;
			InitializeMatchHolder(ref fuzzyMatchHolder);
			TextualField textualField = (TextualField)(object)field;
			Range val = (Range)((scopeAnnotation != null) ? scopeAnnotation.Range : new Range(0L, textualField.ContentSize));
			long end = ((Range)(ref val)).End;
			TOperator2 val2 = op;
			if (end > val2.MaximumInputLength)
			{
				long start = ((Range)(ref val)).Start;
				TOperator2 val3 = op;
				if (start >= val3.MaximumInputLength)
				{
					return Enumerable.Empty<IRecord>();
				}
				long start2 = ((Range)(ref val)).Start;
				TOperator2 val4 = op;
				((Range)(ref val))._002Ector(start2, val4.MaximumInputLength);
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				if (dictionaryVersion != dictionary.Properties.Version)
				{
					ULS.SendTraceTag(2218137u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, DictionaryLookupEvaluator<TOperator>.ComponentName + ": Switching to new version {0} (from {1})", new object[2]
					{
						dictionary.Properties.Version,
						dictionaryVersion
					});
					dictionaryVersion = dictionary.Properties.Version;
				}
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2218138u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, DictionaryLookupEvaluator<TOperator>.ComponentName + ": Using dictionary Version={0} for Lookup", new object[1] { dictionary.Properties.Version });
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
					{
						IEnumerable<string> secondaryKeys = dictionary.Properties.SecondaryKeys;
						if (secondaryKeys != null && secondaryKeys != Enumerable.Empty<string>())
						{
							ULS.SendTraceTag(2218139u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, DictionaryLookupEvaluator<TOperator>.ComponentName + ": Dictionary contains secondary keys: <name>{0}</name>.", new object[1] { string.Join(",", secondaryKeys) });
						}
					}
				}
			}
			if (string.IsNullOrEmpty(inputAnnotationName))
			{
				switch (fuzzyMatchAlgorithm)
				{
				case FuzzyMatchAlgorithm.None:
					matchResults = dictionary.Lookup(inputRecord, textualField.GetContentReader(((Range)(ref val)).Start, ((Range)(ref val)).End), matchPolicy, characterLevelAnchoring);
					break;
				case FuzzyMatchAlgorithm.Levenshtein:
				{
					string substring = ((IField)(object)textualField).GetSubstring(val);
					matchResults = FuzzyMatchingOnString(inputRecord, fuzzyMatchHolder, substring, 0L, substring.Length);
					break;
				}
				}
			}
			else
			{
				IAnnotationTextReaderEnumerator annotationTextReaderEnumerator = ((matchingInput != MatchingInput.SingleTokens && matchingInput != MatchingInput.Tokens) ? ((IAnnotationTextReaderEnumerator)new AnnotationTextReaderEnumerator((ITextualField)(object)textualField, inputAnnotationName, inputAnnotationAttribute, val, alignWithTokens: true)) : ((IAnnotationTextReaderEnumerator)new TokenTextReaderEnumerator((ITextualField)(object)textualField, val)));
				switch (fuzzyMatchAlgorithm)
				{
				case FuzzyMatchAlgorithm.None:
					matchResults = dictionary.Lookup(inputRecord, annotationTextReaderEnumerator, matchPolicy, stringLevelAnchoring, characterLevelAnchoring, multipleMatching);
					break;
				case FuzzyMatchAlgorithm.Levenshtein:
					matchResults = EnumerableHelper.Combine<DictionaryMatch>(FuzzyMatchingOnAnnotations(inputRecord, fuzzyMatchHolder, annotationTextReaderEnumerator));
					break;
				}
			}
			return MatchesToRecords(field, holder, matchResults, outputAnnotationName);
		}

		private void InitializeMatchHolder(ref FuzzyDictionaryMatch fuzzyMatchHolder)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected O, but got Unknown
			if (fuzzyMatchAlgorithm != FuzzyMatchAlgorithm.None)
			{
				fuzzyMatchHolder = new FuzzyDictionaryMatch();
			}
		}

		private void HandleDictionary()
		{
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				TOperator2 val = op;
				if (!string.IsNullOrEmpty(val.DictionarySource))
				{
					TOperator2 val2 = op;
					ReadOnlyCollection<Edge> inputs = val2.Inputs;
					TOperator2 val3 = op;
					TOperator2 val4 = op;
					Edge key = inputs[val3.GetInputPositionForUpstream(val4.DictionarySource)];
					IRecordSet val5 = ((RecordProducerBase<_003F>)(object)this).AdditionalInputRecordSets[key];
					val5.MoveNext();
					byte[] buffer = val5.Current["Dictionary"].Value as byte[];
					dictionary = DictionaryLoader.Instance.Get(new MemoryStream(buffer), transformation);
				}
				else
				{
					TOperator2 val6 = op;
					if (!string.IsNullOrEmpty(val6.DictionaryPackage))
					{
						TOperator2 val7 = op;
						AssemblyName resourceName = new AssemblyName(val7.DictionaryPackage);
						dictionary = DictionaryLoader.Instance.Get(resourceName);
					}
					else
					{
						DictionaryLoader instance = DictionaryLoader.Instance;
						TOperator2 val8 = op;
						dictionary = instance.Get(val8.ResolvedDictionaryPath);
					}
				}
				dictionaryVersion = dictionary.Properties.Version;
			}
			catch (OutOfMemoryException)
			{
				ULS.SendTraceTag(2218140u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)10, DictionaryLookupEvaluator<TOperator>.ComponentName + ": Unable to load or compile dictionary due to memory limitations. Consider increasing node memory limit.");
				throw new EvaluationException("Unable to load or compile dictionary due to memory limitations. Consider increasing node memory limit.");
			}
			firstRun = false;
		}

		private IEnumerable<IRecord> MatchesToRecords(IField input, IUpdateableRecord holder, IEnumerable<DictionaryMatch> matchResults, string entityNameParam)
		{
			if (matchResults == null)
			{
				yield break;
			}
			long matchCount = 0L;
			foreach (DictionaryMatch match in matchResults)
			{
				long num;
				matchCount = (num = matchCount + 1);
				if (num > maxOutputCount)
				{
					yield break;
				}
				IUpdateableBucketField attributes = (IUpdateableBucketField)holder[Extracts.AttributesFieldNumber];
				attributes.Clear();
				foreach (KeyValuePair<string, string> attribute in match.Attributes)
				{
					attributes.AddField(attribute.Key, (IField)(object)StandardFields.GetStandardStringField(attribute.Value), (ITypeDescriptor)(object)BuiltInTypes.StringType);
				}
				FuzzyDictionaryMatch fuzzyMatch = (FuzzyDictionaryMatch)(object)((match is FuzzyDictionaryMatch) ? match : null);
				if (fuzzyMatch != null)
				{
					attributes.AddField("Fuzzy", (IField)(object)StandardFields.GetStandardStringField(fuzzyMatch.MatchingAutomatonKey), (ITypeDescriptor)(object)BuiltInTypes.StringType);
					attributes.AddField("Score", (IField)(object)StandardFields.GetStandardStringField(fuzzyMatch.Score.ToString(CultureInfo.InvariantCulture.NumberFormat)), (ITypeDescriptor)(object)BuiltInTypes.StringType);
				}
				((IRecord)(object)holder).SetText(input, new Range(match.Start, match.End));
				((IRecord)(object)holder).SetStart(match.Start);
				((IRecord)(object)holder).SetEnd(match.End);
				((IRecord)(object)holder).SetName(entityNameParam);
				((IRecord)(object)holder).SetType("semantic");
				yield return (IRecord)(object)holder;
				IUpdateableRecordMetadata metadata = holder.Metadata;
				((IRecordMetadata)metadata).SequenceId = ((IRecordMetadata)metadata).SequenceId + 1;
			}
			string performanceCounterName = dictionary.Properties.PerformanceCounterMatches;
			if (performanceCounterName != null)
			{
				PerformanceCounters.PerfmonIncrement(performanceCounterName, matchCount);
			}
		}

		private IEnumerator<IEnumerable<DictionaryMatch>> FuzzyMatchingOnAnnotations(IRecord record, FuzzyDictionaryMatch holder, IAnnotationTextReaderEnumerator enumerator)
		{
			try
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current != null)
					{
						DictionaryLookupProducer<TOperator2> dictionaryLookupProducer = this;
						string current = ((TextReader)(object)enumerator.Current).ReadToEnd();
						Range currentRange = enumerator.CurrentRange;
						long start = ((Range)(ref currentRange)).Start;
						Range currentRange2 = enumerator.CurrentRange;
						IEnumerable<DictionaryMatch> matches = dictionaryLookupProducer.FuzzyMatchingOnString(record, holder, current, start, ((Range)(ref currentRange2)).End);
						if (matches != null)
						{
							yield return matches;
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private IEnumerable<DictionaryMatch> FuzzyMatchingOnString(IRecord record, FuzzyDictionaryMatch holder, string current, long start, long end)
		{
			if (current.Length > 1000)
			{
				ULS.SendTraceTag(2218141u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15, DictionaryLookupEvaluator<TOperator>.ComponentName + ": Input string too long to invoke fuzzy matching. Maximum input length allowed is " + 1000 + ".");
				yield break;
			}
			int inputLength = current.Length;
			int maxEditDistance = GetMaxEditDistance(inputLength);
			if (transformer != null)
			{
				current = transformer.Normalize(current);
			}
			IStringDistance metric = (IStringDistance)new Levenshtein(current, maxEditDistance);
			if (limitForFuzzyMatches.HasValue)
			{
				fuzzyMatchCandidates.Clear();
			}
			IDictionaryStateTraverser<int, string> traverser = dictionary.GetStateTraverser(record);
			try
			{
				while (((IEnumerator)traverser).MoveNext())
				{
					int intermediateScore = metric.Put(((IEnumerator<int>)traverser).Current, traverser.Depth - 1);
					if (intermediateScore > maxEditDistance)
					{
						traverser.Prune();
					}
					if (!traverser.IsFinal())
					{
						continue;
					}
					int editDistance = metric.GetScore();
					if (editDistance > maxEditDistance)
					{
						continue;
					}
					double weightedScore = 1.0 * (double)Math.Max(0, inputLength - editDistance) / (double)inputLength;
					if (!(weightedScore >= similarityThreshold))
					{
						continue;
					}
					string candidate = metric.Candidate;
					if (!limitForFuzzyMatches.HasValue)
					{
						foreach (string s in StringDictionaryEscape.SplitValues(traverser.Value))
						{
							((DictionaryMatch)holder).Start = start;
							((DictionaryMatch)holder).End = end;
							((DictionaryMatch)holder).Attributes = StringDictionaryEscape.SplitAttributes(s);
							holder.MatchingAutomatonKey = candidate;
							holder.Score = weightedScore;
							yield return (DictionaryMatch)(object)holder;
						}
						continue;
					}
					foreach (string item in StringDictionaryEscape.SplitValues(traverser.Value))
					{
						fuzzyMatchCandidates.Add(new FuzzyDictionaryMatch(start, end, StringDictionaryEscape.SplitAttributes(item), candidate, weightedScore));
					}
				}
			}
			finally
			{
				((IDisposable)traverser)?.Dispose();
			}
			if (limitForFuzzyMatches.HasValue)
			{
				fuzzyMatchCandidates.Sort((IComparer<FuzzyDictionaryMatch>)FuzzyDictionaryMatch.Comparer);
				for (int i = 0; i < limitForFuzzyMatches && i < fuzzyMatchCandidates.Count; i++)
				{
					yield return (DictionaryMatch)(object)fuzzyMatchCandidates[i];
				}
			}
		}

		private int GetMaxEditDistance(int length)
		{
			int num = -1 * (int)(similarityThreshold * (double)length - (double)length);
			if (num <= editDistanceBoundary)
			{
				return num;
			}
			return editDistanceBoundary;
		}

		protected override void Initialize()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			base.Initialize();
			TOperator2 val = op;
			inputAnnotationName = val.InputAnnotationName;
			TOperator2 val2 = op;
			inputAnnotationAttribute = val2.InputAnnotationAttribute;
			TOperator2 val3 = op;
			matchPolicy = val3.MatchPolicy.Value;
			TOperator2 val4 = op;
			characterLevelAnchoring = val4.CharacterLevelAnchoring;
			TOperator2 val5 = op;
			stringLevelAnchoring = val5.StringLevelAnchoring;
			TOperator2 val6 = op;
			outputAnnotationName = val6.OutputAnnotationName;
			TOperator2 val7 = op;
			transformation = val7.Transformation.Value;
			TOperator2 val8 = op;
			dictionarySource = val8.DictionarySource;
			TOperator2 val9 = op;
			dictionaryPackage = val9.DictionaryPackage;
			TOperator2 val10 = op;
			matchingInput = val10.MatchingInput.Value;
			TOperator2 val11 = op;
			caseSensitive = val11.CaseSensitive;
			TOperator2 val12 = op;
			anchoring = val12.Anchoring.Value;
			TOperator2 val13 = op;
			processingScope = val13.ProcessingScope;
			TOperator2 val14 = op;
			multipleMatching = val14.MultipleMatching;
			TOperator2 val15 = op;
			maxOutputCount = val15.MaximumOutputAnnotationCount;
			TOperator2 val16 = op;
			fuzzyMatchAlgorithm = val16.FuzzyMatchAlgorithm ?? FuzzyMatchAlgorithm.None;
			TOperator2 val17 = op;
			similarityThreshold = val17.SimilarityThreshold ?? 1.0;
			TOperator2 val18 = op;
			limitForFuzzyMatches = val18.LimitForFuzzyAnnotations;
			TOperator2 val19 = op;
			editDistanceBoundary = val19.EditDistanceBoundary ?? 3;
			dictionary = null;
			if (fuzzyMatchAlgorithm != FuzzyMatchAlgorithm.None && limitForFuzzyMatches.HasValue)
			{
				fuzzyMatchCandidates = new List<FuzzyDictionaryMatch>();
			}
		}
	}

	private static string ComponentName = typeof(DictionaryLookupEvaluator<TOperator>).FullName;

	protected override Edge MainInput
	{
		get
		{
			ReadOnlyCollection<Edge> inputs = ((Evaluator)this).Op.Inputs;
			TOperator val = (TOperator)((Evaluator)this).Op;
			return inputs[val.MainEdgePosition];
		}
	}

	protected override IRecordProducer GetProducer(TOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new DictionaryLookupProducer<TOperator>(op, context);
	}
}
