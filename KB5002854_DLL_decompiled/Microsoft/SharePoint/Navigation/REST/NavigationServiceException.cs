using System;
using System.Net;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Navigation.REST;

[Serializable]
internal sealed class NavigationServiceException : Exception
{
	internal HttpStatusCode HttpStatusCode { get; private set; }

	private NavigationServiceException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}

	internal NavigationServiceException(HttpStatusCode httpStatusCode)
	{
		HttpStatusCode = httpStatusCode;
	}

	internal NavigationServiceException(string message, HttpStatusCode httpStatusCode)
		: base(message)
	{
		HttpStatusCode = httpStatusCode;
	}

	internal NavigationServiceException(string message, HttpStatusCode httpStatusCode, Exception innerException)
		: base(message, innerException)
	{
		HttpStatusCode = httpStatusCode;
	}
}
