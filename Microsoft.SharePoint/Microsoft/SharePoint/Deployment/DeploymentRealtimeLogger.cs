using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Script.Serialization;
using AbsBlobStore.Migration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001775 RID: 6005
	internal class DeploymentRealtimeLogger
	{
		// Token: 0x17004CE5 RID: 19685
		// (get) Token: 0x0600F8CE RID: 63694 RVA: 0x00611878 File Offset: 0x0060FA78
		// (set) Token: 0x0600F8CF RID: 63695 RVA: 0x00611880 File Offset: 0x0060FA80
		public Guid SharePointJobId { get; set; }

		// Token: 0x17004CE6 RID: 19686
		// (get) Token: 0x0600F8D0 RID: 63696 RVA: 0x00611889 File Offset: 0x0060FA89
		// (set) Token: 0x0600F8D1 RID: 63697 RVA: 0x00611891 File Offset: 0x0060FA91
		public int TotalRetryCount { get; set; }

		// Token: 0x17004CE7 RID: 19687
		// (get) Token: 0x0600F8D2 RID: 63698 RVA: 0x0061189A File Offset: 0x0060FA9A
		// (set) Token: 0x0600F8D3 RID: 63699 RVA: 0x006118A2 File Offset: 0x0060FAA2
		public SPRealtimeLog RealtimeLogger { get; set; }

		// Token: 0x17004CE8 RID: 19688
		// (get) Token: 0x0600F8D4 RID: 63700 RVA: 0x006118AB File Offset: 0x0060FAAB
		// (set) Token: 0x0600F8D5 RID: 63701 RVA: 0x006118B3 File Offset: 0x0060FAB3
		public SPMigrationWorkItemPayload WorkItemPayload { get; set; }

		// Token: 0x17004CE9 RID: 19689
		// (get) Token: 0x0600F8D6 RID: 63702 RVA: 0x006118BC File Offset: 0x0060FABC
		// (set) Token: 0x0600F8D7 RID: 63703 RVA: 0x006118C4 File Offset: 0x0060FAC4
		public SPDeploymentDirection MigrationDirection { get; set; }

		// Token: 0x17004CEA RID: 19690
		// (get) Token: 0x0600F8D8 RID: 63704 RVA: 0x006118CD File Offset: 0x0060FACD
		// (set) Token: 0x0600F8D9 RID: 63705 RVA: 0x006118D5 File Offset: 0x0060FAD5
		public SPMigrationType MigrationType { get; set; }

		// Token: 0x17004CEB RID: 19691
		// (get) Token: 0x0600F8DA RID: 63706 RVA: 0x006118E0 File Offset: 0x0060FAE0
		private string CurrentUtcTime
		{
			get
			{
				return DateTime.UtcNow.ToString("MM/dd/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x17004CEC RID: 19692
		// (get) Token: 0x0600F8DB RID: 63707 RVA: 0x00611904 File Offset: 0x0060FB04
		public string CpuUsage
		{
			get
			{
				return this.cpuPerformanceCounter.NextValue().ToString();
			}
		}

		// Token: 0x17004CED RID: 19693
		// (get) Token: 0x0600F8DC RID: 63708 RVA: 0x00611924 File Offset: 0x0060FB24
		public string AvailableRAM
		{
			get
			{
				return this.memoryPerformanceCounter.NextValue().ToString();
			}
		}

		// Token: 0x17004CEE RID: 19694
		// (get) Token: 0x0600F8DD RID: 63709 RVA: 0x00611944 File Offset: 0x0060FB44
		public string PhysicalDiskReads
		{
			get
			{
				return this.physicalDiskReadsPerformanceCounter.NextValue().ToString();
			}
		}

		// Token: 0x17004CEF RID: 19695
		// (get) Token: 0x0600F8DE RID: 63710 RVA: 0x00611964 File Offset: 0x0060FB64
		public string PhysicalDiskWrites
		{
			get
			{
				return this.physicalDiskWritesPerformanceCounter.NextValue().ToString();
			}
		}

		// Token: 0x17004CF0 RID: 19696
		// (get) Token: 0x0600F8DF RID: 63711 RVA: 0x00611984 File Offset: 0x0060FB84
		public string avgDiskQueueLength
		{
			get
			{
				return this.avgDiskQueueLengthPerformanceCounter.NextValue().ToString();
			}
		}

		// Token: 0x0600F8E0 RID: 63712 RVA: 0x006119A4 File Offset: 0x0060FBA4
		public DeploymentRealtimeLogger()
		{
			this.RealtimeLogger = null;
		}

		// Token: 0x0600F8E1 RID: 63713 RVA: 0x006119C9 File Offset: 0x0060FBC9
		public DeploymentRealtimeLogger(string debugQueue)
		{
			this.RealtimeLogger = null;
		}

		// Token: 0x0600F8E2 RID: 63714 RVA: 0x006119EE File Offset: 0x0060FBEE
		public DeploymentRealtimeLogger(Guid jobId, int totalRetryCount, IngestionTaskKey ingestionTaksKey, byte[] key, SPMigrationJobEncryptionMethod encryptionMethod)
			: this(jobId, totalRetryCount, null, ingestionTaksKey, key, encryptionMethod)
		{
		}

		// Token: 0x0600F8E3 RID: 63715 RVA: 0x006119FE File Offset: 0x0060FBFE
		public DeploymentRealtimeLogger(Guid jobId, int totalRetryCount, string customerQueueUri, string debugQueueUri, byte[] key, SPMigrationJobEncryptionMethod encryptionMethod, SPMigrationType migrationType, SPDeploymentDirection migrationDirection)
		{
			this.RealtimeLogger = null;
		}

		// Token: 0x0600F8E4 RID: 63716 RVA: 0x00611A23 File Offset: 0x0060FC23
		public DeploymentRealtimeLogger(Guid jobId, int totalRetryCount, string logPath, IngestionTaskKey ingestionTaksKey, byte[] key, SPMigrationJobEncryptionMethod encryptionMethod)
		{
			this.RealtimeLogger = null;
		}

		// Token: 0x0600F8E5 RID: 63717 RVA: 0x00611A48 File Offset: 0x0060FC48
		public void LogJobQueued(SPSite site, SPMigrationWorkItemPayload spMigrationWorkItemPayload, DateTime scheduleDate, string azureContainerManifestUri, string azureContainerSourceUri)
		{
		}

		// Token: 0x0600F8E6 RID: 63718 RVA: 0x00611A4A File Offset: 0x0060FC4A
		public void LogJobDeleted(string jobId)
		{
		}

		// Token: 0x0600F8E7 RID: 63719 RVA: 0x00611A4C File Offset: 0x0060FC4C
		public void LogJobStart(string siteId, string siteUrl, string webId, string dbId, string subscriptionId, SPWorkItem workitem, bool isRestart = false)
		{
		}

		// Token: 0x0600F8E8 RID: 63720 RVA: 0x00611A4E File Offset: 0x0060FC4E
		public void LogJobProgress(LoggerStatistics stats)
		{
		}

		// Token: 0x0600F8E9 RID: 63721 RVA: 0x00611A50 File Offset: 0x0060FC50
		public void LogJobProgress(LoggerStatistics stats, string lastObjectId, SPMigrationType jobType = SPMigrationType.None)
		{
		}

		// Token: 0x0600F8EA RID: 63722 RVA: 0x00611A52 File Offset: 0x0060FC52
		public void LogJobProperty(SPExportSettings exportSettings)
		{
		}

		// Token: 0x0600F8EB RID: 63723 RVA: 0x00611A54 File Offset: 0x0060FC54
		public void LogJobError(string severity, IDictionary<RealTimerLoggerErrorField, string> keyErrorFields)
		{
		}

		// Token: 0x0600F8EC RID: 63724 RVA: 0x00611A56 File Offset: 0x0060FC56
		public void LogJobEndUponJobLevelFailure(string errorLogFileLocation)
		{
		}

		// Token: 0x0600F8ED RID: 63725 RVA: 0x00611A58 File Offset: 0x0060FC58
		public void LogJobEnd(string errorLogFileLocation)
		{
		}

		// Token: 0x0600F8EE RID: 63726 RVA: 0x00611A5A File Offset: 0x0060FC5A
		public void LogJobEnd(LoggerStatistics stats, string errorLogFileLocation)
		{
		}

		// Token: 0x0600F8EF RID: 63727 RVA: 0x00611A5C File Offset: 0x0060FC5C
		public void LogJobCancel(bool cancelledByUser)
		{
		}

		// Token: 0x0600F8F0 RID: 63728 RVA: 0x00611A5E File Offset: 0x0060FC5E
		public void LogJobPrep(SPWorkItem workitem, Dictionary<Guid, SPMigrationJobThread> jobList)
		{
		}

		// Token: 0x0600F8F1 RID: 63729 RVA: 0x00611A60 File Offset: 0x0060FC60
		public void ReportWorkItemState(SPWorkItem workItem, string message)
		{
		}

		// Token: 0x0600F8F2 RID: 63730 RVA: 0x00611A62 File Offset: 0x0060FC62
		public void LogContainerProvisioned(Guid siteSubscriptionId, string dataContainer, string metaDataContainer, DateTime expiration, long duration)
		{
		}

		// Token: 0x0600F8F3 RID: 63731 RVA: 0x00611A64 File Offset: 0x0060FC64
		public void LogQueueProvisioned(Guid siteSubscriptionId, string queueForLog, DateTime expiration, long duration)
		{
		}

		// Token: 0x0600F8F4 RID: 63732 RVA: 0x00611A66 File Offset: 0x0060FC66
		public void LogUnableToProvisionResource(Guid siteSubscriptionId, ProvisionedResourceType resourceType)
		{
		}

		// Token: 0x0600F8F5 RID: 63733 RVA: 0x00611A68 File Offset: 0x0060FC68
		public void LogUnableToRegisterJobInQueue(Guid jobId, Guid siteId, string error)
		{
		}

		// Token: 0x0600F8F6 RID: 63734 RVA: 0x00611A6A File Offset: 0x0060FC6A
		public void LogMigrationLogFileCreation(string fileName)
		{
		}

		// Token: 0x0600F8F7 RID: 63735 RVA: 0x00611A6C File Offset: 0x0060FC6C
		public void LogJobFinishedObjectInfo(Guid jobId, string sourceObjectFullUrl, string targetServerUrl, Guid targetSiteId, Guid targetWebId, Guid targetListId, Guid targetObjectUniqueId)
		{
		}

		// Token: 0x0600F8F8 RID: 63736 RVA: 0x00611A6E File Offset: 0x0060FC6E
		public void AddDebugQueue(string debugQueue)
		{
		}

		// Token: 0x0600F8F9 RID: 63737 RVA: 0x00611A70 File Offset: 0x0060FC70
		public void AddReportingQueue(string queuePath, bool retryOnFailure = true)
		{
		}

		// Token: 0x0600F8FA RID: 63738 RVA: 0x00611A72 File Offset: 0x0060FC72
		public void LogMigrationJobPing(int serverHealthScore, int availableMigrationThreads, int activeJobsCount)
		{
		}

		// Token: 0x0600F8FB RID: 63739 RVA: 0x00611A74 File Offset: 0x0060FC74
		private Dictionary<string, string> ConstructJobStatisticsStream(string eventName, LoggerStatistics stats)
		{
			Dictionary<string, string> dictionary2;
			try
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{ "Event", eventName },
					{
						"JobId",
						this.SharePointJobId.ToString()
					},
					{ "Time", this.CurrentUtcTime },
					{
						"FilesCreated",
						stats.FilesCreated.ToString()
					},
					{
						"BytesProcessed",
						stats.ByteProcessed.ToString()
					},
					{
						"ObjectsProcessed",
						stats.ObjectsProcessed.ToString()
					},
					{
						"TotalExpectedSPObjects",
						stats.ObjectsTotal.ToString()
					},
					{
						"TotalErrors",
						stats.Errors.ToString()
					},
					{
						"TotalWarnings",
						stats.Warnings.ToString()
					},
					{
						"TotalRetryCount",
						this.TotalRetryCount.ToString()
					},
					{
						"MigrationType",
						this.MigrationType.ToString()
					},
					{
						"MigrationDirection",
						this.MigrationDirection.ToString()
					}
				};
				string text = string.Empty;
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				if (stats.CreatedOrUpdatedFileStatsBySize != null)
				{
					text = javaScriptSerializer.Serialize(stats.CreatedOrUpdatedFileStatsBySize);
				}
				dictionary.Add("CreatedOrUpdatedFileStatsBySize", text);
				if (stats.ObjectStatsByType != null)
				{
					text = javaScriptSerializer.Serialize(stats.ObjectStatsByType);
				}
				dictionary.Add("ObjectsStatsByType", text);
				if (this.WorkItemPayload != null)
				{
					dictionary.Add("TotalExpectedBytes", this.WorkItemPayload.totalExpectedBytes.ToString());
				}
				dictionary2 = dictionary;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23700934U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to create queue message for event {0} with exception: {1}.", new object[] { eventName, ex });
				dictionary2 = null;
			}
			return dictionary2;
		}

		// Token: 0x0600F8FC RID: 63740 RVA: 0x00611C78 File Offset: 0x0060FE78
		private void InitializePerformanceCounters()
		{
			try
			{
				if (this.cpuPerformanceCounter == null)
				{
					this.cpuPerformanceCounter = new SPPerformanceCounter("Processor", "% Processor Time", "_Total");
				}
				if (this.memoryPerformanceCounter == null)
				{
					this.memoryPerformanceCounter = new SPPerformanceCounter("Memory", "Available MBytes");
				}
				if (this.physicalDiskReadsPerformanceCounter == null)
				{
					this.physicalDiskReadsPerformanceCounter = new SPPerformanceCounter("PhysicalDisk", "Disk Reads/sec", "_Total");
				}
				if (this.physicalDiskWritesPerformanceCounter == null)
				{
					this.physicalDiskWritesPerformanceCounter = new SPPerformanceCounter("PhysicalDisk", "Disk Writes/sec", "_Total");
				}
				if (this.avgDiskQueueLengthPerformanceCounter == null)
				{
					this.avgDiskQueueLengthPerformanceCounter = new SPPerformanceCounter("PhysicalDisk", "Avg. Disk Queue Length", "_Total");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35767823U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Failed to initialize the performance counters. Exception: {0}.", new object[] { ex });
			}
		}

		// Token: 0x04009A5E RID: 39518
		private const uint MIN_INTERVAL_SECONDS = 5U;

		// Token: 0x04009A5F RID: 39519
		private const uint MIN_INTERVAL_SECONDS_COPYJOB = 2U;

		// Token: 0x04009A60 RID: 39520
		private const uint MIN_INTERVAL_SECONDS_DEBUG = 60U;

		// Token: 0x04009A61 RID: 39521
		private DateTime m_lastLogTime = DateTime.MinValue;

		// Token: 0x04009A62 RID: 39522
		private DateTime m_lastLogTimeDebug = DateTime.MinValue;

		// Token: 0x04009A63 RID: 39523
		private SPPerformanceCounter cpuPerformanceCounter;

		// Token: 0x04009A64 RID: 39524
		private SPPerformanceCounter memoryPerformanceCounter;

		// Token: 0x04009A65 RID: 39525
		private SPPerformanceCounter physicalDiskReadsPerformanceCounter;

		// Token: 0x04009A66 RID: 39526
		private SPPerformanceCounter physicalDiskWritesPerformanceCounter;

		// Token: 0x04009A67 RID: 39527
		private SPPerformanceCounter avgDiskQueueLengthPerformanceCounter;
	}
}
