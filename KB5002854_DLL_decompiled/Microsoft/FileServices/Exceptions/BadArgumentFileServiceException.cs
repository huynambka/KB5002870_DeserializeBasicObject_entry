using System;

namespace Microsoft.FileServices.Exceptions;

internal class BadArgumentFileServiceException : InvalidRequestFileServiceException
{
	public new const string DefaultMessageText = "One of the provided arguments is not acceptable.";

	protected override string DefaultMessage => "One of the provided arguments is not acceptable.";

	public BadArgumentFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "One of the provided arguments is not acceptable.")
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.BadArgumentExceptionTag ?? 0;
	}

	public new static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.BadArgumentExceptionTag ?? 0;
	}
}
