using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200387C RID: 14460
	[Guid("A42CBA11-9E3D-4338-84A9-1F4B9576D919")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class BdcServiceInstance : SPIisWebServiceInstance
	{
		// Token: 0x060216FB RID: 136955 RVA: 0x00BA216E File Offset: 0x00BA036E
		public BdcServiceInstance()
		{
		}

		// Token: 0x060216FC RID: 136956 RVA: 0x00BA2176 File Offset: 0x00BA0376
		internal BdcServiceInstance(SPServer server, BdcService service)
			: base(server, service)
		{
		}

		// Token: 0x060216FD RID: 136957 RVA: 0x00BA2180 File Offset: 0x00BA0380
		internal BdcServiceInstance(string name, SPServer server, BdcService service)
			: base(server, service)
		{
			this.Name = name;
		}

		// Token: 0x1700A87D RID: 43133
		// (get) Token: 0x060216FE RID: 136958 RVA: 0x00BA2191 File Offset: 0x00BA0391
		public override string TypeName
		{
			get
			{
				return Resources.ResourceManager.GetString("ApplicationRegistry_BdcService_TypeName");
			}
		}

		// Token: 0x060216FF RID: 136959 RVA: 0x00BA21A2 File Offset: 0x00BA03A2
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.SingleServerFarm == serverRole || SPServerRole.Application == serverRole || SPServerRole.WebFrontEnd == serverRole;
		}
	}
}
