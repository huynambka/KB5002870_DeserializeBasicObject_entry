using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration;

[ClientServiceProcessingHandler]
internal class SPAnalyticsProcessingHandler : ClientServiceProcessingHandler
{
	protected internal override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
	{
		if (ex is SPAnalyticsUsageServiceException ex2)
		{
			errorInformation = new ErrorInformation
			{
				Message = ex2.Message,
				HttpStatusCode = ex2.HttpStatusCode
			};
			return true;
		}
		errorInformation = null;
		return false;
	}
}
