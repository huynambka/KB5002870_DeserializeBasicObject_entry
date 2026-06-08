using System;
using System.Collections.Generic;
using Microsoft.Office.Server.SiteProvisioning;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.UserProfiles;

internal class SiteInstantiationWorkItemJobDefinition : SPWorkItemJobDefinition, IDisposable
{
	internal class SiteInstantiationWorkItemJobState : WorkItemTimerJobState
	{
		protected override void OnSiteChanged(SPWorkItem workItem)
		{
		}
	}

	internal const int MaxRetryCount = 4;

	protected const int MaxSubscriptionsInDedicatedContentDB = 8;

	public override int BatchFetchLimit
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int InstanceNumber
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static void RunPostProcessingTasks(Microsoft.Office.Server.UserProfiles.SiteProvisioningTimerJobContext timerJobCtx, SPSite rootSite)
	{
	}

	public SiteInstantiationWorkItemJobDefinition()
	{
	}

	public SiteInstantiationWorkItemJobDefinition(string displayName, SPWebApplication webApplication)
	{
	}

	public override void Execute(SPJobState jobState)
	{
	}

	protected override bool ProcessWorkItem(SPContentDatabase db, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override SPWorkItemCollection GetWorkItems(SPContentDatabase db, Guid workItemType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool WorkItemErrorProcessor(SPWorkItem workItem, Exception exception, SPUser user, SPSite rootSite)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void Dispose()
	{
	}

	internal static void AddWorkItem(Microsoft.Office.Server.SiteProvisioning.SiteProvisioningContext provCtx, bool isInteractive, out Guid workItemType)
	{
	}

	internal static void EnsureRunnableWorkItemExists(Microsoft.Office.Server.SiteProvisioning.SiteProvisioningContext provCtx, out SPWorkItemCollection workItemCollection)
	{
	}

	internal static bool HasPendingRequestInQueue(SPSite rootSite, bool hasUserId, int userId, Guid subType, string textPayload, out Guid workItemType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsRetryableException(Exception ex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static IEnumerable<string> CreatePersonalSiteBulkEnqueue(Uri mySiteHostUrl, UserProfileManager userProfileManager, IEnumerable<string> emailIDs)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static double ComputeWaitTimeFromTimerJobCtx(Microsoft.Office.Server.UserProfiles.SiteProvisioningTimerJobContext timerJobCtx, bool isMillisec)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void RecordWorkItemPerformance(Microsoft.Office.Server.UserProfiles.SiteProvisioningTimerJobContext timerJobCtx)
	{
	}
}
