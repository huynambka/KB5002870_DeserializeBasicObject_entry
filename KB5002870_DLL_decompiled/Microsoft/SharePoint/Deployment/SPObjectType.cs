namespace Microsoft.SharePoint.Deployment;

internal enum SPObjectType
{
	Invalid = -1,
	Min = 0,
	Site = 0,
	Web = 1,
	Folder = 2,
	List = 3,
	ListItem = 4,
	File = 5,
	DocLibFolder = 6,
	DocLibFile = 7,
	ContentType = 8,
	WebStructure = 9,
	Field = 10,
	Users = 11,
	UserX = 12,
	Groups = 13,
	GroupX = 14,
	Roles = 15,
	RoleX = 16,
	RoleAssignments = 17,
	RoleAssignmentX = 18,
	Feature = 19,
	Alert = 20,
	SharedWithObject = 21,
	Max = 22
}
