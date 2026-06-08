using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamStorage;

public abstract class StreamStorageOnEndpointBase : IStreamStorage
{
	protected abstract CobaltEndpoint Endpoint { get; }

	public ImmutableList<StreamPath> EnumerateStreams(ScopePath scopePath)
	{
		scopePath = scopePath ?? ScopePath.Root;
		RequestBatch requestBatch = new RequestBatch();
		EnumerateStreamsRequest enumerateStreamsRequest = requestBatch.CreateRequest<EnumerateStreamsRequest>();
		enumerateStreamsRequest.Input = new EnumerateStreamsRequest.InputType
		{
			ScopePath = scopePath
		};
		Endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
		return enumerateStreamsRequest.Output.StreamPaths;
	}

	public async Task<ImmutableList<StreamPath>> EnumerateStreamsAsync(ScopePath scopePath, AsyncArgs asyncArgs = null)
	{
		scopePath = scopePath ?? ScopePath.Root;
		RequestBatch requestBatch = new RequestBatch();
		EnumerateStreamsRequest request = requestBatch.CreateRequest<EnumerateStreamsRequest>();
		request.Input = new EnumerateStreamsRequest.InputType
		{
			ScopePath = scopePath
		};
		using (CallContext.PauseForThreadSwitch())
		{
			await Endpoint.ExecuteRequestBatchAsync(requestBatch, asyncArgs);
		}
		requestBatch.ThrowIfAnyError();
		return request.Output.StreamPaths;
	}

	public ImmutableList<StreamInfo> GetStreamInfo(IEnumerable<Path> paths)
	{
		RequestBatch requestBatch = new RequestBatch();
		GetStreamInfoRequest getStreamInfoRequest = requestBatch.CreateRequest<GetStreamInfoRequest>();
		getStreamInfoRequest.Input = new GetStreamInfoRequest.InputType
		{
			StreamOrScopePaths = ImmutableList.ToImmutableList<Path>(paths)
		};
		Endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
		return getStreamInfoRequest.Output.StreamInfos;
	}

	public async Task<ImmutableList<StreamInfo>> GetStreamInfoAsync(IEnumerable<Path> paths, AsyncArgs asyncArgs = null)
	{
		RequestBatch requestBatch = new RequestBatch();
		GetStreamInfoRequest request = requestBatch.CreateRequest<GetStreamInfoRequest>();
		request.Input = new GetStreamInfoRequest.InputType
		{
			StreamOrScopePaths = ImmutableList.ToImmutableList<Path>(paths)
		};
		using (CallContext.PauseForThreadSwitch())
		{
			await Endpoint.ExecuteRequestBatchAsync(requestBatch, asyncArgs);
		}
		requestBatch.ThrowIfAnyError();
		return request.Output.StreamInfos;
	}

	public IEnumerable<GetStreamDataResult> GetStreamData(StreamPath streamPath, IEnumerable<Range> streamRanges, Atom coherencyToken = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		foreach (Range streamRange in streamRanges)
		{
			GetStreamDataRequest getStreamDataRequest = requestBatch.CreateRequest<GetStreamDataRequest>();
			getStreamDataRequest.Input = new GetStreamDataRequest.InputType
			{
				StreamPath = streamPath,
				CoherencyToken = coherencyToken,
				StreamRange = streamRange
			};
		}
		Endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
		List<GetStreamDataResult> list = new List<GetStreamDataResult>();
		foreach (GetStreamDataRequest item in requestBatch.Requests.OfType<GetStreamDataRequest>())
		{
			list.Add(new GetStreamDataResult(item.Output.Data, item.Input.StreamRange, item.Output.StreamLength, item.Output.CoherencyToken));
		}
		return list;
	}

	public async Task<IEnumerable<GetStreamDataResult>> GetStreamDataAsync(StreamPath streamPath, IEnumerable<Range> streamRanges, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		foreach (Range streamRange in streamRanges)
		{
			GetStreamDataRequest getStreamDataRequest = requestBatch.CreateRequest<GetStreamDataRequest>();
			getStreamDataRequest.Input = new GetStreamDataRequest.InputType
			{
				StreamPath = streamPath,
				CoherencyToken = coherencyToken,
				StreamRange = streamRange
			};
		}
		using (CallContext.PauseForThreadSwitch())
		{
			await Endpoint.ExecuteRequestBatchAsync(requestBatch, asyncArgs);
		}
		requestBatch.ThrowIfAnyError();
		List<GetStreamDataResult> results = new List<GetStreamDataResult>();
		foreach (GetStreamDataRequest item in requestBatch.Requests.OfType<GetStreamDataRequest>())
		{
			results.Add(new GetStreamDataResult(item.Output.Data, item.Input.StreamRange, item.Output.StreamLength, item.Output.CoherencyToken));
		}
		return results;
	}

