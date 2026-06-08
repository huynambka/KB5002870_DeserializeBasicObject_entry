using System;
using System.Net;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[ClientServiceProcessingHandler]
internal sealed class BdcNotificationErrorHandler : ClientServiceProcessingHandler
{
	protected internal override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
	{
		ULS.SendTraceTag(2381194u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "BdcNotificationErrorHandler.TryGetErrorInformation -- IN");
		errorInformation = null;
		if (ex is BdcNotificationException ex2)
		{
			errorInformation = new ErrorInformation();
			errorInformation.ErrorCode = (int)ex2.ErrorCode;
			errorInformation.ErrorValue = ex2.ErrorCode.ToString();
			errorInformation.Message = ((Exception)(object)ex2).Message;
			errorInformation.HttpStatusCode = HttpStatusCode.InternalServerError;
			BdcNotificationErrorCode errorCode = ex2.ErrorCode;
			if (errorCode == BdcNotificationErrorCode.SubscriptionIdNotFound)
			{
				errorInformation.HttpStatusCode = HttpStatusCode.NotFound;
			}
			ULS.SendTraceTag(2381195u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "BdcNotificationErrorHandler.TryGetErrorInformation -- OUT. Handled error.");
			return true;
		}
		ULS.SendTraceTag(2381196u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "BdcNotificationErrorHandler.TryGetErrorInformation -- OUT. Not handling the error.");
		return false;
	}
}
