using System;

namespace Microsoft.FileServices.Exceptions;

internal class ResyncApplyDifferencesFileServiceException : ResyncRequiredFileServiceException
{
	public const string DefaultMessageText = "Resync required. Replace any local items with the server's version (including deletes) if you're sure that the service was up to date with your local changes when you last sync'd. Upload any local changes that the server doesn't know about.";

	public new const string ErrorCode = "resyncApplyDifferences";

	protected override string DefaultMessage => "Resync required. Replace any local items with the server's version (including deletes) if you're sure that the service was up to date with your local changes when you last sync'd. Upload any local changes that the server doesn't know about.";

	protected override string SpecificErrorCode => "resyncApplyDifferences";

	public ResyncApplyDifferencesFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "Resync required. Replace any local items with the server's version (including deletes) if you're sure that the service was up to date with your local changes when you last sync'd. Upload any local changes that the server doesn't know about.")
		: base(apiMonitoringData, message, isExpected, exposeMessageToClient, innerException)
	{
	}
}
