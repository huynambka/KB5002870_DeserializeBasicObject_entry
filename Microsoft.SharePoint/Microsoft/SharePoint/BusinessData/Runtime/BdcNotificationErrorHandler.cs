using System;
using System.Net;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003853 RID: 14419
	[ClientServiceProcessingHandler]
	internal sealed class BdcNotificationErrorHandler : ClientServiceProcessingHandler
	{
		// Token: 0x06021454 RID: 136276 RVA: 0x00B895A4 File Offset: 0x00B877A4
		protected internal override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
		{
			ULS.SendTraceTag(2381194U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "BdcNotificationErrorHandler.TryGetErrorInformation -- IN");
			errorInformation = null;
			BdcNotificationException ex2 = ex as BdcNotificationException;
			if (ex2 != null)
			{
				errorInformation = new ErrorInformation();
				errorInformation.ErrorCode = (int)ex2.ErrorCode;
				errorInformation.ErrorValue = ex2.ErrorCode.ToString();
				errorInformation.Message = ex2.Message;
				errorInformation.HttpStatusCode = new HttpStatusCode?(HttpStatusCode.InternalServerError);
				BdcNotificationErrorCode errorCode = ex2.ErrorCode;
				if (errorCode == BdcNotificationErrorCode.SubscriptionIdNotFound)
				{
					errorInformation.HttpStatusCode = new HttpStatusCode?(HttpStatusCode.NotFound);
				}
				ULS.SendTraceTag(2381195U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "BdcNotificationErrorHandler.TryGetErrorInformation -- OUT. Handled error.");
				return true;
			}
			ULS.SendTraceTag(2381196U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "BdcNotificationErrorHandler.TryGetErrorInformation -- OUT. Not handling the error.");
			return false;
		}
	}
}
