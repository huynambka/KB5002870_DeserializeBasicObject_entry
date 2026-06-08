namespace Microsoft.SharePoint.Applications.GroupBoard;

internal interface IParticipants
{
	void AddRole(SPSecurableObject securableObject, SPRoleType role);
}
