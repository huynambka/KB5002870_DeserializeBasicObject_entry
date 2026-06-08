using System;
using System.Net;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Client;

[Serializable]
public class InvalidClientQueryException : ClientServiceException
{
	protected InvalidClientQueryException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}

	public InvalidClientQueryException()
		: base(Resources.GetString("ClientRequestInvalidRequestGenericError"))
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.BadRequest
		};
	}

	public InvalidClientQueryException(string strMessage)
		: base(strMessage)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.BadRequest
		};
	}
}
