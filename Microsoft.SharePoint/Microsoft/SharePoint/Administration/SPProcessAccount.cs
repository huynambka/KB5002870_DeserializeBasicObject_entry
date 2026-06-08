using System;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200097B RID: 2427
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPProcessAccount
	{
		// Token: 0x0600647D RID: 25725 RVA: 0x002F6408 File Offset: 0x002F4608
		internal SPProcessAccount(NTAccount ntAccount, SecureString password)
		{
			if (null == ntAccount)
			{
				throw new ArgumentNullException("ntAccount");
			}
			this.m_Sid = (SecurityIdentifier)ntAccount.Translate(typeof(SecurityIdentifier));
			this.m_SecurePassword = password;
			if (SPUserUtility.VirtualAccountEnabled)
			{
				this.m_IdentityType = SPUserUtility.GetIdentityType(this.m_Sid);
			}
		}

		// Token: 0x0600647E RID: 25726 RVA: 0x002F646C File Offset: 0x002F466C
		internal SPProcessAccount(SecurityIdentifier sid, SecureString password)
		{
			if (null == sid)
			{
				throw new ArgumentNullException("sid");
			}
			this.m_Sid = sid;
			this.m_SecurePassword = password;
			if (SPUserUtility.VirtualAccountEnabled)
			{
				this.m_IdentityType = SPUserUtility.GetIdentityType(this.m_Sid);
			}
		}

		// Token: 0x0600647F RID: 25727 RVA: 0x002F64B9 File Offset: 0x002F46B9
		internal SPProcessAccount(IdentityType identityType, SecurityIdentifier sid, SecureString password)
		{
			if (!SPUserUtility.IsVirtualAccountIdentityType(identityType) && null == sid)
			{
				throw new ArgumentNullException("sid");
			}
			this.m_IdentityType = identityType;
			this.m_Sid = sid;
			this.m_SecurePassword = password;
		}

		// Token: 0x06006480 RID: 25728 RVA: 0x002F64F4 File Offset: 0x002F46F4
		internal SPProcessAccount(string username, SecureString password)
		{
			SecurityIdentifier securityIdentifier = null;
			try
			{
				securityIdentifier = SPUserUtility.AccountNameToSid(username);
			}
			catch (IdentityNotMappedException ex)
			{
				throw new SPException(SPResource.GetString("UserCouldNotBeFound", new object[] { username }), ex);
			}
			this.m_Sid = securityIdentifier;
			this.m_SecurePassword = password;
			if (SPUserUtility.VirtualAccountEnabled)
			{
				this.m_IdentityType = SPUserUtility.GetIdentityType(this.m_Sid);
			}
		}

		// Token: 0x06006481 RID: 25729 RVA: 0x002F6568 File Offset: 0x002F4768
		internal SPProcessAccount(SPProcessIdentity processIdentity)
		{
			if (null == processIdentity)
			{
				throw new ArgumentNullException("processIdentity");
			}
			this.m_Sid = processIdentity.GetCurrentSecurityIdentifier();
			if (SPUserUtility.VirtualAccountEnabled)
			{
				this.m_IdentityType = processIdentity.CurrentIdentityType;
			}
			if (null != processIdentity.ManagedAccount)
			{
				this.m_PasswordInManagedAccount = true;
			}
		}

		// Token: 0x06006482 RID: 25730 RVA: 0x002F65C4 File Offset: 0x002F47C4
		internal SPProcessAccount(SPManagedAccount managedAccount)
		{
			if (null == managedAccount)
			{
				throw new ArgumentNullException("managedAccount");
			}
			this.m_Sid = managedAccount.Sid;
			this.m_PasswordInManagedAccount = true;
			if (SPUserUtility.VirtualAccountEnabled)
			{
				this.m_IdentityType = SPUserUtility.GetIdentityType(this.m_Sid);
			}
		}

		// Token: 0x17001C78 RID: 7288
		// (get) Token: 0x06006483 RID: 25731 RVA: 0x002F6616 File Offset: 0x002F4816
		public SecurityIdentifier SecurityIdentifier
		{
			get
			{
				return this.m_Sid;
			}
		}

		// Token: 0x06006484 RID: 25732 RVA: 0x002F6620 File Offset: 0x002F4820
		public void ValidateLogonAccount()
		{
			if (this.m_PasswordInManagedAccount)
			{
				this.ManagedAccount.Verify();
				return;
			}
			string text = this.LookupName();
			SPFarm.ValidateLogonAccount(ref text, this.m_SecurePassword);
		}

		// Token: 0x06006485 RID: 25733 RVA: 0x002F6658 File Offset: 0x002F4858
		public string LookupName()
		{
			if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsIISAppPoolVirtualAccountIdentityType(this.m_IdentityType))
			{
				return this.m_IdentityType.ToString();
			}
			if (null == this.m_Sid)
			{
				return null;
			}
			return SPUserUtility.SidToAccountName(this.m_Sid);
		}

		// Token: 0x17001C79 RID: 7289
		// (get) Token: 0x06006486 RID: 25734 RVA: 0x002F66A5 File Offset: 0x002F48A5
		internal IdentityType IdentityType
		{
			get
			{
				if (SPUserUtility.VirtualAccountEnabled)
				{
					return this.m_IdentityType;
				}
				return SPProcessAccount.GetIdentityType(this.m_Sid);
			}
		}

		// Token: 0x06006487 RID: 25735 RVA: 0x002F66C0 File Offset: 0x002F48C0
		private SPManagedAccount GetManagedAccountHelper(bool createIfMissing)
		{
			if (this.IdentityType != IdentityType.SpecificUser)
			{
				return null;
			}
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return null;
			}
			SPFarmManagedAccountCollection spfarmManagedAccountCollection = new SPFarmManagedAccountCollection(local);
			if (createIfMissing)
			{
				bool flag;
				SPManagedAccount spmanagedAccount = spfarmManagedAccountCollection.FindOrCreateAccount(this.m_Sid, out flag);
				if (!flag)
				{
					spmanagedAccount.SetPassword(this.m_SecurePassword);
				}
				return spmanagedAccount;
			}
			return spfarmManagedAccountCollection[this.m_Sid];
		}

		// Token: 0x17001C7A RID: 7290
		// (get) Token: 0x06006488 RID: 25736 RVA: 0x002F6720 File Offset: 0x002F4920
		internal SPManagedAccount ManagedAccount
		{
			get
			{
				return this.GetManagedAccountHelper(false);
			}
		}

		// Token: 0x06006489 RID: 25737 RVA: 0x002F6729 File Offset: 0x002F4929
		internal SPManagedAccount FindOrCreateManagedAccount()
		{
			return this.GetManagedAccountHelper(true);
		}

		// Token: 0x0600648A RID: 25738 RVA: 0x002F6734 File Offset: 0x002F4934
		public static SPProcessAccount LookupManagedAccount(SecurityIdentifier sid)
		{
			if (null == sid)
			{
				return null;
			}
			SPProcessAccount spprocessAccount = null;
			if (IdentityType.SpecificUser != SPProcessAccount.GetIdentityType(sid))
			{
				spprocessAccount = new SPProcessAccount(sid, null);
			}
			else
			{
				SPFarm local = SPFarm.Local;
				if (null != local)
				{
					SPFarmManagedAccountCollection spfarmManagedAccountCollection = new SPFarmManagedAccountCollection(local);
					SPManagedAccount spmanagedAccount = spfarmManagedAccountCollection[sid];
					if (null != spmanagedAccount)
					{
						spprocessAccount = new SPProcessAccount(spmanagedAccount);
					}
				}
			}
			return spprocessAccount;
		}

		// Token: 0x17001C7B RID: 7291
		// (get) Token: 0x0600648B RID: 25739 RVA: 0x002F6790 File Offset: 0x002F4990
		internal bool IsDomainAccount
		{
			get
			{
				return IdentityType.SpecificUser == this.IdentityType && !SPUserUtility.IsLocalAccount(this.SecurityIdentifier);
			}
		}

		// Token: 0x17001C7C RID: 7292
		// (get) Token: 0x0600648C RID: 25740 RVA: 0x002F67AB File Offset: 0x002F49AB
		internal bool IsVirtualAccount
		{
			get
			{
				return SPUserUtility.IsVirtualAccountIdentityType(this.m_IdentityType);
			}
		}

		// Token: 0x0600648D RID: 25741 RVA: 0x002F67B8 File Offset: 0x002F49B8
		internal static IdentityType GetIdentityType(SecurityIdentifier sid)
		{
			if (SPUserUtility.VirtualAccountEnabled)
			{
				return SPUserUtility.GetIdentityType(sid);
			}
			if (null == sid)
			{
				throw new ArgumentNullException("sid");
			}
			if (sid.IsWellKnown(WellKnownSidType.NetworkServiceSid))
			{
				return IdentityType.NetworkService;
			}
			if (sid.IsWellKnown(WellKnownSidType.LocalServiceSid))
			{
				return IdentityType.LocalService;
			}
			if (sid.IsWellKnown(WellKnownSidType.LocalSystemSid))
			{
				return IdentityType.LocalSystem;
			}
			return IdentityType.SpecificUser;
		}

		// Token: 0x0600648E RID: 25742 RVA: 0x002F680C File Offset: 0x002F4A0C
		public override string ToString()
		{
			if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccountIdentityType(this.m_IdentityType))
			{
				return this.m_IdentityType.ToString();
			}
			if (null == this.m_Sid)
			{
				return string.Empty;
			}
			return this.m_Sid.ToString();
		}

		// Token: 0x04003BE6 RID: 15334
		private SecurityIdentifier m_Sid;

		// Token: 0x04003BE7 RID: 15335
		private SecureString m_SecurePassword;

		// Token: 0x04003BE8 RID: 15336
		private bool m_PasswordInManagedAccount;

		// Token: 0x04003BE9 RID: 15337
		private IdentityType m_IdentityType;

		// Token: 0x04003BEA RID: 15338
		public static readonly SPProcessAccount LocalService = new SPProcessAccount(new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null), null);

		// Token: 0x04003BEB RID: 15339
		public static readonly SPProcessAccount LocalSystem = new SPProcessAccount(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), null);

		// Token: 0x04003BEC RID: 15340
		public static readonly SPProcessAccount NetworkService = new SPProcessAccount(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), null);
	}
}
