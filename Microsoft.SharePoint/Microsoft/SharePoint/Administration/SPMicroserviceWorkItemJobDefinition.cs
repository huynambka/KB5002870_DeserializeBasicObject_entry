using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000941 RID: 2369
	internal class SPMicroserviceWorkItemJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x06006276 RID: 25206 RVA: 0x002E51A5 File Offset: 0x002E33A5
		public SPMicroserviceWorkItemJobDefinition()
		{
		}

		// Token: 0x06006277 RID: 25207 RVA: 0x002E51AD File Offset: 0x002E33AD
		public SPMicroserviceWorkItemJobDefinition(SPWebApplication webApp)
			: base(SPMicroserviceWorkItemJobDefinition.DefaultName, webApp, SPJobLockType.None)
		{
			base.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
		}

		// Token: 0x17001BD5 RID: 7125
		// (get) Token: 0x06006278 RID: 25208 RVA: 0x002E51CC File Offset: 0x002E33CC
		public override string DisplayName
		{
			get
			{
				return "Microservice work item Timer Job";
			}
		}

		// Token: 0x17001BD6 RID: 7126
		// (get) Token: 0x06006279 RID: 25209 RVA: 0x002E51D3 File Offset: 0x002E33D3
		public override bool AutoDeleteWorkItemWhenException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600627A RID: 25210 RVA: 0x002E51D6 File Offset: 0x002E33D6
		public override Guid WorkItemType()
		{
			return SPMicroserviceWorkItemJobDefinition.MicroserviceWIType;
		}

		// Token: 0x17001BD7 RID: 7127
		// (get) Token: 0x0600627B RID: 25211 RVA: 0x002E51DD File Offset: 0x002E33DD
		public override string Description
		{
			get
			{
				return "Timer job that processes microservice work items in the work item queue.";
			}
		}

		// Token: 0x17001BD8 RID: 7128
		// (get) Token: 0x0600627C RID: 25212 RVA: 0x002E51E4 File Offset: 0x002E33E4
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600627D RID: 25213 RVA: 0x002E51E8 File Offset: 0x002E33E8
		protected override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MicroserviceWorkItemTimerJob))
			{
				foreach (object obj in workItems)
				{
					SPWorkItem spworkItem = (SPWorkItem)obj;
					if (jobState != null && jobState.ShouldStop)
					{
						break;
					}
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ProcessMicroserviceWorkItem", TaggingUtilities.ReserveTag(21090400U), TaggingUtilities.ReserveTag(21090401U), TaggingUtilities.ReserveTag(21090402U), SPLogType.Engagement, null))
					{
						try
						{
							MicroServiceWorkItemProperties microServiceWorkItemProperties = MicroServiceWorkItemPropertiesSerializer.Deserialize(spworkItem.TextPayload);
							try
							{
								if (!SPKillSwitch.IsActivated(SPMicroserviceWorkItemJobDefinition.RefactorForCodeReuseKillSwitch, "02/13/2018", "Refactor code for code reuse purpose."))
								{
									SPMicroserviceWorkItemJobDefinition.ProcessMicroserviceWorkItem(contentDatabase, spworkItem, microServiceWorkItemProperties);
								}
								else
								{
									byte[] binaryPayload = spworkItem.BinaryPayload;
									microServiceWorkItemProperties.HttpHeaders["X-WorkItemContentDb"] = contentDatabase.Name.ToString();
									microServiceWorkItemProperties.HttpHeaders["X-WorkItemId"] = spworkItem.Id.ToString();
									microServiceWorkItemProperties.HttpHeaders["X-WorkItemQueueSiteId"] = spworkItem.SiteId.ToString();
									microServiceWorkItemProperties.HttpHeaders["X-WorkItemQueueWebId"] = spworkItem.WebId.ToString();
									Dictionary<string, string> httpHeaders = microServiceWorkItemProperties.HttpHeaders;
									string text = "X-WorkItemExecutionCount";
									int num = ++microServiceWorkItemProperties.ExecutionCount;
									httpHeaders[text] = num.ToString();
									DateTime created = spworkItem.Created;
									microServiceWorkItemProperties.HttpHeaders["X-WorkItemCreationTime"] = spworkItem.Created.ToUniversalTime().ToString("u");
									ULS.SendTraceTag(22365197U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "Processing work item id={0} in content db {1} from site id {2} and web id {3}, execution count {4}.", new object[] { spworkItem.Id, contentDatabase.Id, spworkItem.SiteId, spworkItem.WebId, microServiceWorkItemProperties.ExecutionCount });
									if (microServiceWorkItemProperties.MicroServiceName == "notify")
									{
										SPServiceContext serviceContextFromProperties = SPMicroserviceWorkItemJobDefinition.GetServiceContextFromProperties(microServiceWorkItemProperties);
										NotificationManager.MakeRequestWithRetries(binaryPayload, microServiceWorkItemProperties.RequestType, microServiceWorkItemProperties.ApiPath, microServiceWorkItemProperties.HttpHeaders, serviceContextFromProperties, true);
									}
								}
								spreliabilityMonitor.Success(null);
							}
							catch (Exception ex)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21090403U), ex.ToString(), null);
							}
							finally
							{
								int num2 = 0;
								bool flag;
								if (!SPKillSwitch.IsActivated(SPMicroserviceWorkItemJobDefinition.RefactorForCodeReuseKillSwitch, "02/13/2018", "Refactor code for code reuse purpose."))
								{
									flag = SPMicroserviceWorkItemJobDefinition.IsWorkItemExpired(spworkItem.Created, 2, out num2);
								}
								else
								{
									num2 = (int)DateTime.UtcNow.Subtract(spworkItem.Created.ToUniversalTime()).TotalDays;
									flag = num2 > 2;
								}
								if (flag)
								{
									ULS.SendTraceTag(25448452U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Deleting stale work item id={0} that is {1} days old.", new object[] { spworkItem.Id, num2 });
									spworkItem.Delete();
								}
								else
								{
									int num3 = 5 * (int)Math.Pow(2.0, (double)microServiceWorkItemProperties.ExecutionCount);
									DateTime dateTime = DateTime.UtcNow.AddMinutes((double)num3);
									spworkItem.TextPayload = MicroServiceWorkItemPropertiesSerializer.Serialize(microServiceWorkItemProperties);
									spworkItem.DeliveryDate = dateTime;
									spworkItem.Update();
									ULS.SendTraceTag(25448453U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "Updated delivery time exponentially for work item id={0}, retry {1}, to {2} minutes.", new object[] { spworkItem.Id, microServiceWorkItemProperties.ExecutionCount, num3 });
								}
							}
						}
						catch (Exception ex2)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23652366U), ex2.ToString(), null);
						}
					}
				}
			}
			return true;
		}

		// Token: 0x0600627E RID: 25214 RVA: 0x002E5644 File Offset: 0x002E3844
		internal static void ProcessMicroserviceWorkItem(SPContentDatabase contentDatabase, SPWorkItem spWorkItem, MicroServiceWorkItemProperties workItemProperties)
		{
			byte[] binaryPayload = spWorkItem.BinaryPayload;
			workItemProperties.HttpHeaders["X-WorkItemContentDb"] = contentDatabase.Name.ToString();
			workItemProperties.HttpHeaders["X-WorkItemId"] = spWorkItem.Id.ToString();
			workItemProperties.HttpHeaders["X-WorkItemQueueSiteId"] = spWorkItem.SiteId.ToString();
			workItemProperties.HttpHeaders["X-WorkItemQueueWebId"] = spWorkItem.WebId.ToString();
			workItemProperties.HttpHeaders["X-WorkItemExecutionCount"] = (++workItemProperties.ExecutionCount).ToString();
			DateTime created = spWorkItem.Created;
			workItemProperties.HttpHeaders["X-WorkItemCreationTime"] = spWorkItem.Created.ToUniversalTime().ToString("u");
			ULS.SendTraceTag(36234377U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "Processing work item id={0} in content db {1} from site id {2} and web id {3}, execution count {4}.", new object[] { spWorkItem.Id, contentDatabase.Id, spWorkItem.SiteId, spWorkItem.WebId, workItemProperties.ExecutionCount });
			if (workItemProperties.MicroServiceName == "notify")
			{
				SPServiceContext serviceContextFromProperties = SPMicroserviceWorkItemJobDefinition.GetServiceContextFromProperties(workItemProperties);
				NotificationManager.MakeRequestWithRetries(binaryPayload, workItemProperties.RequestType, workItemProperties.ApiPath, workItemProperties.HttpHeaders, serviceContextFromProperties, true);
			}
		}

		// Token: 0x0600627F RID: 25215 RVA: 0x002E57E0 File Offset: 0x002E39E0
		internal static bool IsWorkItemExpired(DateTime creationTime, int maxWorkItemLifeInDays, out int daysOld)
		{
			daysOld = (int)DateTime.UtcNow.Subtract(creationTime.ToUniversalTime()).TotalDays;
			return daysOld > maxWorkItemLifeInDays;
		}

		// Token: 0x06006280 RID: 25216 RVA: 0x002E5814 File Offset: 0x002E3A14
		private static SPServiceContext GetServiceContextFromProperties(MicroServiceWorkItemProperties workItemProperties)
		{
			SPServiceContext spserviceContext = null;
			if (workItemProperties.SiteUrl != null && workItemProperties.SiteSubscriptionId != Guid.Empty)
			{
				SPWebApplication spwebApplication = SPWebApplication.Lookup(new Uri(workItemProperties.SiteUrl));
				spserviceContext = SPServiceContext.GetContext(spwebApplication, workItemProperties.SiteSubscriptionId);
			}
			return spserviceContext;
		}

		// Token: 0x04003AAB RID: 15019
		private const int maxWorkItemLifeInDays = 2;

		// Token: 0x04003AAC RID: 15020
		public static string DefaultName = "job-microserviceworkitem-queue";

		// Token: 0x04003AAD RID: 15021
		internal static Guid MicroserviceWIType = new Guid("AF0E4038-1F84-4793-9C45-32397ABB7AC5");

		// Token: 0x04003AAE RID: 15022
		internal static readonly Guid RefactorForCodeReuseKillSwitch = new Guid("F77C0BA8-F5FF-415F-95B4-4C9504EA1527");
	}
}
