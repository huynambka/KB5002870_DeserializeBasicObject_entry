using System;
using System.Diagnostics;
using Microsoft.Office.Audit.Schema;

namespace Microsoft.Office.Audit
{
	// Token: 0x020002B0 RID: 688
	public static class UnifiedAuditLog
	{
		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06002214 RID: 8724 RVA: 0x001E171B File Offset: 0x001DF91B
		// (set) Token: 0x06002215 RID: 8725 RVA: 0x001E1722 File Offset: 0x001DF922
		public static string PerfCounterCategory { get; set; }

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06002216 RID: 8726 RVA: 0x001E172A File Offset: 0x001DF92A
		// (set) Token: 0x06002217 RID: 8727 RVA: 0x001E1731 File Offset: 0x001DF931
		public static string PerfCounterName { get; set; }

		// Token: 0x06002218 RID: 8728 RVA: 0x001E173C File Offset: 0x001DF93C
		public static void WriteAuditRecord(BaseAuditRecord auditData, UnifiedAuditLog.AuditLogWriter writer)
		{
			if (auditData != null && writer != null)
			{
				using (RecordSerializer recordSerializer = new RecordSerializer())
				{
					string text = recordSerializer.Write(auditData);
					if (writer(auditData, text))
					{
						UnifiedAuditLog.UpdatePerfCounter();
					}
				}
			}
		}

		// Token: 0x06002219 RID: 8729 RVA: 0x001E1788 File Offset: 0x001DF988
		private static void UpdatePerfCounter()
		{
			if (UnifiedAuditLog.perfCounter == null)
			{
				if (string.IsNullOrEmpty(UnifiedAuditLog.PerfCounterCategory) || string.IsNullOrEmpty(UnifiedAuditLog.PerfCounterName) || !PerformanceCounterCategory.CounterExists(UnifiedAuditLog.PerfCounterName, UnifiedAuditLog.PerfCounterCategory))
				{
					return;
				}
				lock (UnifiedAuditLog.lockObject)
				{
					if (UnifiedAuditLog.perfCounter == null)
					{
						UnifiedAuditLog.perfCounter = new PerformanceCounter(UnifiedAuditLog.PerfCounterCategory, UnifiedAuditLog.PerfCounterName, false);
					}
				}
			}
			UnifiedAuditLog.perfCounter.Increment();
		}

		// Token: 0x04001708 RID: 5896
		private static readonly object lockObject = new object();

		// Token: 0x04001709 RID: 5897
		private static PerformanceCounter perfCounter;

		// Token: 0x020002B1 RID: 689
		// (Invoke) Token: 0x0600221C RID: 8732
		public delegate bool AuditLogWriter(BaseAuditRecord auditData, string jsonData);
	}
}
