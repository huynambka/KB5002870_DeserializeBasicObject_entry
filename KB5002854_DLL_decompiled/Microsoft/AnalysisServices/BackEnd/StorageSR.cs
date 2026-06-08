using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.AnalysisServices.BackEnd;

[CompilerGenerated]
internal class StorageSR
{
	[CompilerGenerated]
	public class Keys
	{
		public const string SimpleMessage = "SimpleMessage";

		public const string FileOpenError = "FileOpenError";

		public const string DataSourceNameIsReservedWordError = "DataSourceNameIsReservedWordError";

		public const string DataSourceNameContainsInvalidCharactersError = "DataSourceNameContainsInvalidCharactersError";

		public const string DataSourceNameIsSingleDotError = "DataSourceNameIsSingleDotError";

		public const string DataSourceNameIsEmpty = "DataSourceNameIsEmpty";

		public const string InitialCatalogNotExistExceptionMessage = "InitialCatalogNotExistExceptionMessage";

		public const string FailToConnectToServerExceptionMessage = "FailToConnectToServerExceptionMessage";

		public const string InitialCatalogNotFoundExceptionMessage = "InitialCatalogNotFoundExceptionMessage";

		public const string TableImportNotMatchCubeDataSource = "TableImportNotMatchCubeDataSource";

		public const string DuplicateNameInDSV = "DuplicateNameInDSV";

		public const string InvalidConnectionString = "InvalidConnectionString";

		public const string NoServerInConnectionString = "NoServerInConnectionString";

		public const string InvalidDataSourceID = "InvalidDataSourceID";

		public const string InvalidDsvID = "InvalidDsvID";

		public const string Totals = "Totals";

		public const string DuplicateColumnName = "DuplicateColumnName";

		public const string FilterAlreadyAddedToColumn = "FilterAlreadyAddedToColumn";

		public const string ColumnNotPartOfTable = "ColumnNotPartOfTable";

		public const string DuplicateTableName = "DuplicateTableName";

		public const string NotIMBISandbox = "NotIMBISandbox";

		public const string ColumnAlreadyAddedToTable = "ColumnAlreadyAddedToTable";

		public const string DefaultMeasureInMeasureGroupName = "DefaultMeasureInMeasureGroupName";

		public const string DefaultCountOfModelsMeasure = "DefaultCountOfModelsMeasure";

		public const string UnableToCreateSandbox = "UnableToCreateSandbox";

		public const string FailedToCreateDSV = "FailedToCreateDSV";

		public const string FailedToCreateADOMDConnection = "FailedToCreateADOMDConnection";

		public const string UnableToCreateCube = "UnableToCreateCube";

		public const string OperationCancelled = "OperationCancelled";

		public const string NestedTransactionsAreNotSupported = "NestedTransactionsAreNotSupported";

		public const string Critical_CannotBeginTransaction = "Critical_CannotBeginTransaction";

		public const string Critical_Deadlock_EngineLock = "Critical_Deadlock_EngineLock";

		public const string CartridgeDirectoryNotFound = "CartridgeDirectoryNotFound";

		public const string CartridgeDirectoryDoesntExists = "CartridgeDirectoryDoesntExists";

		public const string SandboxTransactionImpactUnknown = "SandboxTransactionImpactUnknown";

		public const string FailedToCreateDataSourceConnection = "FailedToCreateDataSourceConnection";

		public const string FailedToRetrieveData = "FailedToRetrieveData";

		public const string ProviderInformationMissing = "ProviderInformationMissing";

		public const string FailToConnectToServer = "FailToConnectToServer";

		public const string NoDBInConnectionString = "NoDBInConnectionString";

		public const string FailToDetermineServerNameVersion = "FailToDetermineServerNameVersion";

		public const string ConnectionIsNotOpened = "ConnectionIsNotOpened";

		public const string ProviderNotFound = "ProviderNotFound";

		public const string DataFeedCollectionNotExist = "DataFeedCollectionNotExist";

		public const string DataConnectionCannotbeNull = "DataConnectionCannotbeNull";

		public const string PrimaryKeyNotDefined = "PrimaryKeyNotDefined";

		public const string CompositeNotSupported = "CompositeNotSupported";

		public const string PrimaryKey_CannotBe_Removed = "PrimaryKey_CannotBe_Removed";

		public const string DuplicatePath = "DuplicatePath";

		public const string FailedToCreateRelationships = "FailedToCreateRelationships";

		public const string FailedToCreateRelationship_Engine = "FailedToCreateRelationship_Engine";

		public const string FailedToCreateRelationship_SelfReferential = "FailedToCreateRelationship_SelfReferential";

		public const string FailedToCreateRelationship_MultiplePath = "FailedToCreateRelationship_MultiplePath";

		public const string FailedToCreateRelationship_MultiplePathDueToBidirectional = "FailedToCreateRelationship_MultiplePathDueToBidirectional";

		public const string FailedToCreateRelationship_DuplicateRelationship = "FailedToCreateRelationship_DuplicateRelationship";

		public const string FailedToActivateRelationship_MultiplePath = "FailedToActivateRelationship_MultiplePath";

		public const string FailedToActivateRelationship_AnotherExists = "FailedToActivateRelationship_AnotherExists";

		public const string FailToDeleteRelationship = "FailToDeleteRelationship";

		public const string FailToSetUniquenessOnColumn = "FailToSetUniquenessOnColumn";

		public const string FailToLoadFilterData = "FailToLoadFilterData";

		public const string FailToLoadFilterDataWithReason = "FailToLoadFilterDataWithReason";

		public const string PrimaryKeyColumnCannotBeDeleted = "PrimaryKeyColumnCannotBeDeleted";

		public const string FailToDeleteColumns = "FailToDeleteColumns";

		public const string RenameDeleteRowNumberColumnNotAllowed = "RenameDeleteRowNumberColumnNotAllowed";

		public const string FailToDeleteTable = "FailToDeleteTable";

		public const string FailedToChangeColumnDataType = "FailedToChangeColumnDataType";

		public const string FailedToHideColumn = "FailedToHideColumn";

		public const string FailedToHideTable = "FailedToHideTable";

		public const string DefaultTableName = "DefaultTableName";

		public const string DefaultColumnName = "DefaultColumnName";

		public const string GeneratedColumnName = "GeneratedColumnName";

		public const string HtmlContentNotHaveTable = "HtmlContentNotHaveTable";

		public const string PushingDataToTableFailed = "PushingDataToTableFailed";

