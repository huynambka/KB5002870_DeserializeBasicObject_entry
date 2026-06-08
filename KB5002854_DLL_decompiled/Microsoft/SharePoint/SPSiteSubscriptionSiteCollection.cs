using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteSubscriptionSiteCollection : SPBaseCollection, IEnumerable<SPSite>, IEnumerable
{
	private SPFarm m_Farm;

	private SPWebApplication m_WebApplication;

	private SPContentDatabase m_ContentDatabase;

	private SPSiteSubscription m_SiteSubscription;

	private SPUrlZone m_Zone;

	private List<Guid> m_Sites;

	private bool m_SitesInitialized;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			Initialize();
			return m_Sites.Count;
		}
	}

	public IEnumerable<Guid> Ids
	{
		get
		{
			Initialize();
			return m_Sites;
		}
	}

	internal override bool IsDirty => !m_SitesInitialized;

	internal SPSiteSubscriptionSiteCollection(SPSiteSubscription siteSubscription, SPFarm farm, SPUrlZone zone)
	{
		if (siteSubscription == null)
		{
			throw new ArgumentNullException("siteSubscription");
		}
		if (null == farm)
		{
			throw new ArgumentNullException("farm");
		}
		m_SiteSubscription = siteSubscription;
		m_Farm = farm;
		m_Zone = zone;
	}

	internal SPSiteSubscriptionSiteCollection(SPSiteSubscription siteSubscription, SPWebApplication webApplication, SPUrlZone zone)
	{
		if (siteSubscription == null)
		{
			throw new ArgumentNullException("siteSubscription");
		}
		if (null == webApplication)
		{
			throw new ArgumentNullException("webApplication");
		}
		m_SiteSubscription = siteSubscription;
		m_WebApplication = webApplication;
		m_Zone = zone;
	}

	internal SPSiteSubscriptionSiteCollection(SPSiteSubscription siteSubscription, SPContentDatabase contentDatabase, SPUrlZone zone)
	{
		if (siteSubscription == null)
		{
			throw new ArgumentNullException("siteSubscription");
		}
		if (null == contentDatabase)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		m_SiteSubscription = siteSubscription;
		m_ContentDatabase = contentDatabase;
		m_Zone = zone;
	}

	public void CopyTo(SPSite[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	IEnumerator<SPSite> IEnumerable<SPSite>.GetEnumerator()
	{
		return GetTypedEnumerator<SPSite>();
	}

	internal override object ItemAtIndex(int index)
	{
		Initialize();
		if (index < 0 || index >= Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		return new SPSite(m_Sites[index], m_Zone);
	}

	internal bool Contains(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		Initialize();
		return m_Sites.Contains(site.ID);
	}

	internal override void Undirty()
	{
		Initialize();
	}

	private void Initialize()
	{
		if (m_SitesInitialized)
		{
			return;
		}
		if (null != m_ContentDatabase)
		{
			InitializeCollection(m_ContentDatabase, m_SiteSubscription);
		}
		else if (null != m_WebApplication)
		{
			InitializeCollection(m_WebApplication, m_SiteSubscription);
		}
		else
		{
			if (!(null != m_Farm))
			{
				throw new InvalidOperationException();
			}
			InitializeCollection(m_Farm, m_SiteSubscription);
		}
		m_SitesInitialized = true;
	}

	private void InitializeCollection(SPFarm farm, SPSiteSubscription siteSubscription)
	{
		m_Sites = GetSiteIDsInScope(farm, siteSubscription.Id);
	}

	private void InitializeCollection(SPWebApplication webApplication, SPSiteSubscription siteSubscription)
	{
		m_Sites = GetSiteIDsInScope(webApplication, siteSubscription.Id);
	}

	private void InitializeCollection(SPContentDatabase contentDatabase, SPSiteSubscription siteSubscription)
	{
		m_Sites = GetSiteIDsInScope(contentDatabase, siteSubscription.Id);
	}

	private static List<Guid> GetSiteIDsInScope(SPWebApplication webApplication, Guid siteSubscriptionId)
	{
		if (null == webApplication)
		{
			throw new ArgumentNullException("webApplication");
		}
		if (Guid.Empty == siteSubscriptionId)
		{
			throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", siteSubscriptionId), "siteSubscriptionId");
		}
		ISPSiteLookupProviderSiteSubscription iSPSiteLookupProviderSiteSubscription = webApplication.Farm.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
		List<Guid> result = new List<Guid>();
		if (iSPSiteLookupProviderSiteSubscription != null)
		{
			result = iSPSiteLookupProviderSiteSubscription.GetSiteSubscriptionSiteIdsInWebApplication(webApplication.Id, siteSubscriptionId);
		}
		return result;
	}

	internal static List<Guid> GetSiteIDsInScope(SPContentDatabase contentDatabase, Guid siteSubscriptionId)
	{
		if (null == contentDatabase)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		if (Guid.Empty == siteSubscriptionId)
		{
			throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", siteSubscriptionId), "siteSubscriptionId");
		}
		return contentDatabase.GetSiteIdsForSiteSubscriptionInContentDB(siteSubscriptionId);
	}

	internal static List<Guid> GetSiteIDsInScope(SPFarm farm, Guid siteSubscriptionId)
	{
		if (null == farm)
		{
			throw new ArgumentNullException("farm");
		}
		if (Guid.Empty == siteSubscriptionId)
		{
			throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", siteSubscriptionId), "siteSubscriptionId");
		}
		ISPSiteLookupProviderSiteSubscription iSPSiteLookupProviderSiteSubscription = farm.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
		List<Guid> result = new List<Guid>();
		if (iSPSiteLookupProviderSiteSubscription != null)
		{
			result = iSPSiteLookupProviderSiteSubscription.GetSiteIdsBySiteSubscription(siteSubscriptionId);
		}
		return result;
	}
}
