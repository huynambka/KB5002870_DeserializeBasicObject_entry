using System;
using System.Collections.Generic;
using Cil;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

public class LogEvent
{
	private readonly string defaultSeperator = "-";

	private string httpRetryIntervals;

	public string CorrelationId { get; set; }

	public string UserMode { get; set; }

	public string QueryClientFunction { get; set; }

	public string QueryClientFunctionDetails { get; set; }

	public string QueryClientType { get; set; }

	public string QueryDetailedErrorCode { get; set; }

	public string QueryDetailedErrorLevel { get; set; }

	public string QueryDetailedErrorToken { get; set; }

	public long QueryEnd2EndLatency { get; set; }

	public string QueryMode { get; set; }

	public Guid QuerySpSiteSubscriptionId { get; set; }

	public string QueryType { get; set; }

	public long AuthSelfIssuedTokenLatency { get; set; }

	public long AuthTokenLatency { get; set; }

	public long TenantPortalsFetchLatency { get; set; }

	public string TenantPortalsGeoLocation
	{
		get
		{
			TenantPortalsGeoLocationList.Sort();
			return string.Join(defaultSeperator, TenantPortalsGeoLocationList);
		}
	}

	public long TenantPortalsGeoLocationCount { get; set; }

	[LoggingField(Ignore = true)]
	internal List<string> TenantPortalsGeoLocationList { get; set; }

	public string HttpExceptionType { get; set; }

	public int HttpRetryCount { get; set; }

	public long HttpLatency { get; set; }

	public long HttpLatencyIncludingRetries { get; set; }

	public long HttpRequestSize { get; set; }

	public long HttpRequestWriteLatency { get; set; }

	public long HttpResponseLatency { get; set; }

	public long HttpResponseSize { get; set; }

	public string HttpResponseCode { get; set; }

	public string HttpRetryIntervals
	{
		get
		{
			return httpRetryIntervals;
		}
		set
		{
			httpRetryIntervals = (string.IsNullOrEmpty(HttpRetryIntervals) ? value : $"{HttpRetryIntervals}#{value}");
		}
	}

	public string HttpWebExceptionErrorDetail { get; set; }

	public string SubstrateHeaderBackendServer { get; set; }

	public string SubstrateHeaderCalculatedBackendServer { get; set; }

	public string SubstrateHeaderCalculatedFrontendServer { get; set; }

	public string SubstrateHeaderFrontendProxyServer { get; set; }

	public string SubstrateHeaderFrontendServer { get; set; }

	public string SubstrateHeaderMsDiagnostics { get; set; }

	public string SubstrateHeaderMsEdgeRef { get; set; }

	public string SubstrateHeaderRequestId { get; set; }

	public int MultiGeoXapEnd2EndLatency { get; set; }

	public long MultiGeoHeaderEnd2EndLatency { get; set; }

	public string MultiGeoSpoLatencies { get; set; }

	public LogEvent()
	{
		AuthSelfIssuedTokenLatency = 0L;
		AuthTokenLatency = 0L;
		CorrelationId = string.Empty;
		HttpLatency = 0L;
		HttpLatencyIncludingRetries = 0L;
		HttpRequestSize = 0L;
		HttpRequestWriteLatency = 0L;
		HttpResponseCode = string.Empty;
		HttpResponseSize = 0L;
		HttpRetryCount = 0;
		HttpRetryIntervals = string.Empty;
		HttpExceptionType = string.Empty;
		HttpWebExceptionErrorDetail = string.Empty;
		MultiGeoHeaderEnd2EndLatency = 0L;
		MultiGeoSpoLatencies = string.Empty;
		MultiGeoXapEnd2EndLatency = 0;
		QueryClientFunction = string.Empty;
		QueryClientFunctionDetails = string.Empty;
		QueryClientType = string.Empty;
		QueryDetailedErrorCode = string.Empty;
		QueryDetailedErrorLevel = string.Empty;
		QueryDetailedErrorToken = string.Empty;
		QueryEnd2EndLatency = 0L;
		QueryMode = string.Empty;
		QuerySpSiteSubscriptionId = Guid.Empty;
		QueryType = string.Empty;
		SubstrateHeaderBackendServer = string.Empty;
		SubstrateHeaderCalculatedBackendServer = string.Empty;
		SubstrateHeaderCalculatedFrontendServer = string.Empty;
		SubstrateHeaderFrontendProxyServer = string.Empty;
		SubstrateHeaderFrontendServer = string.Empty;
		SubstrateHeaderMsDiagnostics = string.Empty;
		SubstrateHeaderMsEdgeRef = string.Empty;
		SubstrateHeaderRequestId = string.Empty;
		TenantPortalsFetchLatency = 0L;
		TenantPortalsGeoLocationCount = 0L;
		TenantPortalsGeoLocationList = new List<string>();
		UserMode = string.Empty;
	}

	public override string ToString()
	{
		TenantPortalsGeoLocationList.Sort();
		return $"ESTSTM:{AuthTokenLatency},SITM:{AuthSelfIssuedTokenLatency},TITM:{TenantPortalsFetchLatency},GLC:{TenantPortalsGeoLocationCount},GL:{TenantPortalsGeoLocation},E2ETM:{QueryEnd2EndLatency},WRTM:{HttpLatency},XBE:{Sanitize(SubstrateHeaderBackendServer)},XCBE:{Sanitize(SubstrateHeaderCalculatedBackendServer)},HTTP:{HttpResponseCode},3STM:{MultiGeoHeaderEnd2EndLatency},LMTM:{MultiGeoSpoLatencies},XMSD:{Sanitize(SubstrateHeaderMsDiagnostics)},REQ:{SubstrateHeaderRequestId},RETR:{HttpRetryCount},RETINT:{HttpRetryIntervals},CT:{Sanitize(QueryClientType)},CTF:{Sanitize(QueryClientFunction)},CTFD:{Sanitize(QueryClientFunctionDetails)},SPSID:{QuerySpSiteSubscriptionId},XTM:{MultiGeoXapEnd2EndLatency},QT:{QueryType},WE:{Sanitize(HttpExceptionType)},WED:{Sanitize(HttpWebExceptionErrorDetail)},DEL:{Sanitize(QueryDetailedErrorLevel)},DEC:{Sanitize(QueryDetailedErrorCode)},RW:{HttpRequestWriteLatency},RQZ:{HttpRequestSize},RPZ:{HttpResponseSize},XCFE:{Sanitize(SubstrateHeaderCalculatedFrontendServer)},XFEP:{Sanitize(SubstrateHeaderFrontendProxyServer)},XFS:{Sanitize(SubstrateHeaderFrontendServer)},XMER:{Sanitize(SubstrateHeaderMsEdgeRef)},QM:{QueryMode},UM:{UserMode}";
	}

	public void WriteLog()
	{
		Logger.LogEvent(this);
		ULS.SendTraceTag(25041105u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SubstrateEvent : [{0}]", ToString());
	}

	private string Sanitize(string input)
	{
		if (!string.IsNullOrWhiteSpace(input))
		{
			return input.Replace(",", "#").Replace(":", "%");
		}
		return string.Empty;
	}
}
