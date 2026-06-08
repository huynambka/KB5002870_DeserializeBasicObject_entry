using System.Collections.Generic;
using System.Linq;

namespace Cobalt.StreamStorage;

public sealed class StreamStorageProcessor : RequestExecutor
{
	private readonly IStreamStorage _streamStorage;

	private readonly ScopePath _onlyForScopePath;

	public StreamStorageProcessor(IStreamStorage streamStorage, ScopePath onlyForScopePath = null)
	{
		_streamStorage = streamStorage;
		_onlyForScopePath = onlyForScopePath ?? ScopePath.Root;
	}

	public override bool HandlesRequest(Request request)
	{
		if (request is EnumerateStreamsRequest)
		{
			return ((EnumerateStreamsRequest)request).Input.ScopePath.IsUnderOrEqual(_onlyForScopePath);
		}
		if (request is GetStreamInfoRequest)
		{
			return ((IEnumerable<Path>)((GetStreamInfoRequest)request).Input.StreamOrScopePaths).Any((Path x) => x.IsUnderOrEqual(_onlyForScopePath));
		}
		if (request is GetStreamDataRequest)
		{
			return IsStreamPathUnderHandledScope(((GetStreamDataRequest)request).Input.StreamPath);
		}
		if (request is SetStreamDataRequest)
		{
			return IsStreamPathUnderHandledScope(((SetStreamDataRequest)request).Input.StreamPath);
		}
		if (request is SetMultipleStreamsDataRequest)
		{
			return SetMultipleStreamsDataRequest.GetScopeForStreams(((SetMultipleStreamsDataRequest)request).Input).IsUnderOrEqual(_onlyForScopePath);
		}
		if (request is RemoveStreamsRequest)
		{
			return ((IEnumerable<Path>)((RemoveStreamsRequest)request).Input.StreamsToRemove).Any((Path x) => x.IsUnderOrEqual(_onlyForScopePath));
		}
		if (request is CreateStreamUpdateSessionRequest)
		{
			return IsStreamPathUnderHandledScope(((CreateStreamUpdateSessionRequest)request).Input.StreamPath);
		}
		if (request is StreamFragmentUpdateRequest)
		{
			return IsStreamPathUnderHandledScope(((StreamFragmentUpdateRequest)request).Input.StreamPath);
		}
		if (request is CommitStreamUpdateRequest)
		{
			return IsStreamPathUnderHandledScope(((CommitStreamUpdateRequest)request).Input.StreamPath);
		}
		if (request is AbortStreamUpdateRequest)
		{
			return IsStreamPathUnderHandledScope(((AbortStreamUpdateRequest)request).Input.StreamPath);
		}
		if (request is GetStreamUpdateStatusRequest)
		{
			return IsStreamPathUnderHandledScope(((GetStreamUpdateStatusRequest)request).Input.StreamPath);
		}
		if (request is GetStreamManifestRequest)
		{
			return IsStreamPathUnderHandledScope(((GetStreamManifestRequest)request).Input.StreamPath);
		}
		if (request is GetStreamDiffGramRequest)
		{
			return IsStreamPathUnderHandledScope(((GetStreamDiffGramRequest)request).Input.StreamPath);
		}
		return false;
	}

	private bool IsStreamPathUnderHandledScope(StreamPath streamPath)
	{
		streamPath = streamPath ?? StreamPath.Content;
		return streamPath.IsUnderOrEqual(_onlyForScopePath);
	}

	private void EnumerateStreamsRequestHandler(EnumerateStreamsRequest request)
	{
		request.Output = new EnumerateStreamsRequest.OutputType
		{
			StreamPaths = _streamStorage.EnumerateStreams(request.Input.ScopePath)
		};
		request.SetCompletedSuccessfully();
	}

	private void GetStreamInfoRequestHandler(GetStreamInfoRequest request)
	{
		request.Output = new GetStreamInfoRequest.OutputType
		{
			StreamInfos = _streamStorage.GetStreamInfo((IEnumerable<Path>)request.Input.StreamOrScopePaths)
		};
		request.SetCompletedSuccessfully();
	}

	private void GetStreamDataRequestHandler(GetStreamDataRequest request)
	{
		GetStreamDataResult streamData = _streamStorage.GetStreamData(request.Input.StreamPath ?? StreamPath.Content, request.Input.StreamRange, request.Input.CoherencyToken);
		request.Output = new GetStreamDataRequest.OutputType
		{
			Data = streamData.Data,
			StreamLength = streamData.StreamLength,
			CoherencyToken = streamData.CoherencyToken
		};
		request.SetCompletedSuccessfully();
	}

	private void SetStreamDataRequestHandler(SetStreamDataRequest request)
	{
		_streamStorage.SetStreamData(request.Input.StreamPath ?? StreamPath.Content, request.Input.Data, request.Input.IsDiffGram, request.Input.CoherencyToken, request.Input.ExpectedFinalDataHash);
		request.SetCompletedSuccessfully();
	}

