using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using AbsBlobStore;
using Cobalt;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.StreamStorage;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x02001129 RID: 4393
	internal class SPFileStreamReaderWriter : Microsoft.SharePoint.CoordinatedStreamBuffer.ISPFileStreamManager, ISPFileStreamReader, ISPFileStreamReaderInterop, ISPFileStreamWriter, ISPFileStreamWriterInterop, IDisposable, Microsoft.SharePoint.CoordinatedStreamBuffer.IClose
	{
		// Token: 0x0600B048 RID: 45128 RVA: 0x0046E924 File Offset: 0x0046CB24
		public SPFileStreamReaderWriter(ConciseFileStateInfo conciseFileStateInfo, SqlSession sqlSession, WriteBufferedCobaltStorageOnHostBlobStore candidateChanges)
		{
			if (conciseFileStateInfo == null)
			{
				throw new ArgumentNullException("conciseFileStateInfo");
			}
			if (sqlSession == null)
			{
				throw new ArgumentNullException("sqlSession");
			}
			if (candidateChanges == null)
			{
				throw new ArgumentNullException("candidateChanges");
			}
			if (conciseFileStateInfo.ConciseFileInfo.DocId != candidateChanges.HostBlobStorePreChanges.UniqueId)
			{
				throw new ArgumentException("DocId in ConciseFileInfo must match id of host blob store");
			}
			if (conciseFileStateInfo.ConciseFileInfo.DocId != candidateChanges.UniqueId)
			{
				throw new ArgumentException("DocId in ConciseFileInfo must match id of cobalt storage");
			}
			this._conciseFileStateInfo = conciseFileStateInfo;
			this._sqlSession = sqlSession;
			this._input = null;
			this._output = new SPFileStreamReaderWriter.BufferedCobaltStorageAndUpdateTransaction(candidateChanges);
			this._status = SPFileStreamReaderWriter.Status.FileMode;
		}

		// Token: 0x0600B049 RID: 45129 RVA: 0x0046E9D4 File Offset: 0x0046CBD4
		public SPFileStreamReaderWriter(Guid contentDatabaseId, FilePartitionId partitionId)
		{
			if (partitionId != FilePartitionId.Content)
			{
				throw new ArgumentException("Only the content partition is supported");
			}
			this._status = SPFileStreamReaderWriter.Status.NoFileMode;
		}

		// Token: 0x0600B04A RID: 45130 RVA: 0x0046E9FB File Offset: 0x0046CBFB
		public void SetUserAgent(string userAgent)
		{
		}

		// Token: 0x0600B04B RID: 45131 RVA: 0x0046E9FD File Offset: 0x0046CBFD
		public Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes GetStreamDataForRead()
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			if (this._input == null)
			{
				return null;
			}
			return new LockBytesFromBytes(this._input.Bytes);
		}

		// Token: 0x0600B04C RID: 45132 RVA: 0x0046EA64 File Offset: 0x0046CC64
		public void SetInputLockBytesForRead(ref SPFileInfo fileInfo, SqlSession session, PrefetchResult prefetchResult, IEnumerable<SeedBlob> seedBlobs)
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			if (this._status != SPFileStreamReaderWriter.Status.NoFileMode)
			{
				throw new InvalidOperationException();
			}
			this._conciseFileStateInfo = ConciseFileInfo.Get(session, ref fileInfo).GetConciseFileStateInfo(PartitionDefinition.Content);
			this._sqlSession = session;
			BlobTagExcludeFilter? blobTagExcludeFilter = null;
			switch (prefetchResult)
			{
			case PrefetchResult.None:
				goto IL_007D;
			case PrefetchResult.HasAllPrefetchBlobs:
				blobTagExcludeFilter = new BlobTagExcludeFilter?(BlobTagExcludeFilter.ExcludeLeafOrOdbData);
				goto IL_007D;
			case PrefetchResult.HasFullStore:
				blobTagExcludeFilter = new BlobTagExcludeFilter?(BlobTagExcludeFilter.None);
				goto IL_007D;
			}
			throw new NotSupportedException("Not supported prefetching configuration.");
			IL_007D:
			HostBlobStore hostBlobStore;
			if (blobTagExcludeFilter != null)
			{
				HostBlobStoreSchema hostBlobStoreSchema = ((SPFileStreamSchema)fileInfo.streamSchema).GetHostBlobStoreSchema();
				HostBlobStore.Blob[] array = seedBlobs.Select<SeedBlob, HostBlobStore.Blob>((SeedBlob x) => new HostBlobStore.Blob((ulong)x.HostBlobId, (ulong)x.Bsn, x.Data, BlobChangeFrequency.Unknown, IntegrationUtils.ConvertSPFileStreamTypeToBlobTag(x.Type, hostBlobStoreSchema), BlobCommitType.CommittedBlob)).ToArray<HostBlobStore.Blob>();
				HostBlobStorePreSeeded hostBlobStorePreSeeded = new HostBlobStorePreSeeded(new SPHostBlobStoreNew(this._conciseFileStateInfo));
				hostBlobStorePreSeeded.Seed(array, blobTagExcludeFilter.Value, 0UL, array.Select<HostBlobStore.Blob, ulong>((HostBlobStore.Blob x) => x.Bsn).Max<ulong>());
				hostBlobStore = hostBlobStorePreSeeded;
			}
			else
			{
				hostBlobStore = new SPHostBlobStoreNew(this._conciseFileStateInfo);
			}
			this._input = new SPFileStreamReaderWriter.BufferedCobaltStorageAndUpdateTransaction(WriteBufferedCobaltStorageOnHostBlobStore.Create(ScopePath.Content, hostBlobStore));
			this._output = null;
			this._status = SPFileStreamReaderWriter.Status.FileMode;
		}

		// Token: 0x1700351F RID: 13599
		// (get) Token: 0x0600B04D RID: 45133 RVA: 0x0046EBAA File Offset: 0x0046CDAA
		// (set) Token: 0x0600B04E RID: 45134 RVA: 0x0046EBB2 File Offset: 0x0046CDB2
		public SPMonitoredScope ScopeForInput { get; private set; }

		// Token: 0x0600B04F RID: 45135 RVA: 0x0046EBBB File Offset: 0x0046CDBB
		public Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes GetInputStream()
		{
			return this.GetStreamDataForRead();
		}

		// Token: 0x0600B050 RID: 45136 RVA: 0x0046EBC4 File Offset: 0x0046CDC4
		public unsafe void SetInputLockBytes(bool bCopy, byte* pbData, int cbData)
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			if (this._status != SPFileStreamReaderWriter.Status.NoFileMode)
			{
				throw new InvalidOperationException();
			}
			SPCoordinatedStreamBuffer spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateEmptyRaw((long)cbData);
			spcoordinatedStreamBuffer.FillAtOffsetFromIntPtr(0L, pbData, (uint)cbData);
			spcoordinatedStreamBuffer.SetFullFileFilled();
			this._input = new SPFileStreamReaderWriter.BufferedCobaltStorageAndUpdateTransaction(WriteBufferedCobaltStorageOnHostBlobStore.Create(ScopePath.Content, this.GetHostBlobStore()));
			this._input.SetStreamData(Atom.CreateFromStream(spcoordinatedStreamBuffer.GetStream()));
		}

		// Token: 0x0600B051 RID: 45137 RVA: 0x0046EC38 File Offset: 0x0046CE38
		public void InitializeAndClearOutputStream(long cbContentHint)
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			if (this._output == null)
			{
				this._output = new SPFileStreamReaderWriter.BufferedCobaltStorageAndUpdateTransaction(WriteBufferedCobaltStorageOnHostBlobStore.Create(ScopePath.Content, this.GetHostBlobStore()));
			}
			this._output.SetStreamData(Atom.Empty);
		}

		// Token: 0x0600B052 RID: 45138 RVA: 0x0046EC86 File Offset: 0x0046CE86
		public Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes GetOutputStream()
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			if (this._output == null)
			{
				return null;
			}
			return new LockBytesFromBytes(this._output.Bytes);
		}

		// Token: 0x0600B053 RID: 45139 RVA: 0x0046ECB0 File Offset: 0x0046CEB0
		public long GetOutputLength()
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			if (this._output == null)
			{
				throw new InvalidOperationException("No output stream");
			}
			return this._output.Length;
		}

		// Token: 0x0600B054 RID: 45140 RVA: 0x0046ECE0 File Offset: 0x0046CEE0
		public Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes SetOutputLockBytes(Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes ilbIn)
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			if (this._output == null)
			{
				throw new InvalidOperationException("No output stream");
			}
			this._output.SetStreamData(Atom.CreateFromStream(new StreamFromBytes(new BytesFromLockBytes(ilbIn), default(PositiveInt), false)));
			return this.GetOutputStream();
		}

		// Token: 0x0600B055 RID: 45141 RVA: 0x0046ED39 File Offset: 0x0046CF39
		public void TransferOutputToInput()
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			this._input = this._output;
			this._output = null;
		}

		// Token: 0x0600B056 RID: 45142 RVA: 0x0046ED5C File Offset: 0x0046CF5C
		public void StartCoherencyCheckOnInput()
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600B057 RID: 45143 RVA: 0x0046ED6C File Offset: 0x0046CF6C
		public void StartCoherencyCheckOnInputWithBitsFixUp(bool persistBITSInfo, Guid parentDocId, StorePath serverRelUrl, Guid BITSSessionId, string oldETag, string newETag, bool decrypted, bool emitV2, out string BITSInfo, out string writeValidationToken)
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			BITSInfo = null;
			writeValidationToken = null;
		}

		// Token: 0x0600B058 RID: 45144 RVA: 0x0046ED84 File Offset: 0x0046CF84
		public void RevokeInputOwnership()
		{
			this._input = null;
		}

		// Token: 0x0600B059 RID: 45145 RVA: 0x0046ED8D File Offset: 0x0046CF8D
		public void BindSqlCommand(SqlCommand cmd, SqlSession session)
		{
			this._sqlSession = session;
			this._commitOperation = new SPFileStreamReaderWriter.CommitOperation(session, cmd, this._input.GetBufferedChanges(), this._input.Length);
		}

		// Token: 0x0600B05A RID: 45146 RVA: 0x0046EDBC File Offset: 0x0046CFBC
		public void ComputeStreamsToWrite(long putDocOpt, Guid databaseId, ref SPFileInfo fileInfo, out byte newStreamSchema, out long newBSNBump, out int newNumStreams, out long totalStreamLength, out bool doFullStreamBind, IntPtr pbStreamHash, out int cbStreamHash, out bool bHashIsSame)
		{
			if (this._commitOperation == null)
			{
				throw new InvalidOperationException();
			}
			this._commitOperation.ComputeStreamsToWrite(putDocOpt, databaseId, ref fileInfo, out newStreamSchema, out newBSNBump, out newNumStreams, out totalStreamLength, out doFullStreamBind, pbStreamHash, out cbStreamHash, out bHashIsSame);
		}

		// Token: 0x0600B05B RID: 45147 RVA: 0x0046EDF5 File Offset: 0x0046CFF5
		public void BindDataChunk(bool bindFullStream, int streamOrd, long offset, int dataParamOrd, out int bytesRead)
		{
			if (this._commitOperation == null)
			{
				throw new InvalidOperationException();
			}
			this._commitOperation.BindDataChunk(bindFullStream, streamOrd, offset, dataParamOrd, out bytesRead);
		}

		// Token: 0x0600B05C RID: 45148 RVA: 0x0046EE18 File Offset: 0x0046D018
		public void GetStreamInfo(ref SPFileInfo fileInfo, IntPtr pbExternalId, int streamOrd, out long newBSN, out byte newType, out long newSize, out bool isRbs, out int cbExternalId, out Guid absId, IntPtr pbAbsInfo, out int cbAbsInfo, out bool isInAzure, out string absLocatorId)
		{
			if (this._commitOperation == null)
			{
				throw new InvalidOperationException();
			}
			this._commitOperation.GetStreamInfo(ref fileInfo, pbExternalId, streamOrd, out newBSN, out newType, out newSize, out isRbs, out cbExternalId, out absId, pbAbsInfo, out cbAbsInfo, out isInAzure, out absLocatorId);
		}

		// Token: 0x0600B05D RID: 45149 RVA: 0x0046EE55 File Offset: 0x0046D055
		public void SetStreams(int tvpParamAddBlobs, int tvpParamDelBlobs, int paramDelAllStreams, int tvpParamMoveBlobsFromContentAlloc)
		{
			if (this._commitOperation == null)
			{
				throw new InvalidOperationException();
			}
			this._commitOperation.SetStreams(tvpParamAddBlobs, tvpParamDelBlobs, paramDelAllStreams, tvpParamMoveBlobsFromContentAlloc);
			this._commitOperation = null;
			this._input = null;
		}

		// Token: 0x0600B05E RID: 45150 RVA: 0x0046EE84 File Offset: 0x0046D084
		public void BindFileInfoToInput(ref SPFileInfo pfileInfo)
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			this._conciseFileStateInfo = ConciseFileInfo.Get(this._sqlSession, ref pfileInfo).GetConciseFileStateInfo(PartitionDefinition.Content);
			SPHostBlobStoreNew sphostBlobStoreNew = new SPHostBlobStoreNew(this._conciseFileStateInfo);
			this._input = new SPFileStreamReaderWriter.BufferedCobaltStorageAndUpdateTransaction(WriteBufferedCobaltStorageOnHostBlobStore.Create(ScopePath.Content, sphostBlobStoreNew));
			this._output = null;
		}

		// Token: 0x0600B05F RID: 45151 RVA: 0x0046EEE4 File Offset: 0x0046D0E4
		public void GenerateStreamHashFromInput(IntPtr pbStreamHash, out int cbStreamHash)
		{
			cbStreamHash = 0;
		}

		// Token: 0x0600B060 RID: 45152 RVA: 0x0046EEE9 File Offset: 0x0046D0E9
		public void Dispose()
		{
			this._status = SPFileStreamReaderWriter.Status.Disposed;
			this._conciseFileStateInfo = null;
			this._sqlSession = null;
			this._input = null;
			this._output = null;
			this._commitOperation = null;
		}

		// Token: 0x0600B061 RID: 45153 RVA: 0x0046EF15 File Offset: 0x0046D115
		public void Close()
		{
			this._status = SPFileStreamReaderWriter.Status.Closed;
		}

		// Token: 0x0600B062 RID: 45154 RVA: 0x0046EF1E File Offset: 0x0046D11E
		private HostBlobStore GetHostBlobStore()
		{
			if (this._status == SPFileStreamReaderWriter.Status.FileMode)
			{
				return new SPHostBlobStoreNew(this._conciseFileStateInfo);
			}
			if (this._status == SPFileStreamReaderWriter.Status.NoFileMode)
			{
				return HostBlobStoreEmpty.Create(Guid.Empty, new HostBlobStoreIds(100UL));
			}
			throw new InvalidOperationException();
		}

		// Token: 0x17003520 RID: 13600
		// (get) Token: 0x0600B063 RID: 45155 RVA: 0x0046EF5A File Offset: 0x0046D15A
		public bool IsActive
		{
			get
			{
				return this._status == SPFileStreamReaderWriter.Status.FileMode || this._status == SPFileStreamReaderWriter.Status.NoFileMode;
			}
		}

		// Token: 0x0400651D RID: 25885
		private SPFileStreamReaderWriter.Status _status;

		// Token: 0x0400651E RID: 25886
		private ConciseFileStateInfo _conciseFileStateInfo;

		// Token: 0x0400651F RID: 25887
		private SqlSession _sqlSession;

		// Token: 0x04006520 RID: 25888
		private SPFileStreamReaderWriter.BufferedCobaltStorageAndUpdateTransaction _input;

		// Token: 0x04006521 RID: 25889
		private SPFileStreamReaderWriter.BufferedCobaltStorageAndUpdateTransaction _output;

		// Token: 0x04006522 RID: 25890
		private SPFileStreamReaderWriter.CommitOperation _commitOperation;

		// Token: 0x0200112A RID: 4394
		private class CommitOperation
		{
			// Token: 0x0600B065 RID: 45157 RVA: 0x0046EF70 File Offset: 0x0046D170
			public CommitOperation(SqlSession session, SqlCommand cmd, HostBlobStoreUpdateState hostBlobStoreUpdateState, long updatedFileLength)
			{
				this._session = session;
				this._sqlCommand = cmd;
				this._hostBlobStoreUpdateState = hostBlobStoreUpdateState;
				this._updatedFileLength = updatedFileLength;
				this._orderedBlobList = hostBlobStoreUpdateState.UpdatedBlobs.Keys.ToList<ulong>();
			}

			// Token: 0x0600B066 RID: 45158 RVA: 0x0046EFF4 File Offset: 0x0046D1F4
			private void WriteToAzure(Guid siteId, bool siteHasSiteKeyEnabled)
			{
				try
				{
					Dictionary<ulong, AbsBlobInfo> dictionary = this._hostBlobStoreUpdateState.UpdatedBlobs.Values.ToDictionary<HostBlobStore.Blob, ulong, AbsBlobInfo>((HostBlobStore.Blob blob) => blob.HostBlobId, (HostBlobStore.Blob blob) => AbsBlobInfo.ForWrite(new StreamFromBytes(blob.Data, default(PositiveInt), false)));
					SPFileStreamStore.WriteToAzure(siteId, dictionary.Values.ToList<AbsBlobInfo>(), siteHasSiteKeyEnabled);
					this._blobsWrittenToAzure = new Dictionary<ulong, AbsBlobInfo>();
					foreach (KeyValuePair<ulong, AbsBlobInfo> keyValuePair in dictionary.Where<KeyValuePair<ulong, AbsBlobInfo>>((KeyValuePair<ulong, AbsBlobInfo> kvp) => kvp.Value.Result.ErrorCode == ErrorCodes.Nil))
					{
						this._blobsWrittenToAzure.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22812362U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Failed to write content partition blobs to Azure. {0}", new object[] { ex });
				}
			}

			// Token: 0x0600B067 RID: 45159 RVA: 0x0046F114 File Offset: 0x0046D314
			public void ComputeStreamsToWrite(long putDocOpt, Guid databaseId, ref SPFileInfo fileInfo, out byte newStreamSchema, out long newBSNBump, out int newNumStreams, out long totalStreamLength, out bool doFullStreamBind, IntPtr pbStreamHash, out int cbStreamHash, out bool bHashIsSame)
			{
				SPFileStreamSchema spfileStreamSchema = IntegrationUtils.ConvertToSPSchema(CobaltFilePartition.Schema.ShreddedCobalt, SPFileStreamSchema.FileSchemaNoStream, HostBlobStoreSchema.RtmTagging);
				newStreamSchema = (byte)spfileStreamSchema;
				totalStreamLength = this._updatedFileLength;
				newBSNBump = (long)(this._hostBlobStoreUpdateState.IdAllocator.FinishingStoreBsn - this._hostBlobStoreUpdateState.IdAllocator.StartingStoreBsn);
				newNumStreams = this._orderedBlobList.Count;
				if (pbStreamHash != IntPtr.Zero)
				{
					cbStreamHash = -1;
					bHashIsSame = false;
				}
				else
				{
					cbStreamHash = -1;
					bHashIsSame = false;
				}
				doFullStreamBind = false;
				if (SPFarm.Local != null)
				{
					SPDatabase spdatabase = (SPDatabase)SPFarm.Local.GetObject(databaseId);
					if (spdatabase != null && spdatabase.IsSqlAzure)
					{
						doFullStreamBind = true;
					}
				}
			}

			// Token: 0x0600B068 RID: 45160 RVA: 0x0046F1C0 File Offset: 0x0046D3C0
			public void BindDataChunk(bool bindFullStream, int streamOrd, long offset, int dataParamOrd, out int bytesRead)
			{
				SqlParameter sqlParameter = this._sqlCommand.Parameters[dataParamOrd];
				SqlParameter sqlParameter2 = this._sqlCommand.Parameters[dataParamOrd + 1];
				SqlParameter sqlParameter3 = this._sqlCommand.Parameters[dataParamOrd + 2];
				HostBlobStore.Blob blob = this._hostBlobStoreUpdateState.UpdatedBlobs[this._orderedBlobList[streamOrd]];
				if (bindFullStream && offset == 0L)
				{
					Stream stream = new StreamFromBytes(blob.Data, default(PositiveInt), false);
					bytesRead = (int)stream.Length;
					sqlParameter.Value = stream;
					sqlParameter.Size = ((stream.Length < 8000L) ? ((int)stream.Length) : (-1));
					sqlParameter3.Value = 0;
					sqlParameter2.Value = (long)bytesRead;
					return;
				}
				byte[] array = new byte[64320];
				bytesRead = blob.Data.ReadIfPossible(offset, array, 0, array.Length);
				Array.Resize<byte>(ref array, bytesRead);
				sqlParameter.Value = array;
				sqlParameter.Size = -1;
				sqlParameter3.Value = offset;
				sqlParameter2.Value = (long)bytesRead;
			}

			// Token: 0x0600B069 RID: 45161 RVA: 0x0046F2EC File Offset: 0x0046D4EC
			public void GetStreamInfo(ref SPFileInfo fileInfo, IntPtr pbExternalId, int streamOrd, out long newBSN, out byte newType, out long newSize, out bool isRbs, out int cbExternalId, out Guid absId, IntPtr pbAbsInfo, out int cbAbsInfo, out bool isInAzure, out string absLocatorId)
			{
				bool flag = false;
				isRbs = false;
				cbExternalId = -1;
				isInAzure = false;
				absId = Guid.Empty;
				cbAbsInfo = -1;
				newBSN = -1L;
				newType = 3;
				newSize = -1L;
				absLocatorId = null;
				HostBlobStore.Blob blob = this._hostBlobStoreUpdateState.UpdatedBlobs[this._orderedBlobList[streamOrd]];
				newBSN = (long)blob.Bsn;
				newType = (byte)IntegrationUtils.ConvertBlobTagToSPFileStreamType(blob.Tag, HostBlobStoreSchema.RtmTagging);
				newSize = blob.Data.Length;
				AbsBlobInfo absBlobInfo;
				if (this._blobsWrittenToAzure != null && this._blobsWrittenToAzure.TryGetValue(blob.HostBlobId, out absBlobInfo))
				{
					isInAzure = true;
					absId = new Guid(absBlobInfo.AbsId);
					byte[] absInfoBytes = absBlobInfo.AbsInfoBytes;
					Marshal.Copy(absInfoBytes, 0, pbAbsInfo, absInfoBytes.Length);
					cbAbsInfo = absInfoBytes.Length;
					absLocatorId = absBlobInfo.AbsLocatorId;
					ResourceMonitor.AddAbsBlobWrites(1UL);
					return;
				}
				using (Stream stream = new StreamFromBytes(blob.Data, default(PositiveInt), false))
				{
					byte[] array = null;
					SPCoordinatedStreamBufferFactory.WriteRemote(new SPRbsCollectionId(fileInfo.rbsCollectionId), fileInfo.databaseId, stream, ContentStorage.AutoDetect, out flag, out array);
					if (flag)
					{
						isRbs = true;
						cbExternalId = array.Length;
						Marshal.Copy(array, 0, pbExternalId, array.Length);
					}
					else
					{
						isRbs = false;
						cbExternalId = -1;
						ResourceMonitor.AddSqlBlobWrites(1UL);
					}
				}
			}

			// Token: 0x0600B06A RID: 45162 RVA: 0x0046F44C File Offset: 0x0046D64C
			public void SetStreams(int tvpParamAddBlobs, int tvpParamDelBlobs, int paramDelAllStreams, int tvpParamMoveBlobsFromContentAlloc)
			{
				DataTable dataTable = (DataTable)this._sqlCommand.Parameters[tvpParamAddBlobs].Value;
				foreach (HostBlobStore.Blob blob in this._hostBlobStoreUpdateState.UpdatedBlobs.Values)
				{
					DataRowCollection rows = dataTable.Rows;
					object[] array = new object[6];
					array[2] = (long)blob.Bsn;
					array[3] = (long)blob.HostBlobId;
					array[4] = IntegrationUtils.ConvertBlobTagToSPFileStreamType(blob.Tag, HostBlobStoreSchema.RtmTagging);
					rows.Add(array);
				}
				SqlParameter sqlParameter = this._sqlCommand.Parameters[paramDelAllStreams];
				sqlParameter.Value = this._hostBlobStoreUpdateState.DeleteAllExistingState;
				DataTable dataTable2 = (DataTable)this._sqlCommand.Parameters[tvpParamDelBlobs].Value;
				foreach (ulong num in this._hostBlobStoreUpdateState.Deletes)
				{
					DataRowCollection rows2 = dataTable2.Rows;
					object[] array2 = new object[6];
					array2[3] = num;
					rows2.Add(array2);
				}
				if (!this._hostBlobStoreUpdateState.Deletes.Contains(1UL))
				{
					DataRowCollection rows3 = dataTable2.Rows;
					object[] array3 = new object[6];
					array3[3] = 1;
					rows3.Add(array3);
				}
				if (tvpParamMoveBlobsFromContentAlloc != -1)
				{
					DataTable dataTable3 = (DataTable)this._sqlCommand.Parameters[tvpParamMoveBlobsFromContentAlloc].Value;
					foreach (ulong num2 in this._hostBlobStoreUpdateState.CommitMultiSessions)
					{
						DataRowCollection rows4 = dataTable3.Rows;
						object[] array4 = new object[6];
						array4[3] = num2;
						rows4.Add(array4);
					}
				}
			}

			// Token: 0x04006525 RID: 25893
			private Dictionary<ulong, AbsBlobInfo> _blobsWrittenToAzure;

			// Token: 0x04006526 RID: 25894
			private SqlCommand _sqlCommand;

			// Token: 0x04006527 RID: 25895
			private List<ulong> _orderedBlobList;

			// Token: 0x04006528 RID: 25896
			private SqlSession _session;

			// Token: 0x04006529 RID: 25897
			private HostBlobStoreUpdateState _hostBlobStoreUpdateState;

			// Token: 0x0400652A RID: 25898
			private long _updatedFileLength;
		}

		// Token: 0x0200112B RID: 4395
		private enum Status
		{
			// Token: 0x0400652F RID: 25903
			NoFileMode,
			// Token: 0x04006530 RID: 25904
			FileMode,
			// Token: 0x04006531 RID: 25905
			Closed,
			// Token: 0x04006532 RID: 25906
			Disposed
		}

		// Token: 0x0200112C RID: 4396
		private class BufferedCobaltStorageAndUpdateTransaction
		{
			// Token: 0x0600B06E RID: 45166 RVA: 0x0046F668 File Offset: 0x0046D868
			public BufferedCobaltStorageAndUpdateTransaction(WriteBufferedCobaltStorageOnHostBlobStore bufferedCobaltStorage)
			{
				this._bufferedCobaltStorage = bufferedCobaltStorage;
			}

			// Token: 0x17003521 RID: 13601
			// (get) Token: 0x0600B06F RID: 45167 RVA: 0x0046F677 File Offset: 0x0046D877
			public Bytes Bytes
			{
				get
				{
					if (this._transactedBytes == null)
					{
						this._transactedBytes = this._bufferedCobaltStorage.StreamStorage.GetStreamForWrite(StreamPath.Content);
					}
					return this._transactedBytes.Object;
				}
			}

			// Token: 0x0600B070 RID: 45168 RVA: 0x0046F6A7 File Offset: 0x0046D8A7
			public void SetStreamData(Atom data)
			{
				if (this._transactedBytes != null)
				{
					this._transactedBytes.Abort();
					this._transactedBytes = null;
				}
				this._bufferedCobaltStorage.StreamStorage.SetStreamData(StreamPath.Content, data, false, null, null, null);
			}

			// Token: 0x17003522 RID: 13602
			// (get) Token: 0x0600B071 RID: 45169 RVA: 0x0046F6E2 File Offset: 0x0046D8E2
			public long Length
			{
				get
				{
					if (this._transactedBytes != null)
					{
						return this._transactedBytes.Object.Length;
					}
					return (long)this._bufferedCobaltStorage.StreamStorage.GetStreamInfo(StreamPath.Content).Length;
				}
			}

			// Token: 0x0600B072 RID: 45170 RVA: 0x0046F717 File Offset: 0x0046D917
			public HostBlobStoreUpdateState GetBufferedChanges()
			{
				if (this._transactedBytes != null)
				{
					this._transactedBytes.Commit();
					this._transactedBytes = null;
				}
				return this._bufferedCobaltStorage.GetBufferedChanges();
			}

			// Token: 0x04006533 RID: 25907
			private readonly WriteBufferedCobaltStorageOnHostBlobStore _bufferedCobaltStorage;

			// Token: 0x04006534 RID: 25908
			private ITransacted<Bytes> _transactedBytes;
		}
	}
}
