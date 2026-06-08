using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Interfaces;

namespace Microsoft.Office.Project.Server.ExchangeNotificationProcessor;

internal class ExchangeNotificationProcessorWCF : NotificationServicePortType
{
	public SendNotificationResponse SendNotification(SendNotificationRequest request)
	{
		ULS.SendTraceTag(2427042u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.High, "ExchangeSync.asmx: Web method was called on a server that no longer supports Exchange Task sync, tell caller to unsubscribe.");
		SendNotificationResponse sendNotificationResponse = new SendNotificationResponse();
		sendNotificationResponse.SendNotificationResult = new SendNotificationResultType();
		sendNotificationResponse.SendNotificationResult.SubscriptionStatus = SubscriptionStatusType.Unsubscribe;
		return sendNotificationResponse;
	}
}
