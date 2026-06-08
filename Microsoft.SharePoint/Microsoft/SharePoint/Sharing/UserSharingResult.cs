using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E17 RID: 7703
	[ClientCallableType(ServerTypeId = "{782142B7-1BB8-495F-8A60-9940982DE38E}", ValueObject = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class UserSharingResult
	{
		// Token: 0x06012F8A RID: 77706 RVA: 0x0074D296 File Offset: 0x0074B496
		[ClientCallable]
		public UserSharingResult()
		{
			this.m_IsUserKnown = false;
			this.m_Status = false;
			this.m_CurrentRole = Role.None;
			this.m_AllowedRoles = new List<Role>();
			this.m_AllowedRoles.Add(Role.None);
			this.m_InvitationLink = null;
		}

		// Token: 0x17005B71 RID: 23409
		// (get) Token: 0x06012F8B RID: 77707 RVA: 0x0074D2D1 File Offset: 0x0074B4D1
		// (set) Token: 0x06012F8C RID: 77708 RVA: 0x0074D2D9 File Offset: 0x0074B4D9
		[ClientCallableProperty(SetProperty = false)]
		public bool IsUserKnown
		{
			get
			{
				return this.m_IsUserKnown;
			}
			internal set
			{
				this.m_IsUserKnown = value;
			}
		}

		// Token: 0x17005B72 RID: 23410
		// (get) Token: 0x06012F8D RID: 77709 RVA: 0x0074D2E2 File Offset: 0x0074B4E2
		// (set) Token: 0x06012F8E RID: 77710 RVA: 0x0074D2EA File Offset: 0x0074B4EA
		[ClientCallableProperty(SetProperty = false)]
		public bool Status
		{
			get
			{
				return this.m_Status;
			}
			internal set
			{
				this.m_Status = value;
			}
		}

		// Token: 0x17005B73 RID: 23411
		// (get) Token: 0x06012F8F RID: 77711 RVA: 0x0074D2F3 File Offset: 0x0074B4F3
		// (set) Token: 0x06012F90 RID: 77712 RVA: 0x0074D2FB File Offset: 0x0074B4FB
		[ClientCallableProperty(SetProperty = false)]
		public string Message
		{
			get
			{
				return this.m_Message;
			}
			internal set
			{
				this.m_Message = value;
			}
		}

		// Token: 0x17005B74 RID: 23412
		// (get) Token: 0x06012F91 RID: 77713 RVA: 0x0074D304 File Offset: 0x0074B504
		// (set) Token: 0x06012F92 RID: 77714 RVA: 0x0074D30C File Offset: 0x0074B50C
		[ClientCallableProperty(SetProperty = false)]
		public string User
		{
			get
			{
				return this.m_User;
			}
			internal set
			{
				this.m_User = value;
			}
		}

		// Token: 0x17005B75 RID: 23413
		// (get) Token: 0x06012F93 RID: 77715 RVA: 0x0074D315 File Offset: 0x0074B515
		// (set) Token: 0x06012F94 RID: 77716 RVA: 0x0074D31D File Offset: 0x0074B51D
		[ClientCallableProperty(SetProperty = false)]
		public string DisplayName
		{
			get
			{
				return this.m_DisplayName;
			}
			internal set
			{
				this.m_DisplayName = value;
			}
		}

		// Token: 0x17005B76 RID: 23414
		// (get) Token: 0x06012F95 RID: 77717 RVA: 0x0074D326 File Offset: 0x0074B526
		// (set) Token: 0x06012F96 RID: 77718 RVA: 0x0074D32E File Offset: 0x0074B52E
		[ClientCallableProperty(SetProperty = false)]
		public string Email
		{
			get
			{
				return this.m_Email;
			}
			internal set
			{
				this.m_Email = value;
			}
		}

		// Token: 0x17005B77 RID: 23415
		// (get) Token: 0x06012F97 RID: 77719 RVA: 0x0074D337 File Offset: 0x0074B537
		// (set) Token: 0x06012F98 RID: 77720 RVA: 0x0074D33F File Offset: 0x0074B53F
		[ClientCallableProperty(SetProperty = false)]
		public Role CurrentRole
		{
			get
			{
				return this.m_CurrentRole;
			}
			internal set
			{
				this.m_CurrentRole = value;
			}
		}

		// Token: 0x17005B78 RID: 23416
		// (get) Token: 0x06012F99 RID: 77721 RVA: 0x0074D348 File Offset: 0x0074B548
		[ClientCallableProperty(SetProperty = false)]
		public ReadOnlyCollection<Role> AllowedRoles
		{
			get
			{
				return new ReadOnlyCollection<Role>(this.m_AllowedRoles);
			}
		}

		// Token: 0x17005B79 RID: 23417
		// (get) Token: 0x06012F9A RID: 77722 RVA: 0x0074D355 File Offset: 0x0074B555
		// (set) Token: 0x06012F9B RID: 77723 RVA: 0x0074D35D File Offset: 0x0074B55D
		[ClientCallableProperty(SetProperty = false)]
		public Uri InvitationLink
		{
			get
			{
				return this.m_InvitationLink;
			}
			internal set
			{
				this.m_InvitationLink = value;
			}
		}

		// Token: 0x0400C6FB RID: 50939
		private string m_User;

		// Token: 0x0400C6FC RID: 50940
		private string m_DisplayName;

		// Token: 0x0400C6FD RID: 50941
		private string m_Email;

		// Token: 0x0400C6FE RID: 50942
		private bool m_IsUserKnown;

		// Token: 0x0400C6FF RID: 50943
		private bool m_Status;

		// Token: 0x0400C700 RID: 50944
		private string m_Message;

		// Token: 0x0400C701 RID: 50945
		private Role m_CurrentRole;

		// Token: 0x0400C702 RID: 50946
		private Uri m_InvitationLink;

		// Token: 0x0400C703 RID: 50947
		internal List<Role> m_AllowedRoles;
	}
}
