using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.PrincipalMigration;

internal class SPSiteSubscriptionEnumerator : ISPSiteSubscriptionEnumerator
{
	private HashSet<Guid> m_SiteSubscriptionIds;

	public SPSiteSubscriptionEnumerator(SPWebApplication webApplication, SPMigrateEntitiesOperationParameters parameters)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985227u), ULSCat.msoulscat_WSS_Migrate, "webApplication", webApplication);
		if (parameters == null)
		{
			ULS.SendTraceTag(20985228u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "SPSiteSubscriptionEnumerator received null 'parameters'. Creating default.");
			parameters = new SPMigrateEntitiesOperationParameters();
		}
		if (!TryGetAffectedSiteSubscriptionIds(webApplication, parameters, out m_SiteSubscriptionIds))
		{
			SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(20985229u), ULSCat.msoulscat_WSS_Migrate, "SPSiteSubscriptionEnumerator failed to get site subscription IDs from parameters.", "parameters", parameters);
		}
		ULS.SendTraceTag(20985230u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "SPSiteSubscriptionEnumerator is constructed to enumerate all site subscription IDs affected by a tenant move.");
	}

	public bool TryGetSiteSubscriptionIdsToMigrate(out IEnumerable<Guid> siteSubscriptionIds)
	{
		ULS.SendTraceTag(20985231u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "SPSiteSubscriptionEnumerator returns precomputed list of site subscription IDs.");
		siteSubscriptionIds = m_SiteSubscriptionIds;
		return true;
	}

	private bool TryGetAffectedContentDatabases(SPWebApplication webApplication, SPMigrateEntitiesOperationParameters parameters, out ICollection<SPContentDatabase> databases)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985232u), ULSCat.msoulscat_WSS_Migrate, "webApplication", webApplication);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985233u), ULSCat.msoulscat_WSS_Migrate, "parameters", parameters);
		bool flag = false;
		databases = null;
		try
		{
			databases = new List<SPContentDatabase>();
			if (parameters.MigrateAllDatabases)
			{
				foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
				{
					if (contentDatabase == null)
					{
						ULS.SendTraceTag(20985234u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Skipping null SPContentDatabase from webApplication.ContentDatabases.");
					}
					else
					{
						databases.Add(contentDatabase);
					}
				}
			}
			else
			{
				foreach (SPContentDatabase item in parameters.DatabasesSubsetToMigrate)
				{
					if (item == null)
					{
						ULS.SendTraceTag(20985235u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Skipping null SPContentDatabase from parameters.DatabasesSubsetToMigrate.");
					}
					else
					{
						databases.Add(item);
					}
				}
			}
			ULS.SendTraceTag(20985236u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "TryGetAffectedContentDatabases gets affected databases from parameters. Count: '{0}'.", databases.Count.ToString(CultureInfo.InvariantCulture));
			flag = true;
		}
		catch (Exception ex)
		{
			flag = false;
			databases = null;
			ULS.SendTraceTag(20985237u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetAffectedContentDatabases fails. Exception: '{0}'.", ex);
		}
		return flag;
	}

	private bool TryGetAffectedSiteSubscriptionIds(SPWebApplication webApplication, SPMigrateEntitiesOperationParameters parameters, out HashSet<Guid> siteSubscriptionIds)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985238u), ULSCat.msoulscat_WSS_Migrate, "webApplication", webApplication);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985239u), ULSCat.msoulscat_WSS_Migrate, "parameters", parameters);
		bool result = false;
		siteSubscriptionIds = null;
		try
		{
			ICollection<SPContentDatabase> databases = null;
			if (!TryGetAffectedContentDatabases(webApplication, parameters, out databases))
			{
				ULS.SendTraceTag(20985240u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetAffectedSiteSubscriptionIds failed to get affected content databases.");
			}
			else
			{
				siteSubscriptionIds = new HashSet<Guid>();
				foreach (SPContentDatabase item in databases)
				{
					SPSiteSubscriptionCollection siteSubscriptions = item.SiteSubscriptions;
					if (siteSubscriptions == null)
					{
						ULS.SendTraceTag(20985241u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Content database site subscriptions collection is null. DB: '{0}'.", item.Id.ToString());
						continue;
					}
					if (siteSubscriptions.Count < 1)
					{
						ULS.SendTraceTag(20985242u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Content database site subscriptions collection is empty. DB: '{0}'.", item.Id.ToString());
						continue;
					}
					foreach (SPSiteSubscription item2 in siteSubscriptions)
					{
						if (item2 == null)
						{
							ULS.SendTraceTag(20985243u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscriptions collection item is null. DB: '{0}'.", item.Id.ToString());
						}
						else if (item2.Id == null)
						{
							ULS.SendTraceTag(20985244u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscription ID object is null. DB: '{0}'.", item.Id.ToString());
						}
						else if (item2.Id.Id == Guid.Empty)
						{
							ULS.SendTraceTag(20985245u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscription ID is the empty GUID. DB: '{0}'.", item.Id.ToString());
						}
						else if (siteSubscriptionIds.Contains(item2.Id.Id))
						{
							ULS.SendTraceTag(20985246u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Site subscription ID has already been added to the collection. DB: '{0}', ID: '{1}'.", item.Id.ToString(), item2.Id.Id.ToString());
						}
						else
						{
							siteSubscriptionIds.Add(item2.Id.Id);
							ULS.SendTraceTag(20985247u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Site subscription ID added to collection. DB: '{0}', ID: '{1}'.", item.Id.ToString(), item2.Id.Id.ToString());
						}
					}
				}
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			siteSubscriptionIds = null;
			ULS.SendTraceTag(20985248u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetAffectedSiteSubscriptionIds fails. Exception: '{0}'.", ex);
		}
		return result;
	}
}
