using System;
using System.Net;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Client;

[Serializable]
public class ResourceNotFoundException : ClientServiceException
{
	public ResourceNotFoundException()
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotFound
		};
	}

	public ResourceNotFoundException(string message)
		: base(message)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotFound
		};
	}

	public ResourceNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotFound
		};
	}

	protected ResourceNotFoundException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotFound
		};
	}
}
