using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Ceres.NlpBase.Dictionaries.Util;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.StringDistance;
using Microsoft.Ceres.NlpBase.Transformers;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public class MultiWordCompletionProducer : ICompletion
{
	protected const int DictionaryWeightFactor = 4;

	protected const double DeltaScore = 0.0001;

	protected static readonly MatchResultLightWeightCompare FuzzyMatchComparer = new MatchResultLightWeightCompare();

	protected readonly int maxEditDistance;

	protected readonly double similarityThreshold;

	protected readonly int exactPrefixLength;

	protected readonly int scoreThreshold;

	protected readonly IStringDictionary dictionary;

	protected readonly string sourceName;

	protected virtual string ComponentName => "MultiWordCompletionProducer";

	public CompletionSourceType CompletionSourceType { get; private set; }

	public DateTime CreationTime { get; private set; }

	internal MultiWordCompletionProducer(CompletionSourceType type, AssemblyName dictionaryName, int maxEditDistance, double similarityThreshold, int exactPrefixLength = 0, int scoreThreshold = 180)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CompletionSourceType = type;
		sourceName = dictionaryName.ToString();
		this.maxEditDistance = maxEditDistance;
		this.similarityThreshold = similarityThreshold;
		this.exactPrefixLength = exactPrefixLength;
		this.scoreThreshold = scoreThreshold;
		dictionary = DictionaryLoader.Instance.Get(dictionaryName);
		CreationTime = dictionary.Properties.CreationTime;
	}

	public MultiWordCompletionProducer(CompletionSourceType type, string sourceName, Stream dictionaryStream, int maxEditDistance, double similarityThreshold, int exactPrefixLength = 0, int scoreThreshold = 180)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CompletionSourceType = type;
		this.sourceName = sourceName;
		this.maxEditDistance = maxEditDistance;
		this.similarityThreshold = similarityThreshold;
		this.exactPrefixLength = exactPrefixLength;
		this.scoreThreshold = scoreThreshold;
		dictionary = DictionaryLoader.Instance.Get(dictionaryStream);
		CreationTime = dictionary.Properties.CreationTime;
	}

	public MultiWordCompletionProducer(CompletionSourceType type, string sourceName, IStringDictionary theDictionary, int maxEditDistance, double similarityThreshold, int exactPrefixLength = 0, int scoreThreshold = 180)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CompletionSourceType = type;
		this.sourceName = sourceName;
		this.maxEditDistance = maxEditDistance;
		this.similarityThreshold = similarityThreshold;
		this.exactPrefixLength = exactPrefixLength;
		this.scoreThreshold = scoreThreshold;
		dictionary = theDictionary;
		CreationTime = dictionary.Properties.CreationTime;
	}

	internal IEnumerable<IMatchResult> GetCompletions(string query, IReadOnlyDictionary<string, string> metaData)
	{
		return GetCompletions(query, 0, metaData, 222);
	}

	public IEnumerable<IMatchResult> GetCompletions(string query, int cursorPosition, IReadOnlyDictionary<string, string> metaData, int maxSuggestions)
	{
		return GetCompletions(query, string.Empty, cursorPosition, metaData, maxSuggestions);
	}

	public IEnumerable<IMatchResult> GetCompletions(string query, string language, int cursorPosition, IReadOnlyDictionary<string, string> metaData, int maxSuggestions)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		TransformingSeekableTextReader normalizingReader = TransformerFunctions.GetNormalizingReader(TransformerFactory.Instance.Get(dictionary.Properties.Transformation));
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
		{
			SendTraceAboutLookup(query, metaData);
		}
		string normalizedQuery = normalizingReader.Normalize(query).Trim();
		List<IMatchResult> list = GenerateCompletionCandidates(normalizedQuery, language, metaData, maxSuggestions).ToList();
		if (!string.IsNullOrWhiteSpace(query))
		{
			list.Sort((IComparer<IMatchResult>)FuzzyMatchComparer);
		}
		if (list.Count > maxSuggestions)
		{
			list.RemoveRange(maxSuggestions, list.Count - maxSuggestions);
		}
		return list;
	}

	internal virtual IEnumerable<IMatchResult> GenerateCompletionCandidates(string normalizedQuery, string language, IReadOnlyDictionary<string, string> metaData, int maxSuggestions)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		string[] array = normalizedQuery.Split(' ');
		List<IMatchResult>[] array2 = new List<IMatchResult>[array.Length];
		if (array.Length == 1 && array[0].Length < exactPrefixLength)
		{
			return Enumerable.Empty<IMatchResult>();
		}
		for (int i = 0; i < array.Length; i++)
		{
			bool isLastItem = i >= array.Length - 1;
			array2[i] = GetSingleSuggestions(array[i], language, metaData, ref maxSuggestions, isLastItem);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(3678371u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0}: {1} singleResults[{2}] for query <name>{3}</name>", new object[4]
				{
					ComponentName,
					array2[i].Count,
					i,
					array[i]
				});
				foreach (IMatchResult item in array2[i])
				{
					ULS.SendTraceTag(3678400u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0}: singleResults[{1}]: <name>{2}</name>", new object[3] { ComponentName, i, item });
				}
			}
			if (array2[i].Count == 0)
			{
				return Enumerable.Empty<IMatchResult>();
			}
		}
		return GetIntersection(array2, array, normalizedQuery.Length, CompletionSourceType, sourceName);
	}

	protected virtual IEnumerable<KeyValuePair<string, double>> ExpandQueryToken(string queryToken)
	{
		yield return new KeyValuePair<string, double>(queryToken, 0.0);
	}

	internal static IEnumerable<IMatchResult> GetIntersection(IList<List<IMatchResult>> singleResults, ICollection<string> queryStrings, int queryLength, CompletionSourceType sourceType, string sourceName)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, IMatchResult> aggregatedResults = new Dictionary<string, IMatchResult>();
		foreach (MatchResult item in singleResults[0])
		{
			aggregatedResults[item.MatchedItem] = (IMatchResult)(object)item;
		}
		Dictionary<string, IMatchResult> newaggregatedResults = new Dictionary<string, IMatchResult>();
		for (int i = 1; i < queryStrings.Count; i++)
		{
			MatchType matchType = (MatchType)0;
			foreach (MatchResult item2 in singleResults[i])
			{
				if (aggregatedResults.TryGetValue(item2.MatchedItem, out var value))
				{
					double score = value.Score + item2.Score;
					IEnumerable<KeyValuePair<string, string>> attributes = value.Attributes;
					List<MatchRange> list = new List<MatchRange>(value.ExactMatchPositions);
					list.AddRange(item2.ExactMatchPositions);
					if ((int)value.MatchType == 2 || (int)item2.MatchType == 2)
					{
						matchType = (MatchType)2;
					}
					else if ((int)value.MatchType == 3 || (int)item2.MatchType == 3)
					{
						matchType = (MatchType)3;
					}
					else if ((int)value.MatchType == 1 || (int)item2.MatchType == 1)
					{
						matchType = (MatchType)1;
					}
					MatchResult value2 = new MatchResult(0L, queryLength, value.MatchedItem, score, attributes, list, sourceType, matchType, sourceName);
					newaggregatedResults[item2.MatchedItem] = (IMatchResult)(object)value2;
				}
			}
			Dictionary<string, IMatchResult> dictionary = aggregatedResults;
			aggregatedResults = newaggregatedResults;
			newaggregatedResults = dictionary;
			newaggregatedResults.Clear();
		}
		foreach (IMatchResult matchResult3 in aggregatedResults.Select((KeyValuePair<string, IMatchResult> x) => x.Value))
		{
			yield return (IMatchResult)(object)new MatchResult(score: matchResult3.Score / (double)queryStrings.Count, start: matchResult3.Start, end: matchResult3.End, matchedItem: matchResult3.MatchedItem, attributes: matchResult3.Attributes, exactMatchPositions: matchResult3.ExactMatchPositions, completionSourceType: matchResult3.CompletionSourceType, matchType: matchResult3.MatchType, sourceName: matchResult3.SourceName);
		}
	}

	protected virtual List<IMatchResult> RetrieveZeroTermSuggestions(int maxSuggestions)
	{
		return new List<IMatchResult>();
	}

	protected virtual bool StopGettingSingleSuggestions(List<IMatchResult> fuzzyMatchCandidates, int maxSuggestions, IDictionaryStateTraverser<int, string> traverser)
	{
		return fuzzyMatchCandidates.Count >= maxSuggestions;
	}

	protected virtual bool TraverserHasTransitions(IDictionaryStateTraverser<int, string> traverser)
	{
		return traverser.HasTransitions();
	}

	protected List<IMatchResult> GetSingleSuggestions(string originalQuery, string language, IReadOnlyDictionary<string, string> metaData, ref int maxSuggestions, bool isLastItem)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Invalid comparison between Unknown and I4
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Invalid comparison between Unknown and I4
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Invalid comparison between Unknown and I4
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrWhiteSpace(originalQuery))
		{
			return RetrieveZeroTermSuggestions(maxSuggestions);
		}
		List<IMatchResult> list = new List<IMatchResult>();
		foreach (KeyValuePair<string, double> item in ExpandQueryToken(originalQuery))
		{
			string key = item.Key;
			double value = item.Value;
			int length = key.Length;
			int num = Math.Min(exactPrefixLength, length);
			IStringDistance val = (IStringDistance)new Levenshtein(key, maxEditDistance);
			int[] array = EncodingUtils.ToCodePointArray(key.Substring(0, num));
			for (int i = 0; i < array.Length; i++)
			{
				val.Put(array[i], i);
			}
			int num2 = 0;
			IDictionaryStateTraverser<int, string> stateTraverser = dictionary.GetStateTraverser(metaData, array, maxSuggestions);
			try
			{
				if (length == num)
				{
					if (!GetCompletions(stateTraverser, val, length, list, 1.0, num, ref maxSuggestions, 0, isLastItem))
					{
						return list;
					}
				}
				else if (!((IEnumerator)stateTraverser).MoveNext() || StopGettingSingleSuggestions(list, maxSuggestions, stateTraverser))
				{
					return list;
				}
				num2++;
				do
				{
					int num3 = exactPrefixLength + stateTraverser.Depth;
					int num4 = val.Put(((IEnumerator<int>)stateTraverser).Current, num3 - 1);
					switch (num4)
					{
					case 0:
						num = num3;
						break;
					case 1:
						if (num3 <= num)
						{
							num = num3 - 1;
						}
						break;
					}
					if (stateTraverser.IsFinal())
					{
						int score = val.GetScore();
						if (score <= maxEditDistance)
						{
							double num5 = 1.0 * (double)Math.Max(0, length - score) / (double)length;
							if ((int)CompletionSourceType == 16 && value != 0.0)
							{
								num5 = value;
							}
							bool flag = TraverserHasTransitions(stateTraverser);
							if (num5 >= similarityThreshold && (flag || !StopGettingSingleSuggestions(list, maxSuggestions, stateTraverser)))
							{
								if (flag)
								{
									maxSuggestions++;
								}
								foreach (string item2 in StringDictionaryEscape.SplitValues(stateTraverser.Value))
								{
									IEnumerable<KeyValuePair<string, string>> attributes = StringDictionaryEscape.SplitAttributes(item2);
									double weightedScore = GetWeightedScore(num5, attributes);
									int matchOffset;
									string matchedItem = TrimMultiWordPrefix(val.Candidate, out matchOffset);
									MatchType matchType = (MatchType)0;
									if ((int)CompletionSourceType == 16)
									{
										matchType = (MatchType)3;
									}
									else if (score > 0)
									{
										matchType = (MatchType)1;
									}
									list.Add((IMatchResult)(object)new MatchResult(0L, key.Length, matchedItem, weightedScore, attributes, (num > 0) ? new List<MatchRange>
									{
										new MatchRange(matchOffset, num)
									} : null, CompletionSourceType, matchType, sourceName)
									{
										FinalStateValue = StringDictionaryEscape.RetrieveDictionaryWeight(stateTraverser.Value)
									});
									if (StopGettingSingleSuggestions(list, maxSuggestions, stateTraverser))
									{
										break;
									}
								}
							}
						}
					}
					bool flag2 = num4 <= maxEditDistance;
					bool flag3 = num4 == val.GetScore();
					if (flag2 && (flag3 || FoundMultiWordSpace(((IEnumerator<int>)stateTraverser).Current)))
					{
						num4 = val.GetScore();
						double num6;
						if ((int)CompletionSourceType == 16 && value != 0.0)
						{
							num6 = value;
							num = length;
						}
						else
						{
							num6 = 1.0 * (double)Math.Max(0, length - num4) / (double)length;
						}
						if (num6 >= similarityThreshold)
						{
							if (!GetCompletions(stateTraverser, val, length, list, num6, num, ref maxSuggestions, num4, isLastItem))
							{
								break;
							}
							continue;
						}
					}
					if (FoundMultiWordSpace(((IEnumerator<int>)stateTraverser).Current) || num4 > maxEditDistance)
					{
						stateTraverser.Prune();
					}
					if (((IEnumerator)stateTraverser).MoveNext())
					{
						num2++;
						continue;
					}
					break;
				}
				while (!StopGettingSingleSuggestions(list, maxSuggestions, stateTraverser));
			}
			finally
			{
				((IDisposable)stateTraverser)?.Dispose();
			}
			ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QuerySuggestionsMatchingSteps, (long)num2);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(3678407u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "{0}: GetSingleSuggestions: performed {1} matching steps; candidates: <name>{2}</name>", new object[3]
				{
					ComponentName,
					num2,
					string.Join("; ", list)
				});
			}
		}
		return list;
	}

	protected virtual bool FoundMultiWordSpace(int currentChar)
	{
		return currentChar == 32;
	}

	internal bool CheckScoreThreshold(double weight, int dictionaryScore)
	{
		return weight * 255.0 - (double)(4 * dictionaryScore) > (double)scoreThreshold;
	}

	protected virtual bool GetCompletions(IDictionaryStateTraverser<int, string> traverser, IStringDistance metric, int inputLength, List<IMatchResult> fuzzyMatchCandidates, double startScore, int prefixLength, ref int maxSuggestions, int intermediateScore, bool lastItem)
	{
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		int depth = traverser.Depth;
		bool flag = false;
		int num = 0;
		do
		{
			num++;
			bool flag2 = ((IEnumerator)traverser).MoveNext();
			bool flag3 = traverser.HasTransitions();
			bool flag4 = fuzzyMatchCandidates.Count >= maxSuggestions;
			if (!flag2 || (flag4 && !flag3))
			{
				return false;
			}
			if (traverser.Depth <= depth)
			{
				break;
			}
			if (FoundMultiWordSpace(((IEnumerator<int>)traverser).Current))
			{
				flag = true;
			}
			bool flag5 = traverser.Depth >= inputLength;
			if (!flag && flag5 && !lastItem)
			{
				continue;
			}
			int num2 = Math.Min(exactPrefixLength, prefixLength) + traverser.Depth - 1;
			metric.Put(((IEnumerator<int>)traverser).Current, num2);
			if (!traverser.IsFinal())
			{
				continue;
			}
			if (flag3)
			{
				maxSuggestions++;
			}
			foreach (string item2 in StringDictionaryEscape.SplitValues(traverser.Value))
			{
				IEnumerable<KeyValuePair<string, string>> attributes = StringDictionaryEscape.SplitAttributes(item2);
				double weightedScore = GetWeightedScore(startScore, attributes);
				if (!traverser.IsFastTraversable)
				{
					startScore -= 0.0001;
				}
				int matchOffset;
				string matchedItem = TrimMultiWordPrefix(metric.Candidate, out matchOffset);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(3678408u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0}: Completion Candidate: '{1}', weightedScore: {2}; startScore: {3}; threshold: {4}; ftinfo: {5}", new object[6] { ComponentName, metric.Candidate, weightedScore, startScore, scoreThreshold, traverser.FastTraversableInfo });
				}
				if (!(weightedScore < (double)scoreThreshold))
				{
					MatchResult item = new MatchResult(0L, inputLength, matchedItem, weightedScore, attributes, (prefixLength > 0) ? new List<MatchRange>
					{
						new MatchRange(matchOffset, prefixLength)
					} : null, CompletionSourceType, (MatchType)2, sourceName);
					fuzzyMatchCandidates.Add((IMatchResult)(object)item);
				}
			}
		}
		while (traverser.Depth > depth);
		ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QuerySuggestionsMatchingSteps, (long)num);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(3678409u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "{0} GetCompletions: performed {1} matching steps; maxSuggestions: {2}", new object[3] { ComponentName, num, maxSuggestions });
		}
		return true;
	}

	protected virtual string TrimMultiWordPrefix(string candidate, out int matchOffset)
	{
		int num = candidate.IndexOf(' ');
		matchOffset = 0;
		if (num != -1)
		{
			string value = candidate.Substring(0, num);
			candidate = candidate.Substring(num + 1);
			matchOffset = candidate.IndexOf(value, StringComparison.Ordinal);
		}
		return candidate;
	}

	protected static double GetWeightedScore(double weightedScore, int weightFromDictionary)
	{
		return weightedScore * 255.0 - (double)(4 * weightFromDictionary);
	}

	private double GetWeightedScore(double weightedScore, IEnumerable<KeyValuePair<string, string>> attributes)
	{
		foreach (KeyValuePair<string, string> attribute in attributes)
		{
			if (attribute.Key.ToUpper(CultureInfo.InvariantCulture).Equals("VALUE") && int.TryParse(attribute.Value, out var result))
			{
				weightedScore = weightedScore * 255.0 - (double)(4 * result);
				return weightedScore;
			}
		}
		return weightedScore;
	}

	protected void SendTraceAboutLookup(string query, IReadOnlyDictionary<string, string> metaData)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(4048348u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "{0}: Calling GetCompletions for <name>{1}</name> with the following metadata:", new object[2] { ComponentName, query });
			if (metaData != null && metaData.Count > 0)
			{
				foreach (KeyValuePair<string, string> metaDatum in metaData)
				{
					ULS.SendTraceTag(4048349u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "{0} : {1}", new object[2] { metaDatum.Key, metaDatum.Value });
				}
			}
			else
			{
				ULS.SendTraceTag(4048350u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "{0}: metadata is null or empty.", new object[1] { ComponentName });
			}
		}
		if (dictionary.Properties.SecondaryKeys != null && dictionary.Properties.SecondaryKeys.Any())
		{
			if (metaData != null)
			{
				foreach (string secondaryKey in dictionary.Properties.SecondaryKeys)
				{
					if (!metaData.ContainsKey(secondaryKey))
					{
						ULS.SendTraceTag(4048352u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0}: metaData does not contain a entry for secondary key {1}", new object[2] { ComponentName, secondaryKey });
					}
				}
				return;
			}
			ULS.SendTraceTag(4048351u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0}: metaData is null but dictionary has secondary keys: {1}", new object[2]
			{
				ComponentName,
				string.Join(",", dictionary.Properties.SecondaryKeys)
			});
		}
		else
		{
			ULS.SendTraceTag(4048353u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0}: Dictionary has no secondary keys", new object[1] { ComponentName });
		}
	}

	public override string ToString()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		return string.Format(CultureInfo.InvariantCulture, "{0}(completionSourceType={1}, sourceName={2}, maxEditDistance={3}, similarityThreshold={4}, exactPrefixLength={5}, dictionary={6}, transformer={7}, creationTime={8})", ComponentName, CompletionSourceType, sourceName, maxEditDistance, similarityThreshold, exactPrefixLength, dictionary, dictionary.Properties.Transformation, CreationTime);
	}
}
