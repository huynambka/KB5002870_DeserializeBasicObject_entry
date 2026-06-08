using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001605 RID: 5637
	[Obsolete("Use the SPRoleDefinition class instead")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPRole : SPMember
	{
		// Token: 0x0600E58C RID: 58764 RVA: 0x005A46A0 File Offset: 0x005A28A0
		internal SPRole(SPWeb web, string name)
		{
			this.m_web = web;
			this.m_name = name;
			SQM.DpIncrementOne(SQMDP.DATAID_SPROLECOUNT);
		}

		// Token: 0x17004616 RID: 17942
		// (get) Token: 0x0600E58D RID: 58765 RVA: 0x005A46C0 File Offset: 0x005A28C0
		// (set) Token: 0x0600E58E RID: 58766 RVA: 0x005A46CD File Offset: 0x005A28CD
		public string Name
		{
			get
			{
				return this.RoleDef.Name;
			}
			set
			{
				this.RoleDef.Name = value;
			}
		}

		// Token: 0x17004617 RID: 17943
		// (get) Token: 0x0600E58F RID: 58767 RVA: 0x005A46DB File Offset: 0x005A28DB
		public SPUserCollection Users
		{
			get
			{
				return new SPUserCollection(this.m_web, null, this.m_web, this.RoleDef, SPUserCollectionType.UCT_RoleUsers);
			}
		}

		// Token: 0x17004618 RID: 17944
		// (get) Token: 0x0600E590 RID: 58768 RVA: 0x005A46F6 File Offset: 0x005A28F6
		public SPGroupCollection Groups
		{
			get
			{
				return new SPGroupCollection(this.m_web, null, this.m_web, this.RoleDef, false, SPGroupCollectionType.GRCT_GroupRole);
			}
		}

		// Token: 0x17004619 RID: 17945
		// (get) Token: 0x0600E591 RID: 58769 RVA: 0x005A4712 File Offset: 0x005A2912
		public SPRoleType Type
		{
			get
			{
				return this.RoleDef.Type;
			}
		}

		// Token: 0x1700461A RID: 17946
		// (get) Token: 0x0600E592 RID: 58770 RVA: 0x005A471F File Offset: 0x005A291F
		// (set) Token: 0x0600E593 RID: 58771 RVA: 0x005A472C File Offset: 0x005A292C
		public string Description
		{
			get
			{
				return this.RoleDef.Description;
			}
			set
			{
				this.RoleDef.Description = value;
			}
		}

		// Token: 0x1700461B RID: 17947
		// (get) Token: 0x0600E594 RID: 58772 RVA: 0x005A473C File Offset: 0x005A293C
		public string Xml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetXml(spxmlTextWriter);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x1700461C RID: 17948
		// (get) Token: 0x0600E595 RID: 58773 RVA: 0x005A47A0 File Offset: 0x005A29A0
		public override int ID
		{
			get
			{
				return this.RoleDef.Id;
			}
		}

		// Token: 0x1700461D RID: 17949
		// (get) Token: 0x0600E596 RID: 58774 RVA: 0x005A47AD File Offset: 0x005A29AD
		// (set) Token: 0x0600E597 RID: 58775 RVA: 0x005A47BB File Offset: 0x005A29BB
		public SPRights PermissionMask
		{
			get
			{
				return (SPRights)this.RoleDef.BasePermissions;
			}
			set
			{
				this.RoleDef.BasePermissions = SecurityUpgrade.ConvertSPRightsToSPBasePermissions(value, false);
			}
		}

		// Token: 0x1700461E RID: 17950
		// (get) Token: 0x0600E598 RID: 58776 RVA: 0x005A47CF File Offset: 0x005A29CF
		public SPWeb ParentWeb
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x0600E599 RID: 58777 RVA: 0x005A47D8 File Offset: 0x005A29D8
		internal void GetXml(XmlTextWriter w)
		{
			w.WriteStartElement("Role");
			w.WriteAttributeString("ID", this.ID.ToString(CultureInfo.InvariantCulture));
			w.WriteAttributeString("Name", this.Name);
			w.WriteAttributeString("Description", this.Description);
			w.WriteAttributeString("Type", ((int)this.RoleDef.Type).ToString(CultureInfo.InvariantCulture));
			w.WriteEndElement();
		}

		// Token: 0x0600E59A RID: 58778 RVA: 0x005A4859 File Offset: 0x005A2A59
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x0600E59B RID: 58779 RVA: 0x005A4861 File Offset: 0x005A2A61
		public void Update()
		{
			this.RoleDef.Update();
		}

		// Token: 0x0600E59C RID: 58780 RVA: 0x005A486E File Offset: 0x005A2A6E
		public void AddUser(SPUser user)
		{
			this.AddPrincipal(user);
		}

		// Token: 0x0600E59D RID: 58781 RVA: 0x005A4878 File Offset: 0x005A2A78
		public void AddUser(string loginName, string email, string name, string notes)
		{
			SPRoleAssignment sproleAssignment = new SPRoleAssignment(loginName, email, name, notes);
			sproleAssignment.RoleDefinitionBindings.Add(this.RoleDef);
			this.m_web.RoleAssignments.Add(sproleAssignment);
		}

		// Token: 0x0600E59E RID: 58782 RVA: 0x005A48B2 File Offset: 0x005A2AB2
		public void AddGroup(SPGroup group)
		{
			this.AddPrincipal(group);
		}

		// Token: 0x0600E59F RID: 58783 RVA: 0x005A48BB File Offset: 0x005A2ABB
		public void RemoveUser(SPUser user)
		{
			this.RemovePrincipal(user);
		}

		// Token: 0x0600E5A0 RID: 58784 RVA: 0x005A48C4 File Offset: 0x005A2AC4
		public void RemoveGroup(SPGroup group)
		{
			this.RemovePrincipal(group);
		}

		// Token: 0x1700461F RID: 17951
		// (get) Token: 0x0600E5A1 RID: 58785 RVA: 0x005A48CD File Offset: 0x005A2ACD
		private SPRoleDefinition RoleDef
		{
			get
			{
				if (this.m_roleDef == null)
				{
					this.m_roleDef = this.m_web.RoleDefinitions[this.m_name];
				}
				return this.m_roleDef;
			}
		}

		// Token: 0x0600E5A2 RID: 58786 RVA: 0x005A48FC File Offset: 0x005A2AFC
		private void AddPrincipal(SPPrincipal principal)
		{
			SPRoleAssignment sproleAssignment = new SPRoleAssignment(principal);
			sproleAssignment.RoleDefinitionBindings.Add(this.RoleDef);
			this.m_web.RoleAssignments.Add(sproleAssignment);
		}

		// Token: 0x0600E5A3 RID: 58787 RVA: 0x005A4934 File Offset: 0x005A2B34
		private void RemovePrincipal(SPPrincipal principal)
		{
			SPRoleAssignment assignmentByPrincipal = this.m_web.RoleAssignments.GetAssignmentByPrincipal(principal);
			assignmentByPrincipal.RoleDefinitionBindings.Remove(this.RoleDef);
			assignmentByPrincipal.Update();
		}

		// Token: 0x04009084 RID: 36996
		private string m_name;

		// Token: 0x04009085 RID: 36997
		private SPRoleDefinition m_roleDef;

		// Token: 0x04009086 RID: 36998
		private SPWeb m_web;
	}
}
