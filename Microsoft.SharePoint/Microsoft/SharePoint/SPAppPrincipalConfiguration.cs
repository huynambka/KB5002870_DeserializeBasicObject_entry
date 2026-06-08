using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001268 RID: 4712
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppPrincipalConfiguration
	{
		// Token: 0x0600BAAA RID: 47786 RVA: 0x004BC984 File Offset: 0x004BAB84
		internal SPAppPrincipalConfiguration(string nameIdentifier, List<string> applicationEndpointAuthorities, List<string> applicationPrincipalNames, List<Uri> redirectAddresses)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			if (applicationEndpointAuthorities == null)
			{
				throw new ArgumentNullException("applicationEndpointAuthorities");
			}
			if (applicationPrincipalNames == null)
			{
				throw new ArgumentNullException("applicationPrincipalNames");
			}
			if (redirectAddresses == null)
			{
				throw new ArgumentNullException("redirectAddresses");
			}
			this.m_NameIdentifier = nameIdentifier;
			this.m_ApplicationEndpointAuthorities = applicationEndpointAuthorities;
			this.m_ApplicationPrincipalNames = applicationPrincipalNames;
			this.m_RedirectAddresses = redirectAddresses;
		}

		// Token: 0x170037C5 RID: 14277
		// (get) Token: 0x0600BAAB RID: 47787 RVA: 0x004BC9F2 File Offset: 0x004BABF2
		public string NameIdentifier
		{
			get
			{
				return this.m_NameIdentifier;
			}
		}

		// Token: 0x170037C6 RID: 14278
		// (get) Token: 0x0600BAAC RID: 47788 RVA: 0x004BC9FA File Offset: 0x004BABFA
		public List<string> ApplicationEndpointAuthorities
		{
			get
			{
				return this.m_ApplicationEndpointAuthorities;
			}
		}

		// Token: 0x170037C7 RID: 14279
		// (get) Token: 0x0600BAAD RID: 47789 RVA: 0x004BCA02 File Offset: 0x004BAC02
		internal List<string> ApplicationPrincipalNames
		{
			get
			{
				return this.m_ApplicationPrincipalNames;
			}
		}

		// Token: 0x170037C8 RID: 14280
		// (get) Token: 0x0600BAAE RID: 47790 RVA: 0x004BCA0A File Offset: 0x004BAC0A
		public List<Uri> RedirectAddresses
		{
			get
			{
				return this.m_RedirectAddresses;
			}
		}

		// Token: 0x04006DFC RID: 28156
		private string m_NameIdentifier;

		// Token: 0x04006DFD RID: 28157
		private List<string> m_ApplicationEndpointAuthorities;

		// Token: 0x04006DFE RID: 28158
		private List<string> m_ApplicationPrincipalNames;

		// Token: 0x04006DFF RID: 28159
		private List<Uri> m_RedirectAddresses;
	}
}
