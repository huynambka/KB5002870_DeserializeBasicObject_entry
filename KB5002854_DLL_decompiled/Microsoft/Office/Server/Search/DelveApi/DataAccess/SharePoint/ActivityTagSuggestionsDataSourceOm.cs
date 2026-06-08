using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal sealed class ActivityTagSuggestionsDataSourceOm : IActivityTagSuggestionsDataSource
{
	private readonly SearchServiceApplicationProxy ssaProxy;

	private readonly SPContext spContext;

	public ActivityTagSuggestionsDataSourceOm(IDelveApiContext delveApiContext)
	{
		ssaProxy = GetSearchServiceApplicationProxy();
		spContext = ((DelveApiContext)delveApiContext).SPContext;
	}

	public Task<IList<ActivityTagSuggestion>> GetActivityTagSuggestions(string queryText, int limit, string sources)
	{
		KeywordQuery keywordQuery = new KeywordQuery(spContext.Web);
		keywordQuery.QueryText = queryText;
		keywordQuery.QueryProxy = ssaProxy;
		QueryAutoCompletionResults queryCompletions = keywordQuery.GetQueryCompletions(limit, sources, -1);
		IList<ActivityTagSuggestion> list = new List<ActivityTagSuggestion>();
		foreach (QueryAutoCompletion query in queryCompletions.Queries)
		{
			foreach (QueryAutoCompletionMatch match in query.Matches)
			{
				list.Add(new ActivityTagSuggestion
				{
					Key = match.Key,
					Length = match.Length,
					Score = match.Score,
					Start = match.Start,
					Value = match.Value
				});
			}
		}
		return Task.FromResult(list);
	}

	private SearchServiceApplicationProxy GetSearchServiceApplicationProxy()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-Dependency-ActivityTagSuggestionsOm-SearchServiceProxy", TaggingUtilities.ReserveTag(17904834u), TaggingUtilities.ReserveTag(17904835u), TaggingUtilities.ReserveTag(17904836u), (SPLogType)0);
		SPServiceContext current = SPServiceContext.Current;
		if (current == (SPServiceContext)null)
		{
			string message = "SPServiceContext is null";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17904837u), message);
			throw new InvalidOperationException(message);
		}
		SearchServiceApplicationProxy result = SearchServiceApplicationProxy.GetProxy(current) as SearchServiceApplicationProxy;
		sPReliabilityMonitor.Success();
		return result;
	}
}
