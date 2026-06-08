namespace Microsoft.Office.Server.Search.Discovery.Internal;

internal interface IExchangeAdapter : IDiscoveryFederationAdapter, IAutodiscoveryAdapter, IExchangeTeamMailBoxAdapter, IExchangeSearchAdapter, IExchangeMailAdapter
{
	bool Deduplication { get; set; }

	string Language { get; set; }

	string SortBy { get; set; }

	int RowLimit { get; set; }

	int StartRow { get; set; }

	int Timeout { get; set; }

	string GetEWSEndPoint(string domain);
}
