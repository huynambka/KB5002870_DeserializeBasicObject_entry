using System;
using System.Net;
using System.Text;
using Microsoft.SharePoint.Flighting;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class TenantShardSearchRequest : AbstractSubstrateSearchRequest
{
	internal byte[] Content { get; private set; }

	internal TenantShardSearchRequest(SearchRequestConfig searchRequestConfig)
		: base(searchRequestConfig)
	{
		Content = GenerateContentPayload();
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

	private byte[] GenerateContentPayload()
	{
		JObject val = TenantShardSearchQueryBuilder.Build(SearchRequestConfig);
		return Encoding.UTF8.GetBytes(((object)val).ToString());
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
