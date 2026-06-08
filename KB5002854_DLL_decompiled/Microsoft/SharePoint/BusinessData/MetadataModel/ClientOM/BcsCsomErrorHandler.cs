using System;
using System.Net;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;

[ClientServiceProcessingHandler]
internal sealed class BcsCsomErrorHandler : ClientServiceProcessingHandler
{
	protected internal override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
	{
		errorInformation = null;
		HybridSsoAuthenticationException ex2 = (HybridSsoAuthenticationException)(object)((ex is HybridSsoAuthenticationException) ? ex : null);
		if (ex2 != null)
		{
			errorInformation = new ErrorInformation();
			errorInformation.ErrorValue = ((AuthenticationException)ex2).CredentialEntryUrl.OriginalString;
			errorInformation.Message = ((Exception)(object)ex2).Message;
			errorInformation.HttpStatusCode = HttpStatusCode.Unauthorized;
			return true;
		}
		return false;
	}
}
