using System;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint.Administration;

[Serializable]
public class SPMigrationWorkItemPayload
{
	[NonSerialized]
	public const int currentVersion = 6;

	public int version = 6;

	public string azureContainerSourceUri = string.Empty;

	public string azureContainerManifestUri = string.Empty;

	public string azureQueueReportUri = string.Empty;

	public SPMigrationParameters spMigrationParameters;

	public SPDeploymentDirection spDirection;

	public string siteUrl = string.Empty;

	public Guid jobId;

	public Guid lastObjectId = Guid.Empty;

	public string lastManifestContentMD5 = string.Empty;

	public string lastManifestFilename = string.Empty;

	public int totalLastObjectRetryCount;

	public int totalJobRetryCount;

	public IngestionTaskKey ingestionKey;

	public DateTime? lastProcessingHeartBeat;

	public string processingMachineName = string.Empty;

	public string csomUserAgent = string.Empty;

	public string csomClientTag = string.Empty;

	public Guid csomCorrelationId = Guid.Empty;

	public byte[] key;

	internal SPMigrationJobEncryptionMethod encryptionMethod;

	public int orphanedThreads;

	public int totalRetryForReadOnlySite;

	public int currentLogSequenceNo;

	public SPCopyMigrationLocation srcLocation;

	public bool IsLargeFileImportInProgress;

	public MigrationWorkItemStatus jobStatus;

	public long totalExpectedBytes;
}
