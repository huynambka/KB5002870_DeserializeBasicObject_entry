using System;

namespace Microsoft.Office.Access.Server;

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
	[WebMethodBehavior(WebMethodBehaviorType.None)]
	KeepAlive,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.QueryProcessor)]
	[AllowedAccessServerMessages(new AccessServerMessageId[]
	{
		AccessServerMessageId.GetRecordsPermissionsFailure,
		AccessServerMessageId.OrderingException_InvalidSpecification,
		AccessServerMessageId.OrderingException_InvalidColumnName,
		AccessServerMessageId.InvalidFilterExpression,
		AccessServerMessageId.InvalidAggregateExpression,
		AccessServerMessageId.DataException_InvalidPageNumber
	})]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	OpenResultSet,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.QueryProcessor)]
	[AllowedAccessServerMessages(new AccessServerMessageId[]
	{
		AccessServerMessageId.GetRecordsPermissionsFailure,
		AccessServerMessageId.OrderingException_InvalidSpecification,
		AccessServerMessageId.OrderingException_InvalidColumnName,
		AccessServerMessageId.InvalidFilterExpression,
		AccessServerMessageId.DataException_InvalidPageNumber
	})]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetData,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.QueryProcessor)]
	[AllowedAccessServerMessages(new AccessServerMessageId[]
	{
		AccessServerMessageId.WriteRecordsPermissionsFailure,
		AccessServerMessageId.DataException_ValidationFailed,
		AccessServerMessageId.DataException_DataOperationFailed,
		AccessServerMessageId.DataException_MaxRecordsInTableExceeded
	})]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession | WebMethodBehaviorType.RequiresWritePermission)]
	InsertData,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.QueryProcessor)]
	[AllowedAccessServerMessages(new AccessServerMessageId[]
	{
		AccessServerMessageId.WriteRecordsPermissionsFailure,
		AccessServerMessageId.DataException_ValidationFailed,
		AccessServerMessageId.DataException_DataOperationFailed,
		AccessServerMessageId.DeleteConflict,
		AccessServerMessageId.UpdateConflict
	})]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession | WebMethodBehaviorType.RequiresWritePermission)]
	UpdateData,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.QueryProcessor)]
	[AllowedAccessServerMessages(new AccessServerMessageId[]
	{
		AccessServerMessageId.WriteRecordsPermissionsFailure,
		AccessServerMessageId.DataException_ValidationFailed,
		AccessServerMessageId.DataException_DataOperationFailed
	})]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession | WebMethodBehaviorType.RequiresWritePermission)]
	DeleteData,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.QueryProcessor)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession | WebMethodBehaviorType.RequiresWritePermission)]
	UpdateCache,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(AllowedMessagesGroup.QueryProcessor)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	FixupRow,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetDistinctValues,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	GetMacroState,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	UpdateMacroState,
	[AllowedAccessServerMessages(AllowedMessagesGroup.Default)]
	[AllowedAccessServerMessages(new AccessServerMessageId[] { AccessServerMessageId.DataException_DataMacroNotFound })]
	[AllowedAccessServerMessages(new AccessServerMessageId[] { AccessServerMessageId.DataException_DataOperationFailed })]
	[WebMethodBehavior(WebMethodBehaviorType.LocksSession)]
	RunDataMacro,
	PartnerMethod
}
