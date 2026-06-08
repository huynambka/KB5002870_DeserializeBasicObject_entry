using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal sealed class KeywordLookup
{
	private Dictionary<string, List<KeywordCondition>> lookupDictionary;

	public bool IsEmpty => lookupDictionary.Keys.Count == 0;

	public KeywordLookup()
	{
		lookupDictionary = new Dictionary<string, List<KeywordCondition>>();
	}

	public void Add(string keywordTerm, KeywordCondition condition)
	{
		DataVerification.ThrowIfNull((object)keywordTerm, "keywordTerm");
		DataVerification.ThrowIfNull((object)condition, "condition");
		List<KeywordCondition> value = null;
		if (lookupDictionary.TryGetValue(keywordTerm, out value))
		{
			value.Add(condition);
			return;
		}
		lookupDictionary.Add(keywordTerm, new List<KeywordCondition> { condition });
	}

	public void LookupCandidates(IEnumerable<QuerySegment> segments, Dictionary<Guid, PositionInQuery> outCandidates)
	{
		DataVerification.ThrowIfNull((object)segments, "segments");
		DataVerification.ThrowIfNull((object)outCandidates, "outCandidates");
		foreach (QuerySegment segment in segments)
		{
			if (lookupDictionary.TryGetValue(segment.Segment, out var value))
			{
				ImproveCandidates(segment, value, outCandidates);
			}
		}
	}

	private static void ImproveCandidates(QuerySegment segment, List<KeywordCondition> conditions, Dictionary<Guid, PositionInQuery> outCandidates)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeywordCondition condition in conditions)
		{
			if ((byte)(segment.Position.Where & ((QueryCondition)condition).MatchingOptions) == 0)
			{
				continue;
			}
			if (outCandidates.TryGetValue(((QueryCondition)condition).Id, out var value))
			{
				if (value.Length < segment.Position.Length)
				{
					outCandidates[((QueryCondition)condition).Id] = segment.Position;
				}
			}
			else
			{
				outCandidates.Add(((QueryCondition)condition).Id, segment.Position);
			}
		}
	}
}
