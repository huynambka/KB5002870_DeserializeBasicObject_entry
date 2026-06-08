using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200278E RID: 10126
	internal enum SqlserverGlmLockPolicy
	{
		// Token: 0x0400F95D RID: 63837
		GLMPOLICYALLDBSEGMENTS = 2,
		// Token: 0x0400F95E RID: 63838
		GLMPOLICYALLONLINEDBSEGMENTS = 4,
		// Token: 0x0400F95F RID: 63839
		GLMPOLICYINVALID = 0,
		// Token: 0x0400F960 RID: 63840
		GLMPOLICYLOCAL,
		// Token: 0x0400F961 RID: 63841
		GLMPOLICYMASTERDBSEGMENTS = 8,
		// Token: 0x0400F962 RID: 63842
		GLMPOLICYPRIMARYDBSEGMENT = 16
	}
}
