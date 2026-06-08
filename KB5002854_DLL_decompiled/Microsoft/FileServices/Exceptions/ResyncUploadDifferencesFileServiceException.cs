using System;

namespace Microsoft.FileServices.Exceptions;

internal class ResyncUploadDifferencesFileServiceException : ResyncRequiredFileServiceException
{
	public const string DefaultMessageText = "Resync required. Upload any local items that the service did not return, and upload any files that differ from the server's version (keeping both copies if you're not sure which one is more up-to-date).";

	public new const string ErrorCode = "resyncUploadDifferences";

	protected override string DefaultMessage => "Resync required. Upload any local items that the service did not return, and upload any files that differ from the server's version (keeping both copies if you're not sure which one is more up-to-date).";

	protected override string SpecificErrorCode => "resyncUploadDifferences";

	public ResyncUploadDifferencesFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "Resync required. Upload any local items that the service did not return, and upload any files that differ from the server's version (keeping both copies if you're not sure which one is more up-to-date).")
		: base(apiMonitoringData, message, isExpected, exposeMessageToClient, innerException)
	{
	}
}
