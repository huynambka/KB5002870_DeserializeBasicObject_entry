using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "SearchResult", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, SampleUrl = "{apiroot}/search/query", ServerTypeId = "{C160DFA4-233A-4C58-88D4-9123B0A3D05B}")]
internal sealed class SearchResult
{
	[ClientCallable]
	public int ElapsedTime { get; set; }

	[ClientCallable]
	public Dictionary<string, object> Properties { get; set; }

	[ClientCallable]
	public string SpellingSuggestion { get; set; }

	[ClientCallable]
	public List<Guid> TriggeredRules { get; set; }

	[ClientCallable]
	public QueryResult PrimaryQueryResult { get; set; }

	[ClientCallable]
	public IList<QueryResult> SecondaryQueryResults { get; set; }

	internal bool TryGetQueryResult(string queryId, out QueryResult result)
	{
		if (PrimaryQueryResult != null && PrimaryQueryResult.QueryId.Equals(queryId, StringComparison.OrdinalIgnoreCase))
		{
			result = PrimaryQueryResult;
			return true;
		}
		if (SecondaryQueryResults != null)
		{
			foreach (QueryResult secondaryQueryResult in SecondaryQueryResults)
			{
				if (secondaryQueryResult.QueryId.Equals(queryId, StringComparison.OrdinalIgnoreCase))
				{
					result = secondaryQueryResult;
					return true;
				}
			}
		}
		result = null;
		return false;
	}
}
