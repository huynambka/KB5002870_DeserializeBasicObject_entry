using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200142D RID: 5165
	[ClientCallableType(Name = "CustomizedPageStatus")]
	[SubsetCallableType]
	[Flags]
	public enum SPCustomizedPageStatus
	{
		// Token: 0x0400846F RID: 33903
		None = 0,
		// Token: 0x04008470 RID: 33904
		Uncustomized = 1,
		// Token: 0x04008471 RID: 33905
		Customized = 2
	}
}
