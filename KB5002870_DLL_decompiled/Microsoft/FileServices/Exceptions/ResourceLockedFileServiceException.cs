using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class ResourceLockedFileServiceException : AccessDeniedFileServiceException
{
	public new const string DefaultMessageText = "The resource is locked.";

	protected override string DefaultMessage => "The resource is locked.";

	protected override HttpStatusCode StatusCode => (HttpStatusCode)423;

	public ResourceLockedFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "The resource is locked.", string errorResolutionUrl = null)
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.ResourceLockedExceptionTag ?? 0;
	}

	public new static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.ResourceLockedExceptionTag ?? 0;
	}
}
