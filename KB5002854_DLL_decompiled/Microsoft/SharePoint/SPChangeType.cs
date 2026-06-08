using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ChangeType", ServerTypeId = "{dc90936b-e6fd-45dd-b1c6-431d497ecd70}")]
[SubsetCallableType]
public enum SPChangeType
{
	NoChange,
	Add,
	Update,
	[ClientCallable(Name = "DeleteObject")]
	Delete,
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
