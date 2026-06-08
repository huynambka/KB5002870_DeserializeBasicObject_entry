using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E1C RID: 7708
	internal class DocumentSharingKnownPrincipal : DocumentSharingPrincipal
	{
		// Token: 0x06012FBA RID: 77754 RVA: 0x0074E17C File Offset: 0x0074C37C
		public DocumentSharingKnownPrincipal(SPPrincipalInfo principalInfo, bool validateExistingPermissions, Role role, UserSharingResult userSharingResult)
			: base(role, userSharingResult)
		{
			this.SpPrincipal = null;
			this.PrincipalInfo = principalInfo;
			this.m_validateExistingPermissions = validateExistingPermissions;
		}

		// Token: 0x06012FBB RID: 77755 RVA: 0x0074E19C File Offset: 0x0074C39C
		public DocumentSharingKnownPrincipal(string principalLoginName, bool principalIsGroup, bool validateExistingPermissions, SPRoleDefinition principalRoleDefinition, SPRoleAssignment principalRoleAssignment)
			: base(Role.None, new UserSharingResult())
		{
			this.PrincipalInfo = null;
			this.SpPrincipal = null;
			this.m_spRoleDefinition = principalRoleDefinition;
			this.m_validateExistingPermissions = validateExistingPermissions;
			this.SetDerivedProperties(principalRoleAssignment, principalLoginName, principalIsGroup);
		}

		// Token: 0x17005B86 RID: 23430
		// (get) Token: 0x06012FBC RID: 77756 RVA: 0x0074E1D1 File Offset: 0x0074C3D1
		public override UserSharingResult SharingResult
		{
			get
			{
				return this.m_userSharingResult;
			}
		}

		// Token: 0x17005B87 RID: 23431
		// (get) Token: 0x06012FBD RID: 77757 RVA: 0x0074E1D9 File Offset: 0x0074C3D9
		public override string LoginName
		{
			get
			{
				return this.m_principalLoginName;
			}
		}

		// Token: 0x17005B88 RID: 23432
		// (get) Token: 0x06012FBE RID: 77758 RVA: 0x0074E1E1 File Offset: 0x0074C3E1
		public SPRoleDefinition RoleDefinition
		{
			get
			{
				return this.m_spRoleDefinition;
			}
		}

		// Token: 0x17005B89 RID: 23433
		// (get) Token: 0x06012FBF RID: 77759 RVA: 0x0074E1E9 File Offset: 0x0074C3E9
		public SPRoleAssignment RoleAssigment
		{
			get
			{
				return this.m_principalRoleAssignment;
			}
		}

		// Token: 0x17005B8A RID: 23434
		// (get) Token: 0x06012FC0 RID: 77760 RVA: 0x0074E1F1 File Offset: 0x0074C3F1
		internal bool IsIntendedForRemoval
		{
			get
			{
				return base.SharingRole == Role.None && this.RoleDefinition == null;
			}
		}

		// Token: 0x17005B8B RID: 23435
		// (get) Token: 0x06012FC1 RID: 77761 RVA: 0x0074E206 File Offset: 0x0074C406
		public bool IsGroup
		{
			get
			{
				return this.m_principalIsGroup;
			}
		}

		// Token: 0x17005B8C RID: 23436
		// (get) Token: 0x06012FC2 RID: 77762 RVA: 0x0074E20E File Offset: 0x0074C40E
		public bool ValidateExistingPermissions
		{
			get
			{
				return this.m_validateExistingPermissions;
			}
		}

		// Token: 0x06012FC3 RID: 77763 RVA: 0x0074E218 File Offset: 0x0074C418
		internal override void SetupEmailNotification(List<SPUser> editUsers, List<SPUser> viewUsers, List<string> externalLoginsForView, List<string> externalLoginsForEdit)
		{
			SPUser spuser = this.SpPrincipal as SPUser;
			if (spuser != null)
			{
				this.AddToUserList(editUsers, viewUsers, spuser);
				return;
			}
			SPGroup spgroup = this.SpPrincipal as SPGroup;
			try
			{
				if (spgroup != null && spgroup.CanCurrentUserViewMembership)
				{
					foreach (object obj in spgroup.Users)
					{
						SPUser spuser2 = (SPUser)obj;
						if (!string.IsNullOrEmpty(spuser2.Email))
						{
							this.AddToUserList(editUsers, viewUsers, spuser2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23425248U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SetupEmailNotification: Unable to get group members. GroupId = {0}. Exception: {1}", new object[]
				{
					(spgroup != null) ? spgroup.ID : (-1),
					ex
				});
			}
		}

		// Token: 0x06012FC4 RID: 77764 RVA: 0x0074E304 File Offset: 0x0074C504
		private void AddToUserList(List<SPUser> editUsers, List<SPUser> viewUsers, SPUser user)
		{
			if (base.SharingRole == Role.View)
			{
				viewUsers.Add(user);
				return;
			}
			if (base.SharingRole == Role.Edit || base.SharingRole == Role.Owner)
			{
				editUsers.Add(user);
			}
		}

		// Token: 0x17005B8D RID: 23437
		// (get) Token: 0x06012FC6 RID: 77766 RVA: 0x0074E397 File Offset: 0x0074C597
		// (set) Token: 0x06012FC5 RID: 77765 RVA: 0x0074E330 File Offset: 0x0074C530
		internal SPPrincipal SpPrincipal
		{
			get
			{
				return this.m_spPrincipal;
			}
			private set
			{
				if (value != null && value != this.m_spPrincipal)
				{
					this.m_spPrincipal = value;
					this.SetDerivedProperties(new SPRoleAssignment(this.SpPrincipal), this.SpPrincipal.LoginName, this.SpPrincipal is SPGroup);
					return;
				}
				if (value == null && value != this.m_spPrincipal)
				{
					this.m_spPrincipal = null;
					this.SetDerivedProperties(null, null, false);
				}
			}
		}

		// Token: 0x17005B8E RID: 23438
		// (get) Token: 0x06012FC8 RID: 77768 RVA: 0x0074E419 File Offset: 0x0074C619
		// (set) Token: 0x06012FC7 RID: 77767 RVA: 0x0074E3A0 File Offset: 0x0074C5A0
		internal SPPrincipalInfo PrincipalInfo
		{
			get
			{
				return this.m_principalInfo;
			}
			private set
			{
				if (value != null && value != this.m_principalInfo)
				{
					this.m_principalInfo = value;
					this.SetDerivedProperties(new SPRoleAssignment(this.PrincipalInfo.LoginName, this.PrincipalInfo.Email, this.PrincipalInfo.DisplayName, null), this.PrincipalInfo.LoginName, this.PrincipalInfo.IsSharePointGroup);
					return;
				}
				if (value == null && value != this.PrincipalInfo)
				{
					this.SetDerivedProperties(null, null, false);
				}
			}
		}

		// Token: 0x06012FC9 RID: 77769 RVA: 0x0074E421 File Offset: 0x0074C621
		internal void InitializeSecondPhase(SPPrincipal principal, SPRoleDefinition spRoleDefinition)
		{
			this.SpPrincipal = principal;
			this.m_spRoleDefinition = spRoleDefinition;
		}

		// Token: 0x06012FCA RID: 77770 RVA: 0x0074E431 File Offset: 0x0074C631
		private void SetDerivedProperties(SPRoleAssignment roleAssignment, string loginName, bool isGroup)
		{
			this.m_principalRoleAssignment = roleAssignment;
			this.m_principalLoginName = loginName;
			this.m_principalIsGroup = isGroup;
		}

		// Token: 0x0400C712 RID: 50962
		internal static int unresolvedPrincipalId = -1;

		// Token: 0x0400C713 RID: 50963
		private SPPrincipalInfo m_principalInfo;

		// Token: 0x0400C714 RID: 50964
		private SPPrincipal m_spPrincipal;

		// Token: 0x0400C715 RID: 50965
		private SPRoleDefinition m_spRoleDefinition;

		// Token: 0x0400C716 RID: 50966
		private string m_principalLoginName;

		// Token: 0x0400C717 RID: 50967
		private SPRoleAssignment m_principalRoleAssignment;

		// Token: 0x0400C718 RID: 50968
		private bool m_principalIsGroup;

		// Token: 0x0400C719 RID: 50969
		private bool m_validateExistingPermissions;
	}
}
