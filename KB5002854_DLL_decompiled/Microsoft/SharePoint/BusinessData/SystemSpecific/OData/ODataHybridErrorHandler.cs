using System;
using System.Web;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

[ClientServiceProcessingHandler]
internal sealed class ODataHybridErrorHandler : ClientServiceProcessingHandler
{
	protected internal override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
	{
		errorInformation = null;
		if (ex is ODataHybridException ex2)
		{
			errorInformation = new ErrorInformation();
			errorInformation.HttpStatusCode = ex2.StatusCode;
			Exception innerException = ex2.InnerException;
			if (!string.IsNullOrEmpty(ex2.Message))
			{
				errorInformation.ErrorValue = ex2.ToString();
				errorInformation.Message = ex2.Message;
			}
			else if (innerException != null)
			{
				errorInformation.ErrorValue = innerException.ToString();
				errorInformation.Message = innerException.Message;
			}
			SetErrorCodeHeader(errorInformation.HttpStatusCode.ToString());
			return true;
		}
		return false;
	}

	private void SetErrorCodeHeader(string errorCode)
	{
		HttpResponse response = HttpContext.Current.Response;
		ODataHybridHeaderProcessor.SetErrorCodeHeader(response.Headers, errorCode);
	}
}
