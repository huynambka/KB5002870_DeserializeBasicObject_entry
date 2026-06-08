namespace Microsoft.Office.Server.Search.Discovery.Internal;

internal interface IExchangeTeamMailBoxAdapter
{
	bool OpenTeamMailBox(string teamMailBoxId, string webUrl, ExchangeSettings exchangeSettings);

	bool CloseTeamMailBox(string teamMailBoxId, string webUrl, ExchangeSettings exchangeSettings);

	bool DeleteTeamMailBox(string teamMailBoxId, string webUrl, ExchangeSettings exchangeSettings);
}
