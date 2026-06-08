namespace Microsoft.AnalysisServices.Common;

public static class DataPoint
{
	internal class DW
	{
		internal const uint OSVersionMajor = 1u;

		internal const uint OSVersionMinor = 2u;

		internal const uint OSVersionBuild = 3u;

		internal const uint OSVersionRevision = 4u;

		internal const uint AppBuildIsDebug = 5u;

		internal const uint MachineProcessors = 6u;

		internal const uint MachineProcessorSpeed = 7u;

		internal const uint MachineMemory = 8u;

		internal const uint MachinePrimaryScreenWidth = 9u;

		internal const uint MachinePrimaryScreenHeight = 10u;

		internal const uint ProjectLoadCount = 11u;

		internal const uint ProjectLoadTimer = 12u;

		internal const uint UIStream = 13u;

		internal const uint UIStreamWidth = 2u;

		internal const uint LoadEditorWindow = 1u;

		internal const uint ShowView = 2u;

		internal const uint RunWizard = 3u;

		internal const uint WizardResult = 4u;

		internal const uint ShowDialog = 5u;

		internal const uint ShowForm = 6u;

		internal const uint ShowReport = 7u;

		internal const uint LaunchProcess = 8u;

		internal const uint ShowVdtEditor = 9u;

		internal const uint ProcessName = 41u;

		internal const uint LocaleSystemDefault = 42u;

		internal const uint LocaleUserDefault = 43u;

		internal const uint LocaleExecutingAssembly = 44u;

		internal const uint ProjectLoadCount_AS = 45u;

		internal const uint ProjectLoadCount_RS = 46u;

		internal const uint ProjectLoadCount_DTS = 47u;

		internal const uint IsInternalMSFT = 256u;
	}

	internal class AS
	{
		internal const uint ProjectCountDSs = 14u;

		internal const uint ProjectCountDSVs = 15u;

		internal const uint ProjectCountCubes = 16u;

		internal const uint ProjectCountDims = 17u;

		internal const uint ProjectCountTranslations = 18u;

		internal const uint ProjectCountMiningStructures = 19u;

		internal const uint ProjectCountMiningModels = 20u;

		internal const uint ProjectCountRoles = 21u;

		internal const uint ProjectOnlineCount = 22u;

		internal const uint ProjectOfflineCount = 23u;

		internal const uint DeploymentCount = 24u;

		internal const uint DeploymentIsIncrementalCount = 25u;

		internal const uint DeploymentFailureCount = 26u;

		internal const uint DeploymentIsLocalHostCount = 27u;

		internal const uint ProcessingCount = 28u;

		internal const uint ProcessingOptionIsFullCount = 29u;

		internal const uint ProcessingOptionIsDoNotProcessCount = 30u;

		internal const uint ProcessingFailureCount = 31u;

		internal const uint ProcessingProgressSuccessCount = 32u;

		internal const uint ProcessingProgressCancelCount = 33u;

		internal const uint ProcessingProgressFailureCount = 34u;
	}

	internal class Generic
	{
		internal const uint SessionType = 48u;

		internal const uint SessionTypeExcelDMAddins = 4u;

		internal const uint SessionTypeGeminiXLAddins = 5u;
	}

	public enum SessionName
	{
		DW = 1,
		ASMW,
		DMAddinsExcelClient,
		DMAddinsTableAnalytics,
		DMAddinsVisio,
		DMAddinsServerConfigurationTool,
		GeminiXLAddin
	}

	internal class ASMW
	{
		internal const uint MigrationStartCount = 35u;

		internal const uint MigrationSuccessCount = 36u;

		internal const uint MigrationCancelCount = 37u;

		internal const uint MigrationErrorCount = 38u;
	}

	internal class SSMS
	{
		internal enum ServerType
		{
			SqlServer = 1,
			AnalysisServer,
			SSIS,
			ReportingServer,
			SqlMobile
		}

		internal enum AuthType
		{
			Windows = 1,
			Sql,
			BasicDigest,
			Forms,
			Mobile
		}

		internal enum Source
		{
			ObjectExplorer = 1,
			QueryEditor,
			Profiler,
			TuningAdvisor
		}

		internal const uint ConnectionType = 184u;

		internal const uint ConnectionTypeWidth = 7u;
	}

	internal class XLClient
	{
		internal const uint XLClientExploreData = 345u;

		internal const uint XLClientPartitionData = 347u;

		internal const uint XLClientClassify = 348u;

		internal const uint XLClientEstimate = 349u;

		internal const uint XLClientCluster = 350u;

		internal const uint XLClientAssociate = 351u;

		internal const uint XLClientForecast = 352u;

		internal const uint XLClientCreateMiningStructure = 353u;

		internal const uint XLClientAddModel = 354u;

		internal const uint XLClientAccuracyChart = 355u;

		internal const uint XLClientClassificationMatrix = 356u;

		internal const uint XLClientProfitChart = 357u;

		internal const uint XLClientCrossValidation = 358u;

		internal const uint XLClientBrowse = 359u;

		internal const uint XLClientDocumentModel = 360u;

		internal const uint XLClientQueryBuilder = 361u;

		internal const uint XLClientManageModels = 362u;

		internal const uint DMAddinsConnectionManager = 363u;

		internal const uint DMAddinsTrace = 364u;

		internal const uint XLClientCleanDataOutliers = 380u;

		internal const uint XLClientCleanDataRelabel = 381u;

		internal const uint XLClientBestRegressors = 472u;
	}

	internal class XLAnalytics
	{
		internal const uint XLAnalyticsAnalyzeKeyInfluencers = 365u;

		internal const uint XLAnalyticsDetectCategories = 366u;

		internal const uint XLAnalyticsFillFromExample = 367u;

		internal const uint XLAnalyticsHighlightExceptions = 368u;

		internal const uint XLAnalyticsGoalSeek = 369u;

		internal const uint XLAnalyticsWhatIf = 370u;

		internal const uint XLAnalyticsPredictionCalculator = 371u;

		internal const uint XLAnalyticsShoppingBasketAnalysis = 372u;

		internal const uint DMAddinsConnectionManager = 363u;

		internal const uint DMAddinsTrace = 364u;

		internal const uint XLAnalyticsForecast = 382u;
	}

	internal class Visio
	{
		internal const uint VisioDependencyNetwork = 373u;

		internal const uint VisioDependencyNetworkAddItems = 374u;

		internal const uint VisioCluster = 375u;

		internal const uint VisioDecisionTrees = 376u;

		internal const uint DMAddinsConnectionManager = 363u;

		internal const uint DMAddinsTrace = 364u;
	}

	internal class ServerConfigurationTool
	{
		internal const uint DMAddinsGettingStarted = 377u;

		internal const uint DMAddinsServerConfiguration = 378u;

		internal const uint ReenableXLAddins = 379u;
	}

	public static class Gemini
	{
		public const uint GMAddinNoOfCores = 533u;

		public const uint GMAddinAvgRowsPerTable = 534u;

		public const uint GMAddinNoOfTablesLoaded = 536u;

		public const uint GMAddinDataSourceType = 535u;

		public const uint GMAddinNoOfDataSources = 537u;

		public const uint GMAddinNoOfPivotTables = 538u;

		public const uint GMAddinsStreamTableInfo = 539u;

		public const uint GMAddinAvgColumnsPerTable = 540u;

		public const uint GMAddinWorkbookSizeinKB = 541u;

		public const uint GMAddinPowerPivotLoaded = 691u;
	}
}
