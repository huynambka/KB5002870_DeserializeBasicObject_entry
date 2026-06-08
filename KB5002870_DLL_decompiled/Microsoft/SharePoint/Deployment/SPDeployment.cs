using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPDeployment : IDisposable
{
	private const int ProgressEventObjectCount = 20;

	private const int MaxObjectFailureThreshold = 100;

	private DataFileManager m_dataFileManager;

	internal ObjectManager m_objectManager;

	internal SPDeploymentSchemaVersion m_schemaVersion;

	private int m_lastProgressEventObjectCount;

	private bool m_isDisposed;

	internal SPSite m_site;

	private bool m_Canceled;

	private bool m_jobDeleted;

	private DateTime m_lastCheckJobExistenceTime = DateTime.MinValue;

	private DateTime m_lastCheckTimeForSqlHealth = DateTime.MinValue;

	internal SPDeploymentSettings DeploymentSettings { get; set; }

	internal bool OperationCanceled => m_Canceled;

	internal string ConnectionString
	{
		get
		{
			SafeSqlConnectionStringBuilder connectionString = Site.ContentDatabase.ConnectionString;
			connectionString.ApplicationName = "Microsoft.SharePoint.Deployment";
			return connectionString.ToString();
		}
	}

	internal virtual string Name => null;

	protected SPSite Site
	{
		get
		{
			return m_site;
		}
		set
		{
			m_site = value;
		}
	}

	internal DataFileManager DataFileManager
	{
		get
		{
			return m_dataFileManager;
		}
		set
		{
			m_dataFileManager = value;
		}
	}

	internal int ObjectsTotal
	{
		get
		{
			if (DeploymentSettings != null)
			{
				return DeploymentSettings.Logger.Statistics.ObjectsTotal;
			}
			return 0;
		}
		set
		{
			if (DeploymentSettings != null)
			{
				DeploymentSettings.Logger.Statistics.SetObjectsTotal(value);
			}
		}
	}

	internal int ObjectsProcessed
	{
		get
		{
			if (DeploymentSettings != null)
			{
				return DeploymentSettings.Logger.Statistics.ObjectsProcessed;
			}
			return 0;
		}
		set
		{
			if (DeploymentSettings != null)
			{
				DeploymentSettings.Logger.Statistics.SetObjectsProcessed(value);
			}
			if (ObjectsProcessed - m_lastProgressEventObjectCount >= 20)
			{
				OnProgressUpdated();
				m_lastProgressEventObjectCount = ObjectsProcessed;
			}
		}
	}

	public event EventHandler<SPDeploymentEventArgs> Started;

	public event EventHandler<SPDeploymentEventArgs> Completed;

	public event EventHandler<SPDeploymentEventArgs> Canceled;

	public event EventHandler<SPDeploymentEventArgs> ProgressUpdated;

	public event EventHandler<SPDeploymentErrorEventArgs> Error;

	protected SPDeployment()
	{
		m_schemaVersion = new SPDeploymentSchemaVersion();
	}

	public abstract void Run();

	public virtual void Cancel()
	{
		m_Canceled = true;
		DeploymentSettings.Logger.RealTimeLogger.LogJobCancel(m_jobDeleted);
	}

	private void Log(DeploymentLogSeverity severity, string message)
	{
		DeploymentSettings.Logger.Log(severity, message);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		if (!m_isDisposed)
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}
	}

	protected virtual void Dispose(bool disposing)
	{
		m_isDisposed = true;
		if (m_site != null)
		{
			m_site.Dispose();
			m_site = null;
		}
	}

	internal void CheckCancel()
	{
		if (OperationCanceled)
		{
			OnCanceled();
			throw new SPException(SPResource.GetString("CanceledImportExport"));
		}
	}

	protected virtual void OnStarted()
	{
		SPDeploymentEventArgs e = new SPDeploymentEventArgs(SPDeploymentStatus.Started, ObjectsProcessed, ObjectsTotal, DataFileManager.DataFilePath);
		OnStarted(e);
	}

	protected virtual void OnStarted(SPDeploymentEventArgs e)
	{
		if (this.Started != null)
		{
			this.Started(this, e);
		}
	}

	protected virtual void OnCompleted()
	{
		if (this.Completed != null)
		{
			SPDeploymentEventArgs e = new SPDeploymentEventArgs(SPDeploymentStatus.Completed, ObjectsProcessed, ObjectsTotal, (DataFileManager != null) ? DataFileManager.DataFilePath : null);
			this.Completed(this, e);
		}
	}

	protected virtual void OnCanceled()
	{
		if (this.Canceled != null)
		{
			SPDeploymentEventArgs e = new SPDeploymentEventArgs(SPDeploymentStatus.Canceled, ObjectsProcessed, ObjectsTotal, DataFileManager.DataFilePath);
			this.Canceled(this, e);
		}
	}

	protected virtual void OnProgressUpdated()
	{
		if (this.ProgressUpdated != null)
		{
			SPDeploymentEventArgs e = new SPDeploymentEventArgs(SPDeploymentStatus.InProgress, ObjectsProcessed, ObjectsTotal, DataFileManager.DataFilePath);
			this.ProgressUpdated(this, e);
		}
	}

	internal virtual void OnError(SPDeploymentErrorEventArgs e)
	{
		if (this.Error != null)
		{
			this.Error(this, e);
		}
	}

	protected void CancelDeletedMigrationJob()
	{
		if (!DeploymentSettings.IsMigrationJob || DeploymentSettings.MigrationJobWorkItem == null)
		{
			return;
		}
		try
		{
			if (!(m_lastCheckJobExistenceTime == DateTime.MinValue) && m_lastCheckJobExistenceTime.AddSeconds(DeploymentSettings.CheckpointUpdateIntervalInSec).CompareTo(DateTime.Now) > 0)
			{
				return;
			}
			m_lastCheckJobExistenceTime = DateTime.Now;
			using SPSite sPSite = new SPSite(DeploymentSettings.MigrationJobWorkItem.SiteId);
			SPWorkItemCollection sPWorkItemCollection = new SPWorkItemCollection(sPSite.ContentDatabase, sPSite.RootWeb, null, SPMigrationJobDefinition.MigrationWorkItemType, Guid.Empty);
			sPWorkItemCollection.GetWorkItem(DeploymentSettings.JobId, out var _, out var rowCount, out var _);
			if (rowCount == 0)
			{
				ULS.SendTraceTag(18429001u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Migration job {0} could not be found in DB. Cancelling the job now.", DeploymentSettings.JobId);
				Log(DeploymentLogSeverity.Error, SPResource.GetString("MigrationJobNotExist", DeploymentSettings.JobId));
				m_jobDeleted = true;
				Cancel();
				CheckCancel();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18429002u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Failed to check migration job existence in order to cancel deleted migration job workitem. Error: {0}", ex.Message);
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				throw;
			}
		}
	}

	protected void CancelMigrationJobWithTooManyFailures()
	{
		if (DeploymentSettings.IsMigrationJob && DeploymentSettings.Logger.Statistics.Errors >= 100 && DeploymentSettings.MigrationType == SPMigrationType.None)
		{
			ULS.SendTraceTag(18429003u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Migration job exceeds the maximum allowable errors {0}. Cancelling the job now.", DeploymentSettings.Logger.Statistics.Errors);
			string text = SPResource.GetString("MigrationJobExceedsErrorThreshold", 100);
			Log(DeploymentLogSeverity.Error, text);
			DeploymentSettings.Logger.RealTimeLogger.LogJobError(DeploymentLogSeverity.Important.ToString(), new Dictionary<RealTimerLoggerErrorField, string> { 
			{
				RealTimerLoggerErrorField.Message,
				text
			} });
			Cancel();
			CheckCancel();
		}
	}

	protected void CheckAndWaitOnDbUtilization()
	{
		if (!DeploymentSettings.IsMigrationJob || !Site.ContentDatabase.IsSqlAzure || DeploymentSettings.DelayUponBadSqlHealthMilliseconds <= 0 || DeploymentSettings.CheckSqlHealthIntervalMilliseconds <= 0)
		{
			return;
		}
		try
		{
			if (m_lastCheckTimeForSqlHealth == DateTime.MinValue || m_lastCheckTimeForSqlHealth.AddMilliseconds(DeploymentSettings.CheckSqlHealthIntervalMilliseconds).CompareTo(DateTime.Now) <= 0)
			{
				m_lastCheckTimeForSqlHealth = DateTime.Now;
				int num = 0;
				int num2 = 3;
				double utilization;
				while ((utilization = Site.ContentDatabase.Utilization) >= DeploymentSettings.MaxDbUtilizationThreshold && num++ < num2)
				{
					ULS.SendTraceTag(36492366u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Throttle migration for {0} ms after db utilization check {1}. Current value: {2}; Threshold: {3}", DeploymentSettings.DelayUponBadSqlHealthMilliseconds, num, utilization, DeploymentSettings.MaxDbUtilizationThreshold);
					Thread.Sleep(DeploymentSettings.DelayUponBadSqlHealthMilliseconds);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36492367u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Failed to check db utilization. Error: {0}", ex.Message);
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				throw;
			}
		}
	}

	protected void UpdateRetryCount()
	{
		DeploymentSettings.LastObjectRetryCount++;
		DeploymentSettings.TotalJobRetryCount++;
		DeploymentSettings.Logger.RealTimeLogger.TotalRetryCount = DeploymentSettings.TotalJobRetryCount;
		string text = string.Format(CultureInfo.InvariantCulture, "Migration job {0} was stopped previously due to system error. Retrying migration job with the following info: last object in process {1}, last object retry count {2}, total job retry count {3}, last manifest file {4}, last manifest content MD5 {5}", DeploymentSettings.JobId, DeploymentSettings.LastObjectId, DeploymentSettings.LastObjectRetryCount, DeploymentSettings.TotalJobRetryCount, DeploymentSettings.LastManifestFileName, DeploymentSettings.LastManifestContentMD5);
		ULS.SendTraceTag(18429004u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text);
		DeploymentSettings.Logger.RealTimeLogger.LogJobError(DeploymentLogSeverity.Important.ToString(), new Dictionary<RealTimerLoggerErrorField, string> { 
		{
			RealTimerLoggerErrorField.Message,
			text
		} });
	}

	protected void SaveCheckpointObjectInfo()
	{
		try
		{
			if (DeploymentSettings.MigrationJobWorkItem == null)
			{
				return;
			}
			SPWorkItem migrationJobWorkItem = DeploymentSettings.MigrationJobWorkItem;
			SPMigrationWorkItemPayload sPMigrationWorkItemPayload;
			using (MemoryStream serializationStream = new MemoryStream(migrationJobWorkItem.BinaryPayload))
			{
				sPMigrationWorkItemPayload = new BinaryFormatter().Deserialize(serializationStream) as SPMigrationWorkItemPayload;
			}
			if (sPMigrationWorkItemPayload != null)
			{
				sPMigrationWorkItemPayload.lastManifestContentMD5 = DeploymentSettings.LastManifestContentMD5;
				sPMigrationWorkItemPayload.lastManifestFilename = DeploymentSettings.LastManifestFileName;
				sPMigrationWorkItemPayload.lastObjectId = DeploymentSettings.LastObjectId;
				sPMigrationWorkItemPayload.totalJobRetryCount = DeploymentSettings.TotalJobRetryCount;
				sPMigrationWorkItemPayload.totalLastObjectRetryCount = DeploymentSettings.LastObjectRetryCount;
				sPMigrationWorkItemPayload.processingMachineName = Environment.MachineName;
				sPMigrationWorkItemPayload.lastProcessingHeartBeat = DateTime.UtcNow;
				sPMigrationWorkItemPayload.jobStatus = MigrationWorkItemStatus.Started;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					new BinaryFormatter().Serialize(memoryStream, sPMigrationWorkItemPayload);
					migrationJobWorkItem.BinaryPayload = memoryStream.ToArray();
				}
				migrationJobWorkItem.Update();
				migrationJobWorkItem.SetUpdated(SPWorkItemCollection.Schema.BinaryPayload);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18429005u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Failed to update migration job binary payload information while saving checkpoint information. Error: {0}", ex);
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				throw;
			}
		}
	}

	protected void LogLastRealTimeEvent(Exception e)
	{
		if (e == null || !DeploymentLogger.IsCatastrophicSystemError(e))
		{
			DeploymentSettings.Logger.RealTimeLogger.LogJobEnd(DeploymentSettings.Logger.Statistics, DeploymentSettings.AzureContainerManifestUri);
		}
		else
		{
			DeploymentSettings.Logger.RealTimeLogger.LogJobProgress(DeploymentSettings.Logger.Statistics, DeploymentSettings.LastObjectId.ToString());
		}
	}

	internal virtual void RefreshSite(SPSite site)
	{
		m_site = site;
	}

	internal static string FormatTimeSpan(TimeSpan span)
	{
		if (span.Days > 0)
		{
			return span.Days.ToString("00", CultureInfo.InvariantCulture) + "." + span.Hours.ToString("00", CultureInfo.InvariantCulture) + ":" + span.Minutes.ToString("00", CultureInfo.InvariantCulture) + ":" + span.Seconds.ToString("00", CultureInfo.InvariantCulture);
		}
		return span.Hours.ToString("00", CultureInfo.InvariantCulture) + ":" + span.Minutes.ToString("00", CultureInfo.InvariantCulture) + ":" + span.Seconds.ToString("00", CultureInfo.InvariantCulture);
	}

	internal void Audit(bool start)
	{
		if (DeploymentSettings.MigrationType == SPMigrationType.Copy)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			stringBuilder.Append("<");
			if (string.IsNullOrEmpty(Name))
			{
				stringBuilder.Append("Deployment");
			}
			else
			{
				stringBuilder.Append(Name);
			}
			stringBuilder.Append(">");
			stringBuilder.AppendFormat("<RequestedBy>{0}</RequestedBy>", SPBackupRestore.GetRequestedBy());
			if (start)
			{
				stringBuilder.Append("<Start />");
			}
			else
			{
				stringBuilder.Append("<Completed />");
				stringBuilder.AppendFormat("<TotalItems>{0}</TotalItems>", ObjectsTotal);
			}
			stringBuilder.Append("</");
			if (string.IsNullOrEmpty(Name))
			{
				stringBuilder.Append("Deployment");
			}
			else
			{
				stringBuilder.Append(Name);
			}
			stringBuilder.Append(">");
			if (!Site.ReadOnly)
			{
				Site.Audit.WriteAuditEvent(SPAuditEventType.Custom, null, stringBuilder.ToString());
			}
			else
			{
				ULS.SendTraceTag(1702322740u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, stringBuilder.ToString());
			}
		}
		catch
		{
			ULS.SendTraceTag(947352426u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Error in writing " + stringBuilder.ToString() + " to the audit event log.");
		}
	}
}
