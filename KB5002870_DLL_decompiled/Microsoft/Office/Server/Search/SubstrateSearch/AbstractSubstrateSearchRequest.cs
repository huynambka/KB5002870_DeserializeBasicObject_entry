using System;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal abstract class AbstractSubstrateSearchRequest
{
	private const string DefaultContentType = "application/json";

	private const string DefaultCompression = "gzip";

	private const int DefaultRequestTimeout = 30000;

	private const string DefaultMethod = "POST";

	private const string RequestDebugTracingPropertyName = "RequestDebugTracing";

	protected readonly SearchRequestConfig SearchRequestConfig;

	private static readonly LogContext LogContext = new LogContext("AbstractSubstrateSearchRequest");

	protected HttpWebRequest HttpWebRequest { get; set; }

	internal AbstractSubstrateSearchRequest(SearchRequestConfig searchRequestConfig)
	{
		SearchRequestConfig = searchRequestConfig;
	}

	internal abstract HttpWebRequest CreateHttpWebRequest();

	internal abstract byte[] GetContentPayload();

	internal virtual HttpWebRequest CreateHttpWebRequestWithDefaultSettings(Uri uri)
	{
		HttpWebRequest httpWebRequest = CreateBaseHttpWebRequest(uri);
		SetDefaultWebRequestSettings(httpWebRequest);
		LogServicePointConfiguration(httpWebRequest);
		return httpWebRequest;
	}

	protected void SetDefaultWebRequestSettings(HttpWebRequest httpWebRequest)
	{
		httpWebRequest.Method = "POST";
		httpWebRequest.Timeout = 30000;
		httpWebRequest.ContentType = "application/json";
		httpWebRequest.AllowAutoRedirect = false;
		httpWebRequest.ConnectionGroupName = "Substrate_3SApiQuery";
		httpWebRequest.Proxy = null;
		httpWebRequest.ServicePoint.MaxIdleTime = 30000;
		httpWebRequest.ServicePoint.ConnectionLeaseTimeout = 60000;
		if (!KillSwitchControl.SubstrateSearchSetTcpKeepAlives)
		{
			httpWebRequest.ServicePoint.SetTcpKeepAlive(enabled: true, 1000, 2000);
		}
		httpWebRequest.ServicePoint.Expect100Continue = false;
		httpWebRequest.ServicePoint.UseNagleAlgorithm = false;
		httpWebRequest.Headers.Add("Accept-Encoding", "gzip");
		httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip;
		if (!KillSwitchControl.SubstrateSearchXAnchorMailbox && !FlightHelper.IsTestEnvironment())
		{
			httpWebRequest.Headers.Add("X-AnchorMailbox", IdentityHelper.GetUserPrincipalName());
		}
		if (!FlightHelper.IsFeatureEnabled(SearchRequestConfig.VariantConfigurationSnapshot, ExpFeatureId.SubstrateSearchBypassIpv6))
		{
			return;
		}
		ULS.SendTraceTag(25190411u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Enabling IPv6 bypass via BindIPEndPointDelegate");
		httpWebRequest.ServicePoint.BindIPEndPointDelegate = delegate(ServicePoint servicePoint, IPEndPoint remoteEndPoint, int retryCount)
		{
			if (remoteEndPoint.AddressFamily == AddressFamily.InterNetwork)
			{
				return new IPEndPoint(IPAddress.Any, 0);
			}
			throw new InvalidOperationException("ipv6");
		};
	}

	protected bool IsRequestDebugTracingEnabled(QueryProperties properties)
	{
		bool? queryBoolPropertyValue = RestHelper.GetQueryBoolPropertyValue(properties, "RequestDebugTracing");
		if (queryBoolPropertyValue.HasValue)
		{
			return queryBoolPropertyValue.Value;
		}
		return false;
	}

	private HttpWebRequest CreateBaseHttpWebRequest(Uri uri)
	{
		UriBuilder uriBuilder = new UriBuilder(uri);
		if (!(WebRequest.Create(uriBuilder.Uri) is HttpWebRequest result))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "The WebRequest to {0} is not a HttpWebRequest", new object[1] { uri });
			throw new InvalidOperationException(message);
		}
		return result;
	}

	private void LogServicePointConfiguration(HttpWebRequest httpWebRequest)
	{
		ServicePoint servicePoint = httpWebRequest.ServicePoint;
		ULS.SendTraceTag(25041035u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Uri=<name>{0}</name> ConnectionLimit={1} CurrentConnections={2} Expect100Continue={3}, IdleSince={4},MaxIdleTime={5} ConnectionLeaseTimeout={6} UseNagleAlgorithm={7}, ServicePointManager.DefaultConnectionLimit={8},ServicePointManager.DnsRefreshTimeout={9}, ServicePointManager.EnableDnsRoundRobin={10}, ServicePointManager.Expect100Continue={11},ServicePointManager.MaxServicePointIdleTime={12}, ServicePointManager.MaxServicePoints={13}, ServicePointManager.UseNagleAlgorithm={14},Hash:{15}, HttpKeepAlive:{16}, HttpPipelined:{17}", servicePoint.Address.OriginalString, servicePoint.ConnectionLimit, servicePoint.CurrentConnections, servicePoint.Expect100Continue, servicePoint.IdleSince.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss.fff"), servicePoint.MaxIdleTime, servicePoint.ConnectionLeaseTimeout, servicePoint.UseNagleAlgorithm, ServicePointManager.DefaultConnectionLimit, ServicePointManager.DnsRefreshTimeout, ServicePointManager.EnableDnsRoundRobin, ServicePointManager.Expect100Continue, ServicePointManager.MaxServicePointIdleTime, ServicePointManager.MaxServicePoints, ServicePointManager.UseNagleAlgorithm, servicePoint.GetHashCode(), httpWebRequest.KeepAlive, httpWebRequest.Pipelined);
	}
}
