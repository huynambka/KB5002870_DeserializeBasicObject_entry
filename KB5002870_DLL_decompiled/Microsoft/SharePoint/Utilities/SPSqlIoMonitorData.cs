using System;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPSqlIoMonitorData
{
	private long m_LogicalReads;

	private long m_PhysicalReads;

	private long m_LogicalLobReads;

	private long m_PhysicalLobReads;

	private int m_LastTick;

	private static int s_FlushInterval = 5000;

	internal void IncrementBy(string database, string table, string caller, string agent, long numLogicalReads, long numPhysicalReads, long numLogicalLobReads, long numPhysicalLobReads)
	{
		Interlocked.Add(ref m_LogicalReads, numLogicalReads);
		Interlocked.Add(ref m_LogicalLobReads, numLogicalLobReads);
		Interlocked.Add(ref m_PhysicalReads, numPhysicalReads);
		Interlocked.Add(ref m_PhysicalLobReads, numPhysicalLobReads);
		int tickCount = Environment.TickCount;
		if (tickCount <= m_LastTick + s_FlushInterval)
		{
			return;
		}
		lock (this)
		{
			if (tickCount > Thread.VolatileRead(ref m_LastTick) + s_FlushInterval)
			{
				SPUsageManager local = SPUsageManager.Local;
				if (local != null && local.LoggingEnabled)
				{
					SPSqlIoUsageEntry sPSqlIoUsageEntry = new SPSqlIoUsageEntry();
					sPSqlIoUsageEntry.Database = database;
					sPSqlIoUsageEntry.Table = table;
					sPSqlIoUsageEntry.Caller = caller;
					sPSqlIoUsageEntry.Agent = agent;
					sPSqlIoUsageEntry.LogicalReads = m_LogicalReads;
					sPSqlIoUsageEntry.LogicalLobReads = m_LogicalLobReads;
					sPSqlIoUsageEntry.PhysicalReads = m_PhysicalReads;
					sPSqlIoUsageEntry.PhysicalLobReads = m_PhysicalLobReads;
					local.LogUsage(sPSqlIoUsageEntry);
					m_LogicalReads = 0L;
					m_LogicalLobReads = 0L;
					m_PhysicalReads = 0L;
					m_PhysicalLobReads = 0L;
					m_LastTick = tickCount;
				}
			}
		}
	}
}
