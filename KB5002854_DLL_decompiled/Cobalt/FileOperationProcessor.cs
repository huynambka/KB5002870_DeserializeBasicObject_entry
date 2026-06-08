using System;
using System.Collections.Generic;

namespace Cobalt;

public class FileOperationProcessor : FileOperationRequestProcessor
{
	private delegate OutputData RequestHandlerDelegate(Request request, HostLockingStore hostLockingStore);

	private readonly HostLockingStore _hostLockingStore;

	private static readonly Dictionary<Type, RequestHandlerDelegate> Handlers = new Dictionary<Type, RequestHandlerDelegate>
	{
		{
			typeof(RenameFileRequest),
			HandleRename
		},
		{
			typeof(DeleteFileRequest),
			HandleDelete
		}
	};

	public FileOperationProcessor(HostLockingStore hostLockingStore)
	{
		_hostLockingStore = hostLockingStore;
	}

	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.FileOperation;
	}

	protected override void OnExecuteRequest(Request request)
	{
		request.OutputObject = HandleRequest(request);
		request.SetCompletedSuccessfully();
	}

	public OutputData HandleRequest(Request request)
	{
		if (!Handlers.TryGetValue(request.GetType(), out var value))
		{
			throw new ErrorExceptionTag(34436618u, ErrorValue.RequestNotSupported);
		}
		return value(request, _hostLockingStore);
	}

	private static OutputData HandleRename(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleRename(r.InputObject as RenameFileRequest.InputType);
	}

	private static OutputData HandleDelete(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleDelete(r.InputObject as DeleteFileRequest.InputType);
	}
}
