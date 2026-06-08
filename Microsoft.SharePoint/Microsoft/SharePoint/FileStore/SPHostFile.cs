using System;
using System.Collections.Generic;
using System.IO;
using Cobalt;
using Cobalt.Base;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x0200112D RID: 4397
	internal class SPHostFile : HostFile
	{
		// Token: 0x0600B073 RID: 45171 RVA: 0x0046F740 File Offset: 0x0046D940
		public SPHostFile(SPFile spFile)
		{
			this._conciseFileInfo = ConciseFileInfo.Get(spFile);
			this._conciseFileStateInfoForContent = this._conciseFileInfo.GetConciseFileStateInfo(PartitionDefinition.Content);
			this._sqlSession = spFile.Web.Site.SqlSession;
			this._spFile = spFile;
			this._spWeb = spFile.Web;
		}

		// Token: 0x0600B074 RID: 45172 RVA: 0x0046F7A0 File Offset: 0x0046D9A0
		public SPHostFile(ConciseFileInfo conciseFileInfo, SqlSession sqlSession, SPWeb spWeb)
		{
			this._conciseFileInfo = conciseFileInfo;
			this._conciseFileStateInfoForContent = this._conciseFileInfo.GetConciseFileStateInfo(PartitionDefinition.Content);
			this._sqlSession = sqlSession;
			this._spWeb = spWeb;
			this._spFile = new SPFile(spWeb, conciseFileInfo.DocId);
		}

		// Token: 0x17003523 RID: 13603
		// (get) Token: 0x0600B075 RID: 45173 RVA: 0x0046F7F0 File Offset: 0x0046D9F0
		// (set) Token: 0x0600B076 RID: 45174 RVA: 0x0046F811 File Offset: 0x0046DA11
		private EditorsTableHelper EditorsTableHelper
		{
			get
			{
				if (this._editorsTableHelper == null)
				{
					this._editorsTableHelper = new EditorsTableHelper(this._spFile);
				}
				return this._editorsTableHelper;
			}
			set
			{
				this._editorsTableHelper = value;
			}
		}

		// Token: 0x17003524 RID: 13604
		// (get) Token: 0x0600B077 RID: 45175 RVA: 0x0046F81A File Offset: 0x0046DA1A
		// (set) Token: 0x0600B078 RID: 45176 RVA: 0x0046F83B File Offset: 0x0046DA3B
		private FileLockHelper FileLockHelper
		{
			get
			{
				if (this._fileLockHelper == null)
				{
					this._fileLockHelper = new FileLockHelper(this._spFile);
				}
				return this._fileLockHelper;
			}
			set
			{
				this._fileLockHelper = value;
			}
		}

		// Token: 0x0600B079 RID: 45177 RVA: 0x0046F844 File Offset: 0x0046DA44
		public void CommitEditorsTableUpdate(EditorsTableUpdate editorsTableUpdate)
		{
			this.EditorsTableHelper.CommitEditorsTableUpdate(editorsTableUpdate);
			this.EditorsTableHelper = null;
		}

		// Token: 0x0600B07A RID: 45178 RVA: 0x0046F859 File Offset: 0x0046DA59
		public void CommitFileLockUpdate(LockUpdate lockUpdate)
		{
			this.FileLockHelper.CommitFileLockUpdate(lockUpdate);
			this.FileLockHelper = null;
		}

		// Token: 0x0600B07B RID: 45179 RVA: 0x0046F86E File Offset: 0x0046DA6E
		public void WaitForPendingUpdatesToFinish()
		{
			if (this._cobaltStorage != null)
			{
				this._cobaltStorage.WaitForPendingUpdatesToFinish();
			}
		}

		// Token: 0x17003525 RID: 13605
		// (get) Token: 0x0600B07C RID: 45180 RVA: 0x0046F883 File Offset: 0x0046DA83
		public override ArrayGuid Id
		{
			get
			{
				return this._conciseFileInfo.DocId;
			}
		}

		// Token: 0x17003526 RID: 13606
		// (get) Token: 0x0600B07D RID: 45181 RVA: 0x0046F895 File Offset: 0x0046DA95
		public override string ResourceId
		{
			get
			{
				return SyncUtils.ResourceIdFromSPFile(this._spFile);
			}
		}

		// Token: 0x17003527 RID: 13607
		// (get) Token: 0x0600B07E RID: 45182 RVA: 0x0046F8A2 File Offset: 0x0046DAA2
		public override string Url
		{
			get
			{
				return this._spFile.FullUrl;
			}
		}

		// Token: 0x17003528 RID: 13608
		// (get) Token: 0x0600B07F RID: 45183 RVA: 0x0046F8AF File Offset: 0x0046DAAF
		public override string WebUrl
		{
			get
			{
				return SPUtility.GetFullUrl(this._spFile.Web.Site, this._spFile.Web.ServerRelativeUrl);
			}
		}

		// Token: 0x17003529 RID: 13609
		// (get) Token: 0x0600B080 RID: 45184 RVA: 0x0046F8D6 File Offset: 0x0046DAD6
		public override FileType FileType
		{
			get
			{
				return FileType.GetFromFilename(this._conciseFileStateInfoForContent.LeafName);
			}
		}

		// Token: 0x1700352A RID: 13610
		// (get) Token: 0x0600B081 RID: 45185 RVA: 0x0046F8E8 File Offset: 0x0046DAE8
		public override bool DisableCoauthoring
		{
			get
			{
				return this._spFile.Web.Site.WebApplication.DisableCoauthoring;
			}
		}

		// Token: 0x0600B082 RID: 45186 RVA: 0x0046F904 File Offset: 0x0046DB04
		public override void Rename(string newFileName, string destinationFolderResourceId, LockId? lockId, ArrayGuid? originatorId)
		{
			SPFile spFile = this._spFile;
			if (spFile.LockType != SPFile.SPLockType.None)
			{
				if (lockId == null || !lockId.Value.Equals(new LockId(spFile.LockId)))
				{
					throw new ErrorException(ErrorValue.FileAlreadyLockedOnServer, 0U);
				}
			}
			else if (lockId != null)
			{
				throw new ErrorException(ErrorValue.FileNotLockedOnServer2, 0U);
			}
			string text;
			if (!string.IsNullOrEmpty(newFileName))
			{
				if (!SPHostFile.IsValidName(newFileName))
				{
					throw new ErrorException(ErrorValue.InvalidArgument, 0U);
				}
				text = newFileName;
			}
			else
			{
				text = spFile.Name;
			}
			SPFolder spfolder;
			if (!string.IsNullOrEmpty(destinationFolderResourceId))
			{
				spfolder = SyncUtils.SPFolderFromResourceId(spFile.Web, destinationFolderResourceId);
			}
			else
			{
				spfolder = spFile.ParentFolder;
			}
			SPResourcePath spresourcePath = SPResourcePath.Concat(spfolder.Path, SPResourcePath.DirectorySeparator, SPResourcePath.FromDecodedUrl(text));
			string text2;
			spFile.MoveCopyInternal(spresourcePath, MoveUrlFlags.BypassLockCheck, true, null, (originatorId != null) ? originatorId.Value : Guid.Empty, out text2, false);
			byte[] array;
			string text3;
			string text4;
			long num;
			spFile.GenerateAndGetHash(out array, out text3, out text4, out num, false);
		}

		// Token: 0x0600B083 RID: 45187 RVA: 0x0046F9FD File Offset: 0x0046DBFD
		private static bool IsValidName(string name)
		{
			return name.IndexOfAny(Path.GetInvalidFileNameChars()) == -1;
		}

		// Token: 0x0600B084 RID: 45188 RVA: 0x0046FA0D File Offset: 0x0046DC0D
		public override void Delete(LockId? lockId)
		{
			this._spFile.Delete();
		}

		// Token: 0x1700352B RID: 13611
		// (get) Token: 0x0600B085 RID: 45189 RVA: 0x0046FA1A File Offset: 0x0046DC1A
		public override bool Exists
		{
			get
			{
				return this._spFile.Exists;
			}
		}

		// Token: 0x1700352C RID: 13612
		// (get) Token: 0x0600B086 RID: 45190 RVA: 0x0046FA27 File Offset: 0x0046DC27
		public override BlobStore MrtStore
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600B087 RID: 45191 RVA: 0x0046FA30 File Offset: 0x0046DC30
		public override void RefreshCoherentView()
		{
			base.RefreshCoherentView();
			this._fileCheckOutInfo = null;
			this._fileCheckOutInfoRetrieved = false;
			this._fileLock = null;
			this._fileLockRetrieved = false;
			this._fileLockHelper = null;
			this._editorsTableHelper = null;
			this._conciseFileInfo = ConciseFileInfo.Get(this._spFile);
		}

		// Token: 0x0600B088 RID: 45192 RVA: 0x0046FA80 File Offset: 0x0046DC80
		public override void ExecuteQuery(IEnumerable<HostFileQuery> queries)
		{
			foreach (HostFileQuery hostFileQuery in queries)
			{
				if (hostFileQuery is QueryEditorsTable)
				{
					QueryEditorsTable queryEditorsTable = hostFileQuery as QueryEditorsTable;
					if (queryEditorsTable.EditorsTable == null)
					{
						queryEditorsTable.EditorsTable = this.EditorsTableHelper.GetEditorsTable();
						queryEditorsTable.ChangeWaterline = this.EditorsTableHelper.GetChangeWaterline();
					}
				}
				else if (hostFileQuery is QueryFileLock)
				{
					QueryFileLock queryFileLock = hostFileQuery as QueryFileLock;
					if (!this._fileLockRetrieved)
					{
						this._fileLock = this.FileLockHelper.GetFileLock();
						this._fileLockRetrieved = true;
					}
					queryFileLock.FileLock = this._fileLock;
				}
				else
				{
					if (!(hostFileQuery is QueryFileCheckOutInfo))
					{
						throw new NotSupportedException();
					}
					QueryFileCheckOutInfo queryFileCheckOutInfo = hostFileQuery as QueryFileCheckOutInfo;
					if (!this._fileCheckOutInfoRetrieved)
					{
						this._fileCheckOutInfo = HostFileHelper.GetFileCheckOutInfo(this._spFile);
						this._fileCheckOutInfoRetrieved = true;
					}
					queryFileCheckOutInfo.FileCheckOutInfo = this._fileCheckOutInfo;
				}
			}
		}

		// Token: 0x0600B089 RID: 45193 RVA: 0x0046FB90 File Offset: 0x0046DD90
		public override void ExecuteQuery(IEnumerable<HostMetadataStore.Query> queries)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600B08A RID: 45194 RVA: 0x0046FB97 File Offset: 0x0046DD97
		public override HostFileUpdate CreateUpdate(FilePartitionId filePartitionId)
		{
			return new SPHostFileUpdate(this, filePartitionId, this._spFile);
		}

		// Token: 0x0600B08B RID: 45195 RVA: 0x0046FBA8 File Offset: 0x0046DDA8
		public override CobaltStorage GetCobaltStorage()
		{
			if (SPBITSSession.IsParallelFileUploadEnabled)
			{
				if (this._cobaltStorage == null)
				{
					this._cobaltStorage = new SPCobaltStorage(this._conciseFileInfo, this._sqlSession, this._spWeb, this._spFile);
				}
				return this._cobaltStorage;
			}
			return new SPCobaltStorage(this._conciseFileInfo, this._sqlSession, this._spWeb, this._spFile);
		}

		// Token: 0x0600B08C RID: 45196 RVA: 0x0046FC0B File Offset: 0x0046DE0B
		public override global::Cobalt.RequestProcessor WrapRequestProcessor(global::Cobalt.RequestProcessor requestProcessor)
		{
			return new SPRequestExaminer(requestProcessor, ConciseFileInfo.Get(this._spFile), this._spFile);
		}

		// Token: 0x04006535 RID: 25909
		private FileCheckOutInfo _fileCheckOutInfo;

		// Token: 0x04006536 RID: 25910
		private bool _fileCheckOutInfoRetrieved;

		// Token: 0x04006537 RID: 25911
		private FileLock _fileLock;

		// Token: 0x04006538 RID: 25912
		private bool _fileLockRetrieved;

		// Token: 0x04006539 RID: 25913
		private FileLockHelper _fileLockHelper;

		// Token: 0x0400653A RID: 25914
		private EditorsTableHelper _editorsTableHelper;

		// Token: 0x0400653B RID: 25915
		private ConciseFileInfo _conciseFileInfo;

		// Token: 0x0400653C RID: 25916
		private ConciseFileStateInfo _conciseFileStateInfoForContent;

		// Token: 0x0400653D RID: 25917
		private readonly SqlSession _sqlSession;

		// Token: 0x0400653E RID: 25918
		private readonly SPWeb _spWeb;

		// Token: 0x0400653F RID: 25919
		private readonly SPFile _spFile;

		// Token: 0x04006540 RID: 25920
		private SPCobaltStorage _cobaltStorage;
	}
}
