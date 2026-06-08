using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.PrincipalMigration;

internal class SingleContentDatabaseEnumerator : ISPContentDatabaseEnumerator, ISPSiteEnumerator, ISPSiteSubscriptionEnumerator
{
	private static readonly Guid c_SkipNoTenantStore = new Guid("B68BCC40-B25A-418C-A7D1-68C6EB66708F");

	private SPContentDatabase m_DatabaseToEnumerate;

	private HashSet<Guid> m_SiteSubscriptionIds;

	private SPWebApplication m_WebApplication;

	public SingleContentDatabaseEnumerator(SPContentDatabase databaseToEnumerate, SPWebApplication webApplication)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760413u), ULSCat.msoulscat_WSS_Migrate, "databaseToEnumerate", databaseToEnumerate);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760414u), ULSCat.msoulscat_WSS_Migrate, "webApplication", webApplication);
		m_DatabaseToEnumerate = databaseToEnumerate;
		if (SPKillSwitch.IsActivated(c_SkipNoTenantStore, "12/15/2017", "SPIN_Auth_SkipNoTenantStore"))
		{
			m_SiteSubscriptionIds = null;
		}
		else if (!TryGetAffectedSiteSubscriptionIds(out m_SiteSubscriptionIds))
		{
			SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(34136416u), ULSCat.msoulscat_WSS_Migrate, "Failed to initialize site subscriptions.", "m_SiteSubscriptionIds", m_SiteSubscriptionIds);
		}
		else
		{
			ULS.SendTraceTag(34136417u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "SingleContentDatabaseEnumerator preinitializes site subscription IDs.");
		}
		m_WebApplication = webApplication;
		ULS.SendTraceTag(20760415u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "SingleContentDatabaseEnumerator is constructed to enumerate all content in a single database.");
	}

	public IEnumerable<SPContentDatabase> GetContentDatabasesToMigrate()
	{
		List<SPContentDatabase> list = new List<SPContentDatabase>();
		list.Add(m_DatabaseToEnumerate);
		return list;
	}

	public IEnumerable<SPSite> GetSitesToMigrate(SPContentDatabase contentDatabase)
	{
		bool skipNoTenantStore = !SPKillSwitch.IsActivated(c_SkipNoTenantStore, "12/15/2017", "SPIN_Auth_SkipNoTenantStore");
		if (contentDatabase == null)
		{
			ULS.SendTraceTag(20760455u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "No database to enumerate.");
			yield break;
		}
		if (contentDatabase.Sites == null)
		{
			ULS.SendTraceTag(20760456u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "No sites to enumerate. Db: '{0}'.", contentDatabase.Id.ToString());
			yield break;
		}
		ULS.SendTraceTag(20760457u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Enumerating all sites in database. Db: '{0}'.", contentDatabase.Id.ToString());
		foreach (SPSite site in contentDatabase.Sites)
		{
			if (site == null)
			{
				ULS.SendTraceTag(20760458u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Enumerated a null SPSite. Db: '{0}'.", contentDatabase.Id.ToString());
			}
			else if (skipNoTenantStore && !m_SiteSubscriptionIds.Contains(site.SafeSubScriptionId))
			{
				ULS.SendTraceTag(34136418u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Enumerated an SPSite with no tenant store. Skipping. Db: '{0}'.", contentDatabase.Id.ToString());
			}
			else
			{
				yield return site;
			}
		}
	}

	public bool TryGetSiteSubscriptionIdsToMigrate(out IEnumerable<Guid> siteSubscriptionIds)
	{
		bool result = true;
		if (m_SiteSubscriptionIds != null)
		{
			ULS.SendTraceTag(20760416u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "TryGetSiteSubscriptionIdsToMigrate returns precomputed site subscriptions.");
			siteSubscriptionIds = m_SiteSubscriptionIds;
		}
		else if (TryGetAffectedSiteSubscriptionIds(out m_SiteSubscriptionIds))
		{
			ULS.SendTraceTag(20760417u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "TryGetSiteSubscriptionIdsToMigrate computed used site subscriptions.");
			siteSubscriptionIds = m_SiteSubscriptionIds;
		}
		else
		{
			ULS.SendTraceTag(20760418u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSiteSubscriptionIdsToMigrate failed to compute used site subscriptions.");
			result = false;
			siteSubscriptionIds = new HashSet<Guid>();
			m_SiteSubscriptionIds = null;
		}
		return result;
	}

	private bool TryGetAffectedSiteSubscriptionIds(out HashSet<Guid> siteSubscriptionIds)
	{
		bool result = false;
		siteSubscriptionIds = null;
		try
		{
			bool flag = !SPKillSwitch.IsActivated(c_SkipNoTenantStore, "12/15/2017", "SPIN_Auth_SkipNoTenantStore");
			siteSubscriptionIds = new HashSet<Guid>();
			SPSiteSubscriptionCollection siteSubscriptions = m_DatabaseToEnumerate.SiteSubscriptions;
			if (siteSubscriptions == null)
			{
				ULS.SendTraceTag(20760419u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Content database site subscriptions collection is null. DB: '{0}'.", m_DatabaseToEnumerate.Id.ToString());
			}
			else if (siteSubscriptions.Count < 1)
			{
				ULS.SendTraceTag(20760448u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Content database site subscriptions collection is empty. DB: '{0}'.", m_DatabaseToEnumerate.Id.ToString());
				result = true;
			}
			else
			{
				foreach (SPSiteSubscription item in siteSubscriptions)
				{
					if (item == null)
					{
						ULS.SendTraceTag(20760449u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscriptions collection item is null. DB: '{0}'.", m_DatabaseToEnumerate.Id.ToString());
					}
					else if (item.Id == null)
					{
						ULS.SendTraceTag(20760450u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscription ID object is null. DB: '{0}'.", m_DatabaseToEnumerate.Id.ToString());
					}
					else if (item.Id.Id == Guid.Empty)
					{
						ULS.SendTraceTag(20760451u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscription ID is the empty GUID. DB: '{0}'.", m_DatabaseToEnumerate.Id.ToString());
					}
					else if (flag && !SPSiteSubscriptionSettingsManager.IsSubscriptionSettingsInTenantStore(item.Id.Id))
					{
						ULS.SendTraceTag(34136419u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscription ID does not have a tenant store. DB: '{0}', ID: '{1}'.", m_DatabaseToEnumerate.Id.ToString(), item.Id.Id.ToString());
					}
					else if (siteSubscriptionIds.Contains(item.Id.Id))
					{
						ULS.SendTraceTag(20760452u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Site subscription ID has already been added to the collection. DB: '{0}', ID: '{1}'.", m_DatabaseToEnumerate.Id.ToString(), item.Id.Id.ToString());
					}
					else
					{
						siteSubscriptionIds.Add(item.Id.Id);
						ULS.SendTraceTag(20760453u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Site subscription ID added to collection. DB: '{0}', ID: '{1}'.", m_DatabaseToEnumerate.Id.ToString(), item.Id.Id.ToString());
					}
				}
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			siteSubscriptionIds = null;
			ULS.SendTraceTag(20760454u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetAffectedSiteSubscriptionIds fails. Exception: '{0}'.", ex);
		}
		return result;
	}
}
