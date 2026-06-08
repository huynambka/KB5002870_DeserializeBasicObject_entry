using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001657 RID: 5719
	[ClientCallableType(Name = "CustomerKeyVaultKeyType", IsBeta = true)]
	[SubsetCallableType]
	public enum SPCustomerKeyVaultKeyType
	{
		// Token: 0x04009238 RID: 37432
		Primary,
		// Token: 0x04009239 RID: 37433
		Secondary
	}
}
