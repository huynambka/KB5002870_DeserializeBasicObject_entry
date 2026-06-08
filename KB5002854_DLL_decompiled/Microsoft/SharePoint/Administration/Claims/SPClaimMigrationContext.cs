using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

public class SPClaimMigrationContext
{
	private SPWebApplication m_WebApplication;

	private SPSite m_Site;

	private SPIisWebService m_Service;

	private SPSiteSubscriptionIdentifier m_SiteSubscriptionId;

	public SPWebApplication WebApplication
	{
		get
		{
			SPWebApplication result = null;
			if (null != m_WebApplication)
			{
				result = m_WebApplication;
			}
			else if (m_Site != null)
			{
				result = m_Site.WebApplication;
			}
			return result;
		}
	}

	public SPSite Site => m_Site;

	public SPIisWebService Service => m_Service;

	public SPSiteSubscriptionIdentifier SiteSubscriptionId => m_SiteSubscriptionId;

	public SPClaimMigrationContext(SPSite site)
	{
		if (site == null)
		{
			ULS.SendTraceTag(6943814u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The site is null.");
			throw new ArgumentNullException("site");
		}
		m_Site = site;
	}

	public SPClaimMigrationContext(SPWebApplication webApplication)
	{
		if (null == webApplication)
		{
			ULS.SendTraceTag(6943815u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The webApplication is null.");
			throw new ArgumentNullException("webApplication");
		}
		m_WebApplication = webApplication;
	}

	public SPClaimMigrationContext(SPWebApplication webApplication, Guid siteSubscriptionId)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20829006u), ULSCat.msoulscat_WSS_Migrate, "webApplication", webApplication);
		SPArgumentHelper.LogAndThrowOnDefault(TaggingUtilities.ReserveTag(20829007u), ULSCat.msoulscat_WSS_Migrate, "siteSubscriptionId", siteSubscriptionId);
		m_WebApplication = webApplication;
		m_SiteSubscriptionId = new SPSiteSubscriptionIdentifier(siteSubscriptionId);
	}

	public SPClaimMigrationContext(SPIisWebService service)
	{
		if (null == service)
		{
			ULS.SendTraceTag(6943816u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The service is null.");
			throw new ArgumentNullException("service");
		}
		m_Service = service;
	}

	public SPClaimMigrationContext(SPIisWebService service, SPSiteSubscriptionIdentifier siteSubscriptionId)
	{
		if (null == service)
		{
			ULS.SendTraceTag(6943817u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The service is null.");
			throw new ArgumentNullException("service");
		}
		if (null == siteSubscriptionId)
		{
			ULS.SendTraceTag(6943818u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The siteSubscriptionId is null.");
			throw new ArgumentNullException("siteSubscriptionId");
		}
		m_Service = service;
		m_SiteSubscriptionId = siteSubscriptionId;
	}
}
