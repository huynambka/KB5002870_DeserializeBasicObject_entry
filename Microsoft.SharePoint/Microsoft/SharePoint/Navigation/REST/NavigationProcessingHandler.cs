using System;
using System.Net;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Navigation.REST
{
	// Token: 0x02001D3B RID: 7483
	[ClientServiceProcessingHandler]
	internal class NavigationProcessingHandler : ClientServiceProcessingHandler
	{
		// Token: 0x06012876 RID: 75894 RVA: 0x0071AAC8 File Offset: 0x00718CC8
		protected internal override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
		{
			NavigationServiceException ex2 = ex as NavigationServiceException;
			if (ex2 != null)
			{
				errorInformation = new ErrorInformation
				{
					Message = ex.Message,
					HttpStatusCode = new HttpStatusCode?(ex2.HttpStatusCode)
				};
				return true;
			}
			errorInformation = null;
			return false;
		}
	}
}
