using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST;

internal sealed class ActivityTagSuggestionsDataSourceRest : IActivityTagSuggestionsDataSource
{
	private const string SharePointApiActivityTagSuggestionsTemplate = "_api/search/autocompletions?querytext='{0}'&sources='{1}'&numberofcompletions='{2}'";

	private readonly IHttpClient httpClient;

	private readonly IDelveApiContext apiContext;

	private string sharePointServerUrl;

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

	public ActivityTagSuggestionsDataSourceRest(IDelveApiContext apiContext, IHttpClient httpClient)
	{
		this.apiContext = apiContext;
		this.httpClient = httpClient;
	}

	public async Task<IList<ActivityTagSuggestion>> GetActivityTagSuggestions(string queryText, int limit, string sources)
	{
		Guid originalCorrelationId = ULS.CorrelationGet();
		string queryUrl = string.Concat(str1: string.Format(CultureInfo.InvariantCulture, "_api/search/autocompletions?querytext='{0}'&sources='{1}'&numberofcompletions='{2}'", new object[3] { queryText, sources, limit }), str0: SharePointServerUrl);
		try
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, queryUrl);
			try
			{
				request.Headers.Add("Accept", "application/json;odata=verbose;charset=utf-8");
				using HttpResponseMessage response = await httpClient.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false);
				string responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
				if (response.IsSuccessStatusCode)
				{
					return GetTagSuggestionFromSharepointResponse(responseText);
				}
				if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
				{
					throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.ActivityTagSuggestionsAuthorizationError, "Failed to execute activity tag suggestions query: unauthorized.");
				}
				throw CreateTagSuggestionException(request, response, responseText);
			}
			catch (Exception ex)
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
				originalCorrelationId = Guid.Empty;
				ULS.SendTraceTag(8402572u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Request for tags' suggestions failed with exception: {0}", ex);
				throw CreateTagSuggestionException(request, null, null, ex.Message);
			}
		}
		finally
		{
			if (originalCorrelationId != Guid.Empty)
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
			}
		}
	}

	private static IList<ActivityTagSuggestion> GetTagSuggestionFromSharepointResponse(string response)
	{
		IList<ActivityTagSuggestion> list = new List<ActivityTagSuggestion>();
		JsonResponseWrapper<ActivityTagSuggestionWrapper> jsonResponseWrapper = JsonConvert.DeserializeObject<JsonResponseWrapper<ActivityTagSuggestionWrapper>>(response);
		if (jsonResponseWrapper == null || jsonResponseWrapper.D == null || !jsonResponseWrapper.D.HasResults())
		{
			return list;
		}
		IEnumerable<Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult.Query> enumerable = jsonResponseWrapper.D.Suggestions.Queries.Results.Where((Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult.Query x) => x.HasMatch());
		foreach (Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult.Query item in enumerable)
		{
			foreach (ActivityTagSuggestion result in item.Matches.Results)
			{
				list.Add(result);
			}
		}
		return list;
	}

	private static MiddleTierException CreateTagSuggestionException(HttpRequestMessage request, HttpResponseMessage response = null, string content = null, string exceptionMessage = null)
	{
		string text = "Failed to execute tag suggestion query.";
		if (!string.IsNullOrEmpty(exceptionMessage))
		{
			text = text + " Exception: " + exceptionMessage;
		}
		if (!string.IsNullOrEmpty(content))
		{
			text = text + " Server returned: " + content;
		}
		MiddleTierInternalServerErrorException ex = new MiddleTierInternalServerErrorException(DelveApiErrorCode.ActivityTagSuggestionsFailed, text);
		ex.InnerRequestMethod = request.Method;
		ex.InnerRequestUri = request.RequestUri;
		ex.InnerRequestStatusCode = response?.StatusCode;
		return ex;
	}
}
