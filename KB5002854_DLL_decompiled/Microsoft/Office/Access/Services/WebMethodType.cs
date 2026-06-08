using System;

namespace Microsoft.Office.Access.Services;

[CLSCompliant(false)]
internal enum WebMethodType
{
	[AllowedAccessServerMessages(new AccessServerMessageId[] { AccessServerMessageId.InternalError })]
	[WebMethodBehavior(WebMethodBehaviorType.None)]
	GetHealthScore,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession)]
	GetSynchronousHealthScore,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.ForcesOpenSession)]
	OpenWorkbook,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.ForcesOpenSession)]
	OpenSession,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	CloseSession,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	CloseResultSet,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetObjectSchema,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[AllowedAccessServerMessages(new AccessServerMessageId[]
	{
		AccessServerMessageId.GetRecordsPermissionsFailure,
		AccessServerMessageId.OrderingException_InvalidSpecification,
		AccessServerMessageId.OrderingException_InvalidColumnName,
		AccessServerMessageId.DataException_InvalidPageNumber
	})]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetFormDefinitionAndRecordSet,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetHostProperties,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	GetApplicationNotifications,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[AllowedAccessServerMessages(new AccessServerMessageId[]
	{
		AccessServerMessageId.GetRecordsPermissionsFailure,
		AccessServerMessageId.OrderingException_InvalidSpecification,
		AccessServerMessageId.OrderingException_InvalidColumnName,
		AccessServerMessageId.DataException_InvalidPageNumber
	})]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	OpenResultSet,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[AllowedAccessServerMessages(new AccessServerMessageId[]
	{
		AccessServerMessageId.GetRecordsPermissionsFailure,
		AccessServerMessageId.OrderingException_InvalidSpecification,
		AccessServerMessageId.OrderingException_InvalidColumnName,
		AccessServerMessageId.DataException_InvalidPageNumber
	})]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetData,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[AllowedAccessServerMessages(new AccessServerMessageId[]
	{
		AccessServerMessageId.WriteRecordsPermissionsFailure,
		AccessServerMessageId.DataException_DeleteConflict
	})]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession | WebMethodBehaviorType.RequiresWritePermission)]
	InsertData,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[AllowedAccessServerMessages(new AccessServerMessageId[]
	{
		AccessServerMessageId.WriteRecordsPermissionsFailure,
		AccessServerMessageId.DataException_ConflictsEncounteredWhileUpdatingData,
		AccessServerMessageId.DataException_DeleteConflict
	})]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession | WebMethodBehaviorType.RequiresWritePermission)]
	UpdateData,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[AllowedAccessServerMessages(new AccessServerMessageId[] { AccessServerMessageId.WriteRecordsPermissionsFailure })]
	[WebMethodBehavior(WebMethodBehaviorType.RequiresWritePermission | WebMethodBehaviorType.ForcesOpenSession)]
	UpdateImage,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[AllowedAccessServerMessages(new AccessServerMessageId[] { AccessServerMessageId.WriteRecordsPermissionsFailure })]
	[WebMethodBehavior(WebMethodBehaviorType.RequiresWritePermission | WebMethodBehaviorType.ForcesOpenSession)]
	RetrieveImage,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[AllowedAccessServerMessages(new AccessServerMessageId[] { AccessServerMessageId.WriteRecordsPermissionsFailure })]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession | WebMethodBehaviorType.RequiresWritePermission)]
	DeleteData,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[AllowedAccessServerMessages(new AccessServerMessageId[] { AccessServerMessageId.WriteRecordsPermissionsFailure })]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession | WebMethodBehaviorType.RequiresWritePermission)]
	DeleteAllData,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	FixupRow,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetDistinctValues,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetAutoSumValues,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetSearchData,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[AllowedAccessServerMessages(new AccessServerMessageId[] { AccessServerMessageId.MacroCompilationException_MissingDataMacroParameter })]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	RunDataMacro,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession)]
	GetUIMacroJavascript,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession)]
	GetRecordSources,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession)]
	SetNavBarSettings,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySession)]
	GetNavBarSettings,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession)]
	GetOfficeAppSettings,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession)]
	SetOfficeAppSettings,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession)]
	InsertAppForOfficeInForm,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetConnectionString,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	ProcessPendingActionEvents,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.RuntimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[AllowedAccessServerMessages(new AccessServerMessageId[] { AccessServerMessageId.DatabaseStorage_RestoreInProgress })]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	UpdateAppDatabaseStatus,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	NewOAuthAppInfo,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	DeleteOAuthAppInfo,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetOAuthAppInfo,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	NewOAuthTokenInfo,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	DeleteAllOAuthTokenInfo,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetUserOAuthTokenInfo,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	IsAppRequiredResourceAccessScopeExisting,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	IsAppRegisteredInAAD,
	PartnerMethod,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession)]
	GetNewDatabaseCollation,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	GetApplicationInformation,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	GetAccessObject,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	CreateAccessObject,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession)]
	RenameAccessObject,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	UpdateAccessObject,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	DeleteAccessObject,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	CreatePackage,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetPackage,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	SetDataMacroTracing,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	SetObjectReadOnly,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	GetLinkedTableInformation,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	RefreshLinkedTableInformation,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	ImportData,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	SetDataConnectivityStatus,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	GetDataConnectivityStatus,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	GetFirewallRules,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	AddFirewallRule,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	OpenFirewallForUser,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	DeleteFirewallRules,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	GetDataConnectivity,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.DesignTimeExceptions)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.SQLExceptions)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	SetUserConnectionAllowed,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	GetAvailableServer,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	GetReservedDatabase,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	GetServerName,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	ProvisionDatabase,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	UnprovisionDatabase,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	RecycleDatabase,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	RestoreDatabase,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	ExecuteDacIncrementalUpgrade,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	CopyDatabase,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	CheckCopyStatus,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	RenameDatabase,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	DatabaseExists,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	SetReadWrite,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	SetEnableDisableDatabase,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.DoesNotCreateRequest | WebMethodBehaviorType.DoesNotRequireInMemorySessionSite | WebMethodBehaviorType.DoesNotRequireInMemorySession | WebMethodBehaviorType.AllowRetryFailover)]
	UpdateDatabaseConfiguration
}