	private void SetMultipleStreamsDataRequestHandler(SetMultipleStreamsDataRequest request)
	{
		_streamStorage.SetStreamData(request.Input.StreamsToSet);
		request.SetCompletedSuccessfully();
	}

	private void RemoveStreamsRequestHandler(RemoveStreamsRequest request)
	{
		_streamStorage.RemoveStreams((IEnumerable<Path>)request.Input.StreamsToRemove);
		request.SetCompletedSuccessfully();
	}

	private void CreateStreamUpdateSessionRequestHandler(CreateStreamUpdateSessionRequest request)
	{
		request.Output = new CreateStreamUpdateSessionRequest.OutputType
		{
			UpdateSessionStatus = _streamStorage.CreateStreamUpdateSession(request.Input.StreamPath ?? StreamPath.Content, request.Input.SessionId, request.Input.CoherencyToken)
		};
		request.SetCompletedSuccessfully();
	}

	private void StreamFragmentUpdateRequestHandler(StreamFragmentUpdateRequest request)
	{
		request.Output = new StreamFragmentUpdateRequest.OutputType
		{
			StreamLengthSoFar = _streamStorage.StreamFragmentUpdate(request.Input.StreamPath ?? StreamPath.Content, request.Input.SessionId, request.Input.StreamRange, request.Input.Data, request.Input.ExpectedFinalLength, request.Input.IsDiffGram)
		};
		request.SetCompletedSuccessfully();
	}

	private void CommitStreamUpdateRequestHandler(CommitStreamUpdateRequest request)
	{
		_streamStorage.CommitUpdateSession(request.Input.StreamPath ?? StreamPath.Content, request.Input.SessionId, request.Input.ExpectedLength, request.Input.CoherencyToken, request.Input.ExpectedFinalDataHash);
		request.SetCompletedSuccessfully();
	}

	private void AbortStreamUpdateRequestHandler(AbortStreamUpdateRequest request)
	{
		_streamStorage.AbortUpdateSession(request.Input.StreamPath ?? StreamPath.Content, request.Input.SessionId);
		request.SetCompletedSuccessfully();
	}

	private void GetStreamUpdateStatusRequestHandler(GetStreamUpdateStatusRequest request)
	{
		request.Output = new GetStreamUpdateStatusRequest.OutputType
		{
			UpdateSessionStatus = _streamStorage.GetUpdateSessionStatus(request.Input.StreamPath ?? StreamPath.Content, request.Input.SessionId)
		};
		request.SetCompletedSuccessfully();
	}

	private void GetStreamManifestRequestHandler(GetStreamManifestRequest request)
	{
		request.Output = new GetStreamManifestRequest.OutputType
		{
			Manifest = _streamStorage.GetStreamManifest(request.Input.StreamPath ?? StreamPath.Content, request.Input.AnalysisType, request.Input.CoherencyToken)
		};
		request.SetCompletedSuccessfully();
	}

	private void GetStreamDiffGramRequestHandler(GetStreamDiffGramRequest request)
	{
		request.Output = new GetStreamDiffGramRequest.OutputType
		{
			DiffGram = _streamStorage.GetStreamDiffGram(request.Input.StreamPath ?? StreamPath.Content, request.Input.Manifest)
		};
		request.SetCompletedSuccessfully();
	}

	protected override void OnExecuteRequest(Request request)
	{
		if (request is EnumerateStreamsRequest request2)
		{
			EnumerateStreamsRequestHandler(request2);
			return;
		}
		if (request is GetStreamInfoRequest request3)
		{
			GetStreamInfoRequestHandler(request3);
			return;
		}
		if (request is GetStreamDataRequest request4)
		{
			GetStreamDataRequestHandler(request4);
			return;
		}
		if (request is SetStreamDataRequest streamDataRequestHandler)
		{
			SetStreamDataRequestHandler(streamDataRequestHandler);
			return;
		}
		if (request is SetMultipleStreamsDataRequest multipleStreamsDataRequestHandler)
		{
			SetMultipleStreamsDataRequestHandler(multipleStreamsDataRequestHandler);
			return;
		}
		if (request is RemoveStreamsRequest request5)
		{
			RemoveStreamsRequestHandler(request5);
			return;
		}
		if (request is CreateStreamUpdateSessionRequest request6)
		{
			CreateStreamUpdateSessionRequestHandler(request6);
			return;
		}
		if (request is StreamFragmentUpdateRequest request7)
		{
			StreamFragmentUpdateRequestHandler(request7);
			return;
		}
		if (request is CommitStreamUpdateRequest request8)
		{
			CommitStreamUpdateRequestHandler(request8);
			return;
		}
		if (request is AbortStreamUpdateRequest request9)
		{
			AbortStreamUpdateRequestHandler(request9);
			return;
		}
		if (request is GetStreamUpdateStatusRequest request10)
		{
			GetStreamUpdateStatusRequestHandler(request10);
			return;
		}
		if (request is GetStreamManifestRequest request11)
		{
			GetStreamManifestRequestHandler(request11);
		}
		if (request is GetStreamDiffGramRequest request12)
		{
			GetStreamDiffGramRequestHandler(request12);
		}
	}
}
