using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x02001025 RID: 4133
	internal sealed class SPApplicationPrincipalConfiguration
	{
		// Token: 0x0600A71A RID: 42778 RVA: 0x0043B998 File Offset: 0x00439B98
		internal SPApplicationPrincipalConfiguration(string nameIdentifier, List<string> applicationEndpointAuthorities, List<string> applicationPrincipalNames, List<Uri> redirectAddresses)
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

		// Token: 0x170032C4 RID: 12996
		// (get) Token: 0x0600A71B RID: 42779 RVA: 0x0043BA06 File Offset: 0x00439C06
		public string NameIdentifier
		{
			get
			{
				return this.m_NameIdentifier;
			}
		}

		// Token: 0x170032C5 RID: 12997
		// (get) Token: 0x0600A71C RID: 42780 RVA: 0x0043BA0E File Offset: 0x00439C0E
		public List<string> ApplicationEndpointAuthorities
		{
			get
			{
				return this.m_ApplicationEndpointAuthorities;
			}
		}

		// Token: 0x170032C6 RID: 12998
		// (get) Token: 0x0600A71D RID: 42781 RVA: 0x0043BA16 File Offset: 0x00439C16
		internal List<string> ApplicationPrincipalNames
		{
			get
			{
				return this.m_ApplicationPrincipalNames;
			}
		}

		// Token: 0x170032C7 RID: 12999
		// (get) Token: 0x0600A71E RID: 42782 RVA: 0x0043BA1E File Offset: 0x00439C1E
		public List<Uri> RedirectAddresses
		{
			get
			{
				return this.m_RedirectAddresses;
			}
		}

		// Token: 0x0400608F RID: 24719
		private string m_NameIdentifier;

		// Token: 0x04006090 RID: 24720
		private List<string> m_ApplicationEndpointAuthorities;

		// Token: 0x04006091 RID: 24721
		private List<string> m_ApplicationPrincipalNames;

		// Token: 0x04006092 RID: 24722
		private List<Uri> m_RedirectAddresses;
	}
}
