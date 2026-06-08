using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal class SharePointSearchRestApi : ISharePointSearchQueryExecutor
{
	private const string MeNotInPeopleIndexErrorCode = "1, Microsoft.Office.Server.Search.REST.SearchServiceException";

	private const int MaxHttpGetUrlLength = 1500;

	private readonly IHttpClient httpClient;

	private readonly IDelveApiContext apiContext;

	private readonly IPreviewUrlBuilder previewUrlBuilder;

	private string sharePointServerUrl;

	private VideoTemplates videoTemplates;

	private string SharePointServerUrl
	{
		get
		{
			if (string.IsNullOrEmpty(sharePointServerUrl))
			{
				sharePointServerUrl = apiContext.SharePointServerUrl.AbsoluteUri;
			}
			return sharePointServerUrl;
		}
	}

	public SharePointSearchRestApi(IDelveApiContext apiContext, IHttpClient httpClient, IPreviewUrlBuilder previewUrlBuilder)
	{
		this.apiContext = apiContext;
		this.httpClient = httpClient;
		this.previewUrlBuilder = previewUrlBuilder;
	}

	public Task<SharePointSearchResult> ExecuteQueryAsync(SharePointSearchQuery query)
	{
		Uri queryUrl = new Uri(SharePointServerUrl + "_api/search/query" + query.ToUrlString());
		if (queryUrl.AbsoluteUri.Length > 1500)
		{
			return ExecuteQueryPostAsync(query);
		}
		return ExecuteQueryAsyncCore(queryUrl, HttpMethod.Get, () => new HttpRequestMessage(HttpMethod.Get, queryUrl)
		{
			Headers = { { "Accept", "application/json;odata=verbose;charset=utf-8" } }
		}, query);
	}

	private Task<SharePointSearchResult> ExecuteQueryPostAsync(SharePointSearchQuery query)
	{
		Uri queryUrl = new Uri(SharePointServerUrl + "_api/search/postquery");
		string queryJson = query.ToJsonString();
		return ExecuteQueryAsyncCore(queryUrl, HttpMethod.Post, delegate
		{
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, queryUrl);
			httpRequestMessage.Headers.Add("Accept", "application/json;odata=verbose;charset=utf-8");
			httpRequestMessage.Content = new StringContent(queryJson);
			httpRequestMessage.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json;odata=verbose");
			return httpRequestMessage;
		}, query);
	}

	private async Task<SharePointSearchResult> ExecuteQueryAsyncCore(Uri requestUri, HttpMethod httpMethod, Func<HttpRequestMessage> requestMaker, SharePointSearchQuery query)
	{
		Guid originalCorrelationId = ULS.CorrelationGet();
		try
		{
			using HttpResponseMessage response = await BaseHttpClient.SendAsync(httpClient, requestUri, requestMaker, useDigestForm: false).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessStatusCode)
			{
				using (Stream stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false))
				{
					JsonSearchResult jsonSearchResult = stream.UnwrapResponseStream();
					jsonSearchResult.SetApiContext(apiContext);
					jsonSearchResult.AdditionalSelectProperties = query.AdditionalSelectProperties;
					jsonSearchResult.PreviewProvider = new DocumentPreviewProvider(previewUrlBuilder);
					jsonSearchResult.GetVideoTemplates = GetVideoTemplates;
					JsonRelevantResults resultsFromPrimaryQuery = jsonSearchResult.GetResultsFromPrimaryQuery();
					if (resultsFromPrimaryQuery != null)
					{
						jsonSearchResult.TotalResultCount = resultsFromPrimaryQuery.TotalRows;
						jsonSearchResult.ResultCount = ((resultsFromPrimaryQuery.Table != null && resultsFromPrimaryQuery.Table.Rows != null) ? resultsFromPrimaryQuery.Table.Rows.Length : 0);
					}
					return jsonSearchResult;
				}
			}
			if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
			{
				throw new MiddleTierBadRequestException(DelveApiErrorCode.AuthorizationHeadersMissingOrInvalid, "Failed to authorize with SPO");
			}
			string content = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
			if (JsonSearchResultUtils.TryParseErrorCodeAndMessageFromJsonError(content, out var errorCode, out var errorMessage))
			{
				if (response.StatusCode == HttpStatusCode.InternalServerError && errorCode == "1, Microsoft.Office.Server.Search.REST.SearchServiceException")
				{
					throw new MiddleTierMeNotInIndexException();
				}
				content = errorMessage;
			}
			MiddleTierException exception = CreateSearchException(requestUri, httpMethod, response, content);
			throw exception;
		}
		catch (MiddleTierException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
			originalCorrelationId = Guid.Empty;
			ULS.SendTraceTag(7123461u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Search failed with exception: {0}", ex2);
			MiddleTierException ex3 = CreateSearchException(requestUri, httpMethod, null, null, ex2.Message);
			throw ex3;
		}
		finally
		{
			if (originalCorrelationId != Guid.Empty)
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
			}
		}
	}

	private VideoTemplates GetVideoTemplates()
	{
		try
		{
			Task<VideoTemplates> videoTemplatesAsync = GetVideoTemplatesAsync();
			videoTemplatesAsync.Wait();
			return videoTemplatesAsync.Result;
		}
		catch (AggregateException ex)
		{
			throw ex.InnerException;
		}
	}

	private async Task<VideoTemplates> GetVideoTemplatesAsync()
	{
		if (videoTemplates == null)
		{
			videoTemplates = new VideoTemplates();
			using HttpRequestMessage request = new HttpRequestMessage(requestUri: SharePointServerUrl + "_api/VideoService.Discover", method: HttpMethod.Get);
			request.Headers.Add("Accept", "application/json");
			using HttpResponseMessage response = await httpClient.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessStatusCode)
			{
				string result = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
				videoTemplates = new VideoTemplates
				{
					PlayerUrl = ((object)((JToken)JObject.Parse(result)).SelectToken("PlayerUrlTemplate")).ToString(),
					ChannelUrl = ((object)((JToken)JObject.Parse(result)).SelectToken("ChannelUrlTemplate")).ToString()
				};
			}
		}
		return videoTemplates;
	}

	private static MiddleTierException CreateSearchException(Uri requestUri, HttpMethod httpMethod, HttpResponseMessage response = null, string content = null, string exceptionMessage = null)
	{
		string text = "Failed to execute search query.";
		if (!string.IsNullOrEmpty(exceptionMessage))
		{
			text = text + " Exception: " + exceptionMessage;
		}
		if (!string.IsNullOrEmpty(content))
		{
			text = text + " Server returned: " + content;
		}
		MiddleTierInternalServerErrorException ex = new MiddleTierInternalServerErrorException(DelveApiErrorCode.SearchFailed, text);
		ex.InnerRequestMethod = httpMethod;
		ex.InnerRequestUri = requestUri;
		ex.InnerRequestStatusCode = response?.StatusCode;
		return ex;
	}
}
