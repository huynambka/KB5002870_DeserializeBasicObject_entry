using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015B4 RID: 5556
	[Obsolete("Use the SPRoleAssignmentCollection class instead")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPPermissionCollection : SPBaseCollection
	{
		// Token: 0x0600E2AB RID: 58027 RVA: 0x005949C0 File Offset: 0x00592BC0
		internal SPPermissionCollection(SPWeb web, object TargetObject)
		{
			if (web == null)
			{
				throw new ArgumentException();
			}
			this.m_web = web;
			this.m_TargetObject = (ISecurableObject)TargetObject;
			this.m_dwCount = 0U;
			this.m_arrPermsData = null;
			this.m_bPermsDataInitialized = false;
			SQM.DpIncrementOne(SQMDP.DATAID_SPPERMISSIONCOLLECTIONCOUNT);
		}

		// Token: 0x1700451B RID: 17691
		// (get) Token: 0x0600E2AC RID: 58028 RVA: 0x00594A0E File Offset: 0x00592C0E
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bPermsDataInitialized;
			}
		}

		// Token: 0x1700451C RID: 17692
		// (get) Token: 0x0600E2AD RID: 58029 RVA: 0x00594A19 File Offset: 0x00592C19
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!this.m_bPermsDataInitialized)
				{
					this.InitPermissions();
				}
				return (int)this.m_dwCount;
			}
		}

		// Token: 0x1700451D RID: 17693
		public SPPermission this[SPMember member]
		{
			get
			{
				if (!this.m_bPermsDataInitialized)
				{
					this.InitPermissions();
				}
				return new SPPermission(this.m_web, this, this.m_arrPermsData, this.FindPerm(SPPermissionCollection.PermFields.MemberID, member.ID));
			}
		}

		// Token: 0x1700451E RID: 17694
		public SPPermission this[int index]
		{
			get
			{
				if (!this.m_bPermsDataInitialized)
				{
					this.InitPermissions();
				}
				if (index >= 0 && (long)index < (long)((ulong)this.m_dwCount) && this.m_dwCount != 0U)
				{
					return new SPPermission(this.m_web, this, this.m_arrPermsData, (uint)index);
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600E2B0 RID: 58032 RVA: 0x00594A9E File Offset: 0x00592C9E
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600E2B1 RID: 58033 RVA: 0x00594AA7 File Offset: 0x00592CA7
		internal override void Undirty()
		{
			if (!this.m_bPermsDataInitialized)
			{
				this.InitPermissions();
			}
		}

		// Token: 0x1700451F RID: 17695
		// (get) Token: 0x0600E2B2 RID: 58034 RVA: 0x00594AB7 File Offset: 0x00592CB7
		public bool Inherited
		{
			get
			{
				if (!this.m_bPermsDataInitialized)
				{
					this.InitPermissions();
				}
				return this.m_fInherited;
			}
		}

		// Token: 0x17004520 RID: 17696
		// (get) Token: 0x0600E2B3 RID: 58035 RVA: 0x00594AD0 File Offset: 0x00592CD0
		// (set) Token: 0x0600E2B4 RID: 58036 RVA: 0x00594B3C File Offset: 0x00592D3C
		public bool RequestAccess
		{
			get
			{
				if (this.m_TargetObject is SPWeb)
				{
					if (!this.m_web.HasUniqueRoleAssignments)
					{
						throw new SPException(SPResource.GetString("RequestAccessUniqueWebs", new object[0]));
					}
					return this.m_web.RequestAccessEnabled;
				}
				else
				{
					if (this.m_TargetObject is SPList)
					{
						return ((SPList)this.m_TargetObject).RequestAccessEnabled;
					}
					throw new ArgumentException();
				}
			}
			set
			{
				if (this.m_web.Site.WebApplication.Farm.Services.GetValue<SPWebService>().CreateActiveDirectoryAccounts)
				{
					throw new NotSupportedException();
				}
				if (this.m_TargetObject is SPWeb)
				{
					throw new SPException(SPResource.GetString("NoSetReqAccWeb", new object[0]));
				}
				if (this.m_TargetObject is SPList)
				{
					((SPList)this.m_TargetObject).RequestAccessEnabled = value;
					return;
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x17004521 RID: 17697
		// (get) Token: 0x0600E2B5 RID: 58037 RVA: 0x00594BBC File Offset: 0x00592DBC
		// (set) Token: 0x0600E2B6 RID: 58038 RVA: 0x00594C3E File Offset: 0x00592E3E
		public string RequestAccessEmail
		{
			get
			{
				if (this.m_TargetObject is SPWeb)
				{
					if (!this.m_web.HasUniqueRoleAssignments)
					{
						throw new SPException(SPResource.GetString("RequestAccessUniqueWebs", new object[0]));
					}
					return this.m_web.RequestAccessEmail;
				}
				else
				{
					if (this.m_TargetObject is SPList)
					{
						SPList splist = (SPList)this.m_TargetObject;
						splist.CheckPermissions(SPBasePermissions.EnumeratePermissions);
						return splist.ParentWeb.RequestAccessEmail;
					}
					throw new ArgumentException();
				}
			}
			set
			{
				if (!(this.m_TargetObject is SPWeb))
				{
					throw new SPException(SPResource.GetString("RequestAccessWebOnly", new object[0]));
				}
				this.m_web.RequestAccessEmail = value;
			}
		}

		// Token: 0x17004522 RID: 17698
		// (get) Token: 0x0600E2B7 RID: 58039 RVA: 0x00594C70 File Offset: 0x00592E70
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

		// Token: 0x0600E2B8 RID: 58040 RVA: 0x00594CD4 File Offset: 0x00592ED4
		internal void GetXml(XmlTextWriter w)
		{
			this.Undirty();
			w.WriteStartElement("Permissions");
			int num = 0;
			while ((long)num < (long)((ulong)this.m_dwCount))
			{
				this[num].GetXml(w);
				num++;
			}
			w.WriteEndElement();
		}

		// Token: 0x0600E2B9 RID: 58041 RVA: 0x00594D18 File Offset: 0x00592F18
		internal void GetXml2(XmlTextWriter w)
		{
			this.Undirty();
			if (this.m_TargetObject is SPWeb)
			{
				SPRoleDefinitionCollection roleDefinitions = this.m_web.RoleDefinitions;
				w.WriteStartElement("Permissions");
				for (int i = 0; i < roleDefinitions.Count; i++)
				{
					SPRoleDefinition sproleDefinition = roleDefinitions[i];
					w.WriteStartElement("Permission");
					w.WriteAttributeString("MemberID", sproleDefinition.Id.ToString(CultureInfo.InvariantCulture));
					w.WriteAttributeString("Mask", ((int)sproleDefinition.BasePermissions).ToString(CultureInfo.InvariantCulture));
					w.WriteAttributeString("MemberIsUser", "False");
					w.WriteAttributeString("MemberGlobal", "False");
					w.WriteAttributeString("RoleName", sproleDefinition.Name);
					w.WriteEndElement();
				}
				w.WriteEndElement();
				return;
			}
			w.WriteStartElement("Permissions");
			int num = 0;
			while ((long)num < (long)((ulong)this.m_dwCount))
			{
				this[num].GetXml(w);
				num++;
			}
			w.WriteEndElement();
		}

		// Token: 0x17004523 RID: 17699
		// (get) Token: 0x0600E2BA RID: 58042 RVA: 0x00594E2C File Offset: 0x0059302C
		public string Xml2
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetXml2(spxmlTextWriter);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x17004524 RID: 17700
		// (get) Token: 0x0600E2BB RID: 58043 RVA: 0x00594E90 File Offset: 0x00593090
		public object Parent
		{
			get
			{
				return this.m_TargetObject;
			}
		}

		// Token: 0x0600E2BC RID: 58044 RVA: 0x00594E98 File Offset: 0x00593098
		internal SPRoleDefinition FindRoleDef(SPRights perm)
		{
			SPRoleDefinition sproleDefinition = null;
			SPBasePermissions spbasePermissions = SecurityUpgrade.ConvertSPRightsToSPBasePermissions(perm, false);
			bool flag = this.m_TargetObject is SPList;
			bool flag2 = false;
			if (flag)
			{
				flag2 = ((SPList)this.m_TargetObject).BaseType == SPBaseType.DocumentLibrary;
			}
			int num = SecurityUpgrade.IdRoleMatch((uint)perm, flag, flag2);
			if (num != -1)
			{
				foreach (object obj in this.m_web.RoleDefinitions)
				{
					SPRoleDefinition sproleDefinition2 = (SPRoleDefinition)obj;
					if (num == sproleDefinition2.Id)
					{
						sproleDefinition = sproleDefinition2;
						break;
					}
				}
			}
			if (sproleDefinition == null)
			{
				foreach (object obj2 in this.m_web.RoleDefinitions)
				{
					SPRoleDefinition sproleDefinition3 = (SPRoleDefinition)obj2;
					if (spbasePermissions == sproleDefinition3.BasePermissions)
					{
						sproleDefinition = sproleDefinition3;
						break;
					}
				}
			}
			if (sproleDefinition == null)
			{
				Guid guid = Guid.NewGuid();
				if (!this.m_web.HasUniqueRoleDefinitions)
				{
					this.m_web.RoleDefinitions.BreakInheritance(true, true);
				}
				sproleDefinition = new SPRoleDefinition();
				sproleDefinition.Name = SPResource.GetString("AutoCreatedRoleName", new object[] { guid.ToString() });
				sproleDefinition.Description = SPResource.GetString("AutoCreatedRoleDescription", new object[0]);
				sproleDefinition.BasePermissions = spbasePermissions;
				this.m_web.RoleDefinitions.Add(sproleDefinition);
				sproleDefinition = this.m_web.RoleDefinitions[sproleDefinition.Name];
			}
			return sproleDefinition;
		}

		// Token: 0x0600E2BD RID: 58045 RVA: 0x00595050 File Offset: 0x00593250
		private SPRoleAssignment FindRoleAssignment(SPPrincipal principal)
		{
			SPRoleAssignment sproleAssignment;
			try
			{
				sproleAssignment = this.m_TargetObject.RoleAssignments.GetAssignmentByPrincipal(principal);
			}
			catch (ArgumentException)
			{
				sproleAssignment = new SPRoleAssignment(principal);
			}
			return sproleAssignment;
		}

		// Token: 0x0600E2BE RID: 58046 RVA: 0x0059508C File Offset: 0x0059328C
		private void AddRoleAssignment(SPRoleAssignment assignment, SPRoleDefinition roledef)
		{
			if (assignment.RoleDefinitionBindings.Contains(roledef))
			{
				return;
			}
			assignment.RoleDefinitionBindings.Add(roledef);
			if (!this.m_TargetObject.HasUniqueRoleAssignments)
			{
				this.m_TargetObject.BreakRoleInheritance(true);
			}
			this.m_TargetObject.RoleAssignments.Add(assignment);
		}

		// Token: 0x0600E2BF RID: 58047 RVA: 0x005950E0 File Offset: 0x005932E0
		private void AddPrincipal(SPPrincipal principal, SPRoleDefinition roledef)
		{
			SPRoleAssignment sproleAssignment = this.FindRoleAssignment(principal);
			this.AddRoleAssignment(sproleAssignment, roledef);
		}

		// Token: 0x0600E2C0 RID: 58048 RVA: 0x00595100 File Offset: 0x00593300
		private void ChangeRoleDefinition(SPWeb web, SPRole role)
		{
			if (web.HasUniqueRoleDefinitions)
			{
				SPRoleDefinitionCollection roleDefinitions = web.RoleDefinitions;
				foreach (object obj in roleDefinitions)
				{
					SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
					if (sproleDefinition.Id == role.ID)
					{
						sproleDefinition.BasePermissions = (SPBasePermissions)((long)role.PermissionMask);
						sproleDefinition.Update();
					}
				}
			}
		}

		// Token: 0x0600E2C1 RID: 58049 RVA: 0x00595180 File Offset: 0x00593380
		public void Add(SPMember member, SPRights permissionMask)
		{
			SPRoleDefinition sproleDefinition = null;
			if (member is SPPrincipal)
			{
				sproleDefinition = this.FindRoleDef(permissionMask);
				this.AddPrincipal((SPPrincipal)member, sproleDefinition);
			}
			else
			{
				SPRole sprole = (SPRole)member;
				if (this.m_TargetObject is SPWeb)
				{
					this.ChangeRoleDefinition((SPWeb)this.m_TargetObject, sprole);
				}
				else if (this.m_TargetObject is SPList)
				{
					sproleDefinition = this.FindRoleDef(permissionMask);
					foreach (object obj in sprole.Users)
					{
						SPUser spuser = (SPUser)obj;
						this.AddPrincipal(spuser, sproleDefinition);
					}
					foreach (object obj2 in sprole.Groups)
					{
						SPGroup spgroup = (SPGroup)obj2;
						this.AddPrincipal(spgroup, sproleDefinition);
					}
				}
			}
			this.ClearAllVars();
		}

		// Token: 0x0600E2C2 RID: 58050 RVA: 0x005952A0 File Offset: 0x005934A0
		public void Remove(SPMember member)
		{
			this.RemovePermission(member.ID);
		}

		// Token: 0x0600E2C3 RID: 58051 RVA: 0x005952B0 File Offset: 0x005934B0
		public void Remove(int index)
		{
			if (!this.m_bPermsDataInitialized)
			{
				this.InitPermissions();
			}
			if (index >= 0 && (long)index < (long)((ulong)this.m_dwCount) && this.m_dwCount != 0U)
			{
				this.RemovePermission((int)this.m_arrPermsData[(int)((UIntPtr)2), (int)((UIntPtr)index)]);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x0600E2C4 RID: 58052 RVA: 0x00595304 File Offset: 0x00593504
		private void RemovePermission(int id)
		{
			ISecurableObject targetObject = this.m_TargetObject;
			targetObject.BreakRoleInheritance(true);
			targetObject.RoleAssignments.RemoveById(id);
			this.m_fInherited = false;
			this.ClearAllVars();
		}

		// Token: 0x0600E2C5 RID: 58053 RVA: 0x00595338 File Offset: 0x00593538
		public void ResetPermissions()
		{
			ISecurableObject targetObject = this.m_TargetObject;
			targetObject.ResetRoleInheritance();
			this.ClearAllVars();
		}

		// Token: 0x0600E2C6 RID: 58054 RVA: 0x00595358 File Offset: 0x00593558
		public void AddCollection(SPUserInfo[] addUsersInfo, SPRights[] addUsersPermissions, string[] addGroupsNames, SPRights[] addGroupsPermissions, string[] addRolesNames, SPRights[] addRolesPermissions)
		{
			bool flag = false;
			if (addUsersInfo != null && addUsersPermissions != null)
			{
				for (int i = 0; i < addUsersInfo.Length; i++)
				{
					SPRoleAssignment sproleAssignment = new SPRoleAssignment(addUsersInfo[i].LoginName, addUsersInfo[i].Name, addUsersInfo[i].Email, addUsersInfo[i].Notes);
					SPRoleDefinition sproleDefinition = this.FindRoleDef(addUsersPermissions[i]);
					this.AddRoleAssignment(sproleAssignment, sproleDefinition);
				}
			}
			if (addGroupsNames != null && addGroupsPermissions != null)
			{
				for (int i = 0; i < addGroupsNames.Length; i++)
				{
					try
					{
						SPGroup spgroup = this.m_web.SiteGroups[addGroupsNames[i]];
						this.Add(spgroup, addGroupsPermissions[i]);
					}
					catch (SPException)
					{
					}
				}
			}
			if (addRolesNames != null && addRolesPermissions != null)
			{
				for (int i = 0; i < addRolesNames.Length; i++)
				{
					try
					{
						SPRole sprole = this.m_web.Roles[addRolesNames[i]];
						this.Add(sprole, addRolesPermissions[i]);
					}
					catch (ArgumentException)
					{
					}
				}
			}
			if (flag)
			{
				this.m_web.Update();
				this.ClearAllVars();
			}
		}

		// Token: 0x0600E2C7 RID: 58055 RVA: 0x0059546C File Offset: 0x0059366C
		public void RemoveCollection(int[] removeIds)
		{
			ISecurableObject targetObject = this.m_TargetObject;
			targetObject.RoleAssignments.RemoveMembers(removeIds, -1);
			this.m_fInherited = false;
			this.ClearAllVars();
		}

		// Token: 0x0600E2C8 RID: 58056 RVA: 0x0059549A File Offset: 0x0059369A
		public void CheckPermissions(SPRights permissionMask)
		{
			this.m_TargetObject.CheckPermissions((SPBasePermissions)((long)permissionMask));
		}

		// Token: 0x0600E2C9 RID: 58057 RVA: 0x005954A9 File Offset: 0x005936A9
		public bool DoesUserHavePermissions(SPRights permissionMask)
		{
			return this.m_TargetObject.DoesUserHavePermissions((SPBasePermissions)((long)permissionMask));
		}

		// Token: 0x0600E2CA RID: 58058 RVA: 0x005954B8 File Offset: 0x005936B8
		private void InitPermissions()
		{
			uint num = 0U;
			uint num2 = 0U;
			object obj = null;
			bool flag;
			if (this.m_TargetObject is SPWeb)
			{
				this.m_web.Request.GetPermissionsDataAsSafeArray(this.m_web.Url, 0U, null, out num, out num2, out obj, out flag);
			}
			else
			{
				if (!(this.m_TargetObject is SPList))
				{
					throw new ArgumentException();
				}
				SPSecurity.SetListInHttpContext(HttpContext.Current, ((SPList)this.m_TargetObject).InternalName);
				this.m_web.Request.GetPermissionsDataAsSafeArray(this.m_web.Url, 1U, ((SPList)this.m_TargetObject).ID.ToString("B").ToUpper(CultureInfo.InvariantCulture), out num, out num2, out obj, out flag);
			}
			this.m_arrPermsData = (object[,])obj;
			this.m_dwCount = num2;
			this.m_fInherited = !flag;
			this.m_bPermsDataInitialized = true;
		}

		// Token: 0x0600E2CB RID: 58059 RVA: 0x0059559E File Offset: 0x0059379E
		private void ClearAllVars()
		{
			this.m_dwCount = 0U;
			this.m_arrPermsData = null;
			this.m_bPermsDataInitialized = false;
			this.m_web.InvalidatePermsCollections();
		}

		// Token: 0x0600E2CC RID: 58060 RVA: 0x005955C0 File Offset: 0x005937C0
		internal uint FindPerm(SPPermissionCollection.PermFields field, int iSearchValue)
		{
			for (uint num = 0U; num < this.m_dwCount; num += 1U)
			{
				if ((int)this.m_arrPermsData[(int)((UIntPtr)field), (int)((UIntPtr)num)] == iSearchValue)
				{
					return num;
				}
			}
			throw new SPException(SPResource.GetString("CannotFindPermission", new object[0]));
		}

		// Token: 0x04008EA1 RID: 36513
		private SPWeb m_web;

		// Token: 0x04008EA2 RID: 36514
		private ISecurableObject m_TargetObject;

		// Token: 0x04008EA3 RID: 36515
		private bool m_fInherited;

		// Token: 0x04008EA4 RID: 36516
		private uint m_dwCount;

		// Token: 0x04008EA5 RID: 36517
		private object[,] m_arrPermsData;

		// Token: 0x04008EA6 RID: 36518
		private bool m_bPermsDataInitialized;

		// Token: 0x020015B5 RID: 5557
		internal enum PermFields
		{
			// Token: 0x04008EA8 RID: 36520
			SiteID,
			// Token: 0x04008EA9 RID: 36521
			WebID,
			// Token: 0x04008EAA RID: 36522
			MemberID,
			// Token: 0x04008EAB RID: 36523
			Mask,
			// Token: 0x04008EAC RID: 36524
			MemberIsUser,
			// Token: 0x04008EAD RID: 36525
			MemberGlobal,
			// Token: 0x04008EAE RID: 36526
			MaxPermDescription,
			// Token: 0x04008EAF RID: 36527
			UserID = 6,
			// Token: 0x04008EB0 RID: 36528
			UserSID,
			// Token: 0x04008EB1 RID: 36529
			UserName,
			// Token: 0x04008EB2 RID: 36530
			UserLogin,
			// Token: 0x04008EB3 RID: 36531
			UserEmail,
			// Token: 0x04008EB4 RID: 36532
			UserNotes,
			// Token: 0x04008EB5 RID: 36533
			UserSiteAdmin,
			// Token: 0x04008EB6 RID: 36534
			UserDomainGroup,
			// Token: 0x04008EB7 RID: 36535
			GroupID,
			// Token: 0x04008EB8 RID: 36536
			GroupName,
			// Token: 0x04008EB9 RID: 36537
			GroupDescription,
			// Token: 0x04008EBA RID: 36538
			GroupOwnerID,
			// Token: 0x04008EBB RID: 36539
			GroupOwnerIsUser,
			// Token: 0x04008EBC RID: 36540
			GroupType,
			// Token: 0x04008EBD RID: 36541
			Mask64Low,
			// Token: 0x04008EBE RID: 36542
			Mask64High,
			// Token: 0x04008EBF RID: 36543
			Max
		}
	}
}