	public GetStreamDataResult GetStreamData(StreamPath streamPath, Range streamRange, Stream destStream, Atom coherencyToken = null)
	{
		throw new NotImplementedException();
	}

	public Task<GetStreamDataResult> GetStreamDataAsync(StreamPath streamPath, Range streamRange, Stream destStream, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		throw new NotImplementedException();
	}

	public void SetStreamData(StreamPath streamPath, ByteData data, bool isDiffGram = false, Atom coherencyToken = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		SetStreamDataRequest setStreamDataRequest = requestBatch.CreateRequest<SetStreamDataRequest>();
		setStreamDataRequest.Input = new SetStreamDataRequest.InputType
		{
			StreamPath = streamPath,
			Data = data.GetAsAtom(),
			IsDiffGram = isDiffGram,
			CoherencyToken = coherencyToken
		};
		Endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
	}

	public async Task SetStreamDataAsync(StreamPath streamPath, ByteData data, bool isDiffGram = false, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		SetStreamDataRequest request = requestBatch.CreateRequest<SetStreamDataRequest>();
		request.Input = new SetStreamDataRequest.InputType
		{
			StreamPath = streamPath,
			Data = data.GetAsAtom(),
			IsDiffGram = isDiffGram,
			CoherencyToken = coherencyToken
		};
		using (CallContext.PauseForThreadSwitch())
		{
			await Endpoint.ExecuteRequestBatchAsync(requestBatch, asyncArgs);
		}
		requestBatch.ThrowIfAnyError();
	}

	public void SetStreamData(IEnumerable<SetStreamData> streamsToSet)
	{
		if (!streamsToSet.Any())
		{
			return;
		}
		foreach (SetStreamData item in streamsToSet)
		{
			RequestBatch requestBatch = new RequestBatch();
			SetStreamDataRequest setStreamDataRequest = requestBatch.CreateRequest<SetStreamDataRequest>();
			setStreamDataRequest.Input = new SetStreamDataRequest.InputType
			{
				StreamPath = item.StreamPath,
				Data = item.Data.GetAsAtom(),
				IsDiffGram = item.IsDiffGram,
				CoherencyToken = item.CoherencyToken,
				ExpectedFinalDataHash = item.ExpectedFinalDataHash
			};
			Endpoint.ExecuteRequestBatch(requestBatch);
			requestBatch.ThrowIfAnyError();
		}
	}

	public async Task SetStreamDataAsync(IEnumerable<SetStreamData> streamsToSet, AsyncArgs asyncArgs = null)
	{
		if (streamsToSet.Any())
		{
			RequestBatch requestBatch = new RequestBatch();
			SetMultipleStreamsDataRequest request = requestBatch.CreateRequest<SetMultipleStreamsDataRequest>();
			request.Input = new SetMultipleStreamsDataRequest.InputType
			{
				StreamsToSet = streamsToSet.ToList()
			};
			using (CallContext.PauseForThreadSwitch())
			{
				await Endpoint.ExecuteRequestBatchAsync(requestBatch, asyncArgs);
			}
			requestBatch.ThrowIfAnyError();
		}
	}

	public ITransacted<Bytes> GetStreamForWrite(StreamPath streamPath)
	{
		throw new NotImplementedException();
	}

	public void RemoveStreams(IEnumerable<Path> paths)
	{
		RequestBatch requestBatch = new RequestBatch();
		RemoveStreamsRequest removeStreamsRequest = requestBatch.CreateRequest<RemoveStreamsRequest>();
		removeStreamsRequest.Input = new RemoveStreamsRequest.InputType
		{
			StreamsToRemove = ImmutableList.ToImmutableList<Path>(paths)
		};
		Endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
	}

	public async Task RemoveStreamsAsync(IEnumerable<Path> paths, AsyncArgs asyncArgs = null)
	{
		RequestBatch requestBatch = new RequestBatch();
		RemoveStreamsRequest request = requestBatch.CreateRequest<RemoveStreamsRequest>();
		request.Input = new RemoveStreamsRequest.InputType
		{
			StreamsToRemove = ImmutableList.ToImmutableList<Path>(paths)
		};
		using (CallContext.PauseForThreadSwitch())
		{
			await Endpoint.ExecuteRequestBatchAsync(requestBatch, asyncArgs);
		}
		requestBatch.ThrowIfAnyError();
	}

