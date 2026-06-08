using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class QuotaLimitReachedFileServiceException : FileServiceException
{
	public const string DefaultMessageText = "The user has reached their quota limit.";

	public const string ErrorCode = "quotaLimitReached";

	protected sealed override string BaseErrorCode => "quotaLimitReached";

	protected override string DefaultMessage => "The user has reached their quota limit.";

	protected override string SpecificErrorCode => BaseErrorCode;

	protected override HttpStatusCode StatusCode => (HttpStatusCode)507;

	public QuotaLimitReachedFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "The user has reached their quota limit.")
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.QuotaLimitReachedExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.QuotaLimitReachedExceptionTag ?? 0;
	}
}
