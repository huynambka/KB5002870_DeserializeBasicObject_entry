using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

internal class YammerSharePointHttpClient : BaseHttpClient
{
	private const string YammerAppPrincipalId = "00000005-0000-0ff1-ce00-000000000000";

	public YammerSharePointHttpClient(IDelveApiContext apiContext)
		: base(apiContext)
	{
	}

	public override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, bool followRedirects = true)
	{
		string sourceRealm = GetAuthenticationRealmForSiteSubscription(SPServiceContext.Current);
		HttpClientHandler httpClientHandler = new LoggingHttpClientHandler
		{
			AllowAutoRedirect = followRedirects,
			PreAuthenticate = true,
			Credentials = (ICredentials)SPOAuth2BearerCredentials.Create(SPIdentityContext.Current, "00000005-0000-0ff1-ce00-000000000000", sourceRealm)
		};
		using HttpClient client = new HttpClient(httpClientHandler);
		client.DefaultRequestHeaders.Add("Authorization", "Bearer");
		return await client.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static string GetAuthenticationRealmForSiteSubscription(SPServiceContext serviceContext)
	{
		string text = null;
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(serviceContext);
		if (settings == null)
		{
			throw new InvalidOperationException();
		}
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
