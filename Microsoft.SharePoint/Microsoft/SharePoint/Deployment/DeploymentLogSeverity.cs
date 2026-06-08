using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017AB RID: 6059
	internal enum DeploymentLogSeverity
	{
		// Token: 0x04009B40 RID: 39744
		Important = -1,
		// Token: 0x04009B41 RID: 39745
		FatalError,
		// Token: 0x04009B42 RID: 39746
		Error,
		// Token: 0x04009B43 RID: 39747
		Warning = 3,
		// Token: 0x04009B44 RID: 39748
		Verbose = 7,
		// Token: 0x04009B45 RID: 39749
		ExtendedVerbose = 9,
		// Token: 0x04009B46 RID: 39750
		None,
		// Token: 0x04009B47 RID: 39751
		Progress,
		// Token: 0x04009B48 RID: 39752
		WorkItem = 15,
		// Token: 0x04009B49 RID: 39753
		Debug = 20,
		// Token: 0x04009B4A RID: 39754
		Success = 90
	}
}
