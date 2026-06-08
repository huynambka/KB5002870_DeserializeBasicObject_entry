using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public class MatchResult : IMatchResult, IEqualityComparer<IMatchResult>
{
	private const string DisplayFormAttributeName = "DisplayForm";

	private static readonly IReadOnlyDictionary<string, string> emptyDictionary = new Dictionary<string, string>();

	private int hashCode;

	public long Start { get; set; }

	public long End { get; set; }

	public string MatchedItem { get; private set; }

	public double Score { get; set; }

	public CompletionSourceType CompletionSourceType { get; set; }

	public MatchType MatchType { get; set; }

	public bool Alternation { get; set; }

	public IEnumerable<MatchRange> ExactMatchPositions { get; set; }

	public IReadOnlyDictionary<string, string> Attributes { get; private set; }

	public string DisplayForm
	{
		get
		{
			if (Attributes.TryGetValue("DisplayForm", out var value))
			{
				return value;
			}
			return null;
		}
	}

	public string SourceName { get; set; }

	public int FinalStateValue { get; set; }

	internal MatchResult()
	{
	}

	internal MatchResult(string matchedItem)
	{
		MatchedItem = matchedItem ?? string.Empty;
		Attributes = emptyDictionary;
		ExactMatchPositions = Enumerable.Empty<MatchRange>();
		MatchType = (MatchType)2;
	}

	internal MatchResult(string matchedItem, int finalStateValue)
		: this(matchedItem)
	{
		FinalStateValue = finalStateValue;
	}

	internal MatchResult(string matchedItem, IEnumerable<KeyValuePair<string, string>> attributes, int fastTraversalScore)
		: this(matchedItem, fastTraversalScore)
	{
		Attributes = ((attributes != null) ? attributes.ToDictionary((KeyValuePair<string, string> x) => x.Key, (KeyValuePair<string, string> x) => x.Value) : emptyDictionary);
	}

	internal MatchResult(long start, long end, string matchedItem, double score, IEnumerable<KeyValuePair<string, string>> attributes)
		: this(start, end, matchedItem, score, attributes, null, (CompletionSourceType)479, (MatchType)2, string.Empty)
	{
	}

	internal MatchResult(long start, long end, string matchedItem, double score, IEnumerable<KeyValuePair<string, string>> attributes, IEnumerable<MatchRange> exactMatchPositions, CompletionSourceType completionSourceType, MatchType matchType)
		: this(start, end, matchedItem, score, attributes, exactMatchPositions, completionSourceType, matchType, string.Empty)
	{
	}//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	//IL_000c: Unknown result type (might be due to invalid IL or missing references)


	public MatchResult(long start, long end, string matchedItem, double score, IEnumerable<KeyValuePair<string, string>> attributes, IEnumerable<MatchRange> exactMatchPositions, CompletionSourceType completionSourceType, MatchType matchType, string sourceName)
		: this()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Start = start;
		End = end;
		Attributes = ((attributes != null) ? attributes.ToDictionary((KeyValuePair<string, string> x) => x.Key, (KeyValuePair<string, string> x) => x.Value) : emptyDictionary);
		MatchedItem = matchedItem ?? string.Empty;
		Score = score;
		ExactMatchPositions = exactMatchPositions ?? Enumerable.Empty<MatchRange>();
		CompletionSourceType = completionSourceType;
		MatchType = matchType;
		SourceName = sourceName;
		hashCode = -1;
	}

	public override int GetHashCode()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (hashCode == -1)
		{
			hashCode = (int)(Score * 100.0) ^ MatchedItem.GetHashCode() ^ (int)Start ^ (int)End ^ ((object)MatchType).GetHashCode() ^ Alternation.GetHashCode() ^ Attributes.Aggregate(0, (int current, KeyValuePair<string, string> o) => current ^ (o.Key.GetHashCode() ^ o.Value.GetHashCode())) ^ ExactMatchPositions.Aggregate(0, (int current, MatchRange o) => current ^ (((MatchRange)(ref o)).Start ^ ((MatchRange)(ref o)).Length));
		}
		return hashCode;
	}

	public bool Equals(IMatchResult other)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (other == null)
		{
			return false;
		}
		if (Start == other.Start && End == other.End && Math.Abs(Score - other.Score) < 1E-06 && Alternation == other.Alternation && MatchType == other.MatchType && MatchedItem.Equals(other.MatchedItem) && GetHashCode() == other.GetHashCode() && EqualUtils.EnumerableEquals((IEnumerable)Attributes, (IEnumerable)other.Attributes))
		{
			return EqualUtils.EnumerableEquals((IEnumerable)ExactMatchPositions, (IEnumerable)other.ExactMatchPositions);
		}
		return false;
	}

	public override string ToString()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		return string.Format(CultureInfo.InvariantCulture, "MatchResult(CompletionSourceType={0},Start={1},End={2},Attributes=({3}),ExactMatchPositions=({4}),MatchedItem={5},Score={6},Alternation={7},MatchType={8},SourceName={9})", CompletionSourceType, Start, End, string.Join(";", Attributes), (ExactMatchPositions != null) ? string.Join(";", ExactMatchPositions) : "<NULL>", MatchedItem, Score, Alternation, MatchType, SourceName);
	}

	public bool Equals(IMatchResult x, IMatchResult y)
	{
		if (x == null)
		{
			return y == null;
		}
		return x.Equals(y);
	}

	public int GetHashCode(IMatchResult obj)
	{
		if (obj != null)
		{
			return obj.GetHashCode();
		}
		return 0;
	}
}
