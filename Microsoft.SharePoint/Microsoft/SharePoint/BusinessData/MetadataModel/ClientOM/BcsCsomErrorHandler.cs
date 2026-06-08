using System;
using System.Net;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM
{
	// Token: 0x02003677 RID: 13943
	[ClientServiceProcessingHandler]
	internal sealed class BcsCsomErrorHandler : ClientServiceProcessingHandler
	{
		// Token: 0x060204A4 RID: 132260 RVA: 0x00B2F24C File Offset: 0x00B2D44C
		protected internal override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
		{
			errorInformation = null;
			HybridSsoAuthenticationException ex2 = ex as HybridSsoAuthenticationException;
			if (ex2 != null)
			{
				errorInformation = new ErrorInformation();
				errorInformation.ErrorValue = ex2.CredentialEntryUrl.OriginalString;
				errorInformation.Message = ex2.Message;
				errorInformation.HttpStatusCode = new HttpStatusCode?(HttpStatusCode.Unauthorized);
				return true;
			}
			return false;
		}
	}
}
