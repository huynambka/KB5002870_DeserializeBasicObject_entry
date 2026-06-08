using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200067D RID: 1661
	internal sealed class SPAutoHostedAppInstanceCounterJobDefinition : SPFirstAvailableServiceJobDefinition
	{
		// Token: 0x06004196 RID: 16790 RVA: 0x0020BD88 File Offset: 0x00209F88
		public SPAutoHostedAppInstanceCounterJobDefinition()
		{
		}

		// Token: 0x06004197 RID: 16791 RVA: 0x0020BD90 File Offset: 0x00209F90
		internal SPAutoHostedAppInstanceCounterJobDefinition(SPService parentService, string jobName)
			: base(jobName, parentService)
		{
		}

		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x06004198 RID: 16792 RVA: 0x0020BD9A File Offset: 0x00209F9A
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("AppInstanceCountAggregatorJobDefinitionDisplayName", new object[0]);
			}
		}

		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x06004199 RID: 16793 RVA: 0x0020BDAC File Offset: 0x00209FAC
		public override string Description
		{
			get
			{
				return SPResource.GetString("AppInstanceCountAggregatorJobDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x0600419A RID: 16794 RVA: 0x0020BDC0 File Offset: 0x00209FC0
		public override void Execute(SPJobState jobState)
		{
			List<SPContentDatabase> list = new List<SPContentDatabase>();
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			IEnumerable<SPWebService> enumerable = new SPPersistedTypeCollection<SPWebService>(localOrThrow);
			foreach (SPWebService spwebService in enumerable)
			{
				foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
				{
					foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
					{
						list.Add(spcontentDatabase);
					}
				}
			}
			Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
			List<Guid> list2 = new List<Guid>();
			foreach (SPContentDatabase spcontentDatabase2 in list)
			{
				if (SPContentDatabaseLockManager.CanProcessContentDatabase(spcontentDatabase2))
				{
					SqlSession sqlSession = spcontentDatabase2.SqlSession;
					string connectionStringForLogging = SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString);
					ULS.SendTraceTag(2144354U, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.Verbose, "SPAutoHostedAppInstanceCounterJobExecution: Counting AutoHosted AppInstances in database {0}.", new object[] { connectionStringForLogging });
					Dictionary<Guid, int> siteSubscriptionAppsQuotaCountMap = SprocWrappers.GetSiteSubscriptionAppsQuotaCountMap(sqlSession);
					using (Dictionary<Guid, int>.Enumerator enumerator5 = siteSubscriptionAppsQuotaCountMap.GetEnumerator())
					{
						while (enumerator5.MoveNext())
						{
							KeyValuePair<Guid, int> keyValuePair = enumerator5.Current;
							int num = 0;
							if (dictionary.TryGetValue(keyValuePair.Key, out num))
							{
								dictionary[keyValuePair.Key] = num + keyValuePair.Value;
							}
							else
							{
								dictionary.Add(keyValuePair.Key, keyValuePair.Value);
							}
						}
						continue;
					}
				}
				ULS.SendTraceTag(2409543U, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.Verbose, "SPAutoHostedAppInstanceCounterJobExecution: Database {0} not available to get appinstances count.", new object[] { spcontentDatabase2.Name });
				foreach (object obj in spcontentDatabase2.SiteSubscriptions)
				{
					SPSiteSubscription spsiteSubscription = (SPSiteSubscription)obj;
					list2.Add(spsiteSubscription.Id);
					ULS.SendTraceTag(2409544U, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.High, "SPAutoHostedAppInstanceCounterJobExecution: Cannot update the appinstance count for {0}.", new object[] { spsiteSubscription.Id });
				}
			}
			foreach (Guid guid in list2)
			{
				dictionary.Remove(guid);
			}
			SPSiteSubscriptionAutoHostedAppLicence.SetSiteSubscriptionAppInstanceCounter(dictionary);
		}

		// Token: 0x04002A24 RID: 10788
		internal const string DefaultName = "job-autohosted-appinstance-counter";
	}
}
