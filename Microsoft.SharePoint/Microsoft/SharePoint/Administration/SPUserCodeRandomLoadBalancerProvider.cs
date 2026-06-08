using System;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F95 RID: 8085
	[Guid("6F19FE8E-B5D0-498c-866B-15E02F6F4B03")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUserCodeRandomLoadBalancerProvider : SPUserCodeLoadBalancerProvider
	{
		// Token: 0x06013F0C RID: 81676 RVA: 0x007B7D2C File Offset: 0x007B5F2C
		public SPUserCodeRandomLoadBalancerProvider()
		{
		}

		// Token: 0x06013F0D RID: 81677 RVA: 0x007B7D3F File Offset: 0x007B5F3F
		public SPUserCodeRandomLoadBalancerProvider(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x1700603F RID: 24639
		// (get) Token: 0x06013F0E RID: 81678 RVA: 0x007B7D54 File Offset: 0x007B5F54
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("UserCodeRandomLoadBalancerProviderTypeName", new object[0]);
			}
		}

		// Token: 0x06013F0F RID: 81679 RVA: 0x007B7D68 File Offset: 0x007B5F68
		public override SPUserCodeActivationSiteInfo GetActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances)
		{
			Verify.ArgumentNotNullTag(1717908855U, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
			Verify.ArgumentNotNullTag(1717908856U, ULSCat.msoulscat_WSS_UserCode, availableInstances, "availableInstances");
			if (availableInstances.Count <= 0)
			{
				return null;
			}
			int num = this.random.Next(availableInstances.Count - 1);
			SPUserCodeServiceInstance spuserCodeServiceInstance = availableInstances[num];
			string text = assemblyGroupId.ToString();
			return new SPUserCodeActivationSiteInfo(spuserCodeServiceInstance, text);
		}

		// Token: 0x06013F10 RID: 81680 RVA: 0x007B7DD8 File Offset: 0x007B5FD8
		public override SPUserCodeActivationSiteInfo GetBackupActivationSite(SPUserCodeAssemblyGroupId assemblyGroupId, Guid siteCollectionId, ReadOnlyCollection<SPUserCodeServiceInstance> availableInstances, SPUserCodeServiceInstance instanceToBackup)
		{
			Verify.ArgumentNotNullTag(3224972U, ULSCat.msoulscat_WSS_UserCode, assemblyGroupId, "assemblyGroupId");
			Verify.ArgumentNotNullTag(3224973U, ULSCat.msoulscat_WSS_UserCode, availableInstances, "availableInstances");
			Verify.ArgumentNotNullTag(3224974U, ULSCat.msoulscat_WSS_UserCode, instanceToBackup, "instanceToBackup");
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

		// Token: 0x0400D129 RID: 53545
		private Random random = new Random();
	}
}
