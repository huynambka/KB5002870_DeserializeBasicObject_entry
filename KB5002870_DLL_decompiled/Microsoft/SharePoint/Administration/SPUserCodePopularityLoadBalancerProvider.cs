using System;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("E1160DE9-E4DD-429f-9AD6-0EF48BDCF917")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodePopularityLoadBalancerProvider : SPUserCodeLoadBalancerProvider
{
	private IUsageMap usageMap;

	[Persisted]
	private int historyCount = 10000;

	private object lockObject = new object();

	public override string TypeName => SPResource.GetString("UserCodePopularityLoadBalancerProviderTypeName");

	public int HistoryCount
	{
		get
		{
			return historyCount;
		}
		set
		{
			historyCount = value;
			UsageMap = new PopularityUsageMap(historyCount);
		}
	}

	internal IUsageMap UsageMap
	{
		get
		{
			return usageMap;
		}
		set
		{
			lock (lockObject)
			{
				usageMap = value;
			}
		}
	}

	public SPUserCodePopularityLoadBalancerProvider()
	{
		UsageMap = new PopularityUsageMap(historyCount);
	}

	public SPUserCodePopularityLoadBalancerProvider(string name, SPPersistedObject parent)
		: base(name, parent)
	{
		UsageMap = new PopularityUsageMap(historyCount);
	}

	public override SPUserCodeActivationSiteInfo GetActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances)
	{
		Verify.ArgumentNotNullTag(1717908847u, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
		Verify.ArgumentNotNullTag(1717908848u, ULSCat.msoulscat_WSS_UserCode, availableInstances, "availableInstances");
		if (availableInstances.Count <= 0)
		{
			return null;
		}
		string item = assemblyGroupId.ToString();
		SPUserCodeServiceInstance serviceInstance = null;
		string affinityBucketName = assemblyGroupId.ToString();
		lock (lockObject)
		{
			usageMap.Add(item);
			int index = usageMap.ChooseItem(item, availableInstances.Count);
			serviceInstance = availableInstances[index];
		}
		return new SPUserCodeActivationSiteInfo(serviceInstance, affinityBucketName);
	}

	public override SPUserCodeActivationSiteInfo GetBackupActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances, SPUserCodeServiceInstance instanceToBackup)
	{
		Verify.ArgumentNotNullTag(3224969u, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
		Verify.ArgumentNotNullTag(3224970u, ULSCat.msoulscat_WSS_UserCode, availableInstances, "availableInstances");
		Verify.ArgumentNotNullTag(3224971u, ULSCat.msoulscat_WSS_UserCode, instanceToBackup, "instanceToBackup");
		int count = availableInstances.Count;
		if (count <= 0)
		{
			return null;
		}
		for (int i = 0; i < count; i++)
		{
			if (object.ReferenceEquals(instanceToBackup, availableInstances[i]))
			{
				if (count == 1)
				{
					return null;
				}
				int index = (i + 1) % count;
				SPUserCodeServiceInstance serviceInstance = availableInstances[index];
				string affinityBucketName = assemblyGroupId.ToString();
				return new SPUserCodeActivationSiteInfo(serviceInstance, affinityBucketName);
			}
		}
		return GetActivationSite(assemblyGroupId, siteCollectionId, availableInstances);
	}
}
