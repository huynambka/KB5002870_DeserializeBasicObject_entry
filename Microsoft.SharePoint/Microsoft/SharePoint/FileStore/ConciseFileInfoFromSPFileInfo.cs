using System;
using System.IO;
using Cobalt;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x020010C6 RID: 4294
	internal class ConciseFileInfoFromSPFileInfo : ConciseFileInfo
	{
		// Token: 0x0600ACD4 RID: 44244 RVA: 0x00458828 File Offset: 0x00456A28
		public ConciseFileInfoFromSPFileInfo(SqlSession sqlSession, ref SPFileInfo fileInfo)
			: base(sqlSession, fileInfo.databaseId, fileInfo.siteId, fileInfo.docId, SPUtility.GetBoolFromVariantBool(fileInfo.siteHasSiteKeyEnabled))
		{
			this._streamSchema = (SPFileStreamSchema)fileInfo.streamSchema;
			this._contentLength = fileInfo.oldStreamLen;
			this._contentHostBlobIds = new HostBlobStoreIds((ulong)fileInfo.nextBSN, (ulong)((fileInfo.nextBSNAllocated > 0L) ? fileInfo.nextBSNAllocated : fileInfo.nextBSN));
			this._serverRelativeUrl = fileInfo.serverRelUrl;
			this._isNewFile = fileInfo.fileExists <= 0;
			this._level = (SPFileLevel)fileInfo.level;
			this._historicalVersion = fileInfo.histVersion;
			this._parentId = fileInfo.parentId;
			this._siteHasSiteKeyEnabled = fileInfo.siteHasSiteKeyEnabled > 0;
			this._userId = fileInfo.userId;
			this._contentVersion = fileInfo.contentVer;
		}

		// Token: 0x0600ACD5 RID: 44245 RVA: 0x00458904 File Offset: 0x00456B04
		public override ConciseFileStateInfo GetConciseFileStateInfo(PartitionDefinition partition)
		{
			if (partition != PartitionDefinition.Content)
			{
				throw new NotSupportedException("Partition not supported");
			}
			return new ConciseFileStateInfo(this, this._parentId, this._level, this._historicalVersion, partition, Path.GetFileName(this._serverRelativeUrl), null, null, this._serverRelativeUrl, this._isNewFile, this._contentHostBlobIds, this._streamSchema, this._contentLength, this._siteHasSiteKeyEnabled, this._userId, null, this._contentVersion);
		}

		// Token: 0x04006355 RID: 25429
		private readonly SPFileStreamSchema _streamSchema;

		// Token: 0x04006356 RID: 25430
		private readonly long _contentLength;

		// Token: 0x04006357 RID: 25431
		private readonly HostBlobStoreIds _contentHostBlobIds;

		// Token: 0x04006358 RID: 25432
		private readonly string _serverRelativeUrl;

		// Token: 0x04006359 RID: 25433
		private readonly bool _isNewFile;

		// Token: 0x0400635A RID: 25434
		private readonly SPFileLevel _level;

		// Token: 0x0400635B RID: 25435
		private readonly int _historicalVersion;

		// Token: 0x0400635C RID: 25436
		private readonly Guid _parentId;

		// Token: 0x0400635D RID: 25437
		private readonly bool _siteHasSiteKeyEnabled;

		// Token: 0x0400635E RID: 25438
		private readonly int _userId;

		// Token: 0x0400635F RID: 25439
		private readonly int _contentVersion;
	}
}