		public const string ClipboardTableDifferentRowLength = "ClipboardTableDifferentRowLength";

		public const string Error_CannotPasteToTableWithSource = "Error_CannotPasteToTableWithSource";

		public const string Error_FailToModifyTableStructure = "Error_FailToModifyTableStructure";

		public const string FailedToCreateTableSchema = "FailedToCreateTableSchema";

		public const string PastingDataSucceeded = "PastingDataSucceeded";

		public const string PastingDataCanceled = "PastingDataCanceled";

		public const string PastingDataFailed = "PastingDataFailed";

		public const string CreatingEmptyTable = "CreatingEmptyTable";

		public const string UpdatingTableStructure = "UpdatingTableStructure";

		public const string PastingData = "PastingData";

		public const string RelationshipLost = "RelationshipLost";

		public const string PasteFromGeminiNoColumnInfo = "PasteFromGeminiNoColumnInfo";

		public const string NumberOfRowsOverLimitWarning = "NumberOfRowsOverLimitWarning";

		public const string Error_UpgradePastedTables = "Error_UpgradePastedTables";

		public const string Starting = "Starting";

		public const string InProgress = "InProgress";

		public const string Done = "Done";

		public const string Canceling = "Canceling";

		public const string Canceled = "Canceled";

		public const string Failed = "Failed";

		public const string TransactionDescription_DetectingRelationships = "TransactionDescription_DetectingRelationships";

		public const string DataRefresh_ColumnMissing = "DataRefresh_ColumnMissing";

		public const string DataRefresh_OtherIssues = "DataRefresh_OtherIssues";

		public const string DataRefresh_MoreDetails = "DataRefresh_MoreDetails";

		public const string CalculatedColumnName = "CalculatedColumnName";

		public const string DefaultCalendarTableName = "DefaultCalendarTableName";

		public const string FiscalYearEndMonthMeasureName = "FiscalYearEndMonthMeasureName";

		public const string YearColName = "YearColName";

		public const string MonthNumberColumnName = "MonthNumberColumnName";

		public const string QuarterNumberColumnName = "QuarterNumberColumnName";

		public const string MonthColumnName = "MonthColumnName";

		public const string FiscalYearColumnName = "FiscalYearColumnName";

		public const string FiscalMonthNumberColumnName = "FiscalMonthNumberColumnName";

		public const string FiscalQuarterNumberColumnName = "FiscalQuarterNumberColumnName";

		public const string FiscalQuarterColumnName = "FiscalQuarterColumnName";

		public const string FiscalMonthColumnName = "FiscalMonthColumnName";

		public const string YYYY_MMColName = "YYYY_MMColName";

		public const string MMM_YYYYColName = "MMM_YYYYColName";

		public const string YYYY_QQColName = "YYYY_QQColName";

		public const string DayOfWeekNumberColumnName = "DayOfWeekNumberColumnName";

		public const string DayOfWeekColumnName = "DayOfWeekColumnName";

		public const string DateHierarchyName = "DateHierarchyName";

		public const string FiscalDateHierarchy = "FiscalDateHierarchy";

		public const string Execution_Mode_Not_Available = "Execution_Mode_Not_Available";

		public const string Execution_Mode_Low_Privilege = "Execution_Mode_Low_Privilege";

		public const string Execution_Mode_High_Privilege = "Execution_Mode_High_Privilege";

		public const string Implicit_Measure_Sum = "Implicit_Measure_Sum";

		public const string Implicit_Measure_Maximum = "Implicit_Measure_Maximum";

		public const string Implicit_Measure_Minimum = "Implicit_Measure_Minimum";

		public const string Implicit_Measure_Average = "Implicit_Measure_Average";

		public const string Implicit_Measure_Count = "Implicit_Measure_Count";

		public const string Implicit_Measure_DistinctCount = "Implicit_Measure_DistinctCount";

		public const string Implicit_Measure_Unknown = "Implicit_Measure_Unknown";

		public const string MeasureDescriptionInvalidException_Message = "MeasureDescriptionInvalidException_Message";

		public const string SyntaxErrorFromParser = "SyntaxErrorFromParser";

		public const string Kpi_GoalMeasureMissing = "Kpi_GoalMeasureMissing";

		public const string Measure_No_Table_Name = "Measure_No_Table_Name";

		public const string FormulaContainsInvalidCharacterSequence = "FormulaContainsInvalidCharacterSequence";

		public const string FormulaContainsInvalidCharacter = "FormulaContainsInvalidCharacter";

		public const string ConnectionHelper_ProcessStartFailed = "ConnectionHelper_ProcessStartFailed";

		public const string ConnectionHelper_InitializationTimeout = "ConnectionHelper_InitializationTimeout";

		public const string ServerModifierType_Workspace = "ServerModifierType_Workspace";

		public const string ServerModifierType_Deployment = "ServerModifierType_Deployment";

		public const string Error_Msg_IMBIMode = "Error_Msg_IMBIMode";

		public const string Error_Msg_ServerAdministrator = "Error_Msg_ServerAdministrator";

		public const string Error_Msg_CatalogAlreadyExists = "Error_Msg_CatalogAlreadyExists";

		public const string Error_Msg_BackupFileAlreadyExists = "Error_Msg_BackupFileAlreadyExists";

		public const string Error_Msg_ErrorSavingCatalog = "Error_Msg_ErrorSavingCatalog";

		public const string Error_Msg_ErrorSavingCatalogWithoutAccess = "Error_Msg_ErrorSavingCatalogWithoutAccess";

		public const string Error_Msg_ErrorSerializingCatalog = "Error_Msg_ErrorSerializingCatalog";

		public const string Error_Msg_ErrorAttachingCatalog = "Error_Msg_ErrorAttachingCatalog";

		public const string Error_Msg_ErrorDetachingCatalog = "Error_Msg_ErrorDetachingCatalog";

		public const string Error_Msg_ErrorDroppingCatalog = "Error_Msg_ErrorDroppingCatalog";

		public const string Error_Msg_InvalidXmla = "Error_Msg_InvalidXmla";

		public const string Error_Msg_ErrorExecutingXMLA = "Error_Msg_ErrorExecutingXMLA";

		public const string Error_Msg_UnableToReadFile = "Error_Msg_UnableToReadFile";

		public const string Error_Msg_ErrorConnectingToServer = "Error_Msg_ErrorConnectingToServer";

		public const string Error_Msg_RestoringCatalog = "Error_Msg_RestoringCatalog";

