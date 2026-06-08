using System;
using System.Net;

namespace Microsoft.Office.Server.Search.REST;

internal sealed class SearchServiceException : Exception
{
	public HttpStatusCode HttpStatusCode { get; private set; }

	public int ErrorCode { get; private set; }

	public SearchServiceException(HttpStatusCode httpStatusCode)
	{
		HttpStatusCode = httpStatusCode;
	}

	public SearchServiceException(string message, HttpStatusCode httpStatusCode)
		: base(message)
	{
		HttpStatusCode = httpStatusCode;
	}

	public SearchServiceException(string message, HttpStatusCode httpStatusCode, Exception innerException)
		: base(message, innerException)
	{
		HttpStatusCode = httpStatusCode;
	}

	public SearchServiceException(string message, HttpStatusCode httpStatusCode, Exception innerException, int errorCode)
		: base(message, innerException)
	{
		HttpStatusCode = httpStatusCode;
		ErrorCode = errorCode;
	}
}
