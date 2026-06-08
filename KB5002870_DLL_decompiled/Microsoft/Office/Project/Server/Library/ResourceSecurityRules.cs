namespace Microsoft.Office.Project.Server.Library;

public enum ResourceSecurityRules
{
	AllCurrentAndFuture,
	Listed,
	CurrentUser,
	InProjectsManagedByUser,
	ManagedByUser,
	ManagedDirectlyByUser,
	SameRbsNodeAsUser
}
