namespace Microsoft.FileServices;

public sealed class MonitoringData
{
	public string APIName { get; private set; }

	public uint AccessDeniedExceptionTag { get; private set; }

	public uint ActivityLimitReachedExceptionTag { get; private set; }

	public uint AuthenticationPolicyEnforcedExceptionTag { get; private set; }

	public uint BadArgumentExceptionTag { get; private set; }

	public uint GeneralExceptionTag { get; private set; }

	public uint InvalidRangeExceptionTag { get; private set; }

	public uint InvalidRequestExceptionTag { get; private set; }

	public uint ItemNotFoundExceptionTag { get; private set; }

	public uint MalwareDetectedExceptionTag { get; private set; }

	public uint NameAlreadyExistsExceptionTag { get; private set; }

	public uint NotAllowedExceptionTag { get; private set; }

	public uint NotSupportedExceptionTag { get; private set; }

	public uint QuotaLimitReachedExceptionTag { get; private set; }

	public uint ResourceModifiedExceptionTag { get; private set; }

	public uint ResyncRequiredExceptionTag { get; private set; }

	public uint ServiceNotAvailableExceptionTag { get; private set; }

	public uint UnauthenticatedExceptionTag { get; private set; }

	public uint ResourceLockedExceptionTag { get; private set; }

	public MonitoringData(string apiName)
	{
		APIName = apiName;
	}

	public MonitoringData(string apiName, uint accessDenied, uint activityLimitReached, uint authenticationPolicyEnforced, uint badArgument, uint general, uint invalidRange, uint invalidRequest, uint itemNotFound, uint malwareDetected, uint nameAlreadyExists, uint notAllowed, uint notSupported, uint quotaLimitReached, uint resourceModified, uint resyncRequired, uint serviceNotAvailable, uint unauthenticated, uint resourceLocked)
	{
		APIName = apiName;
		AccessDeniedExceptionTag = accessDenied;
		ActivityLimitReachedExceptionTag = activityLimitReached;
		AuthenticationPolicyEnforcedExceptionTag = authenticationPolicyEnforced;
		BadArgumentExceptionTag = badArgument;
		GeneralExceptionTag = general;
		InvalidRangeExceptionTag = invalidRange;
		InvalidRequestExceptionTag = invalidRequest;
		ItemNotFoundExceptionTag = itemNotFound;
		MalwareDetectedExceptionTag = malwareDetected;
		NameAlreadyExistsExceptionTag = nameAlreadyExists;
		NotAllowedExceptionTag = notAllowed;
		NotSupportedExceptionTag = notSupported;
		QuotaLimitReachedExceptionTag = quotaLimitReached;
		ResourceModifiedExceptionTag = resourceModified;
		ResyncRequiredExceptionTag = resyncRequired;
		ServiceNotAvailableExceptionTag = serviceNotAvailable;
		UnauthenticatedExceptionTag = unauthenticated;
		ResourceLockedExceptionTag = resourceLocked;
	}

	public uint GetTagForErrorCode(string errorCode)
	{
		return errorCode switch
		{
			"accessDenied" => AccessDeniedExceptionTag, 
			"activityLimitReached" => ActivityLimitReachedExceptionTag, 
			"authenticationPolicyEnforced" => AuthenticationPolicyEnforcedExceptionTag, 
			"invalidRange" => InvalidRangeExceptionTag, 
			"invalidRequest" => InvalidRequestExceptionTag, 
			"itemNotFound" => ItemNotFoundExceptionTag, 
			"malwareDetected" => MalwareDetectedExceptionTag, 
			"nameAlreadyExists" => NameAlreadyExistsExceptionTag, 
			"notAllowed" => NotAllowedExceptionTag, 
			"notSupported" => NotSupportedExceptionTag, 
			"quotaLimitReached" => QuotaLimitReachedExceptionTag, 
			"resourceModified" => ResourceModifiedExceptionTag, 
			"resyncRequired" => ResyncRequiredExceptionTag, 
			"serviceNotAvailable" => ServiceNotAvailableExceptionTag, 
			"unauthenticated" => UnauthenticatedExceptionTag, 
			_ => GeneralExceptionTag, 
		};
	}
}
