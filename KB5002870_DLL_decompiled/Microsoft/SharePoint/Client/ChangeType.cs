namespace Microsoft.SharePoint.Client;

public enum ChangeType
{
	NoChange,
	Add,
	Update,
	DeleteObject,
	Rename,
	MoveAway,
	MoveInto,
	Restore,
	RoleAdd,
	RoleDelete,
	RoleUpdate,
	AssignmentAdd,
	AssignmentDelete,
	MemberAdd,
	MemberDelete,
	SystemUpdate,
	Navigation,
	ScopeAdd,
	ScopeDelete,
	ListContentTypeAdd,
	ListContentTypeDelete,
	Dirty,
	Activity
}
