using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001801 RID: 6145
	public enum SPDeploymentStatus
	{
		// Token: 0x04009C9B RID: 40091
		Unknown,
		// Token: 0x04009C9C RID: 40092
		Started,
		// Token: 0x04009C9D RID: 40093
		InProgress,
		// Token: 0x04009C9E RID: 40094
		Compressing = 4,
		// Token: 0x04009C9F RID: 40095
		Uncompressing,
		// Token: 0x04009CA0 RID: 40096
		Completed,
		// Token: 0x04009CA1 RID: 40097
		Canceled,
		// Token: 0x04009CA2 RID: 40098
		FinalFixup = 10
	}
}
