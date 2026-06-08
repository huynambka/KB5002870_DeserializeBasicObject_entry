using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003068 RID: 12392
	internal static class SPConstant
	{
		// Token: 0x040190BC RID: 102588
		internal const string ParamValueTrue = "";

		// Token: 0x040190BD RID: 102589
		internal const string ParamValueFalse = null;

		// Token: 0x040190BE RID: 102590
		internal const string ParamValueTempContentDatabaseNameDefault = "WSSUP_Temp_{0}";

		// Token: 0x040190BF RID: 102591
		internal const string GradualUpgradeContinueTaskID = "WSSGradualUpgradeContinue";

		// Token: 0x040190C0 RID: 102592
		internal const string WSSv3RTMBuild = "12.0.0.4518";

		// Token: 0x040190C1 RID: 102593
		internal const string WSSv3RTMDotBuild = "12.0.4518.1016";

		// Token: 0x040190C2 RID: 102594
		internal const string SharePoint14RCBuild = "14.0.4730.1000";

		// Token: 0x040190C3 RID: 102595
		internal const string WSSv4RTMBuild = "14.0.4762.1000";

		// Token: 0x040190C4 RID: 102596
		internal const string WSSv15RTMBuild = "15.0.4420.1017";

		// Token: 0x040190C5 RID: 102597
		internal const string WSSv15March2013PUBuild = "15.0.4481.1005";

		// Token: 0x040190C6 RID: 102598
		internal const string WSSv4AlphaDotBuild = "14.0.3406.1011";

		// Token: 0x040190C7 RID: 102599
		internal const string WSSv5BaseBuild = "15.0.0.0";

		// Token: 0x040190C8 RID: 102600
		internal const string WSSv16BaseBuild = "16.0.0.0";

		// Token: 0x040190C9 RID: 102601
		internal const string WSSv17BaseBuild = "17.0.0.0";

		// Token: 0x040190CA RID: 102602
		internal const short TargetProductVersion = 15;

		// Token: 0x040190CB RID: 102603
		internal const short PreviousTargetProductVersion = 4;

		// Token: 0x040190CC RID: 102604
		internal const short MinSupportedCompatibilityLevel = 14;

		// Token: 0x040190CD RID: 102605
		internal const int MinSqlCompatibilityLevel = 130;

		// Token: 0x040190CE RID: 102606
		internal const string UpgradeHelpLink = "https://go.microsoft.com/fwlink/?LinkId=866803";

		// Token: 0x040190CF RID: 102607
		internal const string UpgradeRegKey = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS\\Upgrade";

		// Token: 0x040190D0 RID: 102608
		internal const string ExclusiveUpgradeMode = "ExclusiveUpgradeMode";

		// Token: 0x040190D1 RID: 102609
		internal const string ExclusiveUpgradeSessionId = "ExclusiveUpgradeSessionId";

		// Token: 0x040190D2 RID: 102610
		internal const string ExclusiveUpgradeSkipSiteUpgrade = "ExclusiveUpgradeSkipSiteUpgrade";

		// Token: 0x040190D3 RID: 102611
		internal const string ExclusiveUpgradeFailed = "ExclusiveUpgradeFailed";

		// Token: 0x040190D4 RID: 102612
		internal const string CurrentUpgradeAction = "CURRENT_UPGRADE_ACTION";

		// Token: 0x040190D5 RID: 102613
		internal const string CurrentUpgradeDelegate = "CURRENT_UPGRADE_DELEGATE";

		// Token: 0x040190D6 RID: 102614
		internal const string ContentDatabase3ConnectionStringProperty = "SPContentDatabase3ConnectionString";

		// Token: 0x040190D7 RID: 102615
		internal const string ResumeGradualUpgrade = "ResumeGradualUpgrade";

		// Token: 0x040190D8 RID: 102616
		internal const string RunOnceRegKeyPath = "Software\\Microsoft\\Windows\\CurrentVersion\\RunOnce";

		// Token: 0x040190D9 RID: 102617
		internal const string WebServerExtensionsRegKeyPath = "Software\\Microsoft\\Shared Tools\\Web Server Extensions";

		// Token: 0x040190DA RID: 102618
		internal const string RegKeyForceDataSourceMigration = "ForceDataSourceMigration";

		// Token: 0x040190DB RID: 102619
		internal const string DsnRegKeyName = "dsn";

		// Token: 0x040190DC RID: 102620
		internal const string InstallPathKeyName = "Location";

		// Token: 0x040190DD RID: 102621
		internal const string WMSDEDataDirRegKeyName = "SQLDataRoot";

		// Token: 0x040190DE RID: 102622
		internal const string V2V3UpgradeRegKeyName = "V2V3Upgrade";

		// Token: 0x040190DF RID: 102623
		internal const string AdminLocationRegKeyName = "AdminServerLocation";

		// Token: 0x040190E0 RID: 102624
		internal const int VersionMaxLength = 64;

		// Token: 0x040190E1 RID: 102625
		internal const string IUpgradable = "Microsoft.SharePoint.Administration.IUpgradable";

		// Token: 0x040190E2 RID: 102626
		internal const string IBuildVersioned = "Microsoft.SharePoint.Upgrade.IBuildVersioned";

		// Token: 0x040190E3 RID: 102627
		internal const string ISchemaVersioned = "Microsoft.SharePoint.Upgrade.ISchemaVersioned";

		// Token: 0x040190E4 RID: 102628
		internal const string AssemblyManifest = ".UpgradeAssemblyManifest";

		// Token: 0x040190E5 RID: 102629
		internal const string ContentDatabasePreBakeSqlScript = "Template\\sql\\storePre.sql";

		// Token: 0x040190E6 RID: 102630
		internal const string ContentDatabaseSqlScript = "Template\\sql\\store.sql";

		// Token: 0x040190E7 RID: 102631
		internal const string ConfigurationDatabaseSqlScript = "Template\\sql\\configdb.sql";

		// Token: 0x040190E8 RID: 102632
		internal const string ConfigurationDatabaseUpgradeSqlScript = "Template\\sql\\configup.sql";

		// Token: 0x040190E9 RID: 102633
		internal const string UsageDatabaseSqlScript = "Template\\sql\\usagedb.sql";

		// Token: 0x040190EA RID: 102634
		internal const string UsageDatabaseUpgradeSqlScript = "Template\\sql\\usgdbup.sql";

		// Token: 0x040190EB RID: 102635
		internal const string SubscriptionSettingsDatabase = "Template\\sql\\subscriptionsettings.sql";

		// Token: 0x040190EC RID: 102636
		internal const string SiteMapDatabaseSqlScript = "Template\\sql\\sitemapdb.sql";

		// Token: 0x040190ED RID: 102637
		internal const string AppManagementExtensionSqlScript = "Template\\sql\\appmngext.sql";

		// Token: 0x040190EE RID: 102638
		internal const string AppManagementExtensionStartSqlScript = "Template\\sql\\appmngextstart.sql";

		// Token: 0x040190EF RID: 102639
		internal const string AppManagementExtensionGUSqlScript = "Template\\sql\\appmngextgu.sql";

		// Token: 0x040190F0 RID: 102640
		internal const string SPSearchContentDatabaseSqlScript = "Template\\sql\\spsearch.sql";

		// Token: 0x040190F1 RID: 102641
		internal const string ContentDatabaseWithGB180302022SqlScript = "Template\\sql\\store_gb18030_2022.sql";

		// Token: 0x040190F2 RID: 102642
		internal const int SqlCommandTimeout = 0;

		// Token: 0x040190F3 RID: 102643
		internal const int SqlConnectionTimeout = 60;

		// Token: 0x040190F4 RID: 102644
		internal const int SqlCommandSprovVerifierTimeout = 600;

		// Token: 0x040190F5 RID: 102645
		internal const int GroupBoardContentTypeIdLength = 17;

		// Token: 0x040190F6 RID: 102646
		internal const string DatabaseExtensionMap = "DatabaseExtensionMap";

		// Token: 0x040190F7 RID: 102647
		internal const int MaxErrorsShownOnUI = 30;

		// Token: 0x040190F8 RID: 102648
		internal const int MaxErrorMessageLengthShownOnUI = 2048;

		// Token: 0x040190F9 RID: 102649
		internal const string TaskSchedulerService = "Task Scheduler";

		// Token: 0x040190FA RID: 102650
		internal const string IISAdminService = "iisadmin";

		// Token: 0x040190FB RID: 102651
		internal const string TimerService = "SharePoint Timer Service";

		// Token: 0x040190FC RID: 102652
		internal const string W3SVC = "w3svc";

		// Token: 0x040190FD RID: 102653
		internal const string PublicKeyTokenPre15 = "71e9bce111e9429c";

		// Token: 0x040190FE RID: 102654
		internal const string PublicKeyToken = "71e9bce111e9429c";

		// Token: 0x040190FF RID: 102655
		internal const string SkipDataIntegrityCheck = "SkipDataIntegrityCheck";

		// Token: 0x04019100 RID: 102656
		internal const string AllowUnattached = "AllowUnattached";

		// Token: 0x04019101 RID: 102657
		internal const string DeferUpgradeActions = "DeferUpgradeActions";

		// Token: 0x04019102 RID: 102658
		internal const int GradualUpgradeTempDBMinimumSize = 20;

		// Token: 0x04019103 RID: 102659
		internal const int DefaultActionTimeThresholdInCompatibleMode = 10;

		// Token: 0x04019104 RID: 102660
		internal const int DefaultFeatureUpgradeTimeThreshold = 120;

		// Token: 0x04019105 RID: 102661
		internal const int V2VFarmInplaceUpgradeContentLimitInGB = 100;

		// Token: 0x04019106 RID: 102662
		internal const string strContentDatabaseSequencePhase0Id = "6333368D-85F0-4EF5-8241-5252B12B2E50";

		// Token: 0x04019107 RID: 102663
		internal const string strContentDatabaseSequenceSprocsPhaseId = "980ACB89-1B99-4E1F-A039-187CAD928276";

		// Token: 0x04019108 RID: 102664
		internal const string strContentDatabaseSequencePhase2Id = "1A707EF5-45B2-4235-9327-021E5F9B8BB0";

		// Token: 0x04019109 RID: 102665
		internal const string strSiteMapDatabaseSequencePhase0Id = "2AB5DA25-9A32-4148-9C4B-8B6FD7222E6A";

		// Token: 0x0401910A RID: 102666
		internal const string strSiteMapDatabaseSequenceSprocsPhaseId = "0DECA304-F1D8-4625-ADF6-2B538B3FCDD2";

		// Token: 0x0401910B RID: 102667
		internal const string strConfigDatabaseSequencePhase0Id = "60B1F2BE-5130-45AB-AF1D-EDD34E626B5D";

		// Token: 0x0401910C RID: 102668
		internal const string strConfigDatabaseSequenceSprocsPhaseId = "DB9FF490-74DB-418E-AEFC-6F4230C7CDD7";

		// Token: 0x0401910D RID: 102669
		internal const string strTimerServiceDatabaseSequencePhase0Id = "9C13C017-E958-4EF4-AD63-96803B398D6C";

		// Token: 0x0401910E RID: 102670
		internal const string strTimerServiceDatabaseSequenceSprocsPhaseId = "3CB602E7-5019-4E0F-B4FE-A8BDC74F6860";

		// Token: 0x0401910F RID: 102671
		internal static readonly object[] EmptyObjectArray = new object[0];

		// Token: 0x04019110 RID: 102672
		internal static readonly Version NullVersion = new Version("0.0.0.0");

		// Token: 0x04019111 RID: 102673
		internal static readonly Version WSSv3StartBuildVersion = new Version("12.0.0.0");

		// Token: 0x04019112 RID: 102674
		internal static readonly Version WSSv4StartSchemaVersion = new Version("4.0.0.0");

		// Token: 0x04019113 RID: 102675
		internal static readonly Version WSSv4RTMEndSchemaVersion = new Version("4.0.25.0");

		// Token: 0x04019114 RID: 102676
		internal static readonly Version WSSv5StartSchemaVersion = new Version("15.0.0.0");

		// Token: 0x04019115 RID: 102677
		internal static readonly Version SharePoint14Beta2BuildVersion = new Version("14.0.4514.1000");

		// Token: 0x04019116 RID: 102678
		internal static readonly Version SharePoint14RCBuildVersion = new Version("14.0.4730.1000");

		// Token: 0x04019117 RID: 102679
		internal static readonly Version WSSv3RTMBuildVersion = new Version("12.0.0.4518");

		// Token: 0x04019118 RID: 102680
		internal static readonly Version WSSv3SP2BuildVersion = new Version("12.0.0.6421");

		// Token: 0x04019119 RID: 102681
		internal static readonly Version WSSv3RTMDotBuildVersion = new Version("12.0.4518.1016");

		// Token: 0x0401911A RID: 102682
		internal static readonly Version WSSv15RTMBuildVersion = new Version("15.0.4420.1017");

		// Token: 0x0401911B RID: 102683
		internal static readonly Version WSSv15March2013PUBuildVersion = new Version("15.0.4481.1005");

		// Token: 0x0401911C RID: 102684
		internal static readonly Version WSSCurrentStartBuildVersion = new Version(16, 0, 0, 0);

		// Token: 0x0401911D RID: 102685
		internal static readonly Version MinSupportedBuildVersion = SPConstant.WSSv15RTMBuildVersion;

		// Token: 0x0401911E RID: 102686
		internal static readonly Version MinSupportedBetaVersion = new Version(15, 0, 138, 0);

		// Token: 0x0401911F RID: 102687
		internal static readonly Version MinSupportedSchemaVersion = SPConstant.WSSv4StartSchemaVersion;

		// Token: 0x04019120 RID: 102688
		internal static readonly Version MinSupportedPersistedObjectSchemaVersion = new Version("15.0.0.0");

		// Token: 0x04019121 RID: 102689
		internal static readonly Version SqlMinProductVersion = new Version(13, 0, 1601, 5);

		// Token: 0x04019122 RID: 102690
		internal static readonly Version SqlAzureMinProductVersion = new Version(11, 0, 1814, 30);

		// Token: 0x04019123 RID: 102691
		internal static readonly string SqlAzureProductName = "SQL Data Services";

		// Token: 0x04019124 RID: 102692
		internal static readonly Version SqlAzureMIMinProductVersion = new Version(12, 0, 2000, 8);

		// Token: 0x04019125 RID: 102693
		internal static Guid BuildVersionId = Guid.Empty;

		// Token: 0x04019126 RID: 102694
		internal static Guid ClusterConfigGuid = new Guid("{0x14b00c34, 0x3f09, 0x441f, {0xaf, 0x5d, 0x6b, 0xbe, 0x3a, 0xb5, 0xe6, 0x30}}");

		// Token: 0x04019127 RID: 102695
		internal static readonly string PreviousConfigDatabaseRegKeyPath = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\12.0\\Secure\\ConfigDB";

		// Token: 0x04019128 RID: 102696
		internal static readonly string RegValueUpgradeStopTypeName = "UpgradeStopTypeName";

		// Token: 0x04019129 RID: 102697
		internal static readonly string RegValueUpgradeStopSchemaVersion = "UpgradeStopSchemaVersion";

		// Token: 0x0401912A RID: 102698
		internal static readonly string RegValueUpgradeDebuggerConnect = "UpgradeDebuggerConnect";

		// Token: 0x0401912B RID: 102699
		internal static readonly string RegValueUpgradeTimeoutOverride = "UpgradeTimeoutOverride";

		// Token: 0x0401912C RID: 102700
		internal static readonly string[] SqlFileMapping = new string[]
		{
			"Template\\sql\\storePre.sql", "Template\\sql\\configdb.sql", "Template\\sql\\configup.sql", "Template\\sql\\store.sql", "Template\\sql\\usagedb.sql", "Template\\sql\\usgdbup.sql", "Template\\sql\\subscriptionsettings.sql", "Template\\sql\\sitemapdb.sql", "Template\\sql\\appmngext.sql", "Template\\sql\\spsearch.sql",
			"Template\\sql\\store_gb18030_2022.sql"
		};

		// Token: 0x0401912D RID: 102701
		internal static readonly string[] WSSProductCodes = new string[] { "{21140409-7000-11D3-8CFE-0150048383C9}" };

		// Token: 0x0401912E RID: 102702
		internal static readonly string[] WSSAssemblies = new string[] { "Microsoft.SharePoint.ApplicationPages", "Microsoft.SharePoint.ApplicationPages.Administration", "Microsoft.SharePoint.Dsp", "Microsoft.SharePoint.Dsp.OleDb", "Microsoft.SharePoint.Dsp.SoapPT", "Microsoft.SharePoint.Dsp.Sts", "Microsoft.SharePoint.Dsp.XmlUrl", "Microsoft.SharePoint.intl", "Microsoft.SharePoint.Library", "Microsoft.SharePoint.Security" };

		// Token: 0x0401912F RID: 102703
		internal static readonly string[][] QualifyAssemblies = new string[][]
		{
			new string[] { "Microsoft.SharePoint.WorkflowActions, Version=12.0.0.0, Culture=neutral", "Microsoft.SharePoint.WorkflowActions, Version=12.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" },
			new string[]
			{
				"Microsoft.SharePoint.WorkflowActions, Version=" + SPConstant.WSSCurrentStartBuildVersion.ToString() + ", Culture=neutral",
				"Microsoft.SharePoint.WorkflowActions, Version=" + SPConstant.WSSCurrentStartBuildVersion.ToString() + ", Culture=neutral, PublicKeyToken=71e9bce111e9429c"
			}
		};
	}
}
