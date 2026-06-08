using System;
using System.Net;
using System.Text;
using Microsoft.SharePoint.Flighting;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class SubstrateSearchSpoQueryRequest : AbstractSubstrateSearchRequest
{
	internal byte[] Content { get; private set; }

	internal SubstrateSearchSpoQueryRequest(SearchRequestConfig searchRequestConfig, JObject request)
		: base(searchRequestConfig)
	{
		Content = Encoding.UTF8.GetBytes(((object)request).ToString());
	}

	internal override HttpWebRequest CreateHttpWebRequest()
	{
		base.HttpWebRequest = base.CreateHttpWebRequestWithDefaultSettings(GetRemoteApiUrl());
		return base.HttpWebRequest;
	}

	internal override byte[] GetContentPayload()
	{
		return Content;
	}

	private Uri GetRemoteApiUrl()
	{
		string empty = string.Empty;
		empty = (KillSwitchControl.SubstrateSearchBypassEdge ? "https://outlook.office365.com/autosuggest/" : "https://substrate.office.com/autosuggest/");
		Guid correlationId = SearchRequestConfig.QueryProperties.CorrelationId;
		Uri baseUri = new Uri(empty);
		Uri result = new Uri(baseUri, $"api/v1/sharepoint/spoQuery?CorrelationId={correlationId}");
		if (FlightHelper.IsFeatureEnabled(SearchRequestConfig.VariantConfigurationSnapshot, ExpFeatureId.SubstrateSearchDebugLogging) && IsRequestDebugTracingEnabled(SearchRequestConfig.QueryProperties))
		{
			result = new Uri(baseUri, $"api/v1/sharepoint/spoQuery?CorrelationId={correlationId}&Debug=1");
		}
		return result;
	}
}
