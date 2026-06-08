using System;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Internal.Protocols;

internal class RepositoryTimeTracker : IDisposable
{
	private Stopwatch m_stopWatch = new Stopwatch();

	private IReportRepositoryTime m_Parent;

	internal RepositoryTimeTracker(IReportRepositoryTime parent)
	{
		m_Parent = parent;
		m_stopWatch.Start();
	}

	public void Dispose()
	{
		m_Parent.LogElapsedTime((uint)m_stopWatch.ElapsedMilliseconds);
		m_stopWatch = null;
	}
}
