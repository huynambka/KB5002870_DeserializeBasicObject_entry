using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020015FA RID: 5626
	[SubsetCallableType]
	[ClientCallableType(Name = "UserResourceScope", ServerTypeId = "{159F28D2-02D4-4295-A365-1C9A2C65D4EC}")]
	public enum SPResourceScope
	{
		// Token: 0x04009037 RID: 36919
		Web,
		// Token: 0x04009038 RID: 36920
		List
	}
}
