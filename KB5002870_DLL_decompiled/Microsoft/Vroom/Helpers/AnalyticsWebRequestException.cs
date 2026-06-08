using System;
using System.IO;
using System.Net;

namespace Microsoft.Vroom.Helpers;

[Serializable]
public class AnalyticsWebRequestException : AnalyticsException
{
	public string ResponseContent { get; private set; }

	public AnalyticsWebRequestException(string message)
		: base(null, message)
	{
	}

	public AnalyticsWebRequestException(string message, HttpStatusCode statusCode)
		: base(statusCode, null, message)
	{
	}

	public AnalyticsWebRequestException(string message, ErrorCode errorCode, HttpStatusCode statusCode, bool expectedError = false)
		: base(statusCode, errorCode, expectedError, message)
	{
	}

	public AnalyticsWebRequestException(string message, HttpStatusCode statusCode, string errorResponse)
		: this(message, statusCode)
	{
		ResponseContent = errorResponse;
	}

	public AnalyticsWebRequestException(string message, HttpWebResponse response)
		: base(null, message)
	{
		if (response == null)
		{
			return;
		}
		base.StatusCode = response.StatusCode;
		try
		{
			using StreamReader streamReader = new StreamReader(response.GetResponseStream());
			ResponseContent = streamReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			ResponseContent = "Couldn't get the response stream " + ex.Message;
		}
	}
}