		public const string DuplicateHierarchyName = "DuplicateHierarchyName";

		public const string CategoryGeneral = "CategoryGeneral";

		public const string CategoryNumber = "CategoryNumber";

		public const string CategoryCurrency = "CategoryCurrency";

		public const string CategoryDate = "CategoryDate";

		public const string CategoryBoolean = "CategoryBoolean";

		public const string FormatText = "FormatText";

		public const string FormatGeneral = "FormatGeneral";

		public const string FormatNumberDecimal = "FormatNumberDecimal";

		public const string FormatNumberWhole = "FormatNumberWhole";

		public const string FormatCurrency = "FormatCurrency";

		public const string FormatPercentage = "FormatPercentage";

		public const string FormatScientific = "FormatScientific";

		public const string FormatBoolean = "FormatBoolean";

		public const string FormatCustom = "FormatCustom";

		public const string BasicDataTypeText = "BasicDataTypeText";

		public const string BasicDataTypeNumberDecimal = "BasicDataTypeNumberDecimal";

		public const string BasicDataTypeNumberNatural = "BasicDataTypeNumberNatural";

		public const string BasicDataTypeCurrency = "BasicDataTypeCurrency";

		public const string BasicDataTypeBoolean = "BasicDataTypeBoolean";

		public const string BasicDataTypeDateTime = "BasicDataTypeDateTime";

		public const string BasicDataTypeAuto = "BasicDataTypeAuto";

		public const string BasicDataTypeBinary = "BasicDataTypeBinary";

		public const string AutoDetectedDataType = "AutoDetectedDataType";

		public const string PreviewBinaryColumnText = "PreviewBinaryColumnText";

		public const string RealTime_CopyPastedDataNotSupported = "RealTime_CopyPastedDataNotSupported";

		public const string RealTime_UnsupportedProvider = "RealTime_UnsupportedProvider";

		public const string RealTime_MultipleSourcesNotSupported = "RealTime_MultipleSourcesNotSupported";

		public const string RealTime_MultiplePartitionsNotSupported = "RealTime_MultiplePartitionsNotSupported";

		public const string RealTime_MultiplePartitions = "RealTime_MultiplePartitions";

		public const string RealTime_SwitchFailed = "RealTime_SwitchFailed";

		public const string RealTime_CalculatedColumnNotSupported = "RealTime_CalculatedColumnNotSupported";

		public const string RealTime_SwitchEngineError = "RealTime_SwitchEngineError";

		public const string InMemory_SwitchFailedSamplePartitions = "InMemory_SwitchFailedSamplePartitions";

		public const string InMemorySamplePartitionsNotSupported = "InMemorySamplePartitionsNotSupported";

		public const string InMemorySamplePartitions = "InMemorySamplePartitions";

		public const string InMemory_SwitchEngineError = "InMemory_SwitchEngineError";

		public const string RealTime_UnsupportedSQLVersion = "RealTime_UnsupportedSQLVersion";

		public const string RoleLeveSecurity_DAXExpression_ShouldBe_Boolean = "RoleLeveSecurity_DAXExpression_ShouldBe_Boolean";

		public const string PartitionNeverProcessedText = "PartitionNeverProcessedText";

		public const string PartitionProcessedNotApplicable = "PartitionProcessedNotApplicable";

		public const string PartitionSourceTypeNotQuery = "PartitionSourceTypeNotQuery";

		public const string PartitionSourceTypeNotCalulated = "PartitionSourceTypeNotCalulated";

		public const string ColumnNotUnique = "ColumnNotUnique";

		public const string TransactionAlreadyInProgress = "TransactionAlreadyInProgress";

		public const string ModifyServerObjectOutsideTransaction = "ModifyServerObjectOutsideTransaction";

		public const string Critical_CannotBeginTransaction_Advanced = "Critical_CannotBeginTransaction_Advanced";

		public const string FailToConnectToServerExceptionMessage_Advanced = "FailToConnectToServerExceptionMessage_Advanced";

		public const string InvalidRelationship_ManyToManyNotSupported = "InvalidRelationship_ManyToManyNotSupported";

		public const string InvalidRelationship_SingleCrossFilterOnOneToOne = "InvalidRelationship_SingleCrossFilterOnOneToOne";

		public const string InvalidRelationship_OneEndNotUnique = "InvalidRelationship_OneEndNotUnique";

		public const string InvalidRelationship_CrossFilterDirectionBoth = "InvalidRelationship_CrossFilterDirectionBoth";

		public const string InvalidRelationship_NotManyToOne = "InvalidRelationship_NotManyToOne";

		public const string InvalidRelationship_KJInactive = "InvalidRelationship_KJInactive";

		public const string InvalidRelationship_RelationshipReversalRequired = "InvalidRelationship_RelationshipReversalRequired";

		public const string InvalidRelationship_OneToOneRequiresUpgrade = "InvalidRelationship_OneToOneRequiresUpgrade";

		public const string RelationshipNotFound = "RelationshipNotFound";

		public const string DefaultCalcTableName = "DefaultCalcTableName";

		public const string GeneratedCalcTableName = "GeneratedCalcTableName";

		public const string TransactionDescription_Upgrading = "TransactionDescription_Upgrading";

		public const string SortNonUniqueByUnique = "SortNonUniqueByUnique";

		public const string ServerModifierType_Source = "ServerModifierType_Source";

		public const string UpgradeStageStart = "UpgradeStageStart";

		public const string UpgradeStageRelations = "UpgradeStageRelations";

		public const string UpgradeStageMeasures = "UpgradeStageMeasures";

		public const string UpgradeStageKpis = "UpgradeStageKpis";

		public const string UpgradeStageFinishing = "UpgradeStageFinishing";

		public const string UpgradeStageHierarchies = "UpgradeStageHierarchies";

		public const string ColumnObjectType = "ColumnObjectType";

		public const string TableObjectType = "TableObjectType";

		public const string MeasureObjectType = "MeasureObjectType";

		public const string HierarchyObjectType = "HierarchyObjectType";

		public const string HierarchyLevelObjectType = "HierarchyLevelObjectType";

		public const string KPIObjectType = "KPIObjectType";

		public const string PerspectiveObjectType = "PerspectiveObjectType";

		public const string PerspectiveCollectionObjectType = "PerspectiveCollectionObjectType";

		public const string Translation_Added = "Translation_Added";

		public const string Translation_Skipped = "Translation_Skipped";

		public const string Translation_Overwritten = "Translation_Overwritten";

