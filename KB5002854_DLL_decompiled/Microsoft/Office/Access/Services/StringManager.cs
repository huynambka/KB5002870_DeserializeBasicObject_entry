using System;
using System.Globalization;
using System.Reflection;
using System.Resources;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services;

internal static class StringManager
{
	internal enum EncodingType
	{
		NoEncoding,
		HtmlEncoding,
		HtmlEncodingAllowSimpleTextFormatting,
		EcmaScriptStringLiteralEncoding
	}

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal enum StringId
	{
		Unknown = -1,
		BrandString_Moss_OfficeServer,
		BrandString_Moss_OfficeServerFull,
		BrandString_Moss_OfficeServerSharedServicesDatabase,
		BrandString_Moss_Copyright,
		BrandString_Moss_Wss,
		BrandString_Moss_WssFull,
		BrandString_Moss_AccessServices,
		BrandString_Moss_AccessDataSourceControl,
		BrandString_Moss_AccessFull,
		BrandString_Moss_Access,
		BrandString_Moss_SQLAzure,
		BrandString_Moss_SQLServer,
		InternalError,
		InternalError_Directive,
		InvalidValueForFieldMessage,
		AuthorizationException_NotMemberOfRole,
		SessionException_MaxSessionsPerUserExceeded,
		SessionException_MaxSessionsPerUserExceeded_Directive,
		GenericException_Caption,
		SessionException_RetryError,
		SessionException_RetryError_Directive,
		SessionException_MaxRequestDurationExceeded,
		SessionException_MaxRequestDurationExceeded_Caption,
		SessionException_ProductExpired,
		SessionException_NewWorkbookSessionTimeout,
		SessionException_NewWorkbookSessionTimeoutDirective,
		SessionException_NewWorkbookSessionTimeoutCaption,
		SessionException_GregorianCalendarHelperException,
		ValidationException_ValidationFailedCaption,
		DataException_CacheOperationInvalid,
		DataException_InvalidPageNumber,
		DataException_ConflictsEncounteredWhileUpdatingData,
		DataException_DeleteConflict,
		DataException_QueryParametersNotSupplied,
		DataException_GenericError,
		DataException_CacheFailureAfterSuccessfulCommit,
		FilterException_InvalidFilterExpression,
		AccessArgumentException_InvalidArgument,
		AccessArgumentException_NullArgument,
		TableException_CsdlDefinitionNotSupported,
		TableException_DuplicateColumnName,
		TableException_InvalidColumn,
		TableException_InvalidFieldInExpression,
		TableException_InvalidObjectInExpression,
		TableException_InvalidComputedColumnExpression,
		TableException_InvalidComputedColumnType,
		TableException_InvalidRequiredImageColumn,
		TableException_InvalidCheckConstraintExpression,
		TableException_TooManyIndexes,
		WebService_ObjectNotFound,
		WebService_ObjectSaveConflict,
		WebService_ObjectModifiedExternally,
		WebService_DeleteApplicationWithSubwebs,
		WebService_GetServerInformation_SiteDoesNotExist,
		WebService_CreateApplication_SiteDoesNotExist,
		WebService_UnsupportedCulture,
		WebService_SiteDoesNotExist,
		WebService_MustBeAuthorToDesign,
		WebService_ConflictingOperationInProgress,
		ExternalData_InvalidSource,
		ExternalData_InvalidSite,
		ExternalData_ComponentMissing,
		ExternalData_SourceAccessDenied,
		ExternalData_TooMuchData,
		ExternalData_TooManyWildcards,
		ExternalData_ParametersNotSupported,
		ExternalData_IncompatableCulture,
		ExternalData_RefreshDataSource,
		ExternalData_DuplicateColumns,
		ExternalData_LoadUserProfileDisabled,
		ExternalData_QueryFailed,
		DataConnectivity_FunctionalityDisabled,
		DataConnectivity_AllIPsNotSupported,
		DataConnectivity_IPRangeNotSupported,
		DataConnectivity_IPv6NotSupported,
		DataConnectivity_FirewallRuleLimitExceeded,
		DataConnectivity_NoUserConnectionAllowed,
		QueryException_Caption,
		QueryException_Directive,
		QueryException_AmbiguousJoins,
		QueryException_GenericAXLValidation,
		QueryException_AmbiguousSourceNamesProvided,
		QueryException_InvalidSourceNamesProvided,
		QueryException_AmbiguousAliasProvided,
		QueryException_InvalidObjectName,
		QueryException_OutputNotInGroupsOrPartOfAggregate,
		QueryException_ParameterTypeMismatch,
		QueryException_OrderNotInOutputs,
		OrderingException_InvalidSpecification,
		OrderingException_InvalidColumnName,
		MaxRecordsInTableExceeded,
		UnsupportedDatabaseCollation,
		NoDatabaseServersAvailableForCreate,
		NoSQLAuthDatabaseServersAvailableForCreate,
		NoApplicationDatabaseInformation,
		DatabaseServerLoginFailed,
		UnauthorizedReadAccessException,
		UnauthorizedWriteAccessException,
		AnonymousUserName,
		AlchemyUsersGroupName,
		AlchemyDesignersGroupName,
		AlchemyUsersGroupDescription,
		AlchemyDesignersGroupDescription,
		NoScript,
		BooleanTrueValue,
		BooleanFalseValue,
		DatabaseSizeWarnNotificationFormat,
		DatabaseSizeErrorNotificationFormat,
		DeprecationNotification,
		DeprecationNotification30,
		DeprecationNotification60,
		DeprecationNotificationExtension,
		MacroAction_CancelRecordChange,
		MacroAction_DeleteRecord,
		MacroAction_ExitForEachRecord,
		MacroAction_RaiseError,
		MacroAction_RunDataMacro,
		MacroAction_SetField,
		MacroAction_SetLocalVar,
		MacroAction_SendEmail,
		MacroAction_SetReturnVar,
		MacroAction_StopMacro,
		MacroAction_If,
		MacroAction_ElseIf,
		MacroAction_Else,
		MacroAction_CreateRecord,
		MacroAction_EditRecord,
		MacroAction_ForEachRecord,
		MacroAction_LookupRecord,
		EventDataMacro_OnInsert,
		EventDataMacro_OnUpdate,
		EventDataMacro_OnDelete,
		MacroError_SqlException,
		MacroCompilationException_InvalidAxl,
		MacroCompilationException_InvalidAction,
		MacroCompilationException_InvalidEventName,
		MacroCompilationException_InvalidActionArgument,
		MacroCompilationException_MissingDataMacroParameter,
		MacroCompilationException_RequiredArgumentMissing,
		MacroCompilationException_ArgumentValueNotSpecified,
		MacroCompilationException_InvalidParameter,
		MacroCompilationException_InvalidQueryParameter,
		MacroCompilationException_MacroCallStackDepthExceeded,
		MacroCompilationException_VariableNameCollision,
		MacroCompilationException_EmptyConditionalBlock,
		MacroCompilationException_EmptyLookupRecordBlock,
		MacroCompilationException_UpdateOnDeletedRecord,
		MacroCompilationException_UpdateRecordInNDM,
		MacroCompilationException_UpdateOnReadonlyQuery,
		MacroCompilationException_UpdateOnReadonlyField,
		MacroCompilationException_InvalidAlias,
		MacroCompilationException_InvalidIdentifier,
		MacroCompilationException_InvalidVariableName,
		SettingException_ValidationFailed,
		SettingException_ValidationFailed_Caption,
		SettingException_ServiceApplicationName_NotFound,
		SettingException_ServiceApplicationId_NotFound,
		SettingException_ServiceApplicationProxyName_NotFound,
		ProvisioningException_Provision_Generic,
		ProvisioningException_ApplicationAlreadyExists,
		ProvisioningException_InstallationTimeout,
		ProvisioningException_Provision_SecureStoreIsRequiredAndMissing,
		ProvisioningException_AccSrvNotSupportedBySite,
		CmdLet_ApplicationPool_NotFound,
		CmdLet_AccessService_DBAlreadyExists,
		CmdLet_AccessService_ApplicationAlreadyExists,
		CmdLet_AccessService_ServerInUse,
		CmdLet_GetSPAccessServicesDatabase_SiteIsLocked,
		ManagementUI_InvalidValue_ErrorMessage,
		ManagementUI_ServiceAdmin_Page_Description,
		ManagementUI_SettingsPage_Page_Title,
		ManagementUI_SettingsPage_Page_TitleInTitle,
		ManagementUI_SessionManagement_Title,
		ManagementUI_SessionManagement_Description,
		ManagementUI_MemoryUtilization_Title,
		ManagementUI_MemoryUtilization_Description,
		ManagementUI_SessionManagementGroup_MaxRequestDuration_LabelText,
		ManagementUI_SessionManagementGroup_LogicalServerBuffer_Description,
		ManagementUI_SessionManagementGroup_MaxDatabasesPerLogicalServer_Description,
		ManagementUI_SessionManagementGroup_MaxRequestDuration_Description,
		ManagementUI_SessionManagementGroup_MaxRequestDuration_ExampleText,
		ManagementUI_SessionManagementGroup_MaxSessionsPerUser_LabelText,
		ManagementUI_SessionManagementGroup_MaxSessionsPerUser_Description,
		ManagementUI_SessionManagementGroup_MaxSessionsPerUser_ExampleText,
		ManagementUI_SessionManagementGroup_MaxSessionsPerAnonymousUser_LabelText,
		ManagementUI_SessionManagementGroup_MaxSessionsPerAnonymousUser_Description,
		ManagementUI_SessionManagementGroup_MaxSessionsPerAnonymousUser_ExampleText,
		ManagementUI_SessionManagementGroup_CacheTimeout_LabelText,
		ManagementUI_SessionManagementGroup_CacheTimeout_Description,
		ManagementUI_SessionManagementGroup_CacheTimeout_ExampleText,
		ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_LabelText,
		ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_Description,
		ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_ExampleText,
		ManagementUI_TablesAndQueriesGroup_QueryTimeout_LabelText,
		ManagementUI_TablesAndQueriesGroup_QueryTimeout_Description,
		ManagementUI_TablesAndQueriesGroup_QueryTimeout_ExampleText,
		ManagementUI_ApplicationDatabase_InsufficientAccess,
		ManagementUI_ApplicationDatabase_UnsupportedVersion,
		ManagementUI_ApplicationDatabase_ServerNotFound,
		ManagementUI_ApplicationDatabase_SqlAuthDisabled,
		ManagementUI_ApplicationDatabase_FtsNotInstalled,
		DataSourceControl_SPContextRequired,
		Administration_Services_Application_TypeName,
		Administration_Services_Description,
		Administration_Services_IBackupRestore_Description,
		Administration_Services_IBackupRestore_Application_Description,
		Administration_Services_ApplicationProxy_Name,
		Administration_Services_ApplicationProxy_TypeName,
		Administration_Services_ApplicationProxy_Description,
		Administration_CreateApplication_ApplicationName_AlreadyUsed,
		Administration_CreateApplication_Failed,
		Administration_ApplicationRetrieval_UnableToObtainSPServiceOrInstances,
		Administration_ApplicationRetrieval_UnableToObtainAccessWebServiceInstance,
		Administration_ApplicationRetrieval_NoAccessWebServiceApplicationInProxy,
		Administration_ApplicationRetrieval_NoServiceContext,
		Administration_ApplicationRetrieval_NoDefaultAccessWebServiceApplicationProxy,
		Administration_ApplicationRetrieval_AccessWebServiceApplicationNotOnline,
		Administration_ApplicationRetrieval_FailedToRetrieveAccessServiceApplication,
		HelpText_Generic,
		FormException_GenericAXLValidation,
		FormException_Directive,
		FormException_Caption,
		UpgradeException_UnrecognizedVersion,
		UpgradeException_UpgradeFailed,
		UpgradeException_AnotherUpgradeInProgress,
		VersionException_ServerNotCompatibleWithClient,
		VersionException_ApplicationNotCompatibleWithClient,
		VersionException_ApplicationNotCompatibleWithServer,
		Powershell_ApplicationDatabase_InsufficientAccess,
		Powershell_ApplicationDatabase_UnsupportedVersion,
		Powershell_ApplicationDatabase_ServerNotFound,
		Powershell_ApplicationDatabase_SqlAuthDisabled,
		Powershell_ApplicationDatabase_FtsNotInstalled,
		Powershell_AccessServicesDatabasePipeBind_Application_NotFound,
		Powershell_AccessServicesDatabaseServerPipeBind_ApplicationServer_NotFound,
		Powershell_AccessServicesDatabaseServerGroupPipeBind_ApplicationServer_NotFound,
		Powershell_AccessServicesDatabasePipeBind_Application_NotSupplied,
		Powershell_AccessServicesDatabaseServerPipeBind_ApplicationServer_NotSupplied,
		Powershell_AccessServicesDatabaseServerGroupPipeBind_ApplicationServer_NotSupplied,
		Powershell_NewAccessServicesDatabaseServer_ApplicationServer_AlreadyExists,
		Powershell_SetAccessServicesDatabaseServer_FailoverWithoutSecondary,
		Powershell_SetAccessServicesDatabaseServer_SecondaryRemovalWithFailover,
		Powershell_AccessServicesWebServiceApplicationPipeBind_ApplicationServer_NotFound,
		Powershell_AccessServicesWebServiceApplicationPipeBind_ApplicationServer_NotSupplied,
		Powershell_SPServiceContextPipeBind_ServiceContext_NotSupplied,
		Powershell_SPServiceContextPipeBind_ServiceContext_NotFound,
		Powershell_SPServiceContextPipeBind_ServiceContext_NoAccessServicesProxy,
		Powershell_SPServiceContextPipeBind_ServiceContext_NoAccessServicesApplication,
		Powershell_ResetSPAccessServicesDatabasePassword_UpdatingPasswordProgress,
		Powershell_ResetSPAccessServicesDatabasePassword_UpdatingPasswordStatusUpdating,
		Powershell_ResetSPAccessServicesDatabasePassword_UpdatingPasswordStatusUpdated,
		TemplateException_NotCompatible,
		TemplateException_FileSizeExceeded,
		TemplateException_ImageSizeExceeded,
		TemplateException_ImageTypeUnsupported,
		TemplateException_FailedToExtractApp,
		TemplateException_FailedToParseVersion,
		TemplateException_UnsupportedOrDependencies,
		ValidateApplicationException_InvalidUserObjectDefinition,
		ValidateApplicationException_InvalidEventDatamacroDefinition,
		AccessSqlException_GenericError,
		AccessSqlException_CalculationCannotbeStored,
		AccessSqlException_ObjectNotFound,
		AccessSqlException_PermissionDenied,
		AccessSqlException_DuplicateConstraintValue,
		AccessSqlException_NoQueryParameters,
		AccessSqlException_FieldNoValue,
		AccessSqlException_FieldNoValueDesignTime,
		AccessSqlException_InvalidFieldName,
		AccessSqlException_InvalidObjectName,
		AccessSqlException_ObjectAlreadyExists,
		AccessSqlException_MissingExpressionInAggregateFunction,
		AccessSqlException_DataTypeConversionMismatch,
		AccessSqlException_InvalidLengthParameter,
		AccessSqlException_IncompatibleTypeChange_TableSave,
		AccessSqlException_IncompatibleDataChange_TableSave,
		AccessSqlException_ErrorMessage,
		AccessSqlException_SqlConnectionTimeout,
		AccessSqlException_SqlError102,
		AccessSqlException_SqlError107,
		AccessSqlException_SqlError128,
		AccessSqlException_SqlError130,
		AccessSqlException_SqlError192,
		AccessSqlException_SqlError201,
		AccessSqlException_SqlError206,
		AccessSqlException_SqlError209,
		AccessSqlException_SqlError214,
		AccessSqlException_SqlError217,
		AccessSqlException_SqlError229,
		AccessSqlException_SqlError241,
		AccessSqlException_SqlError245,
		AccessSqlException_SqlError256,
		AccessSqlException_SqlError257,
		AccessSqlException_SqlError260,
		AccessSqlException_SqlError271,
		AccessSqlException_SqlError289,
		AccessSqlException_SqlError402,
		AccessSqlException_SqlError403,
		AccessSqlException_SqlError421,
		AccessSqlException_SqlError535,
		AccessSqlException_SqlError542,
		AccessSqlException_SqlError547_CheckConstraint_Runtime,
		AccessSqlException_SqlError547_CheckConstraint_Design_Table,
		AccessSqlException_SqlError547_CheckConstraint_Design_Column,
		AccessSqlException_SqlError547_ForeignKey_RuntimeInsertUpdate,
		AccessSqlException_SqlError547_ForeignKey_RuntimeDelete,
		AccessSqlException_SqlError547_ForeignKey_Design,
		AccessSqlException_SqlError1004,
		AccessSqlException_SqlError1715,
		AccessSqlException_SqlError1759,
		AccessSqlException_SqlError1765,
		AccessSqlException_SqlError1778,
		AccessSqlException_SqlError1785,
		AccessSqlException_SqlError1919,
		AccessSqlException_SqlError2114,
		AccessSqlException_SqlError2364,
		AccessSqlException_SqlError2365,
		AccessSqlException_SqlError2812,
		AccessSqlException_SqlError3250,
		AccessSqlException_SqlError3623,
		AccessSqlException_SqlError3726,
		AccessSqlException_SqlError3906,
		AccessSqlException_SqlError4121,
		AccessSqlException_SqlError4145,
		ExpressionBooleanBitMismatch,
		AccessSqlException_SqlError4405,
		AccessSqlException_SqlError4429,
		AccessSqlException_SqlError4506,
		AccessSqlException_SqlError4511,
		AccessSqlException_SqlError4901,
		AccessSqlException_SqlError4922,
		AccessSqlException_SqlError4924,
		AccessSqlException_SqlError5074,
		AccessSqlException_SqlError7704,
		AccessSqlException_SqlError8114,
		AccessSqlException_SqlError8115,
		AccessSqlException_SqlError8116,
		AccessSqlException_SqlError8117,
		AccessSqlException_SqlError8134,
		AccessSqlException_SqlError8152,
		AccessSqlException_SqlError9810,
		AccessSqlException_SqlError17142,
		AccessSqlException_SqlError40544,
		AccessSqlException_SqlError40682,
		AccessSqlException_CustomError50001,
		AccessSqlException_CustomError50003,
		AccessSqlException_CustomError50005,
		AccessSqlException_CustomError50010,
		AuthorizationException_ServerReadOnly,
		ObjectAlreadyExists,
		SiteMenu_SiteSettings,
		SiteMenu_ShareThisSite,
		SiteMenu_OpenInAccess,
		SiteMenu_ExportToSharePointList,
		SiteMenu_SitePermissions,
		SiteMenu_NavigateUp,
		SiteMenu_TrustThisLocation,
		SiteMenu_AppsForOffice,
		SiteMenu_OpenInAlchemy,
		AccessRenameException_OpenDependentObjects,
		AccessRenameException_ObjectRenameDisallowed,
		AccessRenameException_OnDeployNameTaken,
		AccessFeature_OnDeployMacroUnsupported,
		MacroCompilationException_ParametersDisallowedInOnDeploy,
		AccessEditedAppCantUpgrade,
		AccessUpdateException_OpenDependentObjects,
		WelcomeBackMessage,
		PleaseTryAgainMessage,
		DatabaseStorage_RestoreInProgress,
		DatabaseStorage_RestoreError,
		Description_ResponseTimeUsageProvider,
		Description_AppDatabaseUsageProvider,
		Description_AccessServicesMonitorUsageProvider,
		Description_AccessServicesMonitorTimerJob,
		Title_AccessServicesMonitorTimerJob,
		Description_AccessServicesResourceConsumptionProvider,
		Title_SqlConnectionStatsProvider,
		Description_SqlConnectionStatsProvider,
		Title_SqlConnectionStatsUsageProvider,
		Description_SqlConnectionStatsUsageProvider,
		Title_DatabaseOperationUsageProvider,
		Description_DatabaseOperationUsageProvider,
		Title_SqlEventLogProvider,
		Description_SqlEventLogProvider,
		Title_SqlEventLogUsageProvider,
		Description_SqlEventLogUsageProvider,
		PreviewModeError_Title,
		PreviewModeError_Description,
		AccessOffError,
		AccessDisallowNewAppError,
		AccessDeprecationLinkText,
		AccessServicesDisabledException,
		AccessServicesExtensionException,
		ViewInExcelTooMuchData,
		AlchemyListDisplayNameSuffixForServer,
		AlchemyListViewNameSuffixForServer,
		AlchemyDatasheetViewNameSuffixForServer,
		AlchemyDefaultFormNameForServer,
		AlchemyEntryFormNameForServer,
		AlchemyListDisplayNameForServer,
		AlchemyEntryFormNameForApprovalsOnServer,
		AlchemyListDisplayNameForApprovalsOnServer,
		DesignerPageTemplateApproval,
		DesignerPageTemplateList,
		ApprovalRejectedStatus,
		ApprovalCompletedStatus,
		ApprovalEmailHeader,
		ApprovalEmailSectionDetails,
		ApprovalEmailSectionProgress,
		ApprovalEmailGreeting,
		ApprovalEmailAdvanceMessage,
		ApprovalEmailRejectMessage,
		ApprovalEmailResubmitMessage,
		ApprovalEmailViewRequestMessage,
		ApprovalEmailViewRequestLink,
		ApprovalEmailResubmitHint,
		ApprovalEmailStagePending,
		ApprovalEmailStageRejected,
		ApprovalEmailStageApproved,
		ApprovalEmailStageSubmitted,
		ApprovalEmailProcessCompletedContent,
		Title_AccessServicesExportToSharePointListTimerJob,
		Description_AccessServicesExportToSharePointListTimerJob,
		ExportToSharePointList_SiteNameExtension_Exported,
		ExportToSharePointList_PreconditionInvalid_UserPermission,
		ExportToSharePointList_ProgressLog_ListIdentifier,
		ExportToSharePointList_ProgressLog_WorkItemAdded,
		ExportToSharePointList_ProgressLog_ExportStarted,
		ExportToSharePointList_ProgressLog_ExportStartFailed,
		ExportToSharePointList_ProgressLog_AllComplete,
		ExportToSharePointList_ProgressLog_AllCompleteWithError,
		ExportToSharePointList_ProgressLog_CategoryInformation,
		ExportToSharePointList_ProgressLog_CategoryAttention,
		ExportToSharePointList_ProgressLog_CategoryWarning,
		ExportToSharePointList_ProgressLog_CategoryError,
		ExportToSharePointList_ProgressLog_CategoryNotSupported,
		ExportToSharePointList_ProgressLog_Started,
		ExportToSharePointList_ProgressLog_Done,
		ExportToSharePointList_ProgressLog_PrepareSharePointList_Title,
		ExportToSharePointList_ProgressLog_PrepareSharePointList_Description_Created,
		ExportToSharePointList_ProgressLog_PrepareSharePointList_Description_Failed,
		ExportToSharePointList_ProgressLog_PrepareSharePointFields_Title,
		ExportToSharePointList_ProgressLog_PrepareSharePointFields_Description_Done,
		ExportToSharePointList_ProgressLog_PrepareSharePointFields_Description_NotSupported,
		ExportToSharePointList_ProgressLog_PrepareSharePointFields_Description_CalculatedNotSupported,
		ExportToSharePointList_ProgressLog_PrepareSharePointFields_Description_FieldCreationFailed,
		ExportToSharePointList_ProgressLog_PrepareSharePointFields_Description_Failed,
		ExportToSharePointList_ProgressLog_ExportImages_Title,
		ExportToSharePointList_ProgressLog_ExportImages_Description_FailedPictureLibrary,
		ExportToSharePointList_ProgressLog_ExportImages_Description_ImagesWithSameName,
		ExportToSharePointList_ProgressLog_ExportImages_Description_FailedSaveImage,
		ExportToSharePointList_ProgressLog_ExportImages_Description_Progress,
		ExportToSharePointList_ProgressLog_ExportImages_Description_Done,
		ExportToSharePointList_ProgressLog_ExportData_Title,
		ExportToSharePointList_ProgressLog_ExportData_Description_NoList,
		ExportToSharePointList_ProgressLog_ExportData_Description_NoData,
		ExportToSharePointList_ProgressLog_ExportData_Description_UnableToCreateItem,
		ExportToSharePointList_ProgressLog_ExportData_Description_UnableToUpdateItem,
		ExportToSharePointList_ProgressLog_ExportData_Description_UnableToExportColumnData,
		ExportToSharePointList_ProgressLog_ExportData_Description_ProgressRows,
		ExportToSharePointList_ProgressLog_ExportData_Description_ProgressTables,
		ExportToSharePointList_ProgressLog_TransferLookup_Title,
		ExportToSharePointList_ProgressLog_TransferLookup_Description_NotSupportedColumn,
		ExportToSharePointList_ProgressLog_TransferLookup_Description_UnableToResolveLookup,
		ExportToSharePointList_ProgressLog_TransferLookup_Description_ProgressItems,
		ExportToSharePointList_ProgressLog_TransferLookup_Description_ProgressFields,
		ExportToSharePointList_ProgressLog_TransferLookup_Description_ProgressLists,
		ExportToSharePointList_ProgressLog_SwitchToSharePointID_Title,
		ExportToSharePointList_ProgressLog_SwitchToSharePointID_Description_ShowIDField,
		ExportToSharePointList_ProgressLog_SwitchToSharePointID_Description_HideIdentityColumn,
		ExportToSharePointList_ProgressLog_TextTruncated_Title,
		ExportToSharePointList_ProgressLog_TextTruncated_Description,
		ExportToSharePointList_ProgressLog_CurrencyNotSupported_Title,
		ExportToSharePointList_ProgressLog_CurrencyNotSupported_Description,
		ExportToSharePointList_Notification_Started,
		ExportToSharePointList_Notification_StartFailed,
		ExportToSharePointList_Notification_Completed,
		ExportToSharePointList_Notification_CompletedWithError,
		ExportToSharePointList_Notification_SiteForExport,
		ExportToSharePointList_Notification_ProgressListForExport,
		ExportToSharePointList_Notification_IssuesFoundToExportApp,
		ExportToSharePointList_Notification_IssuesLoggedToProgressLog,
		Title_AccessServicesPackageAppTimerJob,
		Description_AccessServicesPackageAppTimerJob,
		PackageApp_Notification_Completed,
		PackageApp_Notification_MessageToAuthor,
		PackageApp_Notification_AccessRetired,
		PackageApp_Notification_AppPackageDocumentLibrary
	}

