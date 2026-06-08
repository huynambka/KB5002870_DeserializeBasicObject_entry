using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.PrincipalMigration
{
	// Token: 0x02001DD9 RID: 7641
	internal class SingleContentDatabaseEnumerator : ISPContentDatabaseEnumerator, ISPSiteEnumerator, ISPSiteSubscriptionEnumerator
	{
		// Token: 0x06012E08 RID: 77320 RVA: 0x00742174 File Offset: 0x00740374
		public SingleContentDatabaseEnumerator(SPContentDatabase databaseToEnumerate, SPWebApplication webApplication)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760413U), ULSCat.msoulscat_WSS_Migrate, "databaseToEnumerate", databaseToEnumerate);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20760414U), ULSCat.msoulscat_WSS_Migrate, "webApplication", webApplication);
			this.m_DatabaseToEnumerate = databaseToEnumerate;
			if (SPKillSwitch.IsActivated(SingleContentDatabaseEnumerator.c_SkipNoTenantStore, "12/15/2017", "SPIN_Auth_SkipNoTenantStore"))
			{
				this.m_SiteSubscriptionIds = null;
			}
			else if (!this.TryGetAffectedSiteSubscriptionIds(out this.m_SiteSubscriptionIds))
			{
				SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(34136416U), ULSCat.msoulscat_WSS_Migrate, "Failed to initialize site subscriptions.", "m_SiteSubscriptionIds", this.m_SiteSubscriptionIds);
			}
			else
			{
				ULS.SendTraceTag(34136417U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "SingleContentDatabaseEnumerator preinitializes site subscription IDs.");
			}
			this.m_WebApplication = webApplication;
			ULS.SendTraceTag(20760415U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "SingleContentDatabaseEnumerator is constructed to enumerate all content in a single database.");
		}

		// Token: 0x06012E09 RID: 77321 RVA: 0x00742248 File Offset: 0x00740448
		public IEnumerable<SPContentDatabase> GetContentDatabasesToMigrate()
		{
			return new List<SPContentDatabase> { this.m_DatabaseToEnumerate };
		}

		// Token: 0x06012E0A RID: 77322 RVA: 0x007425AC File Offset: 0x007407AC
		public IEnumerable<SPSite> GetSitesToMigrate(SPContentDatabase contentDatabase)
		{
			bool skipNoTenantStore = !SPKillSwitch.IsActivated(SingleContentDatabaseEnumerator.c_SkipNoTenantStore, "12/15/2017", "SPIN_Auth_SkipNoTenantStore");
			if (contentDatabase == null)
			{
				ULS.SendTraceTag(20760455U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "No database to enumerate.");
			}
			else if (contentDatabase.Sites == null)
			{
				ULS.SendTraceTag(20760456U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "No sites to enumerate. Db: '{0}'.", new object[] { contentDatabase.Id.ToString() });
			}
			else
			{
				ULS.SendTraceTag(20760457U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Enumerating all sites in database. Db: '{0}'.", new object[] { contentDatabase.Id.ToString() });
				foreach (object obj in contentDatabase.Sites)
				{
					SPSite site = (SPSite)obj;
					if (site == null)
					{
						ULS.SendTraceTag(20760458U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Enumerated a null SPSite. Db: '{0}'.", new object[] { contentDatabase.Id.ToString() });
					}
					else if (skipNoTenantStore && !this.m_SiteSubscriptionIds.Contains(site.SafeSubScriptionId))
					{
						ULS.SendTraceTag(34136418U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Enumerated an SPSite with no tenant store. Skipping. Db: '{0}'.", new object[] { contentDatabase.Id.ToString() });
					}
					else
					{
						yield return site;
					}
				}
			}
			yield break;
		}

		// Token: 0x06012E0B RID: 77323 RVA: 0x007425D0 File Offset: 0x007407D0
		public bool TryGetSiteSubscriptionIdsToMigrate(out IEnumerable<Guid> siteSubscriptionIds)
		{
			bool flag = true;
			if (this.m_SiteSubscriptionIds != null)
			{
				ULS.SendTraceTag(20760416U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "TryGetSiteSubscriptionIdsToMigrate returns precomputed site subscriptions.");
				siteSubscriptionIds = this.m_SiteSubscriptionIds;
			}
			else if (this.TryGetAffectedSiteSubscriptionIds(out this.m_SiteSubscriptionIds))
			{
				ULS.SendTraceTag(20760417U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "TryGetSiteSubscriptionIdsToMigrate computed used site subscriptions.");
				siteSubscriptionIds = this.m_SiteSubscriptionIds;
			}
			else
			{
				ULS.SendTraceTag(20760418U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetSiteSubscriptionIdsToMigrate failed to compute used site subscriptions.");
				flag = false;
				siteSubscriptionIds = new HashSet<Guid>();
				this.m_SiteSubscriptionIds = null;
			}
			return flag;
		}

		// Token: 0x06012E0C RID: 77324 RVA: 0x0074265C File Offset: 0x0074085C
		private bool TryGetAffectedSiteSubscriptionIds(out HashSet<Guid> siteSubscriptionIds)
		{
			bool flag = false;
			siteSubscriptionIds = null;
			try
			{
				bool flag2 = !SPKillSwitch.IsActivated(SingleContentDatabaseEnumerator.c_SkipNoTenantStore, "12/15/2017", "SPIN_Auth_SkipNoTenantStore");
				siteSubscriptionIds = new HashSet<Guid>();
				SPSiteSubscriptionCollection siteSubscriptions = this.m_DatabaseToEnumerate.SiteSubscriptions;
				if (siteSubscriptions == null)
				{
					ULS.SendTraceTag(20760419U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Content database site subscriptions collection is null. DB: '{0}'.", new object[] { this.m_DatabaseToEnumerate.Id.ToString() });
				}
				else if (siteSubscriptions.Count < 1)
				{
					ULS.SendTraceTag(20760448U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Content database site subscriptions collection is empty. DB: '{0}'.", new object[] { this.m_DatabaseToEnumerate.Id.ToString() });
					flag = true;
				}
				else
				{
					foreach (object obj in siteSubscriptions)
					{
						SPSiteSubscription spsiteSubscription = (SPSiteSubscription)obj;
						if (spsiteSubscription == null)
						{
							ULS.SendTraceTag(20760449U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscriptions collection item is null. DB: '{0}'.", new object[] { this.m_DatabaseToEnumerate.Id.ToString() });
						}
						else if (spsiteSubscription.Id == null)
						{
							ULS.SendTraceTag(20760450U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscription ID object is null. DB: '{0}'.", new object[] { this.m_DatabaseToEnumerate.Id.ToString() });
						}
						else if (spsiteSubscription.Id.Id == Guid.Empty)
						{
							ULS.SendTraceTag(20760451U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscription ID is the empty GUID. DB: '{0}'.", new object[] { this.m_DatabaseToEnumerate.Id.ToString() });
						}
						else if (flag2 && !SPSiteSubscriptionSettingsManager.IsSubscriptionSettingsInTenantStore(spsiteSubscription.Id.Id))
						{
							ULS.SendTraceTag(34136419U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscription ID does not have a tenant store. DB: '{0}', ID: '{1}'.", new object[]
							{
								this.m_DatabaseToEnumerate.Id.ToString(),
								spsiteSubscription.Id.Id.ToString()
							});
						}
						else if (siteSubscriptionIds.Contains(spsiteSubscription.Id.Id))
						{
							ULS.SendTraceTag(20760452U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Site subscription ID has already been added to the collection. DB: '{0}', ID: '{1}'.", new object[]
							{
								this.m_DatabaseToEnumerate.Id.ToString(),
								spsiteSubscription.Id.Id.ToString()
							});
						}
						else
						{
							siteSubscriptionIds.Add(spsiteSubscription.Id.Id);
							ULS.SendTraceTag(20760453U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Site subscription ID added to collection. DB: '{0}', ID: '{1}'.", new object[]
							{
								this.m_DatabaseToEnumerate.Id.ToString(),
								spsiteSubscription.Id.Id.ToString()
							});
						}
					}
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				siteSubscriptionIds = null;
				ULS.SendTraceTag(20760454U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetAffectedSiteSubscriptionIds fails. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x0400C62D RID: 50733
		private static readonly Guid c_SkipNoTenantStore = new Guid("B68BCC40-B25A-418C-A7D1-68C6EB66708F");

		// Token: 0x0400C62E RID: 50734
		private SPContentDatabase m_DatabaseToEnumerate;

		// Token: 0x0400C62F RID: 50735
		private HashSet<Guid> m_SiteSubscriptionIds;

		// Token: 0x0400C630 RID: 50736
		private SPWebApplication m_WebApplication;
	}
}
