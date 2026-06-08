using System;
using System.Collections.Generic;

namespace Cobalt;

public class CoauthProcessor : CoauthRequestProcessor
{
	private delegate OutputData RequestHandlerDelegate(Request request, HostLockingStore hostLockingStore);

	private readonly HostLockingStore _hostLockingStore;

	private static readonly Dictionary<Type, RequestHandlerDelegate> Handlers = new Dictionary<Type, RequestHandlerDelegate>
	{
		{
			typeof(WhoAmIRequest),
			HandleWhoAmI
		},
		{
			typeof(ServerTimeRequest),
			HandleServerTime
		},
		{
			typeof(LockStatusRequest),
			HandleLockStatus
		},
		{
			typeof(GetExclusiveLockRequest),
			HandleGetExclusiveLock
		},
		{
			typeof(RefreshExclusiveLockRequest),
			HandleRefreshExclusiveLock
		},
		{
			typeof(ReleaseExclusiveLockRequest),
			HandleReleaseExclusiveLock
		},
		{
			typeof(CheckExclusiveLockAvailabilityRequest),
			HandleCheckExclusiveLockAvailability
		},
		{
			typeof(ConvertExclusiveLockToSchemaLockRequest),
			HandleConvertExclusiveLockToSchemaLock
		},
		{
			typeof(ConvertExclusiveLockWithCoauthTransitionRequest),
			HandleConvertExclusiveLockWithCoauthTransition
		},
		{
			typeof(GetSchemaLockRequest),
			HandleGetSchemaLock
		},
		{
			typeof(ReleaseSchemaLockRequest),
			HandleReleaseSchemaLock
		},
		{
			typeof(RefreshSchemaLockRequest),
			HandleRefreshSchemaLock
		},
		{
			typeof(ConvertSchemaLockToExclusiveLockRequest),
			HandleConvertSchemaLockToExclusiveLock
		},
		{
			typeof(CheckSchemaLockAvailabilityRequest),
			HandleCheckSchemaLockAvailability
		},
		{
			typeof(JoinCoauthoringRequest),
			HandleJoinCoauthoring
		},
		{
			typeof(ExitCoauthoringRequest),
			HandleExitCoauthoring
		},
		{
			typeof(RefreshCoauthoringSessionRequest),
			HandleRefreshCoauthoring
		},
		{
			typeof(ConvertCoauthLockToExclusiveLockRequest),
			HandleConvertCoauthLockToExclusiveLock
		},
		{
			typeof(CheckCoauthLockAvailabilityRequest),
			HandleCheckCoauthLockAvailability
		},
		{
			typeof(MarkCoauthTransitionCompleteRequest),
			HandleMarkCoauthTransitionComplete
		},
		{
			typeof(GetCoauthoringStatusRequest),
			HandleGetCoauthoringStatus
		}
	};

