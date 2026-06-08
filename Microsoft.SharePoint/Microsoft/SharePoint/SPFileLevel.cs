using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001429 RID: 5161
	[SubsetCallableType]
	[ClientCallableType(Name = "FileLevel", ServerTypeId = "0d15651c-56c0-4c6a-8c86-555d0187e6f9")]
	public enum SPFileLevel : byte
	{
		// Token: 0x04008458 RID: 33880
		Published = 1,
		// Token: 0x04008459 RID: 33881
		Draft,
		// Token: 0x0400845A RID: 33882
		Checkout = 255
	}
}
