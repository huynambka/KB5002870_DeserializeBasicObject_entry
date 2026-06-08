namespace Microsoft.Office.Access.Services;

public enum AccessServerMessageId
{
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.InternalError, StringManager.StringId.InternalError_Directive)]
	Blank,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.InternalError, StringManager.StringId.InternalError_Directive, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	InternalError,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.InternalError, StringManager.StringId.InternalError_Directive)]
	ManagementUIInternalError,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.InternalError, StringManager.StringId.InternalError_Directive, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	ServerUnreachable,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.InvalidValueForFieldMessage)]
	InvalidValueForField,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.UnauthorizedReadAccessException, StringManager.StringId.Unknown, StringManager.StringId.GenericException_Caption, AccessServerMessageButtons.OK)]
	GetRecordsPermissionsFailure,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.UnauthorizedWriteAccessException, StringManager.StringId.Unknown, StringManager.StringId.GenericException_Caption, AccessServerMessageButtons.OK)]
	WriteRecordsPermissionsFailure,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Status, StringManager.StringId.AuthorizationException_NotMemberOfRole)]
	NotMemberOfRole,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Status, StringManager.StringId.AuthorizationException_ServerReadOnly)]
	ServerReadOnly,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.SessionException_MaxSessionsPerUserExceeded, StringManager.StringId.SessionException_MaxSessionsPerUserExceeded_Directive, StringManager.StringId.GenericException_Caption, AccessServerMessageButtons.OK)]
	MaxSessionsPerUserExceeded,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.SessionException_RetryError, StringManager.StringId.SessionException_RetryError_Directive, StringManager.StringId.GenericException_Caption, AccessServerMessageButtons.OK)]
	RetryError,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.SessionException_MaxRequestDurationExceeded, StringManager.StringId.Unknown, StringManager.StringId.SessionException_MaxRequestDurationExceeded_Caption, AccessServerMessageButtons.OK)]
	MaxRequestDurationExceeded,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.SessionException_ProductExpired)]
	ProductExpired,
	[AccessServerMessageId(AccessServerMessageSeverity.Information, AccessServerMessageType.Alert, StringManager.StringId.SessionException_NewWorkbookSessionTimeout, StringManager.StringId.SessionException_NewWorkbookSessionTimeoutDirective, StringManager.StringId.SessionException_NewWorkbookSessionTimeoutCaption, AccessServerMessageButtons.OK)]
	NewWorkbookSessionTimeout,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.SessionException_GregorianCalendarHelperException)]
	GregorianCalendarHelperException,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DataException_CacheOperationInvalid)]
	DataException_CacheOperationInvalid,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DataException_InvalidPageNumber)]
	DataException_InvalidPageNumber,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DataException_ConflictsEncounteredWhileUpdatingData)]
	DataException_ConflictsEncounteredWhileUpdatingData,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DataException_DeleteConflict)]
	DataException_DeleteConflict,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DataException_QueryParametersNotSupplied)]
	DataException_QueryParametersNotSupplied,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DataException_GenericError)]
	DataException_GenericError,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DataException_CacheFailureAfterSuccessfulCommit)]
	DataException_CacheFailureAfterSuccessfulCommit,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ExternalData_InvalidSource)]
	ExternalData_InvalidSource,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ExternalData_InvalidSite)]
	ExternalData_InvalidSite,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ExternalData_ComponentMissing)]
	ExternalData_ComponentMissing,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ExternalData_SourceAccessDenied)]
	ExternalData_SourceAccessDenied,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ExternalData_TooMuchData)]
	ExternalData_TooMuchData,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ExternalData_TooManyWildcards)]
	ExternalData_TooManyWildcards,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ExternalData_ParametersNotSupported)]
	ExternalData_ParametersNotSupported,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ExternalData_IncompatableCulture)]
	ExternalData_IncompatableCulture,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ExternalData_RefreshDataSource)]
	ExternalData_RefreshDataSource,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ExternalData_DuplicateColumns)]
	ExternalData_DuplicateColumns,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ExternalData_LoadUserProfileDisabled)]
	ExternalData_LoadUserProfileDisabled,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DataConnectivity_FunctionalityDisabled)]
	DataConnectivity_FunctionalityDisabled,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DataConnectivity_AllIPsNotSupported)]
	DataConnectivity_AllIPsNotSupported,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DataConnectivity_IPRangeNotSupported)]
	DataConnectivity_IPRangeNotSupported,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DataConnectivity_IPv6NotSupported)]
	DataConnectivity_IPv6NotSupported,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DataConnectivity_FirewallRuleLimitExceeded)]
	DataConnectivity_FirewallRuleLimitExceeded,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DataConnectivity_NoUserConnectionAllowed)]
	DataConnectivity_NoUserConnectionAllowed,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessArgumentException_InvalidArgument)]
	[SoapErrorCode("InvalidArgument")]
	InvalidArgument,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessArgumentException_NullArgument)]
	NullArgument,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.WebService_ObjectNotFound)]
	[SoapErrorCode("ObjectNotFound", SoapErrorCodeAttribute.ErrorCodeType.Client)]
	WebService_ObjectNotFound,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessArgumentException_InvalidArgument)]
	[SoapErrorCode("InvalidId", SoapErrorCodeAttribute.ErrorCodeType.Client)]
	WebService_InvalidId,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.WebService_ObjectSaveConflict)]
	[SoapErrorCode("SaveConflict")]
	WebService_ObjectSaveConflict,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.WebService_ObjectModifiedExternally)]
	[SoapErrorCode("ModifiedExernally")]
	WebService_ObjectModifiedExternally,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.WebService_DeleteApplicationWithSubwebs)]
	[SoapErrorCode("ApplicationHasSubsites")]
	WebService_DeleteApplicationWithSubwebs,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.WebService_SiteDoesNotExist)]
	WebService_SiteDoesNotExist,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.WebService_SiteDoesNotExist)]
	[SoapErrorCode("NotAnAccessApplicationSite")]
	WebService_InvalidApplicationEndPoint,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.WebService_GetServerInformation_SiteDoesNotExist)]
	[SoapErrorCode("WebService_SiteDoesNotExist")]
	WebService_GetServerInformation_SiteDoesNotExist,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.WebService_CreateApplication_SiteDoesNotExist)]
	[SoapErrorCode("WebService_SiteDoesNotExist")]
	WebService_CreateApplication_SiteDoesNotExist,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.WebService_UnsupportedCulture)]
	WebService_UnsupportedCulture,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.WebService_MustBeAuthorToDesign)]
	[SoapErrorCode("WebService_MustBeAuthorToDesign")]
	WebService_MustBeAuthorToDesign,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.WebService_ConflictingOperationInProgress)]
	WebService_ConflictingOperationInProgress,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ObjectAlreadyExists)]
	ObjectAlreadyExists,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessServicesDisabledException)]
	AccessServicesDisabled,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessDisallowNewAppError)]
	AccessServicesNewAppDisabled,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessServicesExtensionException)]
	AccessServicesNotExtended,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TableException_CsdlDefinitionNotSupported)]
	[SoapErrorCode("ObjectCreationFailed", SoapErrorCodeAttribute.ErrorCodeType.Client)]
	TableException_CsdlDefinitionNotSupported,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TableException_DuplicateColumnName)]
	[SoapErrorCode("InvalidObjectDefinition")]
	TableException_DuplicateColumnName,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TableException_InvalidColumn)]
	[SoapErrorCode("InvalidObjectDefinition")]
	TableException_InvalidColumn,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TableException_InvalidFieldInExpression)]
	TableException_InvalidFieldInExpression,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TableException_InvalidObjectInExpression)]
	TableException_InvalidObjectInExpression,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TableException_InvalidComputedColumnExpression)]
	TableException_InvalidComputedColumnExpression,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TableException_InvalidComputedColumnType)]
	TableException_InvalidComputedColumnType,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TableException_InvalidRequiredImageColumn)]
	TableException_InvalidRequiredImageColumn,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TableException_InvalidCheckConstraintExpression)]
	TableException_InvalidCheckConstraintExpression,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TableException_TooManyIndexes)]
	TableException_TooManyIndexes,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.QueryException_AmbiguousSourceNamesProvided, StringManager.StringId.QueryException_Directive, StringManager.StringId.QueryException_Caption, AccessServerMessageButtons.OK)]
	QueryException_AmbiguousSourceNamesProvided,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.QueryException_InvalidSourceNamesProvided, StringManager.StringId.QueryException_Directive, StringManager.StringId.QueryException_Caption, AccessServerMessageButtons.OK)]
	QueryException_InvalidSourceNamesProvided,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.QueryException_AmbiguousAliasProvided, StringManager.StringId.QueryException_Directive, StringManager.StringId.QueryException_Caption, AccessServerMessageButtons.OK)]
	QueryException_AmbiguousAliasProvided,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.QueryException_InvalidObjectName, StringManager.StringId.QueryException_Directive, StringManager.StringId.QueryException_Caption, AccessServerMessageButtons.OK)]
	QueryException_InvalidObjectName,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.QueryException_AmbiguousJoins, StringManager.StringId.QueryException_Directive, StringManager.StringId.QueryException_Caption, AccessServerMessageButtons.OK)]
	QueryException_AmbiguousJoins,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.QueryException_GenericAXLValidation, StringManager.StringId.QueryException_Directive, StringManager.StringId.QueryException_Caption, AccessServerMessageButtons.OK)]
	QueryException_GenericAXLValidation,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.QueryException_OutputNotInGroupsOrPartOfAggregate, StringManager.StringId.QueryException_Directive, StringManager.StringId.QueryException_Caption, AccessServerMessageButtons.OK)]
	QueryException_OutputNotInGroupsOrPartOfAggregate,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.QueryException_ParameterTypeMismatch, StringManager.StringId.QueryException_Directive, StringManager.StringId.QueryException_Caption, AccessServerMessageButtons.OK)]
	QueryException_ParameterTypeMismatch,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.QueryException_OrderNotInOutputs, StringManager.StringId.QueryException_Directive, StringManager.StringId.QueryException_Caption, AccessServerMessageButtons.OK)]
	QueryException_OrderNotInOutputs,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.OrderingException_InvalidSpecification, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	OrderingException_InvalidSpecification,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.OrderingException_InvalidColumnName, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	OrderingException_InvalidColumnName,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_InvalidAxl, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	MacroCompilationException_InvalidAxl,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_InvalidAction, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	MacroCompilationException_InvalidAction,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_InvalidEventName, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	MacroCompilationException_InvalidEventName,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_RequiredArgumentMissing, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	MacroCompilationException_RequiredArgumentMissing,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_ArgumentValueNotSpecified, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	MacroCompilationException_ArgumentValueNotSpecified,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_InvalidActionArgument, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	MacroCompilationException_InvalidActionArgument,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_MissingDataMacroParameter, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	MacroCompilationException_MissingDataMacroParameter,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_InvalidParameter, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	MacroCompilationException_InvalidParameter,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_InvalidQueryParameter, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	MacroCompilationException_InvalidQueryParameter,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_MacroCallStackDepthExceeded, HelpTopicId = "WSSEndUser_ASGeneric", HelpDisplayTextStringId = StringManager.StringId.HelpText_Generic)]
	MacroCompilationException_MacroCallStackDepthExceeded,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_VariableNameCollision)]
	MacroCompilationException_VariableNameCollision,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_EmptyConditionalBlock)]
	MacroCompilationException_EmptyConditionalBlock,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_EmptyLookupRecordBlock)]
	MacroCompilationException_EmptyLookupRecordBlock,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_UpdateOnDeletedRecord)]
	MacroCompilationException_UpdateOnDeletedRecord,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_UpdateRecordInNDM)]
	MacroCompilationException_UpdateRecordInNDM,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_UpdateOnReadonlyQuery)]
	MacroCompilationException_UpdateOnReadonlyQuery,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_UpdateOnReadonlyField)]
	MacroCompilationException_UpdateOnReadonlyField,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_InvalidAlias)]
	MacroCompilationException_InvalidAlias,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_InvalidIdentifier)]
	MacroCompilationException_InvalidIdentifier,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_InvalidVariableName)]
	MacroCompilationException_InvalidVariableName,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DatabaseStorage_RestoreInProgress)]
	DatabaseStorage_RestoreInProgress,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DatabaseStorage_RestoreError)]
	DatabaseStorage_RestoreError,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.UnsupportedDatabaseCollation)]
	UnsupportedDatabaseCollation,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.NoDatabaseServersAvailableForCreate)]
	NoDatabaseServersAvailableForCreate,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.NoSQLAuthDatabaseServersAvailableForCreate)]
	NoSQLAuthDatabaseServersAvailableForCreate,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ExpressionBooleanBitMismatch)]
	ExpressionBooleanBitMismatch,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.NoApplicationDatabaseInformation)]
	NoApplicationDatabaseInformation,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.DatabaseServerLoginFailed)]
	DatabaseServerLoginFailed,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.SettingException_ValidationFailed, StringManager.StringId.Unknown, StringManager.StringId.SettingException_ValidationFailed_Caption, AccessServerMessageButtons.OK)]
	SettingValidationFailed,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.SettingException_ServiceApplicationName_NotFound, StringManager.StringId.Unknown, StringManager.StringId.GenericException_Caption, AccessServerMessageButtons.OK)]
	SettingApplicationNameNotFound,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.SettingException_ServiceApplicationId_NotFound, StringManager.StringId.Unknown, StringManager.StringId.GenericException_Caption, AccessServerMessageButtons.OK)]
	SettingApplicationIdNotFound,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.SettingException_ServiceApplicationProxyName_NotFound, StringManager.StringId.Unknown, StringManager.StringId.GenericException_Caption, AccessServerMessageButtons.OK)]
	SettingApplicationProxyNameNotFound,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ProvisioningException_Provision_Generic)]
	ProvisioningGenericFailure,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ProvisioningException_ApplicationAlreadyExists)]
	[SoapErrorCode("ApplicationAlreadyExists")]
	ProvisioningApplicationAlreadyExists,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ProvisioningException_InstallationTimeout)]
	ProvisioningException_InstallationTimeout,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ProvisioningException_Provision_SecureStoreIsRequiredAndMissing)]
	ProvisioningSecureStoreIsRequiredAndMissing,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ProvisioningException_AccSrvNotSupportedBySite)]
	ProvisioningAccessServicesNotSupportedBySite,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.FormException_GenericAXLValidation, StringManager.StringId.FormException_Directive, StringManager.StringId.FormException_Caption, AccessServerMessageButtons.OK)]
	FormException_GenericAXLValidation,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.UpgradeException_UnrecognizedVersion)]
	UnrecognizedVersion,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.UpgradeException_UpgradeFailed)]
	UpgradeFailed,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.UpgradeException_AnotherUpgradeInProgress)]
	AnotherUpgradeInProgress,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.VersionException_ServerNotCompatibleWithClient)]
	ServerNotCompatibleWithClient,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.VersionException_ApplicationNotCompatibleWithClient)]
	AppNotCompatibleWithClient,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.VersionException_ApplicationNotCompatibleWithServer)]
	AppNotCompatibleWithServer,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TemplateException_NotCompatible)]
	TemplateNotCompatible,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TemplateException_FileSizeExceeded)]
	TemplateSizeExceeded,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TemplateException_ImageSizeExceeded)]
	TemplateImageSizeExceeded,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TemplateException_ImageTypeUnsupported)]
	TemplateImageTypeUnsupported,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TemplateException_FailedToExtractApp)]
	TemplateFailedToExtractApp,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TemplateException_FailedToParseVersion)]
	TemplateFailedToParseVersion,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.TemplateException_UnsupportedOrDependencies)]
	TemplateUnsupportedOrDependencies,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ValidateApplicationException_InvalidUserObjectDefinition)]
	ValidateApplicationException_InvalidUserObjectDefinition,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.ValidateApplicationException_InvalidEventDatamacroDefinition)]
	ValidateApplicationException_InvalidEventDatamacroDefinition,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_GenericError)]
	AccessSqlException_GenericError,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_CalculationCannotbeStored)]
	AccessSqlException_CalculationCannotbeStored,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_ObjectNotFound)]
	AccessSqlException_ObjectNotFound,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_PermissionDenied)]
	AccessSqlException_PermissionDenied,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_DuplicateConstraintValue)]
	AccessSqlException_DuplicateConstraintValue,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_NoQueryParameters)]
	AccessSqlException_NoQueryParameters,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_FieldNoValue)]
	AccessSqlException_FieldNoValue,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_FieldNoValueDesignTime)]
	AccessSqlException_FieldNoValueDesignTime,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_InvalidFieldName)]
	AccessSqlException_InvalidFieldName,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_InvalidObjectName)]
	AccessSqlException_InvalidObjectName,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_ObjectAlreadyExists)]
	AccessSqlException_ObjectAlreadyExists,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_MissingExpressionInAggregateFunction)]
	AccessSqlException_MissingExpressionInAggregateFunction,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_DataTypeConversionMismatch)]
	AccessSqlException_DataTypeConversionMismatch,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_InvalidLengthParameter)]
	AccessSqlException_InvalidLengthParameter,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_IncompatibleTypeChange_TableSave)]
	AccessSqlException_IncompatibleTypeChange_TableSave,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_IncompatibleDataChange_TableSave)]
	AccessSqlException_IncompatibleDataChange_TableSave,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_ErrorMessage)]
	AccessSqlException_ErrorMessage,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlConnectionTimeout)]
	AccessSqlException_SqlConnectionTimeout,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlConnectionTimeout)]
	AccessSqlException_SqlConnectionTimeoutDuringInsert,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError102)]
	AccessSqlException_SqlError102,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError107)]
	AccessSqlException_SqlError107,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError128)]
	AccessSqlException_SqlError128,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError130)]
	AccessSqlException_SqlError130,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError192)]
	AccessSqlException_SqlError192,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError201)]
	AccessSqlException_SqlError201,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError206)]
	AccessSqlException_SqlError206,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError209)]
	AccessSqlException_SqlError209,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError214)]
	AccessSqlException_SqlError214,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError217)]
	AccessSqlException_SqlError217,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError229)]
	AccessSqlException_SqlError229,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError241)]
	AccessSqlException_SqlError241,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError245)]
	AccessSqlException_SqlError245,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError256)]
	AccessSqlException_SqlError256,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError257)]
	AccessSqlException_SqlError257,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError260)]
	AccessSqlException_SqlError260,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError271)]
	AccessSqlException_SqlError271,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError289)]
	AccessSqlException_SqlError289,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError402)]
	AccessSqlException_SqlError402,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError403)]
	AccessSqlException_SqlError403,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError421)]
	AccessSqlException_SqlError421,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError535)]
	AccessSqlException_SqlError535,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError542)]
	AccessSqlException_SqlError542,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError547_CheckConstraint_Runtime)]
	AccessSqlException_SqlError547_CheckConstraint_Runtime,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError547_CheckConstraint_Design_Table)]
	AccessSqlException_SqlError547_CheckConstraint_Design_Table,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError547_CheckConstraint_Design_Column)]
	AccessSqlException_SqlError547_CheckConstraint_Design_Column,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError547_ForeignKey_RuntimeInsertUpdate)]
	AccessSqlException_SqlError547_ForeignKey_RuntimeInsertUpdate,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError547_ForeignKey_RuntimeDelete)]
	AccessSqlException_SqlError547_ForeignKey_RuntimeDelete,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError547_ForeignKey_Design)]
	AccessSqlException_SqlError547_ForeignKey_Design,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError1004)]
	AccessSqlException_SqlError1004,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError1715)]
	AccessSqlException_SqlError1715,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError1759)]
	AccessSqlException_SqlError1759,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError1765)]
	AccessSqlException_SqlError1765,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError1778)]
	AccessSqlException_SqlError1778,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError1785)]
	AccessSqlException_SqlError1785,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError1919)]
	AccessSqlException_SqlError1919,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError2114)]
	AccessSqlException_SqlError2114,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError2364)]
	AccessSqlException_SqlError2364,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError2365)]
	AccessSqlException_SqlError2365,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError2812)]
	AccessSqlException_SqlError2812,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError3250)]
	AccessSqlException_SqlError3250,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError3623)]
	AccessSqlException_SqlError3623,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError3726)]
	AccessSqlException_SqlError3726,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError3906)]
	AccessSqlException_SqlError3906,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError4121)]
	AccessSqlException_SqlError4121,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError4145)]
	AccessSqlException_SqlError4145,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError4405)]
	AccessSqlException_SqlError4405,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError4429)]
	AccessSqlException_SqlError4429,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError4506)]
	AccessSqlException_SqlError4506,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError4511)]
	AccessSqlException_SqlError4511,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError4901)]
	AccessSqlException_SqlError4901,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError4922)]
	AccessSqlException_SqlError4922,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError4924)]
	AccessSqlException_SqlError4924,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError5074)]
	AccessSqlException_SqlError5074,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError7704)]
	AccessSqlException_SqlError7704,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError8114)]
	AccessSqlException_SqlError8114,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError8115)]
	AccessSqlException_SqlError8115,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError8116)]
	AccessSqlException_SqlError8116,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError8117)]
	AccessSqlException_SqlError8117,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError8134)]
	AccessSqlException_SqlError8134,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError8152)]
	AccessSqlException_SqlError8152,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError9810)]
	AccessSqlException_SqlError9810,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError17142)]
	AccessSqlException_SqlError17142,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError40544)]
	AccessSqlException_SqlError40544,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_SqlError40682)]
	AccessSqlException_SqlError40682,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_CustomError50001)]
	AccessSqlException_CustomError50001,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_CustomError50003)]
	AccessSqlException_CustomError50003,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_CustomError50005)]
	AccessSqlException_CustomError50005,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessSqlException_CustomError50010)]
	AccessSqlException_CustomError50010,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessRenameException_OpenDependentObjects)]
	OpenDependentObjects,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessRenameException_ObjectRenameDisallowed)]
	AccessRenameException_ObjectRenameDisallowed,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessRenameException_OnDeployNameTaken)]
	AccessRenameException_OnDeployNameTaken,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessFeature_OnDeployMacroUnsupported)]
	AccessFeature_OnDeployMacroUnsupported,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.MacroCompilationException_ParametersDisallowedInOnDeploy)]
	MacroCompilationException_ParametersDisallowedInOnDeploy,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessEditedAppCantUpgrade)]
	AccessEditedAppCantUpgrade,
	[AccessServerMessageId(AccessServerMessageSeverity.Error, AccessServerMessageType.Alert, StringManager.StringId.AccessUpdateException_OpenDependentObjects)]
	OpenDependentObjectsForUpdate
}
