using System;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F94 RID: 8084
	[Guid("E1160DE9-E4DD-429f-9AD6-0EF48BDCF917")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUserCodePopularityLoadBalancerProvider : SPUserCodeLoadBalancerProvider
	{
		// Token: 0x06013F03 RID: 81667 RVA: 0x007B7AE9 File Offset: 0x007B5CE9
		public SPUserCodePopularityLoadBalancerProvider()
		{
			this.UsageMap = new PopularityUsageMap(this.historyCount);
		}

		// Token: 0x06013F04 RID: 81668 RVA: 0x007B7B18 File Offset: 0x007B5D18
		public SPUserCodePopularityLoadBalancerProvider(string name, SPPersistedObject parent)
			: base(name, parent)
		{
			this.UsageMap = new PopularityUsageMap(this.historyCount);
		}

		// Token: 0x1700603C RID: 24636
		// (get) Token: 0x06013F05 RID: 81669 RVA: 0x007B7B49 File Offset: 0x007B5D49
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("UserCodePopularityLoadBalancerProviderTypeName", new object[0]);
			}
		}

		// Token: 0x1700603D RID: 24637
		// (get) Token: 0x06013F06 RID: 81670 RVA: 0x007B7B5B File Offset: 0x007B5D5B
		// (set) Token: 0x06013F07 RID: 81671 RVA: 0x007B7B63 File Offset: 0x007B5D63
		public int HistoryCount
		{
			get
			{
				return this.historyCount;
			}
			set
			{
				this.historyCount = value;
				this.UsageMap = new PopularityUsageMap(this.historyCount);
			}
		}

		// Token: 0x1700603E RID: 24638
		// (get) Token: 0x06013F08 RID: 81672 RVA: 0x007B7B7D File Offset: 0x007B5D7D
		// (set) Token: 0x06013F09 RID: 81673 RVA: 0x007B7B88 File Offset: 0x007B5D88
		internal IUsageMap UsageMap
		{
			get
			{
				return this.usageMap;
			}
			set
			{
				lock (this.lockObject)
				{
					this.usageMap = value;
				}
			}
		}

		// Token: 0x06013F0A RID: 81674 RVA: 0x007B7BCC File Offset: 0x007B5DCC
		public override SPUserCodeActivationSiteInfo GetActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances)
		{
			Verify.ArgumentNotNullTag(1717908847U, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
			Verify.ArgumentNotNullTag(1717908848U, ULSCat.msoulscat_WSS_UserCode, availableInstances, "availableInstances");
			if (availableInstances.Count <= 0)
			{
				return null;
			}
			string text = assemblyGroupId.ToString();
			SPUserCodeServiceInstance spuserCodeServiceInstance = null;
			string text2 = assemblyGroupId.ToString();
			lock (this.lockObject)
			{
				this.usageMap.Add(text);
				int num = this.usageMap.ChooseItem(text, availableInstances.Count);
				spuserCodeServiceInstance = availableInstances[num];
			}
			return new SPUserCodeActivationSiteInfo(spuserCodeServiceInstance, text2);
		}

		// Token: 0x06013F0B RID: 81675 RVA: 0x007B7C84 File Offset: 0x007B5E84
		public override SPUserCodeActivationSiteInfo GetBackupActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances, SPUserCodeServiceInstance instanceToBackup)
		{
			Verify.ArgumentNotNullTag(3224969U, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
			Verify.ArgumentNotNullTag(3224970U, ULSCat.msoulscat_WSS_UserCode, availableInstances, "availableInstances");
			Verify.ArgumentNotNullTag(3224971U, ULSCat.msoulscat_WSS_UserCode, instanceToBackup, "instanceToBackup");
			int count = availableInstances.Count;
			if (count <= 0)
			{
				return null;
			}
			int i = 0;
			while (i < count)
			{
				if (object.ReferenceEquals(instanceToBackup, availableInstances[i]))
				{
					if (count == 1)
					{
						return null;
					}
					int num = (i + 1) % count;
					SPUserCodeServiceInstance spuserCodeServiceInstance = availableInstances[num];
					string text = assemblyGroupId.ToString();
					return new SPUserCodeActivationSiteInfo(spuserCodeServiceInstance, text);
				}
				else
				{
					i++;
				}
			}
			return this.GetActivationSite(assemblyGroupId, siteCollectionId, availableInstances);
		}

		// Token: 0x0400D126 RID: 53542
		private IUsageMap usageMap;

		// Token: 0x0400D127 RID: 53543
		[Persisted]
		private int historyCount = 10000;

		// Token: 0x0400D128 RID: 53544
		private object lockObject = new object();
	}
}
