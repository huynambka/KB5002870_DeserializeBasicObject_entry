namespace Cobalt;

public class CoauthExtensionsProcessor : CoauthExtensionsRequestProcessor
{
	private readonly HostLockingStore _hostLockingStore;

	public CoauthExtensionsProcessor(HostLockingStore hostLockingStore)
	{
		_hostLockingStore = hostLockingStore;
	}

	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.CoauthExtensions;
	}

	protected override void OnExecuteRequest(Request request)
	{
		if (request is AmIAloneRequest amIAloneRequest)
		{
			amIAloneRequest.Output = _hostLockingStore.HandleAmIAlone(amIAloneRequest.Input);
			request.SetCompletedSuccessfully();
		}
		else
		{
			request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported));
		}
	}
}
