using System;
using System.Net;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

[Serializable]
internal sealed class SPAnalyticsUsageServiceException : Exception
{
	public HttpStatusCode HttpStatusCode { get; private set; }

	private SPAnalyticsUsageServiceException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		HttpStatusCode = HttpStatusCode.InternalServerError;
	}

	public SPAnalyticsUsageServiceException(string message, HttpStatusCode httpStatusCode)
		: base(message)
	{
		HttpStatusCode = httpStatusCode;
	}

	public SPAnalyticsUsageServiceException(string message, HttpStatusCode httpStatusCode, Exception innerException)
		: base(message, innerException)
	{
		HttpStatusCode = httpStatusCode;
	}
}
