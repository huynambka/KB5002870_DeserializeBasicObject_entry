using System;
using System.Threading;

namespace Microsoft.Office.Access.Services.DataServer;

internal class SimpleSyncAsyncResult : IAsyncResult
{
	private object m_state;

	private bool m_completedSync;

	public object AsyncState => m_state;

	public WaitHandle AsyncWaitHandle
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public bool CompletedSynchronously => m_completedSync;

	public bool IsCompleted => true;

	internal SimpleSyncAsyncResult(object state, bool completedSync)
	{
		m_state = state;
		m_completedSync = completedSync;
	}
}
