using System;
using System.Collections.Concurrent;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers
{
	// Token: 0x02002009 RID: 8201
	internal abstract class SPSequenceNumberAgent : SequenceNumberAgent
	{
		// Token: 0x060143A1 RID: 82849 RVA: 0x007D284C File Offset: 0x007D0A4C
		protected SPSequenceNumberAgent(string agentName)
			: base(SPSequenceNumberAgent.GetSequenceDataReaderWriter(agentName), SPSequenceNumberAgent.ShouldPersistSynchronously())
		{
			if (!SPSequenceNumberAgent.activeAgents.TryAdd(agentName, 0))
			{
				string text = string.Format("Cannot create Sequence Number Agent {0} because it already exists.", agentName);
				ULS.SendTraceTag(23131036U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, text);
				throw new InvalidOperationException(text);
			}
		}

		// Token: 0x17006146 RID: 24902
		// (get) Token: 0x060143A2 RID: 82850 RVA: 0x007D289D File Offset: 0x007D0A9D
		protected override TimeSpan SequencePersistenceInterval
		{
			get
			{
				if (!(this.sequencePersistenceInterval == TimeSpan.Zero))
				{
					return this.sequencePersistenceInterval;
				}
				return base.SequencePersistenceInterval;
			}
		}

		// Token: 0x060143A3 RID: 82851 RVA: 0x007D28BE File Offset: 0x007D0ABE
		internal void AutoRetryStart()
		{
			base.AutoRetryStart(SPSequenceNumberAgent.AutoStartRetryInterval);
		}

		// Token: 0x060143A4 RID: 82852 RVA: 0x007D28CB File Offset: 0x007D0ACB
		internal bool Start()
		{
			return base.StartAndWaitForInitialization(SPSequenceNumberAgent.StartTimeout);
		}

		// Token: 0x060143A5 RID: 82853 RVA: 0x007D28D8 File Offset: 0x007D0AD8
		internal bool Stop()
		{
			return base.StopAndWait(SPSequenceNumberAgent.StopTimeout);
		}

		// Token: 0x060143A6 RID: 82854 RVA: 0x007D28E8 File Offset: 0x007D0AE8
		private static string GetSequencePersistenceFilePath(string agentName)
		{
			string text = agentName + "_" + SPSecurity.ProcessSequenceNumberPoolIdentifier;
			return Path.Combine(SPUsageManager.GetLogFileDir(), text);
		}

		// Token: 0x060143A7 RID: 82855 RVA: 0x007D2914 File Offset: 0x007D0B14
		private static ISequenceDataReaderWriter GetSequenceDataReaderWriter(string agentName)
		{
			string sequencePersistenceFilePath = SPSequenceNumberAgent.GetSequencePersistenceFilePath(agentName);
			return new SequenceDataReaderWriter(sequencePersistenceFilePath);
		}

		// Token: 0x060143A8 RID: 82856 RVA: 0x007D292E File Offset: 0x007D0B2E
		private static bool ShouldPersistSynchronously()
		{
			return !SPSecurity.CurrentProcessIsWebServer() && !SPSecurity.CurrentProcessIsTimerService();
		}

		// Token: 0x0400D3EA RID: 54250
		private static readonly TimeSpan AutoStartRetryInterval = new TimeSpan(0, 0, 60);

		// Token: 0x0400D3EB RID: 54251
		private static readonly TimeSpan StartTimeout = new TimeSpan(0, 0, 0, 0, 100);

		// Token: 0x0400D3EC RID: 54252
		private static readonly TimeSpan StopTimeout = new TimeSpan(0, 0, 0, 0, 100);

		// Token: 0x0400D3ED RID: 54253
		private static ConcurrentDictionary<string, byte> activeAgents = new ConcurrentDictionary<string, byte>();

		// Token: 0x0400D3EE RID: 54254
		protected TimeSpan sequencePersistenceInterval;
	}
}
