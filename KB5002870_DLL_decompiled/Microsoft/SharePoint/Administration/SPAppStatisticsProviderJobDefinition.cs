using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAppStatisticsProviderJobDefinition : SPFirstAvailableServiceJobDefinition
{
	private const string JobSchedule = "daily between 00:00:01 and 04:00:00";

	private const string ProviderName = "SPAppStatisticsProviderJobDefinition";

	private const string JobStateKey = "SPAppStatisticsProviderJobDefinition_VisitedDatabases";

	public static string DefaultName => "SPAppStatisticsProviderJobDefinition";

	public override string DisplayName => SPResource.GetString("SPAppStatisticsProviderJobDefinitionTitle");

	public override string Description => SPResource.GetString("SPAppStatisticsProviderJobDefinitionDescription");

	public SPAppStatisticsProviderJobDefinition()
	{
	}

	public SPAppStatisticsProviderJobDefinition(SPService service)
		: base("SPAppStatisticsProviderJobDefinition", service)
	{
		base.IsDisabled = true;
		base.Schedule = SPSchedule.FromString("daily between 00:00:01 and 04:00:00");
	}

	public override void Execute(SPJobState jobState)
	{
		try
		{
			ULS.SendTraceTag(2404574u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition : Sync started at {0}", DateTime.UtcNow);
			SyncProperties(jobState);
		}
		finally
		{
			ULS.SendTraceTag(2404575u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition : Sync finished at {0}", DateTime.UtcNow);
		}
	}

	private void SyncProperties(SPJobState jobState)
	{
		SPAppStatisticsProvider local = SPAppStatisticsProvider.Local;
		if (local != null && local.Enabled)
		{
			object obj = jobState["SPAppStatisticsProviderJobDefinition_VisitedDatabases"];
			HashSet<Guid> hashSet;
			if (obj != null)
			{
				ULS.SendTraceTag(2883784u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition - job resumed from a paused state.");
				hashSet = (HashSet<Guid>)obj;
			}
			else
			{
				ULS.SendTraceTag(2883785u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition - kicked off a new job run.");
				hashSet = new HashSet<Guid>();
			}
			jobState["SPAppStatisticsProviderJobDefinition_VisitedDatabases"] = hashSet;
			SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
			using (new SPServiceContextScope(context))
			{
				SPContentDbAppPropertiesProvider sPContentDbAppPropertiesProvider = new SPContentDbAppPropertiesProvider();
				SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(SPFarm.Local);
				foreach (SPWebService item in sPWebServiceCollection)
				{
					foreach (SPWebApplication webApplication in item.WebApplications)
					{
						foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
						{
							try
							{
								if (hashSet.Contains(contentDatabase.Id))
								{
									continue;
								}
								ULS.SendTraceTag(2404576u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition [WebService : '{0}', WebApplication : '{1}', ContentDb : '{2}'] -\r\n                                            Retrieving App Properties.", item.DisplayName, webApplication.DisplayName, contentDatabase.DisplayName);
								if (SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase))
								{
									int num = 0;
									foreach (Dictionary<string, object> appProperty in sPContentDbAppPropertiesProvider.GetAppProperties(contentDatabase))
									{
										if (jobState.ShouldStop)
										{
											ULS.SendTraceTag(2887817u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition [WebService : '{0}', WebApplication : '{1}', ContentDb : '{2}'] -\r\n                                                        Logged '{3}' apps. Job is being paused; count may be incorrect.", item.DisplayName, webApplication.DisplayName, contentDatabase.DisplayName, num);
											ULS.SendTraceTag(2887818u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition - job paused.");
											return;
										}
										local.WriteUsageEntry(appProperty);
										num++;
									}
									hashSet.Add(contentDatabase.Id);
									ULS.SendTraceTag(2887819u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition [WebService : '{0}', WebApplication : '{1}', ContentDb : '{2}'] -\r\n                                                Logged '{3}' apps.", item.DisplayName, webApplication.DisplayName, contentDatabase.DisplayName, num);
								}
								else
								{
									ULS.SendTraceTag(2404577u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition [WebService : '{0}', WebApplication : '{1}', ContentDb : '{2}'] - \r\n                                                Content Database processing denied by lock manager either due to maintainance or some other reason.", item.DisplayName, webApplication.DisplayName, contentDatabase.DisplayName);
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(2404578u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition [WebService : '{0}', WebApplication : '{1}', ContentDb : '{2}'] -\r\n                                        Exception received. {{{3}}}", item.DisplayName, webApplication.DisplayName, contentDatabase.DisplayName, ex);
							}
						}
					}
				}
				return;
			}
		}
		ULS.SendTraceTag(2404579u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition : SPAppStatisticsProvider usage provider not found or disabled.");
	}
}
