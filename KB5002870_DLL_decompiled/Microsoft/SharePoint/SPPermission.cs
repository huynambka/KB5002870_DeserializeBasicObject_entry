using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Obsolete("Use the SPRoleAssignment class instead")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPPermission
{
	private SPWeb m_web;

	private SPPermissionCollection m_permissions;

	private SPMember m_member;

	private object[,] m_arrPermsData;

	private uint m_index;

	public SPMember Member
	{
		get
		{
			if (m_arrPermsData == null)
			{
				throw new ArgumentException();
			}
			if (m_member == null)
			{
				if ((bool)m_arrPermsData[4u, m_index])
				{
					if (m_arrPermsData[6u, m_index] != null)
					{
						object[,] array = new object[8u, 1];
						array[0u, 0u] = m_arrPermsData[6u, m_index];
						array[1u, 0u] = m_arrPermsData[7u, m_index];
						array[2u, 0u] = m_arrPermsData[8u, m_index];
						array[3u, 0u] = m_arrPermsData[9u, m_index];
						array[4u, 0u] = m_arrPermsData[10u, m_index];
						array[5u, 0u] = m_arrPermsData[11u, m_index];
						array[6u, 0u] = m_arrPermsData[12u, m_index];
						array[7u, 0u] = m_arrPermsData[13u, m_index];
						m_member = new SPUser(m_web, null, null, array, 0u, 0, null, null, SPUserCollectionType.UCT_SiteUsers);
					}
					else
					{
						m_member = new SPUser(m_web, null, null, null, 0u, (int)m_arrPermsData[2u, m_index], null, null, SPUserCollectionType.UCT_SiteUsers);
					}
				}
				else if (m_arrPermsData[14u, m_index] != null)
				{
					object[,] array2 = new object[32u, 1];
					array2[0u, 0u] = m_arrPermsData[14u, m_index];
					array2[1u, 0u] = m_arrPermsData[15u, m_index];
					array2[2u, 0u] = m_arrPermsData[16u, m_index];
					array2[3u, 0u] = m_arrPermsData[0u, m_index];
					array2[4u, 0u] = m_arrPermsData[17u, m_index];
					array2[5u, 0u] = m_arrPermsData[18u, m_index];
					array2[6u, 0u] = !(bool)m_arrPermsData[18u, m_index];
					array2[7u, 0u] = m_arrPermsData[19u, m_index];
					array2[8u, 0u] = m_arrPermsData[5u, m_index];
					array2[9u, 0u] = m_arrPermsData[0u, m_index];
					m_member = new SPGroup(m_web, null, null, null, array2, 0u, 0, SPGroupCollectionType.GRCT_SiteWeb);
				}
				else
				{
					m_member = new SPGroup(m_web, null, null, null, null, 0u, (int)m_arrPermsData[2u, m_index], SPGroupCollectionType.GRCT_SiteWeb);
				}
			}
			return m_member;
		}
	}

	public SPRights PermissionMask
	{
		get
		{
			return (SPRights)BasePermissions;
		}
		set
		{
			if (value != PermissionMask)
			{
				ISecurableObject securableObject = (ISecurableObject)Parent;
				if (!securableObject.HasUniqueRoleAssignments)
				{
					securableObject.BreakRoleInheritance(copyRoleAssignments: true);
				}
				SPRoleDefinition roleDefinition = m_permissions.FindRoleDef(value);
				SPRoleAssignment assignmentByPrincipal = securableObject.RoleAssignments.GetAssignmentByPrincipal((SPPrincipal)Member);
				SPRoleDefinitionBindingCollection sPRoleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
				sPRoleDefinitionBindingCollection.Add(roleDefinition);
				assignmentByPrincipal.ImportRoleDefinitionBindings(sPRoleDefinitionBindingCollection);
				assignmentByPrincipal.Update();
			}
		}
	}

	public SPBasePermissions BasePermissions
	{
		get
		{
			if (m_arrPermsData == null)
			{
				throw new ArgumentException();
			}
			return (SPBasePermissions)SPUtility.ConvertInt32PairToULong((int)m_arrPermsData[21u, m_index], (int)m_arrPermsData[20u, m_index]);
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

	public object Parent => m_permissions.Parent;

	internal SPPermission(SPWeb web, SPPermissionCollection permissions, object[,] arrPermsData, uint index)
	{
		if (web == null)
		{
			throw new ArgumentException();
		}
		m_web = web;
		m_permissions = permissions;
		m_member = null;
		m_arrPermsData = arrPermsData;
		m_index = index;
		SQM.DpIncrementOne(SQMDP.DATAID_SPPERMISSIONCOUNT);
	}

	internal void GetXml(XmlTextWriter w)
	{
		if (m_arrPermsData == null)
		{
			throw new ArgumentException();
		}
		w.WriteStartElement("Permission");
		for (uint num = 0u; num < 6; num++)
		{
			string localName = Convert.ToString((SPPermissionCollection.PermFields)num);
			string text = "";
			if (num != 0 && num != 1)
			{
				text = Convert.ToString(m_arrPermsData[num, m_index]);
				w.WriteAttributeString(localName, text);
			}
		}
		if ((bool)m_arrPermsData[4u, m_index])
		{
			w.WriteAttributeString(Convert.ToString(SPPermissionCollection.PermFields.UserLogin), Convert.ToString(m_arrPermsData[9u, m_index]));
		}
		else if ((bool)m_arrPermsData[5u, m_index])
		{
			w.WriteAttributeString(Convert.ToString(SPPermissionCollection.PermFields.GroupName), Convert.ToString(m_arrPermsData[15u, m_index]));
		}
		else
		{
			w.WriteAttributeString("RoleName", Convert.ToString(m_arrPermsData[15u, m_index]));
		}
		w.WriteEndElement();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return Member.ID.ToString();
	}
}
