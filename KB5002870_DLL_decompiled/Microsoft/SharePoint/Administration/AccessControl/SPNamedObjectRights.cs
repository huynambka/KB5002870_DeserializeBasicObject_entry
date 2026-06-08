using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPNamedObjectRights : INamedAccessRights
{
	private bool m_IsResourceId;

	private string m_Name;

	private SPObjectRights m_Rights;

	public virtual string Name
	{
		get
		{
			if (m_IsResourceId)
			{
				return SPResource.GetString(m_Name);
			}
			return m_Name;
		}
	}

	public virtual SPObjectRights Rights => m_Rights;

	string INamedAccessRights.Name => Name;

	IAccessRights INamedAccessRights.AccessRights => Rights;

	internal SPNamedObjectRights(string name, SPObjectRights rights)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (rights == null)
		{
			throw new ArgumentNullException("rights");
		}
		m_Name = name;
		m_Rights = rights;
	}

	internal SPNamedObjectRights(SPStandardRightsName name, SPObjectRights rights)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (rights == null)
		{
			throw new ArgumentNullException("rights");
		}
		m_Name = name.ResourceId;
		m_IsResourceId = true;
		m_Rights = rights;
	}
}
