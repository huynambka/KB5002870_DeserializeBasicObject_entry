using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Web;

namespace Microsoft.Office.Web.Common.BingApi;

public abstract class ABingApiRequest : AServerToServerRequest<IBingApiResponse>
{
	private const string AppIdParameterName = "appid";

	private const string MarketParameterName = "mkt";

	private const string ModeParameterName = "mode";

	private readonly string _baseEndpointUrlSettingName;

	private string _endpointUrl;

	private string _market;

	private string _mode;

	public string Market
	{
		get
		{
			return _market;
		}
		set
		{
			_market = value;
			UpdateEndpointUrl();
		}
	}

	public string Mode
	{
		get
		{
			return _mode;
		}
		set
		{
			_mode = value;
			UpdateEndpointUrl();
		}
	}

	protected override LogCategory LogCategory => (LogCategory)783;

	protected override HttpRequestCaller HttpRequestCaller => HttpRequestCaller.BingApi;

	protected override string UserAgent => "MSWAC";

	protected override string HttpMethod => "POST";

	protected override string ContentType => "application/x-www-form-urlencoded";

	protected override int ResponseLength => -1;

	protected override int RequestTimeoutInMs => checked(Config.GetValue("BingApiTimeOutInSeconds", 10) * 1000);

	protected override string EndpointUrl => _endpointUrl;

	protected ABingApiRequest(string baseEndpointUrlSettingName)
		: base((Func<IWireSerializer>)PostFormSerializer.BuildSerializer)
	{
		_baseEndpointUrlSettingName = baseEndpointUrlSettingName;
		UpdateEndpointUrl();
	}

	protected override IBingApiResponse ParseResponse(HttpRequestAsyncResult httpRequestResult, Stream responseStream)
	{
		bool wasSuccessful = httpRequestResult != null && httpRequestResult.StatusCode == HttpStatusCode.OK;
		string responseText = null;
		if (httpRequestResult != null && responseStream != null)
		{
			if (responseStream.CanSeek)
			{
				responseStream.Seek(0L, SeekOrigin.Begin);
			}
			using StreamReader streamReader = new StreamReader(responseStream);
			responseText = streamReader.ReadToEnd();
		}
		return new BingApiResponse(wasSuccessful, httpRequestResult.StatusCode, responseText);
	}

	protected override IBingApiResponse CreateFailureResponse()
	{
		return new BingApiResponse(wasSuccessful: false, HttpStatusCode.ServiceUnavailable, null);
	}

	private void UpdateEndpointUrl()
	{
		_endpointUrl = BuildEndpointUrl(_baseEndpointUrlSettingName);
	}

	private string BuildEndpointUrl(string baseEndpointUrlSettingName)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		string value = Config.GetValue(baseEndpointUrlSettingName, string.Empty);
		if (string.IsNullOrEmpty(value) || !TryCreateUriBuilder(value, out var uriBuilder))
		{
			Log.TraceTag(6350272u, LogCategory, Log.Level.Info, LogMessage("Couldn't create endpoint url [BaseUrlSettingName:{0}] [BaseUrl:{1}]", baseEndpointUrlSettingName, value));
			return string.Empty;
		}
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
		string clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("BingApiAppId", string.Empty);
		nameValueCollection.Add("appid", clusterSpecificValueWithFallback);
		if (!string.IsNullOrEmpty(Mode))
		{
			nameValueCollection.Add("mode", Mode);
		}
		if (!string.IsNullOrEmpty(Market))
		{
			nameValueCollection.Add("mkt", Market);
		}
		uriBuilder.Query = nameValueCollection.ToString();
		return uriBuilder.ToString();
	}

	private bool TryCreateUriBuilder(string uri, out UriBuilder uriBuilder)
	{
		try
		{
			uriBuilder = new UriBuilder(uri);
			return true;
		}
		catch (Exception)
		{
			uriBuilder = null;
			return false;
		}
	}
}
