using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class RequestEntityTooLargeFileServiceException : InvalidRequestFileServiceException
{
	public new const string DefaultMessageText = "The entity size in the request exceeds the maximum limit.";

	protected override string DefaultMessage => "The entity size in the request exceeds the maximum limit.";

	protected override HttpStatusCode StatusCode => HttpStatusCode.RequestEntityTooLarge;

	public RequestEntityTooLargeFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "The entity size in the request exceeds the maximum limit.")
		: base(apiMonitoringData, exposeMessageToClient, isExpected, innerException, message)
	{
	}
}
