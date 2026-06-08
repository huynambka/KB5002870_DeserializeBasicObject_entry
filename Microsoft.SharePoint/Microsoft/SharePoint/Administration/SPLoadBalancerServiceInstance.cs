using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000872 RID: 2162
	[Guid("B320EF2E-B1B7-4AA2-9564-33FB587987DC")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPLoadBalancerServiceInstance : SPWindowsServiceInstance
	{
		// Token: 0x060058BE RID: 22718 RVA: 0x002AC1F1 File Offset: 0x002AA3F1
		public SPLoadBalancerServiceInstance()
		{
		}

		// Token: 0x060058BF RID: 22719 RVA: 0x002AC1F9 File Offset: 0x002AA3F9
		public SPLoadBalancerServiceInstance(string name, SPServer server, SPWindowsService service)
			: base(name, server, service)
		{
		}

		// Token: 0x170018C9 RID: 6345
		// (get) Token: 0x060058C0 RID: 22720 RVA: 0x002AC204 File Offset: 0x002AA404
		public virtual string Url
		{
			get
			{
				return string.Empty;
			}
		}
	}
}
