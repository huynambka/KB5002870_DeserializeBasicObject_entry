using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200062C RID: 1580
	[Guid("c65eb3e9-c40d-4442-a9d3-b77f1f5e4d06")]
	internal sealed class SPOnlineApplicationPrincipalManagementServiceProxy : SPServiceProxy
	{
		// Token: 0x06003EC5 RID: 16069 RVA: 0x001FE40B File Offset: 0x001FC60B
		public SPOnlineApplicationPrincipalManagementServiceProxy()
		{
		}

		// Token: 0x06003EC6 RID: 16070 RVA: 0x001FE413 File Offset: 0x001FC613
		public SPOnlineApplicationPrincipalManagementServiceProxy(string name, SPFarm farm)
			: base(name, farm)
		{
		}

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x06003EC7 RID: 16071 RVA: 0x001FE41D File Offset: 0x001FC61D
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentCulture, "SPOnlineApplicationPrincipalManagementServiceProxyTypeName", new object[0]);
			}
		}
	}
}
