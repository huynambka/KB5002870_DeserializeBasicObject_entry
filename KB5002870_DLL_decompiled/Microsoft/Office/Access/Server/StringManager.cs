using System;
using System.Globalization;
using System.Reflection;
using System.Resources;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server;

internal static class StringManager
{
	internal enum EncodingType
	{
		NoEncoding,
		HtmlEncoding,
		HtmlEncodingAllowSimpleTextFormatting,
		EcmaScriptStringLiteralEncoding
	}

	private static class NonLocalizedStrings
	{
		internal const string DefaultString = "";

		internal const string FailedToInit = "Failed to initialize the string manager.";

		internal const string FailedToLoadOrFormatString = "Failed to load or format string Id {0} for culture {1}: {2}";

		internal const string InvalidOperation = "The string manager has not been properly initialized.";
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
		BrandString_Moss_AccessDataServer,
		BrandString_Moss_AccessDataSourceControl,
		BrandString_Moss_AccessFull,
		BrandString_Moss_Access,
		InternalError,
		InternalError_Directive,
		AuthorizationError_NotMemberOfRole,
		AttachmentUploadFail,
		AuthorizationException_NotMemberOfRole,
		SessionException_MaxSessionsPerUserExceeded,
		SessionException_MaxSessionsPerUserExceeded_Directive,
		ThrottlingException_SiteCollectionCpuQuotaExceeded,
		ThrottlingException_SiteCollectionCpuQuotaExceeded_Caption,
		ThrottlingException_SessionMemoryQuotaExceeded_Caption,
		ThrottlingException_SessionMemoryQuotaExceeded,
		ThrottlingException_SessionMemoryQuotaExceeded_Directive,
		ThrottlingException_SiteCollectionMemoryQuotaExceeded,
		ThrottlingException_SiteCollectionMemoryQuotaExceeded_Caption,
		GenericException_Caption,
		SessionException_RetryError,
		SessionException_RetryError_Directive,
		SessionException_MaxRequestDurationExceeded,
		SessionException_MaxRequestDurationExceeded_Caption,
		SessionException_ProductExpired,
		SessionException_NewWorkbookSessionTimeout,
		SessionException_NewWorkbookSessionTimeoutDirective,
		SessionException_NewWorkbookSessionTimeoutCaption,
		DataException_DataOperationFailed,
		ValidationException_ValidationFailedCaption,
		DataException_CacheOperationInvalid,
		DataException_FieldValidationMessage,
		DataException_InvalidPageNumber,
		DataException_DataMacroNotFound,
		FilterException_InvalidFilterExpression,
		AggregateException_InvalidAggregateExpression,
		AccessArgumentException_InvalidArgument,
		AccessArgumentException_NullArgument,
		QueryException_Caption,
		QueryException_Directive,
		QueryExceptionWithExpression_Directive,
		QueryException_AmbiguousValuesProvided,
		QueryException_InvalidCompiledQueryVersion,
		QueryException_InvalidSourceUsageWithoutJoin,
		QueryException_InvalidExpression,
		QueryException_InvalidLikeArgumentsExpression,
		QueryException_InvalidLikeFieldTypeInExpression,
		QueryException_InvalidInArgumentsExpression,
		QueryException_InvalidAxlEncoding,
		QueryException_InvalidOrderPropertyName,
		QueryException_InvalidOrderSourceName,
		QueryException_InvalidJoinLeftSourceName,
		QueryException_InvalidJoinRightSourceName,
		QueryException_InvalidJoinLeftPropertyName,
		QueryException_InvalidJoinRightPropertyName,
		QueryException_InvalidJoinType,
		QueryException_InvalidJoinPropertyType,
		QueryException_InvalidPropertyElement,
		QueryException_InvalidResultPropertySource,
		QueryException_InvalidResultPropertyName,
		QueryException_InvalidResultPropertyAlias,
		QueryException_InvalidResultExpression,
		QueryException_DuplicateResultAliases,
		QueryException_InvalidParameterName,
		QueryException_InvalidParameterType,
		QueryException_InvalidReferenceSourceName,
		QueryException_InvalidReferenceSourceType,
		QueryException_InvalidRestrictionExpression,
		QueryException_InvalidReferenceInExpression,
		QueryException_InvalidReferenceInExpression_OutsideOfQuery,
		QueryException_AmbiguousReferenceInExpression,
		QueryException_FailedFilterOperation,
		QueryException_FailedFilterEvaluation_DivZero,
		QueryException_FailedFilterEvaluation_CalcLibGeneral,
		QueryException_FailedSortOrFilterOperation,
		QueryException_QueryNotCompiled,
		QueryException_InvalidCompiledQueryFormat,
		QueryException_InvalidJoinUsage,
		QueryException_InvalidExecutionState,
		QueryException_FailedFetchListData,
		QueryException_FailedCalculatedFieldEvaluation,
		QueryException_RequiredParameterNotSupplied,
		QueryException_InvalidListOrQueryReference,
		QueryException_BulkUpdatesNotSupported,
		QueryException_MissingKeyColumn,
		QueryException_CannotSetKeyColumn,
		QueryException_CannotUpdateNonUpdatableColumn,
		QueryException_MultiTableUpdatesNotSupported,
		QueryException_RequiredFieldNotSupplied,
		QueryException_QueryCompiling,
		QueryException_QueryCompilationFailure,
		QueryException_InvalidCircularExpressionReference,
		QueryException_LicenseExpired,
		QueryException_ServerUpgraded,
		QueryThrottleMaxSourcesExceeded,
		QueryThrottleMaxSourcesExceeded_Directive,
		QueryThrottleMaxOutputsExceeded,
		QueryThrottleMaxOutputsExceeded_Directive,
		QueryThrottleMaxRowsExceeded,
		QueryThrottleMaxRowsExceeded_Directive,
		QueryThrottleMaxRowsPerSourceExceeded,
		QueryThrottleMaxRowsPerSourceExceeded_Directive,
		QueryThrottleMaxOutputCalculatedColumnsExceeded,
		QueryThrottleMaxOutputCalculatedColumnsExceeded_Directive,
		QueryThrottleMaxOrderByColumnsExceeded,
		QueryThrottleMaxOrderByColumnsExceeded_Directive,
		QueryThrottleOuterJoinsDisabled,
		QueryThrottleOuterJoinsDisabled_Directive,
		QueryThrottleRemotableQueriesDisabled,
		QueryThrottleRemotableQueriesDisabled_Directive,
		OrderingException_InvalidSpecification,
		OrderingException_InvalidColumnName,
		QueryError_CouldNotFindDependencies,
		InvalidMetroFile,
		InvalidAccessVersion,
		InvalidTemplateVersion,
		TemplateNotWebCompatible,
		TemplateMaxSizeExceeded,
		TemplateSampleDataError,
		TemplatePickerCategory,
		TemplateInstantiation_DataLocaleFailure,
		TemplateInstantiation_CollationFailure,
		InvalidLookUpField,
		MaxRecordsInTableExceeded,
		UpdateConflict,
		DeleteConflict,
		UnauthorizedReadAccessException,
		UnauthorizedWriteAccessException,
		UnauthorizedEditValueListException,
		MSysASO_NameTypeConflict,
		WebServiceUpdateIdConflict,
		CompilationInProgress,
		CompilationFailed,
		UpgradeCompilationTriggered,
		FormCompilationFailure,
		FormRenderFailure,
		ReportCompilationFailure,
		ReportProviderMissingFailure,
		ReportProviderMissingFailure_Here,
		ReportSessionStateOff,
		NoScript,
		VersionNotSupported,
		FieldSchemaChange_UpdateConflict,
		FieldSchemaChange_ListNotFoundInMSysASO,
		FieldSchemaChange_CompilationFailed,
		MSysASO_ServerObjectPropertyNull,
		MSysASO_InvalidItemName,
		MSysASO_ItemAddingFailed,
		MSysASO_ItemUpdatingFailed,
		MSysASO_CancelWithUnknownError,
		MSysASO_CancelObjectTypeUpdate,
		MSysASO_CancelNonEntityNameUpdate,
		MSysASO_CancelSystemObjectDelete,
		MSysASO_ListSizeThrottleExceeded,
		MSysASO_ListNotFound,
		NewItem,
		Save,
		Previous,
		Next,
		First,
		Last,
		Current,
		SuiItemSelector,
		SuiPageSelector,
		DropdownImageAltText,
		ObjectCompilation_ObjectCompilationFailed,
		ConstantValue_BooleanTrue,
		ConstantValue_BooleanFalse,
		BooleanTrueValue,
		BooleanFalseValue,
		DataMacroActionName_EditRecord,
		DataMacroActionName_If,
		DataMacroActionName_LookupRecord,
		DataMacroActionName_ForEachRecord,
		DataMacroActionName_InsertRecord,
		DataMacroActionName_SetField,
		DataMacroActionName_RunDataMacro,
		DataMacroActionName_SendEmail,
		DataMacroActionName_CancelRecordChange,
		DataMacroActionName_StopMacro,
		DataMacroActionName_StopAllMacros,
		DataMacroActionName_SetLocalVar,
		DataMacroActionName_OnError,
		DataMacroActionName_RaiseError,
		DataMacroActionName_LogEvent,
		DataMacroActionName_DeleteRecord,
		DataMacroActionName_ExitForEachRecord,
		DataMacroActionName_SetReturnVar,
		MacroCompilationException_InvalidAxl,
		MacroCompilationException_UnexpectedAxlElement,
		MacroCompilationException_InvalidAction,
		MacroCompilationException_InvalidEventName,
		MacroCompilationException_InvalidActionArgument,
		MacroCompilationException_InvalidActionArgumentCount,
		MacroCompilationException_RequiredArgumentMissing,
		MacroCompilationException_ArgumentValueNotSpecified,
		MacroCompilationException_InvalidParameter,
		MacroCompilationException_MacroParameterLimitExceeded,
		MacroCompilationException_MacroActionsLimitExceeded,
		MacroCompilationException_MacroCallStackDepthExceeded,
		MacroCompilationException_MacroSaveFailed,
		MacroCompilationException_MacroAssociationFailed,
		MacroCompilationException_InvalidControlName,
		MacroCompilationException_Recursion,
		MacroExecutionException_FailedToEvaluateExpression,
		MacroExecutionError_CannotTriggerBeforeEvent,
		MacroExecutionError_FailedToSetOnErrorBehavior,
		MacroExecutionException_MissingParameterToDataMacro,
		MacroExecutionError_InvalidParameterName,
		MacroExecutionException_FailedToResolveExpression,
		MacroExecutionException_KnownExpressionEvaluationErrorCode,
		MacroExecutionException_WrongExpressionVariableFormat,
		MacroExecutionException_VariableNotFound,
		MacroExecutionException_NoDataContext,
		MacroExecutionException_InsertRecordFailed,
		MacroExecutionException_CannotQueryIDInCreateRecord,
		MacroExecutionException_ChangeConflict,
		MacroExecutionException_ExecutionFailed,
		MacroExecutionException_FailedToStartMacro,
		MacroExecutionException_TypeMismatch,
		MacroExecutionException_CannotStartEventMacro,
		MacroExecutionException_FailedToStopMacro,
		MacroExecutionException_FailedToStopAllMacros,
		MacroExecutionException_FailedToExecuteQuery,
		MacroExecutionException_FailedToEnumerateList,
		MacroExecutionException_FailedMoveToNextItem,
		MacroExecutionException_FailedToSetField,
		MacroExecutionException_FailedToCancelRecordChange,
		MacroExecutionException_FailedToSetLocalVar,
		MacroExecutionException_FailedToSetReturnVar,
		MacroExecutionException_TooManyReturnVars,
		MacroExecutionException_ReturnVarTooLong,
		MacroExecutionException_InvalidReturnVarName,
		MacroExecutionException_FailedToSaveItem,
		MacroExecutionException_FailedToFindItemWithID,
		MacroExecutionException_FailedToAddItem,
		MacroExecutionException_FailedToDeleteListItem,
		MacroExecutionException_FailedToDeleteRecord,
		MacroExecutionException_FailedToUpdateListItem,
		MacroExecutionException_FailedToSetFieldToValue,
		MacroExecutionException_CannotFindField,
		MacroExecutionException_CannotResolveIdentifier,
		MacroExecutionException_CannotFindVariableOrParam,
		MacroExecutionException_CannotReferenceMVOrAttachmentFields,
		MacroExecutionException_ComplexFieldInUpdatedFunc,
		MacroExecutionException_CannotFindItemWithAlias,
		MacroExecutionException_CannotUpdateReadOnlyItem,
		MacroExecutionException_FailedToConfigureSendEmail,
		MacroExecutionException_OutboundEmailNotConfigured,
		MacroExecutionException_FailedToRaiseError,
		MacroExecutionException_FailedToLogEvent,
		MacroExecutionException_MacroRecursionLimitExceeded,
		MacroExecutionException_MacroLimitExceeded,
		MacroExecutionException_InvalidUpdatedFunction,
		MacroExecutionException_IntegerExpressionExpected,
		MacroExecutionException_InvalidObject,
		MacroExecutionException_FailedToStartEditRecord,
		MacroExecutionException_FailedToExecuteEditRecord,
		MacroExecutionException_OperationNotAllowedInEditRecordBlock,
		MacroExecutionException_OperationMustBeInEditRecordBlock,
		MacroExecutionException_InvalidOperationOnItem,
		MacroExecutionException_FieldCannotBeUpdated,
		MacroExecutionException_InvalidEditInForEachRecord,
		MacroExecutionException_InvalidCreateRecordInForEachRecord,
		MacroExecutionException_InvalidCalcColumnReference,
		MacroExecutionException_ListItemNotFound,
		MacroType_EmbeddedMacro,
		MacroItemAlias_AliasNotSpecified,
		ValidationException_ValidationMacroError,
		Validation_DefaultValidationMessage,
		SettingException_ValidationFailed,
		SettingException_ValidationFailed_Caption,
		SettingException_ServiceApplicationName_NotFound,
		SettingException_ServiceApplicationId_NotFound,
		SettingException_ServiceApplicationProxyName_NotFound,
		CmdLet_ApplicationPool_NotFound,
		ManagementUI_InvalidValue_ErrorMessage,
		ManagementUI_ServiceAdmin_Page_Description,
		ManagementUI_SettingsPage_Page_Title,
		ManagementUI_SettingsPage_Page_TitleInTitle,
		ManagementUI_ApplicationObjects_Title,
		ManagementUI_ApplicationObjects_Description,
		ManagementUI_MacrosAndQueries_Title,
		ManagementUI_MacrosAndQueries_Description,
		ManagementUI_SessionManagement_Title,
		ManagementUI_SessionManagement_Description,
		ManagementUI_MemoryUtilization_Title,
		ManagementUI_MemoryUtilization_Description,
		ManagementUI_Templates_Title,
		ManagementUI_Templates_Description,
		ManagementUI_MacrosAndQueriesGroup_MaxColumns_LabelText,
		ManagementUI_MacrosAndQueriesGroup_MaxColumns_Description,
		ManagementUI_MacrosAndQueriesGroup_MaxColumns_ExampleText,
		ManagementUI_MacrosAndQueriesGroup_MaxRows_LabelText,
		ManagementUI_MacrosAndQueriesGroup_MaxRows_Description,
		ManagementUI_MacrosAndQueriesGroup_MaxRows_ExampleText,
		ManagementUI_MacrosAndQueriesGroup_MaxSources_LabelText,
		ManagementUI_MacrosAndQueriesGroup_MaxSources_Description,
		ManagementUI_MacrosAndQueriesGroup_MaxSources_ExampleText,
		ManagementUI_MacrosAndQueriesGroup_MaxOutputCalculatedColumns_LabelText,
		ManagementUI_MacrosAndQueriesGroup_MaxOutputCalculatedColumns_Description,
		ManagementUI_MacrosAndQueriesGroup_MaxOutputCalculatedColumns_ExampleText,
		ManagementUI_MacrosAndQueriesGroup_MaxOrderBy_LabelText,
		ManagementUI_MacrosAndQueriesGroup_MaxOrderBy_Description,
		ManagementUI_MacrosAndQueriesGroup_MaxOrderBy_ExampleText,
		ManagementUI_MacrosAndQueriesGroup_AllowOuterJoins_LabelText,
		ManagementUI_MacrosAndQueriesGroup_AllowOuterJoins_Description,
		ManagementUI_MacrosAndQueriesGroup_AllowOuterJoins_ExampleText,
		ManagementUI_MacrosAndQueriesGroup_AllowOuterJoins_Enabled,
		ManagementUI_MacrosAndQueriesGroup_AllowNonRemotableQueries_LabelText,
		ManagementUI_MacrosAndQueriesGroup_AllowNonRemotableQueries_Description,
		ManagementUI_MacrosAndQueriesGroup_AllowNonRemotableQueries_ExampleText,
		ManagementUI_MacrosAndQueriesGroup_AllowNonRemotableQueries_Enabled,
		ManagementUI_MacrosAndQueriesGroup_MaxRecordsInTable_LabelText,
		ManagementUI_MacrosAndQueriesGroup_MaxRecordsInTable_Description,
		ManagementUI_MacrosAndQueriesGroup_MaxRecordsInTable_ExampleText,
		ManagementUI_ApplicationObjectsGroup_ApplicationLogMaxSize_LabelText,
		ManagementUI_ApplicationObjectsGroup_ApplicationLogMaxSize_Description,
		ManagementUI_ApplicationObjectsGroup_ApplicationLogMaxSize_ExampleText,
		ManagementUI_SessionManagementGroup_MaxRequestDuration_LabelText,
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
		ManagementUI_SessionManagementGroup_MaxSessionMemory_LabelText,
		ManagementUI_SessionManagementGroup_MaxSessionMemory_Description,
		ManagementUI_SessionManagementGroup_MaxSessionMemory_ExampleText,
		ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_LabelText,
		ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_Description,
		ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_ExampleText,
		ManagementUI_TemplatesGroup_MaxTemplateSize_LabelText,
		ManagementUI_TemplatesGroup_MaxTemplateSize_Description,
		ManagementUI_TemplatesGroup_MaxTemplateSize_ExampleText,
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
		Description_RequestUsageProvider
	}

