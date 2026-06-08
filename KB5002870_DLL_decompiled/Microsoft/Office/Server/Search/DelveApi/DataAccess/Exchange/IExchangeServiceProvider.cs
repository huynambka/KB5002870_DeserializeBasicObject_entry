using System;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;

internal interface IExchangeServiceProvider
{
	string EwsApiEndpoint { get; }

	Uri ExchangeServerUrl { get; }

	ExchangeService GetExchangeService();

	IHttpClient CreateExchangeHttpClient(IDelveApiContext apiContext);
}