		public const string Translation_InvalidObject = "Translation_InvalidObject";

		public const string Translation_InvalidObjectLogMessage = "Translation_InvalidObjectLogMessage";

		public const string Translation_InvalidObjectErrorMessage = "Translation_InvalidObjectErrorMessage";

		public const string Translation_InvalidObjectErrorMessageNoLogFile = "Translation_InvalidObjectErrorMessageNoLogFile";

		public const string TargetServerPlatform_Warning_UnsupportedImpersonationMode = "TargetServerPlatform_Warning_UnsupportedImpersonationMode";

		public const string TargetServerPlatform_Warning_UnsupportedConnectionStringAuthentication = "TargetServerPlatform_Warning_UnsupportedConnectionStringAuthentication";

		public const string SystemTypeNotSupported = "SystemTypeNotSupported";

		public const string ExpectedASProvider = "ExpectedASProvider";

		public const string NativeOleDb = "NativeOleDb";

		public const string OleDbDataProvider = "OleDbDataProvider";

		public const string DefaultNoMeasuresDefinedMeasureName = "DefaultNoMeasuresDefinedMeasureName";

		public const string Kpi_GoalMeasureMissing_Advanced = "Kpi_GoalMeasureMissing_Advanced";

		public const string Error_Msg_DenaliServerOrHigher = "Error_Msg_DenaliServerOrHigher";

		public const string UpgradeStageTableFormats = "UpgradeStageTableFormats";

		public const string FailToRenameRole = "FailToRenameRole";

		private static ResourceManager resourceManager = new ResourceManager(typeof(StorageSR).FullName, typeof(StorageSR).Module.Assembly);

		private static CultureInfo _culture = null;

		public static CultureInfo Culture
		{
			get
			{
				return _culture;
			}
			set
			{
				_culture = value;
			}
		}

		private Keys()
		{
		}

		public static string GetString(string key)
		{
			return resourceManager.GetString(key, _culture);
		}

		public static string GetString(string key, object arg0)
		{
			return string.Format(CultureInfo.CurrentCulture, resourceManager.GetString(key, _culture), arg0);
		}

		public static string GetString(string key, object arg0, object arg1)
		{
			return string.Format(CultureInfo.CurrentCulture, resourceManager.GetString(key, _culture), arg0, arg1);
		}

		public static string GetString(string key, object arg0, object arg1, object arg2)
		{
			return string.Format(CultureInfo.CurrentCulture, resourceManager.GetString(key, _culture), arg0, arg1, arg2);
		}

		public static string GetString(string key, object arg0, object arg1, object arg2, object arg3)
		{
			return string.Format(CultureInfo.CurrentCulture, resourceManager.GetString(key, _culture), arg0, arg1, arg2, arg3);
		}

		public static string GetString(string key, object arg0, object arg1, object arg2, object arg3, object arg4, object arg5)
		{
			return string.Format(CultureInfo.CurrentCulture, resourceManager.GetString(key, _culture), arg0, arg1, arg2, arg3, arg4, arg5);
		}
	}

	public static CultureInfo Culture
	{
		get
		{
			return Keys.Culture;
		}
		set
		{
			Keys.Culture = value;
		}
	}

	public static string SimpleMessage => Keys.GetString("SimpleMessage");

	public static string DataSourceNameIsSingleDotError => Keys.GetString("DataSourceNameIsSingleDotError");

	public static string DataSourceNameIsEmpty => Keys.GetString("DataSourceNameIsEmpty");

	public static string InitialCatalogNotExistExceptionMessage => Keys.GetString("InitialCatalogNotExistExceptionMessage");

	public static string TableImportNotMatchCubeDataSource => Keys.GetString("TableImportNotMatchCubeDataSource");

	public static string DuplicateNameInDSV => Keys.GetString("DuplicateNameInDSV");

	public static string InvalidConnectionString => Keys.GetString("InvalidConnectionString");

	public static string NoServerInConnectionString => Keys.GetString("NoServerInConnectionString");

	public static string Totals => Keys.GetString("Totals");

	public static string NotIMBISandbox => Keys.GetString("NotIMBISandbox");

	public static string DefaultCountOfModelsMeasure => Keys.GetString("DefaultCountOfModelsMeasure");

	public static string OperationCancelled => Keys.GetString("OperationCancelled");

	public static string NestedTransactionsAreNotSupported => Keys.GetString("NestedTransactionsAreNotSupported");

	public static string Critical_CannotBeginTransaction => Keys.GetString("Critical_CannotBeginTransaction");

	public static string Critical_Deadlock_EngineLock => Keys.GetString("Critical_Deadlock_EngineLock");

	public static string CartridgeDirectoryNotFound => Keys.GetString("CartridgeDirectoryNotFound");

	public static string CartridgeDirectoryDoesntExists => Keys.GetString("CartridgeDirectoryDoesntExists");

	public static string SandboxTransactionImpactUnknown => Keys.GetString("SandboxTransactionImpactUnknown");

	public static string ProviderInformationMissing => Keys.GetString("ProviderInformationMissing");

	public static string NoDBInConnectionString => Keys.GetString("NoDBInConnectionString");

	public static string FailToDetermineServerNameVersion => Keys.GetString("FailToDetermineServerNameVersion");

	public static string ConnectionIsNotOpened => Keys.GetString("ConnectionIsNotOpened");

	public static string ProviderNotFound => Keys.GetString("ProviderNotFound");

	public static string DataConnectionCannotbeNull => Keys.GetString("DataConnectionCannotbeNull");

	public static string PrimaryKey_CannotBe_Removed => Keys.GetString("PrimaryKey_CannotBe_Removed");

	public static string DuplicatePath => Keys.GetString("DuplicatePath");

	public static string FailedToCreateRelationships => Keys.GetString("FailedToCreateRelationships");

	public static string FailToLoadFilterData => Keys.GetString("FailToLoadFilterData");

	public static string FailToDeleteColumns => Keys.GetString("FailToDeleteColumns");

	public static string RenameDeleteRowNumberColumnNotAllowed => Keys.GetString("RenameDeleteRowNumberColumnNotAllowed");

	public static string FailedToChangeColumnDataType => Keys.GetString("FailedToChangeColumnDataType");

	public static string FailedToHideColumn => Keys.GetString("FailedToHideColumn");

	public static string FailedToHideTable => Keys.GetString("FailedToHideTable");

	public static string DefaultTableName => Keys.GetString("DefaultTableName");

	public static string DefaultColumnName => Keys.GetString("DefaultColumnName");

