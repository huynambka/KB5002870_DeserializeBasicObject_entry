using System;
using Microsoft.Office.Server.SiteProvisioning;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.UserProfiles;

internal static class SiteSyncProvisioningManager
{
	internal static int numberOfConcurrentSiteCreations;

	internal static bool DequeueWorkItem(Microsoft.Office.Server.SiteProvisioning.SiteProvisioningContext provCtx, Guid workItemType, out Microsoft.Office.Server.UserProfiles.SiteSyncProvisioningState result, out Microsoft.Office.Server.UserProfiles.SiteProvisioningTimerJobContext timerJobCtx)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool CheckCreateSynchronouslyIfNoSiteMaster(string webTemplate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool TryCheckIfSiteMasterExists(SPSite rootSite, string siteAbsoluteUrl, string webTemplate, uint lcid, int compatibilityLevel, out SPContentDatabase contentDatabase)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPUser SetUserInContext(Microsoft.Office.Server.SiteProvisioning.SiteProvisioningContext provCtx, SPSite rootSite)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void OnWorkItemProcessed()
	{
	}

	internal static void OnThresholdReached(string owner, Type managerType)
	{
	}

	internal static uint GetSiteSyncProvisioningThreshold()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static uint GetSiteSyncProvisioningWaitTime()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static uint GetSiteSyncProvisioningDBThrottle()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.UserProfiles.SiteSyncProvisioningState HandleProvisioningException(Microsoft.Office.Server.SiteProvisioning.SiteProvisioningContext provCtx, Microsoft.Office.Server.UserProfiles.SiteProvisioningTimerJobContext timerJobCtx, Exception e)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
