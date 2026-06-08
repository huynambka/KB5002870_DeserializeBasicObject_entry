using System;
using System.Collections.Generic;
using System.Collections.Immutable;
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

namespace Microsoft.SharePoint.FileStore;

internal class SPFileStreamReaderWriter : ISPFileStreamManager, ISPFileStreamReader, ISPFileStreamReaderInterop, ISPFileStreamWriter, ISPFileStreamWriterInterop, IDisposable, IClose
{
	private class CommitOperation
	{
		private Dictionary<ulong, AbsBlobInfo> _blobsWrittenToAzure;

		private SqlCommand _sqlCommand;

		private List<ulong> _orderedBlobList;

		private SqlSession _session;

		private HostBlobStoreUpdateState _hostBlobStoreUpdateState;

		private long _updatedFileLength;

		public CommitOperation(SqlSession session, SqlCommand cmd, HostBlobStoreUpdateState hostBlobStoreUpdateState, long updatedFileLength)
		{
			_session = session;
			_sqlCommand = cmd;
			_hostBlobStoreUpdateState = hostBlobStoreUpdateState;
			_updatedFileLength = updatedFileLength;
			_orderedBlobList = hostBlobStoreUpdateState.UpdatedBlobs.Keys.ToList();
		}

		private void WriteToAzure(Guid siteId, bool siteHasSiteKeyEnabled)
		{
			try
			{
				Dictionary<ulong, AbsBlobInfo> dictionary = _hostBlobStoreUpdateState.UpdatedBlobs.Values.ToDictionary((HostBlobStore.Blob blob) => blob.HostBlobId, (HostBlobStore.Blob blob) => AbsBlobInfo.ForWrite(new StreamFromBytes(blob.Data)));
				SPFileStreamStore.WriteToAzure(siteId, dictionary.Values.ToList(), siteHasSiteKeyEnabled);
				_blobsWrittenToAzure = new Dictionary<ulong, AbsBlobInfo>();
				foreach (KeyValuePair<ulong, AbsBlobInfo> item in dictionary.Where((KeyValuePair<ulong, AbsBlobInfo> kvp) => kvp.Value.Result.ErrorCode == ErrorCodes.Nil))
				{
					_blobsWrittenToAzure.Add(item.Key, item.Value);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22812362u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Failed to write content partition blobs to Azure. {0}", ex);
			}
		}

		public void ComputeStreamsToWrite(long putDocOpt, Guid databaseId, ref SPFileInfo fileInfo, out byte newStreamSchema, out long newBSNBump, out int newNumStreams, out long totalStreamLength, out bool doFullStreamBind, IntPtr pbStreamHash, out int cbStreamHash, out bool bHashIsSame)
		{
			SPFileStreamSchema sPFileStreamSchema = IntegrationUtils.ConvertToSPSchema(CobaltFilePartition.Schema.ShreddedCobalt, SPFileStreamSchema.FileSchemaNoStream, HostBlobStoreSchema.RtmTagging);
			newStreamSchema = (byte)sPFileStreamSchema;
			totalStreamLength = _updatedFileLength;
			newBSNBump = (long)(_hostBlobStoreUpdateState.IdAllocator.FinishingStoreBsn - _hostBlobStoreUpdateState.IdAllocator.StartingStoreBsn);
			newNumStreams = _orderedBlobList.Count;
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
				SPDatabase sPDatabase = (SPDatabase)SPFarm.Local.GetObject(databaseId);
				if (sPDatabase != null && sPDatabase.IsSqlAzure)
				{
					doFullStreamBind = true;
				}
			}
		}

		public void BindDataChunk(bool bindFullStream, int streamOrd, long offset, int dataParamOrd, out int bytesRead)
		{
			SqlParameter sqlParameter = _sqlCommand.Parameters[dataParamOrd];
			SqlParameter sqlParameter2 = _sqlCommand.Parameters[dataParamOrd + 1];
			SqlParameter sqlParameter3 = _sqlCommand.Parameters[dataParamOrd + 2];
			HostBlobStore.Blob blob = _hostBlobStoreUpdateState.UpdatedBlobs[_orderedBlobList[streamOrd]];
			if (bindFullStream && offset == 0)
			{
				Stream stream = new StreamFromBytes(blob.Data);
				bytesRead = (int)stream.Length;
				sqlParameter.Value = stream;
				sqlParameter.Size = (int)((stream.Length < 8000) ? stream.Length : (-1));
				sqlParameter3.Value = 0;
				sqlParameter2.Value = (long)bytesRead;
			}
			else
			{
				byte[] array = new byte[64320];
				bytesRead = blob.Data.ReadIfPossible(offset, array, 0, array.Length);
				Array.Resize(ref array, bytesRead);
				sqlParameter.Value = array;
				sqlParameter.Size = -1;
				sqlParameter3.Value = offset;
				sqlParameter2.Value = (long)bytesRead;
			}
		}