	public static string HtmlContentNotHaveTable => Keys.GetString("HtmlContentNotHaveTable");

	public static string PushingDataToTableFailed => Keys.GetString("PushingDataToTableFailed");

	public static string ClipboardTableDifferentRowLength => Keys.GetString("ClipboardTableDifferentRowLength");

	public static string Error_CannotPasteToTableWithSource => Keys.GetString("Error_CannotPasteToTableWithSource");

	public static string Error_FailToModifyTableStructure => Keys.GetString("Error_FailToModifyTableStructure");

	public static string FailedToCreateTableSchema => Keys.GetString("FailedToCreateTableSchema");

	public static string PastingDataSucceeded => Keys.GetString("PastingDataSucceeded");

	public static string PastingDataCanceled => Keys.GetString("PastingDataCanceled");

	public static string PastingDataFailed => Keys.GetString("PastingDataFailed");

	public static string CreatingEmptyTable => Keys.GetString("CreatingEmptyTable");

	public static string UpdatingTableStructure => Keys.GetString("UpdatingTableStructure");

	public static string PastingData => Keys.GetString("PastingData");

	public static string PasteFromGeminiNoColumnInfo => Keys.GetString("PasteFromGeminiNoColumnInfo");

	public static string Starting => Keys.GetString("Starting");

	public static string InProgress => Keys.GetString("InProgress");

	public static string Done => Keys.GetString("Done");

	public static string Canceling => Keys.GetString("Canceling");

	public static string Canceled => Keys.GetString("Canceled");

	public static string Failed => Keys.GetString("Failed");

	public static string TransactionDescription_DetectingRelationships => Keys.GetString("TransactionDescription_DetectingRelationships");

	public static string DataRefresh_ColumnMissing => Keys.GetString("DataRefresh_ColumnMissing");

	public static string DataRefresh_OtherIssues => Keys.GetString("DataRefresh_OtherIssues");

	public static string DataRefresh_MoreDetails => Keys.GetString("DataRefresh_MoreDetails");

	public static string DefaultCalendarTableName => Keys.GetString("DefaultCalendarTableName");

	public static string FiscalYearEndMonthMeasureName => Keys.GetString("FiscalYearEndMonthMeasureName");

	public static string YearColName => Keys.GetString("YearColName");

	public static string MonthNumberColumnName => Keys.GetString("MonthNumberColumnName");

	public static string QuarterNumberColumnName => Keys.GetString("QuarterNumberColumnName");

	public static string MonthColumnName => Keys.GetString("MonthColumnName");

	public static string FiscalYearColumnName => Keys.GetString("FiscalYearColumnName");

	public static string FiscalMonthNumberColumnName => Keys.GetString("FiscalMonthNumberColumnName");

	public static string FiscalQuarterNumberColumnName => Keys.GetString("FiscalQuarterNumberColumnName");

	public static string FiscalQuarterColumnName => Keys.GetString("FiscalQuarterColumnName");

	public static string FiscalMonthColumnName => Keys.GetString("FiscalMonthColumnName");

	public static string YYYY_MMColName => Keys.GetString("YYYY_MMColName");

	public static string MMM_YYYYColName => Keys.GetString("MMM_YYYYColName");

	public static string YYYY_QQColName => Keys.GetString("YYYY_QQColName");

	public static string DayOfWeekNumberColumnName => Keys.GetString("DayOfWeekNumberColumnName");

	public static string DayOfWeekColumnName => Keys.GetString("DayOfWeekColumnName");

	public static string DateHierarchyName => Keys.GetString("DateHierarchyName");

	public static string FiscalDateHierarchy => Keys.GetString("FiscalDateHierarchy");

	public static string Execution_Mode_Not_Available => Keys.GetString("Execution_Mode_Not_Available");

	public static string Execution_Mode_Low_Privilege => Keys.GetString("Execution_Mode_Low_Privilege");

	public static string Execution_Mode_High_Privilege => Keys.GetString("Execution_Mode_High_Privilege");

	public static string Implicit_Measure_Sum => Keys.GetString("Implicit_Measure_Sum");

	public static string Implicit_Measure_Maximum => Keys.GetString("Implicit_Measure_Maximum");

	public static string Implicit_Measure_Minimum => Keys.GetString("Implicit_Measure_Minimum");

	public static string Implicit_Measure_Average => Keys.GetString("Implicit_Measure_Average");

	public static string Implicit_Measure_Count => Keys.GetString("Implicit_Measure_Count");

	public static string Implicit_Measure_DistinctCount => Keys.GetString("Implicit_Measure_DistinctCount");

	public static string Implicit_Measure_Unknown => Keys.GetString("Implicit_Measure_Unknown");

	public static string MeasureDescriptionInvalidException_Message => Keys.GetString("MeasureDescriptionInvalidException_Message");

	public static string SyntaxErrorFromParser => Keys.GetString("SyntaxErrorFromParser");

	public static string Kpi_GoalMeasureMissing => Keys.GetString("Kpi_GoalMeasureMissing");

	public static string Measure_No_Table_Name => Keys.GetString("Measure_No_Table_Name");

	public static string ConnectionHelper_ProcessStartFailed => Keys.GetString("ConnectionHelper_ProcessStartFailed");

	public static string ConnectionHelper_InitializationTimeout => Keys.GetString("ConnectionHelper_InitializationTimeout");

	public static string ServerModifierType_Workspace => Keys.GetString("ServerModifierType_Workspace");

	public static string ServerModifierType_Deployment => Keys.GetString("ServerModifierType_Deployment");

	public static string Error_Msg_CatalogAlreadyExists => Keys.GetString("Error_Msg_CatalogAlreadyExists");

	public static string Error_Msg_BackupFileAlreadyExists => Keys.GetString("Error_Msg_BackupFileAlreadyExists");

	public static string Error_Msg_ErrorSavingCatalogWithoutAccess => Keys.GetString("Error_Msg_ErrorSavingCatalogWithoutAccess");

	public static string Error_Msg_ErrorAttachingCatalog => Keys.GetString("Error_Msg_ErrorAttachingCatalog");

	public static string Error_Msg_ErrorDetachingCatalog => Keys.GetString("Error_Msg_ErrorDetachingCatalog");

	public static string Error_Msg_ErrorDroppingCatalog => Keys.GetString("Error_Msg_ErrorDroppingCatalog");

	public static string Error_Msg_InvalidXmla => Keys.GetString("Error_Msg_InvalidXmla");

