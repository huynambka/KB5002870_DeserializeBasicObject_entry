using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001656 RID: 5718
	[SubsetCallableType]
	[ClientCallableType(Name = "CustomerKeyStatus", IsBeta = true)]
	public enum SPCustomerKeyStatus
	{
		// Token: 0x04009232 RID: 37426
		Unregistered,
		// Token: 0x04009233 RID: 37427
		Registering,
		// Token: 0x04009234 RID: 37428
		Registered,
		// Token: 0x04009235 RID: 37429
		Rolling,
		// Token: 0x04009236 RID: 37430
		Recovering
	}
}
