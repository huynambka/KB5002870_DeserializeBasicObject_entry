using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F1E RID: 7966
	[SupportedServiceApplication("34E1ED51-EE5B-4d0c-ADAC-7391B7D82C43", "1.0.0.0", typeof(SPSubscriptionSettingsServiceProxy))]
	[Guid("B2C62D5D-6005-40d9-B7D5-548CE49C909A")]
	internal sealed class SPSubscriptionSettingsServiceProxy : SPIisWebServiceProxy
	{
		// Token: 0x06013C02 RID: 80898 RVA: 0x007A9985 File Offset: 0x007A7B85
		public SPSubscriptionSettingsServiceProxy()
		{
		}

		// Token: 0x06013C03 RID: 80899 RVA: 0x007A998D File Offset: 0x007A7B8D
		public SPSubscriptionSettingsServiceProxy(string name, SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06013C04 RID: 80900 RVA: 0x007A9996 File Offset: 0x007A7B96
		internal SPSubscriptionSettingsServiceProxy(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17005F5A RID: 24410
		// (get) Token: 0x06013C05 RID: 80901 RVA: 0x007A999F File Offset: 0x007A7B9F
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SubscriptionSettingsServiceProxyTypeName", new object[0]);
			}
		}
	}
}
