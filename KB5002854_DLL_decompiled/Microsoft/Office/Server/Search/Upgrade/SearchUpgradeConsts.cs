namespace Microsoft.Office.Server.Search.Upgrade;

internal static class SearchUpgradeConsts
{
	internal const bool s_checkForDups = true;

	internal const bool s_noCheckForDups = false;

	internal const string s_strSearchPropertyBag = "SearchUpgardePropertyBag";

	internal const string s_spsv2root = "SOFTWARE\\Microsoft\\Office Server\\12.0\\Search";

	internal const string s_spsv2GatherRoot = "SOFTWARE\\Microsoft\\Office Server\\12.0\\Gather\\";

	internal const string s_spsv2GatheringManagerRoot = "SOFTWARE\\Microsoft\\Office Server\\12.0\\Gathering Manager\\";

	internal const string s_spsv2GatheringManagerAppSecretsRoot = "SOFTWARE\\Microsoft\\Office Server\\12.0\\Applications\\Gathering Manager\\";

	internal const string s_spsv2AppRoot = "SOFTWARE\\Microsoft\\Office Server\\12.0\\Search\\Applications";

	internal const string s_strCatalogs = "\\Catalogs";

	internal const string s_strPortalContent = "Portal_Content";

	internal const string s_strThisPortal = "This Portal";

	internal const string s_strHttp = "http://";

	internal const string s_strSPS = "sps://";

	internal const string s_strFile = "file://";

	internal const string s_strCatalog = "catalog";

	internal const string s_MSSSiteHitRulesRegKey = "Servers";

	internal const string s_MSSSiteHitRules = "SiteHitRules";

	internal const string s_MSSSiteHitRulesOrder = "SiteHitRulesOrder";

	internal const string s_MSSSiteHitInterval = "HitInterval";

	internal const string s_DataDirectory = "DataDirectory";

	internal const string s_ConnectTimeout = "ConnectTimeout";

	internal const string s_DataTimeout = "DataTimeout";

	internal const string s_PerformanceLevel = "PerformanceLevel";

	internal const string s_ProxyName = "ProxyName";

	internal const string s_LocalByPassProxy = "LocalByPassProxy";

	internal const string s_UseProxy = "UseProxy";

	internal const string s_UserAgent = "UserAgent";

	internal const string s_PortNumber = "PortNumber";

	internal const string s_ByPassList = "ByPassList";

	internal const string s_ExportSecretDescription = "ExportSecret";

	internal const string s_DefaultAccount = "DefaultAccount";

	internal const string s_DefaultAccountSecret = "DefaultAccountSecret";

	internal const string s_PluginAccount = "DefaultPluginAccount";

	internal const string s_PluginSecret = "DefaultPluginAccountSecret";

	internal const string s_QueryTimeout = "QueryTimeout";

	internal const string s_CatalogGroup = "CatalogGroup";

	internal const string s_CatalogNames = "CatalogNames";

	internal const string s_Secrets = "Secrets";

	internal const string s_SourceGroup = "SourceGroup";

	internal const string s_CatalogExtensions = "Extensions";

	internal const string s_CatalogExtensionsList = "ExtensionList";

	internal const string s_CatalogExtensionsIncluded = "IncludedExtensions";

	internal const string s_CatalogStartAddresses = "StartPages";

	internal const string s_CatalogStartAddressUrl = "URL";

	internal const string s_CatalogStartAddressEnumerationDepth = "EnumerationDepth";

	internal const string s_CatalogStartAddressFollowDirectories = "FollowDirectories";

	internal const string s_CatalogStartAddressHostDepth = "HostDepth";

	internal const string s_CatalogStartAddressCsType = "csType";

	internal const string s_CatalogStartAddressDisplayName = "DisplayName";

	internal const string s_CatalogStartAddressCsTypeCounts = "ContentSourcesTypeCounts";

	internal const string s_CatalogStartAddressContentSources = "ContentSources";

	internal const string s_CatalogStartAddressContentSourceName = "ContentSourcesName";

	internal const string s_strExch = "Exch";

	internal const string s_s_strFile = "File";

	internal const string s_s_strSPS = "SharePoint";

	internal const string s_strWeb = "Web";

	internal const string s_strLotNot = "LotusNotes";

	internal const string s_strCustom = "CustomTypes";

	internal const string s_CatalogCrawlRules = "CrawlRules";

	internal const string s_CatalogCrawlRulesOrder = "CrawlRulesOrder";

	internal const string s_CatalogSites = "Sites";

	internal const string s_CatalogSite = "Site";

	internal const string s_CatalogPaths = "Paths";

	internal const string s_CatalogPath = "Path";

	internal const string s_CatalogRuleApplyToDavHref = "ApplyToDavHref";

	internal const string s_CatalogRuleIncluded = "Included";

	internal const string s_CatalogRuleAuthenticationType = "AuthenticationType";

	internal const string s_CatalogRuleContentClass = "ContentClass";

	internal const string s_CatalogRuleEvaluationOrder = "EvaluationOrder";

	internal const string s_CatalogRuleIncludeSubdirs = "IncludeSubdirs";

	internal const string s_CatalogRuleFollowComplexUrls = "FollowComplexUrls";

	internal const string s_CatalogRuleAccountName = "AccountName";

	internal const string s_CatalogRuleSecretName = "SecretName";

	internal const int s_ixRule_Included = 0;

	internal const int s_ixRule_Path = 1;

	internal const int s_ixRule_Site = 2;

	internal const int s_ixRule_Catalog = 3;

	internal const int s_ixRule_ApplyToHRef = 4;

	internal const int s_ixRule_AuthType = 5;

	internal const int s_ixRule_ContentClass = 6;

	internal const int s_ixRule_ProcessIdentityName = 7;

	internal const int s_ixRule_Order = 8;

	internal const int s_SqlCommandTimeout = 0;

	internal const string s_defaultContentSourceType = "Web";

	internal const string s_defaultEnumerationDepth = "-1";

	internal const string s_defaultFollowDirectories = "1";

	internal const string s_defaultHostDepth = "0";

	internal const string s_defaultAuthenticationType = "0";

	internal const string s_defaultApplyToDavHref = "1";

	internal const string s_defaultContentClass = "";

	internal const string s_defaultEvaluationOrder = "0";

	internal const string s_defaultIncluded = "0";

	internal const string s_defaultIncludeSubdirs = "0";

	internal const string s_defaultFollowComplexUrls = "FollowComplexUrls";

	internal const string s_strKeywordPropertyBag = "KeywordSearchUpgradePropertyBag";

	internal const string s_strKeywordReadySitesList = "KeywordSearchUpgradeReadySitesList";
}
