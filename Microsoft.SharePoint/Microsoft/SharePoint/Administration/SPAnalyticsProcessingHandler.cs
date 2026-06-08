using System;
using System.Net;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BB6 RID: 2998
	[ClientServiceProcessingHandler]
	internal class SPAnalyticsProcessingHandler : ClientServiceProcessingHandler
	{
		// Token: 0x06007EDE RID: 32478 RVA: 0x0039C8F4 File Offset: 0x0039AAF4
		protected internal override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
		{
			SPAnalyticsUsageServiceException ex2 = ex as SPAnalyticsUsageServiceException;
			if (ex2 != null)
			{
				errorInformation = new ErrorInformation
				{
					Message = ex2.Message,
					HttpStatusCode = new HttpStatusCode?(ex2.HttpStatusCode)
				};
				return true;
			}
			errorInformation = null;
			return false;
		}
	}
}
