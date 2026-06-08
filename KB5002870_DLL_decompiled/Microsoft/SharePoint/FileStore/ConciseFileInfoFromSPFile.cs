using System;
using Cobalt;

namespace Microsoft.SharePoint.FileStore;

internal class ConciseFileInfoFromSPFile : ConciseFileInfo
{
	private readonly SPFileStreamSchema _streamSchema;

	private readonly long _contentLength;

	private readonly HostBlobStoreIds _contentHostBlobIds;

	private readonly HostBlobStoreIds _previewHostBlobIds;

	private readonly HostBlobStoreIds _durableMetadataHostBlobIds;

	private readonly string _leafName;

	private readonly SPResourcePath _fullPath;

	private readonly SPResourcePath _webRelativePath;

	private readonly string _serverRelativeUrl;

	private readonly bool _isNewFile;

	private readonly SPFileLevel _level;

	private readonly Guid _parentId;

	private readonly bool _isSiteKeyEnabled;

	private readonly int _userId;

	private readonly SPBasePermissions? _effectivePermMask;

	private readonly int _contentVersion;

	public ConciseFileInfoFromSPFile(SPFile spFile)
		: base(spFile.Web.Site.SqlSession, spFile.Web.Site.ContentDatabase.Id, spFile.Web.Site.ID, spFile.UniqueIdOrNew, spFile.Web.Site.IsSiteKeyEnabled)
	{
		if (spFile.Exists)
		{
			_level = spFile.Level;
			_parentId = spFile.ParentId;
			_streamSchema = spFile.StreamSchema;
			_contentLength = spFile.Length;
			_contentVersion = spFile.ContentVersion;
			_contentHostBlobIds = new HostBlobStoreIds((ulong)spFile.NextBSN, (ulong)((spFile.NextBSNAllocated > 0) ? spFile.NextBSNAllocated : spFile.NextBSN));
			_previewHostBlobIds = new HostBlobStoreIds((ulong)spFile.PreviewNextBSN, (ulong)((spFile.NextBSNAllocated > 0) ? spFile.PreviewNextBSNAlloc : spFile.PreviewNextBSN));
			_durableMetadataHostBlobIds = new HostBlobStoreIds((ulong)spFile.DurableStreamMetadataNextBSN, (ulong)spFile.DurableStreamMetadataNextBSN);
		}
		else
		{
			_contentHostBlobIds = HostBlobStoreIds.Empty;
			_previewHostBlobIds = HostBlobStoreIds.Empty;
			_contentVersion = -1;
			_durableMetadataHostBlobIds = HostBlobStoreIds.Empty;
		}
		_leafName = spFile.Name;
		_fullPath = spFile.FullPath;
		_webRelativePath = spFile.Path;
		_serverRelativeUrl = spFile.ServerRelativeUrl;
		_isNewFile = !spFile.Exists;
		_isSiteKeyEnabled = spFile.Web.Site.IsSiteKeyEnabled;
		_userId = spFile.Web.CurrentUser.ID;
		_effectivePermMask = (spFile.Exists ? new SPBasePermissions?(spFile.EffectiveRawPermissions) : ((SPBasePermissions?)null));
	}

	public override ConciseFileStateInfo GetConciseFileStateInfo(PartitionDefinition partition)
	{
		HostBlobStoreIds hostBlobStoreIds;
		if (partition == PartitionDefinition.Content)
		{
			hostBlobStoreIds = _contentHostBlobIds;
		}
		else if (partition == PartitionDefinition.Preview)
		{
			hostBlobStoreIds = _previewHostBlobIds;
		}
		else
		{
			if (partition != PartitionDefinition.DurableStreamMetadata)
			{
				throw new NotSupportedException("Partition not supported");
			}
			hostBlobStoreIds = _durableMetadataHostBlobIds;
		}
		return new ConciseFileStateInfo(this, _parentId, _level, 0, partition, _leafName, _fullPath, _webRelativePath, _serverRelativeUrl, _isNewFile, hostBlobStoreIds, _streamSchema, _contentLength, _isSiteKeyEnabled, _userId, _effectivePermMask, _contentVersion);
	}
}
