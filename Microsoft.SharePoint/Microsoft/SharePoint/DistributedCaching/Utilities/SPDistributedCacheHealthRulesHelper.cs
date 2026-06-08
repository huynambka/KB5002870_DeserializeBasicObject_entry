using System;
using System.Runtime.Remoting;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A55 RID: 6741
	internal sealed class SPDistributedCacheHealthRulesHelper
	{
		// Token: 0x06010E74 RID: 69236 RVA: 0x0068C388 File Offset: 0x0068A588
		internal static bool RepairCacheHostRunningStatus()
		{
			try
			{
				SPDistributedCacheServiceInstance distributedCacheSvcInstance = SPDistributedCacheHealthRulesHelper.DistributedCacheSvcInstance;
				if (distributedCacheSvcInstance == null)
				{
					ULS.SendTraceTag(2491407U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Can't repair Distributed Cache service instance because it hasn't been created");
					return false;
				}
				SPDistributedCacheService spdistributedCacheService = (SPDistributedCacheService)distributedCacheSvcInstance.Service;
				SPDistributedCacheClusterInfoManager spdistributedCacheClusterInfoManager = spdistributedCacheService.SPDistributedCacheClusterInfoManager;
				SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = spdistributedCacheClusterInfoManager.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				SPDistributedCacheHostInfo spdistributedCacheHostInfo = spdistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(SPServer.Local.Name.ToUpperInvariant());
				if (distributedCacheSvcInstance.Status == SPObjectStatus.Online)
				{
					SPWindowsServiceInstance.Enable(Microsoft.SharePoint.Administration.SPConstants.CacheServiceName, true);
					ulong num;
					if (!SPKernel32.TotalAvailablePhysicalMemory(out num))
					{
						ULS.SendTraceTag(1442078U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in RepairCacheHostRunningStatus,The system doesn't have enough available memory");
						return false;
					}
					num /= 1048576UL;
					if (num > (ulong)(spdistributedCacheHostInfo.CacheSizeInMB + 100U))
					{
						distributedCacheSvcInstance.Start();
						return true;
					}
					ULS.SendTraceTag(1442079U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "RepairCacheHostRunningStatus failed. Available memory is '{0}' MB, needed memory'{1}' MB", new object[]
					{
						num,
						spdistributedCacheHostInfo.CacheSizeInMB + 100U
					});
					return false;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909958U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "A failure occurred in RepairCacheHostRunningStatus. Exception: '{0}'.", new object[] { ex.ToString() });
			}
			return false;
		}

		// Token: 0x06010E75 RID: 69237 RVA: 0x0068C4F0 File Offset: 0x0068A6F0
		internal static uint GetMemoryLoad()
		{
			uint num = 0U;
			if (!SPKernel32.CurrentMemoryLoad(out num))
			{
				ULS.SendTraceTag(909959U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Cannot get Current Memory Load.");
			}
			return num;
		}

		// Token: 0x06010E76 RID: 69238 RVA: 0x0068C520 File Offset: 0x0068A720
		internal static int GetCountOfRunningHosts()
		{
			int num = 0;
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			if (spdistributedCacheClusterInfo == null)
			{
				return 0;
			}
			foreach (SPDistributedCacheHostInfo spdistributedCacheHostInfo in spdistributedCacheClusterInfo.CacheHostsInfoCollection)
			{
				if (spdistributedCacheHostInfo.CacheHostStatus == SPDistributedCacheHostStatus.UP)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06010E77 RID: 69239 RVA: 0x0068C598 File Offset: 0x0068A798
		internal static bool IsFirewallRulesEnabled()
		{
			return Microsoft.SharePoint.Administration.SPFirewallAssistant.IsFirewallRuleEnabled("AppFabric Caching Service (TCP-In)", SPDistributedCacheConstants.VelocityFirewallRuleTcpInTranslatedNames) && Microsoft.SharePoint.Administration.SPFirewallAssistant.IsFirewallRuleEnabled("AppFabric Caching Service (TCP-Out)", SPDistributedCacheConstants.VelocityFirewallRuleTcpOutTranslatedNames) && Microsoft.SharePoint.Administration.SPFirewallAssistant.IsFirewallRulesEnabled("@FirewallAPI.dll,-29502");
		}

		// Token: 0x06010E78 RID: 69240 RVA: 0x0068C5C8 File Offset: 0x0068A7C8
		internal static bool RepairFirewallRules()
		{
			SPServer local = SPServer.Local;
			if (local == null)
			{
				ULS.SendTraceTag(909960U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Cannot obtain the local server object.");
				throw new InvalidOperationException();
			}
			try
			{
				SPDistributedCacheClusterConfigHelper.EnableFirewallRules();
				return true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909961U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "A failure occurred in RepairFirewallRules. Exception: '{0}'.", new object[] { ex.ToString() });
			}
			return false;
		}

		// Token: 0x06010E79 RID: 69241 RVA: 0x0068C648 File Offset: 0x0068A848
		internal static bool IsCacheHostRunningStatusOutOfSync(bool checkForHostUpUnExpectidly)
		{
			SPDistributedCacheServiceInstance distributedCacheSvcInstance = SPDistributedCacheHealthRulesHelper.DistributedCacheSvcInstance;
			if (distributedCacheSvcInstance != null && distributedCacheSvcInstance.Status == SPObjectStatus.Online && checkForHostUpUnExpectidly)
			{
				return false;
			}
			bool flag = SPDistributedCacheHealthRulesHelper.IsRunning(Microsoft.SharePoint.Administration.SPConstants.CacheServiceName);
			if (checkForHostUpUnExpectidly)
			{
				return (!(distributedCacheSvcInstance == null) && distributedCacheSvcInstance.Status != SPObjectStatus.Disabled) || flag;
			}
			return !(distributedCacheSvcInstance != null) || distributedCacheSvcInstance.Status != SPObjectStatus.Online || !flag;
		}

		// Token: 0x06010E7A RID: 69242 RVA: 0x0068C6B0 File Offset: 0x0068A8B0
		internal static bool CheckIfObjectsGotEvicted()
		{
			bool flag = false;
			SPDistributedCacheServiceInstance distributedCacheSvcInstance = SPDistributedCacheHealthRulesHelper.DistributedCacheSvcInstance;
			if (distributedCacheSvcInstance == null || distributedCacheSvcInstance.Status != SPObjectStatus.Online)
			{
				return false;
			}
			uint previousTotalEvictedObjects = distributedCacheSvcInstance.PreviousTotalEvictedObjects;
			uint totalObjectsEvicted = SPDistributedCacheHealthRulesHelper.GetTotalObjectsEvicted();
			bool flag2;
			if (totalObjectsEvicted == previousTotalEvictedObjects)
			{
				flag2 = false;
			}
			else if (totalObjectsEvicted < previousTotalEvictedObjects)
			{
				flag2 = false;
				flag = true;
			}
			else
			{
				flag2 = true;
				flag = true;
			}
			if (flag)
			{
				distributedCacheSvcInstance.PreviousTotalEvictedObjects = totalObjectsEvicted;
				distributedCacheSvcInstance.Update();
			}
			return flag2;
		}

		// Token: 0x06010E7B RID: 69243 RVA: 0x0068C714 File Offset: 0x0068A914
		private static uint GetTotalObjectsEvicted()
		{
			uint num = 0U;
			try
			{
				SPPerformanceCounter spperformanceCounter = new SPPerformanceCounter("AppFabric Caching:Host", "Total Evicted Objects");
				num = (uint)spperformanceCounter.NextValue();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1079195U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "GetTotalObjectsEvicte. Error reading the perf counter category '{0}' counter '{1}' Exception '{2}'", new object[]
				{
					"AppFabric Caching:Host",
					"Total Evicted Objects",
					ex.ToString()
				});
			}
			return num;
		}

		// Token: 0x17005371 RID: 21361
		// (get) Token: 0x06010E7C RID: 69244 RVA: 0x0068C788 File Offset: 0x0068A988
		private static SPDistributedCacheServiceInstance DistributedCacheSvcInstance
		{
			get
			{
				SPServer local = SPServer.Local;
				if (local == null)
				{
					ULS.SendTraceTag(909962U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Cannot obtain the local server object.");
					throw new InvalidOperationException();
				}
				SPDistributedCacheServiceInstance value = local.ServiceInstances.GetValue<SPDistributedCacheServiceInstance>();
				if (value == null)
				{
					ULS.SendTraceTag(909963U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Cannot obtain the SPDistributedCacheServiceInstance object.");
				}
				return value;
			}
		}

		// Token: 0x06010E7D RID: 69245 RVA: 0x0068C7EC File Offset: 0x0068A9EC
		private static bool IsRunning(string serviceName)
		{
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				return SPAdvApi32.IsServiceRunning(serviceName);
			}
			bool flag2;
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				bool flag = false;
				if (!administrationOperation.DoIsWindowsServiceRunning(serviceName, out flag))
				{
					throw new InvalidOperationException(serviceName);
				}
				flag2 = flag;
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
			return flag2;
		}
	}
}
