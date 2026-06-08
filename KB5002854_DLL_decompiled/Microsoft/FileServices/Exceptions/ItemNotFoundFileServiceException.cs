using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class ItemNotFoundFileServiceException : FileServiceException
{
	public const string DefaultMessageText = "The resource could not be found.";

	public const string ErrorCode = "itemNotFound";

	internal bool NotFoundDueToCollationCollision { get; set; }

	protected sealed override string BaseErrorCode => "itemNotFound";

	protected override string DefaultMessage => "The resource could not be found.";

	protected override string SpecificErrorCode => BaseErrorCode;

	protected override HttpStatusCode StatusCode => HttpStatusCode.NotFound;

	public ItemNotFoundFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "The resource could not be found.")
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.ItemNotFoundExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.ItemNotFoundExceptionTag ?? 0;
	}
}
