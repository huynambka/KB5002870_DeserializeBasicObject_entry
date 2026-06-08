using System;
using System.Collections.Generic;
using System.Net;

namespace Microsoft.Vroom.Helpers;

[Serializable]
public class AnalyticsException : Exception
{
	public string ErrorCode { get; set; }

	public bool ExpectedError { get; set; }

	public bool HasBeenQoSLogged { get; set; }

	public IDictionary<string, string> MonitoringProperties { get; set; }

	public HttpStatusCode StatusCode { get; set; }

	public AnalyticsException(ErrorCode errorCode, string message = null)
		: base(message)
	{
		ErrorCode = errorCode?.ToString();
		StatusCode = HttpStatusCode.InternalServerError;
	}

	public AnalyticsException(HttpStatusCode statusCode, ErrorCode errorCode, string message = null)
		: base(message)
	{
		ErrorCode = errorCode?.ToString();
		StatusCode = statusCode;
	}

	public AnalyticsException(HttpStatusCode statusCode, ErrorCode errorCode, bool expectedError = false, string message = null)
		: base(message)
	{
		ErrorCode = errorCode?.ToString();
		StatusCode = statusCode;
		ExpectedError = expectedError;
	}
}
