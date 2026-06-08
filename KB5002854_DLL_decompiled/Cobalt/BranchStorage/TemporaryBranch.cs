using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Threading.Tasks;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.StreamStorage;

namespace Cobalt.BranchStorage;

public class TemporaryBranch : Branch
{
	public static readonly Guid OptimziedCopyKillSwitchId = new Guid("{BBA65B05-7111-4C73-BF2D-9266E3501C5D}");

	private BxStore _bxStore;

	private LocalHostBlobStore _hostBlobStore;

	private IStreamStorage _streamStorageImpl;

	public TemporaryBranch(UserAgent userAgent)
		: this(ExtendedGuid.New(), userAgent)
	{
	}

	public TemporaryBranch(ExtendedGuid id, UserAgent userAgent)
		: base(id, userAgent)
	{
		_hostBlobStore = new LocalHostBlobStore(new LocalHostBlobStore.Config
		{
			EnableMultiSessionUpdates = true
		});
		_bxStore = BxStoreOnBlobStore.Create(_hostBlobStore);
		_streamStorageImpl = new StreamStorageOnHostBlobStore(_bxStore);
	}

	internal TemporaryBranch(ExtendedGuid id, UserAgent userAgent, LocalHostBlobStore hostBlobStore)
		: base(id, userAgent)
	{
		_hostBlobStore = hostBlobStore;
		_bxStore = BxStoreOnBlobStore.Create(_hostBlobStore);
		_streamStorageImpl = new StreamStorageOnHostBlobStore(_bxStore);
	}

	public override void CopyFrom(Branch source)
	{
		if (KillSwitch.IsActive(OptimziedCopyKillSwitchId, "3/26/2018", "OptimziedCopyKillSwitch"))
		{
			base.CopyFrom(source);
			return;
		}
		if (!(source is TemporaryBranch temporaryBranch))
		{
			base.CopyFrom(source);
			return;
		}
		_hostBlobStore = new LocalHostBlobStore(temporaryBranch._hostBlobStore);
		_bxStore = BxStoreOnBlobStore.Create(_hostBlobStore);
		_streamStorageImpl = new StreamStorageOnHostBlobStore(_bxStore);
	}

	public override void ExecuteRequestBatch(RequestBatch requestBatch)
	{
		using DisposalEscrow disposal = new DisposalEscrow();
		RequestProcessor requestProcessor = EndpointUtils.CreateCobaltEndpoint(disposal, _bxStore, new CellStorageConfig
		{
			WaterlineGuid = _hostBlobStore.UniqueId
		});
		requestProcessor.ExecuteRequestBatch(requestBatch);
	}

	public override ImmutableList<StreamPath> EnumerateStreams(ScopePath scopePath)
	{
		return _streamStorageImpl.EnumerateStreams(scopePath);
	}

	public override Task<ImmutableList<StreamPath>> EnumerateStreamsAsync(ScopePath scopePath, AsyncArgs asyncArgs = null)
	{
		return _streamStorageImpl.EnumerateStreamsAsync(scopePath, asyncArgs);
	}

	public override ImmutableList<StreamInfo> GetStreamInfo(IEnumerable<Cobalt.StreamStorage.Path> paths)
	{
		return _streamStorageImpl.GetStreamInfo(paths);
	}

	public override Task<ImmutableList<StreamInfo>> GetStreamInfoAsync(IEnumerable<Cobalt.StreamStorage.Path> paths, AsyncArgs asyncArgs = null)
	{
		return _streamStorageImpl.GetStreamInfoAsync(paths, asyncArgs);
	}

	public override IEnumerable<GetStreamDataResult> GetStreamData(StreamPath streamPath, IEnumerable<Range> streamRanges, Atom coherencyToken = null)
	{
		return _streamStorageImpl.GetStreamData(streamPath, streamRanges, coherencyToken);
	}

	public override Task<IEnumerable<GetStreamDataResult>> GetStreamDataAsync(StreamPath streamPath, IEnumerable<Range> streamRanges, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		return _streamStorageImpl.GetStreamDataAsync(streamPath, streamRanges, coherencyToken, asyncArgs);
	}

	public override GetStreamDataResult GetStreamData(StreamPath streamPath, Range streamRange, Stream destStream, Atom coherencyToken = null)
	{
		return _streamStorageImpl.GetStreamData(streamPath, streamRange, destStream, coherencyToken);
	}

	public override Task<GetStreamDataResult> GetStreamDataAsync(StreamPath streamPath, Range streamRange, Stream destStream, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		return _streamStorageImpl.GetStreamDataAsync(streamPath, streamRange, destStream, coherencyToken, asyncArgs);
	}

