using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class ServiceNotAvailableFileServiceException : FileServiceException
{
	public const string DefaultMessageText = "The service is not available. Try the request again after a delay. There may be a Retry-After header.";

	public const string ErrorCode = "serviceNotAvailable";

	protected sealed override string BaseErrorCode => "serviceNotAvailable";

	protected override string DefaultMessage => "The service is not available. Try the request again after a delay. There may be a Retry-After header.";

	protected override string SpecificErrorCode => BaseErrorCode;

	protected override HttpStatusCode StatusCode => HttpStatusCode.ServiceUnavailable;

	public ServiceNotAvailableFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = false, Exception innerException = null, string message = "The service is not available. Try the request again after a delay. There may be a Retry-After header.")
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.ServiceNotAvailableExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.ServiceNotAvailableExceptionTag ?? 0;
	}
}