	public static string Error_Msg_ErrorExecutingXMLA => Keys.GetString("Error_Msg_ErrorExecutingXMLA");

	public static string Error_Msg_UnableToReadFile => Keys.GetString("Error_Msg_UnableToReadFile");

	public static string Error_Msg_ErrorConnectingToServer => Keys.GetString("Error_Msg_ErrorConnectingToServer");

	public static string Error_Msg_RestoringCatalog => Keys.GetString("Error_Msg_RestoringCatalog");

	public static string CategoryGeneral => Keys.GetString("CategoryGeneral");

	public static string CategoryNumber => Keys.GetString("CategoryNumber");

	public static string CategoryCurrency => Keys.GetString("CategoryCurrency");

	public static string CategoryDate => Keys.GetString("CategoryDate");

	public static string CategoryBoolean => Keys.GetString("CategoryBoolean");

	public static string FormatText => Keys.GetString("FormatText");

	public static string FormatGeneral => Keys.GetString("FormatGeneral");

	public static string FormatNumberDecimal => Keys.GetString("FormatNumberDecimal");

	public static string FormatNumberWhole => Keys.GetString("FormatNumberWhole");

	public static string FormatCurrency => Keys.GetString("FormatCurrency");

	public static string FormatPercentage => Keys.GetString("FormatPercentage");

	public static string FormatScientific => Keys.GetString("FormatScientific");

	public static string FormatBoolean => Keys.GetString("FormatBoolean");

	public static string FormatCustom => Keys.GetString("FormatCustom");

	public static string BasicDataTypeText => Keys.GetString("BasicDataTypeText");

	public static string BasicDataTypeNumberDecimal => Keys.GetString("BasicDataTypeNumberDecimal");

	public static string BasicDataTypeNumberNatural => Keys.GetString("BasicDataTypeNumberNatural");

	public static string BasicDataTypeCurrency => Keys.GetString("BasicDataTypeCurrency");

	public static string BasicDataTypeBoolean => Keys.GetString("BasicDataTypeBoolean");

	public static string BasicDataTypeDateTime => Keys.GetString("BasicDataTypeDateTime");

	public static string BasicDataTypeAuto => Keys.GetString("BasicDataTypeAuto");

	public static string BasicDataTypeBinary => Keys.GetString("BasicDataTypeBinary");

	public static string PreviewBinaryColumnText => Keys.GetString("PreviewBinaryColumnText");

	public static string RealTime_MultipleSourcesNotSupported => Keys.GetString("RealTime_MultipleSourcesNotSupported");

	public static string RealTime_MultiplePartitionsNotSupported => Keys.GetString("RealTime_MultiplePartitionsNotSupported");

	public static string RealTime_SwitchFailed => Keys.GetString("RealTime_SwitchFailed");

	public static string InMemory_SwitchFailedSamplePartitions => Keys.GetString("InMemory_SwitchFailedSamplePartitions");

	public static string InMemorySamplePartitionsNotSupported => Keys.GetString("InMemorySamplePartitionsNotSupported");

	public static string RoleLeveSecurity_DAXExpression_ShouldBe_Boolean => Keys.GetString("RoleLeveSecurity_DAXExpression_ShouldBe_Boolean");

	public static string PartitionNeverProcessedText => Keys.GetString("PartitionNeverProcessedText");

	public static string PartitionProcessedNotApplicable => Keys.GetString("PartitionProcessedNotApplicable");

	public static string PartitionSourceTypeNotQuery => Keys.GetString("PartitionSourceTypeNotQuery");

	public static string PartitionSourceTypeNotCalulated => Keys.GetString("PartitionSourceTypeNotCalulated");

	public static string ColumnNotUnique => Keys.GetString("ColumnNotUnique");

	public static string TransactionAlreadyInProgress => Keys.GetString("TransactionAlreadyInProgress");

	public static string ModifyServerObjectOutsideTransaction => Keys.GetString("ModifyServerObjectOutsideTransaction");

	public static string Critical_CannotBeginTransaction_Advanced => Keys.GetString("Critical_CannotBeginTransaction_Advanced");

	public static string InvalidRelationship_KJInactive => Keys.GetString("InvalidRelationship_KJInactive");

	public static string InvalidRelationship_OneToOneRequiresUpgrade => Keys.GetString("InvalidRelationship_OneToOneRequiresUpgrade");

	public static string DefaultCalcTableName => Keys.GetString("DefaultCalcTableName");

	public static string TransactionDescription_Upgrading => Keys.GetString("TransactionDescription_Upgrading");

	public static string ServerModifierType_Source => Keys.GetString("ServerModifierType_Source");

	public static string UpgradeStageStart => Keys.GetString("UpgradeStageStart");

	public static string UpgradeStageRelations => Keys.GetString("UpgradeStageRelations");

	public static string UpgradeStageMeasures => Keys.GetString("UpgradeStageMeasures");

	public static string UpgradeStageKpis => Keys.GetString("UpgradeStageKpis");

	public static string UpgradeStageFinishing => Keys.GetString("UpgradeStageFinishing");

	public static string UpgradeStageHierarchies => Keys.GetString("UpgradeStageHierarchies");

	public static string ColumnObjectType => Keys.GetString("ColumnObjectType");

	public static string TableObjectType => Keys.GetString("TableObjectType");

	public static string MeasureObjectType => Keys.GetString("MeasureObjectType");

	public static string HierarchyObjectType => Keys.GetString("HierarchyObjectType");

	public static string HierarchyLevelObjectType => Keys.GetString("HierarchyLevelObjectType");

	public static string KPIObjectType => Keys.GetString("KPIObjectType");

	public static string PerspectiveObjectType => Keys.GetString("PerspectiveObjectType");

	public static string PerspectiveCollectionObjectType => Keys.GetString("PerspectiveCollectionObjectType");

	public static string Translation_InvalidObjectErrorMessageNoLogFile => Keys.GetString("Translation_InvalidObjectErrorMessageNoLogFile");

	public static string ExpectedASProvider => Keys.GetString("ExpectedASProvider");

	public static string NativeOleDb => Keys.GetString("NativeOleDb");

	public static string OleDbDataProvider => Keys.GetString("OleDbDataProvider");

	public static string DefaultNoMeasuresDefinedMeasureName => Keys.GetString("DefaultNoMeasuresDefinedMeasureName");

	public static string Kpi_GoalMeasureMissing_Advanced => Keys.GetString("Kpi_GoalMeasureMissing_Advanced");

