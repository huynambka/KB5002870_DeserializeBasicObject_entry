using System;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Server.Search.DelveApi;

internal static class DelveConstants
{
	public const int MinSupportedApiVersion = 1;

	public const int MaxSupportedApiVersion = 1;

	public const string LatestKnownIosClientVersion = "16.0.2014.1208";

	public const string LatestKnownAndroidClientVersion = "16.0.2014.1208";

	public const string DelveApiRequestHandledName = "DAPIHandled";

	public const string CustomDelveAuthHeaderName = "X-DelveApiAuth";

	public const string XRequestDigestHeaderName = "X-RequestDigest";

	public const string IfNoneMatchHeaderName = "If-None-Match";

	public const string HttpMethodOverride = "X-HTTP-Method-Override";

	public const string CustomDelveSessionIdHeaderName = "X-Delve-SessionId";

	public const string DelveDiscoveryServiceAccessTokenHeaderName = "X-Delve-DiscoveryToken";

	public const string DelveEwsAccessTokenHeaderName = "X-Delve-EwsToken";

	public const string DelveAadAccessTokenHeaderName = "X-Delve-AadToken";

	public const string LatestKnownClientVersionHeaderName = "X-Delve-LatestClientVersion";

	public const string ClientVersionHeaderName = "X-Delve-ClientVersion";

	public const string ClientPlatformHeaderName = "X-Delve-ClientPlatform";

	public const string LatestApiVersionHeaderName = "X-Delve-LatestApiVersion";

	public const string DelveApiBuildNumberHeaderName = "X-Delve-ApiBuildNumber";

	public const string DelveOfficeGraphBasicAuthHeaderName = "X-OfficeGraphBasicAuthHeader";

	public const string EdogSharePointServerMySiteUrl = "https://msft-my.spoppe.com/";

	public const string OutlookOffice365ServerUrl = "https://outlook.office365.com/";

	public const string AzureActiveDirectoryServerUrl = "https://graph.windows.net/microsoft.com/";

	public const string DelveMiddleTierDocPreviewPath = "/documents/preview?siteid={0}&webid={1}&uniqueid={2}&docid={3}&token={4}&path={5}&clienttype={6}";

	public const string DelveMiddleTierExchangeDocPreviewPath = "/documents/preview?listItemId={0}&clienttype={1}";

	public const string SharePointDelveApiRootPath = "_vti_bin/DelveApi.ashx";

	public const string OlsDelveApiRootPath = "mt";

	public const string SharePointApiSearchPathGet = "_api/search/query";

	public const string SharePointApiSearchPathPost = "_api/search/postquery";

	public const string SharePointApiSignalStorePathPost = "_api/signalstore/signals";

	public const string SharePointApiVideoServiceDiscover = "_api/VideoService.Discover";

	public const string YammerApiUri = "https://api.yammer.com/";

	public const string YammerApiCountMessagesPath = "api/v1/count_messages_by_ogos";

	public const string SharePointPreviewUrlTemplate = "{0}_layouts/15/getpreview.ashx?guidSite={1}&guidWeb={2}&guidFile={3}&docId={4}&metadataToken={5}&clienttype={6}";

	public const string ExchangeAvatarUrlTemplate = "{0}ews/exchange.asmx/s/GetUserPhoto?email={1}&size={2}";

	public const string SharePointDelveWebPersonPageUrlTemplate = "{0}_layouts/15/me.aspx?p={1}";

	public const string ContentTypeJson = "application/json";

	public const string ContentTypeJsonOdataVerbose = "application/json;odata=verbose";

	public const string ContentTypeJsonOdataVerboseUtf8 = "application/json;odata=verbose;charset=utf-8";

	public const string ContentTpeJsonOdataMetadataMinimal = "application/json;odata.metadata=minimal";

	public const string ContentTypeBinary = "application/octet-stream";

	public const string SpoidcrlCookieName = "SPOIDCRL";

	public const string RtFaCookieName = "rtFa";

	public const string FedAuthCookieName = "FedAuth";

	public const string SharePointStoryContentTypeId = "0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D";

	public const string SharePointVideoContentTypeId = "0x010100F3754F12A9B6490D9622A01FE9D8F012";

	public const int DefaultActivityTagsCount = 5;

	public const int DefaultPeopleCount = 5;

	public const int DefaultDocumentCount = 10;

	public const int DefaultGroupsCount = 10;

	public const int DefaultTagsPerItem = 10;

	public const int DefaultRecentlyModifiedCount = 1;

	public const int MaxPeopleCount = 100;

	public const int MaxDocumentCount = 100;

	public const int MaxTagsPerItem = 50;

	public const int MaxCountOfPeopleMruList = 10;

	public const int RecentlyModifiedQueryExpansionfactor = 4;

	public const string DefaultFeedName = "infeed";

	public const string SharedFeedName = "shared";

	public const string ModifiedFeedName = "modified";

	public const string TrendingFeedName = "trending";

	public const string TrendingInTenantFeedName = "trendingintenant";

	public const string ActivityTagFeedName = "activitytags";

	public const string AttchmentsFeedName = "attachments";

	public const string FederatedFeedName = "federatedfeed";

	public const string FavoriteFeedName = "favorites";

	public const string ModifiedBlogFeedName = "modifiedblogs";

	public const string SourceRankerPropertyName = "SourceRanker";

	public const string WACUrlIdentifier = "WopiFrame.aspx";

	public const string WACUrlQueryString = "sourcedoc";

	public const string DiscoveryMailEntityKey = "Mail@O365_EXCHANGE";

	public const string DiscoveryRootSiteEntityKey = "RootSite@O365_SHAREPOINT";

	public const string DiscoveryMySiteEntityKey = "MyFiles@O365_SHAREPOINT";

	public const string DiscoveryAadEntityKey = "Directory@AZURE";

	public const string EdogOverrideName = "edogfwd";

	public const string ForceProdDiscoveryOverrideName = "forceprod";

	public const string LegacyExoPreviewAddressOverrideName = "legacyexopreviews";

	public const string ExoProfileImagesOverrideName = "exoprofileimages";

	public const string OfficeGraphProfileImageOverrideName = "officegraphprofileimages";

	public const string SpoProfileImageOverrideName = "spoprofileimages";

	public const string NoDiscoveryOverrideName = "nodiscovery";

	public const string NoQueryThreadsOverrideName = "noquerythreads";

	public const string OlsModifiedBoardOverrideName = "olsmodified";

	public const string OlsRelatedPeopleOverrideName = "olsrelatedpeople";

	public const string OlsLocalhostOverrideName = "olslocalhost";

	public const string MobileAllContentTypes = "MobileAllContentTypes";

	public const int DocVizRequestTimeoutMilliseconds = 2500;

	public const int IsDelveEnabledRequestTimeoutMilliseconds = 1000;

	public static readonly string[] KnownFeeds = new string[8] { "infeed", "shared", "modified", "trending", "attachments", "federatedfeed", "favorites", "modifiedblogs" };

	public static readonly string[] InternalFeeds = new string[1] { "activitytags" };

	public static readonly TimeSpan CacheControlMaxAgeForImages = TimeSpan.FromHours(24.0);

	public static readonly string[] BlockedAndroidClientVersions = new string[1] { "16.0.2014.1201" };

	public static readonly string[] BlockedIosClientVersions = new string[1] { "16.0.2014.1201" };

	public static readonly Regex OneDriveUrlIdentifierRegex = new Regex(":\\/\\/[^\\/]+\\-my\\.[^\\/]+\\/personal\\/");
}
