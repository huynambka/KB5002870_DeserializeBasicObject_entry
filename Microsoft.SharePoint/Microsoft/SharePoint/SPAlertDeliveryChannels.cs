using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016A1 RID: 5793
	[ClientCallableType(Name = "AlertDeliveryChannel", ServerTypeId = "{99ec7b5f-69cb-4637-8609-fa700f516505}")]
	[SubsetCallableType]
	public enum SPAlertDeliveryChannels
	{
		// Token: 0x040093FF RID: 37887
		Email = 1,
		// Token: 0x04009400 RID: 37888
		Sms
	}
}
