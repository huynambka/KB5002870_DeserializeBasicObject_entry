using System;

namespace Microsoft.SharePoint.Upgrade;

internal static class SPConstant
{
	internal const string ParamValueTrue = "";

	internal const string ParamValueFalse = null;

	internal const string ParamValueTempContentDatabaseNameDefault = "WSSUP_Temp_{0}";

	internal const string GradualUpgradeContinueTaskID = "WSSGradualUpgradeContinue";

	internal const string WSSv3RTMBuild = "12.0.0.4518";

	internal const string WSSv3RTMDotBuild = "12.0.4518.1016";

	internal const string SharePoint14RCBuild = "14.0.4730.1000";

	internal const string WSSv4RTMBuild = "14.0.4762.1000";

	internal const string WSSv15RTMBuild = "15.0.4420.1017";

	internal const string WSSv15March2013PUBuild = "15.0.4481.1005";

	internal const string WSSv4AlphaDotBuild = "14.0.3406.1011";

	internal const string WSSv5BaseBuild = "15.0.0.0";

	internal const string WSSv16BaseBuild = "16.0.0.0";

	internal const string WSSv17BaseBuild = "17.0.0.0";

	internal const short TargetProductVersion = 15;

	internal const short PreviousTargetProductVersion = 4;

	internal const short MinSupportedCompatibilityLevel = 14;

	internal const int MinSqlCompatibilityLevel = 130;

	internal const string UpgradeHelpLink = "https://go.microsoft.com/fwlink/?LinkId=866803";

	internal const string UpgradeRegKey = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS\\Upgrade";

	internal const string ExclusiveUpgradeMode = "ExclusiveUpgradeMode";

	internal const string ExclusiveUpgradeSessionId = "ExclusiveUpgradeSessionId";

	internal const string ExclusiveUpgradeSkipSiteUpgrade = "ExclusiveUpgradeSkipSiteUpgrade";

	internal const string ExclusiveUpgradeFailed = "ExclusiveUpgradeFailed";

	internal const string CurrentUpgradeAction = "CURRENT_UPGRADE_ACTION";

	internal const string CurrentUpgradeDelegate = "CURRENT_UPGRADE_DELEGATE";

	internal const string ContentDatabase3ConnectionStringProperty = "SPContentDatabase3ConnectionString";

	internal const string ResumeGradualUpgrade = "ResumeGradualUpgrade";

	internal const string RunOnceRegKeyPath = "Software\\Microsoft\\Windows\\CurrentVersion\\RunOnce";

	internal const string WebServerExtensionsRegKeyPath = "Software\\Microsoft\\Shared Tools\\Web Server Extensions";

	internal const string RegKeyForceDataSourceMigration = "ForceDataSourceMigration";

	internal const string DsnRegKeyName = "dsn";

	internal const string InstallPathKeyName = "Location";

	internal const string WMSDEDataDirRegKeyName = "SQLDataRoot";

	internal const string V2V3UpgradeRegKeyName = "V2V3Upgrade";

	internal const string AdminLocationRegKeyName = "AdminServerLocation";

	internal const int VersionMaxLength = 64;

	internal const string IUpgradable = "Microsoft.SharePoint.Administration.IUpgradable";

	internal const string IBuildVersioned = "Microsoft.SharePoint.Upgrade.IBuildVersioned";

	internal const string ISchemaVersioned = "Microsoft.SharePoint.Upgrade.ISchemaVersioned";

	internal const string AssemblyManifest = ".UpgradeAssemblyManifest";

	internal const string ContentDatabasePreBakeSqlScript = "Template\\sql\\storePre.sql";

	internal const string ContentDatabaseSqlScript = "Template\\sql\\store.sql";

	internal const string ConfigurationDatabaseSqlScript = "Template\\sql\\configdb.sql";

	internal const string ConfigurationDatabaseUpgradeSqlScript = "Template\\sql\\configup.sql";

	internal const string UsageDatabaseSqlScript = "Template\\sql\\usagedb.sql";

	internal const string UsageDatabaseUpgradeSqlScript = "Template\\sql\\usgdbup.sql";

