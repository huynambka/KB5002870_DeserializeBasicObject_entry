using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F33 RID: 7987
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUserCodeActivationSiteInfo
	{
		// Token: 0x17005F7A RID: 24442
		// (get) Token: 0x06013C97 RID: 81047 RVA: 0x007AD9A8 File Offset: 0x007ABBA8
		public SPUserCodeServiceInstance ServiceInstance
		{
			get
			{
				return this.serviceInstance;
			}
		}

		// Token: 0x17005F7B RID: 24443
		// (get) Token: 0x06013C98 RID: 81048 RVA: 0x007AD9B0 File Offset: 0x007ABBB0
		public string AffinityBucketName
		{
			get
			{
				return this.affinityBucketName;
			}
		}

		// Token: 0x17005F7C RID: 24444
		// (get) Token: 0x06013C99 RID: 81049 RVA: 0x007AD9B8 File Offset: 0x007ABBB8
		internal SPUserCodeServiceMapServer ServiceMapServer
		{
			get
			{
				return this.serviceMapServer;
			}
		}

		// Token: 0x06013C9A RID: 81050 RVA: 0x007AD9C0 File Offset: 0x007ABBC0
		public SPUserCodeActivationSiteInfo(SPUserCodeServiceInstance serviceInstance, string affinityBucketName)
		{
			this.serviceInstance = serviceInstance;
			this.affinityBucketName = affinityBucketName;
			this.serviceMapServer = new SPUserCodeServiceMapServer(serviceInstance);
		}

		// Token: 0x0400CF3B RID: 53051
		private SPUserCodeServiceInstance serviceInstance;

		// Token: 0x0400CF3C RID: 53052
		private string affinityBucketName;

		// Token: 0x0400CF3D RID: 53053
		private SPUserCodeServiceMapServer serviceMapServer;
	}
}
