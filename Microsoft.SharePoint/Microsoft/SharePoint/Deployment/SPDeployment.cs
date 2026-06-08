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

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200180D RID: 6157
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPDeployment : IDisposable
	{
		// Token: 0x0600FE37 RID: 65079 RVA: 0x00640225 File Offset: 0x0063E425
		protected SPDeployment()
		{
			this.m_schemaVersion = new SPDeploymentSchemaVersion();
		}

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x0600FE38 RID: 65080 RVA: 0x00640250 File Offset: 0x0063E450
		// (remove) Token: 0x0600FE39 RID: 65081 RVA: 0x00640288 File Offset: 0x0063E488
		public event EventHandler<SPDeploymentEventArgs> Started;

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x0600FE3A RID: 65082 RVA: 0x006402C0 File Offset: 0x0063E4C0
		// (remove) Token: 0x0600FE3B RID: 65083 RVA: 0x006402F8 File Offset: 0x0063E4F8
		public event EventHandler<SPDeploymentEventArgs> Completed;

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x0600FE3C RID: 65084 RVA: 0x00640330 File Offset: 0x0063E530
		// (remove) Token: 0x0600FE3D RID: 65085 RVA: 0x00640368 File Offset: 0x0063E568
		public event EventHandler<SPDeploymentEventArgs> Canceled;

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x0600FE3E RID: 65086 RVA: 0x006403A0 File Offset: 0x0063E5A0
		// (remove) Token: 0x0600FE3F RID: 65087 RVA: 0x006403D8 File Offset: 0x0063E5D8
		public event EventHandler<SPDeploymentEventArgs> ProgressUpdated;

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x0600FE40 RID: 65088 RVA: 0x00640410 File Offset: 0x0063E610
		// (remove) Token: 0x0600FE41 RID: 65089 RVA: 0x00640448 File Offset: 0x0063E648
		public event EventHandler<SPDeploymentErrorEventArgs> Error;

		// Token: 0x0600FE42 RID: 65090
		public abstract void Run();

		// Token: 0x0600FE43 RID: 65091 RVA: 0x0064047D File Offset: 0x0063E67D
		public virtual void Cancel()
		{
			this.m_Canceled = true;
			this.DeploymentSettings.Logger.RealTimeLogger.LogJobCancel(this.m_jobDeleted);
		}

		// Token: 0x0600FE44 RID: 65092 RVA: 0x006404A1 File Offset: 0x0063E6A1
		private void Log(DeploymentLogSeverity severity, string message)
		{
			this.DeploymentSettings.Logger.Log(severity, message);
		}

		// Token: 0x0600FE45 RID: 65093 RVA: 0x006404B5 File Offset: 0x0063E6B5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			if (!this.m_isDisposed)
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x0600FE46 RID: 65094 RVA: 0x006404CC File Offset: 0x0063E6CC
		protected virtual void Dispose(bool disposing)
		{
			this.m_isDisposed = true;
			if (this.m_site != null)
			{
				this.m_site.Dispose();
				this.m_site = null;
			}
		}

		// Token: 0x17004DF9 RID: 19961
		// (get) Token: 0x0600FE47 RID: 65095 RVA: 0x006404EF File Offset: 0x0063E6EF
		// (set) Token: 0x0600FE48 RID: 65096 RVA: 0x006404F7 File Offset: 0x0063E6F7
		internal SPDeploymentSettings DeploymentSettings { get; set; }

		// Token: 0x17004DFA RID: 19962
		// (get) Token: 0x0600FE49 RID: 65097 RVA: 0x00640500 File Offset: 0x0063E700
		internal bool OperationCanceled
		{
			get
			{
				return this.m_Canceled;
			}
		}

		// Token: 0x17004DFB RID: 19963
		// (get) Token: 0x0600FE4A RID: 65098 RVA: 0x00640508 File Offset: 0x0063E708
		internal string ConnectionString
		{
			get
			{
				SafeSqlConnectionStringBuilder connectionString = this.Site.ContentDatabase.ConnectionString;
				connectionString.ApplicationName = "Microsoft.SharePoint.Deployment";
				return connectionString.ToString();
			}
		}

		// Token: 0x0600FE4B RID: 65099 RVA: 0x00640537 File Offset: 0x0063E737
		internal void CheckCancel()
		{
			if (this.OperationCanceled)
			{
				this.OnCanceled();
				throw new SPException(SPResource.GetString("CanceledImportExport", new object[0]));
			}
		}

		// Token: 0x0600FE4C RID: 65100 RVA: 0x00640560 File Offset: 0x0063E760
		protected virtual void OnStarted()
		{
			SPDeploymentEventArgs e = new SPDeploymentEventArgs(SPDeploymentStatus.Started, this.ObjectsProcessed, this.ObjectsTotal, this.DataFileManager.DataFilePath);
			this.OnStarted(e);
		}

		// Token: 0x0600FE4D RID: 65101 RVA: 0x00640592 File Offset: 0x0063E792
		protected virtual void OnStarted(SPDeploymentEventArgs e)
		{
			if (this.Started != null)
			{
				this.Started(this, e);
			}
		}

		// Token: 0x0600FE4E RID: 65102 RVA: 0x006405AC File Offset: 0x0063E7AC
		protected virtual void OnCompleted()
		{
			if (this.Completed != null)
			{
				SPDeploymentEventArgs e = new SPDeploymentEventArgs(SPDeploymentStatus.Completed, this.ObjectsProcessed, this.ObjectsTotal, (this.DataFileManager != null) ? this.DataFileManager.DataFilePath : null);
				this.Completed(this, e);
			}
		}

		// Token: 0x0600FE4F RID: 65103 RVA: 0x006405F8 File Offset: 0x0063E7F8
		protected virtual void OnCanceled()
		{
			if (this.Canceled != null)
			{
				SPDeploymentEventArgs e = new SPDeploymentEventArgs(SPDeploymentStatus.Canceled, this.ObjectsProcessed, this.ObjectsTotal, this.DataFileManager.DataFilePath);
				this.Canceled(this, e);
			}
		}

		// Token: 0x0600FE50 RID: 65104 RVA: 0x00640638 File Offset: 0x0063E838
		protected virtual void OnProgressUpdated()
		{
			if (this.ProgressUpdated != null)
			{
				SPDeploymentEventArgs e = new SPDeploymentEventArgs(SPDeploymentStatus.InProgress, this.ObjectsProcessed, this.ObjectsTotal, this.DataFileManager.DataFilePath);
				this.ProgressUpdated(this, e);
			}
		}

		// Token: 0x0600FE51 RID: 65105 RVA: 0x00640678 File Offset: 0x0063E878
		internal virtual void OnError(SPDeploymentErrorEventArgs e)
		{
			if (this.Error != null)
			{
				this.Error(this, e);
			}
		}

		// Token: 0x0600FE52 RID: 65106 RVA: 0x00640690 File Offset: 0x0063E890
		protected void CancelDeletedMigrationJob()
		{
			if (!this.DeploymentSettings.IsMigrationJob || this.DeploymentSettings.MigrationJobWorkItem == null)
			{
				return;
			}
			try
			{
				if (this.m_lastCheckJobExistenceTime == DateTime.MinValue || this.m_lastCheckJobExistenceTime.AddSeconds(this.DeploymentSettings.CheckpointUpdateIntervalInSec).CompareTo(DateTime.Now) <= 0)
				{
					this.m_lastCheckJobExistenceTime = DateTime.Now;
					using (SPSite spsite = new SPSite(this.DeploymentSettings.MigrationJobWorkItem.SiteId))
					{
						SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(spsite.ContentDatabase, spsite.RootWeb, null, SPMigrationJobDefinition.MigrationWorkItemType, Guid.Empty);
						uint num;
						uint num2;
						object obj;
						spworkItemCollection.GetWorkItem(this.DeploymentSettings.JobId, out num, out num2, out obj);
						if (num2 == 0U)
						{
							ULS.SendTraceTag(18429001U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Migration job {0} could not be found in DB. Cancelling the job now.", new object[] { this.DeploymentSettings.JobId });
							this.Log(DeploymentLogSeverity.Error, SPResource.GetString("MigrationJobNotExist", new object[] { this.DeploymentSettings.JobId }));
							this.m_jobDeleted = true;
							this.Cancel();
							this.CheckCancel();
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18429002U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Failed to check migration job existence in order to cancel deleted migration job workitem. Error: {0}", new object[] { ex.Message });
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600FE53 RID: 65107 RVA: 0x00640844 File Offset: 0x0063EA44
		protected void CancelMigrationJobWithTooManyFailures()
		{
			if (this.DeploymentSettings.IsMigrationJob && this.DeploymentSettings.Logger.Statistics.Errors >= 100U && this.DeploymentSettings.MigrationType == SPMigrationType.None)
			{
				ULS.SendTraceTag(18429003U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Migration job exceeds the maximum allowable errors {0}. Cancelling the job now.", new object[] { this.DeploymentSettings.Logger.Statistics.Errors });
				string @string = SPResource.GetString("MigrationJobExceedsErrorThreshold", new object[] { 100 });
				this.Log(DeploymentLogSeverity.Error, @string);
				this.DeploymentSettings.Logger.RealTimeLogger.LogJobError(DeploymentLogSeverity.Important.ToString(), new Dictionary<RealTimerLoggerErrorField, string> { 
				{
					RealTimerLoggerErrorField.Message,
					@string
				} });
				this.Cancel();
				this.CheckCancel();
			}
		}

		// Token: 0x0600FE54 RID: 65108 RVA: 0x00640928 File Offset: 0x0063EB28
		protected void CheckAndWaitOnDbUtilization()
		{
			if (!this.DeploymentSettings.IsMigrationJob || !this.Site.ContentDatabase.IsSqlAzure || this.DeploymentSettings.DelayUponBadSqlHealthMilliseconds <= 0 || this.DeploymentSettings.CheckSqlHealthIntervalMilliseconds <= 0)
			{
				return;
			}
			try
			{
				if (this.m_lastCheckTimeForSqlHealth == DateTime.MinValue || this.m_lastCheckTimeForSqlHealth.AddMilliseconds((double)this.DeploymentSettings.CheckSqlHealthIntervalMilliseconds).CompareTo(DateTime.Now) <= 0)
				{
					this.m_lastCheckTimeForSqlHealth = DateTime.Now;
					int num = 0;
					int num2 = 3;
					double utilization;
					while ((utilization = this.Site.ContentDatabase.Utilization) >= this.DeploymentSettings.MaxDbUtilizationThreshold && num++ < num2)
					{
						ULS.SendTraceTag(36492366U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Throttle migration for {0} ms after db utilization check {1}. Current value: {2}; Threshold: {3}", new object[]
						{
							this.DeploymentSettings.DelayUponBadSqlHealthMilliseconds,
							num,
							utilization,
							this.DeploymentSettings.MaxDbUtilizationThreshold
						});
						Thread.Sleep(this.DeploymentSettings.DelayUponBadSqlHealthMilliseconds);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36492367U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Failed to check db utilization. Error: {0}", new object[] { ex.Message });
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600FE55 RID: 65109 RVA: 0x00640AA0 File Offset: 0x0063ECA0
		protected void UpdateRetryCount()
		{
			this.DeploymentSettings.LastObjectRetryCount++;
			this.DeploymentSettings.TotalJobRetryCount++;
			this.DeploymentSettings.Logger.RealTimeLogger.TotalRetryCount = this.DeploymentSettings.TotalJobRetryCount;
			string text = string.Format(CultureInfo.InvariantCulture, "Migration job {0} was stopped previously due to system error. Retrying migration job with the following info: last object in process {1}, last object retry count {2}, total job retry count {3}, last manifest file {4}, last manifest content MD5 {5}", new object[]
			{
				this.DeploymentSettings.JobId,
				this.DeploymentSettings.LastObjectId,
				this.DeploymentSettings.LastObjectRetryCount,
				this.DeploymentSettings.TotalJobRetryCount,
				this.DeploymentSettings.LastManifestFileName,
				this.DeploymentSettings.LastManifestContentMD5
			});
			ULS.SendTraceTag(18429004U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text);
			this.DeploymentSettings.Logger.RealTimeLogger.LogJobError(DeploymentLogSeverity.Important.ToString(), new Dictionary<RealTimerLoggerErrorField, string> { 
			{
				RealTimerLoggerErrorField.Message,
				text
			} });
		}

		// Token: 0x0600FE56 RID: 65110 RVA: 0x00640BB4 File Offset: 0x0063EDB4
		protected void SaveCheckpointObjectInfo()
		{
			try
			{
				if (this.DeploymentSettings.MigrationJobWorkItem != null)
				{
					SPWorkItem migrationJobWorkItem = this.DeploymentSettings.MigrationJobWorkItem;
					SPMigrationWorkItemPayload spmigrationWorkItemPayload;
					using (MemoryStream memoryStream = new MemoryStream(migrationJobWorkItem.BinaryPayload))
					{
						spmigrationWorkItemPayload = new BinaryFormatter().Deserialize(memoryStream) as SPMigrationWorkItemPayload;
					}
					if (spmigrationWorkItemPayload != null)
					{
						spmigrationWorkItemPayload.lastManifestContentMD5 = this.DeploymentSettings.LastManifestContentMD5;
						spmigrationWorkItemPayload.lastManifestFilename = this.DeploymentSettings.LastManifestFileName;
						spmigrationWorkItemPayload.lastObjectId = this.DeploymentSettings.LastObjectId;
						spmigrationWorkItemPayload.totalJobRetryCount = this.DeploymentSettings.TotalJobRetryCount;
						spmigrationWorkItemPayload.totalLastObjectRetryCount = this.DeploymentSettings.LastObjectRetryCount;
						spmigrationWorkItemPayload.processingMachineName = Environment.MachineName;
						spmigrationWorkItemPayload.lastProcessingHeartBeat = new DateTime?(DateTime.UtcNow);
						spmigrationWorkItemPayload.jobStatus = MigrationWorkItemStatus.Started;
						using (MemoryStream memoryStream2 = new MemoryStream())
						{
							new BinaryFormatter().Serialize(memoryStream2, spmigrationWorkItemPayload);
							migrationJobWorkItem.BinaryPayload = memoryStream2.ToArray();
						}
						migrationJobWorkItem.Update();
						migrationJobWorkItem.SetUpdated(SPWorkItemCollection.Schema.BinaryPayload);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18429005U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Failed to update migration job binary payload information while saving checkpoint information. Error: {0}", new object[] { ex });
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600FE57 RID: 65111 RVA: 0x00640D1C File Offset: 0x0063EF1C
		protected void LogLastRealTimeEvent(Exception e)
		{
			if (e == null || !DeploymentLogger.IsCatastrophicSystemError(e))
			{
				this.DeploymentSettings.Logger.RealTimeLogger.LogJobEnd(this.DeploymentSettings.Logger.Statistics, this.DeploymentSettings.AzureContainerManifestUri);
				return;
			}
			this.DeploymentSettings.Logger.RealTimeLogger.LogJobProgress(this.DeploymentSettings.Logger.Statistics, this.DeploymentSettings.LastObjectId.ToString(), SPMigrationType.None);
		}

		// Token: 0x17004DFC RID: 19964
		// (get) Token: 0x0600FE58 RID: 65112 RVA: 0x00640DA4 File Offset: 0x0063EFA4
		internal virtual string Name
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17004DFD RID: 19965
		// (get) Token: 0x0600FE59 RID: 65113 RVA: 0x00640DA7 File Offset: 0x0063EFA7
		// (set) Token: 0x0600FE5A RID: 65114 RVA: 0x00640DAF File Offset: 0x0063EFAF
		protected SPSite Site
		{
			get
			{
				return this.m_site;
			}
			set
			{
				this.m_site = value;
			}
		}

		// Token: 0x17004DFE RID: 19966
		// (get) Token: 0x0600FE5B RID: 65115 RVA: 0x00640DB8 File Offset: 0x0063EFB8
		// (set) Token: 0x0600FE5C RID: 65116 RVA: 0x00640DC0 File Offset: 0x0063EFC0
		internal DataFileManager DataFileManager
		{
			get
			{
				return this.m_dataFileManager;
			}
			set
			{
				this.m_dataFileManager = value;
			}
		}

		// Token: 0x17004DFF RID: 19967
		// (get) Token: 0x0600FE5D RID: 65117 RVA: 0x00640DC9 File Offset: 0x0063EFC9
		// (set) Token: 0x0600FE5E RID: 65118 RVA: 0x00640DEA File Offset: 0x0063EFEA
		internal int ObjectsTotal
		{
			get
			{
				if (this.DeploymentSettings != null)
				{
					return this.DeploymentSettings.Logger.Statistics.ObjectsTotal;
				}
				return 0;
			}
			set
			{
				if (this.DeploymentSettings != null)
				{
					this.DeploymentSettings.Logger.Statistics.SetObjectsTotal(value);
				}
			}
		}

		// Token: 0x17004E00 RID: 19968
		// (get) Token: 0x0600FE5F RID: 65119 RVA: 0x00640E0A File Offset: 0x0063F00A
		// (set) Token: 0x0600FE60 RID: 65120 RVA: 0x00640E2C File Offset: 0x0063F02C
		internal int ObjectsProcessed
		{
			get
			{
				if (this.DeploymentSettings != null)
				{
					return this.DeploymentSettings.Logger.Statistics.ObjectsProcessed;
				}
				return 0;
			}
			set
			{
				if (this.DeploymentSettings != null)
				{
					this.DeploymentSettings.Logger.Statistics.SetObjectsProcessed(value);
				}
				if (this.ObjectsProcessed - this.m_lastProgressEventObjectCount >= 20)
				{
					this.OnProgressUpdated();
					this.m_lastProgressEventObjectCount = this.ObjectsProcessed;
				}
			}
		}

		// Token: 0x0600FE61 RID: 65121 RVA: 0x00640E7A File Offset: 0x0063F07A
		internal virtual void RefreshSite(SPSite site)
		{
			this.m_site = site;
		}

		// Token: 0x0600FE62 RID: 65122 RVA: 0x00640E84 File Offset: 0x0063F084
		internal static string FormatTimeSpan(TimeSpan span)
		{
			if (span.Days > 0)
			{
				return string.Concat(new string[]
				{
					span.Days.ToString("00", CultureInfo.InvariantCulture),
					".",
					span.Hours.ToString("00", CultureInfo.InvariantCulture),
					":",
					span.Minutes.ToString("00", CultureInfo.InvariantCulture),
					":",
					span.Seconds.ToString("00", CultureInfo.InvariantCulture)
				});
			}
			return string.Concat(new string[]
			{
				span.Hours.ToString("00", CultureInfo.InvariantCulture),
				":",
				span.Minutes.ToString("00", CultureInfo.InvariantCulture),
				":",
				span.Seconds.ToString("00", CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x0600FE63 RID: 65123 RVA: 0x00640FB0 File Offset: 0x0063F1B0
		internal void Audit(bool start)
		{
			if (this.DeploymentSettings.MigrationType == SPMigrationType.Copy)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				stringBuilder.Append("<");
				if (string.IsNullOrEmpty(this.Name))
				{
					stringBuilder.Append("Deployment");
				}
				else
				{
					stringBuilder.Append(this.Name);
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
					stringBuilder.AppendFormat("<TotalItems>{0}</TotalItems>", this.ObjectsTotal);
				}
				stringBuilder.Append("</");
				if (string.IsNullOrEmpty(this.Name))
				{
					stringBuilder.Append("Deployment");
				}
				else
				{
					stringBuilder.Append(this.Name);
				}
				stringBuilder.Append(">");
				if (!this.Site.ReadOnly)
				{
					this.Site.Audit.WriteAuditEvent(SPAuditEventType.Custom, null, stringBuilder.ToString());
				}
				else
				{
					ULS.SendTraceTag(1702322740U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, stringBuilder.ToString());
				}
			}
			catch
			{
				ULS.SendTraceTag(947352426U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Error in writing " + stringBuilder.ToString() + " to the audit event log.");
			}
		}

		// Token: 0x04009CCF RID: 40143
		private const int ProgressEventObjectCount = 20;

		// Token: 0x04009CD0 RID: 40144
		private const int MaxObjectFailureThreshold = 100;

		// Token: 0x04009CD1 RID: 40145
		private DataFileManager m_dataFileManager;

		// Token: 0x04009CD2 RID: 40146
		internal ObjectManager m_objectManager;

		// Token: 0x04009CD3 RID: 40147
		internal SPDeploymentSchemaVersion m_schemaVersion;

		// Token: 0x04009CD4 RID: 40148
		private int m_lastProgressEventObjectCount;

		// Token: 0x04009CD5 RID: 40149
		private bool m_isDisposed;

		// Token: 0x04009CD6 RID: 40150
		internal SPSite m_site;

		// Token: 0x04009CD7 RID: 40151
		private bool m_Canceled;

		// Token: 0x04009CD8 RID: 40152
		private bool m_jobDeleted;

		// Token: 0x04009CD9 RID: 40153
		private DateTime m_lastCheckJobExistenceTime = DateTime.MinValue;

		// Token: 0x04009CDA RID: 40154
		private DateTime m_lastCheckTimeForSqlHealth = DateTime.MinValue;
	}
}
