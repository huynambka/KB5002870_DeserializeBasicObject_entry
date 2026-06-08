using System.Text.RegularExpressions;

namespace Microsoft.Office.Server.Search.DelveEmbed;

internal static class DelveEmbedConstants
{
	public const int MinSupportedVersion = 1;

	public const int MaxSupportedVersion = 1;

	public const string DelveEmbedClientType = "DelveEmbed";

	public const string IfNoneMatchHeaderName = "If-None-Match";

	public const string LatestApiVersionHeaderName = "X-DelveEmbed-LatestApiVersion";

	public const string AuthorizationHeaderName = "Authorization";

	public const string SharePointPreviewUrlTemplate = "{0}_layouts/15/getpreview.ashx?guidSite={1}&guidWeb={2}&guidFile={3}&docId={4}&metadataToken={5}&clienttype={6}";

	public const string SharePointDelveWebPersonPageUrlTemplate = "{0}_layouts/15/me.aspx?p={1}&origin={2}";

	public const string SpoidcrlCookieName = "SPOIDCRL";

	public const string RtFaCookieName = "rtFa";

	public const string FedAuthCookieName = "FedAuth";

	public const string WACUrlIdentifier = "WopiFrame.aspx";

	public const string WACUrlQueryString = "sourcedoc";

	public const int DocVizRequestTimeoutMilliseconds = 2500;

	public const int IsDelveEnabledRequestTimeoutMilliseconds = 1000;

	public static readonly Regex OneDriveUrlIdentifierRegex = new Regex(":\\/\\/[^\\/]+\\-my\\.[^\\/]+\\/personal\\/");
}
