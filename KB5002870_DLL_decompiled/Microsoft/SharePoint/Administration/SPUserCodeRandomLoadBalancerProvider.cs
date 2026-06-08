using System;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("6F19FE8E-B5D0-498c-866B-15E02F6F4B03")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeRandomLoadBalancerProvider : SPUserCodeLoadBalancerProvider
{
	private Random random = new Random();

	public override string TypeName => SPResource.GetString("UserCodeRandomLoadBalancerProviderTypeName");

	public SPUserCodeRandomLoadBalancerProvider()
	{
	}

	public SPUserCodeRandomLoadBalancerProvider(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}

	public override SPUserCodeActivationSiteInfo GetActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances)
	{
		Verify.ArgumentNotNullTag(1717908855u, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
		Verify.ArgumentNotNullTag(1717908856u, ULSCat.msoulscat_WSS_UserCode, availableInstances, "availableInstances");
		if (availableInstances.Count <= 0)
		{
			return null;
		}
		int index = random.Next(availableInstances.Count - 1);
		SPUserCodeServiceInstance serviceInstance = availableInstances[index];
		string affinityBucketName = assemblyGroupId.ToString();
		return new SPUserCodeActivationSiteInfo(serviceInstance, affinityBucketName);
	}

	public override SPUserCodeActivationSiteInfo GetBackupActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances, SPUserCodeServiceInstance instanceToBackup)
	{
		Verify.ArgumentNotNullTag(3224972u, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
		Verify.ArgumentNotNullTag(3224973u, ULSCat.msoulscat_WSS_UserCode, availableInstances, "availableInstances");
		Verify.ArgumentNotNullTag(3224974u, ULSCat.msoulscat_WSS_UserCode, instanceToBackup, "instanceToBackup");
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
