using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class ResourceModifiedFileServiceException : FileServiceException
{
	public const string DefaultMessageText = "The resource being updated has changed since the caller last read it, usually an eTag mismatch.";

	public const string ErrorCode = "resourceModified";

	protected sealed override string BaseErrorCode => "resourceModified";

	protected override string DefaultMessage => "The resource being updated has changed since the caller last read it, usually an eTag mismatch.";

	protected override string SpecificErrorCode => BaseErrorCode;

	protected override HttpStatusCode StatusCode => HttpStatusCode.Conflict;

	public ResourceModifiedFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "The resource being updated has changed since the caller last read it, usually an eTag mismatch.")
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.ResourceModifiedExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.ResourceModifiedExceptionTag ?? 0;
	}
}
