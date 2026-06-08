using System.Text;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.28.0")]
internal class GrantInsertPermissionToSPDataAccessRole : SPContentDatabaseAction
{
	private string[] Tables = new string[138]
	{
		"AllDocs", "AllDocVersions", "AllFileFragments", "AllLinks", "AllLists", "AllListsAux", "AllListsItemCount", "AllListsPlus", "AllListUniqueFields", "AllLookupRelationships",
		"AllSites", "AllUserData", "AllUserDataJunctions", "AllWebParts", "AllWebs", "AppDatabaseMetadata", "AppInstallationProperty", "AppInstallations", "AppJobs", "AppLifecycleErrors",
		"AppPackages", "AppPrincipalPerms", "AppPrincipals", "AppResources", "AppRuntimeIcons", "AppRuntimeMetadata", "AppRuntimeSubstitutionDictionary", "AppSourceInfo", "AppSubscriptionCosts", "AppTaskDependencies",
		"AppTasks", "AuditData", "BuildDependencies", "CollationNames", "ContentTypes", "ContentTypeUsage", "CustomActions", "DatabaseInformation", "Deps", "DiskWarningDate",
		"DocsToStreams", "DocStreams", "EventBatches", "EventCache", "EventCacheEx", "EventReceivers", "EventSubsMatches", "Features", "FeatureTracking", "GroupMembership",
		"Groups", "HT_Cache", "HT_Settings", "ImmedSubscriptions", "NameValuePair", "NameValuePair_Albanian_CI_AS", "NameValuePair_Arabic_CI_AS", "NameValuePair_Azeri_Cyrillic_90_CI_AS", "NameValuePair_Azeri_Latin_90_CI_AS", "NameValuePair_Chinese_Hong_Kong_Stroke_90_CI_AS",
		"NameValuePair_Chinese_PRC_Stroke_CI_AS", "NameValuePair_Chinese_Simplified_Pinyin_100_CI_AS", "NameValuePair_Chinese_Taiwan_Bopomofo_CI_AS", "NameValuePair_Chinese_Taiwan_Stroke_CI_AS", "NameValuePair_Croatian_CI_AS", "NameValuePair_Cyrillic_General_CI_AS", "NameValuePair_Czech_CI_AS", "NameValuePair_Danish_Norwegian_CI_AS", "NameValuePair_Divehi_90_CI_AS", "NameValuePair_Estonian_CI_AS",
		"NameValuePair_Finnish_Swedish_CI_AS", "NameValuePair_French_CI_AS", "NameValuePair_Georgian_Modern_Sort_CI_AS", "NameValuePair_German_PhoneBook_CI_AS", "NameValuePair_Greek_CI_AS", "NameValuePair_Hebrew_CI_AS", "NameValuePair_Hindi_CI_AS", "NameValuePair_Hungarian_CI_AS", "NameValuePair_Hungarian_Technical_CI_AS", "NameValuePair_Icelandic_CI_AS",
		"NameValuePair_Indic_General_90_CI_AS", "NameValuePair_Japanese_CI_AS", "NameValuePair_Japanese_Unicode_CI_AS", "NameValuePair_Kazakh_90_CI_AS", "NameValuePair_Korean_Wansung_CI_AS", "NameValuePair_Korean_Wansung_Unicode_CI_AS", "NameValuePair_Latin1_General_CI_AS", "NameValuePair_Latvian_CI_AS", "NameValuePair_Lithuanian_CI_AS", "NameValuePair_Lithuanian_Classic_CI_AS",
		"NameValuePair_Macedonian_FYROM_90_CI_AS", "NameValuePair_Modern_Spanish_CI_AS", "NameValuePair_Polish_CI_AS", "NameValuePair_Romanian_CI_AS", "NameValuePair_Slovak_CI_AS", "NameValuePair_Slovenian_CI_AS", "NameValuePair_Syriac_90_CI_AS", "NameValuePair_Tatar_90_CI_AS", "NameValuePair_Thai_CI_AS", "NameValuePair_Traditional_Spanish_CI_AS",
		"NameValuePair_Turkish_CI_AS", "NameValuePair_Ukrainian_CI_AS", "NameValuePair_Uzbek_Latin_90_CI_AS", "NameValuePair_Vietnamese_CI_AS", "NavNodes", "Perms", "Personalization", "PreviewSiteRequests", "RecycleBin", "Resources",
		"RoleAssignment", "Roles", "SchedSubscriptions", "ScheduledWorkItems", "SiteDeletion", "SiteHealthCheckResults", "SiteMasters", "SiteQuota", "SiteUpgradeSessions", "SiteUserSyncQueue",
		"SiteVersions", "SolutionFiles", "SolutionResourceUsageDaily", "SolutionResourceUsageDailyOrdinal", "SolutionResourceUsageLog", "SolutionResourceUsageWindowed", "Solutions", "StorageMetrics", "StorageMetricsChanges", "TimerLock",
		"UserInfo", "Versions", "WebMembers", "WebPartLists", "WebsPlus", "WelcomeNames", "Workflow", "WorkflowAssociation"
	};

	public override string Description => "Grant INSERT permission to SPDataAccess role on all native Content DB tables.";

	public override void Upgrade()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] tables = Tables;
		foreach (string arg in tables)
		{
			stringBuilder.Append($"GRANT INSERT ON [dbo].[{arg}] TO [SPDataAccess];");
		}
		ExecuteDataDefinitionMethod(SqlSession, stringBuilder.ToString());
	}
}
