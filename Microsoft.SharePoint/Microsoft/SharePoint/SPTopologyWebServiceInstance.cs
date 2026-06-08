using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B87 RID: 2951
	[Guid("05A90CF5-FC5F-4f05-9368-ED9B33FFBB1E")]
	internal sealed class SPTopologyWebServiceInstance : SPIisWebServiceInstance
	{
		// Token: 0x06007D51 RID: 32081 RVA: 0x003956F2 File Offset: 0x003938F2
		public SPTopologyWebServiceInstance()
		{
		}

		// Token: 0x06007D52 RID: 32082 RVA: 0x003956FA File Offset: 0x003938FA
		internal SPTopologyWebServiceInstance(string name, SPServer server, SPTopologyWebService service)
			: base(server, service)
		{
		}

		// Token: 0x17002476 RID: 9334
		// (get) Token: 0x06007D53 RID: 32083 RVA: 0x00395704 File Offset: 0x00393904
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("TopologyServiceTypeName", new object[0]);
			}
		}

		// Token: 0x17002477 RID: 9335
		// (get) Token: 0x06007D54 RID: 32084 RVA: 0x00395716 File Offset: 0x00393916
		internal static SPTopologyWebServiceInstance Local
		{
			get
			{
				return SPServer.Local.ServiceInstances.GetValue<SPTopologyWebServiceInstance>();
			}
		}

		// Token: 0x06007D55 RID: 32085 RVA: 0x00395727 File Offset: 0x00393927
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.SingleServerFarm == serverRole || SPServerRole.Application == serverRole || SPServerRole.Search == serverRole;
		}
	}
}
