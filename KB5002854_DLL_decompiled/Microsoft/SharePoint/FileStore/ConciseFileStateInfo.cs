using System;
using Cobalt;
using Cobalt.BlobStorage;

namespace Microsoft.SharePoint.FileStore;

internal class ConciseFileStateInfo
{
	public ConciseFileInfo ConciseFileInfo { get; private set; }

	public Guid ParentId { get; private set; }

	public SPFileLevel Level { get; private set; }

	public int HistoricalVersion { get; private set; }

	public PartitionDefinition Partition { get; private set; }

	public string LeafName { get; private set; }

	public SPResourcePath DiagnosticPath { get; private set; }

	public SPResourcePath FullPath { get; private set; }

	public SPResourcePath WebRelativePath { get; private set; }

	public string ServerRelativePath { get; private set; }

	public FileType FileType => FileType.GetFromFilename(LeafName);

	public bool IsNewFile { get; private set; }

	public bool Exists => !IsNewFile;

	public HostBlobStoreIds HostBlobStoreIds { get; private set; }

	public SPFileStreamSchema StreamSchema { get; private set; }

	public HostBlobStoreSchema StoreSchema => StreamSchema.GetHostBlobStoreSchema();

	public long ContentLength { get; private set; }

	public bool IsSiteKeyEnabled { get; private set; }

	public int UserId { get; private set; }

	public SPBasePermissions? EffectivePermMask { get; private set; }

	public int ContentVersion { get; private set; }

	public ConciseFileStateInfo(ConciseFileInfo conciseFileInfo, Guid parentId, SPFileLevel level, int historicalVersion, PartitionDefinition partition, string leafName, SPResourcePath fullPath, SPResourcePath webRelativePath, string serverRelativePath, bool isNewFile, HostBlobStoreIds hostBlobStoreIds, SPFileStreamSchema streamSchema, long contentLength, bool isSiteKeyEnabled, int userId, SPBasePermissions? effectivePermMask, int contentVersion)
	{
		ConciseFileInfo = conciseFileInfo;
		ParentId = parentId;
		Partition = partition;
		Level = level;
		HistoricalVersion = historicalVersion;
		LeafName = leafName;
		FullPath = fullPath;
		WebRelativePath = webRelativePath;
		ServerRelativePath = serverRelativePath;
		IsNewFile = isNewFile;
		HostBlobStoreIds = hostBlobStoreIds;
		StreamSchema = streamSchema;
		ContentLength = contentLength;
		IsSiteKeyEnabled = isSiteKeyEnabled;
		UserId = userId;
		EffectivePermMask = effectivePermMask;
		ContentVersion = contentVersion;
		if (FullPath != null)
		{
			DiagnosticPath = FullPath;
		}
		else if (!string.IsNullOrEmpty(serverRelativePath))
		{
			DiagnosticPath = SPResourcePath.FromDecodedUrl(serverRelativePath);
		}
		else
		{
			DiagnosticPath = webRelativePath;
		}
	}

	public ConciseFileStateInfo GetUpdated(HostBlobStoreIds newHostBlobStoreIds, long? newLength, TransactionContext transactionContext)
	{
		if (Partition == PartitionDefinition.Content && transactionContext != TransactionContext.MultiSession && !newLength.HasValue)
		{
			throw new ArgumentException("Updated length must be supplied for content update");
		}
		return new ConciseFileStateInfo(ConciseFileInfo, ParentId, Level, HistoricalVersion, Partition, LeafName, FullPath, WebRelativePath, ServerRelativePath, IsNewFile, newHostBlobStoreIds, StreamSchema, newLength ?? ContentLength, IsSiteKeyEnabled, UserId, EffectivePermMask, ContentVersion);
	}
}