	private static readonly ResourceManager s_resourceManager = new ResourceManager("Strings", typeof(StringManager).Assembly);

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
		return GetString(id, EncodingType.NoEncoding, args);
	}

	internal static string GetString(StringId id, EncodingType encodingType, params object[] args)
	{
		return GetString(id, syncCultures: true, encodingType, args);
	}

	internal static string GetString(StringId id, bool syncCultures, EncodingType encodingType, params object[] args)
	{
		VerifyState();
		if (syncCultures)
		{
			ExcelServerRegionalSettings.SynchronizeThreadCulturesToCurrent();
		}
		string text = "";
		string resourceId = GetResourceId(id);
		try
		{
			text = s_resourceManager.GetString(resourceId, CultureInfo.CurrentUICulture);
			bool flag = args != null && args.Length > 0;
			bool flag2 = text.Contains("{9:");
			if (flag || flag2)
			{
				object[] array;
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
				else
				{
					array = args;
				}
				text = string.Format(CultureInfo.CurrentUICulture, text, array);
			}
			switch (encodingType)
			{
			case EncodingType.HtmlEncoding:
				text = SPHttpUtility.HtmlEncode(text);
				break;
			case EncodingType.EcmaScriptStringLiteralEncoding:
				text = SPHttpUtility.EcmaScriptStringLiteralEncode(text);
				break;
			}
			return ReplaceFormattingBraces(text, encodingType);
		}
		catch (Exception ex)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Failed to load or format string Id {0} for culture {1}: {2}", new object[3]
			{
				id,
				CultureInfo.CurrentUICulture.Name,
				ex
			});
			throw new InvalidOperationException(message, ex);
		}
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

	private static string GetResourceId(StringId id)
	{
		return s_stringIdNames[(int)id];
	}

	private static void VerifyState()
	{
		if (!Initialized)
		{
			throw new InvalidOperationException("The string manager has not been properly initialized.");
		}
	}
}
