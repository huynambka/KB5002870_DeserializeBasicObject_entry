using System;

namespace Microsoft.FileServices.Exceptions;

internal class AuthenticationPolicyEnforcedFileServiceException : AccessDeniedFileServiceException
{
	public new const string DefaultMessageText = "Organizational policy is blocking the request to this endpoint.";

	public new const string ErrorCode = "authenticationPolicyEnforced";

	protected override string DefaultMessage => "Organizational policy is blocking the request to this endpoint.";

	protected override string SpecificErrorCode => "authenticationPolicyEnforced";

	public AuthenticationPolicyEnforcedFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "Organizational policy is blocking the request to this endpoint.", string errorResolutionUrl = null)
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public new static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.AuthenticationPolicyEnforcedExceptionTag ?? 0;
	}
}
