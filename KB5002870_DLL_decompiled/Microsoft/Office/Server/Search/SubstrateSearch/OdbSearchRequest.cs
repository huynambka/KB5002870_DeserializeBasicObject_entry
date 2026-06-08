using System;
using System.Net;
using System.Text;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Flighting;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class OdbSearchRequest : AbstractSubstrateSearchRequest
{
	private const string ApiUrl = "https://substrate.office.com/autosuggest/";

	private readonly bool isWarmUp;

	internal byte[] Content { get; private set; }

	public OdbSearchRequest(SearchRequestConfig searchRequestConfig)
		: base(searchRequestConfig)
	{
		isWarmUp = IsOneDriveWebWarmup(searchRequestConfig.QueryProperties as KeywordQueryProperties);
		Content = (isWarmUp ? new byte[0] : GenerateContentPayload());
	}

	internal static bool IsOneDriveWebWarmup(KeywordQueryProperties properties)
	{
		if (KillSwitchControl.SubstrateSearchOdbWarmUp || properties == null)
		{
			return false;
		}
		properties.TryGetValue("ClientFunction", out var value);
		if (value is string b && string.Equals("*", properties.QueryText, StringComparison.Ordinal) && string.Equals("OneDriveWeb", properties.ClientType, StringComparison.Ordinal) && string.Equals("QueryBoxSkyDrive", b, StringComparison.Ordinal))
		{
			return properties.RowLimit == 6;
		}
		return false;
	}

	internal override HttpWebRequest CreateHttpWebRequest()
	{
		base.HttpWebRequest = CreateHttpWebRequestWithDefaultSettings(GetRemoteApiUrl());
		if (isWarmUp)
		{
			base.HttpWebRequest.Method = "GET";
		}
		return base.HttpWebRequest;
	}

	internal override byte[] GetContentPayload()
	{
		return Content;
	}

	private byte[] GenerateContentPayload()
	{
		JObject val = SubstrateSearchQueryBuilder.Build(SearchRequestConfig);
		return Encoding.UTF8.GetBytes(((object)val).ToString());
	}

	private Uri GetRemoteApiUrl()
	{
		Uri baseUrl = new Uri("https://substrate.office.com/autosuggest/");
		if (isWarmUp)
		{
			return GetWarmUpApiUrl(baseUrl);
		}
		return GetQueryApiUrl(baseUrl);
	}

	private Uri GetWarmUpApiUrl(Uri baseUrl)
	{
		string pathAndQuery = "api/v1/init?query=*&scenario=OnedriveWeb";
		return GetApiUrl(baseUrl, pathAndQuery);
	}

	private Uri GetQueryApiUrl(Uri baseUrl)
	{
		string pathAndQuery = "api/v1/query?";
		return GetApiUrl(baseUrl, pathAndQuery);
	}

	private Uri GetApiUrl(Uri baseUrl, string pathAndQuery)
	{
		if (FlightHelper.IsFeatureEnabled(SearchRequestConfig.VariantConfigurationSnapshot, ExpFeatureId.SubstrateSearchRestFlight, SearchRequestConfig))
		{
			pathAndQuery += "&setflight=SearchRestFlight";
		}
		if (FlightHelper.IsFeatureEnabled(SearchRequestConfig.VariantConfigurationSnapshot, ExpFeatureId.SubstrateSearchDebugLogging, SearchRequestConfig) && (RestHelper.GetQueryBoolPropertyValue(SearchRequestConfig.QueryProperties, "RequestDebugTracing") ?? false))
		{
			pathAndQuery += "&Debug=1)";
		}
		return new Uri(baseUrl, pathAndQuery);
	}
}
