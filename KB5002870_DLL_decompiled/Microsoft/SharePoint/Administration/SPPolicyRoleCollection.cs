using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPolicyRoleCollection : SPAutoSerializingObject, IEnumerable
{
	[Persisted]
	private List<SPPolicyRole> m_PolicyRoles;

	private SPWebApplication m_Parent;

	internal List<object> m_EventCache;

	public int Count => m_PolicyRoles.Count;

	internal SPWebApplication Parent => m_Parent;

	public SPPolicyRole this[int index]
	{
		get
		{
			SPPolicyRole sPPolicyRole = m_PolicyRoles[index];
			sPPolicyRole.Initialize(this);
			return sPPolicyRole;
		}
	}

	public SPPolicyRole this[string name]
	{
		get
		{
			SPPolicyRole sPPolicyRole = null;
			foreach (SPPolicyRole policyRole in m_PolicyRoles)
			{
				if (policyRole.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase))
				{
					sPPolicyRole = policyRole;
					sPPolicyRole.Initialize(this);
					break;
				}
			}
			return sPPolicyRole;
		}
	}

	public string Xml
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("PolicyRoleCollection");
			xmlTextWriter.WriteWhitespace(Environment.NewLine);
			foreach (SPPolicyRole policyRole in m_PolicyRoles)
			{
				xmlTextWriter.WriteRaw(policyRole.Xml);
			}
			xmlTextWriter.WriteWhitespace(Environment.NewLine);
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Close();
			return stringBuilder.ToString();
		}
	}

	public SPPolicyRoleCollection()
	{
	}

	internal SPPolicyRoleCollection(SPWebApplication parent)
	{
		m_PolicyRoles = new List<SPPolicyRole>();
		m_Parent = parent;
	}

	public SPPolicyRole Add(string name, string description)
	{
		return Add(name, description, SPBasePermissions.EmptyMask, SPBasePermissions.EmptyMask);
	}

	public SPPolicyRole Add(string name, string description, SPBasePermissions grantRightsMask, SPBasePermissions denyRightsMask)
	{
		if (!m_Parent.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPPolicyRole sPPolicyRole = new SPPolicyRole(name, description, grantRightsMask, denyRightsMask, this);
		m_PolicyRoles.Add(sPPolicyRole);
		EventLogAdd(sPPolicyRole, PolicyChangeType.Add);
		return sPPolicyRole;
	}

	public void Delete(int index)
	{
		if (!m_Parent.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPPolicyRole role = m_PolicyRoles[index];
		UnbindDeletedRole(role);
		EventLogAdd(role, PolicyChangeType.Delete);
		m_PolicyRoles.RemoveAt(index);
	}

	public void Delete(string name)
	{
		if (!m_Parent.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPPolicyRole sPPolicyRole = this[name];
		if (sPPolicyRole == null)
		{
			throw new SPException(SPResource.GetString("PolicyRoleNotFound"));
		}
		UnbindDeletedRole(sPPolicyRole);
		EventLogAdd(sPPolicyRole, PolicyChangeType.Delete);
		if (sPPolicyRole != null)
		{
			m_PolicyRoles.Remove(sPPolicyRole);
		}
	}

	public void DeleteById(Guid id)
	{
		if (!m_Parent.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPPolicyRole byId = GetById(id);
		UnbindDeletedRole(byId);
		bool flag = false;
		foreach (SPPolicyRole policyRole in m_PolicyRoles)
		{
			if (policyRole.Id == id)
			{
				EventLogAdd(policyRole, PolicyChangeType.Delete);
				m_PolicyRoles.Remove(policyRole);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			throw new SPException(SPResource.GetString("PolicyRoleNotFound"));
		}
	}

	public SPPolicyRole GetById(Guid id)
	{
		SPPolicyRole sPPolicyRole = null;
		foreach (SPPolicyRole policyRole in m_PolicyRoles)
		{
			if (policyRole.Id == id)
			{
				sPPolicyRole = policyRole;
				sPPolicyRole.Initialize(this);
				break;
			}
		}
		return sPPolicyRole;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator GetEnumerator()
	{
		return m_PolicyRoles.GetEnumerator();
	}

	public SPPolicyRole GetSpecialRole(SPPolicyRoleType type)
	{
		SPPolicyRole sPPolicyRole = null;
		if (type != SPPolicyRoleType.None)
		{
			foreach (SPPolicyRole policyRole in m_PolicyRoles)
			{
				if (policyRole.Type == type)
				{
					sPPolicyRole = policyRole;
					sPPolicyRole.Initialize(this);
					return sPPolicyRole;
				}
			}
			throw new ArgumentException();
		}
		throw new ArgumentException();
	}

	private void AddInternal(string name, string description, SPBasePermissions grantRightsMask, SPBasePermissions denyRightsMask, bool isSiteAuditor, bool isSiteAdmin, SPPolicyRoleType roleType, bool createOnly)
	{
		if (!createOnly)
		{
			foreach (SPPolicyRole policyRole in m_PolicyRoles)
			{
				if (policyRole.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase))
				{
					if (policyRole.GrantRightsMask == grantRightsMask && policyRole.DenyRightsMask == denyRightsMask && policyRole.IsSiteAdmin == isSiteAdmin && policyRole.IsSiteAuditor == isSiteAuditor)
					{
						policyRole.DefineType(roleType);
						return;
					}
					name = name + " " + Guid.NewGuid().ToString();
					break;
				}
			}
		}
		SPPolicyRole sPPolicyRole = Add(name, description, grantRightsMask, denyRightsMask);
		sPPolicyRole.IsSiteAdmin = isSiteAdmin;
		sPPolicyRole.IsSiteAuditor = isSiteAuditor;
		sPPolicyRole.DefineType(roleType);
	}

	internal void EnsureOutOfTheBoxRoles(bool createOnly)
	{
		AddInternal(SPResource.GetString("PolicyRoleAdminister"), SPResource.GetString("PolicyRoleAdministerDesc"), SPBasePermissions.FullMask, SPBasePermissions.EmptyMask, isSiteAuditor: true, isSiteAdmin: true, SPPolicyRoleType.FullControl, createOnly);
		AddInternal(SPResource.GetString("PolicyRoleFullRead"), SPResource.GetString("PolicyRoleFullReadDesc"), SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.ViewUsageData | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.EnumeratePermissions, SPBasePermissions.EmptyMask, isSiteAuditor: true, isSiteAdmin: false, SPPolicyRoleType.FullRead, createOnly);
		AddInternal(SPResource.GetString("PolicyRoleDenyWrite"), SPResource.GetString("PolicyRoleDenyWriteDesc"), SPBasePermissions.EmptyMask, (SPBasePermissions)4611685812065333150uL, isSiteAuditor: false, isSiteAdmin: false, SPPolicyRoleType.DenyWrite, createOnly);
		AddInternal(SPResource.GetString("PolicyRoleDenyAll"), SPResource.GetString("PolicyRoleDenyAllDesc"), SPBasePermissions.EmptyMask, SPBasePermissions.FullMask, isSiteAuditor: false, isSiteAdmin: false, SPPolicyRoleType.DenyAll, createOnly);
	}

	internal void UnbindDeletedRole(SPPolicyRole role)
	{
		if (!m_Parent.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (role.Type != SPPolicyRoleType.None)
		{
			throw new SPException(SPResource.GetString("PolicyRoleReserved", role.Name));
		}
		m_Parent.Policies.UnbindRoleFromAllPolicies(role.Id);
		foreach (SPUrlZone value in Enum.GetValues(typeof(SPUrlZone)))
		{
			m_Parent.ZonePolicies(value).UnbindRoleFromAllPolicies(role.Id);
		}
	}

	internal void EventLogAdd(SPPolicyRole role, PolicyChangeType type)
	{
		if (!m_Parent.m_bDisablePolicyLogging)
		{
			if (m_EventCache == null)
			{
				m_EventCache = new List<object>();
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPResource.GetString("EventLogWebApplication", m_Parent.Name));
			stringBuilder.AppendLine();
			switch (type)
			{
			case PolicyChangeType.Add:
				stringBuilder.Append(SPResource.GetString("PolicyRoleAddedEvent", role.Name));
				break;
			case PolicyChangeType.Delete:
				stringBuilder.Append(SPResource.GetString("PolicyRoleDeletedEvent", role.Name));
				break;
			case PolicyChangeType.Modify:
				stringBuilder.Append(SPResource.GetString("PolicyRoleModifiedEvent", role.Name));
				break;
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			if (role.IsSiteAdmin)
			{
				stringBuilder.AppendLine(SPResource.GetString("PolicyRoleIsSiteAdmin"));
			}
			if (role.IsSiteAuditor)
			{
				stringBuilder.AppendLine(SPResource.GetString("PolicyRoleIsSiteAuditor"));
			}
			if (role.IsSiteAdmin || role.IsSiteAuditor)
			{
				stringBuilder.AppendLine();
			}
			stringBuilder.Append(SPResource.GetString("PolicyRightsGrantedText", SPUtility.PermissionName(role.GrantRightsMask)));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append(SPResource.GetString("PolicyRightsDeniedText", SPUtility.PermissionName(role.DenyRightsMask)));
			m_EventCache.Add(stringBuilder.ToString());
			m_EventCache.Add(type);
		}
	}

	internal void EventLogWrite()
	{
		if (m_EventCache == null)
		{
			return;
		}
		string @string = null;
		using (WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent())
		{
			@string = windowsIdentity.Name;
		}
		for (int i = 0; i < m_EventCache.Count; i += 2)
		{
			switch ((PolicyChangeType)m_EventCache[i + 1])
			{
			case PolicyChangeType.Add:
				ULSEvent.eventULS6756.Send(@string, m_EventCache[i].ToString());
				break;
			case PolicyChangeType.Delete:
				ULSEvent.eventULS6757.Send(@string, m_EventCache[i].ToString());
				break;
			case PolicyChangeType.Modify:
				ULSEvent.eventULS6758.Send(@string, m_EventCache[i].ToString());
				break;
			}
		}
		m_EventCache.Clear();
	}

	internal void Initialize(SPWebApplication parent)
	{
		m_Parent = parent;
		foreach (SPPolicyRole policyRole in m_PolicyRoles)
		{
			policyRole.Initialize(this);
		}
	}
}
