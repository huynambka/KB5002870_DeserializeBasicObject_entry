using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B46 RID: 2886
	[Guid("9AAC1C77-4274-4595-9CB0-9740B73E5A70")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPIisWebServiceProxy : SPServiceProxy
	{
		// Token: 0x06007B7F RID: 31615 RVA: 0x0038BCFD File Offset: 0x00389EFD
		protected SPIisWebServiceProxy()
		{
		}

		// Token: 0x06007B80 RID: 31616 RVA: 0x0038BD05 File Offset: 0x00389F05
		protected SPIisWebServiceProxy(SPFarm farm)
			: base(SPConstants.DefaultLocalObjectName, farm)
		{
		}
	}
}
