using System;
using System.Net;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

internal class SPConnectorException : ClientServiceException
{
	public SPConnectorException(HttpStatusCode httpCode)
		: this(httpCode, null)
	{
	}

	public SPConnectorException(HttpStatusCode httpCode, string message)
		: base(message)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = httpCode
		};
	}

	public SPConnectorException(HttpStatusCode httpCode, string message, Exception innerException)
		: base(message, innerException)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = httpCode
		};
	}
}
