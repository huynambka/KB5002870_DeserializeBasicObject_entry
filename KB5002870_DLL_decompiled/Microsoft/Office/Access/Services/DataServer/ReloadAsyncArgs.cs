namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class ReloadAsyncArgs : AsyncArgsWithCallback<ReloadAsyncArgs>
{
	private bool m_resetContext;

	public bool ResetContext
	{
		get
		{
			return m_resetContext;
		}
		set
		{
			m_resetContext = value;
		}
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}
}
