using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200068B RID: 1675
	internal sealed class SPAppStatisticsProviderJobDefinition : SPFirstAvailableServiceJobDefinition
	{
		// Token: 0x060041F0 RID: 16880 RVA: 0x0020DC00 File Offset: 0x0020BE00
		public SPAppStatisticsProviderJobDefinition()
		{
		}

		// Token: 0x060041F1 RID: 16881 RVA: 0x0020DC08 File Offset: 0x0020BE08
		public SPAppStatisticsProviderJobDefinition(SPService service)
			: base("SPAppStatisticsProviderJobDefinition", service)
		{
			base.IsDisabled = true;
			base.Schedule = SPSchedule.FromString("daily between 00:00:01 and 04:00:00");
		}

		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x060041F2 RID: 16882 RVA: 0x0020DC2D File Offset: 0x0020BE2D
		public static string DefaultName
		{
			get
			{
				return "SPAppStatisticsProviderJobDefinition";
			}
		}

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x060041F3 RID: 16883 RVA: 0x0020DC34 File Offset: 0x0020BE34
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPAppStatisticsProviderJobDefinitionTitle", new object[0]);
			}
		}

		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x060041F4 RID: 16884 RVA: 0x0020DC46 File Offset: 0x0020BE46
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPAppStatisticsProviderJobDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x060041F5 RID: 16885 RVA: 0x0020DC58 File Offset: 0x0020BE58
		public override void Execute(SPJobState jobState)
		{
			try
			{
				ULS.SendTraceTag(2404574U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition : Sync started at {0}", new object[] { DateTime.UtcNow });
				this.SyncProperties(jobState);
			}
			finally
			{
				ULS.SendTraceTag(2404575U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition : Sync finished at {0}", new object[] { DateTime.UtcNow });
			}
		}

		// Token: 0x060041F6 RID: 16886 RVA: 0x0020DCD8 File Offset: 0x0020BED8
		private void SyncProperties(SPJobState jobState)
		{
			SPAppStatisticsProvider local = SPAppStatisticsProvider.Local;
			if (local != null && local.Enabled)
			{
				object obj = jobState["SPAppStatisticsProviderJobDefinition_VisitedDatabases"];
				HashSet<Guid> hashSet;
				if (obj != null)
				{
					ULS.SendTraceTag(2883784U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition - job resumed from a paused state.");
					hashSet = (HashSet<Guid>)obj;
				}
				else
				{
					ULS.SendTraceTag(2883785U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition - kicked off a new job run.");
					hashSet = new HashSet<Guid>();
				}
				jobState["SPAppStatisticsProviderJobDefinition_VisitedDatabases"] = hashSet;
				SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
				using (new SPServiceContextScope(context))
				{
					SPContentDbAppPropertiesProvider spcontentDbAppPropertiesProvider = new SPContentDbAppPropertiesProvider();
					SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(SPFarm.Local);
					foreach (SPWebService spwebService in spwebServiceCollection)
					{
						foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
						{
							foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
							{
								try
								{
									if (!hashSet.Contains(spcontentDatabase.Id))
									{
										ULS.SendTraceTag(2404576U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition [WebService : '{0}', WebApplication : '{1}', ContentDb : '{2}'] -\r\n                                            Retrieving App Properties.", new object[] { spwebService.DisplayName, spwebApplication.DisplayName, spcontentDatabase.DisplayName });
										if (SPContentDatabaseLockManager.CanProcessContentDatabase(spcontentDatabase))
										{
											int num = 0;
											foreach (IDictionary<string, object> dictionary in spcontentDbAppPropertiesProvider.GetAppProperties(spcontentDatabase))
											{
												Dictionary<string, object> dictionary2 = (Dictionary<string, object>)dictionary;
												if (jobState.ShouldStop)
												{
													ULS.SendTraceTag(2887817U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition [WebService : '{0}', WebApplication : '{1}', ContentDb : '{2}'] -\r\n                                                        Logged '{3}' apps. Job is being paused; count may be incorrect.", new object[] { spwebService.DisplayName, spwebApplication.DisplayName, spcontentDatabase.DisplayName, num });
													ULS.SendTraceTag(2887818U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition - job paused.");
													return;
												}
												local.WriteUsageEntry(dictionary2);
												num++;
											}
											hashSet.Add(spcontentDatabase.Id);
											ULS.SendTraceTag(2887819U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition [WebService : '{0}', WebApplication : '{1}', ContentDb : '{2}'] -\r\n                                                Logged '{3}' apps.", new object[] { spwebService.DisplayName, spwebApplication.DisplayName, spcontentDatabase.DisplayName, num });
										}
										else
										{
											ULS.SendTraceTag(2404577U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition [WebService : '{0}', WebApplication : '{1}', ContentDb : '{2}'] - \r\n                                                Content Database processing denied by lock manager either due to maintainance or some other reason.", new object[] { spwebService.DisplayName, spwebApplication.DisplayName, spcontentDatabase.DisplayName });
										}
									}
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(2404578U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition [WebService : '{0}', WebApplication : '{1}', ContentDb : '{2}'] -\r\n                                        Exception received. {{{3}}}", new object[] { spwebService.DisplayName, spwebApplication.DisplayName, spcontentDatabase.DisplayName, ex });
								}
							}
						}
					}
					return;
				}
			}
			ULS.SendTraceTag(2404579U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SPAppStatisticsProviderJobDefinition : SPAppStatisticsProvider usage provider not found or disabled.");
		}

		// Token: 0x04002A69 RID: 10857
		private const string JobSchedule = "daily between 00:00:01 and 04:00:00";

		// Token: 0x04002A6A RID: 10858
		private const string ProviderName = "SPAppStatisticsProviderJobDefinition";

		// Token: 0x04002A6B RID: 10859
		private const string JobStateKey = "SPAppStatisticsProviderJobDefinition_VisitedDatabases";
	}
}