		public void GetStreamInfo(ref SPFileInfo fileInfo, IntPtr pbExternalId, int streamOrd, out long newBSN, out byte newType, out long newSize, out bool isRbs, out int cbExternalId, out Guid absId, IntPtr pbAbsInfo, out int cbAbsInfo, out bool isInAzure, out string absLocatorId)
		{
			bool bRemote = false;
			isRbs = false;
			cbExternalId = -1;
			isInAzure = false;
			absId = Guid.Empty;
			cbAbsInfo = -1;
			newBSN = -1L;
			newType = 3;
			newSize = -1L;
			absLocatorId = null;
			HostBlobStore.Blob blob = _hostBlobStoreUpdateState.UpdatedBlobs[_orderedBlobList[streamOrd]];
			newBSN = (long)blob.Bsn;
			newType = (byte)IntegrationUtils.ConvertBlobTagToSPFileStreamType(blob.Tag, HostBlobStoreSchema.RtmTagging);
			newSize = blob.Data.Length;
			if (_blobsWrittenToAzure != null && _blobsWrittenToAzure.TryGetValue(blob.HostBlobId, out var value))
			{
				isInAzure = true;
				absId = new Guid(value.AbsId);
				byte[] absInfoBytes = value.AbsInfoBytes;
				Marshal.Copy(absInfoBytes, 0, pbAbsInfo, absInfoBytes.Length);
				cbAbsInfo = absInfoBytes.Length;
				absLocatorId = value.AbsLocatorId;
				ResourceMonitor.AddAbsBlobWrites(1uL);
				return;
			}
			using Stream data = new StreamFromBytes(blob.Data);
			byte[] binaryId = null;
			SPCoordinatedStreamBufferFactory.WriteRemote(new SPRbsCollectionId(fileInfo.rbsCollectionId), fileInfo.databaseId, data, ContentStorage.AutoDetect, out bRemote, out binaryId);
			if (bRemote)
			{
				isRbs = true;
				cbExternalId = binaryId.Length;
				Marshal.Copy(binaryId, 0, pbExternalId, binaryId.Length);
			}
			else
			{
				isRbs = false;
				cbExternalId = -1;
				ResourceMonitor.AddSqlBlobWrites(1uL);
			}
		}

		public void SetStreams(int tvpParamAddBlobs, int tvpParamDelBlobs, int paramDelAllStreams, int tvpParamMoveBlobsFromContentAlloc)
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			DataTable dataTable = (DataTable)_sqlCommand.Parameters[tvpParamAddBlobs].Value;
			foreach (HostBlobStore.Blob value in _hostBlobStoreUpdateState.UpdatedBlobs.Values)
			{
				dataTable.Rows.Add(null, null, (long)value.Bsn, (long)value.HostBlobId, IntegrationUtils.ConvertBlobTagToSPFileStreamType(value.Tag, HostBlobStoreSchema.RtmTagging), null);
			}
			SqlParameter sqlParameter = _sqlCommand.Parameters[paramDelAllStreams];
			sqlParameter.Value = _hostBlobStoreUpdateState.DeleteAllExistingState;
			DataTable dataTable2 = (DataTable)_sqlCommand.Parameters[tvpParamDelBlobs].Value;
			Enumerator<ulong> enumerator2 = _hostBlobStoreUpdateState.Deletes.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					ulong current2 = enumerator2.Current;
					dataTable2.Rows.Add(null, null, null, current2, null, null);
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
			}
			if (!_hostBlobStoreUpdateState.Deletes.Contains(1uL))
			{
				dataTable2.Rows.Add(null, null, null, 1, null, null);
			}
			if (tvpParamMoveBlobsFromContentAlloc == -1)
			{
				return;
			}
			DataTable dataTable3 = (DataTable)_sqlCommand.Parameters[tvpParamMoveBlobsFromContentAlloc].Value;
			Enumerator<ulong> enumerator3 = _hostBlobStoreUpdateState.CommitMultiSessions.GetEnumerator();
			try
			{
				while (enumerator3.MoveNext())
				{
					ulong current3 = enumerator3.Current;
					dataTable3.Rows.Add(null, null, null, current3, null, null);
				}
			}
			finally
			{
				((IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
			}
		}
	}

