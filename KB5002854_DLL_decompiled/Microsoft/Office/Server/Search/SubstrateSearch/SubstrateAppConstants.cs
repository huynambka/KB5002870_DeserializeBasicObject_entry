using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class SubstrateAppConstants
{
	internal static class ClientTypes
	{
		internal const string BasicSearchCenter = "BasicSearchCenter";

		internal const string CSOM = "CSOM";

		internal const string DocsSharedWithMeName = "DocsSharedWithMe";

		internal const string EnterpriseSearchCenter = "EnterpriseSearchCenter";

		internal const string HoverPanel = "HoverPanel";

		internal const string MonitoringName = "Monitoring";

		internal const string ObjectModel = "ObjectModel";

		internal const string OM = "OM";

		internal const string OneDriveAndroidAppName = "OneDriveAndroidApp";

		internal const string OneDriveiOSAppName = "OneDriveiOSApp";

		internal const string OneDriveWebAppName = "OneDriveWeb";

		internal const string OneDriveWebWarmUpClientFunction = "QueryBoxSkyDrive";

		internal const string SharePointAndroidName = "SharePointAndroid";

		internal const string SharePointiOSName = "SharePointiOS";

		internal const string SharePointUWPName = "SharePointUWP";

		internal const string SPHomeName = "SPHome";

		internal const string SPHomeODSPDocLibsWebName = "SPHomeODSPDocLibsWeb";

		internal const string SPHomeOfficeDiscoveryName = "SPHomeOfficeDiscovery";

		internal const string SPHomePagesWebName = "SPHomeWebPages";

		internal const string SPHomeSharePointAndroidName = "SPHomeSharePointAndroid";

		internal const string SPHomeSharePointIOSName = "SPHomeSharePointIOS";

		internal const string SPHomeSiteSearchName = "SPHomeSiteSearch";

		internal const string SPHomeSPHomeWebName = "SPHomeSPHomeWeb";

		internal const string SPHomeWebName = "SPHomeWeb";

		internal const string SPHomeWindowsName = "SPHomeSharePointUWP";

		internal const string Unknown = "Unknown";
	}

	internal static class ClientFunctions
	{
		internal const string AllResultsClientFunction = "AllResults";

		internal const string Conversations = "Conversations";
	}

	internal static class FormFactors
	{
		internal const string Android = "Android";

		internal const string Ios = "iOS";

		internal const string PagesWeb = "PagesWeb";

		internal const string SiteSearch = "SiteSearch";

		internal const string Web = "Web";

		internal const string Windows = "Windows";

		internal const string Unknown = "Unknown";
	}

	internal static class MultiGeo
	{
		internal const string ApiConfigurationPropertyName = "MultiGeoConfiguration";

		internal const string ForwardingIntentClassifierPropertyName = "SubstrateForwardingIntentClassifier";

		internal const string EnableMultiGeoSearchPropertyName = "EnableMultiGeoSearch";

		internal const string EndpointsPropertyName = "Endpoints";

		internal const string ErrorCodeSpoCrossGeoResultMergeError = "SpoCrossGeoResultMergeError";

		internal const string InnerRequestPropertyName = "request";

		internal const string OuterRawSpoRequestBodyPropertyName = "RawSpoRequestBody";

		internal const string QueryPropertyName = "CrossGeoQuery";

		internal const string RequestDebugTracingPropertyName = "RequestDebugTracing";

		internal const string ScenarioPropertyName = "Scenario";

		internal const string SearchCenterForwardingIntent = "EnterpriseSearchCenter";

		internal const string SearchCenterWebTemplate = "SRCHCEN";

		internal const string SearchContextWebUrl = "SubstrateSearchContextWebUrl";

		internal const string SearchConfigurationPropertyName = "MultiGeoSearchConfiguration";

		internal static readonly HashSet<string> MultiGeoClientTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"DocsSharedWithMe", "OneDriveiOSApp", "OneDriveWeb", "OneDriveAndroidApp", "SPHome", "SPHomeODSPDocLibsWeb", "SPHomeOfficeDiscovery", "SPHomeSPHomeWeb", "SPHomeSharePointIOS", "SPHomeSiteSearch",
			"SPHomeWeb", "SPHomeSharePointAndroid"
		};
	}

	internal static class TenantShardSearch
	{
		internal const string SharePointClaimSetPropertyName = "SharePointClaimSet";

		internal const string SharePointContextUrl = "SharePointContextUrl";

		internal const string EndpointConfiguration = "SearchFarmEndpointConfiguration";
	}

	internal static class OdbSearch
	{
		internal const string RequestDebugTracingPropertyName = "RequestDebugTracing";

		internal const string OneDriveWebWarmUpQueryText = "*";

		internal const int OneDriveWebWarmUpRowLimit = 6;

		internal const string FullResults = "FullResults";

		internal const string QueryBoxSkyDrive = "QueryBoxSkyDrive";

		internal const string SitesByUrl = "SitesByUrl";

		internal const string WebUrlWorkaround = "WebUrlWorkaround";

		internal static readonly HashSet<string> ExtendedOneDriveClients = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DocsSharedWithMe", "OneDriveiOSApp", "OneDriveWeb", "OneDriveAndroidApp" };

		internal static readonly HashSet<string> SPHomeClients = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SPHome", "SPHomeODSPDocLibsWeb", "SPHomeOfficeDiscovery", "SPHomeSPHomeWeb", "SPHomeSharePointIOS", "SPHomeSiteSearch", "SPHomeWeb", "SPHomeSharePointAndroid" };

		internal static IDictionary<string, string> ClientTypeMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{ "FullResults", "FullResults" },
			{ "QueryBoxSkyDrive", "QueryBoxSkyDrive" },
			{ "SitesByUrl", "SitesByUrl" },
			{ "WebUrlWorkaround", "WebUrlWorkaround" }
		};

		internal static readonly IDictionary<string, string> FormFactorMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{ "OneDriveWeb", "Web" },
			{ "OneDriveiOSApp", "iOS" },
			{ "OneDriveAndroidApp", "Android" }
		};
	}

	internal static class SpHomeSearch
	{
		internal const string RequestDebugTracingPropertyName = "RequestDebugTracing";

		internal const string NewsFeedArticles = "NewsFeedArticles";

		internal const string NewsFromPeople = "NewsFromPeople";

		internal const string PopularSites = "PopularSites";

		internal const string SitesByUrl = "SitesByUrl";

		internal const string SuggestedSites = "SuggestedSites";

		internal const string TrendingSitesInOrg = "TrendingSitesInOrg";

		internal const string UsersToReadNewsFrom = "UsersToReadNewsFrom";

		internal const string WebUrlWorkaround = "WebUrlWorkaround";

		internal const string RecentDocumentsForUser = "RecentDocumentsForUser";

		internal const string RecentSites = "RecentSites";

		internal const string HubNewsArticles = "HubNewsArticles";

		internal const string HubSites = "HubSites";

		internal const string SiteUrl = "SiteUrl";

		internal const string DocumentsByUrl = "DocumentsByUrl";

		internal const string AllCollegues = "AllCollegues";

		internal const string PersonalActivities = "PersonalActivities";

		internal const string TrendingInSites = "TrendingInSites";

		internal const string AllResults = "AllResults";

		internal const string BestBets = "BestBets";

		internal const string News = "News";

		internal const string PersonalDocuments = "PersonalDocuments";

		internal const string PersonalRelevanceContext = "PersonalRelevanceContext";

		internal static readonly HashSet<string> SPHomeClients = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "SPHome", "SPHomeODSPDocLibsWeb", "SPHomeOfficeDiscovery", "SPHomeSPHomeWeb", "SPHomeSharePointIOS", "SPHomeSiteSearch", "SPHomeWeb", "SPHomeSharePointAndroid" };

		internal static readonly IDictionary<string, string> ClientTypeMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{ "NewsFeedArticles", "NewsFeedArticles" },
			{ "NewsFromPeople", "NewsFromPeople" },
			{ "PopularSites", "PopularSites" },
			{ "SitesByUrl", "SitesByUrl" },
			{ "SuggestedSites", "SuggestedSites" },
			{ "TrendingSitesInOrg", "TrendingSitesInOrg" },
			{ "UsersToReadNewsFrom", "UsersToReadNewsFrom" },
			{ "WebUrlWorkaround", "WebUrlWorkaround" },
			{ "RecentDocumentsForUser", "RecentDocumentsForUser" },
			{ "RecentSites", "RecentSites" },
			{ "HubNewsArticles", "HubNewsArticles" },
			{ "HubSites", "HubSites" },
			{ "SiteUrl", "SiteUrl" },
			{ "DocumentsByUrl", "DocumentsByUrl" },
			{ "AllCollegues", "AllCollegues" },
			{ "PersonalActivities", "PersonalActivities" },
			{ "TrendingInSites", "TrendingInSites" },
			{ "AllResults", "AllResults" },
			{ "BestBets", "BestBets" },
			{ "News", "News" },
			{ "PersonalDocuments", "PersonalDocuments" },
			{ "PersonalRelevanceContext", "PersonalRelevanceContext" }
		};

		internal static readonly IDictionary<string, string> FormFactorMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{ "SPHomeWeb", "Web" },
			{ "SPHomeSharePointIOS", "iOS" },
			{ "SPHomeSharePointAndroid", "Android" },
			{ "SPHomeSiteSearch", "SiteSearch" },
			{ "SPHomeWebPages", "PagesWeb" },
			{ "SPHomeSharePointUWP", "Windows" }
		};
	}

	internal static class SpoClient
	{
		internal static readonly HashSet<string> SpoClients = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "CSOM" };
	}

	internal static class EnterpriseSearchCenter
	{
		internal const string AllResults = "AllResults";

		internal const string Conversations = "Conversations";

		internal const string Videos = "Videos";

		internal const string People = "People";

		internal const string DocumentsBy = "DocumentsBy";

		internal const string PostsBy = "PostsBy";

		internal const string RelatedThrough = "RelatedThrough";

		internal const string ResultsFromThisSite = "ResultsFromThisSite";

		internal const string SecondLevelColleagues = "SecondLevelColleagues";

		internal static readonly HashSet<string> EnterpriseSearchCenterClients = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "BasicSearchCenter", "EnterpriseSearchCenter", "HoverPanel" };

		internal static readonly Dictionary<string, string> ClientTypeMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{ "AllResults", "AllResults" },
			{ "Conversations", "Conversations" },
			{ "Videos", "Videos" },
			{ "People", "People" },
			{ "DocumentsBy", "DocumentsBy" },
			{ "PostsBy", "PostsBy" },
			{ "RelatedThrough", "RelatedThrough" },
			{ "ResultsFromThisSite", "ResultsFromThisSite" },
			{ "SecondLevelColleagues", "SecondLevelColleagues" }
		};
	}

	internal static class SubstrateSearch
	{
		internal const string XRankExpression = " XRANK(";

		internal const string Get = "GET";

		internal const string QueryPropertyName = "3SQuery";

		internal const string EchoRequestPropertyName = "3SEcho";

		internal const string ExtendedEchoRequestPropertyName = "3SEchoExtended";

		internal const string FullExtendedEchoRequestPropertyName = "3SEchoExtendedFull";

		internal const string RoutedRequestPropertyName = "3SRouted";

		internal const string FullEchoPropertyName = "3SFullEcho";

		internal const string ClientFunctionPropertyName = "ClientFunction";

		internal const string ClientFunctionDetailsPropertyName = "ClientFunctionDetails";

		internal const string EstsAuthTokenIssueTimeHeaderName = "Auth-Token-Time";

		internal static string QueryTypeDimensionName = "QueryType";

		internal static string FormFactorDimensionName = "FormFactor";
	}

	internal static class PersonalRelevance
	{
		internal const string ErrorCodePersonalRelevanceError = "PersonalRelevanceError";

		internal const string ErrorCodePersonalRelevanceRequestError = "PersonalRelevanceRequestError";

		internal const string FetchPersonalRelevanceContextProperty = "FetchPersonalRelevanceContext";
	}

	internal static class DiagnosticsConstants
	{
		internal const string XapEnd2EndPropertyName = "XapEndToEndLatency";

		internal const string DiagnosticsPropertyName = "Diagnostics";
	}
}
