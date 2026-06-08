using System;
using Cobalt;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x020010C5 RID: 4293
	internal class ConciseFileInfoFromSPFile : ConciseFileInfo
	{
		// Token: 0x0600ACD2 RID: 44242 RVA: 0x004585BC File Offset: 0x004567BC
		public ConciseFileInfoFromSPFile(SPFile spFile)
			: base(spFile.Web.Site.SqlSession, spFile.Web.Site.ContentDatabase.Id, spFile.Web.Site.ID, spFile.UniqueIdOrNew, spFile.Web.Site.IsSiteKeyEnabled)
		{
			if (spFile.Exists)
			{
				this._level = spFile.Level;
				this._parentId = spFile.ParentId;
				this._streamSchema = spFile.StreamSchema;
				this._contentLength = spFile.Length;
				this._contentVersion = spFile.ContentVersion;
				this._contentHostBlobIds = new HostBlobStoreIds((ulong)spFile.NextBSN, (ulong)((spFile.NextBSNAllocated > 0L) ? spFile.NextBSNAllocated : spFile.NextBSN));
				this._previewHostBlobIds = new HostBlobStoreIds((ulong)spFile.PreviewNextBSN, (ulong)((spFile.NextBSNAllocated > 0L) ? spFile.PreviewNextBSNAlloc : spFile.PreviewNextBSN));
				this._durableMetadataHostBlobIds = new HostBlobStoreIds((ulong)spFile.DurableStreamMetadataNextBSN, (ulong)spFile.DurableStreamMetadataNextBSN);
			}
			else
			{
				this._contentHostBlobIds = HostBlobStoreIds.Empty;
				this._previewHostBlobIds = HostBlobStoreIds.Empty;
				this._contentVersion = -1;
				this._durableMetadataHostBlobIds = HostBlobStoreIds.Empty;
			}
			this._leafName = spFile.Name;
			this._fullPath = spFile.FullPath;
			this._webRelativePath = spFile.Path;
			this._serverRelativeUrl = spFile.ServerRelativeUrl;
			this._isNewFile = !spFile.Exists;
			this._isSiteKeyEnabled = spFile.Web.Site.IsSiteKeyEnabled;
			this._userId = spFile.Web.CurrentUser.ID;
			this._effectivePermMask = (spFile.Exists ? new SPBasePermissions?(spFile.EffectiveRawPermissions) : null);
		}

		// Token: 0x0600ACD3 RID: 44243 RVA: 0x00458784 File Offset: 0x00456984
		public override ConciseFileStateInfo GetConciseFileStateInfo(PartitionDefinition partition)
		{
			HostBlobStoreIds hostBlobStoreIds;
			if (partition == PartitionDefinition.Content)
			{
				hostBlobStoreIds = this._contentHostBlobIds;
			}
			else if (partition == PartitionDefinition.Preview)
			{
				hostBlobStoreIds = this._previewHostBlobIds;
			}
			else
			{
				if (partition != PartitionDefinition.DurableStreamMetadata)
				{
					throw new NotSupportedException("Partition not supported");
				}
				hostBlobStoreIds = this._durableMetadataHostBlobIds;
			}
			return new ConciseFileStateInfo(this, this._parentId, this._level, 0, partition, this._leafName, this._fullPath, this._webRelativePath, this._serverRelativeUrl, this._isNewFile, hostBlobStoreIds, this._streamSchema, this._contentLength, this._isSiteKeyEnabled, this._userId, this._effectivePermMask, this._contentVersion);
		}

		// Token: 0x04006345 RID: 25413
		private readonly SPFileStreamSchema _streamSchema;

		// Token: 0x04006346 RID: 25414
		private readonly long _contentLength;

		// Token: 0x04006347 RID: 25415
		private readonly HostBlobStoreIds _contentHostBlobIds;

		// Token: 0x04006348 RID: 25416
		private readonly HostBlobStoreIds _previewHostBlobIds;

		// Token: 0x04006349 RID: 25417
		private readonly HostBlobStoreIds _durableMetadataHostBlobIds;

		// Token: 0x0400634A RID: 25418
		private readonly string _leafName;

		// Token: 0x0400634B RID: 25419
		private readonly SPResourcePath _fullPath;

		// Token: 0x0400634C RID: 25420
		private readonly SPResourcePath _webRelativePath;

		// Token: 0x0400634D RID: 25421
		private readonly string _serverRelativeUrl;

		// Token: 0x0400634E RID: 25422
		private readonly bool _isNewFile;

		// Token: 0x0400634F RID: 25423
		private readonly SPFileLevel _level;

		// Token: 0x04006350 RID: 25424
		private readonly Guid _parentId;

		// Token: 0x04006351 RID: 25425
		private readonly bool _isSiteKeyEnabled;

		// Token: 0x04006352 RID: 25426
		private readonly int _userId;

		// Token: 0x04006353 RID: 25427
		private readonly SPBasePermissions? _effectivePermMask;

		// Token: 0x04006354 RID: 25428
		private readonly int _contentVersion;
	}
}
