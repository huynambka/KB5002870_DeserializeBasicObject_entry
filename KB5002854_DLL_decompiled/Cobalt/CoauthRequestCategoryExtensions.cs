namespace Cobalt;

public static class CoauthRequestCategoryExtensions
{
	public static WhoAmIRequest WhoAmI(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<WhoAmIRequest>();
	}

	public static ServerTimeRequest ServerTime(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<ServerTimeRequest>();
	}

	public static CheckExclusiveLockAvailabilityRequest CheckExclusiveLockAvailability(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<CheckExclusiveLockAvailabilityRequest>();
	}

	public static GetExclusiveLockRequest GetExclusiveLock(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<GetExclusiveLockRequest>();
	}

	public static RefreshExclusiveLockRequest RefreshExclusiveLock(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<RefreshExclusiveLockRequest>();
	}

	public static ReleaseExclusiveLockRequest ReleaseExclusiveLock(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<ReleaseExclusiveLockRequest>();
	}

	public static ConvertExclusiveLockWithCoauthTransitionRequest ConvertExclusiveLockWithCoauthTransition(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<ConvertExclusiveLockWithCoauthTransitionRequest>();
	}

	public static ConvertExclusiveLockToSchemaLockRequest ConvertExclusiveLockToSchemaLock(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<ConvertExclusiveLockToSchemaLockRequest>();
	}

	public static CheckSchemaLockAvailabilityRequest CheckSchemaLockAvailability(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<CheckSchemaLockAvailabilityRequest>();
	}

	public static GetSchemaLockRequest GetSchemaLock(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<GetSchemaLockRequest>();
	}

	public static RefreshSchemaLockRequest RefreshSchemaLock(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<RefreshSchemaLockRequest>();
	}

	public static ReleaseSchemaLockRequest ReleaseSchemaLock(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<ReleaseSchemaLockRequest>();
	}

	public static ConvertSchemaLockToExclusiveLockRequest ConvertSchemaLockToExclusiveLock(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<ConvertSchemaLockToExclusiveLockRequest>();
	}

	public static CheckCoauthLockAvailabilityRequest CheckCoauthLockAvailability(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<CheckCoauthLockAvailabilityRequest>();
	}

	public static ConvertCoauthLockToExclusiveLockRequest ConvertCoauthLockToExclusiveLock(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<ConvertCoauthLockToExclusiveLockRequest>();
	}

	public static JoinCoauthoringRequest JoinCoauthoring(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<JoinCoauthoringRequest>();
	}

	public static ExitCoauthoringRequest ExitCoauthoring(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<ExitCoauthoringRequest>();
	}

	public static GetCoauthoringStatusRequest GetCoauthoringStatus(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<GetCoauthoringStatusRequest>();
	}

	public static RefreshCoauthoringSessionRequest RefreshCoauthoringSession(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<RefreshCoauthoringSessionRequest>();
	}

	public static MarkCoauthTransitionCompleteRequest MarkCoauthTransitionComplete(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<MarkCoauthTransitionCompleteRequest>();
	}

	public static LockStatusRequest LockStatus(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<LockStatusRequest>();
	}
}
