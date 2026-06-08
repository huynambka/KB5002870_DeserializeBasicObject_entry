using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAutoHostedAppInstanceCounterJobDefinition : SPFirstAvailableServiceJobDefinition
{
	internal const string DefaultName = "job-autohosted-appinstance-counter";

	public override string DisplayName => SPResource.GetString("AppInstanceCountAggregatorJobDefinitionDisplayName");

	public override string Description => SPResource.GetString("AppInstanceCountAggregatorJobDefinitionDescription");

	public SPAutoHostedAppInstanceCounterJobDefinition()
	{
	}

	internal SPAutoHostedAppInstanceCounterJobDefinition(SPService parentService, string jobName)
		: base(jobName, parentService)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		List<SPContentDatabase> list = new List<SPContentDatabase>();
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		IEnumerable<SPWebService> enumerable = new SPPersistedTypeCollection<SPWebService>(localOrThrow);
		foreach (SPWebService item in enumerable)
		{
			foreach (SPWebApplication webApplication in item.WebApplications)
			{
				foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
				{
					list.Add(contentDatabase);
				}
			}
		}
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
		List<Guid> list2 = new List<Guid>();
		foreach (SPContentDatabase item2 in list)
		{
			if (SPContentDatabaseLockManager.CanProcessContentDatabase(item2))
			{
				SqlSession sqlSession = item2.SqlSession;
				string connectionStringForLogging = SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString);
				ULS.SendTraceTag(2144354u, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.Verbose, "SPAutoHostedAppInstanceCounterJobExecution: Counting AutoHosted AppInstances in database {0}.", connectionStringForLogging);
				Dictionary<Guid, int> siteSubscriptionAppsQuotaCountMap = SprocWrappers.GetSiteSubscriptionAppsQuotaCountMap(sqlSession);
				foreach (KeyValuePair<Guid, int> item3 in siteSubscriptionAppsQuotaCountMap)
				{
					int value = 0;
					if (dictionary.TryGetValue(item3.Key, out value))
					{
						dictionary[item3.Key] = value + item3.Value;
					}
					else
					{
						dictionary.Add(item3.Key, item3.Value);
					}
				}
				continue;
			}
			ULS.SendTraceTag(2409543u, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.Verbose, "SPAutoHostedAppInstanceCounterJobExecution: Database {0} not available to get appinstances count.", item2.Name);
			foreach (SPSiteSubscription siteSubscription in item2.SiteSubscriptions)
			{
				list2.Add(siteSubscription.Id);
				ULS.SendTraceTag(2409544u, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.High, "SPAutoHostedAppInstanceCounterJobExecution: Cannot update the appinstance count for {0}.", siteSubscription.Id);
			}
		}
		foreach (Guid item4 in list2)
		{
			dictionary.Remove(item4);
		}
		SPSiteSubscriptionAutoHostedAppLicence.SetSiteSubscriptionAppInstanceCounter(dictionary);
	}
}
