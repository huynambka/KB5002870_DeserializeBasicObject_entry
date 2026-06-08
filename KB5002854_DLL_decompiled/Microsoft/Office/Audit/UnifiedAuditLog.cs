using System.Diagnostics;
using Microsoft.Office.Audit.Schema;

namespace Microsoft.Office.Audit;

public static class UnifiedAuditLog
{
	public delegate bool AuditLogWriter(BaseAuditRecord auditData, string jsonData);

	private static readonly object lockObject = new object();

	private static PerformanceCounter perfCounter;

	public static string PerfCounterCategory { get; set; }

	public static string PerfCounterName { get; set; }

	public static void WriteAuditRecord(BaseAuditRecord auditData, AuditLogWriter writer)
	{
		if (auditData == null || writer == null)
		{
			return;
		}
		using RecordSerializer recordSerializer = new RecordSerializer();
		string jsonData = recordSerializer.Write(auditData);
		if (writer(auditData, jsonData))
		{
			UpdatePerfCounter();
		}
	}

	private static void UpdatePerfCounter()
	{
		if (perfCounter == null)
		{
			if (string.IsNullOrEmpty(PerfCounterCategory) || string.IsNullOrEmpty(PerfCounterName) || !PerformanceCounterCategory.CounterExists(PerfCounterName, PerfCounterCategory))
			{
				return;
			}
			lock (lockObject)
			{
				if (perfCounter == null)
				{
					perfCounter = new PerformanceCounter(PerfCounterCategory, PerfCounterName, readOnly: false);
				}
			}
		}
		perfCounter.Increment();
	}
}
