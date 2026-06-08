using System;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000919 RID: 2329
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPIrmSettings : SPAutoSerializingObject
	{
		// Token: 0x17001B42 RID: 6978
		// (get) Token: 0x060060CF RID: 24783 RVA: 0x002DD25B File Offset: 0x002DB45B
		// (set) Token: 0x060060D0 RID: 24784 RVA: 0x002DD263 File Offset: 0x002DB463
		public bool IrmRMSEnabled
		{
			get
			{
				return this.m_IrmEnabled;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_IrmEnabled = value;
			}
		}

		// Token: 0x17001B43 RID: 6979
		// (get) Token: 0x060060D1 RID: 24785 RVA: 0x002DD294 File Offset: 0x002DB494
		// (set) Token: 0x060060D2 RID: 24786 RVA: 0x002DD29C File Offset: 0x002DB49C
		public bool IrmAddinsEnabled
		{
			get
			{
				return this.m_IrmEnabledNonRMS;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_IrmEnabledNonRMS = value;
			}
		}

		// Token: 0x17001B44 RID: 6980
		// (get) Token: 0x060060D3 RID: 24787 RVA: 0x002DD2CD File Offset: 0x002DB4CD
		// (set) Token: 0x060060D4 RID: 24788 RVA: 0x002DD2D5 File Offset: 0x002DB4D5
		public bool IrmRMSUseAD
		{
			get
			{
				return this.m_IrmUseAD;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_IrmUseAD = value;
			}
		}

		// Token: 0x17001B45 RID: 6981
		// (get) Token: 0x060060D5 RID: 24789 RVA: 0x002DD306 File Offset: 0x002DB506
		// (set) Token: 0x060060D6 RID: 24790 RVA: 0x002DD30E File Offset: 0x002DB50E
		public bool IrmSubscriptionScopeSettingsEnabled
		{
			get
			{
				return this.m_IrmSubscriptionScopeSettingsEnabled;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_IrmSubscriptionScopeSettingsEnabled = value;
			}
		}

		// Token: 0x17001B46 RID: 6982
		// (get) Token: 0x060060D7 RID: 24791 RVA: 0x002DD33F File Offset: 0x002DB53F
		// (set) Token: 0x060060D8 RID: 24792 RVA: 0x002DD347 File Offset: 0x002DB547
		internal string IrmServiceAuthenticationCertificateName
		{
			get
			{
				return this.m_IrmServiceCertificateName;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_IrmServiceCertificateName = value;
			}
		}

		// Token: 0x17001B47 RID: 6983
		// (get) Token: 0x060060D9 RID: 24793 RVA: 0x002DD378 File Offset: 0x002DB578
		// (set) Token: 0x060060DA RID: 24794 RVA: 0x002DD380 File Offset: 0x002DB580
		internal string IrmServiceAuthenticationCertificateThumbprint
		{
			get
			{
				return this.m_IrmServiceCertificateThumbprint;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_IrmServiceCertificateThumbprint = value;
			}
		}

		// Token: 0x17001B48 RID: 6984
		// (get) Token: 0x060060DB RID: 24795 RVA: 0x002DD3B1 File Offset: 0x002DB5B1
		// (set) Token: 0x060060DC RID: 24796 RVA: 0x002DD3B9 File Offset: 0x002DB5B9
		public string IrmRMSCertServer
		{
			get
			{
				return this.m_IrmCertServer;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_IrmCertServer = value;
			}
		}

		// Token: 0x17001B49 RID: 6985
		// (get) Token: 0x060060DD RID: 24797 RVA: 0x002DD3EA File Offset: 0x002DB5EA
		// (set) Token: 0x060060DE RID: 24798 RVA: 0x002DD3F2 File Offset: 0x002DB5F2
		public uint IrmChanges
		{
			get
			{
				return this.m_IrmChanges;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_IrmChanges = value;
			}
		}

		// Token: 0x17001B4A RID: 6986
		// (get) Token: 0x060060DF RID: 24799 RVA: 0x002DD423 File Offset: 0x002DB623
		// (set) Token: 0x060060E0 RID: 24800 RVA: 0x002DD42B File Offset: 0x002DB62B
		public bool IrmUseOauth
		{
			get
			{
				return this.m_IrmUseOauth;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_IrmUseOauth = value;
			}
		}

		// Token: 0x040039E0 RID: 14816
		[Persisted]
		private bool m_IrmEnabled;

		// Token: 0x040039E1 RID: 14817
		[Persisted]
		private bool m_IrmEnabledNonRMS;

		// Token: 0x040039E2 RID: 14818
		[Persisted]
		private bool m_IrmUseAD = true;

		// Token: 0x040039E3 RID: 14819
		[Persisted]
		private bool m_IrmSubscriptionScopeSettingsEnabled;

		// Token: 0x040039E4 RID: 14820
		[Persisted]
		private string m_IrmCertServer = "";

		// Token: 0x040039E5 RID: 14821
		[Persisted]
		private string m_IrmServiceCertificateName = "";

		// Token: 0x040039E6 RID: 14822
		[Persisted]
		private string m_IrmServiceCertificateThumbprint = "";

		// Token: 0x040039E7 RID: 14823
		[Persisted]
		private bool m_IrmUseOauth;

		// Token: 0x040039E8 RID: 14824
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private uint m_IrmChanges;
	}
}
