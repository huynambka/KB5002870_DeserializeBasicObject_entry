using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032EA RID: 13034
	[TargetSchemaVersion("16.0.7.0")]
	internal class UpdatePhysicalMemorySizeInSPDistributedCacheHostInfo : SPServerAction
	{
		// Token: 0x17009E83 RID: 40579
		// (get) Token: 0x0601EAE6 RID: 125670 RVA: 0x00A8AF91 File Offset: 0x00A89191
		public override string Description
		{
			get
			{
				return "Update physical memory size in SPDistributedCacheHostInfo.";
			}
		}

		// Token: 0x0601EAE7 RID: 125671 RVA: 0x00A8AF98 File Offset: 0x00A89198
		public override void Upgrade()
		{
			try
			{
				SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = null;
				base.Log.InfoTag(19804556U, "Getting SPDistributedCacheHostInfo service");
				SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
				if (local != null)
				{
					spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
				}
				if (spdistributedCacheClusterInfo != null)
				{
					SPDistributedCacheHostInfo spdistributedCacheHostInfo = spdistributedCacheClusterInfo.GetSPDistributedCacheHostInfo(SPServer.Local.Name.ToUpperInvariant());
					if (spdistributedCacheHostInfo != null)
					{
						ulong num;
						if (!SPKernel32.TotalPhysicalMemory(out num))
						{
							base.Log.ErrorTag(19804557U, "Cannot get physical memory size. Using default 16 GB.");
							num = 17179869184UL;
						}
						spdistributedCacheHostInfo.TotalPhysicalMemoryInBytes = num;
						spdistributedCacheHostInfo.Update();
						base.Log.InfoTag(19804558U, "Updated physical memory size in SPDistributedCacheHostInfo.");
					}
					else
					{
						base.Log.InfoTag(19804559U, "Could not find SPDistributedCacheHostInfo.");
					}
				}
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(19804560U, "Failed updating physical memory size in SPDistributedCacheHostInfo. [Exception={0}]", new object[] { ex.ToString() });
			}
		}
	}
}
