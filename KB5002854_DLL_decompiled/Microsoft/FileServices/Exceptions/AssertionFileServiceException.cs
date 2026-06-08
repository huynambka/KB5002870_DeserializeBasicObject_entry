using System;

namespace Microsoft.FileServices.Exceptions;

internal class AssertionFileServiceException : GeneralFileServiceException
{
	public new const string DefaultMessageText = "A service invariant has been violated.";

	protected override string DefaultMessage => "A service invariant has been violated.";

	public AssertionFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = false, Exception innerException = null, string message = "A service invariant has been violated.")
		: base(apiMonitoringData, exposeMessageToClient, isExpected, innerException, message)
	{
	}
}
