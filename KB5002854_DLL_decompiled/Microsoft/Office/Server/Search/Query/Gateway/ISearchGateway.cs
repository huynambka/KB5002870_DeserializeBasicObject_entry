using System;

namespace Microsoft.Office.Server.Search.Query.Gateway;

internal interface ISearchGateway : IDisposable
{
	SearchResult Search(SearchRequest SearchRequest);
}
