using System;
using System.Net;

namespace Microsoft.SharePoint.Deployment;

internal class RestApiClientExceptionEventArgs : EventArgs
{
	public Exception Exception { get; set; }

	public RestApiClientExceptionEventArgs(Exception exception)
	{
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		Exception = exception;
		if (exception is WebException ex)
		{
			HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
		}
	}
}
