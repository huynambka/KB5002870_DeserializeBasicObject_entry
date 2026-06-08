using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Obsolete("Use the SPRoleDefinition class instead")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPRole : SPMember
{
	private string m_name;

	private SPRoleDefinition m_roleDef;

	private SPWeb m_web;

	public string Name
	{
		get
		{
			return RoleDef.Name;
		}
		set
		{
			RoleDef.Name = value;
		}
	}

	public SPUserCollection Users => new SPUserCollection(m_web, null, m_web, RoleDef, SPUserCollectionType.UCT_RoleUsers);

	public SPGroupCollection Groups => new SPGroupCollection(m_web, null, m_web, RoleDef, ownedGroups: false, SPGroupCollectionType.GRCT_GroupRole);

	public SPRoleType Type => RoleDef.Type;

	public string Description
	{
		get
		{
			return RoleDef.Description;
		}
		set
		{
			RoleDef.Description = value;
		}
	}

	public string Xml
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				GetXml(sPXmlTextWriter);
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	public override int ID => RoleDef.Id;

	public SPRights PermissionMask
	{
		get
		{
			return (SPRights)RoleDef.BasePermissions;
		}
		set
		{
			RoleDef.BasePermissions = SecurityUpgrade.ConvertSPRightsToSPBasePermissions(value, bDontRevoke: false);
		}
	}

	public SPWeb ParentWeb => m_web;

	private SPRoleDefinition RoleDef
	{
		get
		{
			if (m_roleDef == null)
			{
				m_roleDef = m_web.RoleDefinitions[m_name];
			}
			return m_roleDef;
		}
	}

	internal SPRole(SPWeb web, string name)
	{
		m_web = web;
		m_name = name;
		SQM.DpIncrementOne(SQMDP.DATAID_SPROLECOUNT);
	}

	internal void GetXml(XmlTextWriter w)
	{
		w.WriteStartElement("Role");
		w.WriteAttributeString("ID", ID.ToString(CultureInfo.InvariantCulture));
		w.WriteAttributeString("Name", Name);
		w.WriteAttributeString("Description", Description);
		w.WriteAttributeString("Type", ((int)RoleDef.Type).ToString(CultureInfo.InvariantCulture));
		w.WriteEndElement();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return Name;
	}

	public void Update()
	{
		RoleDef.Update();
	}

	public void AddUser(SPUser user)
	{
		AddPrincipal(user);
	}

	public void AddUser(string loginName, string email, string name, string notes)
	{
		SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(loginName, email, name, notes);
		sPRoleAssignment.RoleDefinitionBindings.Add(RoleDef);
		m_web.RoleAssignments.Add(sPRoleAssignment);
	}

	public void AddGroup(SPGroup group)
	{
		AddPrincipal(group);
	}

	public void RemoveUser(SPUser user)
	{
		RemovePrincipal(user);
	}

	public void RemoveGroup(SPGroup group)
	{
		RemovePrincipal(group);
	}

	private void AddPrincipal(SPPrincipal principal)
	{
		SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(principal);
		sPRoleAssignment.RoleDefinitionBindings.Add(RoleDef);
		m_web.RoleAssignments.Add(sPRoleAssignment);
	}

	private void RemovePrincipal(SPPrincipal principal)
	{
		SPRoleAssignment assignmentByPrincipal = m_web.RoleAssignments.GetAssignmentByPrincipal(principal);
		assignmentByPrincipal.RoleDefinitionBindings.Remove(RoleDef);
		assignmentByPrincipal.Update();
	}
}
