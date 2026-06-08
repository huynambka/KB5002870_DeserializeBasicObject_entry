using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public class QueryCompletion
{
	public struct CompletionFilterInfo
	{
		public DateTime Timestamp;
	}

	private const string ComponentName = "QueryCompletion";

	private readonly List<ICompletion> _completionSources = new List<ICompletion>();

	public QueryCompletion(IEnumerable<ICompletion> completionSources)
	{
		_completionSources.AddRange(completionSources);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
		{
			ULS.SendTraceTag(3678410u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "{0}: Initialized with {1} completion sources: {2}", new object[3]
			{
				"QueryCompletion",
				_completionSources.Count,
				string.Join(";", _completionSources)
			});
		}
	}

	public IEnumerable<ICompletionResult> GetCompletions(string query, int cursorPosition, IReadOnlyDictionary<string, string> metaData, int maxCompletions, CultureInfo culture, CompletionSession session, CompletionSourceType sourceTypes, CompletionFilterInfo? filterInfo = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<QueryPart> enumerable = ParseQuery(query, cursorPosition, culture, session, sourceTypes);
		foreach (QueryPart item in enumerable)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(3678411u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0}: Checking query part '<name>{1}</name>'", new object[2] { "QueryCompletion", item });
			}
			foreach (ICompletion completionSource in _completionSources)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(4794580u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0}: Checking completion source '{1}'", new object[2] { "QueryCompletion", completionSource });
				}
				if (filterInfo.HasValue && IsPersonalizedSource(completionSource.CompletionSourceType))
				{
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(4794581u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0}: Checking timestamp of personalized completion source {1}: {2} against filter: {3}", new object[4]
						{
							"QueryCompletion",
							completionSource,
							completionSource.CreationTime,
							filterInfo.Value.Timestamp
						});
					}
					if (filterInfo.Value.Timestamp > completionSource.CreationTime)
					{
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
						{
							ULS.SendTraceTag(4794582u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0}: Skipping filtered completion source {1}", new object[2] { "QueryCompletion", completionSource });
						}
						continue;
					}
				}
				if ((sourceTypes & item.SourceType & completionSource.CompletionSourceType) != 0)
				{
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(3678412u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0}: Getting completions from source {1}", new object[2] { "QueryCompletion", completionSource });
					}
					item.AddMatches(FilterItems(completionSource.GetCompletions(item.Query, cursorPosition, metaData, maxCompletions)), completionSource.CompletionSourceType);
				}
			}
		}
		List<ICompletionResult> list = FlattenQuery(query, cursorPosition, culture, enumerable).ToList();
		list.Sort(CompareQuerySuggestionsByScore);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(3678413u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0}: Merged results: {1}", new object[2]
			{
				"QueryCompletion",
				string.Join(";", list)
			});
		}
		return RemoveDuplicatesAndTrim(list, maxCompletions);
	}

	public IEnumerable<ICompletionResult> GetCompletions(string query, int cursorPosition, IReadOnlyDictionary<string, string> metaData, int maxCompletions, CultureInfo culture, CompletionSession session, CompletionFilterInfo? filterInfo = null)
	{
		return GetCompletions(query, cursorPosition, metaData, maxCompletions, culture, session, (CompletionSourceType)479, filterInfo);
	}

	public virtual IEnumerable<QueryPart> ParseQuery(string query, int cursorPosition, CultureInfo culture, CompletionSession session, CompletionSourceType sourceType)
	{
		if (query == null)
		{
			return Enumerable.Empty<QueryPart>();
		}
		List<QueryPart> list = new List<QueryPart>();
		list.Add(new QueryPart(0L, query.Length, query));
		return list;
	}

	public virtual IEnumerable<ICompletionResult> FlattenQuery(string query, int cursorPosition, CultureInfo culture, IEnumerable<QueryPart> queryParts)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		List<ICompletionResult> list = new List<ICompletionResult>();
		foreach (QueryPart queryPart in queryParts)
		{
			foreach (IMatchResult match in queryPart.Matches)
			{
				list.Add((ICompletionResult)(object)new CompletionResult(match.Alternation ? match.DisplayForm : match.MatchedItem, match.Score, match.CompletionSourceType, new List<IMatchResult> { match }));
			}
		}
		return list;
	}

	public CompletionSession CreateSession()
	{
		return new CompletionSession();
	}

	private int CompareQuerySuggestionsByScore(ICompletionResult a, ICompletionResult b)
	{
		if (a == null)
		{
			if (b != null)
			{
				return 1;
			}
			return 0;
		}
		if (b == null)
		{
			return -1;
		}
		return Math.Sign(b.Score - a.Score);
	}

	private static bool IsPersonalizedSource(CompletionSourceType sourceType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if ((sourceType & 2) == 0)
		{
			return (sourceType & 8) != 0;
		}
		return true;
	}

	internal static IEnumerable<IMatchResult> FilterItems(IEnumerable<IMatchResult> completions)
	{
		foreach (IMatchResult completion in completions)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(3678414u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "{0}: FilterItems: Checking: {1}", new object[2] { "QueryCompletion", completion });
			}
			if (completion.MatchedItem.IndexOf('"') < 0)
			{
				yield return completion;
			}
		}
	}

	internal static IEnumerable<ICompletionResult> RemoveDuplicatesAndTrim(IEnumerable<ICompletionResult> completions, int maxCompletions)
	{
		HashSet<string> seenItems = new HashSet<string>();
		int returnedItems = 0;
		foreach (ICompletionResult completion in completions)
		{
			if (returnedItems >= maxCompletions)
			{
				break;
			}
			string matchedString = completion.Query;
			if (!seenItems.Contains(matchedString))
			{
				seenItems.Add(matchedString);
				returnedItems++;
				yield return completion;
			}
			else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(3678415u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "{0}: RemoveDuplicatesAndTrim: Removing {1}", new object[2] { "QueryCompletion", completion });
			}
		}
	}
}
