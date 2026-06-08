using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Threading.Tasks;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamStorage;

public class StreamStorageWithChangeNotify : IStreamStorage
{
	public class TransactedStreamForWrite : ITransacted<Bytes>
	{
		private readonly StreamStorageWithChangeNotify _streamStorage;

		private readonly ITransacted<Bytes> _wrapped;

		public Bytes Object => _wrapped.Object;

		public TransactedStreamForWrite(StreamStorageWithChangeNotify streamStorage, ITransacted<Bytes> wrapped)
		{
			_streamStorage = streamStorage;
			_wrapped = wrapped;
		}

		public void Commit()
		{
			_wrapped.Commit();
			_streamStorage.OnChange();
		}

		public void Abort()
		{
			_wrapped.Abort();
		}
	}

	private readonly IStreamStorage _streamStorage;

	public event EventHandler<EventArgs> ChangeEvent;

	public StreamStorageWithChangeNotify(IStreamStorage streamStorage)
	{
		_streamStorage = streamStorage;
	}

	protected virtual void OnChange()
	{
		if (this.ChangeEvent != null)
		{
			this.ChangeEvent(this, EventArgs.Empty);
		}
	}

	public ImmutableList<StreamPath> EnumerateStreams(ScopePath scopePath)
	{
		return _streamStorage.EnumerateStreams(scopePath);
	}

	public Task<ImmutableList<StreamPath>> EnumerateStreamsAsync(ScopePath scopePath, AsyncArgs asyncArgs = null)
	{
		return _streamStorage.EnumerateStreamsAsync(scopePath, asyncArgs);
	}

	public ImmutableList<StreamInfo> GetStreamInfo(IEnumerable<Path> paths)
	{
		return _streamStorage.GetStreamInfo(paths);
	}

	public Task<ImmutableList<StreamInfo>> GetStreamInfoAsync(IEnumerable<Path> paths, AsyncArgs asyncArgs = null)
	{
		return _streamStorage.GetStreamInfoAsync(paths, asyncArgs);
	}

	public IEnumerable<GetStreamDataResult> GetStreamData(StreamPath streamPath, IEnumerable<Range> streamRanges, Atom coherencyToken = null)
	{
		return _streamStorage.GetStreamData(streamPath, streamRanges, coherencyToken);
	}

	public Task<IEnumerable<GetStreamDataResult>> GetStreamDataAsync(StreamPath streamPath, IEnumerable<Range> streamRanges, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		return _streamStorage.GetStreamDataAsync(streamPath, streamRanges, coherencyToken, asyncArgs);
	}

	public GetStreamDataResult GetStreamData(StreamPath streamPath, Range streamRange, Stream destStream, Atom coherencyToken = null)
	{
		return _streamStorage.GetStreamData(streamPath, streamRange, destStream, coherencyToken);
	}

	public Task<GetStreamDataResult> GetStreamDataAsync(StreamPath streamPath, Range streamRange, Stream destStream, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		return _streamStorage.GetStreamDataAsync(streamPath, streamRange, destStream, coherencyToken, asyncArgs);
	}

	public void SetStreamData(IEnumerable<SetStreamData> streamsToSet)
	{
		_streamStorage.SetStreamData(streamsToSet);
		OnChange();
	}

	public async Task SetStreamDataAsync(IEnumerable<SetStreamData> streamsToSet, AsyncArgs asyncArgs = null)
	{
		await _streamStorage.SetStreamDataAsync(streamsToSet, asyncArgs);
		OnChange();
	}

	public ITransacted<Bytes> GetStreamForWrite(StreamPath streamPath)
	{
		return new TransactedStreamForWrite(this, _streamStorage.GetStreamForWrite(streamPath));
	}

	public void RemoveStreams(IEnumerable<Path> paths)
	{
		_streamStorage.RemoveStreams(paths);
		OnChange();
	}

	public async Task RemoveStreamsAsync(IEnumerable<Path> paths, AsyncArgs asyncArgs = null)
	{
		await _streamStorage.RemoveStreamsAsync(paths, asyncArgs);
		OnChange();
	}

	public UpdateSessionStatus CreateStreamUpdateSession(StreamPath streamPath, ArrayGuid sessionId, Atom coherencyToken = null)
	{
		UpdateSessionStatus result = _streamStorage.CreateStreamUpdateSession(streamPath, sessionId, coherencyToken);
		OnChange();
		return result;
	}

	public async Task<UpdateSessionStatus> CreateStreamUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		UpdateSessionStatus retValue = await _streamStorage.CreateStreamUpdateSessionAsync(streamPath, sessionId, coherencyToken, asyncArgs);
		OnChange();
		return retValue;
	}

	public ulong StreamFragmentUpdate(StreamPath streamPath, ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null)
	{
		ulong result = _streamStorage.StreamFragmentUpdate(streamPath, sessionId, streamRange, data, expectedFinalLength, isDiffGram, coherencyToken);
		OnChange();
		return result;
	}

	public async Task<ulong> StreamFragmentUpdateAsync(StreamPath streamPath, ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		ulong retValue = await _streamStorage.StreamFragmentUpdateAsync(streamPath, sessionId, streamRange, data, expectedFinalLength, isDiffGram, coherencyToken, asyncArgs);
		OnChange();
		return retValue;
	}

	public void CommitUpdateSession(StreamPath streamPath, ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null)
	{
		_streamStorage.CommitUpdateSession(streamPath, sessionId, expectedLength, coherencyToken, expectedFinalDataHash);
		OnChange();
	}

	public async Task CommitUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null, AsyncArgs asyncArgs = null)
	{
		await _streamStorage.CommitUpdateSessionAsync(streamPath, sessionId, expectedLength, coherencyToken, expectedFinalDataHash, asyncArgs);
		OnChange();
	}

	public void AbortUpdateSession(StreamPath streamPath, ArrayGuid sessionId)
	{
		_streamStorage.AbortUpdateSession(streamPath, sessionId);
		OnChange();
	}

	public async Task AbortUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, AsyncArgs asyncArgs = null)
	{
		await _streamStorage.AbortUpdateSessionAsync(streamPath, sessionId, asyncArgs);
		OnChange();
	}

	public UpdateSessionStatus GetUpdateSessionStatus(StreamPath streamPath, ArrayGuid sessionId)
	{
		return _streamStorage.GetUpdateSessionStatus(streamPath, sessionId);
	}

	public Task<UpdateSessionStatus> GetUpdateSessionStatusAsync(StreamPath streamPath, ArrayGuid sessionId, AsyncArgs asyncArgs = null)
	{
		return _streamStorage.GetUpdateSessionStatusAsync(streamPath, sessionId, asyncArgs);
	}

	public Manifest GetStreamManifest(StreamPath streamPath, UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken)
	{
		return _streamStorage.GetStreamManifest(streamPath, analysisType, coherencyToken);
	}

	public Task<Manifest> GetStreamManifestAsync(StreamPath streamPath, UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken, AsyncArgs asyncArgs = null)
	{
		return _streamStorage.GetStreamManifestAsync(streamPath, analysisType, coherencyToken, asyncArgs);
	}

	public DiffGram GetStreamDiffGram(StreamPath streamPath, Manifest manifest)
	{
		return _streamStorage.GetStreamDiffGram(streamPath, manifest);
	}

	public Task<DiffGram> GetStreamDiffGramAsync(StreamPath streamPath, Manifest manifest, AsyncArgs asyncArgs = null)
	{
		return _streamStorage.GetStreamDiffGramAsync(streamPath, manifest, asyncArgs);
	}
}
