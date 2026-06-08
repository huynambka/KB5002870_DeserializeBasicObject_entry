using System;
using System.Collections;
using System.Collections.Specialized;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Gateway;

internal abstract class AbstractSearchGateway : ISearchGateway, IDisposable
{
	protected NameValueCollection searchConfig;

	protected Hashtable mappings;

	internal AbstractSearchGateway(NameValueCollection searchConfig, Hashtable mappings)
	{
		this.searchConfig = searchConfig;
		this.mappings = mappings;
	}

	public SearchResult Search(SearchRequest request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		string userQuery = request.UserQuery;
		ULS.SendTraceTag(1684814183u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "AbstractSearchGateway::Search--Using query string {0} ", "<PII LogHelper.FormatLogString(queryString)>");
		SearchResult searchResult = null;
		try
		{
			searchResult = ExecuteSearch(request, userQuery);
			ULS.SendTraceTag(1684814184u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "AbstractSearchGateway::Search--Returning search result for query {0} ", "<PII LogHelper.FormatLogString(queryString)>");
			return searchResult;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731487851u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "AbstractSearchGateway::Search--Exception when searching for {0}. Ex: {1}", "<PII LogHelper.FormatLogString(queryString)>", ex.GetType());
			throw;
		}
	}

	internal abstract SearchResult ExecuteSearch(SearchRequest searchRequest, string queryString);

	public abstract void Dispose();
}
