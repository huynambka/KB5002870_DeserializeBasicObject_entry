using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009DE RID: 2526
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteCreationParameters
	{
		// Token: 0x0600695E RID: 26974 RVA: 0x0031F148 File Offset: 0x0031D348
		private SPSiteCreationParameters(SPWebApplication webApplication, Uri uri, bool hostHeader, SPSiteSubscription siteSubscription, SPDatabaseServiceInstance sqlServerInstance)
		{
			this.m_WebApplication = webApplication;
			this.m_Uri = uri;
			this.m_HostHeader = hostHeader;
			this.m_SiteSubscription = siteSubscription;
			this.m_sqlServerInstance = sqlServerInstance;
		}

		// Token: 0x0600695F RID: 26975 RVA: 0x0031F175 File Offset: 0x0031D375
		internal static SPSiteCreationParameters Create(SPWebApplication webApplication, Uri uri, bool hostHeader, SPSiteSubscription siteSubscription, SPDatabaseServiceInstance sqlServerInstance = null)
		{
			if (null == webApplication)
			{
				throw new ArgumentNullException("webApplication");
			}
			if (null == uri)
			{
				throw new ArgumentNullException("uri");
			}
			return new SPSiteCreationParameters(webApplication, uri, hostHeader, siteSubscription, sqlServerInstance);
		}

		// Token: 0x17001DD0 RID: 7632
		// (get) Token: 0x06006960 RID: 26976 RVA: 0x0031F1AA File Offset: 0x0031D3AA
		public SPWebApplication WebApplication
		{
			get
			{
				return this.m_WebApplication;
			}
		}

		// Token: 0x17001DD1 RID: 7633
		// (get) Token: 0x06006961 RID: 26977 RVA: 0x0031F1B2 File Offset: 0x0031D3B2
		public Uri Uri
		{
			get
			{
				return this.m_Uri;
			}
		}

		// Token: 0x17001DD2 RID: 7634
		// (get) Token: 0x06006962 RID: 26978 RVA: 0x0031F1BA File Offset: 0x0031D3BA
		public bool HostHeader
		{
			get
			{
				return this.m_HostHeader;
			}
		}

		// Token: 0x17001DD3 RID: 7635
		// (get) Token: 0x06006963 RID: 26979 RVA: 0x0031F1C2 File Offset: 0x0031D3C2
		public SPSiteSubscription SiteSubscription
		{
			get
			{
				return this.m_SiteSubscription;
			}
		}

		// Token: 0x17001DD4 RID: 7636
		// (get) Token: 0x06006964 RID: 26980 RVA: 0x0031F1CA File Offset: 0x0031D3CA
		public SPDatabaseServiceInstance ServiceInstance
		{
			get
			{
				return this.m_sqlServerInstance;
			}
		}

		// Token: 0x04003E2E RID: 15918
		private SPWebApplication m_WebApplication;

		// Token: 0x04003E2F RID: 15919
		private Uri m_Uri;

		// Token: 0x04003E30 RID: 15920
		private bool m_HostHeader;

		// Token: 0x04003E31 RID: 15921
		private SPSiteSubscription m_SiteSubscription;

		// Token: 0x04003E32 RID: 15922
		private SPDatabaseServiceInstance m_sqlServerInstance;
	}
}
