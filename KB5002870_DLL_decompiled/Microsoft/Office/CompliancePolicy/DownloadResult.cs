using System;
using System.IO;
using System.Net;
using System.Security;

namespace Microsoft.Office.CompliancePolicy;

internal sealed class DownloadResult
{
	private bool? isRetryable;

	public Exception Exception { get; private set; }

	public Stream ResponseStream { get; internal set; }

	public DateTime? LastModified { get; internal set; }

	public string ETag { get; internal set; }

	public long BytesDownloaded { get; internal set; }

	public HttpStatusCode StatusCode { get; internal set; }

	public WebHeaderCollection ResponseHeaders { get; internal set; }

	public CookieCollection Cookies { get; internal set; }

	public Uri ResponseUri { get; internal set; }

	public Uri LastKnownRequestedUri { get; internal set; }

	public bool IsCanceled => Exception is DownloadCanceledException;

	public bool IsSucceeded => Exception == null;

	public bool IsRetryable
	{
		get
		{
			if (!isRetryable.HasValue)
			{
				isRetryable = IsRetryableException(Exception);
			}
			return isRetryable.Value;
		}
	}

	public DownloadResult(Exception exception)
	{
		Exception = exception;
		StatusCode = HttpStatusCode.OK;
		ETag = string.Empty;
	}

	public override string ToString()
	{
		if (IsCanceled)
		{
			return "Canceled";
		}
		if (IsSucceeded)
		{
			return "Success";
		}
		return Exception.GetType().FullName;
	}

	private static bool IsRetryableException(Exception exception)
	{
		if (exception == null || exception is SecurityException || exception is DownloadLimitExceededException || exception is ServerProtocolViolationException || exception is BadRedirectedUriException || exception is UnsupportedUriFormatException)
		{
			return false;
		}
		if (exception is WebException exception2)
		{
			return IsRetryableWebException(exception2);
		}
		return true;
	}

	private static bool IsRetryableWebException(WebException exception)
	{
		switch (exception.Status)
		{
		case WebExceptionStatus.Success:
		case WebExceptionStatus.TrustFailure:
		case WebExceptionStatus.ServerProtocolViolation:
		case WebExceptionStatus.MessageLengthLimitExceeded:
		case WebExceptionStatus.CacheEntryNotFound:
		case WebExceptionStatus.RequestProhibitedByCachePolicy:
		case WebExceptionStatus.RequestProhibitedByProxy:
			return false;
		default:
			return true;
		}
	}
}
