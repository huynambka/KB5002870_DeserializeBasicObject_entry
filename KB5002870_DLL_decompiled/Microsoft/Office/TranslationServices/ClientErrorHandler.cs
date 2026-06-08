using System;
using System.Net;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.TranslationServices;

[ClientServiceProcessingHandler]
internal class ClientErrorHandler : ClientServiceProcessingHandler
{
	protected override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
	{
		errorInformation = null;
		if (ex is InvalidOperationException)
		{
			errorInformation = new ErrorInformation();
			errorInformation.HttpStatusCode = HttpStatusCode.BadRequest;
		}
		return errorInformation != null;
	}
}
