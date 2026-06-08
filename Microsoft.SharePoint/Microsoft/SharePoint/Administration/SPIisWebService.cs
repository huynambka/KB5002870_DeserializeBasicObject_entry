using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B32 RID: 2866
	[Guid("F36F7F8B-5E93-4F79-8E08-29FDEC543E3A")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPIisWebService : SPService
	{
		// Token: 0x06007A90 RID: 31376 RVA: 0x00387BC0 File Offset: 0x00385DC0
		protected SPIisWebService()
		{
		}

		// Token: 0x06007A91 RID: 31377 RVA: 0x00387BC8 File Offset: 0x00385DC8
		protected SPIisWebService(SPFarm farm)
			: base(SPConstants.DefaultLocalObjectName, farm)
		{
		}

		// Token: 0x170023A9 RID: 9129
		// (get) Token: 0x06007A92 RID: 31378 RVA: 0x00387BD6 File Offset: 0x00385DD6
		internal SPIisWebServiceSettings Settings
		{
			get
			{
				return SPIisWebServiceSettings.GetOrCreateDefault(base.Farm);
			}
		}

		// Token: 0x06007A93 RID: 31379 RVA: 0x00387BE3 File Offset: 0x00385DE3
		protected SPIisWebServiceApplicationPool EnsureApplicationPool(string name)
		{
			return SPIisWebServiceApplicationPool.Ensure(base.Farm, name);
		}

		// Token: 0x06007A94 RID: 31380 RVA: 0x00387BF1 File Offset: 0x00385DF1
		public override void Update()
		{
			SPIisWebServiceSettings.EnsureDefault(base.Farm);
			base.Update();
		}
	}
}
