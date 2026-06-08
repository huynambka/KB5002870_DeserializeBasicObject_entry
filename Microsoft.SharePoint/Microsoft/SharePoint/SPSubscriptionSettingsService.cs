using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F18 RID: 7960
	[Guid("8C6CA55C-C577-4c56-B5FC-9B7873B0D7DF")]
	internal sealed class SPSubscriptionSettingsService : SPIisWebService
	{
		// Token: 0x06013BB5 RID: 80821 RVA: 0x007A74F6 File Offset: 0x007A56F6
		public SPSubscriptionSettingsService()
		{
		}

		// Token: 0x06013BB6 RID: 80822 RVA: 0x007A74FE File Offset: 0x007A56FE
		internal SPSubscriptionSettingsService(string name, SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17005F4C RID: 24396
		// (get) Token: 0x06013BB7 RID: 80823 RVA: 0x007A7507 File Offset: 0x007A5707
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SubscriptionSettingsServiceTypeName", new object[0]);
			}
		}

		// Token: 0x17005F4D RID: 24397
		// (get) Token: 0x06013BB8 RID: 80824 RVA: 0x007A7519 File Offset: 0x007A5719
		public override string Description
		{
			get
			{
				return SPResource.GetString("SubscriptionSettingsServiceDescription", new object[0]);
			}
		}
	}
}
