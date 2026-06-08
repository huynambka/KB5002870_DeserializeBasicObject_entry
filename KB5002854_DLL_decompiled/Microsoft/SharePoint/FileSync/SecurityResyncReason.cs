namespace Microsoft.SharePoint.FileSync;

internal enum SecurityResyncReason
{
	None,
	SecurityStateTokenMismatch,
	RoleAssignment,
	RoleAdd,
	RoleDelete,
	RoleUpdate,
	GroupLimitHit,
	GroupDelete,
	UserDelete,
	SecurityPolicy,
	GroupMemberAddDelete,
	ScopeLimitHit,
	ScopeChange,
	SiteReadOnlyMode
}
