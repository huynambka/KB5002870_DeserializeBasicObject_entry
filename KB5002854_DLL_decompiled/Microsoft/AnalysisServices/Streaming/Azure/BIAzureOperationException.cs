using System;
using System.Net;

namespace Microsoft.AnalysisServices.Streaming.Azure;

[Serializable]
public class BIAzureOperationException : BaseStreamingException
{
	public HttpWebResponse HttpWebResponse { get; private set; }

	public bool IsRetryExceeded { get; private set; }

	public int NumberOfRetries { get; private set; }

	protected override int StreamingHResultCode => 0;

	public BIAzureOperationException(string message)
		: this(message, null)
	{
	}

	public BIAzureOperationException(string message, Exception inner)
		: this(message, inner, retryExceeded: false, 0)
	{
	}

	public BIAzureOperationException(string message, Exception inner, bool retryExceeded, int numberOfRetries)
		: base(message, inner)
	{
		WebException ex = inner as WebException;
		if (inner != null)
		{
			HttpWebResponse = ex.Response as HttpWebResponse;
		}
		IsRetryExceeded = retryExceeded;
		NumberOfRetries = numberOfRetries;
	}
}
