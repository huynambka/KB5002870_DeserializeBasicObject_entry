using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001607 RID: 5639
	[SubsetCallableType]
	[ClientCallableType(Name = "RoleAssignment", ServerTypeId = "{07da03be-4d19-48f3-9c5f-7c67b134a93b}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", EntityKeyPropertyNames = "PrincipalId", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/RoleAssignments({principalid})")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRoleAssignment
	{
		// Token: 0x17004626 RID: 17958
		// (get) Token: 0x0600E5B7 RID: 58807 RVA: 0x005A4D01 File Offset: 0x005A2F01
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "identifier", Type = ClientCallableConstraintType.Custom, Value = "The identifier of the user or group MUST be greater than zero. ")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPPrincipal Member
		{
			get
			{
				return this.m_principal;
			}
		}

		// Token: 0x17004627 RID: 17959
		// (get) Token: 0x0600E5B8 RID: 58808 RVA: 0x005A4D09 File Offset: 0x005A2F09
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetRoleAssignmentCanonicalId(this);
			}
		}

		// Token: 0x17004628 RID: 17960
		// (get) Token: 0x0600E5B9 RID: 58809 RVA: 0x005A4D11 File Offset: 0x005A2F11
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public SPRoleDefinitionBindingCollection RoleDefinitionBindings
		{
			get
			{
				if (this.m_roleBindings == null)
				{
					this.m_roleBindings = new SPRoleDefinitionBindingCollection();
				}
				return this.m_roleBindings;
			}
		}

		// Token: 0x17004629 RID: 17961
		// (get) Token: 0x0600E5BA RID: 58810 RVA: 0x005A4D2C File Offset: 0x005A2F2C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public ISecurableObject Parent
		{
			get
			{
				return this.ParentSecurableObject;
			}
		}

		// Token: 0x1700462A RID: 17962
		// (get) Token: 0x0600E5BB RID: 58811 RVA: 0x005A4D34 File Offset: 0x005A2F34
		public SPSecurableObject ParentSecurableObject
		{
			get
			{
				return this.m_parent;
			}
		}

		// Token: 0x1700462B RID: 17963
		// (get) Token: 0x0600E5BC RID: 58812 RVA: 0x005A4D3C File Offset: 0x005A2F3C
		[ClientCallable]
		internal int PrincipalId
		{
			get
			{
				if (this.m_principal == null)
				{
					throw new ArgumentNullException("Member");
				}
				return this.m_principal.ID;
			}
		}

		// Token: 0x0600E5BD RID: 58813 RVA: 0x005A4D5C File Offset: 0x005A2F5C
		internal SPRoleAssignment(SPSecurableObject parent, SPPrincipal principal, SPRoleDefinitionBindingCollection roleBindings)
		{
			this.m_parent = parent;
			this.m_principal = principal;
			this.m_roleBindings = roleBindings;
			this.PopulateRoleIdsFromRoleBindings(this.m_roleBindings);
		}

		// Token: 0x0600E5BE RID: 58814 RVA: 0x005A4D88 File Offset: 0x005A2F88
		private void PopulateRoleIdsFromRoleBindings(SPRoleDefinitionBindingCollection roleBindings)
		{
			if (roleBindings != null && roleBindings.Count > 0)
			{
				this.m_originalRoleIds = new List<int>(roleBindings.Count);
				for (int i = 0; i < roleBindings.Count; i++)
				{
					this.m_originalRoleIds.Add(roleBindings[i].Id);
				}
				return;
			}
			this.m_originalRoleIds = null;
		}

		// Token: 0x0600E5BF RID: 58815 RVA: 0x005A4DE2 File Offset: 0x005A2FE2
		public SPRoleAssignment(SPPrincipal principal)
		{
			if (principal == null)
			{
				throw new ArgumentNullException();
			}
			this.m_principal = principal;
		}

		// Token: 0x0600E5C0 RID: 58816 RVA: 0x005A4DFC File Offset: 0x005A2FFC
		public SPRoleAssignment(string LoginName, string Email, string Name, string Notes)
		{
			SPGlobal.FilterSize(LoginName, 251, "loginName");
			SPGlobal.FilterSize(Email, 255, "email");
			SPGlobal.FilterSize(Name, 255, "name");
			SPGlobal.FilterSize(Notes, 1023, "notes");
			this.m_strLogin = LoginName;
			this.m_strEmail = Email;
			this.m_strName = Name;
			this.m_strNotes = Notes;
		}

		// Token: 0x1700462C RID: 17964
		// (get) Token: 0x0600E5C1 RID: 58817 RVA: 0x005A4E6D File Offset: 0x005A306D
		internal string LoginName
		{
			get
			{
				return this.m_strLogin;
			}
		}

		// Token: 0x1700462D RID: 17965
		// (get) Token: 0x0600E5C2 RID: 58818 RVA: 0x005A4E75 File Offset: 0x005A3075
		internal string Email
		{
			get
			{
				return this.m_strEmail;
			}
		}

		// Token: 0x1700462E RID: 17966
		// (get) Token: 0x0600E5C3 RID: 58819 RVA: 0x005A4E7D File Offset: 0x005A307D
		internal string Name
		{
			get
			{
				return this.m_strName;
			}
		}

		// Token: 0x1700462F RID: 17967
		// (get) Token: 0x0600E5C4 RID: 58820 RVA: 0x005A4E85 File Offset: 0x005A3085
		internal string Notes
		{
			get
			{
				return this.m_strNotes;
			}
		}

		// Token: 0x0600E5C5 RID: 58821 RVA: 0x005A4E8D File Offset: 0x005A308D
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		public void ImportRoleDefinitionBindings(SPRoleDefinitionBindingCollection roleDefinitionBindings)
		{
			this.m_roleBindings = roleDefinitionBindings;
		}

		// Token: 0x0600E5C6 RID: 58822 RVA: 0x005A4E98 File Offset: 0x005A3098
		[ClientCallable]
		public void Update()
		{
			if (this.m_parent == null)
			{
				throw new ArgumentException(SPResource.GetString("ErrorCannotUpdateNewAssignment", new object[0]));
			}
			this.m_parent.RoleAssignments.UpdateAssignment(this.Member.ID, this.RoleDefinitionBindings, this.m_originalRoleIds, false, false, false, false, null);
			this.PopulateRoleIdsFromRoleBindings(this.RoleDefinitionBindings);
		}

		// Token: 0x0600E5C7 RID: 58823 RVA: 0x005A4EFB File Offset: 0x005A30FB
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		internal void Delete()
		{
			this.m_parent.RoleAssignments.Remove(this.m_principal);
		}

		// Token: 0x0400908A RID: 37002
		private SPPrincipal m_principal;

		// Token: 0x0400908B RID: 37003
		private List<int> m_originalRoleIds;

		// Token: 0x0400908C RID: 37004
		private SPRoleDefinitionBindingCollection m_roleBindings;

		// Token: 0x0400908D RID: 37005
		private SPSecurableObject m_parent;

		// Token: 0x0400908E RID: 37006
		private string m_strLogin;

		// Token: 0x0400908F RID: 37007
		private string m_strEmail;

		// Token: 0x04009090 RID: 37008
		private string m_strName;

		// Token: 0x04009091 RID: 37009
		private string m_strNotes;
	}
}
