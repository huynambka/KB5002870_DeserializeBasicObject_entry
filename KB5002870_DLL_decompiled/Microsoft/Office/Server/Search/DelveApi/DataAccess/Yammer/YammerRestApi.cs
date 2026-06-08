using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Yammer;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Yammer;

internal class YammerRestApi : IYammerExecutor
{
	private readonly IDelveApiContext delveApiContext;

	private readonly IHttpClient httpClient;

	public YammerRestApi(IDelveApiContext delveApiContext, IHttpClient httpClient)
	{
		this.delveApiContext = delveApiContext;
		this.httpClient = httpClient;
	}

	public async Task<YammerCommentCountResponse> GetYammerCommentCountsAsync(IList<string> urls)
	{
		if (urls == null || urls.Count == 0)
		{
			ULS.SendTraceTag(7473355u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "No input data for fetching Yammer counts");
			return new YammerCommentCountResponse();
		}
		return await SendYammerPostRequest(new Uri(string.Concat(delveApiContext.YammerApiUrl, "api/v1/count_messages_by_ogos")), JsonConvert.SerializeObject((object)new Dictionary<string, string[]> { 
		{
			"urls",
			urls.ToArray()
		} }), (Func<string, YammerCommentCountResponse>)JsonConvert.DeserializeObject<YammerCommentCountResponse>);
	}

	private Task<T> SendYammerPostRequest<T>(Uri endpoint, string body, Func<string, T> responseDeserializer)
	{
		return SendYammerRequest(endpoint, HttpMethod.Post, body, responseDeserializer);
	}

	private async Task<T> SendYammerRequest<T>(Uri endpoint, HttpMethod method, string body, Func<string, T> responseDeserializer)
	{
		Guid originalCorrelationId = ULS.CorrelationGet();
		try
		{
			using HttpRequestMessage request = new HttpRequestMessage(method, endpoint);
			if (!string.IsNullOrEmpty(body))
			{
				request.Content = new StringContent(body);
				request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
			}
			ULS.SendTraceTag(7473356u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Sending request to Yammer");
			using HttpResponseMessage response = await httpClient.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessStatusCode)
			{
				T r = responseDeserializer(await response.Content.ReadAsStringAsync());
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
				originalCorrelationId = Guid.Empty;
				ULS.SendTraceTag(7473357u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Yammer request ended successfully");
				return r;
			}
			if (response.StatusCode == HttpStatusCode.Unauthorized)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Remote request '{0}' failed due to wrong SSO.", new object[1] { "GetYammerCommentCounts" });
				ULS.SendTraceTag(20235550u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "GetYammerCommentCountsAsync.Unauthorized");
				MiddleTierInternalServerErrorException ex = new MiddleTierInternalServerErrorException(DelveApiErrorCode.YammerUnauthorizedError, true, message);
				ex.InnerRequestStatusCode = response.StatusCode;
				ex.InnerRequestUri = endpoint;
				ex.InnerRequestMethod = method;
				throw ex;
			}
			throw new MiddleTierBadRequestException(DelveApiErrorCode.YammerApiError, "Protocol error")
			{
				InnerRequestUri = endpoint,
				InnerRequestMethod = method
			};
		}
		catch (MiddleTierException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			if (originalCorrelationId != Guid.Empty)
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
				originalCorrelationId = Guid.Empty;
			}
			ULS.SendTraceTag(7473358u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Unexpected, "Yammer request failed: " + ex3.Message);
			MiddleTierInternalServerErrorException ex4 = new MiddleTierInternalServerErrorException(DelveApiErrorCode.YammerApiError, "Yammer request failed: " + ex3.GetType().ToString() + " - " + ex3.Message + ((ex3.InnerException != null) ? (" - " + ex3.InnerException.Message) : ""));
			ex4.InnerRequestUri = endpoint;
			ex4.InnerRequestMethod = method;
			throw ex4;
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
