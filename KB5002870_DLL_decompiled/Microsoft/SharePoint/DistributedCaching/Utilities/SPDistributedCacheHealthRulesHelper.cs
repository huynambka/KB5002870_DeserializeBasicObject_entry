using System;
using System.Runtime.Remoting;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

internal sealed class SPDistributedCacheHealthRulesHelper
{
	private static SPDistributedCacheServiceInstance DistributedCacheSvcInstance
	{
		get
		{
			SPServer local = SPServer.Local;
			if (local == null)
			{
				ULS.SendTraceTag(909962u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Cannot obtain the local server object.");
				throw new InvalidOperationException();
			}
			SPDistributedCacheServiceInstance value = local.ServiceInstances.GetValue<SPDistributedCacheServiceInstance>();
			if (value == null)
			{
				ULS.SendTraceTag(909963u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Cannot obtain the SPDistributedCacheServiceInstance object.");
			}
			return value;
		}
	}

	internal static bool RepairCacheHostRunningStatus()
	{
		try
		{
			SPDistributedCacheServiceInstance distributedCacheSvcInstance = DistributedCacheSvcInstance;
			if (distributedCacheSvcInstance == null)
			{
				ULS.SendTraceTag(2491407u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Can't repair Distributed Cache service instance because it hasn't been created");
				return false;
			}
			SPDistributedCacheService sPDistributedCacheService = (SPDistributedCacheService)distributedCacheSvcInstance.Service;
			SPDistributedCacheClusterInfoManager sPDistributedCacheClusterInfoManager = sPDistributedCacheService.SPDistributedCacheClusterInfoManager;
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = sPDistributedCacheClusterInfoManager.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			SPDistributedCacheHostInfo sPDistributedCacheHostInfo = sPDistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(SPServer.Local.Name.ToUpperInvariant());
			if (distributedCacheSvcInstance.Status == SPObjectStatus.Online)
			{
				SPWindowsServiceInstance.Enable(SPConstants.CacheServiceName, autoStart: true);
				if (!SPKernel32.TotalAvailablePhysicalMemory(out var availableRam))
				{
					ULS.SendTraceTag(1442078u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "A failure occurred in RepairCacheHostRunningStatus,The system doesn't have enough available memory");
					return false;
				}
				availableRam /= 1048576;
				if (availableRam > sPDistributedCacheHostInfo.CacheSizeInMB + 100)
				{
					distributedCacheSvcInstance.Start();
					return true;
				}
				ULS.SendTraceTag(1442079u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "RepairCacheHostRunningStatus failed. Available memory is '{0}' MB, needed memory'{1}' MB", availableRam, sPDistributedCacheHostInfo.CacheSizeInMB + 100);
				return false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909958u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "A failure occurred in RepairCacheHostRunningStatus. Exception: '{0}'.", ex.ToString());
		}
		return false;
	}

	internal static uint GetMemoryLoad()
	{
		uint ramPercentage = 0u;
		if (!SPKernel32.CurrentMemoryLoad(out ramPercentage))
		{
			ULS.SendTraceTag(909959u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Cannot get Current Memory Load.");
		}
		return ramPercentage;
	}

	internal static int GetCountOfRunningHosts()
	{
		int num = 0;
		SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
		SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
		if (sPDistributedCacheClusterInfo == null)
		{
			return 0;
		}
		foreach (SPDistributedCacheHostInfo item in sPDistributedCacheClusterInfo.CacheHostsInfoCollection)
		{
			if (item.CacheHostStatus == SPDistributedCacheHostStatus.UP)
			{
				num++;
			}
		}
		return num;
	}

	internal static bool IsFirewallRulesEnabled()
	{
		if (SPFirewallAssistant.IsFirewallRuleEnabled("AppFabric Caching Service (TCP-In)", SPDistributedCacheConstants.VelocityFirewallRuleTcpInTranslatedNames) && SPFirewallAssistant.IsFirewallRuleEnabled("AppFabric Caching Service (TCP-Out)", SPDistributedCacheConstants.VelocityFirewallRuleTcpOutTranslatedNames))
		{
			return SPFirewallAssistant.IsFirewallRulesEnabled("@FirewallAPI.dll,-29502");
		}
		return false;
	}

	internal static bool RepairFirewallRules()
	{
		SPServer local = SPServer.Local;
		if (local == null)
		{
			ULS.SendTraceTag(909960u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Cannot obtain the local server object.");
			throw new InvalidOperationException();
		}
		try
		{
			SPDistributedCacheClusterConfigHelper.EnableFirewallRules();
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909961u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "A failure occurred in RepairFirewallRules. Exception: '{0}'.", ex.ToString());
		}
		return false;
	}

	internal static bool IsCacheHostRunningStatusOutOfSync(bool checkForHostUpUnExpectidly)
	{
		SPDistributedCacheServiceInstance distributedCacheSvcInstance = DistributedCacheSvcInstance;
		if (distributedCacheSvcInstance != null && distributedCacheSvcInstance.Status == SPObjectStatus.Online && checkForHostUpUnExpectidly)
		{
			return false;
		}
		bool flag = IsRunning(SPConstants.CacheServiceName);
		if (checkForHostUpUnExpectidly)
		{
			if ((!(distributedCacheSvcInstance == null) && distributedCacheSvcInstance.Status != SPObjectStatus.Disabled) || flag)
			{
				return true;
			}
			return false;
		}
		if (!(distributedCacheSvcInstance != null) || distributedCacheSvcInstance.Status != SPObjectStatus.Online || !flag)
		{
			return true;
		}
		return false;
	}

	internal static bool CheckIfObjectsGotEvicted()
	{
		bool flag = false;
		bool flag2 = false;
		SPDistributedCacheServiceInstance distributedCacheSvcInstance = DistributedCacheSvcInstance;
		if (distributedCacheSvcInstance == null || distributedCacheSvcInstance.Status != SPObjectStatus.Online)
		{
			return false;
		}
		uint previousTotalEvictedObjects = distributedCacheSvcInstance.PreviousTotalEvictedObjects;
		uint totalObjectsEvicted = GetTotalObjectsEvicted();
		if (totalObjectsEvicted == previousTotalEvictedObjects)
		{
			flag = false;
		}
		else if (totalObjectsEvicted < previousTotalEvictedObjects)
		{
			flag = false;
			flag2 = true;
		}
		else
		{
			flag = true;
			flag2 = true;
		}
		if (flag2)
		{
			distributedCacheSvcInstance.PreviousTotalEvictedObjects = totalObjectsEvicted;
			distributedCacheSvcInstance.Update();
		}
		return flag;
	}

	private static uint GetTotalObjectsEvicted()
	{
		uint result = 0u;
		try
		{
			SPPerformanceCounter sPPerformanceCounter = new SPPerformanceCounter("AppFabric Caching:Host", "Total Evicted Objects");
			result = (uint)sPPerformanceCounter.NextValue();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1079195u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "GetTotalObjectsEvicte. Error reading the perf counter category '{0}' counter '{1}' Exception '{2}'", "AppFabric Caching:Host", "Total Evicted Objects", ex.ToString());
		}
		return result;
	}

	private static bool IsRunning(string serviceName)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			return SPAdvApi32.IsServiceRunning(serviceName);
		}
		try
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			bool result = false;
			if (!administrationOperation.DoIsWindowsServiceRunning(serviceName, ref result))
			{
				throw new InvalidOperationException(serviceName);
			}
			return result;
		}
		catch (RemotingException)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
		}
	}
}
