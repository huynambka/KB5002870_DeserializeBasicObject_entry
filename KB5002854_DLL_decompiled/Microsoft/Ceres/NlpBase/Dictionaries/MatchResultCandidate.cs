using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.NlpBase.Dictionaries.Util;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public class MatchResultCandidate : IMatchResultCandidate
{
	private readonly int maxSuggestions;

	private List<IMatchResult> matchResults;

	private IDictionaryStateTraverser<int, string> traverser;

	public MatchResultCandidate(int maxSuggestions)
	{
		this.maxSuggestions = maxSuggestions;
	}

	public IEnumerable<IMatchResult> GetCandidates(IDictionaryStateTraverser<int, string> traverser, IThresholdTimer thresholdTimer)
	{
		this.traverser = traverser;
		matchResults = new List<IMatchResult>();
		if (maxSuggestions == 0 || !thresholdTimer.IsWithinThreshold)
		{
			return matchResults;
		}
		while (((IEnumerator)this.traverser).MoveNext())
		{
			if (this.traverser.IsPreviousFinal && matchResults.Count == maxSuggestions)
			{
				int finalStateValue = matchResults.Last().FinalStateValue;
				if (finalStateValue < this.traverser.FastTraversableInfo)
				{
					if (this.traverser.Depth > 0)
					{
						this.traverser.Prune();
						continue;
					}
					return matchResults;
				}
			}
			if (this.traverser.IsFinal())
			{
				if (!thresholdTimer.IsWithinThreshold)
				{
					return matchResults;
				}
				int ftScore = StringDictionaryEscape.RetrieveDictionaryWeight(this.traverser.Value);
				if (!IsCurrentFinalStateFtScoreWorseThanWorstMatchResultFtScore(ftScore))
				{
					InsertMatch(ftScore);
				}
			}
		}
		return matchResults;
	}

	private bool IsCurrentFinalStateFtScoreWorseThanWorstMatchResultFtScore(int ftScore)
	{
		if (matchResults.Count != maxSuggestions)
		{
			return false;
		}
		int finalStateValue = matchResults.Last().FinalStateValue;
		return ftScore >= finalStateValue;
	}

	private bool InsertMatch(int ftScore)
	{
		int num = matchResults.FindIndex((IMatchResult m) => m.FinalStateValue > ftScore);
		if (num == -1)
		{
			if (matchResults.Count == maxSuggestions)
			{
				return false;
			}
			num = matchResults.Count;
		}
		IEnumerable<KeyValuePair<string, string>> attributes = StringDictionaryEscape.RetrieveSingleAttributes(traverser.Value);
		MatchResult item = new MatchResult(traverser.TraversedPath, attributes, ftScore);
		matchResults.Insert(num, (IMatchResult)(object)item);
		if (matchResults.Count > maxSuggestions)
		{
			matchResults.RemoveAt(matchResults.Count - 1);
		}
		return true;
	}
}
