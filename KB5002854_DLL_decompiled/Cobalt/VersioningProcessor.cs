namespace Cobalt;

public class VersioningProcessor : VersioningRequestsProcessor
{
	private readonly HostLockingStore _hostLockingStore;

	public VersioningProcessor(HostLockingStore hostLockingStore)
	{
		_hostLockingStore = hostLockingStore;
	}

	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.Versioning;
	}

	protected override void OnExecuteRequest(Request request)
	{
		request.OutputObject = HandleRequest(request);
		request.SetCompletedSuccessfully();
	}

	public OutputData HandleRequest(Request request)
	{
		if (_hostLockingStore == null)
		{
			throw new ErrorExceptionTag(23658950u, ErrorValue.RequestNotSupported);
		}
		if (request is GetVersionListRequest getVersionListRequest)
		{
			return _hostLockingStore.HandleGetVersionList(getVersionListRequest.Input);
		}
		if (request is RestoreVersionRequest restoreVersionRequest)
		{
			return _hostLockingStore.HandleRestoreVersion(restoreVersionRequest.Input);
		}
		throw new ErrorExceptionTag(23658951u, ErrorValue.RequestNotSupported);
	}
}
