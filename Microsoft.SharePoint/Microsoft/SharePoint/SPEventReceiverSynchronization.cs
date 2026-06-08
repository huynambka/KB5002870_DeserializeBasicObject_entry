using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001363 RID: 4963
	[SubsetCallableType]
	[ClientCallableType(Name = "EventReceiverSynchronization")]
	public enum SPEventReceiverSynchronization
	{
		// Token: 0x04007FF3 RID: 32755
		[ClientCallable(Name = "DefaultSynchronization")]
		Default,
		// Token: 0x04007FF4 RID: 32756
		Synchronous,
		// Token: 0x04007FF5 RID: 32757
		Asynchronous
	}
}
