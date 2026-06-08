using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000632 RID: 1586
	[Guid("b5266d43-2ac5-4994-944b-8cdfe8763663")]
	internal sealed class SPMarketplaceWebServiceProxy : SPServiceProxy
	{
		// Token: 0x06003EF8 RID: 16120 RVA: 0x001FFB45 File Offset: 0x001FDD45
		public SPMarketplaceWebServiceProxy()
		{
		}

		// Token: 0x06003EF9 RID: 16121 RVA: 0x001FFB4D File Offset: 0x001FDD4D
		public SPMarketplaceWebServiceProxy(string name, SPFarm farm)
			: base(name, farm)
		{
		}

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x06003EFA RID: 16122 RVA: 0x001FFB57 File Offset: 0x001FDD57
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentCulture, "MarketplaceWebServiceProxyTypeName", new object[0]);
			}
		}
	}
}
