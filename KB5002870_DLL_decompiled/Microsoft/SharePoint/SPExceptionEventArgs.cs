using System;

namespace Microsoft.SharePoint;

public class SPExceptionEventArgs : EventArgs
{
	private Exception m_exception;

	public Exception Exception => m_exception;

	public SPExceptionEventArgs(Exception exception)
	{
		m_exception = exception;
	}
}