	public override void SetStreamData(IEnumerable<SetStreamData> streamsToSet)
	{
		_streamStorageImpl.SetStreamData(streamsToSet);
	}

	public override Task SetStreamDataAsync(IEnumerable<SetStreamData> streamsToSet, AsyncArgs asyncArgs = null)
	{
		return _streamStorageImpl.SetStreamDataAsync(streamsToSet, asyncArgs);
	}

	public override ITransacted<Bytes> GetStreamForWrite(StreamPath streamPath)
	{
		return _streamStorageImpl.GetStreamForWrite(streamPath);
	}

	public override void RemoveStreams(IEnumerable<Cobalt.StreamStorage.Path> paths)
	{
		_streamStorageImpl.RemoveStreams(paths);
	}

	public override Task RemoveStreamsAsync(IEnumerable<Cobalt.StreamStorage.Path> paths, AsyncArgs asyncArgs = null)
	{
		return _streamStorageImpl.RemoveStreamsAsync(paths, asyncArgs);
	}

	public override UpdateSessionStatus CreateStreamUpdateSession(StreamPath streamPath, ArrayGuid sessionId, Atom coherencyToken = null)
	{
		return _streamStorageImpl.CreateStreamUpdateSession(streamPath, sessionId, coherencyToken);
	}

	public override Task<UpdateSessionStatus> CreateStreamUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		return _streamStorageImpl.CreateStreamUpdateSessionAsync(streamPath, sessionId, coherencyToken, asyncArgs);
	}

	public override ulong StreamFragmentUpdate(StreamPath streamPath, ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null)
	{
		return _streamStorageImpl.StreamFragmentUpdate(streamPath, sessionId, streamRange, data, expectedFinalLength, isDiffGram, coherencyToken);
	}

	public override Task<ulong> StreamFragmentUpdateAsync(StreamPath streamPath, ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		return _streamStorageImpl.StreamFragmentUpdateAsync(streamPath, sessionId, streamRange, data, expectedFinalLength, isDiffGram, coherencyToken, asyncArgs);
	}

	public override void CommitUpdateSession(StreamPath streamPath, ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null)
	{
		_streamStorageImpl.CommitUpdateSession(streamPath, sessionId, expectedLength, coherencyToken, expectedFinalDataHash);
	}

	public override Task CommitUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null, AsyncArgs asyncArgs = null)
	{
		return _streamStorageImpl.CommitUpdateSessionAsync(streamPath, sessionId, expectedLength, coherencyToken, expectedFinalDataHash, asyncArgs);
	}

	public override void AbortUpdateSession(StreamPath streamPath, ArrayGuid sessionId)
	{
		_streamStorageImpl.AbortUpdateSession(streamPath, sessionId);
	}

	public override Task AbortUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, AsyncArgs asyncArgs = null)
	{
		return _streamStorageImpl.AbortUpdateSessionAsync(streamPath, sessionId, asyncArgs);
	}

	public override UpdateSessionStatus GetUpdateSessionStatus(StreamPath streamPath, ArrayGuid sessionId)
	{
		return _streamStorageImpl.GetUpdateSessionStatus(streamPath, sessionId);
	}

	public override Task<UpdateSessionStatus> GetUpdateSessionStatusAsync(StreamPath streamPath, ArrayGuid sessionId, AsyncArgs asyncArgs = null)
	{
		return _streamStorageImpl.GetUpdateSessionStatusAsync(streamPath, sessionId, asyncArgs);
	}

	public override Manifest GetStreamManifest(StreamPath streamPath, UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken)
	{
		return _streamStorageImpl.GetStreamManifest(streamPath, analysisType, coherencyToken);
	}

	public override Task<Manifest> GetStreamManifestAsync(StreamPath streamPath, UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken, AsyncArgs asyncArgs = null)
	{
		return _streamStorageImpl.GetStreamManifestAsync(streamPath, analysisType, coherencyToken, asyncArgs);
	}

	public override DiffGram GetStreamDiffGram(StreamPath streamPath, Manifest manifest)
	{
		return _streamStorageImpl.GetStreamDiffGram(streamPath, manifest);
	}

	public override Task<DiffGram> GetStreamDiffGramAsync(StreamPath streamPath, Manifest manifest, AsyncArgs asyncArgs = null)
	{
		return _streamStorageImpl.GetStreamDiffGramAsync(streamPath, manifest, asyncArgs);
	}
}
