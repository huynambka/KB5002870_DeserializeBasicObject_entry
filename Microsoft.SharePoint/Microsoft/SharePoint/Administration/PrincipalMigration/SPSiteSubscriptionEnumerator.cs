using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.PrincipalMigration
{
	// Token: 0x02001DDC RID: 7644
	internal class SPSiteSubscriptionEnumerator : ISPSiteSubscriptionEnumerator
	{
		// Token: 0x06012E12 RID: 77330 RVA: 0x00742DAC File Offset: 0x00740FAC
		public SPSiteSubscriptionEnumerator(SPWebApplication webApplication, SPMigrateEntitiesOperationParameters parameters)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985227U), ULSCat.msoulscat_WSS_Migrate, "webApplication", webApplication);
			if (parameters == null)
			{
				ULS.SendTraceTag(20985228U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "SPSiteSubscriptionEnumerator received null 'parameters'. Creating default.");
				parameters = new SPMigrateEntitiesOperationParameters();
			}
			if (!this.TryGetAffectedSiteSubscriptionIds(webApplication, parameters, out this.m_SiteSubscriptionIds))
			{
				SPArgumentHelper.LogAndAlwaysThrow(TaggingUtilities.ReserveTag(20985229U), ULSCat.msoulscat_WSS_Migrate, "SPSiteSubscriptionEnumerator failed to get site subscription IDs from parameters.", "parameters", parameters);
			}
			ULS.SendTraceTag(20985230U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "SPSiteSubscriptionEnumerator is constructed to enumerate all site subscription IDs affected by a tenant move.");
		}

		// Token: 0x06012E13 RID: 77331 RVA: 0x00742E3E File Offset: 0x0074103E
		public bool TryGetSiteSubscriptionIdsToMigrate(out IEnumerable<Guid> siteSubscriptionIds)
		{
			ULS.SendTraceTag(20985231U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "SPSiteSubscriptionEnumerator returns precomputed list of site subscription IDs.");
			siteSubscriptionIds = this.m_SiteSubscriptionIds;
			return true;
		}

		// Token: 0x06012E14 RID: 77332 RVA: 0x00742E60 File Offset: 0x00741060
		private bool TryGetAffectedContentDatabases(SPWebApplication webApplication, SPMigrateEntitiesOperationParameters parameters, out ICollection<SPContentDatabase> databases)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985232U), ULSCat.msoulscat_WSS_Migrate, "webApplication", webApplication);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985233U), ULSCat.msoulscat_WSS_Migrate, "parameters", parameters);
			bool flag = false;
			databases = null;
			try
			{
				databases = new List<SPContentDatabase>();
				if (parameters.MigrateAllDatabases)
				{
					using (IEnumerator<SPContentDatabase> enumerator = webApplication.ContentDatabases.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SPContentDatabase spcontentDatabase = enumerator.Current;
							if (spcontentDatabase == null)
							{
								ULS.SendTraceTag(20985234U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Skipping null SPContentDatabase from webApplication.ContentDatabases.");
							}
							else
							{
								databases.Add(spcontentDatabase);
							}
						}
						goto IL_00F6;
					}
				}
				foreach (SPContentDatabase spcontentDatabase2 in parameters.DatabasesSubsetToMigrate)
				{
					if (spcontentDatabase2 == null)
					{
						ULS.SendTraceTag(20985235U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Skipping null SPContentDatabase from parameters.DatabasesSubsetToMigrate.");
					}
					else
					{
						databases.Add(spcontentDatabase2);
					}
				}
				IL_00F6:
				ULS.SendTraceTag(20985236U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "TryGetAffectedContentDatabases gets affected databases from parameters. Count: '{0}'.", new object[] { databases.Count.ToString(CultureInfo.InvariantCulture) });
				flag = true;
			}
			catch (Exception ex)
			{
				flag = false;
				databases = null;
				ULS.SendTraceTag(20985237U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetAffectedContentDatabases fails. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x06012E15 RID: 77333 RVA: 0x00742FF8 File Offset: 0x007411F8
		private bool TryGetAffectedSiteSubscriptionIds(SPWebApplication webApplication, SPMigrateEntitiesOperationParameters parameters, out HashSet<Guid> siteSubscriptionIds)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985238U), ULSCat.msoulscat_WSS_Migrate, "webApplication", webApplication);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20985239U), ULSCat.msoulscat_WSS_Migrate, "parameters", parameters);
			bool flag = false;
			siteSubscriptionIds = null;
			try
			{
				ICollection<SPContentDatabase> collection = null;
				if (!this.TryGetAffectedContentDatabases(webApplication, parameters, out collection))
				{
					ULS.SendTraceTag(20985240U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetAffectedSiteSubscriptionIds failed to get affected content databases.");
				}
				else
				{
					siteSubscriptionIds = new HashSet<Guid>();
					foreach (SPContentDatabase spcontentDatabase in collection)
					{
						SPSiteSubscriptionCollection siteSubscriptions = spcontentDatabase.SiteSubscriptions;
						if (siteSubscriptions == null)
						{
							ULS.SendTraceTag(20985241U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Content database site subscriptions collection is null. DB: '{0}'.", new object[] { spcontentDatabase.Id.ToString() });
						}
						else if (siteSubscriptions.Count < 1)
						{
							ULS.SendTraceTag(20985242U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Content database site subscriptions collection is empty. DB: '{0}'.", new object[] { spcontentDatabase.Id.ToString() });
						}
						else
						{
							foreach (object obj in siteSubscriptions)
							{
								SPSiteSubscription spsiteSubscription = (SPSiteSubscription)obj;
								if (spsiteSubscription == null)
								{
									ULS.SendTraceTag(20985243U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscriptions collection item is null. DB: '{0}'.", new object[] { spcontentDatabase.Id.ToString() });
								}
								else if (spsiteSubscription.Id == null)
								{
									ULS.SendTraceTag(20985244U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscription ID object is null. DB: '{0}'.", new object[] { spcontentDatabase.Id.ToString() });
								}
								else if (spsiteSubscription.Id.Id == Guid.Empty)
								{
									ULS.SendTraceTag(20985245U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Site subscription ID is the empty GUID. DB: '{0}'.", new object[] { spcontentDatabase.Id.ToString() });
								}
								else if (siteSubscriptionIds.Contains(spsiteSubscription.Id.Id))
								{
									ULS.SendTraceTag(20985246U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Verbose, "Site subscription ID has already been added to the collection. DB: '{0}', ID: '{1}'.", new object[]
									{
										spcontentDatabase.Id.ToString(),
										spsiteSubscription.Id.Id.ToString()
									});
								}
								else
								{
									siteSubscriptionIds.Add(spsiteSubscription.Id.Id);
									ULS.SendTraceTag(20985247U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Site subscription ID added to collection. DB: '{0}', ID: '{1}'.", new object[]
									{
										spcontentDatabase.Id.ToString(),
										spsiteSubscription.Id.Id.ToString()
									});
								}
							}
						}
					}
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				siteSubscriptionIds = null;
				ULS.SendTraceTag(20985248U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "TryGetAffectedSiteSubscriptionIds fails. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x0400C632 RID: 50738
		private HashSet<Guid> m_SiteSubscriptionIds;
	}
}
