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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200097A RID: 2426
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPPolicyRoleCollection : SPAutoSerializingObject, IEnumerable
	{
		// Token: 0x17001C73 RID: 7283
		// (get) Token: 0x06006468 RID: 25704 RVA: 0x002F59F1 File Offset: 0x002F3BF1
		public int Count
		{
			get
			{
				return this.m_PolicyRoles.Count;
			}
		}

		// Token: 0x17001C74 RID: 7284
		// (get) Token: 0x06006469 RID: 25705 RVA: 0x002F59FE File Offset: 0x002F3BFE
		internal SPWebApplication Parent
		{
			get
			{
				return this.m_Parent;
			}
		}

		// Token: 0x17001C75 RID: 7285
		public SPPolicyRole this[int index]
		{
			get
			{
				SPPolicyRole sppolicyRole = this.m_PolicyRoles[index];
				sppolicyRole.Initialize(this);
				return sppolicyRole;
			}
		}

		// Token: 0x17001C76 RID: 7286
		public SPPolicyRole this[string name]
		{
			get
			{
				SPPolicyRole sppolicyRole = null;
				foreach (SPPolicyRole sppolicyRole2 in this.m_PolicyRoles)
				{
					if (sppolicyRole2.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase))
					{
						sppolicyRole = sppolicyRole2;
						sppolicyRole.Initialize(this);
						break;
					}
				}
				return sppolicyRole;
			}
		}

		// Token: 0x17001C77 RID: 7287
		// (get) Token: 0x0600646C RID: 25708 RVA: 0x002F5A98 File Offset: 0x002F3C98
		public string Xml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
				xmlTextWriter.WriteStartElement("PolicyRoleCollection");
				xmlTextWriter.WriteWhitespace(Environment.NewLine);
				foreach (SPPolicyRole sppolicyRole in this.m_PolicyRoles)
				{
					xmlTextWriter.WriteRaw(sppolicyRole.Xml);
				}
				xmlTextWriter.WriteWhitespace(Environment.NewLine);
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.Close();
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0600646D RID: 25709 RVA: 0x002F5B3C File Offset: 0x002F3D3C
		public SPPolicyRoleCollection()
		{
		}

		// Token: 0x0600646E RID: 25710 RVA: 0x002F5B44 File Offset: 0x002F3D44
		internal SPPolicyRoleCollection(SPWebApplication parent)
		{
			this.m_PolicyRoles = new List<SPPolicyRole>();
			this.m_Parent = parent;
		}

		// Token: 0x0600646F RID: 25711 RVA: 0x002F5B5E File Offset: 0x002F3D5E
		public SPPolicyRole Add(string name, string description)
		{
			return this.Add(name, description, SPBasePermissions.EmptyMask, SPBasePermissions.EmptyMask);
		}

		// Token: 0x06006470 RID: 25712 RVA: 0x002F5B6C File Offset: 0x002F3D6C
		public SPPolicyRole Add(string name, string description, SPBasePermissions grantRightsMask, SPBasePermissions denyRightsMask)
		{
			if (!this.m_Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPPolicyRole sppolicyRole = new SPPolicyRole(name, description, grantRightsMask, denyRightsMask, this);
			this.m_PolicyRoles.Add(sppolicyRole);
			this.EventLogAdd(sppolicyRole, PolicyChangeType.Add);
			return sppolicyRole;
		}

		// Token: 0x06006471 RID: 25713 RVA: 0x002F5BC4 File Offset: 0x002F3DC4
		public void Delete(int index)
		{
			if (!this.m_Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPPolicyRole sppolicyRole = this.m_PolicyRoles[index];
			this.UnbindDeletedRole(sppolicyRole);
			this.EventLogAdd(sppolicyRole, PolicyChangeType.Delete);
			this.m_PolicyRoles.RemoveAt(index);
		}

		// Token: 0x06006472 RID: 25714 RVA: 0x002F5C24 File Offset: 0x002F3E24
		public void Delete(string name)
		{
			if (!this.m_Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPPolicyRole sppolicyRole = this[name];
			if (sppolicyRole == null)
			{
				throw new SPException(SPResource.GetString("PolicyRoleNotFound", new object[0]));
			}
			this.UnbindDeletedRole(sppolicyRole);
			this.EventLogAdd(sppolicyRole, PolicyChangeType.Delete);
			if (sppolicyRole != null)
			{
				this.m_PolicyRoles.Remove(sppolicyRole);
			}
		}

		// Token: 0x06006473 RID: 25715 RVA: 0x002F5C9C File Offset: 0x002F3E9C
		public void DeleteById(Guid id)
		{
			if (!this.m_Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPPolicyRole byId = this.GetById(id);
			this.UnbindDeletedRole(byId);
			bool flag = false;
			foreach (SPPolicyRole sppolicyRole in this.m_PolicyRoles)
			{
				if (sppolicyRole.Id == id)
				{
					this.EventLogAdd(sppolicyRole, PolicyChangeType.Delete);
					this.m_PolicyRoles.Remove(sppolicyRole);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new SPException(SPResource.GetString("PolicyRoleNotFound", new object[0]));
			}
		}

		// Token: 0x06006474 RID: 25716 RVA: 0x002F5D64 File Offset: 0x002F3F64
		public SPPolicyRole GetById(Guid id)
		{
			SPPolicyRole sppolicyRole = null;
			foreach (SPPolicyRole sppolicyRole2 in this.m_PolicyRoles)
			{
				if (sppolicyRole2.Id == id)
				{
					sppolicyRole = sppolicyRole2;
					sppolicyRole.Initialize(this);
					break;
				}
			}
			return sppolicyRole;
		}

		// Token: 0x06006475 RID: 25717 RVA: 0x002F5DCC File Offset: 0x002F3FCC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator GetEnumerator()
		{
			return this.m_PolicyRoles.GetEnumerator();
		}

		// Token: 0x06006476 RID: 25718 RVA: 0x002F5DE0 File Offset: 0x002F3FE0
		public SPPolicyRole GetSpecialRole(SPPolicyRoleType type)
		{
			if (type != SPPolicyRoleType.None)
			{
				foreach (SPPolicyRole sppolicyRole in this.m_PolicyRoles)
				{
					if (sppolicyRole.Type == type)
					{
						SPPolicyRole sppolicyRole2 = sppolicyRole;
						sppolicyRole2.Initialize(this);
						return sppolicyRole2;
					}
				}
				throw new ArgumentException();
			}
			throw new ArgumentException();
		}

		// Token: 0x06006477 RID: 25719 RVA: 0x002F5E54 File Offset: 0x002F4054
		private void AddInternal(string name, string description, SPBasePermissions grantRightsMask, SPBasePermissions denyRightsMask, bool isSiteAuditor, bool isSiteAdmin, SPPolicyRoleType roleType, bool createOnly)
		{
			if (!createOnly)
			{
				foreach (SPPolicyRole sppolicyRole in this.m_PolicyRoles)
				{
					if (sppolicyRole.Name.Equals(name, StringComparison.CurrentCultureIgnoreCase))
					{
						if (sppolicyRole.GrantRightsMask == grantRightsMask && sppolicyRole.DenyRightsMask == denyRightsMask && sppolicyRole.IsSiteAdmin == isSiteAdmin && sppolicyRole.IsSiteAuditor == isSiteAuditor)
						{
							sppolicyRole.DefineType(roleType);
							return;
						}
						name = name + " " + Guid.NewGuid().ToString();
						break;
					}
				}
			}
			SPPolicyRole sppolicyRole2 = this.Add(name, description, grantRightsMask, denyRightsMask);
			sppolicyRole2.IsSiteAdmin = isSiteAdmin;
			sppolicyRole2.IsSiteAuditor = isSiteAuditor;
			sppolicyRole2.DefineType(roleType);
		}

		// Token: 0x06006478 RID: 25720 RVA: 0x002F5F30 File Offset: 0x002F4130
		internal void EnsureOutOfTheBoxRoles(bool createOnly)
		{
			this.AddInternal(SPResource.GetString("PolicyRoleAdminister", new object[0]), SPResource.GetString("PolicyRoleAdministerDesc", new object[0]), SPBasePermissions.FullMask, SPBasePermissions.EmptyMask, true, true, SPPolicyRoleType.FullControl, createOnly);
			this.AddInternal(SPResource.GetString("PolicyRoleFullRead", new object[0]), SPResource.GetString("PolicyRoleFullReadDesc", new object[0]), SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.ViewUsageData | SPBasePermissions.BrowseDirectories | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.EnumeratePermissions, SPBasePermissions.EmptyMask, true, false, SPPolicyRoleType.FullRead, createOnly);
			this.AddInternal(SPResource.GetString("PolicyRoleDenyWrite", new object[0]), SPResource.GetString("PolicyRoleDenyWriteDesc", new object[0]), SPBasePermissions.EmptyMask, (SPBasePermissions)4611685812065333150UL, false, false, SPPolicyRoleType.DenyWrite, createOnly);
			this.AddInternal(SPResource.GetString("PolicyRoleDenyAll", new object[0]), SPResource.GetString("PolicyRoleDenyAllDesc", new object[0]), SPBasePermissions.EmptyMask, SPBasePermissions.FullMask, false, false, SPPolicyRoleType.DenyAll, createOnly);
		}

		// Token: 0x06006479 RID: 25721 RVA: 0x002F6014 File Offset: 0x002F4214
		internal void UnbindDeletedRole(SPPolicyRole role)
		{
			if (!this.m_Parent.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (role.Type != SPPolicyRoleType.None)
			{
				throw new SPException(SPResource.GetString("PolicyRoleReserved", new object[] { role.Name }));
			}
			this.m_Parent.Policies.UnbindRoleFromAllPolicies(role.Id);
			foreach (object obj in Enum.GetValues(typeof(SPUrlZone)))
			{
				SPUrlZone spurlZone = (SPUrlZone)obj;
				this.m_Parent.ZonePolicies(spurlZone).UnbindRoleFromAllPolicies(role.Id);
			}
		}

		// Token: 0x0600647A RID: 25722 RVA: 0x002F60F0 File Offset: 0x002F42F0
		internal void EventLogAdd(SPPolicyRole role, PolicyChangeType type)
		{
			if (this.m_Parent.m_bDisablePolicyLogging)
			{
				return;
			}
			if (this.m_EventCache == null)
			{
				this.m_EventCache = new List<object>();
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPResource.GetString("EventLogWebApplication", new object[] { this.m_Parent.Name }));
			stringBuilder.AppendLine();
			switch (type)
			{
			case PolicyChangeType.Add:
				stringBuilder.Append(SPResource.GetString("PolicyRoleAddedEvent", new object[] { role.Name }));
				break;
			case PolicyChangeType.Delete:
				stringBuilder.Append(SPResource.GetString("PolicyRoleDeletedEvent", new object[] { role.Name }));
				break;
			case PolicyChangeType.Modify:
				stringBuilder.Append(SPResource.GetString("PolicyRoleModifiedEvent", new object[] { role.Name }));
				break;
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			if (role.IsSiteAdmin)
			{
				stringBuilder.AppendLine(SPResource.GetString("PolicyRoleIsSiteAdmin", new object[0]));
			}
			if (role.IsSiteAuditor)
			{
				stringBuilder.AppendLine(SPResource.GetString("PolicyRoleIsSiteAuditor", new object[0]));
			}
			if (role.IsSiteAdmin || role.IsSiteAuditor)
			{
				stringBuilder.AppendLine();
			}
			stringBuilder.Append(SPResource.GetString("PolicyRightsGrantedText", new object[] { SPUtility.PermissionName(role.GrantRightsMask) }));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.Append(SPResource.GetString("PolicyRightsDeniedText", new object[] { SPUtility.PermissionName(role.DenyRightsMask) }));
			this.m_EventCache.Add(stringBuilder.ToString());
			this.m_EventCache.Add(type);
		}

		// Token: 0x0600647B RID: 25723 RVA: 0x002F62C0 File Offset: 0x002F44C0
		internal void EventLogWrite()
		{
			if (this.m_EventCache != null)
			{
				string text = null;
				using (WindowsIdentity current = WindowsIdentity.GetCurrent())
				{
					text = current.Name;
				}
				for (int i = 0; i < this.m_EventCache.Count; i += 2)
				{
					switch ((PolicyChangeType)this.m_EventCache[i + 1])
					{
					case PolicyChangeType.Add:
						ULSEvent.eventULS6756.Send(text, this.m_EventCache[i].ToString());
						break;
					case PolicyChangeType.Delete:
						ULSEvent.eventULS6757.Send(text, this.m_EventCache[i].ToString());
						break;
					case PolicyChangeType.Modify:
						ULSEvent.eventULS6758.Send(text, this.m_EventCache[i].ToString());
						break;
					}
				}
				this.m_EventCache.Clear();
			}
		}

		// Token: 0x0600647C RID: 25724 RVA: 0x002F63AC File Offset: 0x002F45AC
		internal void Initialize(SPWebApplication parent)
		{
			this.m_Parent = parent;
			foreach (SPPolicyRole sppolicyRole in this.m_PolicyRoles)
			{
				sppolicyRole.Initialize(this);
			}
		}

		// Token: 0x04003BE3 RID: 15331
		[Persisted]
		private List<SPPolicyRole> m_PolicyRoles;

		// Token: 0x04003BE4 RID: 15332
		private SPWebApplication m_Parent;

		// Token: 0x04003BE5 RID: 15333
		internal List<object> m_EventCache;
	}
}
