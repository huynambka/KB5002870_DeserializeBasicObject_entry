using System;
using System.Collections.ObjectModel;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F34 RID: 7988
	internal sealed class SPUserCodeLoadBalancer
	{
		// Token: 0x17005F7D RID: 24445
		// (get) Token: 0x06013C9B RID: 81051 RVA: 0x007AD9E2 File Offset: 0x007ABBE2
		public static SPUserCodeLoadBalancer Current
		{
			get
			{
				return SPUserCodeLoadBalancer.LoadBalancer;
			}
		}

		// Token: 0x06013C9C RID: 81052 RVA: 0x007AD9E9 File Offset: 0x007ABBE9
		private SPUserCodeLoadBalancer()
		{
		}

		// Token: 0x06013C9D RID: 81053 RVA: 0x007AD9F4 File Offset: 0x007ABBF4
		public SPUserCodeActivationSiteInfo WaitForActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances, int timeout)
		{
			int tickCount = Environment.TickCount;
			SPUserCodeActivationSiteInfo activationSite;
			int num;
			do
			{
				activationSite = this.GetActivationSite(assemblyGroupId, siteCollectionId, availableInstances);
				if (activationSite == null)
				{
					Thread.Sleep(3000);
				}
				int tickCount2 = Environment.TickCount;
				if (tickCount2 < tickCount)
				{
					num = int.MaxValue - tickCount + tickCount2;
				}
				else
				{
					num = tickCount2 - tickCount;
				}
			}
			while (activationSite == null && num < timeout);
			return activationSite;
		}

		// Token: 0x06013C9E RID: 81054 RVA: 0x007ADA48 File Offset: 0x007ABC48
		internal SPUserCodeActivationSiteInfo GetActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances)
		{
			Verify.ArgumentNotNullTag(1717908584U, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
			Verify.ArgumentNotEmptyTag(1717908585U, ULSCat.msoulscat_WSS_UserCode, siteCollectionId, "siteCollectionId");
			Verify.ArgumentNotNullTag(1717908586U, ULSCat.msoulscat_WSS_UserCode, availableInstances, "availableInstances");
			SPUserCodeLoadBalancerProvider loadBalancer = SPUserCodeService.Local.LoadBalancer;
			SPUserCodeActivationSiteInfo spuserCodeActivationSiteInfo;
			if (loadBalancer == null || SPUserCodeService.Local.UseLocalServerOnly)
			{
				spuserCodeActivationSiteInfo = new SPUserCodeActivationSiteInfo(SPUserCodeServiceInstance.Local, assemblyGroupId.ToString());
			}
			else
			{
				spuserCodeActivationSiteInfo = loadBalancer.GetActivationSite(assemblyGroupId, siteCollectionId, availableInstances);
			}
			return spuserCodeActivationSiteInfo;
		}

		// Token: 0x06013C9F RID: 81055 RVA: 0x007ADAD4 File Offset: 0x007ABCD4
		internal SPUserCodeActivationSiteInfo GetBackupActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances, SPUserCodeServiceInstance instanceToBackup)
		{
			Verify.ArgumentNotNullTag(3224965U, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
			Verify.ArgumentNotEmptyTag(3224966U, ULSCat.msoulscat_WSS_UserCode, siteCollectionId, "siteCollectionId");
			Verify.ArgumentNotNullTag(3224967U, ULSCat.msoulscat_WSS_UserCode, availableInstances, "availableInstances");
			Verify.ArgumentNotNullTag(3224968U, ULSCat.msoulscat_WSS_UserCode, instanceToBackup, "instanceToBackup");
			SPUserCodeLoadBalancerProvider loadBalancer = SPUserCodeService.Local.LoadBalancer;
			if (loadBalancer == null || SPUserCodeService.Local.UseLocalServerOnly)
			{
				return null;
			}
			return loadBalancer.GetBackupActivationSite(assemblyGroupId, siteCollectionId, availableInstances, instanceToBackup);
		}

		// Token: 0x0400CF3E RID: 53054
		private static readonly SPUserCodeLoadBalancer LoadBalancer = new SPUserCodeLoadBalancer();
	}
}
