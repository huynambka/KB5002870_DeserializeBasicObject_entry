using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000222 RID: 546
	internal class SPUserActivityUser : ISPActivityUser
	{
		// Token: 0x06001D04 RID: 7428 RVA: 0x001C6BD4 File Offset: 0x001C4DD4
		internal SPUserActivityUser(SPUser user)
		{
			this.spuser = user;
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06001D05 RID: 7429 RVA: 0x001C6BE3 File Offset: 0x001C4DE3
		public string Email
		{
			get
			{
				return this.spuser.Email;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06001D06 RID: 7430 RVA: 0x001C6BF0 File Offset: 0x001C4DF0
		public string Title
		{
			get
			{
				return this.spuser.Name;
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06001D07 RID: 7431 RVA: 0x001C6BFD File Offset: 0x001C4DFD
		public string LoginName
		{
			get
			{
				return this.spuser.LoginName;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06001D08 RID: 7432 RVA: 0x001C6C0A File Offset: 0x001C4E0A
		public bool IsActive
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001D09 RID: 7433 RVA: 0x001C6C0D File Offset: 0x001C4E0D
		public bool IsShareByLinkGuestUser
		{
			get
			{
				return this.spuser.IsShareByLinkGuestUser;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06001D0A RID: 7434 RVA: 0x001C6C1A File Offset: 0x001C4E1A
		public bool IsShareByEmailGuestUser
		{
			get
			{
				return this.spuser.IsShareByEmailGuestUser;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06001D0B RID: 7435 RVA: 0x001C6C27 File Offset: 0x001C4E27
		public string SystemUserKey
		{
			get
			{
				return this.spuser.SystemUserKey;
			}
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x001C6C34 File Offset: 0x001C4E34
		public void SetIdentity(ActivityIdentity identity)
		{
			identity.Name = this.Title;
			identity.Email = this.Email;
			identity.UserPrincipalName = ActivityUtils.UpnFromLoginName(this.LoginName);
			identity.UserKey = this.SystemUserKey;
		}

		// Token: 0x040013D3 RID: 5075
		private SPUser spuser;
	}
}
