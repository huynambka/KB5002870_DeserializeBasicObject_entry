using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals.Model;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Signals;

internal sealed class SignalStoreRestApi : ISignalStore
{
	private readonly IHttpClient httpClient;

	private readonly string sharePointServerUrl;

	public SignalStoreRestApi(IDelveApiContext apiContext, IHttpClient httpClient)
	{
		this.httpClient = httpClient;
		sharePointServerUrl = apiContext.SharePointServerUrl.AbsoluteUri;
	}

	public async Task<bool> PostSignalsAsync(Signal[] signals)
	{
		Guid originalCorrelationId = ULS.CorrelationGet();
		Uri queryUrl = new Uri(sharePointServerUrl + "_api/signalstore/signals");
		SignalCollection signalCollection = new SignalCollection { signals };
		string signalJson = signalCollection.ToString();
		try
		{
			using HttpResponseMessage response = await BaseHttpClient.SendAsync(httpClient, queryUrl, delegate
			{
				HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, queryUrl);
				httpRequestMessage.Headers.Add("Accept", "application/json;odata=verbose;charset=utf-8");
				httpRequestMessage.Content = new StringContent(signalJson);
				httpRequestMessage.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json;odata=verbose");
				return httpRequestMessage;
			}).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessStatusCode)
			{
				return true;
			}
			if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
			{
				throw new MiddleTierBadRequestException(DelveApiErrorCode.AuthorizationHeadersMissingOrInvalid, "Failed to authorize with SPO");
			}
			string content = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
			ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
			originalCorrelationId = Guid.Empty;
			ULS.SendTraceTag(7201048u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Signal post failed with response code {0}. Response received: {1}.", response.StatusCode, content);
			string message = string.Format(CultureInfo.InvariantCulture, "Signal post failed with response code {0}.", new object[1] { response.StatusCode });
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.SignalStorePostFailed, message);
		}
		finally
		{
			if (originalCorrelationId != Guid.Empty)
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
			}
		}
	}
}
