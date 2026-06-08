using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class NameAlreadyExistsFileServiceException : FileServiceException
{
	public const string DefaultMessageText = "The specified item name already exists.";

	public const string ErrorCode = "nameAlreadyExists";

	protected sealed override string BaseErrorCode => "nameAlreadyExists";

	protected override string DefaultMessage => "The specified item name already exists.";

	protected override string SpecificErrorCode => BaseErrorCode;

	protected override HttpStatusCode StatusCode => HttpStatusCode.Conflict;

	public NameAlreadyExistsFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "The specified item name already exists.")
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.NameAlreadyExistsExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.NameAlreadyExistsExceptionTag ?? 0;
	}
}
