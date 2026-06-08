using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013AD RID: 5037
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPExternalAppPrincipalCreationParameters
	{
		// Token: 0x0600C957 RID: 51543 RVA: 0x00507C18 File Offset: 0x00505E18
		public SPExternalAppPrincipalCreationParameters(string appIdentifier, string displayName, List<string> applicationEndpointAuthorities, SPAppPrincipalCredential credential)
		{
			if (string.IsNullOrEmpty(appIdentifier))
			{
				throw new ArgumentNullException("appIdentifier");
			}
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentNullException("displayName");
			}
			if (applicationEndpointAuthorities == null)
			{
				throw new ArgumentNullException("applicationEndpointAuthorities");
			}
			if (credential == null)
			{
				throw new ArgumentNullException("credential");
			}
			this.m_AppIdentifier = appIdentifier;
			this.m_DisplayName = displayName;
			this.m_ApplicationEndpointAuthorities = applicationEndpointAuthorities;
			this.m_Credential = credential;
			this.m_RedirectAddresses = new List<Uri>();
		}

		// Token: 0x17003CF0 RID: 15600
		// (get) Token: 0x0600C958 RID: 51544 RVA: 0x00507C96 File Offset: 0x00505E96
		internal string AppIdentifier
		{
			get
			{
				return this.m_AppIdentifier;
			}
		}

		// Token: 0x17003CF1 RID: 15601
		// (get) Token: 0x0600C959 RID: 51545 RVA: 0x00507C9E File Offset: 0x00505E9E
		internal string DisplayName
		{
			get
			{
				return this.m_DisplayName;
			}
		}

		// Token: 0x17003CF2 RID: 15602
		// (get) Token: 0x0600C95A RID: 51546 RVA: 0x00507CA6 File Offset: 0x00505EA6
		internal List<string> ApplicationEndpointAuthorities
		{
			get
			{
				return this.m_ApplicationEndpointAuthorities;
			}
		}

		// Token: 0x17003CF3 RID: 15603
		// (get) Token: 0x0600C95B RID: 51547 RVA: 0x00507CAE File Offset: 0x00505EAE
		internal SPAppPrincipalCredential Credential
		{
			get
			{
				return this.m_Credential;
			}
		}

		// Token: 0x17003CF4 RID: 15604
		// (get) Token: 0x0600C95C RID: 51548 RVA: 0x00507CB6 File Offset: 0x00505EB6
		public List<Uri> RedirectAddresses
		{
			get
			{
				return this.m_RedirectAddresses;
			}
		}

		// Token: 0x17003CF5 RID: 15605
		// (get) Token: 0x0600C95D RID: 51549 RVA: 0x00507CBE File Offset: 0x00505EBE
		// (set) Token: 0x0600C95E RID: 51550 RVA: 0x00507CC6 File Offset: 0x00505EC6
		public bool TrustedForDelegation
		{
			get
			{
				return this.m_TrustedForDelegation;
			}
			set
			{
				this.m_TrustedForDelegation = value;
			}
		}

		// Token: 0x17003CF6 RID: 15606
		// (get) Token: 0x0600C95F RID: 51551 RVA: 0x00507CCF File Offset: 0x00505ECF
		// (set) Token: 0x0600C960 RID: 51552 RVA: 0x00507CD7 File Offset: 0x00505ED7
		internal bool DelegateAppPermissions
		{
			get
			{
				return this.m_DelegateAppPermissions;
			}
			set
			{
				this.m_DelegateAppPermissions = value;
			}
		}

		// Token: 0x17003CF7 RID: 15607
		// (get) Token: 0x0600C961 RID: 51553 RVA: 0x00507CE0 File Offset: 0x00505EE0
		// (set) Token: 0x0600C962 RID: 51554 RVA: 0x00507CE8 File Offset: 0x00505EE8
		public bool SkipExternalDirectoryRegistration
		{
			get
			{
				return this.m_SkipExternalDirectoryRegistration;
			}
			set
			{
				this.m_SkipExternalDirectoryRegistration = value;
			}
		}

		// Token: 0x04008218 RID: 33304
		private string m_AppIdentifier;

		// Token: 0x04008219 RID: 33305
		private string m_DisplayName;

		// Token: 0x0400821A RID: 33306
		private List<string> m_ApplicationEndpointAuthorities;

		// Token: 0x0400821B RID: 33307
		private List<Uri> m_RedirectAddresses;

		// Token: 0x0400821C RID: 33308
		private SPAppPrincipalCredential m_Credential;

		// Token: 0x0400821D RID: 33309
		private bool m_TrustedForDelegation;

		// Token: 0x0400821E RID: 33310
		private bool m_DelegateAppPermissions;

		// Token: 0x0400821F RID: 33311
		private bool m_SkipExternalDirectoryRegistration;
	}
}
