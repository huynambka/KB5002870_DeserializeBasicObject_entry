using System;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000947 RID: 2375
	[Serializable]
	public class SPMigrationWorkItemPayload
	{
		// Token: 0x04003ADD RID: 15069
		[NonSerialized]
		public const int currentVersion = 6;

		// Token: 0x04003ADE RID: 15070
		public int version = 6;

		// Token: 0x04003ADF RID: 15071
		public string azureContainerSourceUri = string.Empty;

		// Token: 0x04003AE0 RID: 15072
		public string azureContainerManifestUri = string.Empty;

		// Token: 0x04003AE1 RID: 15073
		public string azureQueueReportUri = string.Empty;

		// Token: 0x04003AE2 RID: 15074
		public SPMigrationParameters spMigrationParameters;

		// Token: 0x04003AE3 RID: 15075
		public SPDeploymentDirection spDirection;

		// Token: 0x04003AE4 RID: 15076
		public string siteUrl = string.Empty;

		// Token: 0x04003AE5 RID: 15077
		public Guid jobId;

		// Token: 0x04003AE6 RID: 15078
		public Guid lastObjectId = Guid.Empty;

		// Token: 0x04003AE7 RID: 15079
		public string lastManifestContentMD5 = string.Empty;

		// Token: 0x04003AE8 RID: 15080
		public string lastManifestFilename = string.Empty;

		// Token: 0x04003AE9 RID: 15081
		public int totalLastObjectRetryCount;

		// Token: 0x04003AEA RID: 15082
		public int totalJobRetryCount;

		// Token: 0x04003AEB RID: 15083
		public IngestionTaskKey ingestionKey;

		// Token: 0x04003AEC RID: 15084
		public DateTime? lastProcessingHeartBeat;

		// Token: 0x04003AED RID: 15085
		public string processingMachineName = string.Empty;

		// Token: 0x04003AEE RID: 15086
		public string csomUserAgent = string.Empty;

		// Token: 0x04003AEF RID: 15087
		public string csomClientTag = string.Empty;

		// Token: 0x04003AF0 RID: 15088
		public Guid csomCorrelationId = Guid.Empty;

		// Token: 0x04003AF1 RID: 15089
		public byte[] key;

		// Token: 0x04003AF2 RID: 15090
		internal SPMigrationJobEncryptionMethod encryptionMethod;

		// Token: 0x04003AF3 RID: 15091
		public int orphanedThreads;

		// Token: 0x04003AF4 RID: 15092
		public int totalRetryForReadOnlySite;

		// Token: 0x04003AF5 RID: 15093
		public int currentLogSequenceNo;

		// Token: 0x04003AF6 RID: 15094
		public SPCopyMigrationLocation srcLocation;

		// Token: 0x04003AF7 RID: 15095
		public bool IsLargeFileImportInProgress;

		// Token: 0x04003AF8 RID: 15096
		public MigrationWorkItemStatus jobStatus;

		// Token: 0x04003AF9 RID: 15097
		public long totalExpectedBytes;
	}
}
