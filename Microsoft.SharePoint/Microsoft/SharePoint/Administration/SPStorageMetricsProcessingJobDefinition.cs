using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AB5 RID: 2741
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("7D041F68-C27A-4471-A2F6-B6BC070B6FBF")]
	internal class SPStorageMetricsProcessingJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x06007453 RID: 29779 RVA: 0x0035856D File Offset: 0x0035676D
		public SPStorageMetricsProcessingJobDefinition()
		{
		}

		// Token: 0x06007454 RID: 29780 RVA: 0x00358575 File Offset: 0x00356775
		public SPStorageMetricsProcessingJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170021AC RID: 8620
		// (get) Token: 0x06007455 RID: 29781 RVA: 0x0035857F File Offset: 0x0035677F
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleStorageMetricsProcessing", new object[0]);
			}
		}

		// Token: 0x170021AD RID: 8621
		// (get) Token: 0x06007456 RID: 29782 RVA: 0x00358591 File Offset: 0x00356791
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPStorageMetricsProcessingJobDescription", new object[0]);
			}
		}

		// Token: 0x06007457 RID: 29783 RVA: 0x003585A4 File Offset: 0x003567A4
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (db.IsReadOnly)
			{
				return;
			}
			SPWebApplication spwebApplication = base.Parent as SPWebApplication;
			uint num = (uint)(spwebApplication.StorageMetricsProcessingDuration * 2 * 1000);
			int? num2 = null;
			DateTime? dateTime = null;
			double num3 = 0.0;
			bool flag = false;
			ULSCatBase msoulscat_WSS_Timer = ULSCat.msoulscat_WSS_Timer;
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope(flag, 0U, msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Storage Metrics processing timer job", true, true, true, null, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(num)
			}))
			{
				SPStorageMetricsProcessingJobDefinition.ProcessStorageMetricsChanges(db, spwebApplication, out num2, out dateTime);
				if (spmonitoredScope.m_ExecutionTime != null)
				{
					num3 = spmonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds;
				}
			}
			string text = string.Format(CultureInfo.InvariantCulture, "ProcessStorageMetricsChanges : DatabaseId : {0}, Database Name : {1} Rows Processed : {2} Processing Time (ms) : {3:F0} End of Queue Time : {4}", new object[]
			{
				db.Id,
				db.Name ?? "Unknown",
				num2 ?? (-1),
				num3,
				dateTime ?? DateTime.MinValue
			});
			ULS.SendTraceTag(8156487U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, text);
			if (dateTime != null)
			{
				int days = (DateTime.UtcNow - dateTime.Value).Days;
				int storageMetricsProcessingJobDelayThreshold = SPStorageMetricsProcessingJobDefinition.GetStorageMetricsProcessingJobDelayThreshold(db.WebApplication);
				if (days > storageMetricsProcessingJobDelayThreshold)
				{
					text = string.Format(CultureInfo.InvariantCulture, "ProcessStorageMetricsChanges (Stale data) : This database has not completed processing the whole table for a while. It needs attention. : DatabaseId : {0}, Database Name : {1} End of Queue Time : {2}, Difference in days : {3}, Threshold : {4}", new object[]
					{
						db.Id,
						db.Name ?? "Unknown",
						dateTime,
						days,
						storageMetricsProcessingJobDelayThreshold
					});
					ULS.SendTraceTag(8693600U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, text);
				}
			}
			if (db.SupportsProcessStorageMetricsChangesV2)
			{
				bool flag2 = true;
				string text2 = "LastCleanupProcessForStorageMetrics";
				string databaseInformation = db.GetDatabaseInformation(text2);
				if (!string.IsNullOrEmpty(databaseInformation))
				{
					DateTime dateTime2;
					if (DateTime.TryParse(databaseInformation, out dateTime2))
					{
						if ((DateTime.UtcNow - dateTime2).Days < 1)
						{
							flag2 = false;
						}
					}
					else
					{
						ULS.SendTraceTag(8156488U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ProcessStorageMetricsChanges (Cleanup): Parse Failure LastCleanupProcessForStorageMetrics property. Value = '{0}'", new object[] { dateTime2 });
					}
				}
				if (flag2)
				{
					num3 = 0.0;
					bool flag3 = false;
					ULSCatBase msoulscat_WSS_Timer2 = ULSCat.msoulscat_WSS_Timer;
					using (SPMonitoredScope spmonitoredScope2 = new SPMonitoredScope(flag3, 0U, msoulscat_WSS_Timer2, ULSTraceLevel.Medium, "Storage Metrics processing timer job : Cleanup phase", true, true, true, null, new ISPScopedPerformanceMonitor[]
					{
						new SPExecutionTimeCounter(num)
					}))
					{
						SPStorageMetricsProcessingJobDefinition.CleanupProcessStorageMetricsChanges(db, spwebApplication, out num2);
						if (spmonitoredScope2.m_ExecutionTime != null)
						{
							num3 = spmonitoredScope2.m_ExecutionTime.ElapsedTime.TotalMilliseconds;
						}
					}
					text = string.Format(CultureInfo.InvariantCulture, "ProcessStorageMetricsChanges (Cleanup Storage Metrics) : DatabaseId : {0}, Database Name : {1} Rows Processed : {2} Processing Time (ms) : {3:F0}", new object[]
					{
						db.Id,
						db.Name ?? "Unknown",
						num2 ?? (-1),
						num3
					});
					ULS.SendTraceTag(8156489U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, text);
					db.SetDatabaseInformation(text2, DateTime.UtcNow.ToString(CultureInfo.InvariantCulture));
				}
			}
		}

		// Token: 0x06007458 RID: 29784 RVA: 0x00358948 File Offset: 0x00356B48
		private static int GetStorageMetricsProcessingJobDelayThreshold(SPWebApplication wa)
		{
			int num;
			if (!SPUtility.GetPropertyValueFromWebApplicationPropertyBag<int>(wa, "StorageMetricsProcessingJobDelayThreshold", out num))
			{
				num = 15;
			}
			return num;
		}

		// Token: 0x06007459 RID: 29785 RVA: 0x00358968 File Offset: 0x00356B68
		private static void CleanupProcessStorageMetricsChanges(SPContentDatabase db, SPWebApplication wa, out int? processedRowCount)
		{
			SqlParameter sqlParameter = null;
			processedRowCount = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_CleanupStorageMetricsChangesTable(new int?(wa.StorageMetricsProcessingDuration), out sqlParameter))
			{
				db.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
			if (sqlParameter != null)
			{
				processedRowCount = sqlParameter.Value as int?;
			}
		}

		// Token: 0x0600745A RID: 29786 RVA: 0x003589D8 File Offset: 0x00356BD8
		private static void ProcessStorageMetricsChanges(SPContentDatabase db, SPWebApplication wa, out int? processedRowCount, out DateTime? EndOfQueueTime)
		{
			processedRowCount = null;
			EndOfQueueTime = null;
			if (db.SupportsProcessStorageMetricsChangesV4)
			{
				SPStorageMetricsProcessingJobDefinition.ProcessStorageMetricsChangesV4(db, wa.StorageMetricsProcessingDuration, out processedRowCount, out EndOfQueueTime);
				return;
			}
			if (db.SupportsProcessStorageMetricsChangesV3)
			{
				SPStorageMetricsProcessingJobDefinition.ProcessStorageMetricsChangesV3(db, wa.StorageMetricsProcessingDuration, out processedRowCount, out EndOfQueueTime);
				return;
			}
			if (db.SupportsProcessStorageMetricsChangesV2)
			{
				SPStorageMetricsProcessingJobDefinition.ProcessStorageMetricsChangesV2(db, wa.StorageMetricsProcessingDuration, out processedRowCount, out EndOfQueueTime);
				return;
			}
			SPStorageMetricsProcessingJobDefinition.ProcessStorageMetricsChangesV1(db, wa.StorageMetricsProcessingDuration);
		}

		// Token: 0x0600745B RID: 29787 RVA: 0x00358A44 File Offset: 0x00356C44
		private static void ProcessStorageMetricsChangesV1(SPContentDatabase db, int storageMetricsProcessingDuration)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ProcessStorageMetricsChanges(new int?(storageMetricsProcessingDuration)))
			{
				db.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x0600745C RID: 29788 RVA: 0x00358A8C File Offset: 0x00356C8C
		private static void ProcessStorageMetricsChangesV2(SPContentDatabase db, int storageMetricsProcessingDuration, out int? processedRowCount, out DateTime? EndOfQueueTime)
		{
			SqlParameter sqlParameter;
			SqlParameter sqlParameter2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ProcessStorageMetricsChangesV2(new int?(storageMetricsProcessingDuration), out sqlParameter, out sqlParameter2))
			{
				db.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
			processedRowCount = sqlParameter.Value as int?;
			EndOfQueueTime = sqlParameter2.Value as DateTime?;
		}

		// Token: 0x0600745D RID: 29789 RVA: 0x00358B04 File Offset: 0x00356D04
		private static void ProcessStorageMetricsChangesV3(SPContentDatabase db, int storageMetricsProcessingDuration, out int? processedRowCount, out DateTime? EndOfQueueTime)
		{
			SqlParameter sqlParameter;
			SqlParameter sqlParameter2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ProcessStorageMetricsChangesV3(new int?(storageMetricsProcessingDuration), out sqlParameter, out sqlParameter2))
			{
				db.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
			processedRowCount = sqlParameter.Value as int?;
			EndOfQueueTime = sqlParameter2.Value as DateTime?;
		}

		// Token: 0x0600745E RID: 29790 RVA: 0x00358B7C File Offset: 0x00356D7C
		private static void ProcessStorageMetricsChangesV4(SPContentDatabase db, int storageMetricsProcessingDuration, out int? processedRowCount, out DateTime? EndOfQueueTime)
		{
			SqlParameter sqlParameter;
			SqlParameter sqlParameter2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ProcessStorageMetricsChangesV4(new int?(storageMetricsProcessingDuration), out sqlParameter, out sqlParameter2))
			{
				db.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
			processedRowCount = sqlParameter.Value as int?;
			EndOfQueueTime = sqlParameter2.Value as DateTime?;
		}

		// Token: 0x0400433A RID: 17210
		internal const string DefaultName = "job-storage-metrics-processing";
	}
}