	public UpdateSessionStatus CreateStreamUpdateSession(StreamPath streamPath, ArrayGuid sessionId, Atom coherencyToken = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		CreateStreamUpdateSessionRequest createStreamUpdateSessionRequest = requestBatch.CreateRequest<CreateStreamUpdateSessionRequest>();
		createStreamUpdateSessionRequest.Input = new CreateStreamUpdateSessionRequest.InputType
		{
			StreamPath = streamPath,
			SessionId = sessionId,
			CoherencyToken = coherencyToken
		};
		Endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
		return createStreamUpdateSessionRequest.Output.UpdateSessionStatus;
	}

	public async Task<UpdateSessionStatus> CreateStreamUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		CreateStreamUpdateSessionRequest request = requestBatch.CreateRequest<CreateStreamUpdateSessionRequest>();
		request.Input = new CreateStreamUpdateSessionRequest.InputType
		{
			StreamPath = streamPath,
			SessionId = sessionId,
			CoherencyToken = coherencyToken
		};
		using (CallContext.PauseForThreadSwitch())
		{
			await Endpoint.ExecuteRequestBatchAsync(requestBatch, asyncArgs);
		}
		requestBatch.ThrowIfAnyError();
		return request.Output.UpdateSessionStatus;
	}

	public ulong StreamFragmentUpdate(StreamPath streamPath, ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		StreamFragmentUpdateRequest streamFragmentUpdateRequest = requestBatch.CreateRequest<StreamFragmentUpdateRequest>();
		streamFragmentUpdateRequest.Input = new StreamFragmentUpdateRequest.InputType
		{
			StreamPath = streamPath,
			SessionId = sessionId,
			StreamRange = streamRange,
			Data = data.GetAsAtom(),
			ExpectedFinalLength = expectedFinalLength,
			IsDiffGram = isDiffGram,
			CoherencyToken = coherencyToken
		};
		Endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
		return streamFragmentUpdateRequest.Output.StreamLengthSoFar;
	}

	public async Task<ulong> StreamFragmentUpdateAsync(StreamPath streamPath, ArrayGuid sessionId, Range streamRange, ByteData data, ulong? expectedFinalLength = null, bool isDiffGram = false, Atom coherencyToken = null, AsyncArgs asyncArgs = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		StreamFragmentUpdateRequest request = requestBatch.CreateRequest<StreamFragmentUpdateRequest>();
		request.Input = new StreamFragmentUpdateRequest.InputType
		{
			StreamPath = streamPath,
			SessionId = sessionId,
			StreamRange = streamRange,
			Data = data.GetAsAtom(),
			ExpectedFinalLength = expectedFinalLength,
			IsDiffGram = isDiffGram,
			CoherencyToken = coherencyToken
		};
		using (CallContext.PauseForThreadSwitch())
		{
			await Endpoint.ExecuteRequestBatchAsync(requestBatch, asyncArgs);
		}
		requestBatch.ThrowIfAnyError();
		return request.Output.StreamLengthSoFar;
	}

	public void CommitUpdateSession(StreamPath streamPath, ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		CommitStreamUpdateRequest commitStreamUpdateRequest = requestBatch.CreateRequest<CommitStreamUpdateRequest>();
		commitStreamUpdateRequest.Input = new CommitStreamUpdateRequest.InputType
		{
			StreamPath = streamPath,
			SessionId = sessionId,
			ExpectedLength = expectedLength,
			CoherencyToken = coherencyToken,
			ExpectedFinalDataHash = expectedFinalDataHash
		};
		Endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
	}

	public async Task CommitUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, ulong? expectedLength = null, Atom coherencyToken = null, FileHash expectedFinalDataHash = null, AsyncArgs asyncArgs = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		CommitStreamUpdateRequest request = requestBatch.CreateRequest<CommitStreamUpdateRequest>();
		request.Input = new CommitStreamUpdateRequest.InputType
		{
			StreamPath = streamPath,
			SessionId = sessionId,
			ExpectedLength = expectedLength,
			CoherencyToken = coherencyToken,
			ExpectedFinalDataHash = expectedFinalDataHash
		};
		using (CallContext.PauseForThreadSwitch())
		{
			await Endpoint.ExecuteRequestBatchAsync(requestBatch, asyncArgs);
		}
		requestBatch.ThrowIfAnyError();
	}

	public void AbortUpdateSession(StreamPath streamPath, ArrayGuid sessionId)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		AbortStreamUpdateRequest abortStreamUpdateRequest = requestBatch.CreateRequest<AbortStreamUpdateRequest>();
		abortStreamUpdateRequest.Input = new AbortStreamUpdateRequest.InputType
		{
			StreamPath = streamPath,
			SessionId = sessionId
		};
		Endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
	}

	public async Task AbortUpdateSessionAsync(StreamPath streamPath, ArrayGuid sessionId, AsyncArgs asyncArgs = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		AbortStreamUpdateRequest request = requestBatch.CreateRequest<AbortStreamUpdateRequest>();
		request.Input = new AbortStreamUpdateRequest.InputType
		{
			StreamPath = streamPath,
			SessionId = sessionId
		};
		using (CallContext.PauseForThreadSwitch())
		{
			await Endpoint.ExecuteRequestBatchAsync(requestBatch, asyncArgs);
		}
		requestBatch.ThrowIfAnyError();
	}

	public UpdateSessionStatus GetUpdateSessionStatus(StreamPath streamPath, ArrayGuid sessionId)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		GetStreamUpdateStatusRequest getStreamUpdateStatusRequest = requestBatch.CreateRequest<GetStreamUpdateStatusRequest>();
		getStreamUpdateStatusRequest.Input = new GetStreamUpdateStatusRequest.InputType
		{
			StreamPath = streamPath,
			SessionId = sessionId
		};
		Endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
		return getStreamUpdateStatusRequest.Output.UpdateSessionStatus;
	}

	public async Task<UpdateSessionStatus> GetUpdateSessionStatusAsync(StreamPath streamPath, ArrayGuid sessionId, AsyncArgs asyncArgs = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		GetStreamUpdateStatusRequest request = requestBatch.CreateRequest<GetStreamUpdateStatusRequest>();
		request.Input = new GetStreamUpdateStatusRequest.InputType
		{
			StreamPath = streamPath,
			SessionId = sessionId
		};
		using (CallContext.PauseForThreadSwitch())
		{
			await Endpoint.ExecuteRequestBatchAsync(requestBatch, asyncArgs);
		}
		requestBatch.ThrowIfAnyError();
		return request.Output.UpdateSessionStatus;
	}

	public Manifest GetStreamManifest(StreamPath streamPath, UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		GetStreamManifestRequest getStreamManifestRequest = requestBatch.CreateRequest<GetStreamManifestRequest>();
		getStreamManifestRequest.Input = new GetStreamManifestRequest.InputType
		{
			StreamPath = streamPath,
			AnalysisType = analysisType,
			CoherencyToken = coherencyToken
		};
		Endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
		return getStreamManifestRequest.Output.Manifest;
	}

	public async Task<Manifest> GetStreamManifestAsync(StreamPath streamPath, UnitOfChangeAnalysis.AnalysisTypes analysisType, Atom coherencyToken, AsyncArgs asyncArgs = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		GetStreamManifestRequest request = requestBatch.CreateRequest<GetStreamManifestRequest>();
		request.Input = new GetStreamManifestRequest.InputType
		{
			StreamPath = streamPath,
			AnalysisType = analysisType,
			CoherencyToken = coherencyToken
		};
		using (CallContext.PauseForThreadSwitch())
		{
			await Endpoint.ExecuteRequestBatchAsync(requestBatch, asyncArgs);
		}
		requestBatch.ThrowIfAnyError();
		return request.Output.Manifest;
	}

	public DiffGram GetStreamDiffGram(StreamPath streamPath, Manifest manifest)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		GetStreamDiffGramRequest getStreamDiffGramRequest = requestBatch.CreateRequest<GetStreamDiffGramRequest>();
		getStreamDiffGramRequest.Input = new GetStreamDiffGramRequest.InputType
		{
			StreamPath = streamPath,
			Manifest = manifest
		};
		Endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
		return getStreamDiffGramRequest.Output.DiffGram;
	}

	public async Task<DiffGram> GetStreamDiffGramAsync(StreamPath streamPath, Manifest manifest, AsyncArgs asyncArgs = null)
	{
		streamPath = streamPath ?? StreamPath.Content;
		RequestBatch requestBatch = new RequestBatch();
		GetStreamDiffGramRequest request = requestBatch.CreateRequest<GetStreamDiffGramRequest>();
		request.Input = new GetStreamDiffGramRequest.InputType
		{
			StreamPath = streamPath,
			Manifest = manifest
		};
		using (CallContext.PauseForThreadSwitch())
		{
			await Endpoint.ExecuteRequestBatchAsync(requestBatch, asyncArgs);
		}
		requestBatch.ThrowIfAnyError();
		return request.Output.DiffGram;
	}
}