	private static readonly SPResourceManager s_resourceManager = new SPResourceManager("Strings", typeof(StringManager).Assembly);

	private static readonly string[] s_stringIdNames = Enum.GetNames(typeof(StringId));

	internal static bool Initialized
	{
		get
		{
			if (s_resourceManager != null)
			{
				return s_stringIdNames != null;
			}
			return false;
		}
	}

	internal static string GetString(StringId id, params object[] args)
	{
		return GetStringWithUICulture(CultureInfo.CurrentUICulture, id, EncodingType.NoEncoding, args);
	}

	internal static string GetStringWithUICulture(CultureInfo uiCulture, StringId id, params object[] args)
	{
		return GetStringWithUICulture(uiCulture, id, EncodingType.NoEncoding, args);
	}

	internal static string GetStringWithUICulture(CultureInfo uiCulture, StringId id, EncodingType encodingType, params object[] args)
	{
		VerifyState();
		try
		{
			string resourceString = GetResourceString(uiCulture, id);
			resourceString = ProcessArgsWithUICulture(uiCulture, resourceString, args);
			return Encode(resourceString, encodingType);
		}
		catch (Exception ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Failed to load or format string Id {0} for culture {1}: {2}", new object[3]
			{
				id,
				CultureInfo.CurrentUICulture.Name,
				ex
			});
			ULS.SendTraceTag(859074417u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, text);
			throw new InvalidOperationException(text, ex);
		}
	}

	internal static string ProcessArgs(string resourceString, object[] args)
	{
		return ProcessArgsWithUICulture(CultureInfo.CurrentUICulture, resourceString, args);
	}

	internal static string ProcessArgsWithUICulture(CultureInfo uiCulture, string resourceString, object[] args)
	{
		bool flag = args != null && args.Length > 0;
		bool flag2 = resourceString.Contains("{9:");
		if (!flag && !flag2)
		{
			return resourceString;
		}
		object[] array = args;
		if (flag2)
		{
			if (flag)
			{
				int num = ((args.Length < 10) ? 10 : args.Length);
				array = new object[num];
				Array.Copy(args, 0, array, 0, args.Length);
			}
			else
			{
				array = new object[10];
			}
			array[9] = BrandStrings.Singleton;
		}
		return string.Format(uiCulture, resourceString, array);
	}

	internal static string Encode(string resourceString, EncodingType encodingType)
	{
		string s = resourceString;
		switch (encodingType)
		{
		case EncodingType.HtmlEncoding:
			s = Encoding.HtmlEncode(resourceString);
			break;
		case EncodingType.EcmaScriptStringLiteralEncoding:
			s = Encoding.EcmaScriptStringLiteralEncode(resourceString);
			break;
		}
		return ReplaceFormattingBraces(s, encodingType);
	}

	internal static string ReplaceFormattingBraces(string s, EncodingType encodingType)
	{
		if (string.IsNullOrEmpty(s))
		{
			return s;
		}
		string text = s;
		switch (encodingType)
		{
		case EncodingType.HtmlEncoding:
		case EncodingType.HtmlEncodingAllowSimpleTextFormatting:
			text = text.Replace("{", "&#123;");
			text = text.Replace("}", "&#125;");
			break;
		case EncodingType.EcmaScriptStringLiteralEncoding:
			text = text.Replace("{", "\\u007b;");
			text = text.Replace("}", "\\u007d;");
			break;
		}
		return text;
	}

	private static string GetResourceString(CultureInfo uiCulture, StringId id)
	{
		return ((ResourceManager)(object)s_resourceManager).GetString(s_stringIdNames[(int)id], uiCulture);
	}

	private static void VerifyState()
	{
		if (!Initialized)
		{
			throw new InvalidOperationException("The string manager has not been properly initialized.");
		}
	}
}
