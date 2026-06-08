using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200142F RID: 5167
	[Flags]
	[SubsetCallableType]
	public enum SPCopyOperations
	{
		// Token: 0x04008478 RID: 33912
		None = 0,
		// Token: 0x04008479 RID: 33913
		Overwrite = 1,
		// Token: 0x0400847A RID: 33914
		IncludeVersions = 128
	}
}