	public static string UpgradeStageTableFormats => Keys.GetString("UpgradeStageTableFormats");

	protected StorageSR()
	{
	}

	public static string FileOpenError(string filename, string description)
	{
		return Keys.GetString("FileOpenError", filename, description);
	}

	public static string DataSourceNameIsReservedWordError(string name)
	{
		return Keys.GetString("DataSourceNameIsReservedWordError", name);
	}

	public static string DataSourceNameContainsInvalidCharactersError(string name, string invalidCharacters)
	{
		return Keys.GetString("DataSourceNameContainsInvalidCharactersError", name, invalidCharacters);
	}

	public static string FailToConnectToServerExceptionMessage(string dataSourceName)
	{
		return Keys.GetString("FailToConnectToServerExceptionMessage", dataSourceName);
	}

	public static string InitialCatalogNotFoundExceptionMessage(string dataSourceName)
	{
		return Keys.GetString("InitialCatalogNotFoundExceptionMessage", dataSourceName);
	}

	public static string InvalidDataSourceID(string dataSourceID)
	{
		return Keys.GetString("InvalidDataSourceID", dataSourceID);
	}

	public static string InvalidDsvID(string dsvID)
	{
		return Keys.GetString("InvalidDsvID", dsvID);
	}

	public static string DuplicateColumnName(string columnName, string tableName)
	{
		return Keys.GetString("DuplicateColumnName", columnName, tableName);
	}

	public static string FilterAlreadyAddedToColumn(string columnName)
	{
		return Keys.GetString("FilterAlreadyAddedToColumn", columnName);
	}

	public static string ColumnNotPartOfTable(string columnName, string tableName)
	{
		return Keys.GetString("ColumnNotPartOfTable", columnName, tableName);
	}

	public static string DuplicateTableName(string tableName)
	{
		return Keys.GetString("DuplicateTableName", tableName);
	}

	public static string ColumnAlreadyAddedToTable(string columnName, string tableName)
	{
		return Keys.GetString("ColumnAlreadyAddedToTable", columnName, tableName);
	}

	public static string DefaultMeasureInMeasureGroupName(string tableName)
	{
		return Keys.GetString("DefaultMeasureInMeasureGroupName", tableName);
	}

	public static string UnableToCreateSandbox(string reason)
	{
		return Keys.GetString("UnableToCreateSandbox", reason);
	}

	public static string FailedToCreateDSV(string reason)
	{
		return Keys.GetString("FailedToCreateDSV", reason);
	}

	public static string FailedToCreateADOMDConnection(string reason)
	{
		return Keys.GetString("FailedToCreateADOMDConnection", reason);
	}

	public static string UnableToCreateCube(string reason)
	{
		return Keys.GetString("UnableToCreateCube", reason);
	}

	public static string FailedToCreateDataSourceConnection(string reason)
	{
		return Keys.GetString("FailedToCreateDataSourceConnection", reason);
	}

	public static string FailedToRetrieveData(string tableName, string reason)
	{
		return Keys.GetString("FailedToRetrieveData", tableName, reason);
	}

	public static string FailToConnectToServer(string reason)
	{
		return Keys.GetString("FailToConnectToServer", reason);
	}

	public static string DataFeedCollectionNotExist(string datafeedcollection)
	{
		return Keys.GetString("DataFeedCollectionNotExist", datafeedcollection);
	}

	public static string PrimaryKeyNotDefined(string tableName)
	{
		return Keys.GetString("PrimaryKeyNotDefined", tableName);
	}

	public static string CompositeNotSupported(string tableName)
	{
		return Keys.GetString("CompositeNotSupported", tableName);
	}

	public static string FailedToCreateRelationship_Engine(string table1, string table2, string errorMsg)
	{
		return Keys.GetString("FailedToCreateRelationship_Engine", table1, table2, errorMsg);
	}

	public static string FailedToCreateRelationship_SelfReferential(string table)
	{
		return Keys.GetString("FailedToCreateRelationship_SelfReferential", table);
	}

	public static string FailedToCreateRelationship_MultiplePath(string table1, string table2, string excelVersion)
	{
		return Keys.GetString("FailedToCreateRelationship_MultiplePath", table1, table2, excelVersion);
	}

	public static string FailedToCreateRelationship_MultiplePathDueToBidirectional(string table1, string table2, string excelVersion)
	{
		return Keys.GetString("FailedToCreateRelationship_MultiplePathDueToBidirectional", table1, table2, excelVersion);
	}

	public static string FailedToCreateRelationship_DuplicateRelationship(string table1, string column1, string table2, string column2)
	{
		return Keys.GetString("FailedToCreateRelationship_DuplicateRelationship", table1, column1, table2, column2);
	}

	public static string FailedToActivateRelationship_MultiplePath(string table1, string table2, string excelVersion)
	{
		return Keys.GetString("FailedToActivateRelationship_MultiplePath", table1, table2, excelVersion);
	}

	public static string FailedToActivateRelationship_AnotherExists(string table1, string table2)
	{
		return Keys.GetString("FailedToActivateRelationship_AnotherExists", table1, table2);
	}

	public static string FailToDeleteRelationship(string col1, string col2)
	{
		return Keys.GetString("FailToDeleteRelationship", col1, col2);
	}

	public static string FailToSetUniquenessOnColumn(string col)
	{
		return Keys.GetString("FailToSetUniquenessOnColumn", col);
	}

	public static string FailToLoadFilterDataWithReason(string reason)
	{
		return Keys.GetString("FailToLoadFilterDataWithReason", reason);
	}

	public static string PrimaryKeyColumnCannotBeDeleted(string columnName)
	{
		return Keys.GetString("PrimaryKeyColumnCannotBeDeleted", columnName);
	}

	public static string FailToDeleteTable(string tableName)
	{
		return Keys.GetString("FailToDeleteTable", tableName);
	}

	public static string GeneratedColumnName(string name, string counter)
	{
		return Keys.GetString("GeneratedColumnName", name, counter);
	}

	public static string RelationshipLost(string table1, string column1, string table2, string column2, string column3, string table3)
	{
		return Keys.GetString("RelationshipLost", table1, column1, table2, column2, column3, table3);
	}

	public static string NumberOfRowsOverLimitWarning(int numberOfRows)
	{
		return Keys.GetString("NumberOfRowsOverLimitWarning", numberOfRows);
	}

	public static string Error_UpgradePastedTables(string reason)
	{
		return Keys.GetString("Error_UpgradePastedTables", reason);
	}

