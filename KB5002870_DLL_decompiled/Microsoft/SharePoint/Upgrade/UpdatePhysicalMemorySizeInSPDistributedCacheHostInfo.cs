using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.7.0")]
internal class UpdatePhysicalMemorySizeInSPDistributedCacheHostInfo : SPServerAction
{
	public override string Description => "Update physical memory size in SPDistributedCacheHostInfo.";

	public override void Upgrade()
	{
		try
		{
			SPDistributedCacheClusterInfoManager sPDistributedCacheClusterInfoManager = null;
			SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = null;
			SPDistributedCacheHostInfo sPDistributedCacheHostInfo = null;
			base.Log.InfoTag(19804556u, "Getting SPDistributedCacheHostInfo service");
			sPDistributedCacheClusterInfoManager = SPDistributedCacheClusterInfoManager.Local;
			if (sPDistributedCacheClusterInfoManager != null)
			{
				sPDistributedCacheClusterInfo = sPDistributedCacheClusterInfoManager.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			}
			if (!(sPDistributedCacheClusterInfo != null))
			{
				return;
			}
			sPDistributedCacheHostInfo = sPDistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(SPServer.Local.Name.ToUpperInvariant());
			if (sPDistributedCacheHostInfo != null)
			{
				if (!SPKernel32.TotalPhysicalMemory(out var ram))
				{
					base.Log.ErrorTag(19804557u, "Cannot get physical memory size. Using default 16 GB.");
					ram = 17179869184uL;
				}
				sPDistributedCacheHostInfo.TotalPhysicalMemoryInBytes = ram;
				sPDistributedCacheHostInfo.Update();
				base.Log.InfoTag(19804558u, "Updated physical memory size in SPDistributedCacheHostInfo.");
			}
			else
			{
				base.Log.InfoTag(19804559u, "Could not find SPDistributedCacheHostInfo.");
			}
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(19804560u, "Failed updating physical memory size in SPDistributedCacheHostInfo. [Exception={0}]", ex.ToString());
		}
	}
}
