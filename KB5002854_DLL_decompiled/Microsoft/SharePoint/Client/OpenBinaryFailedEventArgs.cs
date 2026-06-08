using System;
using System.Net;

namespace Microsoft.SharePoint.Client;

public sealed class OpenBinaryFailedEventArgs : EventArgs
{
	private HttpStatusCode m_status;

	private string m_message;

	public HttpStatusCode Status => m_status;

	public string Message => m_message;

	internal OpenBinaryFailedEventArgs(HttpStatusCode status, string message)
	{
		m_status = status;
		m_message = message;
	}

	internal OpenBinaryFailedEventArgs(string message)
	{
		m_message = message;
	}
}
