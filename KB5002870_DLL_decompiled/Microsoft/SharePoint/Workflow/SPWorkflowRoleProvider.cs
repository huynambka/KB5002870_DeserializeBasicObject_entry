using System;
using System.Collections.Generic;
using System.Globalization;
using System.Workflow.Activities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

[Serializable]
internal class SPWorkflowRoleProvider : WorkflowRole, IDisposable
{
	private string m_name;

	private string m_web_url;

	private SPWorkflowRoleProviderType m_wftype;

	private SPBasePermissions m_perm;

	private SPObjectType m_spobjtype;

	private Guid list_id;

	private Guid item_id;

	[NonSerialized]
	private SPSite m_site;

	[NonSerialized]
	private SPWeb m_web;

	[NonSerialized]
	private List<string> irs;

	public override string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	public SPWorkflowRoleProvider(SPWeb web, string Name, SPWorkflowRoleProviderType wftype)
	{
		m_name = Name;
		m_web_url = web.Url;
		m_web = web;
		m_wftype = wftype;
		if (wftype == SPWorkflowRoleProviderType.Group && FindGroup() == null)
		{
			throw new ArgumentException();
		}
	}

	public SPWorkflowRoleProvider(object obj, SPBasePermissions perm, SPWorkflowRoleProviderType wftype)
	{
		m_perm = perm;
		m_wftype = wftype;
		m_name = string.Format(CultureInfo.InvariantCulture, "Permission_{0:X}", new object[1] { perm });
		if (obj is SPWeb)
		{
			SPWeb sPWeb = obj as SPWeb;
			m_web_url = sPWeb.Url;
			m_spobjtype = SPObjectType.Web;
			m_web = sPWeb;
			return;
		}
		if (obj is SPList)
		{
			SPList sPList = obj as SPList;
			list_id = sPList.ID;
			m_web_url = sPList.ParentWeb.Url;
			m_spobjtype = SPObjectType.List;
			m_web = sPList.ParentWeb;
			return;
		}
		if (obj is SPListItem)
		{
			SPListItem sPListItem = obj as SPListItem;
			item_id = sPListItem.UniqueId;
			list_id = sPListItem.ParentList.ID;
			m_web_url = sPListItem.ParentList.ParentWeb.Url;
			m_spobjtype = SPObjectType.Item;
			m_web = sPListItem.Web;
			return;
		}
		throw new SPException(SPResource.GetString("SPWorkflowRoleProviderException"));
	}

	public void Dispose()
	{
		if (m_site != null)
		{
			m_web.Close();
			m_web = null;
			m_site.Close();
			m_site = null;
		}
	}

	private void EnsureM_Web()
	{
		if (m_web == null)
		{
			m_site = new SPSite(m_web_url);
			m_web = m_site.OpenWeb();
		}
	}

	private SPGroup FindGroup()
	{
		foreach (SPGroup siteGroup in m_web.SiteGroups)
		{
			if (string.Compare(m_name, siteGroup.Name, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				return siteGroup;
			}
		}
		return null;
	}

	private IList<string> Group_GetIdentityReferences()
	{
		if (irs != null)
		{
			return irs;
		}
		EnsureM_Web();
		irs = new List<string>(0);
		SPGroup sPGroup = FindGroup();
		if (sPGroup == null)
		{
			return irs;
		}
		foreach (SPUser user in sPGroup.Users)
		{
			irs.Add(user.LoginName);
		}
		return irs;
	}

	private bool Group_IncludesIdentity(string identity)
	{
		if (irs != null)
		{
			foreach (string ir in irs)
			{
				if (string.Compare(ir, identity, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					return true;
				}
			}
		}
		EnsureM_Web();
		SPGroup sPGroup = FindGroup();
		if (sPGroup == null)
		{
			return false;
		}
		if (GetUserForIdentity(sPGroup.Users, identity) != null)
		{
			return true;
		}
		return false;
	}

	private IList<string> Perm_GetIdentityReferences()
	{
		throw new NotImplementedException();
	}

	private bool Perm_IncludesIdentity(string identity)
	{
		EnsureM_Web();
		SPUser sPUser = null;
		sPUser = GetUserForIdentity(m_web.Users, identity);
		if (sPUser == null)
		{
			sPUser = GetUserForIdentity(m_web.SiteUsers, identity);
		}
		if (sPUser == null)
		{
			return false;
		}
		if (m_spobjtype == SPObjectType.Web)
		{
			return SPUtility.DoesUserHavePermissions(sPUser, m_perm, m_web);
		}
		if (m_spobjtype == SPObjectType.List)
		{
			return SPUtility.DoesUserHavePermissions(sPUser, m_perm, m_web.Lists[list_id]);
		}
		if (m_spobjtype == SPObjectType.Item)
		{
			return SPUtility.DoesUserHavePermissions(sPUser, m_perm, m_web.Lists[list_id].GetItemByUniqueId(item_id));
		}
		return false;
	}

	private SPUser GetUserForIdentity(SPUserCollection users, string identity)
	{
		SPUser sPUser = null;
		sPUser = users.GetByLoginNoThrow(identity);
		if (sPUser == null)
		{
			try
			{
				sPUser = users.GetBySID(identity);
			}
			catch
			{
			}
		}
		return sPUser;
	}

	public override IList<string> GetIdentities()
	{
		return m_wftype switch
		{
			SPWorkflowRoleProviderType.BasePermission => Perm_GetIdentityReferences(), 
			SPWorkflowRoleProviderType.Group => Group_GetIdentityReferences(), 
			_ => new string[0], 
		};
	}

	public override bool IncludesIdentity(string identity)
	{
		return m_wftype switch
		{
			SPWorkflowRoleProviderType.BasePermission => Perm_IncludesIdentity(identity), 
			SPWorkflowRoleProviderType.Group => Group_IncludesIdentity(identity), 
			_ => false, 
		};
	}
}
