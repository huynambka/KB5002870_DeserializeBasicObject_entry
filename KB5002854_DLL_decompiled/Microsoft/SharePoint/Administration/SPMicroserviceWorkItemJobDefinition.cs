using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPMicroserviceWorkItemJobDefinition : SPWorkItemJobDefinition
{
	private const int maxWorkItemLifeInDays = 2;

	public static string DefaultName = "job-microserviceworkitem-queue";

	internal static Guid MicroserviceWIType = new Guid("AF0E4038-1F84-4793-9C45-32397ABB7AC5");

	internal static readonly Guid RefactorForCodeReuseKillSwitch = new Guid("F77C0BA8-F5FF-415F-95B4-4C9504EA1527");

	public override string DisplayName => "Microservice work item Timer Job";

	public override bool AutoDeleteWorkItemWhenException => false;

	public override string Description => "Timer job that processes microservice work items in the work item queue.";

	public override bool EnableBackup => true;

	public SPMicroserviceWorkItemJobDefinition()
	{
	}

	public SPMicroserviceWorkItemJobDefinition(SPWebApplication webApp)
		: base(DefaultName, webApp, SPJobLockType.None)
	{
		base.Schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
	}

	public override Guid WorkItemType()
	{
		return MicroserviceWIType;
	}

	protected override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MicroserviceWorkItemTimerJob))
		{
			foreach (SPWorkItem workItem in workItems)
			{
				if (jobState != null && jobState.ShouldStop)
				{
					break;
				}
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ProcessMicroserviceWorkItem", TaggingUtilities.ReserveTag(21090400u), TaggingUtilities.ReserveTag(21090401u), TaggingUtilities.ReserveTag(21090402u));
				try
				{
					MicroServiceWorkItemProperties microServiceWorkItemProperties = MicroServiceWorkItemPropertiesSerializer.Deserialize(workItem.TextPayload);
					try
					{
						if (!SPKillSwitch.IsActivated(RefactorForCodeReuseKillSwitch, "02/13/2018", "Refactor code for code reuse purpose."))
						{
							ProcessMicroserviceWorkItem(contentDatabase, workItem, microServiceWorkItemProperties);
						}
						else
						{
							byte[] binaryPayload = workItem.BinaryPayload;
							microServiceWorkItemProperties.HttpHeaders["X-WorkItemContentDb"] = contentDatabase.Name.ToString();
							microServiceWorkItemProperties.HttpHeaders["X-WorkItemId"] = workItem.Id.ToString();
							microServiceWorkItemProperties.HttpHeaders["X-WorkItemQueueSiteId"] = workItem.SiteId.ToString();
							microServiceWorkItemProperties.HttpHeaders["X-WorkItemQueueWebId"] = workItem.WebId.ToString();
							microServiceWorkItemProperties.HttpHeaders["X-WorkItemExecutionCount"] = (++microServiceWorkItemProperties.ExecutionCount).ToString();
							_ = workItem.Created;
							microServiceWorkItemProperties.HttpHeaders["X-WorkItemCreationTime"] = workItem.Created.ToUniversalTime().ToString("u");
							ULS.SendTraceTag(22365197u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "Processing work item id={0} in content db {1} from site id {2} and web id {3}, execution count {4}.", workItem.Id, contentDatabase.Id, workItem.SiteId, workItem.WebId, microServiceWorkItemProperties.ExecutionCount);
							if (microServiceWorkItemProperties.MicroServiceName == "notify")
							{
								SPServiceContext serviceContextFromProperties = GetServiceContextFromProperties(microServiceWorkItemProperties);
								NotificationManager.MakeRequestWithRetries(binaryPayload, microServiceWorkItemProperties.RequestType, microServiceWorkItemProperties.ApiPath, microServiceWorkItemProperties.HttpHeaders, serviceContextFromProperties, isTimerJob: true);
							}
						}
						sPReliabilityMonitor.Success();
					}
					catch (Exception ex)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21090403u), ex.ToString());
					}
					finally
					{
						bool flag = false;
						int daysOld = 0;
						if (!SPKillSwitch.IsActivated(RefactorForCodeReuseKillSwitch, "02/13/2018", "Refactor code for code reuse purpose."))
						{
							flag = IsWorkItemExpired(workItem.Created, 2, out daysOld);
						}
						else
						{
							daysOld = (int)DateTime.UtcNow.Subtract(workItem.Created.ToUniversalTime()).TotalDays;
							flag = daysOld > 2;
						}
						if (flag)
						{
							ULS.SendTraceTag(25448452u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Deleting stale work item id={0} that is {1} days old.", workItem.Id, daysOld);
							workItem.Delete();
						}
						else
						{
							int num = 5 * (int)Math.Pow(2.0, microServiceWorkItemProperties.ExecutionCount);
							DateTime deliveryDate = DateTime.UtcNow.AddMinutes(num);
							workItem.TextPayload = MicroServiceWorkItemPropertiesSerializer.Serialize(microServiceWorkItemProperties);
							workItem.DeliveryDate = deliveryDate;
							workItem.Update();
							ULS.SendTraceTag(25448453u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "Updated delivery time exponentially for work item id={0}, retry {1}, to {2} minutes.", workItem.Id, microServiceWorkItemProperties.ExecutionCount, num);
						}
					}
				}
				catch (Exception ex2)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23652366u), ex2.ToString());
				}
			}
		}
		return true;
	}

	internal static void ProcessMicroserviceWorkItem(SPContentDatabase contentDatabase, SPWorkItem spWorkItem, MicroServiceWorkItemProperties workItemProperties)
	{
		byte[] binaryPayload = spWorkItem.BinaryPayload;
		workItemProperties.HttpHeaders["X-WorkItemContentDb"] = contentDatabase.Name.ToString();
		workItemProperties.HttpHeaders["X-WorkItemId"] = spWorkItem.Id.ToString();
		workItemProperties.HttpHeaders["X-WorkItemQueueSiteId"] = spWorkItem.SiteId.ToString();
		workItemProperties.HttpHeaders["X-WorkItemQueueWebId"] = spWorkItem.WebId.ToString();
		workItemProperties.HttpHeaders["X-WorkItemExecutionCount"] = (++workItemProperties.ExecutionCount).ToString();
		_ = spWorkItem.Created;
		workItemProperties.HttpHeaders["X-WorkItemCreationTime"] = spWorkItem.Created.ToUniversalTime().ToString("u");
		ULS.SendTraceTag(36234377u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "Processing work item id={0} in content db {1} from site id {2} and web id {3}, execution count {4}.", spWorkItem.Id, contentDatabase.Id, spWorkItem.SiteId, spWorkItem.WebId, workItemProperties.ExecutionCount);
		if (workItemProperties.MicroServiceName == "notify")
		{
			SPServiceContext serviceContextFromProperties = GetServiceContextFromProperties(workItemProperties);
			NotificationManager.MakeRequestWithRetries(binaryPayload, workItemProperties.RequestType, workItemProperties.ApiPath, workItemProperties.HttpHeaders, serviceContextFromProperties, isTimerJob: true);
		}
	}

	internal static bool IsWorkItemExpired(DateTime creationTime, int maxWorkItemLifeInDays, out int daysOld)
	{
		daysOld = (int)DateTime.UtcNow.Subtract(creationTime.ToUniversalTime()).TotalDays;
		return daysOld > maxWorkItemLifeInDays;
	}

	private static SPServiceContext GetServiceContextFromProperties(MicroServiceWorkItemProperties workItemProperties)
	{
		SPServiceContext result = null;
		if (workItemProperties.SiteUrl != null && workItemProperties.SiteSubscriptionId != Guid.Empty)
		{
			SPWebApplication webApplication = SPWebApplication.Lookup(new Uri(workItemProperties.SiteUrl));
			result = SPServiceContext.GetContext(webApplication, workItemProperties.SiteSubscriptionId);
		}
		return result;
	}
}
