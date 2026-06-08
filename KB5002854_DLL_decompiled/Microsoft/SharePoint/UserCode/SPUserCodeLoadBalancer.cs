using System;
using System.Collections.ObjectModel;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

internal sealed class SPUserCodeLoadBalancer
{
	private static readonly SPUserCodeLoadBalancer LoadBalancer = new SPUserCodeLoadBalancer();

	public static SPUserCodeLoadBalancer Current => LoadBalancer;

	private SPUserCodeLoadBalancer()
	{
	}

	public SPUserCodeActivationSiteInfo WaitForActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances, int timeout)
	{
		SPUserCodeActivationSiteInfo sPUserCodeActivationSiteInfo = null;
		int tickCount = Environment.TickCount;
		int num = 0;
		do
		{
			sPUserCodeActivationSiteInfo = GetActivationSite(assemblyGroupId, siteCollectionId, availableInstances);
			if (sPUserCodeActivationSiteInfo == null)
			{
				Thread.Sleep(3000);
			}
			int tickCount2 = Environment.TickCount;
			num = ((tickCount2 >= tickCount) ? (tickCount2 - tickCount) : (int.MaxValue - tickCount + tickCount2));
		}
		while (sPUserCodeActivationSiteInfo == null && num < timeout);
		return sPUserCodeActivationSiteInfo;
	}

	internal SPUserCodeActivationSiteInfo GetActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances)
	{
		Verify.ArgumentNotNullTag(1717908584u, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
		Verify.ArgumentNotEmptyTag(1717908585u, ULSCat.msoulscat_WSS_UserCode, siteCollectionId, "siteCollectionId");
		Verify.ArgumentNotNullTag(1717908586u, ULSCat.msoulscat_WSS_UserCode, availableInstances, "availableInstances");
		SPUserCodeLoadBalancerProvider loadBalancer = SPUserCodeService.Local.LoadBalancer;
		if (loadBalancer == null || SPUserCodeService.Local.UseLocalServerOnly)
		{
			return new SPUserCodeActivationSiteInfo(SPUserCodeServiceInstance.Local, assemblyGroupId.ToString());
		}
		return loadBalancer.GetActivationSite(assemblyGroupId, siteCollectionId, availableInstances);
	}

	internal SPUserCodeActivationSiteInfo GetBackupActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances, SPUserCodeServiceInstance instanceToBackup)
	{
		Verify.ArgumentNotNullTag(3224965u, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
		Verify.ArgumentNotEmptyTag(3224966u, ULSCat.msoulscat_WSS_UserCode, siteCollectionId, "siteCollectionId");
		Verify.ArgumentNotNullTag(3224967u, ULSCat.msoulscat_WSS_UserCode, availableInstances, "availableInstances");
		Verify.ArgumentNotNullTag(3224968u, ULSCat.msoulscat_WSS_UserCode, instanceToBackup, "instanceToBackup");
		SPUserCodeLoadBalancerProvider loadBalancer = SPUserCodeService.Local.LoadBalancer;
		if (loadBalancer == null || SPUserCodeService.Local.UseLocalServerOnly)
		{
			return null;
		}
		return loadBalancer.GetBackupActivationSite(assemblyGroupId, siteCollectionId, availableInstances, instanceToBackup);
	}
}
