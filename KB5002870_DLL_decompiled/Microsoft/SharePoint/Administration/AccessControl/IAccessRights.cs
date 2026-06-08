namespace Microsoft.SharePoint.Administration.AccessControl;

internal interface IAccessRights
{
	bool IsSubsetOf(IAccessRights rights);

	IAccessRights Union(IAccessRights rights);
}
