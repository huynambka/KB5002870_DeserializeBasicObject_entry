using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001430 RID: 5168
	[ClientCallableType]
	[SubsetCallableType]
	public enum SPVirusCheckStatus : byte
	{
		// Token: 0x0400847C RID: 33916
		Clean,
		// Token: 0x0400847D RID: 33917
		Infected,
		// Token: 0x0400847E RID: 33918
		InfectedCleanable,
		// Token: 0x0400847F RID: 33919
		Cleaned,
		// Token: 0x04008480 RID: 33920
		CleanFailed,
		// Token: 0x04008481 RID: 33921
		Deleted,
		// Token: 0x04008482 RID: 33922
		Timeout
	}
}
