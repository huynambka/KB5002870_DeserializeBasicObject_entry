using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

internal class AadGraphHttpClient : BaseHttpClient
{
	public AadGraphHttpClient(IDelveApiContext apiContext)
		: base(apiContext)
	{
	}

	internal AadGraphHttpClient()
	{
	}

	internal AadGraphHttpClient(IDelveApiContext apiContext, HttpMessageHandler messageHandler)
		: base(apiContext, messageHandler)
	{
	}

	public override Task<Stream> SendAsync(string requestMethod, string url, string authenticationRealm, string jsonBody, int maxAttempts = 2)
	{
		HttpWebRequest httpWebRequest = GetHttpWebRequest(requestMethod, url, authenticationRealm, jsonBody);
		return SendAsync(httpWebRequest, maxAttempts);
	}

	public async Task<Stream> SendAsync(HttpWebRequest request, int maxAttempts = 2)
	{
		return (await SendAsyncReturnResponse(request, maxAttempts).ConfigureAwait(continueOnCapturedContext: false)).GetResponseStream();
	}

	public async Task<WebResponse> SendAsyncReturnResponse(HttpWebRequest request, int maxAttempts = 2)
	{
		string url = request.RequestUri.AbsoluteUri;
		int attempt = 0;
		int baselineDelayMs = 500;
		Random random = new Random();
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor("DelveApi-DelveEnabled-AzureADGetRequest", TaggingUtilities.ReserveTag(7444567u), TaggingUtilities.ReserveTag(7444568u), TaggingUtilities.ReserveTag(7444569u), (SPLogType)0);
		while (true)
		{
			int num;
			attempt = (num = attempt + 1);
			if (num > maxAttempts)
			{
				break;
			}
			try
			{
				Guid originalCorrelationId = ULS.CorrelationGet();
				WebResponse responseStream;
				try
				{
					responseStream = await request.GetResponseAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
				finally
				{
					ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
				}
				monitor.Success();
				return responseStream;
			}
			catch (Exception ex)
			{
				string logMessage;
				if (attempt == maxAttempts || !IsRetriableError(ex))
				{
					logMessage = string.Format(CultureInfo.InvariantCulture, "AadGraphHttpClient.SendAsync: Failed. Query to AAD Graph API failed. QueryURL: [{0}], Exception: msg[{1}] stackTrace=[{2}]", new object[3] { url, ex.Message, ex.StackTrace });
					ULS.SendTraceTag(7444572u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, logMessage);
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7444573u), logMessage);
					throw;
				}
				int num2 = baselineDelayMs + random.Next((int)((double)baselineDelayMs * 0.5), baselineDelayMs);
				logMessage = string.Format(CultureInfo.InvariantCulture, "AadGraphHttpClient.SendAsync: Failed, Retrying in {0}ms. Query to AAD Graph API failed. QueryURL: [{1}], Exception: msg[{2}] stackTrace=[{3}]", num2, url, ex.Message, ex.StackTrace);
				ULS.SendTraceTag(7444574u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, logMessage);
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7444575u), logMessage);
				Thread.Sleep(num2);
				baselineDelayMs *= 2;
			}
		}
		throw new InvalidOperationException("This should never be thrown.");
	}

	public static HttpWebRequest GetHttpWebRequest(string requestMethod, string url, string authenticationRealm, string jsonBody, SPReliabilityMonitor monitor = null)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		CodeToRunElevated val = null;
		Uri requestUri = new Uri(url);
		ULS.SendTraceTag(20788686u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AadGraphHttpClient Create WebRequest");
		string value = CreateSharePointMarkValue(requestUri, SPContext.Current, typeof(Exception), "unknown");
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUri);
		httpWebRequest.Headers.Add("X-SharePoint-Created-By", value);
		httpWebRequest.AutomaticDecompression = DecompressionMethods.None;
		httpWebRequest.AllowAutoRedirect = false;
		SPOAuth2BearerCredentials tenantCredentials = null;
		httpWebRequest.Method = requestMethod;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					tenantCredentials = SPOAuth2BearerCredentials.Create(SPIdentityContext.Current, (string)null, authenticationRealm);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			httpWebRequest.Credentials = (ICredentials)tenantCredentials;
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "GraphQuerySharePointOm.CallAadGraphApi: Failed. User info call to generate tenant S2S token failed. Exception:msg[{0}] stackTrace=[{1}]", new object[2] { ex.Message, ex.StackTrace });
			ULS.SendTraceTag(7444571u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, output);
			throw;
		}
		if (!string.IsNullOrEmpty(jsonBody))
		{
			using StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
			httpWebRequest.ContentType = "application/json";
			streamWriter.WriteLine(jsonBody);
			streamWriter.Close();
		}
		return httpWebRequest;
	}

	private static string CreateSharePointMarkValue(Uri requestUri, SPContext context, Type callingType, string callingInstanceTag)
	{
		SPMonitoredScope current = SPMonitoredScope.Current;
		string text = ((current != null) ? ("C" + current.Id.ToString()) : ("T" + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture)));
		SPSiteSubscription siteSubscription = context.SiteSubscription;
		if (siteSubscription != null)
		{
			SPSiteSubscriptionIdentifier id = siteSubscription.Id;
			if (id != (SPSiteSubscriptionIdentifier)null)
			{
				text = text + "/S" + id.Id.ToString();
			}
		}
		return text;
	}
}
