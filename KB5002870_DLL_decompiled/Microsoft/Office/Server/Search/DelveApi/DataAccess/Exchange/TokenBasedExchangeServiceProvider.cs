using System;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;

internal class TokenBasedExchangeServiceProvider : IExchangeServiceProvider
{
	private const string EwsApiEndpoint = "EWS/Exchange.asmx";

	private readonly string ewsAccessToken;

	private readonly Uri exchangeServerUrl;

	string IExchangeServiceProvider.EwsApiEndpoint => "EWS/Exchange.asmx";

	public Uri ExchangeServerUrl => exchangeServerUrl;

	public TokenBasedExchangeServiceProvider(string ewsAccessToken, Uri exchangeServerUrl)
	{
		if (null == exchangeServerUrl)
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.EwsMissingServerUrl, "Unable to proceed. Missing Exchange server URL.");
		}
		if (string.IsNullOrEmpty(ewsAccessToken))
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.EwsAuthorizationError, "Unable to authorize with the Exchange server. Missing token.");
		}
		if (!Oauth.ValidateAccessToken(ewsAccessToken))
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.OAuthExpiredAccessToken, "Exchange: Access token has expired.");
		}
		this.ewsAccessToken = ewsAccessToken;
		this.exchangeServerUrl = exchangeServerUrl;
	}

	public ExchangeService GetExchangeService()
	{
		ExchangeService service = new ExchangeService();
		return ConfigureExchangeService(service);
	}

	private ExchangeService ConfigureExchangeService(ExchangeService service)
	{
		service.Url = new Uri(exchangeServerUrl, "EWS/Exchange.asmx");
		service.Credentials = new OAuthCredentials(ewsAccessToken);
		return service;
	}

	public IHttpClient CreateExchangeHttpClient(IDelveApiContext apiContext)
	{
		IHttpClient httpClient = new BaseHttpClient(apiContext, new LoggingHttpClientHandler());
		httpClient.SetAuthorizationToken(ewsAccessToken);
		return httpClient;
	}
}
