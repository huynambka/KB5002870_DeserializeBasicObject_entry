using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi;

internal class MiddleTierException : Exception
{
	public bool ExpectedError { get; private set; }

	public HttpStatusCode HttpStatusCode { get; private set; }

	public DelveApiErrorCode ErrorCode { get; private set; }

	public Uri InnerRequestUri { get; set; }

	public HttpMethod InnerRequestMethod { get; set; }

	public HttpStatusCode? InnerRequestStatusCode { get; set; }

	protected static string SafeFormat(string format, params object[] args)
	{
		if (args == null || args.Length == 0)
		{
			return format;
		}
		return string.Format(CultureInfo.InvariantCulture, format, args);
	}

	private static bool IsExpectedErrorCode(DelveApiErrorCode errorCode)
	{
		int num = (int)errorCode / 1000;
		if (num >= 400)
		{
			return num < 500;
		}
		return false;
	}

	public MiddleTierException(DelveApiErrorCode errorCode, string message, HttpStatusCode httpStatusCode)
		: this(errorCode, message, httpStatusCode, IsExpectedErrorCode(errorCode))
	{
	}

	public MiddleTierException(DelveApiErrorCode errorCode, string message, HttpStatusCode httpStatusCode, bool expectedError)
		: base(message)
	{
		HttpStatusCode = httpStatusCode;
		ErrorCode = errorCode;
		ExpectedError = expectedError;
	}
}
