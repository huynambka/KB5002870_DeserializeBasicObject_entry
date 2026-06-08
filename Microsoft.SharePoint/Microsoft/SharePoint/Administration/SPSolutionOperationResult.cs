using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009FE RID: 2558
	public enum SPSolutionOperationResult
	{
		// Token: 0x04003F2A RID: 16170
		NoOperationPerformed,
		// Token: 0x04003F2B RID: 16171
		RetractionSucceeded,
		// Token: 0x04003F2C RID: 16172
		DeploymentSucceeded,
		// Token: 0x04003F2D RID: 16173
		RetractionWarningsOccurred,
		// Token: 0x04003F2E RID: 16174
		DeploymentWarningsOccurred,
		// Token: 0x04003F2F RID: 16175
		DeploymentFailedCabExtraction,
		// Token: 0x04003F30 RID: 16176
		DeploymentSolutionValidationFailed,
		// Token: 0x04003F31 RID: 16177
		DeploymentFailedFileCopy,
		// Token: 0x04003F32 RID: 16178
		DeploymentFailedFeatureInstall,
		// Token: 0x04003F33 RID: 16179
		RetractionFailedCouldNotRemoveFile,
		// Token: 0x04003F34 RID: 16180
		RetractionFailedCouldNotRemoveFeature,
		// Token: 0x04003F35 RID: 16181
		DeploymentFailedCallout
	}
}
