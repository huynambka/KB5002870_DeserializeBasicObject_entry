using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class GeneralFileServiceException : FileServiceException
{
	public const string DefaultMessageText = "An unspecified error has occurred.";

	public const string ErrorCode = "generalException";

	protected sealed override string BaseErrorCode => "generalException";

	protected override string DefaultMessage => "An unspecified error has occurred.";

	protected override string SpecificErrorCode => BaseErrorCode;

	protected override HttpStatusCode StatusCode => HttpStatusCode.InternalServerError;

	public GeneralFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = false, Exception innerException = null, string message = "An unspecified error has occurred.")
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.GeneralExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.GeneralExceptionTag ?? 0;
	}
}
