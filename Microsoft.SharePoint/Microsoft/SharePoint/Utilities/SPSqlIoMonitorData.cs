using System;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020D2 RID: 8402
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPSqlIoMonitorData
	{
		// Token: 0x06014A00 RID: 84480 RVA: 0x007FB1A4 File Offset: 0x007F93A4
		internal void IncrementBy(string database, string table, string caller, string agent, long numLogicalReads, long numPhysicalReads, long numLogicalLobReads, long numPhysicalLobReads)
		{
			Interlocked.Add(ref this.m_LogicalReads, numLogicalReads);
			Interlocked.Add(ref this.m_LogicalLobReads, numLogicalLobReads);
			Interlocked.Add(ref this.m_PhysicalReads, numPhysicalReads);
			Interlocked.Add(ref this.m_PhysicalLobReads, numPhysicalLobReads);
			int tickCount = Environment.TickCount;
			if (tickCount > this.m_LastTick + SPSqlIoMonitorData.s_FlushInterval)
			{
				lock (this)
				{
					if (tickCount > Thread.VolatileRead(ref this.m_LastTick) + SPSqlIoMonitorData.s_FlushInterval)
					{
						SPUsageManager local = SPUsageManager.Local;
						if (local != null && local.LoggingEnabled)
						{
							local.LogUsage(new SPSqlIoUsageEntry
							{
								Database = database,
								Table = table,
								Caller = caller,
								Agent = agent,
								LogicalReads = this.m_LogicalReads,
								LogicalLobReads = this.m_LogicalLobReads,
								PhysicalReads = this.m_PhysicalReads,
								PhysicalLobReads = this.m_PhysicalLobReads
							});
							this.m_LogicalReads = 0L;
							this.m_LogicalLobReads = 0L;
							this.m_PhysicalReads = 0L;
							this.m_PhysicalLobReads = 0L;
							this.m_LastTick = tickCount;
						}
					}
				}
			}
		}

		// Token: 0x0400D733 RID: 55091
		private long m_LogicalReads;

		// Token: 0x0400D734 RID: 55092
		private long m_PhysicalReads;

		// Token: 0x0400D735 RID: 55093
		private long m_LogicalLobReads;

		// Token: 0x0400D736 RID: 55094
		private long m_PhysicalLobReads;

		// Token: 0x0400D737 RID: 55095
		private int m_LastTick;

		// Token: 0x0400D738 RID: 55096
		private static int s_FlushInterval = 5000;
	}
}