	internal const string SubscriptionSettingsDatabase = "Template\\sql\\subscriptionsettings.sql";

	internal const string SiteMapDatabaseSqlScript = "Template\\sql\\sitemapdb.sql";

	internal const string AppManagementExtensionSqlScript = "Template\\sql\\appmngext.sql";

	internal const string AppManagementExtensionStartSqlScript = "Template\\sql\\appmngextstart.sql";

	internal const string AppManagementExtensionGUSqlScript = "Template\\sql\\appmngextgu.sql";

	internal const string SPSearchContentDatabaseSqlScript = "Template\\sql\\spsearch.sql";

	internal const string ContentDatabaseWithGB180302022SqlScript = "Template\\sql\\store_gb18030_2022.sql";

	internal const int SqlCommandTimeout = 0;

	internal const int SqlConnectionTimeout = 60;

	internal const int SqlCommandSprovVerifierTimeout = 600;

	internal const int GroupBoardContentTypeIdLength = 17;

	internal const string DatabaseExtensionMap = "DatabaseExtensionMap";

	internal const int MaxErrorsShownOnUI = 30;

	internal const int MaxErrorMessageLengthShownOnUI = 2048;

	internal const string TaskSchedulerService = "Task Scheduler";

	internal const string IISAdminService = "iisadmin";

	internal const string TimerService = "SharePoint Timer Service";

	internal const string W3SVC = "w3svc";

	internal const string PublicKeyTokenPre15 = "71e9bce111e9429c";

	internal const string PublicKeyToken = "71e9bce111e9429c";

	internal const string SkipDataIntegrityCheck = "SkipDataIntegrityCheck";

	internal const string AllowUnattached = "AllowUnattached";

	internal const string DeferUpgradeActions = "DeferUpgradeActions";

	internal const int GradualUpgradeTempDBMinimumSize = 20;

	internal const int DefaultActionTimeThresholdInCompatibleMode = 10;

	internal const int DefaultFeatureUpgradeTimeThreshold = 120;

	internal const int V2VFarmInplaceUpgradeContentLimitInGB = 100;

	internal const string strContentDatabaseSequencePhase0Id = "6333368D-85F0-4EF5-8241-5252B12B2E50";

	internal const string strContentDatabaseSequenceSprocsPhaseId = "980ACB89-1B99-4E1F-A039-187CAD928276";

	internal const string strContentDatabaseSequencePhase2Id = "1A707EF5-45B2-4235-9327-021E5F9B8BB0";

	internal const string strSiteMapDatabaseSequencePhase0Id = "2AB5DA25-9A32-4148-9C4B-8B6FD7222E6A";

	internal const string strSiteMapDatabaseSequenceSprocsPhaseId = "0DECA304-F1D8-4625-ADF6-2B538B3FCDD2";

	internal const string strConfigDatabaseSequencePhase0Id = "60B1F2BE-5130-45AB-AF1D-EDD34E626B5D";

	internal const string strConfigDatabaseSequenceSprocsPhaseId = "DB9FF490-74DB-418E-AEFC-6F4230C7CDD7";

	internal const string strTimerServiceDatabaseSequencePhase0Id = "9C13C017-E958-4EF4-AD63-96803B398D6C";

	internal const string strTimerServiceDatabaseSequenceSprocsPhaseId = "3CB602E7-5019-4E0F-B4FE-A8BDC74F6860";

	internal static readonly object[] EmptyObjectArray = new object[0];

	internal static readonly Version NullVersion = new Version("0.0.0.0");

	internal static readonly Version WSSv3StartBuildVersion = new Version("12.0.0.0");

	internal static readonly Version WSSv4StartSchemaVersion = new Version("4.0.0.0");

	internal static readonly Version WSSv4RTMEndSchemaVersion = new Version("4.0.25.0");

	internal static readonly Version WSSv5StartSchemaVersion = new Version("15.0.0.0");

	internal static readonly Version SharePoint14Beta2BuildVersion = new Version("14.0.4514.1000");

	internal static readonly Version SharePoint14RCBuildVersion = new Version("14.0.4730.1000");

