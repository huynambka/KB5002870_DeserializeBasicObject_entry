using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B88 RID: 2952
	[Guid("ABE953A6-438C-4FEF-AC20-A6336BD6E493")]
	internal class SPTopologyWebServiceProxy : SPIisWebServiceProxy
	{
		// Token: 0x17002478 RID: 9336
		// (get) Token: 0x06007D56 RID: 32086 RVA: 0x00395737 File Offset: 0x00393937
		// (set) Token: 0x06007D57 RID: 32087 RVA: 0x0039573F File Offset: 0x0039393F
		public TimeSpan ExpireFailedEndPointsInterval
		{
			get
			{
				return this.m_ExpireFailedEndPointsInterval;
			}
			set
			{
				this.m_ExpireFailedEndPointsInterval = value;
			}
		}

		// Token: 0x17002479 RID: 9337
		// (get) Token: 0x06007D58 RID: 32088 RVA: 0x00395748 File Offset: 0x00393948
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("TopologyServiceProxyTypeName", new object[0]);
			}
		}

		// Token: 0x06007D59 RID: 32089 RVA: 0x0039575A File Offset: 0x0039395A
		public SPTopologyWebServiceProxy()
		{
		}

		// Token: 0x06007D5A RID: 32090 RVA: 0x00395771 File Offset: 0x00393971
		internal SPTopologyWebServiceProxy(string name, SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06007D5B RID: 32091 RVA: 0x00395789 File Offset: 0x00393989
		public override void Provision()
		{
			SPConnectedServiceApplicationAddressesRefreshJob.Register();
			base.Provision();
		}

		// Token: 0x0400466F RID: 18031
		[Persisted]
		private TimeSpan m_ExpireFailedEndPointsInterval = new TimeSpan(0, 10, 0);
	}
}
