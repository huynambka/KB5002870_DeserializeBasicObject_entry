namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class SessionOpenWorkbookAsyncArgs : AsyncArgsWithCallback<SessionOpenWorkbookAsyncArgs>
{
	private Request m_request;

	private bool m_sessionAlreadyOpened;

	internal bool SessionAlreadyOpened
	{
		get
		{
			return m_sessionAlreadyOpened;
		}
		set
		{
			m_sessionAlreadyOpened = value;
		}
	}

	internal Request Request
	{
		get
		{
			return m_request;
		}
		set
		{
			m_request = value;
		}
	}

	internal SessionOpenWorkbookAsyncArgs()
	{
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}
}
