using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B22 RID: 6946
	public class SPClaimMigrationContext
	{
		// Token: 0x06011430 RID: 70704 RVA: 0x006B3794 File Offset: 0x006B1994
		public SPClaimMigrationContext(SPSite site)
		{
			if (site == null)
			{
				ULS.SendTraceTag(6943814U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The site is null.");
				throw new ArgumentNullException("site");
			}
			this.m_Site = site;
		}

		// Token: 0x06011431 RID: 70705 RVA: 0x006B37C7 File Offset: 0x006B19C7
		public SPClaimMigrationContext(SPWebApplication webApplication)
		{
			if (null == webApplication)
			{
				ULS.SendTraceTag(6943815U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The webApplication is null.");
				throw new ArgumentNullException("webApplication");
			}
			this.m_WebApplication = webApplication;
		}

		// Token: 0x06011432 RID: 70706 RVA: 0x006B3800 File Offset: 0x006B1A00
		public SPClaimMigrationContext(SPWebApplication webApplication, Guid siteSubscriptionId)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829006U), ULSCat.msoulscat_WSS_Migrate, "webApplication", webApplication);
			SPArgumentHelper.LogAndThrowOnDefault<Guid>(TaggingUtilities.ReserveTag(20829007U), ULSCat.msoulscat_WSS_Migrate, "siteSubscriptionId", siteSubscriptionId);
			this.m_WebApplication = webApplication;
			this.m_SiteSubscriptionId = new SPSiteSubscriptionIdentifier(siteSubscriptionId);
		}

		// Token: 0x06011433 RID: 70707 RVA: 0x006B385A File Offset: 0x006B1A5A
		public SPClaimMigrationContext(SPIisWebService service)
		{
			if (null == service)
			{
				ULS.SendTraceTag(6943816U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The service is null.");
				throw new ArgumentNullException("service");
			}
			this.m_Service = service;
		}

		// Token: 0x06011434 RID: 70708 RVA: 0x006B3894 File Offset: 0x006B1A94
		public SPClaimMigrationContext(SPIisWebService service, SPSiteSubscriptionIdentifier siteSubscriptionId)
		{
			if (null == service)
			{
				ULS.SendTraceTag(6943817U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The service is null.");
				throw new ArgumentNullException("service");
			}
			if (null == siteSubscriptionId)
			{
				ULS.SendTraceTag(6943818U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The siteSubscriptionId is null.");
				throw new ArgumentNullException("siteSubscriptionId");
			}
			this.m_Service = service;
			this.m_SiteSubscriptionId = siteSubscriptionId;
		}

		// Token: 0x1700545C RID: 21596
		// (get) Token: 0x06011435 RID: 70709 RVA: 0x006B390C File Offset: 0x006B1B0C
		public SPWebApplication WebApplication
		{
			get
			{
				SPWebApplication spwebApplication = null;
				if (null != this.m_WebApplication)
				{
					spwebApplication = this.m_WebApplication;
				}
				else if (this.m_Site != null)
				{
					spwebApplication = this.m_Site.WebApplication;
				}
				return spwebApplication;
			}
		}

		// Token: 0x1700545D RID: 21597
		// (get) Token: 0x06011436 RID: 70710 RVA: 0x006B3947 File Offset: 0x006B1B47
		public SPSite Site
		{
			get
			{
				return this.m_Site;
			}
		}

		// Token: 0x1700545E RID: 21598
		// (get) Token: 0x06011437 RID: 70711 RVA: 0x006B394F File Offset: 0x006B1B4F
		public SPIisWebService Service
		{
			get
			{
				return this.m_Service;
			}
		}

		// Token: 0x1700545F RID: 21599
		// (get) Token: 0x06011438 RID: 70712 RVA: 0x006B3957 File Offset: 0x006B1B57
		public SPSiteSubscriptionIdentifier SiteSubscriptionId
		{
			get
			{
				return this.m_SiteSubscriptionId;
			}
		}

		// Token: 0x0400B6F5 RID: 46837
		private SPWebApplication m_WebApplication;

		// Token: 0x0400B6F6 RID: 46838
		private SPSite m_Site;

		// Token: 0x0400B6F7 RID: 46839
		private SPIisWebService m_Service;

		// Token: 0x0400B6F8 RID: 46840
		private SPSiteSubscriptionIdentifier m_SiteSubscriptionId;
	}
}
