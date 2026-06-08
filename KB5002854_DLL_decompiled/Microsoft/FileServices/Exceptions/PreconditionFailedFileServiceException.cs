using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class PreconditionFailedFileServiceException : NotAllowedFileServiceException
{
	public new const string DefaultMessageText = "ETag does not match current item's value";

	protected override string DefaultMessage => "ETag does not match current item's value";

	protected override HttpStatusCode StatusCode => HttpStatusCode.PreconditionFailed;

	public PreconditionFailedFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "ETag does not match current item's value")
		: base(apiMonitoringData, exposeMessageToClient, isExpected, innerException, message)
	{
	}
}
