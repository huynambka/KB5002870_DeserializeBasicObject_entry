using System;
using System.Net;
using System.Net.Http;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;

internal class S2sBasedExchangeServiceProvider : IExchangeServiceProvider
{
	private const string EwsApiEndpoint = "EWS/Exchange.asmx";

	private readonly Uri exchangeServerUrl;

	string IExchangeServiceProvider.EwsApiEndpoint => "EWS/Exchange.asmx";

	public Uri ExchangeServerUrl => exchangeServerUrl;

	public S2sBasedExchangeServiceProvider(Uri exchangeServerUrl)
	{
		if (null == exchangeServerUrl)
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.EwsMissingServerUrl, "Unable to proceed. Missing Exchange server URL.");
		}
		this.exchangeServerUrl = exchangeServerUrl;
	}

	public ExchangeService GetExchangeService()
	{
		SPOAuth2BearerCredentials spoAuth2BearerCredentials = GetSpoAuth2BearerCredentials();
		ExchangeService exchangeService = new ExchangeService(TimeZoneInfo.Utc);
		exchangeService.Url = new Uri(exchangeServerUrl, "EWS/Exchange.asmx");
		exchangeService.UserAgent = $"SharePoint/{SPFarm.Local.BuildVersion.ToString()}";
		exchangeService.Credentials = new OAuthCredentials((ICredentials)spoAuth2BearerCredentials);
		ExchangeService exchangeService2 = exchangeService;
		exchangeService2.HttpHeaders.Add(HttpRequestHeader.Authorization.ToString(), "Bearer");
		return exchangeService2;
	}

	private static SPOAuth2BearerCredentials GetSpoAuth2BearerCredentials()
	{
		string authenticationRealmForSiteSubscription = GetAuthenticationRealmForSiteSubscription(SPServiceContext.Current);
		return SPOAuth2BearerCredentials.Create(SPIdentityContext.Current, (string)null, authenticationRealmForSiteSubscription);
	}

	public IHttpClient CreateExchangeHttpClient(IDelveApiContext apiContext)
	{
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.Credentials = (ICredentials)GetSpoAuth2BearerCredentials();
		HttpClientHandler handler = httpClientHandler;
		BaseHttpClient baseHttpClient = new BaseHttpClient(handler);
		baseHttpClient.EnableS2sAuthentication();
		return baseHttpClient;
	}

	private static string GetAuthenticationRealmForSiteSubscription(SPServiceContext serviceContext)
	{
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(serviceContext);
		if (settings == null)
		{
			throw new InvalidOperationException();
		}
		string text = default(string);
		settings.TryGetAdminProperty("MS.SP.AuthRealm", ref text);
		if (string.IsNullOrEmpty(text))
		{
			text = ((object)serviceContext.SiteSubscriptionId).ToString();
		}
		if (string.IsNullOrEmpty(text))
		{
			text = ((SPPersistedObject)SPFarm.Local).Id.ToString();
		}
		return text;
	}
}
