namespace Cobalt;

public class DocMetaInfoAndVersionProcessor : DocMetaInfoAndVersionRequestProcessor
{
	private readonly HostLockingStore _hostLockingStore;

	public DocMetaInfoAndVersionProcessor(HostLockingStore hostLockingStore)
	{
		_hostLockingStore = hostLockingStore;
	}

	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.DocMetaInfoAndVersions;
	}

	protected override void OnExecuteRequest(Request request)
	{
		request.OutputObject = HandleRequest(request);
		request.SetCompletedSuccessfully();
	}

	private OutputData HandleRequest(Request request)
	{
		if (request is DocMetaInfoRequest docMetaInfoRequest)
		{
			return _hostLockingStore.HandleDocMetaInfo(docMetaInfoRequest.Input);
		}
		if (request is VersionsRequest versionsRequest)
		{
			return _hostLockingStore.HandleVersions(versionsRequest.Input);
		}
		throw new ErrorExceptionTag(23658949u, ErrorValue.RequestNotSupported);
	}
}
