namespace Cobalt;

public class EditorsTableProcessor : EditorsTableRequestProcessor
{
	private readonly HostLockingStore _hostLockingStore;

	public EditorsTableProcessor(HostLockingStore hostLockingStore)
	{
		_hostLockingStore = hostLockingStore;
	}

	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.EditorsTable;
	}

	protected override void OnExecuteRequest(Request request)
	{
		request.OutputObject = HandleRequest(request);
		request.SetCompletedSuccessfully();
	}

	private OutputData HandleRequest(Request request)
	{
		if (request is JoinEditingSessionRequest joinEditingSessionRequest)
		{
			return _hostLockingStore.HandleJoinEditingSession(joinEditingSessionRequest.Input);
		}
		if (request is RefreshEditingSessionRequest refreshEditingSessionRequest)
		{
			return _hostLockingStore.HandleRefreshEditingSession(refreshEditingSessionRequest.Input);
		}
		if (request is LeaveEditingSessionRequest leaveEditingSessionRequest)
		{
			return _hostLockingStore.HandleLeaveEditingSession(leaveEditingSessionRequest.Input);
		}
		if (request is UpdateEditorMetadataRequest updateEditorMetadataRequest)
		{
			return _hostLockingStore.HandleUpdateEditorMetadata(updateEditorMetadataRequest.Input);
		}
		if (request is RemoveEditorMetadataRequest removeEditorMetadataRequest)
		{
			return _hostLockingStore.HandleRemoveEditorMetadata(removeEditorMetadataRequest.Input);
		}
		if (request is EnumerateEditorsRequest enumerateEditorsRequest)
		{
			return _hostLockingStore.HandleEnumerateEditors(enumerateEditorsRequest.Input);
		}
		if (request is EditorsPropertyCheckRequest editorsPropertyCheckRequest)
		{
			return _hostLockingStore.HandleEditorsPropertyCheck(editorsPropertyCheckRequest.Input);
		}
		throw new ErrorExceptionTag(34994259u, ErrorValue.RequestNotSupported);
	}
}
