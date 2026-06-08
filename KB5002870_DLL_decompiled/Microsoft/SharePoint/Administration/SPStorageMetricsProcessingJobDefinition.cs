using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("7D041F68-C27A-4471-A2F6-B6BC070B6FBF")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPStorageMetricsProcessingJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-storage-metrics-processing";

	public override string DisplayName => SPResource.GetString("TimerJobTitleStorageMetricsProcessing");

	public override string Description => SPResource.GetString("SPStorageMetricsProcessingJobDescription");

	public SPStorageMetricsProcessingJobDefinition()
	{
	}

	public SPStorageMetricsProcessingJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (db.IsReadOnly)
		{
			return;
		}
		SPWebApplication sPWebApplication = base.Parent as SPWebApplication;
		uint maxValue = (uint)(sPWebApplication.StorageMetricsProcessingDuration * 2 * 1000);
		int? processedRowCount = null;
		DateTime? EndOfQueueTime = null;
		double num = 0.0;
		ULSCatBase msoulscat_WSS_Timer = ULSCat.msoulscat_WSS_Timer;
		using (SPMonitoredScope sPMonitoredScope = new SPMonitoredScope(false, 0u, msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Storage Metrics processing timer job", true, true, true, null, new SPExecutionTimeCounter(maxValue)))
		{
			ProcessStorageMetricsChanges(db, sPWebApplication, out processedRowCount, out EndOfQueueTime);
			if (sPMonitoredScope.m_ExecutionTime != null)
			{
				num = sPMonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds;
			}
		}
		string output = string.Format(CultureInfo.InvariantCulture, "ProcessStorageMetricsChanges : DatabaseId : {0}, Database Name : {1} Rows Processed : {2} Processing Time (ms) : {3:F0} End of Queue Time : {4}", db.Id, db.Name ?? "Unknown", processedRowCount ?? (-1), num, EndOfQueueTime ?? DateTime.MinValue);
		ULS.SendTraceTag(8156487u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, output);
		if (EndOfQueueTime.HasValue)
		{
			int days = (DateTime.UtcNow - EndOfQueueTime.Value).Days;
			int storageMetricsProcessingJobDelayThreshold = GetStorageMetricsProcessingJobDelayThreshold(db.WebApplication);
			if (days > storageMetricsProcessingJobDelayThreshold)
			{
				output = string.Format(CultureInfo.InvariantCulture, "ProcessStorageMetricsChanges (Stale data) : This database has not completed processing the whole table for a while. It needs attention. : DatabaseId : {0}, Database Name : {1} End of Queue Time : {2}, Difference in days : {3}, Threshold : {4}", db.Id, db.Name ?? "Unknown", EndOfQueueTime, days, storageMetricsProcessingJobDelayThreshold);
				ULS.SendTraceTag(8693600u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, output);
			}
		}
		if (!db.SupportsProcessStorageMetricsChangesV2)
		{
			return;
		}
		bool flag = true;
		string name = "LastCleanupProcessForStorageMetrics";
		string databaseInformation = db.GetDatabaseInformation(name);
		if (!string.IsNullOrEmpty(databaseInformation))
		{
			if (DateTime.TryParse(databaseInformation, out var result))
			{
				if ((DateTime.UtcNow - result).Days < 1)
				{
					flag = false;
				}
			}
			else
			{
				ULS.SendTraceTag(8156488u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ProcessStorageMetricsChanges (Cleanup): Parse Failure LastCleanupProcessForStorageMetrics property. Value = '{0}'", result);
			}
		}
		if (!flag)
		{
			return;
		}
		num = 0.0;
		ULSCatBase msoulscat_WSS_Timer2 = ULSCat.msoulscat_WSS_Timer;
		using (SPMonitoredScope sPMonitoredScope2 = new SPMonitoredScope(false, 0u, msoulscat_WSS_Timer2, ULSTraceLevel.Medium, "Storage Metrics processing timer job : Cleanup phase", true, true, true, null, new SPExecutionTimeCounter(maxValue)))
		{
			CleanupProcessStorageMetricsChanges(db, sPWebApplication, out processedRowCount);
			if (sPMonitoredScope2.m_ExecutionTime != null)
			{
				num = sPMonitoredScope2.m_ExecutionTime.ElapsedTime.TotalMilliseconds;
			}
		}
		output = string.Format(CultureInfo.InvariantCulture, "ProcessStorageMetricsChanges (Cleanup Storage Metrics) : DatabaseId : {0}, Database Name : {1} Rows Processed : {2} Processing Time (ms) : {3:F0}", db.Id, db.Name ?? "Unknown", processedRowCount ?? (-1), num);
		ULS.SendTraceTag(8156489u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, output);
		db.SetDatabaseInformation(name, DateTime.UtcNow.ToString(CultureInfo.InvariantCulture));
	}

	private static int GetStorageMetricsProcessingJobDelayThreshold(SPWebApplication wa)
	{
		if (!SPUtility.GetPropertyValueFromWebApplicationPropertyBag<int>(wa, "StorageMetricsProcessingJobDelayThreshold", out var propertyValue))
		{
			return 15;
		}
		return propertyValue;
	}

	private static void CleanupProcessStorageMetricsChanges(SPContentDatabase db, SPWebApplication wa, out int? processedRowCount)
	{
		SqlParameter ProcessedRowCount = null;
		processedRowCount = null;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CleanupStorageMetricsChangesTable(wa.StorageMetricsProcessingDuration, out ProcessedRowCount))
		{
			db.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		if (ProcessedRowCount != null)
		{
			processedRowCount = ProcessedRowCount.Value as int?;
		}
	}

	private static void ProcessStorageMetricsChanges(SPContentDatabase db, SPWebApplication wa, out int? processedRowCount, out DateTime? EndOfQueueTime)
	{
		processedRowCount = null;
		EndOfQueueTime = null;
		if (db.SupportsProcessStorageMetricsChangesV4)
		{
			ProcessStorageMetricsChangesV4(db, wa.StorageMetricsProcessingDuration, out processedRowCount, out EndOfQueueTime);
		}
		else if (db.SupportsProcessStorageMetricsChangesV3)
		{
			ProcessStorageMetricsChangesV3(db, wa.StorageMetricsProcessingDuration, out processedRowCount, out EndOfQueueTime);
		}
		else if (db.SupportsProcessStorageMetricsChangesV2)
		{
			ProcessStorageMetricsChangesV2(db, wa.StorageMetricsProcessingDuration, out processedRowCount, out EndOfQueueTime);
		}
		else
		{
			ProcessStorageMetricsChangesV1(db, wa.StorageMetricsProcessingDuration);
		}
	}

	private static void ProcessStorageMetricsChangesV1(SPContentDatabase db, int storageMetricsProcessingDuration)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ProcessStorageMetricsChanges(storageMetricsProcessingDuration);
		db.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	private static void ProcessStorageMetricsChangesV2(SPContentDatabase db, int storageMetricsProcessingDuration, out int? processedRowCount, out DateTime? EndOfQueueTime)
	{
		SqlParameter ProcessedRowCount;
		SqlParameter EndOfQueueTime2;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ProcessStorageMetricsChangesV2(storageMetricsProcessingDuration, out ProcessedRowCount, out EndOfQueueTime2))
		{
			db.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		processedRowCount = ProcessedRowCount.Value as int?;
		EndOfQueueTime = EndOfQueueTime2.Value as DateTime?;
	}

	private static void ProcessStorageMetricsChangesV3(SPContentDatabase db, int storageMetricsProcessingDuration, out int? processedRowCount, out DateTime? EndOfQueueTime)
	{
		SqlParameter ProcessedRowCount;
		SqlParameter EndOfQueueTime2;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ProcessStorageMetricsChangesV3(storageMetricsProcessingDuration, out ProcessedRowCount, out EndOfQueueTime2))
		{
			db.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		processedRowCount = ProcessedRowCount.Value as int?;
		EndOfQueueTime = EndOfQueueTime2.Value as DateTime?;
	}

	private static void ProcessStorageMetricsChangesV4(SPContentDatabase db, int storageMetricsProcessingDuration, out int? processedRowCount, out DateTime? EndOfQueueTime)
	{
		SqlParameter ProcessedRowCount;
		SqlParameter EndOfQueueTime2;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ProcessStorageMetricsChangesV4(storageMetricsProcessingDuration, out ProcessedRowCount, out EndOfQueueTime2))
		{
			db.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		processedRowCount = ProcessedRowCount.Value as int?;
		EndOfQueueTime = EndOfQueueTime2.Value as DateTime?;
	}
}