	public CoauthProcessor(HostLockingStore hostLockingStore)
	{
		_hostLockingStore = hostLockingStore;
	}

	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.Coauth;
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
			throw new ErrorExceptionTag(23658948u, ErrorValue.RequestNotSupported);
		}
		return value(request, _hostLockingStore);
	}

	private static OutputData HandleWhoAmI(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleWhoAmI(r.InputObject as WhoAmIRequest.InputType);
	}

	private static OutputData HandleServerTime(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleServerTime(r.InputObject as ServerTimeRequest.InputType);
	}

	private static OutputData HandleLockStatus(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleLockStatus(r.InputObject as LockStatusRequest.InputType);
	}

	private static OutputData HandleGetExclusiveLock(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleGetExclusiveLock(r.InputObject as GetExclusiveLockRequest.InputType);
	}

	private static OutputData HandleRefreshExclusiveLock(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleRefreshExclusiveLock(r.InputObject as RefreshExclusiveLockRequest.InputType);
	}

	private static OutputData HandleReleaseExclusiveLock(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleReleaseExclusiveLock(r.InputObject as ReleaseExclusiveLockRequest.InputType);
	}

	private static OutputData HandleCheckExclusiveLockAvailability(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleCheckExclusiveLockAvailability(r.InputObject as CheckExclusiveLockAvailabilityRequest.InputType);
	}

	private static OutputData HandleConvertExclusiveLockToSchemaLock(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleConvertExclusiveLockToSchemaLock(r.InputObject as ConvertExclusiveLockToSchemaLockRequest.InputType, MajorVersion(r), MinorVersion(r));
	}

	private static OutputData HandleConvertExclusiveLockWithCoauthTransition(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleConvertExclusiveLockWithCoauthTransition(r.InputObject as ConvertExclusiveLockWithCoauthTransitionRequest.InputType, MajorVersion(r), MinorVersion(r));
	}

	private static OutputData HandleGetSchemaLock(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleGetSchemaLock(r.InputObject as GetSchemaLockRequest.InputType, MajorVersion(r), MinorVersion(r));
	}

	private static OutputData HandleReleaseSchemaLock(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleReleaseSchemaLock(r.InputObject as ReleaseSchemaLockRequest.InputType, MajorVersion(r), MinorVersion(r));
	}

	private static OutputData HandleRefreshSchemaLock(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleRefreshSchemaLock(r.InputObject as RefreshSchemaLockRequest.InputType, MajorVersion(r), MinorVersion(r));
	}

	private static OutputData HandleConvertSchemaLockToExclusiveLock(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleConvertSchemaLockToExclusiveLock(r.InputObject as ConvertSchemaLockToExclusiveLockRequest.InputType);
	}

	private static OutputData HandleCheckSchemaLockAvailability(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleCheckSchemaLockAvailability(r.InputObject as CheckSchemaLockAvailabilityRequest.InputType);
	}

	private static OutputData HandleJoinCoauthoring(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleJoinCoauthoring(r.InputObject as JoinCoauthoringRequest.InputType, MajorVersion(r), MinorVersion(r));
	}

	private static OutputData HandleExitCoauthoring(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleExitCoauthoring(r.InputObject as ExitCoauthoringRequest.InputType, MajorVersion(r), MinorVersion(r));
	}

	private static OutputData HandleRefreshCoauthoring(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleRefreshCoauthoring(r.InputObject as RefreshCoauthoringSessionRequest.InputType, MajorVersion(r), MinorVersion(r));
	}

	private static OutputData HandleConvertCoauthLockToExclusiveLock(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleConvertCoauthLockToExclusiveLock(r.InputObject as ConvertCoauthLockToExclusiveLockRequest.InputType);
	}

	private static OutputData HandleCheckCoauthLockAvailability(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleCheckCoauthLockAvailability(r.InputObject as CheckCoauthLockAvailabilityRequest.InputType);
	}

	private static OutputData HandleMarkCoauthTransitionComplete(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleMarkCoauthTransitionComplete(r.InputObject as MarkCoauthTransitionCompleteRequest.InputType);
	}

	private static OutputData HandleGetCoauthoringStatus(Request r, HostLockingStore hostLockingStore)
	{
		return hostLockingStore.HandleGetCoauthoringStatus(r.InputObject as GetCoauthoringStatusRequest.InputType);
	}

	private static int MajorVersion(Request r)
	{
		int result = 2;
		if (r.RequestBatchOptions.HasOption<GenericRequestBatchOption>())
		{
			result = r.GenericRequestBatchOption.Input.ClientProtocolVersionNumber.MajorVersion;
		}
		return result;
	}

	private static int MinorVersion(Request r)
	{
		int result = 2;
		if (r.RequestBatchOptions.HasOption<GenericRequestBatchOption>())
		{
			result = r.GenericRequestBatchOption.Input.ClientProtocolVersionNumber.MinorVersion;
		}
		return result;
	}
}
