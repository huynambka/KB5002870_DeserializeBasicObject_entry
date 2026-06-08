using System.Collections.Generic;
using System.Threading;
using Microsoft.AnalysisServices.AdomdServer;

internal sealed class MDAdomdConnectionsContainer
{
	private object m_mpCriticalSection;

	private Dictionary<uint, AdomdConnection> m_mpHTSessionIdToConnection;

	internal MDAdomdConnectionsContainer()
	{
		m_mpCriticalSection = new object();
		m_mpHTSessionIdToConnection = new Dictionary<uint, AdomdConnection>();
	}

	internal AdomdConnection GetConnection(uint in_idOfSession)
	{
		AdomdConnection value = null;
		Monitor.Enter(m_mpCriticalSection);
		try
		{
			m_mpHTSessionIdToConnection.TryGetValue(in_idOfSession, out value);
			return value;
		}
		finally
		{
			Monitor.Exit(m_mpCriticalSection);
		}
	}

	internal void SetConnection(uint in_idOfSession, AdomdConnection in_mpConnection)
	{
		Monitor.Enter(m_mpCriticalSection);
		try
		{
			m_mpHTSessionIdToConnection[in_idOfSession] = in_mpConnection;
		}
		finally
		{
			Monitor.Exit(m_mpCriticalSection);
		}
	}

	internal void RemoveConnection(uint in_idOfSession)
	{
		Monitor.Enter(m_mpCriticalSection);
		try
		{
			m_mpHTSessionIdToConnection.Remove(in_idOfSession);
		}
		finally
		{
			Monitor.Exit(m_mpCriticalSection);
		}
	}
}