	private enum Status
	{
		NoFileMode,
		FileMode,
		Closed,
		Disposed
	}

	private class BufferedCobaltStorageAndUpdateTransaction
	{
		private readonly WriteBufferedCobaltStorageOnHostBlobStore _bufferedCobaltStorage;

		private ITransacted<Bytes> _transactedBytes;

		public Bytes Bytes
		{
			get
			{
				if (_transactedBytes == null)
				{
					_transactedBytes = _bufferedCobaltStorage.StreamStorage.GetStreamForWrite(StreamPath.Content);
				}
				return _transactedBytes.Object;
			}
		}

		public long Length
		{
			get
			{
				if (_transactedBytes != null)
				{
					return _transactedBytes.Object.Length;
				}
				return (long)_bufferedCobaltStorage.StreamStorage.GetStreamInfo(StreamPath.Content).Length;
			}
		}

		public BufferedCobaltStorageAndUpdateTransaction(WriteBufferedCobaltStorageOnHostBlobStore bufferedCobaltStorage)
		{
			_bufferedCobaltStorage = bufferedCobaltStorage;
		}

		public void SetStreamData(Atom data)
		{
			if (_transactedBytes != null)
			{
				_transactedBytes.Abort();
				_transactedBytes = null;
			}
			_bufferedCobaltStorage.StreamStorage.SetStreamData(StreamPath.Content, data);
		}

		public HostBlobStoreUpdateState GetBufferedChanges()
		{
			if (_transactedBytes != null)
			{
				_transactedBytes.Commit();
				_transactedBytes = null;
			}
			return _bufferedCobaltStorage.GetBufferedChanges();
		}
	}

	private Status _status;

	private ConciseFileStateInfo _conciseFileStateInfo;

	private SqlSession _sqlSession;

	private BufferedCobaltStorageAndUpdateTransaction _input;

	private BufferedCobaltStorageAndUpdateTransaction _output;

	private CommitOperation _commitOperation;

	public SPMonitoredScope ScopeForInput { get; private set; }

