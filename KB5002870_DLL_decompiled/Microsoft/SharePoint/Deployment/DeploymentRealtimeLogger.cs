using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Script.Serialization;
using AbsBlobStore.Migration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class DeploymentRealtimeLogger
{
	private const uint MIN_INTERVAL_SECONDS = 5u;

	private const uint MIN_INTERVAL_SECONDS_COPYJOB = 2u;

	private const uint MIN_INTERVAL_SECONDS_DEBUG = 60u;

	private DateTime m_lastLogTime = DateTime.MinValue;

	private DateTime m_lastLogTimeDebug = DateTime.MinValue;

	private SPPerformanceCounter cpuPerformanceCounter;

	private SPPerformanceCounter memoryPerformanceCounter;

	private SPPerformanceCounter physicalDiskReadsPerformanceCounter;

	private SPPerformanceCounter physicalDiskWritesPerformanceCounter;

	private SPPerformanceCounter avgDiskQueueLengthPerformanceCounter;

	public Guid SharePointJobId { get; set; }

	public int TotalRetryCount { get; set; }

	public SPRealtimeLog RealtimeLogger { get; set; }

	public SPMigrationWorkItemPayload WorkItemPayload { get; set; }

	public SPDeploymentDirection MigrationDirection { get; set; }

	public SPMigrationType MigrationType { get; set; }

	private string CurrentUtcTime => DateTime.UtcNow.ToString("MM/dd/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture);

	public string CpuUsage => cpuPerformanceCounter.NextValue().ToString();

	public string AvailableRAM => memoryPerformanceCounter.NextValue().ToString();

	public string PhysicalDiskReads => physicalDiskReadsPerformanceCounter.NextValue().ToString();

	public string PhysicalDiskWrites => physicalDiskWritesPerformanceCounter.NextValue().ToString();

	public string avgDiskQueueLength => avgDiskQueueLengthPerformanceCounter.NextValue().ToString();

	public DeploymentRealtimeLogger()
	{
		RealtimeLogger = null;
	}

	public DeploymentRealtimeLogger(string debugQueue)
	{
		RealtimeLogger = null;
	}

	public DeploymentRealtimeLogger(Guid jobId, int totalRetryCount, IngestionTaskKey ingestionTaksKey, byte[] key, SPMigrationJobEncryptionMethod encryptionMethod)
		: this(jobId, totalRetryCount, null, ingestionTaksKey, key, encryptionMethod)
	{
	}

	public DeploymentRealtimeLogger(Guid jobId, int totalRetryCount, string customerQueueUri, string debugQueueUri, byte[] key, SPMigrationJobEncryptionMethod encryptionMethod, SPMigrationType migrationType, SPDeploymentDirection migrationDirection)
	{
		RealtimeLogger = null;
	}

	public DeploymentRealtimeLogger(Guid jobId, int totalRetryCount, string logPath, IngestionTaskKey ingestionTaksKey, byte[] key, SPMigrationJobEncryptionMethod encryptionMethod)
	{
		RealtimeLogger = null;
	}

	public void LogJobQueued(SPSite site, SPMigrationWorkItemPayload spMigrationWorkItemPayload, DateTime scheduleDate, string azureContainerManifestUri, string azureContainerSourceUri)
	{
	}

	public void LogJobDeleted(string jobId)
	{
	}

	public void LogJobStart(string siteId, string siteUrl, string webId, string dbId, string subscriptionId, SPWorkItem workitem, bool isRestart = false)
	{
	}

	public void LogJobProgress(LoggerStatistics stats)
	{
	}

	public void LogJobProgress(LoggerStatistics stats, string lastObjectId, SPMigrationType jobType = SPMigrationType.None)
	{
	}

	public void LogJobProperty(SPExportSettings exportSettings)
	{
	}

	public void LogJobError(string severity, IDictionary<RealTimerLoggerErrorField, string> keyErrorFields)
	{
	}

	public void LogJobEndUponJobLevelFailure(string errorLogFileLocation)
	{
	}

	public void LogJobEnd(string errorLogFileLocation)
	{
	}

	public void LogJobEnd(LoggerStatistics stats, string errorLogFileLocation)
	{
	}

	public void LogJobCancel(bool cancelledByUser)
	{
	}

	public void LogJobPrep(SPWorkItem workitem, Dictionary<Guid, SPMigrationJobThread> jobList)
	{
	}

	public void ReportWorkItemState(SPWorkItem workItem, string message)
	{
	}

	public void LogContainerProvisioned(Guid siteSubscriptionId, string dataContainer, string metaDataContainer, DateTime expiration, long duration)
	{
	}

	public void LogQueueProvisioned(Guid siteSubscriptionId, string queueForLog, DateTime expiration, long duration)
	{
	}

	public void LogUnableToProvisionResource(Guid siteSubscriptionId, ProvisionedResourceType resourceType)
	{
	}

	public void LogUnableToRegisterJobInQueue(Guid jobId, Guid siteId, string error)
	{
	}

	public void LogMigrationLogFileCreation(string fileName)
	{
	}

	public void LogJobFinishedObjectInfo(Guid jobId, string sourceObjectFullUrl, string targetServerUrl, Guid targetSiteId, Guid targetWebId, Guid targetListId, Guid targetObjectUniqueId)
	{
	}

	public void AddDebugQueue(string debugQueue)
	{
	}

	public void AddReportingQueue(string queuePath, bool retryOnFailure = true)
	{
	}

	public void LogMigrationJobPing(int serverHealthScore, int availableMigrationThreads, int activeJobsCount)
	{
	}

	private Dictionary<string, string> ConstructJobStatisticsStream(string eventName, LoggerStatistics stats)
	{
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("Event", eventName);
			dictionary.Add("JobId", SharePointJobId.ToString());
			dictionary.Add("Time", CurrentUtcTime);
			dictionary.Add("FilesCreated", stats.FilesCreated.ToString());
			dictionary.Add("BytesProcessed", stats.ByteProcessed.ToString());
			dictionary.Add("ObjectsProcessed", stats.ObjectsProcessed.ToString());
			dictionary.Add("TotalExpectedSPObjects", stats.ObjectsTotal.ToString());
			dictionary.Add("TotalErrors", stats.Errors.ToString());
			dictionary.Add("TotalWarnings", stats.Warnings.ToString());
			dictionary.Add("TotalRetryCount", TotalRetryCount.ToString());
			dictionary.Add("MigrationType", MigrationType.ToString());
			dictionary.Add("MigrationDirection", MigrationDirection.ToString());
			Dictionary<string, string> dictionary2 = dictionary;
			string value = string.Empty;
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			if (stats.CreatedOrUpdatedFileStatsBySize != null)
			{
				value = javaScriptSerializer.Serialize(stats.CreatedOrUpdatedFileStatsBySize);
			}
			dictionary2.Add("CreatedOrUpdatedFileStatsBySize", value);
			if (stats.ObjectStatsByType != null)
			{
				value = javaScriptSerializer.Serialize(stats.ObjectStatsByType);
			}
			dictionary2.Add("ObjectsStatsByType", value);
			if (WorkItemPayload != null)
			{
				dictionary2.Add("TotalExpectedBytes", WorkItemPayload.totalExpectedBytes.ToString());
			}
			return dictionary2;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23700934u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Failed to create queue message for event {0} with exception: {1}.", eventName, ex);
			return null;
		}
	}

	private void InitializePerformanceCounters()
	{
		try
		{
			if (cpuPerformanceCounter == null)
			{
				cpuPerformanceCounter = new SPPerformanceCounter("Processor", "% Processor Time", "_Total");
			}
			if (memoryPerformanceCounter == null)
			{
				memoryPerformanceCounter = new SPPerformanceCounter("Memory", "Available MBytes");
			}
			if (physicalDiskReadsPerformanceCounter == null)
			{
				physicalDiskReadsPerformanceCounter = new SPPerformanceCounter("PhysicalDisk", "Disk Reads/sec", "_Total");
			}
			if (physicalDiskWritesPerformanceCounter == null)
			{
				physicalDiskWritesPerformanceCounter = new SPPerformanceCounter("PhysicalDisk", "Disk Writes/sec", "_Total");
			}
			if (avgDiskQueueLengthPerformanceCounter == null)
			{
				avgDiskQueueLengthPerformanceCounter = new SPPerformanceCounter("PhysicalDisk", "Avg. Disk Queue Length", "_Total");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35767823u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Failed to initialize the performance counters. Exception: {0}.", ex);
		}
	}
}
