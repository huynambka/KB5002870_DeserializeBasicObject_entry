namespace Microsoft.SharePoint.ApplicationPages;

internal static class RUMConstants
{
	public const uint RUM_DATAID = 11016u;

	public const uint RUM_STREAM_WIDTH = 9u;

	public const uint DEFAULT_TS_ID = 0u;

	public const string DEFAULT_TS_VAL = "";

	public const string RUM_AGG_EVENTNAME = "RUMAgg";

	public const string RUM_RAW_EVENTNAME = "RUMRaw";

	public const string RUM_GLOBAL_EVENTNAME = "RUMUsage";

	public const uint Global = 0u;

	public const uint LAST_TEAM_INDEX = 0u;

	public const uint TIMESTAMPS_START_INDEX = 0u;

	public const uint NavigationStart = 0u;

	public const uint UnloadEventStart = 1u;

	public const uint UnloadEventEnd = 2u;

	public const uint FetchStart = 3u;

	public const uint RedirectStart = 4u;

	public const uint RedirectEnd = 5u;

	public const uint DomainLookupStart = 6u;

	public const uint DomainLookupEnd = 7u;

	public const uint ConnectStart = 8u;

	public const uint SecureConnectStart = 9u;

	public const uint ConnectEnd = 10u;

	public const uint RequestStart = 11u;

	public const uint ResponseStart = 12u;

	public const uint ResponseEnd = 13u;

	public const uint DomLoading = 14u;

	public const uint DomLoadEnd = 15u;

	public const uint LoadEventStart = 16u;

	public const uint LoadEventEnd = 17u;

	public const uint TTLBFirst = 18u;

	public const uint TTLBLast = 19u;

	public const uint DownloadStart = 20u;

	public const uint ParseDeltaStart = 21u;

	public const uint ParseDeltaEnd = 22u;

	public const uint GCStart = 23u;

	public const uint GCEnd = 24u;

	public const uint CSSStart = 25u;

	public const uint CSSEnd = 26u;

	public const uint InnerHTMLStart = 27u;

	public const uint ScriptLoaderStart = 28u;

	public const uint ScriptLoaderEnd = 29u;

	public const uint AnimationStart = 30u;

	public const uint AnimationEnd = 31u;

	public const uint PageTransitionType = 32u;

	public const uint ClientPLT = 33u;

	public const uint ParallelDownloadStart = 34u;

	public const uint ParallelDownloadEnd = 35u;

	public const uint END_INDEX = 35u;
}
