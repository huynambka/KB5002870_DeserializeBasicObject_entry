using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.NlpBase.Dictionaries.Util;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.StringDistance;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public class FastTraversableSingleCompletionProducer : MultiWordCompletionProducer
{
	private const int DEFAULTPREFIXLENGTH = 0;

	private const int DEFAULTSCORETHRESHOLD = 180;

	private IReadOnlyDictionary<string, string> metaData;

	private readonly IThresholdTimer thresholdTimer;

	private TimeSpan runTimeThreshold = TimeSpan.FromMilliseconds(50.0);

	protected override string ComponentName => "FastTraversableSingleCompletionProducer";

	internal FastTraversableSingleCompletionProducer(CompletionSourceType type, AssemblyName dictionaryName, int maxEditDistance, double similarityThreshold, int exactPrefixLength = 0, int scoreThreshold = 180, IThresholdTimer thresholdTimer = null)
		: base(type, dictionaryName, maxEditDistance, similarityThreshold, exactPrefixLength, scoreThreshold)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		this.thresholdTimer = thresholdTimer ?? new ThresholdTimer(runTimeThreshold);
	}

	internal FastTraversableSingleCompletionProducer(CompletionSourceType type, string sourceName, Stream dictionaryStream, int maxEditDistance, double similarityThreshold, int exactPrefixLength = 0, int scoreThreshold = 180, IThresholdTimer thresholdTimer = null)
		: base(type, sourceName, dictionaryStream, maxEditDistance, similarityThreshold, exactPrefixLength, scoreThreshold)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		this.thresholdTimer = thresholdTimer ?? new ThresholdTimer(runTimeThreshold);
	}

	internal FastTraversableSingleCompletionProducer(CompletionSourceType type, string sourceName, IStringDictionary theDictionary, int maxEditDistance, double similarityThreshold, int exactPrefixLength = 0, int scoreThreshold = 180, IThresholdTimer thresholdTimer = null)
		: base(type, sourceName, theDictionary, maxEditDistance, similarityThreshold, exactPrefixLength, scoreThreshold)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		this.thresholdTimer = thresholdTimer ?? new ThresholdTimer(runTimeThreshold);
	}

	internal override IEnumerable<IMatchResult> GenerateCompletionCandidates(string normalizedQuery, string language, IReadOnlyDictionary<string, string> metaData, int maxSuggestions)
	{
		thresholdTimer.StartTimer();
		this.metaData = metaData;
		normalizedQuery = StringUtils.RemoveDuplicateSpaces(normalizedQuery);
		return from suggestion in GetSingleSuggestions(normalizedQuery, language, metaData, ref maxSuggestions, isLastItem: true)
			orderby suggestion.Score descending
			select suggestion;
	}

	protected override List<IMatchResult> RetrieveZeroTermSuggestions(int maxSuggestions)
	{
		List<IMatchResult> list = new List<IMatchResult>();
		MatchResultCandidate matchResultCandidate = new MatchResultCandidate(maxSuggestions);
		IDictionaryStateTraverser<int, string> stateTraverser = dictionary.GetStateTraverser(metaData, new int[0], maxSuggestions);
		try
		{
			IEnumerable<IMatchResult> candidates = matchResultCandidate.GetCandidates(stateTraverser, thresholdTimer);
			foreach (MatchResult item in candidates)
			{
				double weightedScore = MultiWordCompletionProducer.GetWeightedScore(1.0, item.FinalStateValue);
				if (!(weightedScore < (double)scoreThreshold))
				{
					AddCandidateData(0, weightedScore, 0, item);
					list.Add((IMatchResult)(object)item);
				}
			}
			return list;
		}
		finally
		{
			((IDisposable)stateTraverser)?.Dispose();
		}
	}

	protected override bool GetCompletions(IDictionaryStateTraverser<int, string> traverser, IStringDistance metric, int inputLength, List<IMatchResult> fuzzyMatchCandidates, double startScore, int prefixLength, ref int maxSuggestions, int intermediateScore, bool lastItem)
	{
		int depth = traverser.Depth;
		int[] prefix = EncodingUtils.ToCodePointArray(traverser.TraversedPath);
		IDictionaryStateTraverser<int, string> val = ((depth == 0) ? traverser : dictionary.GetStateTraverser(metaData, prefix, maxSuggestions));
		try
		{
			MatchResultCandidate matchResultCandidate = new MatchResultCandidate(maxSuggestions);
			IEnumerable<IMatchResult> candidates = matchResultCandidate.GetCandidates(val, thresholdTimer);
			foreach (MatchResult item in candidates)
			{
				double weightedScore = MultiWordCompletionProducer.GetWeightedScore(startScore, item.FinalStateValue);
				if (!(weightedScore < (double)scoreThreshold))
				{
					AddCandidateData(inputLength, weightedScore, prefixLength, item);
					fuzzyMatchCandidates.Add((IMatchResult)(object)item);
				}
			}
		}
		finally
		{
			if (depth > 0)
			{
				traverser.Prune();
				((IDisposable)val).Dispose();
			}
		}
		return ((IEnumerator)traverser).MoveNext();
	}

	protected override bool StopGettingSingleSuggestions(List<IMatchResult> fuzzyMatchCandidates, int maxSuggestions, IDictionaryStateTraverser<int, string> traverser)
	{
		if (thresholdTimer.IsWithinThreshold)
		{
			if (fuzzyMatchCandidates.Count < maxSuggestions)
			{
				return false;
			}
			IMatchResult val = fuzzyMatchCandidates[fuzzyMatchCandidates.Count - 1];
			int num = StringDictionaryEscape.RetrieveDictionaryWeightFromAttributes(val.Attributes);
			return StringDictionaryEscape.RetrieveDictionaryWeight(traverser.Value) >= num;
		}
		return true;
	}

	protected override bool TraverserHasTransitions(IDictionaryStateTraverser<int, string> traverser)
	{
		return false;
	}

	protected override string TrimMultiWordPrefix(string candidate, out int matchOffset)
	{
		matchOffset = 0;
		return candidate;
	}

	protected override bool FoundMultiWordSpace(int currentChar)
	{
		return false;
	}

	private void AddCandidateData(int inputLength, double finalScore, int prefixLength, MatchResult candidate)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		candidate.Start = 0L;
		candidate.End = inputLength;
		candidate.Score = finalScore;
		candidate.ExactMatchPositions = ((prefixLength > 0) ? new List<MatchRange>
		{
			new MatchRange(0, prefixLength)
		} : Enumerable.Empty<MatchRange>());
		candidate.CompletionSourceType = base.CompletionSourceType;
		candidate.MatchType = (MatchType)2;
		candidate.SourceName = sourceName;
	}
}
