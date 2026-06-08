using System;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities.SequenceNumbers;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200200A RID: 8202
	internal class SPAuditSequenceNumberAgent : SPSequenceNumberAgent
	{
		// Token: 0x060143AB RID: 82859 RVA: 0x007D2994 File Offset: 0x007D0B94
		private SPAuditSequenceNumberAgent()
			: base("SPAudit")
		{
			this.sequencePersistenceInterval = this.GetPersistenceIntervalFromDisk();
		}

		// Token: 0x17006147 RID: 24903
		// (get) Token: 0x060143AC RID: 82860 RVA: 0x007D29B0 File Offset: 0x007D0BB0
		protected override TimeSpan SequencePersistenceInterval
		{
			get
			{
				if (DateTime.UtcNow.Subtract(this.lastConfigRefreshTime) > SPAuditSequenceNumberAgent.ConfigRefreshInterval)
				{
					this.sequencePersistenceInterval = this.GetPersistenceIntervalFromDisk();
				}
				if (!(this.sequencePersistenceInterval == TimeSpan.Zero))
				{
					return this.sequencePersistenceInterval;
				}
				return base.SequencePersistenceInterval;
			}
		}

		// Token: 0x060143AD RID: 82861 RVA: 0x007D2A08 File Offset: 0x007D0C08
		internal override int GetNextSequenceNumber(DateTime eventTimestamp)
		{
			int nextSequenceNumber = base.GetNextSequenceNumber(eventTimestamp);
			SequenceMetricEmitter.EmitSequenceNumberMonitoredEvent((long)nextSequenceNumber, AuditPipelineCheckpoint.Generate);
			return nextSequenceNumber;
		}

		// Token: 0x060143AE RID: 82862 RVA: 0x007D2A28 File Offset: 0x007D0C28
		private TimeSpan GetPersistenceIntervalFromDisk()
		{
			string text = Path.Combine(SPUsageManager.GetLogFileDir(), SPSecurity.ProcessSequenceNumberPoolIdentifier + "__persistenceInterval");
			if (!File.Exists(text))
			{
				this.lastConfigRefreshTime = DateTime.UtcNow;
				return TimeSpan.Zero;
			}
			TimeSpan timeSpan;
			try
			{
				string text2 = File.ReadAllText(text);
				double num;
				if (double.TryParse(text2, out num))
				{
					timeSpan = TimeSpan.FromMilliseconds(num);
				}
				else
				{
					timeSpan = TimeSpan.Zero;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21608090U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to read/parse SPAuditSequenceNumberAgent persistence configuration file with exception {0}", new object[] { ex.ToString() });
				timeSpan = TimeSpan.Zero;
			}
			finally
			{
				this.lastConfigRefreshTime = DateTime.UtcNow;
			}
			return timeSpan;
		}

		// Token: 0x0400D3EF RID: 54255
		private const string AgentName = "SPAudit";

		// Token: 0x0400D3F0 RID: 54256
		private const string SequencePersistenceIntervalConfigFileSuffix = "_persistenceInterval";

		// Token: 0x0400D3F1 RID: 54257
		private static readonly TimeSpan ConfigRefreshInterval = new TimeSpan(0, 1, 0);

		// Token: 0x0400D3F2 RID: 54258
		private DateTime lastConfigRefreshTime;

		// Token: 0x0400D3F3 RID: 54259
		internal static readonly SPAuditSequenceNumberAgent LocalAgent = new SPAuditSequenceNumberAgent();
	}
}