	public static string CalculatedColumnName(int index)
	{
		return Keys.GetString("CalculatedColumnName", index);
	}

	public static string FormulaContainsInvalidCharacterSequence(char found, char next)
	{
		return Keys.GetString("FormulaContainsInvalidCharacterSequence", found, next);
	}

	public static string FormulaContainsInvalidCharacter(char found)
	{
		return Keys.GetString("FormulaContainsInvalidCharacter", found);
	}

	public static string Error_Msg_IMBIMode(string serverName, string serverType)
	{
		return Keys.GetString("Error_Msg_IMBIMode", serverName, serverType);
	}

	public static string Error_Msg_ServerAdministrator(string serverName, string serverType)
	{
		return Keys.GetString("Error_Msg_ServerAdministrator", serverName, serverType);
	}

	public static string Error_Msg_ErrorSavingCatalog(string error)
	{
		return Keys.GetString("Error_Msg_ErrorSavingCatalog", error);
	}

	public static string Error_Msg_ErrorSerializingCatalog(string error)
	{
		return Keys.GetString("Error_Msg_ErrorSerializingCatalog", error);
	}

	public static string DuplicateHierarchyName(string name)
	{
		return Keys.GetString("DuplicateHierarchyName", name);
	}

	public static string AutoDetectedDataType(string dataTypeString)
	{
		return Keys.GetString("AutoDetectedDataType", dataTypeString);
	}

	public static string RealTime_CopyPastedDataNotSupported(string tableName)
	{
		return Keys.GetString("RealTime_CopyPastedDataNotSupported", tableName);
	}

	public static string RealTime_UnsupportedProvider(string dataSourceName)
	{
		return Keys.GetString("RealTime_UnsupportedProvider", dataSourceName);
	}

	public static string RealTime_MultiplePartitions(string tablename)
	{
		return Keys.GetString("RealTime_MultiplePartitions", tablename);
	}

	public static string RealTime_CalculatedColumnNotSupported(string tableName, string columnName)
	{
		return Keys.GetString("RealTime_CalculatedColumnNotSupported", tableName, columnName);
	}

	public static string RealTime_SwitchEngineError(string reason)
	{
		return Keys.GetString("RealTime_SwitchEngineError", reason);
	}

	public static string InMemorySamplePartitions(string tablename)
	{
		return Keys.GetString("InMemorySamplePartitions", tablename);
	}

	public static string InMemory_SwitchEngineError(string reason)
	{
		return Keys.GetString("InMemory_SwitchEngineError", reason);
	}

	public static string RealTime_UnsupportedSQLVersion(string datasourceName)
	{
		return Keys.GetString("RealTime_UnsupportedSQLVersion", datasourceName);
	}

	public static string FailToConnectToServerExceptionMessage_Advanced(string dataSourceName)
	{
		return Keys.GetString("FailToConnectToServerExceptionMessage_Advanced", dataSourceName);
	}

	public static string InvalidRelationship_ManyToManyNotSupported(string table1, string column1, string table2, string column2)
	{
		return Keys.GetString("InvalidRelationship_ManyToManyNotSupported", table1, column1, table2, column2);
	}

	public static string InvalidRelationship_SingleCrossFilterOnOneToOne(string table1, string column1, string table2, string column2)
	{
		return Keys.GetString("InvalidRelationship_SingleCrossFilterOnOneToOne", table1, column1, table2, column2);
	}

	public static string InvalidRelationship_OneEndNotUnique(string table, string column)
	{
		return Keys.GetString("InvalidRelationship_OneEndNotUnique", table, column);
	}

	public static string InvalidRelationship_CrossFilterDirectionBoth(string table1, string column1, string table2, string column2)
	{
		return Keys.GetString("InvalidRelationship_CrossFilterDirectionBoth", table1, column1, table2, column2);
	}

	public static string InvalidRelationship_NotManyToOne(string table1, string column1, string table2, string column2)
	{
		return Keys.GetString("InvalidRelationship_NotManyToOne", table1, column1, table2, column2);
	}

	public static string InvalidRelationship_RelationshipReversalRequired(string table1, string column1, string table2, string column2)
	{
		return Keys.GetString("InvalidRelationship_RelationshipReversalRequired", table1, column1, table2, column2);
	}

	public static string RelationshipNotFound(string table1, string column1, string table2, string column2)
	{
		return Keys.GetString("RelationshipNotFound", table1, column1, table2, column2);
	}

	public static string GeneratedCalcTableName(string name, string counter)
	{
		return Keys.GetString("GeneratedCalcTableName", name, counter);
	}

	public static string SortNonUniqueByUnique(string target, string source)
	{
		return Keys.GetString("SortNonUniqueByUnique", target, source);
	}

	public static string Translation_Added(string name)
	{
		return Keys.GetString("Translation_Added", name);
	}

	public static string Translation_Skipped(string name)
	{
		return Keys.GetString("Translation_Skipped", name);
	}

	public static string Translation_Overwritten(string name)
	{
		return Keys.GetString("Translation_Overwritten", name);
	}

	public static string Translation_InvalidObject(string value)
	{
		return Keys.GetString("Translation_InvalidObject", value);
	}

	public static string Translation_InvalidObjectLogMessage(string culture)
	{
		return Keys.GetString("Translation_InvalidObjectLogMessage", culture);
	}

	public static string Translation_InvalidObjectErrorMessage(string filepath)
	{
		return Keys.GetString("Translation_InvalidObjectErrorMessage", filepath);
	}

	public static string TargetServerPlatform_Warning_UnsupportedImpersonationMode(string dataSourceName)
	{
		return Keys.GetString("TargetServerPlatform_Warning_UnsupportedImpersonationMode", dataSourceName);
	}

	public static string TargetServerPlatform_Warning_UnsupportedConnectionStringAuthentication(string dataSourceName)
	{
		return Keys.GetString("TargetServerPlatform_Warning_UnsupportedConnectionStringAuthentication", dataSourceName);
	}

	public static string SystemTypeNotSupported(string typeName)
	{
		return Keys.GetString("SystemTypeNotSupported", typeName);
	}

	public static string Error_Msg_DenaliServerOrHigher(string serverName, string serverType)
	{
		return Keys.GetString("Error_Msg_DenaliServerOrHigher", serverName, serverType);
	}

	public static string FailToRenameRole(string oldName, string newName, string reason)
	{
		return Keys.GetString("FailToRenameRole", oldName, newName, reason);
	}
}