	internal static readonly Version WSSv3RTMBuildVersion = new Version("12.0.0.4518");

	internal static readonly Version WSSv3SP2BuildVersion = new Version("12.0.0.6421");

	internal static readonly Version WSSv3RTMDotBuildVersion = new Version("12.0.4518.1016");

	internal static readonly Version WSSv15RTMBuildVersion = new Version("15.0.4420.1017");

	internal static readonly Version WSSv15March2013PUBuildVersion = new Version("15.0.4481.1005");

	internal static readonly Version WSSCurrentStartBuildVersion = new Version(16, 0, 0, 0);

	internal static readonly Version MinSupportedBuildVersion = WSSv15RTMBuildVersion;

	internal static readonly Version MinSupportedBetaVersion = new Version(15, 0, 138, 0);

	internal static readonly Version MinSupportedSchemaVersion = WSSv4StartSchemaVersion;

	internal static readonly Version MinSupportedPersistedObjectSchemaVersion = new Version("15.0.0.0");

	internal static readonly Version SqlMinProductVersion = new Version(13, 0, 1601, 5);

	internal static readonly Version SqlAzureMinProductVersion = new Version(11, 0, 1814, 30);

	internal static readonly string SqlAzureProductName = "SQL Data Services";

	internal static readonly Version SqlAzureMIMinProductVersion = new Version(12, 0, 2000, 8);

	internal static Guid BuildVersionId = Guid.Empty;

	internal static Guid ClusterConfigGuid = new Guid("{0x14b00c34, 0x3f09, 0x441f, {0xaf, 0x5d, 0x6b, 0xbe, 0x3a, 0xb5, 0xe6, 0x30}}");

	internal static readonly string PreviousConfigDatabaseRegKeyPath = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\12.0\\Secure\\ConfigDB";

	internal static readonly string RegValueUpgradeStopTypeName = "UpgradeStopTypeName";

	internal static readonly string RegValueUpgradeStopSchemaVersion = "UpgradeStopSchemaVersion";

	internal static readonly string RegValueUpgradeDebuggerConnect = "UpgradeDebuggerConnect";

	internal static readonly string RegValueUpgradeTimeoutOverride = "UpgradeTimeoutOverride";

	internal static readonly string[] SqlFileMapping = new string[11]
	{
		"Template\\sql\\storePre.sql", "Template\\sql\\configdb.sql", "Template\\sql\\configup.sql", "Template\\sql\\store.sql", "Template\\sql\\usagedb.sql", "Template\\sql\\usgdbup.sql", "Template\\sql\\subscriptionsettings.sql", "Template\\sql\\sitemapdb.sql", "Template\\sql\\appmngext.sql", "Template\\sql\\spsearch.sql",
		"Template\\sql\\store_gb18030_2022.sql"
	};

	internal static readonly string[] WSSProductCodes = new string[1] { "{21140409-7000-11D3-8CFE-0150048383C9}" };

	internal static readonly string[] WSSAssemblies = new string[10] { "Microsoft.SharePoint.ApplicationPages", "Microsoft.SharePoint.ApplicationPages.Administration", "Microsoft.SharePoint.Dsp", "Microsoft.SharePoint.Dsp.OleDb", "Microsoft.SharePoint.Dsp.SoapPT", "Microsoft.SharePoint.Dsp.Sts", "Microsoft.SharePoint.Dsp.XmlUrl", "Microsoft.SharePoint.intl", "Microsoft.SharePoint.Library", "Microsoft.SharePoint.Security" };

	internal static readonly string[][] QualifyAssemblies = new string[2][]
	{
		new string[2] { "Microsoft.SharePoint.WorkflowActions, Version=12.0.0.0, Culture=neutral", "Microsoft.SharePoint.WorkflowActions, Version=12.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" },
		new string[2]
		{
			"Microsoft.SharePoint.WorkflowActions, Version=" + WSSCurrentStartBuildVersion.ToString() + ", Culture=neutral",
			"Microsoft.SharePoint.WorkflowActions, Version=" + WSSCurrentStartBuildVersion.ToString() + ", Culture=neutral, PublicKeyToken=71e9bce111e9429c"
		}
	};
}
