using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001041 RID: 4161
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPExternalApplicationRequestProperties
	{
		// Token: 0x0600A8D7 RID: 43223 RVA: 0x004448F0 File Offset: 0x00442AF0
		internal SPExternalApplicationRequestProperties(SPWeb web, string applicationUrl, string applicationXml, string applicationPrincipalLogin, string requestTokenPrefix)
		{
			this.m_web = web;
			this.m_applicationUrl = applicationUrl;
			this.m_applicationXml = applicationXml;
			this.m_applicationPrincipal = applicationPrincipalLogin;
			this.m_requestTokenPrefix = requestTokenPrefix;
		}

		// Token: 0x1700333E RID: 13118
		// (get) Token: 0x0600A8D8 RID: 43224 RVA: 0x0044491D File Offset: 0x00442B1D
		public string RequestTokenPrefix
		{
			get
			{
				return this.m_requestTokenPrefix;
			}
		}

		// Token: 0x1700333F RID: 13119
		// (get) Token: 0x0600A8D9 RID: 43225 RVA: 0x00444925 File Offset: 0x00442B25
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x17003340 RID: 13120
		// (get) Token: 0x0600A8DA RID: 43226 RVA: 0x0044492D File Offset: 0x00442B2D
		public string ApplicationPrincipalLogOnName
		{
			get
			{
				return this.m_applicationPrincipal;
			}
		}

		// Token: 0x17003341 RID: 13121
		// (get) Token: 0x0600A8DB RID: 43227 RVA: 0x00444935 File Offset: 0x00442B35
		public string ApplicationUrl
		{
			get
			{
				return this.m_applicationUrl;
			}
		}

		// Token: 0x17003342 RID: 13122
		// (get) Token: 0x0600A8DC RID: 43228 RVA: 0x0044493D File Offset: 0x00442B3D
		public string ApplicationXml
		{
			get
			{
				return this.m_applicationXml;
			}
		}

		// Token: 0x04006106 RID: 24838
		private string m_requestTokenPrefix;

		// Token: 0x04006107 RID: 24839
		private SPWeb m_web;

		// Token: 0x04006108 RID: 24840
		private string m_applicationPrincipal;

		// Token: 0x04006109 RID: 24841
		private string m_applicationUrl;

		// Token: 0x0400610A RID: 24842
		private string m_applicationXml;
	}
}
