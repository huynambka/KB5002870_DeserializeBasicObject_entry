using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public abstract class SPMemberCollection : SPBaseCollection
{
	private bool m_preloadRoles;

	protected SPWeb m_web;

	protected object[,] m_arrRolesData;

	protected uint m_dwCountRoles;

	internal SPSecurableObject m_SecurableObject;

	protected SPRoleDefinition m_role;

	public bool RetrieveAllRoles
	{
		get
		{
			return m_preloadRoles;
		}
		set
		{
			m_preloadRoles = value;
		}
	}

	public SPWeb Web => m_web;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
	protected SPMemberCollection()
	{
	}

	internal virtual void ClearAllVars()
	{
		m_dwCountRoles = 0u;
		m_arrRolesData = null;
		m_web.InvalidatePermsCollections();
	}
}
