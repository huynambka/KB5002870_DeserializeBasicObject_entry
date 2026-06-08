using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class RUMOne : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ServerCorrelationId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ScenarioId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int EUPL { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ServerUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Browser { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ClientIP { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserAgent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Flights { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int PageTransitionType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool AppCache { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool FolderNav { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int InitiationTimeOffset { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ServerRequestDuration { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int IISLatency { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int TTFB { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int TTLB { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ParseTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int RenderTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Control1Id { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Control1RenderTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Control2Id { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Control2RenderTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Control3Id { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Control3RenderTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Control4Id { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Control4RenderTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SharePointRequestCountTotal { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SharePointRequestCountASPX { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SharePointRequestCountJS { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SharePointRequestCountCSS { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SharePointRequestCountIMG { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SharePointRequestCountNoneCached { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long SharePointRequestBytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SharePointRequestDownloadTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int CDNRequestCountTotal { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int CDNRequestCountASPX { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int CDNRequestCountJS { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int CDNRequestCountCSS { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int CDNRequestCountIMG { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int CDNRequestCountNoneCached { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CDNRequestBytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int CDNRequestDownloadTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ThirdPartyRequestCountTotal { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ThirdPartyRequestCountASPX { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ThirdPartyRequestCountJS { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ThirdPartyRequestCountCSS { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ThirdPartyRequestCountIMG { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ThirdPartyRequestCountNoneCached { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ThirdPartyRequestBytes { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ThirdPartyRequestDownloadTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool FromEdge { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int APICallCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long APICallDurationSum { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int PreRender { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int DataFetch { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int PostRender { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cNavigationStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cUnloadEventStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cUnloadEventEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cFetchStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cRedirectStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cRedirectEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cDomainLookupStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cDomainLookupEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cConnectStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cSecureConnectStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cConnectEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cRequestStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cResponseStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cResponseEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cDomLoading { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cDomLoadEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cLoadEventStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long W3cLoadEventEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSDownloadStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSParseDeltaStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSParseDeltaEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSGCStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSGCEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSCSSStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSCSSEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSInnerHTMLStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSScriptLoaderStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSScriptLoaderEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSAnimationStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSAnimationEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSParallelDownloadStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MDSParallelDownloadEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string APICalls { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SharePointRequestNames { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string CDNRequestNames { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ThirdPartyRequestNames { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EUPLBreakdown { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Control5Id { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Control5RenderTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Control6Id { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Control6RenderTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Control7Id { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Control7RenderTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Control8Id { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Control8RenderTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Control9Id { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Control9RenderTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Control10Id { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int Control10RenderTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ServerMetrics { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Referrer { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool BrowserIsMobile { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SharePointServerVersion { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string RUMOneError { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PUID { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserLoginName { get; private set; }

	public RUMOne(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ServerCorrelationId", out var value) && value is Guid)
		{
			ServerCorrelationId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ScenarioId", out value))
		{
			ScenarioId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("EUPL", out value) && value is int)
		{
			EUPL = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ServerUrl", out value))
		{
			ServerUrl = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Browser", out value))
		{
			Browser = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ClientIP", out value))
		{
			ClientIP = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserAgent", out value))
		{
			UserAgent = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Flights", out value))
		{
			Flights = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PageTransitionType", out value) && value is int)
		{
			PageTransitionType = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("AppCache", out value) && value is bool)
		{
			AppCache = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("FolderNav", out value) && value is bool)
		{
			FolderNav = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("InitiationTimeOffset", out value) && value is int)
		{
			InitiationTimeOffset = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ServerRequestDuration", out value) && value is int)
		{
			ServerRequestDuration = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("IISLatency", out value) && value is int)
		{
			IISLatency = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("TTFB", out value) && value is int)
		{
			TTFB = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("TTLB", out value) && value is int)
		{
			TTLB = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ParseTime", out value) && value is int)
		{
			ParseTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("RenderTime", out value) && value is int)
		{
			RenderTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Control1Id", out value))
		{
			Control1Id = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Control1RenderTime", out value) && value is int)
		{
			Control1RenderTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Control2Id", out value))
		{
			Control2Id = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Control2RenderTime", out value) && value is int)
		{
			Control2RenderTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Control3Id", out value))
		{
			Control3Id = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Control3RenderTime", out value) && value is int)
		{
			Control3RenderTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Control4Id", out value))
		{
			Control4Id = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Control4RenderTime", out value) && value is int)
		{
			Control4RenderTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SharePointRequestCountTotal", out value) && value is int)
		{
			SharePointRequestCountTotal = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SharePointRequestCountASPX", out value) && value is int)
		{
			SharePointRequestCountASPX = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SharePointRequestCountJS", out value) && value is int)
		{
			SharePointRequestCountJS = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SharePointRequestCountCSS", out value) && value is int)
		{
			SharePointRequestCountCSS = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SharePointRequestCountIMG", out value) && value is int)
		{
			SharePointRequestCountIMG = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SharePointRequestCountNoneCached", out value) && value is int)
		{
			SharePointRequestCountNoneCached = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SharePointRequestBytes", out value) && value is long)
		{
			SharePointRequestBytes = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("SharePointRequestDownloadTime", out value) && value is int)
		{
			SharePointRequestDownloadTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CDNRequestCountTotal", out value) && value is int)
		{
			CDNRequestCountTotal = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CDNRequestCountASPX", out value) && value is int)
		{
			CDNRequestCountASPX = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CDNRequestCountJS", out value) && value is int)
		{
			CDNRequestCountJS = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CDNRequestCountCSS", out value) && value is int)
		{
			CDNRequestCountCSS = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CDNRequestCountIMG", out value) && value is int)
		{
			CDNRequestCountIMG = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CDNRequestCountNoneCached", out value) && value is int)
		{
			CDNRequestCountNoneCached = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CDNRequestBytes", out value) && value is long)
		{
			CDNRequestBytes = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CDNRequestDownloadTime", out value) && value is int)
		{
			CDNRequestDownloadTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ThirdPartyRequestCountTotal", out value) && value is int)
		{
			ThirdPartyRequestCountTotal = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ThirdPartyRequestCountASPX", out value) && value is int)
		{
			ThirdPartyRequestCountASPX = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ThirdPartyRequestCountJS", out value) && value is int)
		{
			ThirdPartyRequestCountJS = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ThirdPartyRequestCountCSS", out value) && value is int)
		{
			ThirdPartyRequestCountCSS = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ThirdPartyRequestCountIMG", out value) && value is int)
		{
			ThirdPartyRequestCountIMG = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ThirdPartyRequestCountNoneCached", out value) && value is int)
		{
			ThirdPartyRequestCountNoneCached = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ThirdPartyRequestBytes", out value) && value is long)
		{
			ThirdPartyRequestBytes = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ThirdPartyRequestDownloadTime", out value) && value is int)
		{
			ThirdPartyRequestDownloadTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("FromEdge", out value) && value is bool)
		{
			FromEdge = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("APICallCount", out value) && value is int)
		{
			APICallCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("APICallDurationSum", out value) && value is long)
		{
			APICallDurationSum = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("PreRender", out value) && value is int)
		{
			PreRender = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("DataFetch", out value) && value is int)
		{
			DataFetch = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("PostRender", out value) && value is int)
		{
			PostRender = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cNavigationStart", out value) && value is long)
		{
			W3cNavigationStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cUnloadEventStart", out value) && value is long)
		{
			W3cUnloadEventStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cUnloadEventEnd", out value) && value is long)
		{
			W3cUnloadEventEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cFetchStart", out value) && value is long)
		{
			W3cFetchStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cRedirectStart", out value) && value is long)
		{
			W3cRedirectStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cRedirectEnd", out value) && value is long)
		{
			W3cRedirectEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cDomainLookupStart", out value) && value is long)
		{
			W3cDomainLookupStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cDomainLookupEnd", out value) && value is long)
		{
			W3cDomainLookupEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cConnectStart", out value) && value is long)
		{
			W3cConnectStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cSecureConnectStart", out value) && value is long)
		{
			W3cSecureConnectStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cConnectEnd", out value) && value is long)
		{
			W3cConnectEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cRequestStart", out value) && value is long)
		{
			W3cRequestStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cResponseStart", out value) && value is long)
		{
			W3cResponseStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cResponseEnd", out value) && value is long)
		{
			W3cResponseEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cDomLoading", out value) && value is long)
		{
			W3cDomLoading = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cDomLoadEnd", out value) && value is long)
		{
			W3cDomLoadEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cLoadEventStart", out value) && value is long)
		{
			W3cLoadEventStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("W3cLoadEventEnd", out value) && value is long)
		{
			W3cLoadEventEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSDownloadStart", out value) && value is long)
		{
			MDSDownloadStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSParseDeltaStart", out value) && value is long)
		{
			MDSParseDeltaStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSParseDeltaEnd", out value) && value is long)
		{
			MDSParseDeltaEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSGCStart", out value) && value is long)
		{
			MDSGCStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSGCEnd", out value) && value is long)
		{
			MDSGCEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSCSSStart", out value) && value is long)
		{
			MDSCSSStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSCSSEnd", out value) && value is long)
		{
			MDSCSSEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSInnerHTMLStart", out value) && value is long)
		{
			MDSInnerHTMLStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSScriptLoaderStart", out value) && value is long)
		{
			MDSScriptLoaderStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSScriptLoaderEnd", out value) && value is long)
		{
			MDSScriptLoaderEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSAnimationStart", out value) && value is long)
		{
			MDSAnimationStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSAnimationEnd", out value) && value is long)
		{
			MDSAnimationEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSParallelDownloadStart", out value) && value is long)
		{
			MDSParallelDownloadStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MDSParallelDownloadEnd", out value) && value is long)
		{
			MDSParallelDownloadEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("APICalls", out value))
		{
			APICalls = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SharePointRequestNames", out value))
		{
			SharePointRequestNames = value as string;
		}
		if (entry.CustomProperties.TryGetValue("CDNRequestNames", out value))
		{
			CDNRequestNames = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ThirdPartyRequestNames", out value))
		{
			ThirdPartyRequestNames = value as string;
		}
		if (entry.CustomProperties.TryGetValue("EUPLBreakdown", out value))
		{
			EUPLBreakdown = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Control5Id", out value))
		{
			Control5Id = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Control5RenderTime", out value) && value is int)
		{
			Control5RenderTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Control6Id", out value))
		{
			Control6Id = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Control6RenderTime", out value) && value is int)
		{
			Control6RenderTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Control7Id", out value))
		{
			Control7Id = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Control7RenderTime", out value) && value is int)
		{
			Control7RenderTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Control8Id", out value))
		{
			Control8Id = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Control8RenderTime", out value) && value is int)
		{
			Control8RenderTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Control9Id", out value))
		{
			Control9Id = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Control9RenderTime", out value) && value is int)
		{
			Control9RenderTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("Control10Id", out value))
		{
			Control10Id = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Control10RenderTime", out value) && value is int)
		{
			Control10RenderTime = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ServerMetrics", out value))
		{
			ServerMetrics = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Referrer", out value))
		{
			Referrer = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BrowserIsMobile", out value) && value is bool)
		{
			BrowserIsMobile = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SharePointServerVersion", out value))
		{
			SharePointServerVersion = value as string;
		}
		if (entry.CustomProperties.TryGetValue("RUMOneError", out value))
		{
			RUMOneError = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PUID", out value))
		{
			PUID = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserLoginName", out value))
		{
			UserLoginName = value as string;
		}
	}
}
