using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Navigation.REST;

[ClientServiceProcessingHandler]
internal class NavigationProcessingHandler : ClientServiceProcessingHandler
{
	protected internal override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
	{
		if (ex is NavigationServiceException ex2)
		{
			errorInformation = new ErrorInformation
			{
				Message = ex.Message,
				HttpStatusCode = ex2.HttpStatusCode
			};
			return true;
		}
		errorInformation = null;
		return false;
	}
}
