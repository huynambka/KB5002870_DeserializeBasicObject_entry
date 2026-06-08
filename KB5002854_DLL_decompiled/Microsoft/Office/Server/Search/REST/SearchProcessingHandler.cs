using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientServiceProcessingHandler]
internal class SearchProcessingHandler : ClientServiceProcessingHandler
{
	protected override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
	{
		if (ex is SearchServiceException)
		{
			SearchServiceException ex2 = ex as SearchServiceException;
			errorInformation = new ErrorInformation
			{
				Message = ex.Message,
				HttpStatusCode = ex2.HttpStatusCode,
				ErrorCode = ex2.ErrorCode
			};
			return true;
		}
		errorInformation = null;
		return false;
	}
}
