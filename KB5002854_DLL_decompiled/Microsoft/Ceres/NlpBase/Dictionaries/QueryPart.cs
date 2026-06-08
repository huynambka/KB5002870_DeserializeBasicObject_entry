using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public class QueryPart
{
	public long Start { get; set; }

	public long Length { get; set; }

	public string Query { get; set; }

	public List<IMatchResult> Matches { get; set; }

	public bool GenerateCompletions { get; set; }

	public CompletionSourceType SourceType { get; set; }

	public QueryPart()
		: this(0L, 0L, string.Empty, new List<IMatchResult>(), generateCompletions: false, (CompletionSourceType)479)
	{
	}

	public QueryPart(long start, long length, string query)
		: this(start, length, query, new List<IMatchResult>(), generateCompletions: false, (CompletionSourceType)479)
	{
	}

	public QueryPart(long start, long length, string query, IEnumerable<IMatchResult> matches, bool generateCompletions, CompletionSourceType sourceType)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Start = start;
		Length = length;
		Query = query;
		Matches = matches.ToList();
		GenerateCompletions = generateCompletions;
		SourceType = sourceType;
	}

	public void AddMatches(IEnumerable<IMatchResult> matches, CompletionSourceType sourceType)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		foreach (IMatchResult match in matches)
		{
			long num = Start + match.Start;
			long end = num + Length;
			Matches.Add((IMatchResult)(object)new MatchResult(num, end, match.MatchedItem, match.Score, match.Attributes, match.ExactMatchPositions, sourceType, match.MatchType, match.SourceName));
		}
	}

	public override string ToString()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		return string.Format(CultureInfo.InvariantCulture, "QueryPart(Start={0},Length={1},Query={2},GenerateCompletions={3},SourceType={4},Matches=[{5}])", Start, Length, Query, GenerateCompletions, SourceType, string.Join(";", Matches));
	}

	public override bool Equals(object obj)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!(obj is QueryPart queryPart))
		{
			return false;
		}
		if (Start == queryPart.Start && Length == queryPart.Length && SourceType == queryPart.SourceType && Query == queryPart.Query && GenerateCompletions == queryPart.GenerateCompletions)
		{
			return Matches.SequenceEqual(queryPart.Matches);
		}
		return false;
	}

	public override int GetHashCode()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected I4, but got Unknown
		int hashCode = Start.GetHashCode();
		hashCode = (hashCode * 397) ^ Length.GetHashCode();
		hashCode = (hashCode * 397) ^ ((Query != null) ? Query.GetHashCode() : 0);
		hashCode = (hashCode * 397) ^ ((Matches != null) ? Matches.GetHashCode() : 0);
		hashCode = (hashCode * 397) ^ GenerateCompletions.GetHashCode();
		return (hashCode * 397) ^ SourceType;
	}
}