	public bool IsActive
	{
		get
		{
			if (_status != Status.FileMode)
			{
				return _status == Status.NoFileMode;
			}
			return true;
		}
	}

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
		_conciseFileStateInfo = conciseFileStateInfo;
		_sqlSession = sqlSession;
		_input = null;
		_output = new BufferedCobaltStorageAndUpdateTransaction(candidateChanges);
		_status = Status.FileMode;
	}

	public SPFileStreamReaderWriter(Guid contentDatabaseId, FilePartitionId partitionId)
	{
		if (partitionId != FilePartitionId.Content)
		{
			throw new ArgumentException("Only the content partition is supported");
		}
		_status = Status.NoFileMode;
	}

	public void SetUserAgent(string userAgent)
	{
	}

	public ILockBytes GetStreamDataForRead()
	{
		if (!IsActive)
		{
			throw new InvalidOperationException();
		}
		if (_input == null)
		{
			return null;
		}
		return new LockBytesFromBytes(_input.Bytes);
	}

	public void SetInputLockBytesForRead(ref SPFileInfo fileInfo, SqlSession session, PrefetchResult prefetchResult, IEnumerable<SeedBlob> seedBlobs)
	{
		if (!IsActive)
		{
			throw new InvalidOperationException();
		}
		if (_status != Status.NoFileMode)
		{
			throw new InvalidOperationException();
		}
		_conciseFileStateInfo = ConciseFileInfo.Get(session, ref fileInfo).GetConciseFileStateInfo(PartitionDefinition.Content);
		_sqlSession = session;
		BlobTagExcludeFilter? blobTagExcludeFilter = null;
		switch (prefetchResult)
		{
		case PrefetchResult.HasFullStore:
			blobTagExcludeFilter = BlobTagExcludeFilter.None;
			break;
		case PrefetchResult.HasAllPrefetchBlobs:
			blobTagExcludeFilter = BlobTagExcludeFilter.ExcludeLeafOrOdbData;
			break;
		default:
			throw new NotSupportedException("Not supported prefetching configuration.");
		case PrefetchResult.None:
			break;
		}
		HostBlobStore hostBlobStore;
		if (blobTagExcludeFilter.HasValue)
		{
			HostBlobStoreSchema hostBlobStoreSchema = ((SPFileStreamSchema)fileInfo.streamSchema).GetHostBlobStoreSchema();
			HostBlobStore.Blob[] array = seedBlobs.Select((SeedBlob x) => new HostBlobStore.Blob((ulong)x.HostBlobId, (ulong)x.Bsn, x.Data, BlobChangeFrequency.Unknown, IntegrationUtils.ConvertSPFileStreamTypeToBlobTag(x.Type, hostBlobStoreSchema))).ToArray();
			HostBlobStorePreSeeded hostBlobStorePreSeeded = new HostBlobStorePreSeeded(new SPHostBlobStoreNew(_conciseFileStateInfo));
			hostBlobStorePreSeeded.Seed(array, blobTagExcludeFilter.Value, 0uL, array.Select((HostBlobStore.Blob x) => x.Bsn).Max());
			hostBlobStore = hostBlobStorePreSeeded;
		}
		else
		{
			hostBlobStore = new SPHostBlobStoreNew(_conciseFileStateInfo);
		}
		_input = new BufferedCobaltStorageAndUpdateTransaction(WriteBufferedCobaltStorageOnHostBlobStore.Create(ScopePath.Content, hostBlobStore));
		_output = null;
		_status = Status.FileMode;
	}

	public ILockBytes GetInputStream()
	{
		return GetStreamDataForRead();
	}

	public unsafe void SetInputLockBytes(bool bCopy, byte* pbData, int cbData)
	{
		if (!IsActive)
		{
			throw new InvalidOperationException();
		}
		if (_status != Status.NoFileMode)
		{
			throw new InvalidOperationException();
		}
		SPCoordinatedStreamBuffer sPCoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateEmptyRaw(cbData);
		sPCoordinatedStreamBuffer.FillAtOffsetFromIntPtr(0L, pbData, (uint)cbData);
		sPCoordinatedStreamBuffer.SetFullFileFilled();
		_input = new BufferedCobaltStorageAndUpdateTransaction(WriteBufferedCobaltStorageOnHostBlobStore.Create(ScopePath.Content, GetHostBlobStore()));
		_input.SetStreamData(Atom.CreateFromStream(sPCoordinatedStreamBuffer.GetStream()));
	}

	public void InitializeAndClearOutputStream(long cbContentHint)
	{
		if (!IsActive)
		{
			throw new InvalidOperationException();
		}
		if (_output == null)
		{
			_output = new BufferedCobaltStorageAndUpdateTransaction(WriteBufferedCobaltStorageOnHostBlobStore.Create(ScopePath.Content, GetHostBlobStore()));
		}
		_output.SetStreamData(Atom.Empty);
	}

	public ILockBytes GetOutputStream()
	{
		if (!IsActive)
		{
			throw new InvalidOperationException();
		}
		if (_output == null)
		{
			return null;
		}
		return new LockBytesFromBytes(_output.Bytes);
	}

	public long GetOutputLength()
	{
		if (!IsActive)
		{
			throw new InvalidOperationException();
		}
		if (_output == null)
		{
			throw new InvalidOperationException("No output stream");
		}
		return _output.Length;
	}

	public ILockBytes SetOutputLockBytes(ILockBytes ilbIn)
	{
		if (!IsActive)
		{
			throw new InvalidOperationException();
		}
		if (_output == null)
		{
			throw new InvalidOperationException("No output stream");
		}
		_output.SetStreamData(Atom.CreateFromStream(new StreamFromBytes(new BytesFromLockBytes(ilbIn))));
		return GetOutputStream();
	}

	public void TransferOutputToInput()
	{
		if (!IsActive)
		{
			throw new InvalidOperationException();
		}
		_input = _output;
		_output = null;
	}

	public void StartCoherencyCheckOnInput()
	{
		if (!IsActive)
		{
			throw new InvalidOperationException();
		}
	}

	public void StartCoherencyCheckOnInputWithBitsFixUp(bool persistBITSInfo, Guid parentDocId, StorePath serverRelUrl, Guid BITSSessionId, string oldETag, string newETag, bool decrypted, bool emitV2, out string BITSInfo, out string writeValidationToken)
	{
		if (!IsActive)
		{
			throw new InvalidOperationException();
		}
		BITSInfo = null;
		writeValidationToken = null;
	}

	public void RevokeInputOwnership()
	{
		_input = null;
	}

	public void BindSqlCommand(SqlCommand cmd, SqlSession session)
	{
		_sqlSession = session;
		_commitOperation = new CommitOperation(session, cmd, _input.GetBufferedChanges(), _input.Length);
	}

	public void ComputeStreamsToWrite(long putDocOpt, Guid databaseId, ref SPFileInfo fileInfo, out byte newStreamSchema, out long newBSNBump, out int newNumStreams, out long totalStreamLength, out bool doFullStreamBind, IntPtr pbStreamHash, out int cbStreamHash, out bool bHashIsSame)
	{
		if (_commitOperation == null)
		{
			throw new InvalidOperationException();
		}
		_commitOperation.ComputeStreamsToWrite(putDocOpt, databaseId, ref fileInfo, out newStreamSchema, out newBSNBump, out newNumStreams, out totalStreamLength, out doFullStreamBind, pbStreamHash, out cbStreamHash, out bHashIsSame);
	}

	public void BindDataChunk(bool bindFullStream, int streamOrd, long offset, int dataParamOrd, out int bytesRead)
	{
		if (_commitOperation == null)
		{
			throw new InvalidOperationException();
		}
		_commitOperation.BindDataChunk(bindFullStream, streamOrd, offset, dataParamOrd, out bytesRead);
	}

	public void GetStreamInfo(ref SPFileInfo fileInfo, IntPtr pbExternalId, int streamOrd, out long newBSN, out byte newType, out long newSize, out bool isRbs, out int cbExternalId, out Guid absId, IntPtr pbAbsInfo, out int cbAbsInfo, out bool isInAzure, out string absLocatorId)
	{
		if (_commitOperation == null)
		{
			throw new InvalidOperationException();
		}
		_commitOperation.GetStreamInfo(ref fileInfo, pbExternalId, streamOrd, out newBSN, out newType, out newSize, out isRbs, out cbExternalId, out absId, pbAbsInfo, out cbAbsInfo, out isInAzure, out absLocatorId);
	}

	public void SetStreams(int tvpParamAddBlobs, int tvpParamDelBlobs, int paramDelAllStreams, int tvpParamMoveBlobsFromContentAlloc)
	{
		if (_commitOperation == null)
		{
			throw new InvalidOperationException();
		}
		_commitOperation.SetStreams(tvpParamAddBlobs, tvpParamDelBlobs, paramDelAllStreams, tvpParamMoveBlobsFromContentAlloc);
		_commitOperation = null;
		_input = null;
	}

	public void BindFileInfoToInput(ref SPFileInfo pfileInfo)
	{
		if (!IsActive)
		{
			throw new InvalidOperationException();
		}
		_conciseFileStateInfo = ConciseFileInfo.Get(_sqlSession, ref pfileInfo).GetConciseFileStateInfo(PartitionDefinition.Content);
		SPHostBlobStoreNew hostBlobStore = new SPHostBlobStoreNew(_conciseFileStateInfo);
		_input = new BufferedCobaltStorageAndUpdateTransaction(WriteBufferedCobaltStorageOnHostBlobStore.Create(ScopePath.Content, hostBlobStore));
		_output = null;
	}

	public void GenerateStreamHashFromInput(IntPtr pbStreamHash, out int cbStreamHash)
	{
		cbStreamHash = 0;
	}

	public void Dispose()
	{
		_status = Status.Disposed;
		_conciseFileStateInfo = null;
		_sqlSession = null;
		_input = null;
		_output = null;
		_commitOperation = null;
	}

	public void Close()
	{
		_status = Status.Closed;
	}

	private HostBlobStore GetHostBlobStore()
	{
		if (_status == Status.FileMode)
		{
			return new SPHostBlobStoreNew(_conciseFileStateInfo);
		}
		if (_status == Status.NoFileMode)
		{
			return HostBlobStoreEmpty.Create(Guid.Empty, new HostBlobStoreIds(100uL));
		}
		throw new InvalidOperationException();
	}
}
