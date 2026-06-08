using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001321 RID: 4897
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPRequestContext
	{
		// Token: 0x0600C3ED RID: 50157 RVA: 0x004F1D5D File Offset: 0x004EFF5D
		private SPRequestContext(HttpContext context)
		{
		}

		// Token: 0x0600C3EE RID: 50158 RVA: 0x004F1D68 File Offset: 0x004EFF68
		internal static SPRequestContext GetCurrent(HttpContext context)
		{
			if (context == null)
			{
				return null;
			}
			string text = "HttpHandlerSPRequestContext";
			SPRequestContext sprequestContext = (SPRequestContext)context.Items[text];
			if (sprequestContext == null)
			{
				sprequestContext = new SPRequestContext(context);
				context.Items[text] = sprequestContext;
			}
			return sprequestContext;
		}

		// Token: 0x17003AD8 RID: 15064
		// (get) Token: 0x0600C3EF RID: 50159 RVA: 0x004F1DAA File Offset: 0x004EFFAA
		internal static SPRequestContext Current
		{
			get
			{
				return SPRequestContext.GetCurrent(HttpContext.Current);
			}
		}

		// Token: 0x0600C3F0 RID: 50160 RVA: 0x004F1DB8 File Offset: 0x004EFFB8
		internal static void RegisterSite(SPSite site)
		{
			SPRequestContext sprequestContext = SPRequestContext.Current;
			if (sprequestContext != null)
			{
				sprequestContext.AddToOpenedSites(site);
			}
		}

		// Token: 0x0600C3F1 RID: 50161 RVA: 0x004F1DD8 File Offset: 0x004EFFD8
		internal static void UnregisterSite(SPSite site)
		{
			SPRequestContext sprequestContext = SPRequestContext.Current;
			if (sprequestContext != null)
			{
				sprequestContext.RemoveFromOpenedSites(site);
			}
		}

		// Token: 0x17003AD9 RID: 15065
		// (get) Token: 0x0600C3F2 RID: 50162 RVA: 0x004F1DF6 File Offset: 0x004EFFF6
		// (set) Token: 0x0600C3F3 RID: 50163 RVA: 0x004F1DFE File Offset: 0x004EFFFE
		internal bool DisallowSiteRegistration
		{
			get
			{
				return this.m_bDisallowSiteRegistration;
			}
			set
			{
				this.m_bDisallowSiteRegistration = value;
			}
		}

		// Token: 0x17003ADA RID: 15066
		// (get) Token: 0x0600C3F4 RID: 50164 RVA: 0x004F1E07 File Offset: 0x004F0007
		internal SPElementProvider ElementProvider
		{
			get
			{
				if (this.m_provider == null)
				{
					this.m_provider = new SPElementProvider();
				}
				return this.m_provider;
			}
		}

		// Token: 0x0600C3F5 RID: 50165 RVA: 0x004F1E22 File Offset: 0x004F0022
		private void AddToOpenedSites(SPSite site)
		{
			if (this.m_bDisallowSiteRegistration)
			{
				return;
			}
			if (this.m_openedSites == null)
			{
				this.m_openedSites = new List<SPSite>();
			}
			this.m_openedSites.Add(site);
		}

		// Token: 0x0600C3F6 RID: 50166 RVA: 0x004F1E4C File Offset: 0x004F004C
		private bool RemoveFromOpenedSites(SPSite site)
		{
			bool flag = false;
			if (this.m_openedSites != null)
			{
				flag = this.m_openedSites.Remove(site);
			}
			return flag;
		}

		// Token: 0x0600C3F7 RID: 50167 RVA: 0x004F1E74 File Offset: 0x004F0074
		private SPSite FindSiteInOpenedSitesInternal(ref SPUserToken userToken, Guid siteId)
		{
			SPSite spsite = null;
			if (this.m_openedSites != null)
			{
				foreach (SPSite spsite2 in this.m_openedSites)
				{
					if (spsite2.ID == siteId && spsite2.UserToken.CompareUser(userToken))
					{
						spsite = spsite2;
						break;
					}
				}
			}
			return spsite;
		}

		// Token: 0x0600C3F8 RID: 50168 RVA: 0x004F1EEC File Offset: 0x004F00EC
		internal SPSite FindSiteInOpenedSites(Guid siteId)
		{
			SPUserToken defaultUserToken = SPSecurity.GetDefaultUserToken();
			if (defaultUserToken != null)
			{
				return this.FindSiteInOpenedSitesInternal(ref defaultUserToken, siteId);
			}
			return null;
		}

		// Token: 0x040072EA RID: 29418
		private List<SPSite> m_openedSites;

		// Token: 0x040072EB RID: 29419
		private bool m_bDisallowSiteRegistration;

		// Token: 0x040072EC RID: 29420
		private SPElementProvider m_provider;
	}
}
