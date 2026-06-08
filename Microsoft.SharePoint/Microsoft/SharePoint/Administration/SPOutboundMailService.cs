using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000959 RID: 2393
	[Guid("2F4307E2-69AC-4213-9C71-F12554DE7BC8")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPOutboundMailService : SPService
	{
		// Token: 0x17001C10 RID: 7184
		// (get) Token: 0x0600633F RID: 25407 RVA: 0x002EB40C File Offset: 0x002E960C
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("OutgoingEmailServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x17001C11 RID: 7185
		// (get) Token: 0x06006340 RID: 25408 RVA: 0x002EB41E File Offset: 0x002E961E
		public override string Description
		{
			get
			{
				return SPResource.GetString("OutgoingEmailServiceDescription", new object[0]);
			}
		}

		// Token: 0x17001C12 RID: 7186
		// (get) Token: 0x06006341 RID: 25409 RVA: 0x002EB430 File Offset: 0x002E9630
		public override bool SystemService
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06006342 RID: 25410 RVA: 0x002EB433 File Offset: 0x002E9633
		public SPOutboundMailService()
		{
		}

		// Token: 0x06006343 RID: 25411 RVA: 0x002EB43B File Offset: 0x002E963B
		public SPOutboundMailService(string name, SPFarm farm)
			: base(name, farm)
		{
		}
	}
}
