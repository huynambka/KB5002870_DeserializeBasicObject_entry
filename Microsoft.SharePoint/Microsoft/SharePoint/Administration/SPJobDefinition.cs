using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020002B5 RID: 693
	[Guid("3F9F635F-0036-42fe-9C2D-3284162732DB")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPJobDefinition : SPPersistedObject, IBackupRestore
	{
		// Token: 0x0600227F RID: 8831 RVA: 0x001E2ECC File Offset: 0x001E10CC
		protected SPJobDefinition()
		{
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x001E2EF5 File Offset: 0x001E10F5
		protected SPJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
			: this(name, service, server, lockType)
		{
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x001E2F02 File Offset: 0x001E1102
		protected SPJobDefinition(string name, SPWebApplication webApplication, SPServer server, SPJobLockType lockType)
			: this(name, webApplication, server, lockType)
		{
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x001E2F10 File Offset: 0x001E1110
		private SPJobDefinition(string name, SPPersistedObject parent, SPServer server, SPJobLockType lockType)
			: base((name != null) ? name : Guid.NewGuid().ToString("D"), parent)
		{
			this.m_Server = server;
			this.m_LockType = lockType;
			if (SPServer.Local != null)
			{
				this.m_OriginatingServerId = SPServer.Local.Id;
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06002283 RID: 8835 RVA: 0x001E2F89 File Offset: 0x001E1189
		public SPService Service
		{
			get
			{
				if (base.Parent is SPService)
				{
					return base.Parent as SPService;
				}
				if (base.Parent is SPWebApplication)
				{
					return (base.Parent as SPWebApplication).Parent as SPService;
				}
				return null;
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06002284 RID: 8836 RVA: 0x001E2FC8 File Offset: 0x001E11C8
		public bool IsServiceJob
		{
			get
			{
				return this.LockType == SPJobLockType.Job;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06002285 RID: 8837 RVA: 0x001E2FD3 File Offset: 0x001E11D3
		public SPWebApplication WebApplication
		{
			get
			{
				if (base.Parent is SPWebApplication)
				{
					return base.Parent as SPWebApplication;
				}
				return null;
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06002286 RID: 8838 RVA: 0x001E2FEF File Offset: 0x001E11EF
		public SPServer Server
		{
			get
			{
				return this.m_Server;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06002287 RID: 8839 RVA: 0x001E2FF7 File Offset: 0x001E11F7
		public SPJobLockType LockType
		{
			get
			{
				return this.m_LockType;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06002288 RID: 8840 RVA: 0x001E3000 File Offset: 0x001E1200
		// (set) Token: 0x06002289 RID: 8841 RVA: 0x001E3030 File Offset: 0x001E1230
		public SPSchedule Schedule
		{
			get
			{
				if (this.m_Recurrence == null)
				{
					return new SPOneTimeSchedule(this.m_OneTimeOccurrence);
				}
				return SPSchedule.FromString(this.m_Recurrence);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Schedule");
				}
				if (value is SPSecondSchedule && !(this is SPConfigurationRefreshJobDefinition) && !(this is SPDiagnosticsSqlProvider))
				{
					throw new ArgumentOutOfRangeException("Schedule");
				}
				SPOneTimeSchedule sponeTimeSchedule = value as SPOneTimeSchedule;
				if (sponeTimeSchedule == null)
				{
					if (base.WasCreated && this.m_Recurrence == null)
					{
						throw new SPException(SPResource.GetString("JobDefinitionScheduleInvalid", new object[0]));
					}
					this.m_Recurrence = value.ToString();
					this.m_OneTimeOccurrence = DateTime.MinValue;
					return;
				}
				else
				{
					if (base.WasCreated && this.m_Recurrence != null)
					{
						throw new SPException(SPResource.GetString("JobDefinitionScheduleInvalid", new object[0]));
					}
					if (sponeTimeSchedule.Time.Year < 1900)
					{
						throw new ArgumentOutOfRangeException("Year");
					}
					this.m_Recurrence = null;
					this.m_OneTimeOccurrence = sponeTimeSchedule.Time;
					return;
				}
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x0600228A RID: 8842 RVA: 0x001E3111 File Offset: 0x001E1311
		public override string DisplayName
		{
			get
			{
				return this.m_Title;
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x0600228B RID: 8843 RVA: 0x001E3119 File Offset: 0x001E1319
		// (set) Token: 0x0600228C RID: 8844 RVA: 0x001E3135 File Offset: 0x001E1335
		public string Title
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Title))
				{
					return this.DisplayName;
				}
				return this.m_Title;
			}
			set
			{
				this.m_Title = value;
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x0600228D RID: 8845 RVA: 0x001E313E File Offset: 0x001E133E
		public virtual string Description
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x0600228E RID: 8846 RVA: 0x001E3148 File Offset: 0x001E1348
		public DateTime LastRunTime
		{
			get
			{
				DateTime dateTime;
				SPTimerStore.GetLastRunTime(this, out dateTime);
				if (DateTime.Compare(dateTime, DateTime.MinValue) != 0)
				{
					dateTime = dateTime.ToLocalTime();
				}
				return dateTime;
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x0600228F RID: 8847 RVA: 0x001E3173 File Offset: 0x001E1373
		// (set) Token: 0x06002290 RID: 8848 RVA: 0x001E3184 File Offset: 0x001E1384
		public bool Retry
		{
			get
			{
				return (this.m_Flags & 4) != 0;
			}
			set
			{
				if (base.WasCreated && value != this.Retry)
				{
					throw new SPException(SPResource.GetString("JobDefinitionRetryInvalid", new object[0]));
				}
				if (value)
				{
					this.m_Flags |= 4;
					return;
				}
				this.m_Flags &= -5;
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06002291 RID: 8849 RVA: 0x001E31D9 File Offset: 0x001E13D9
		// (set) Token: 0x06002292 RID: 8850 RVA: 0x001E31E8 File Offset: 0x001E13E8
		public bool IsDisabled
		{
			get
			{
				return (this.m_Flags & 1) != 0;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= 1;
					return;
				}
				this.m_Flags &= -2;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06002293 RID: 8851 RVA: 0x001E320B File Offset: 0x001E140B
		// (set) Token: 0x06002294 RID: 8852 RVA: 0x001E321B File Offset: 0x001E141B
		protected internal bool RunWhenBusy
		{
			get
			{
				return (this.m_Flags & 32) != 0;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= 32;
					return;
				}
				this.m_Flags &= -33;
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06002295 RID: 8853 RVA: 0x001E323F File Offset: 0x001E143F
		// (set) Token: 0x06002296 RID: 8854 RVA: 0x001E324F File Offset: 0x001E144F
		internal bool RunOnDisabledServiceInstances
		{
			get
			{
				return (this.m_Flags & 64) != 0;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= 64;
					return;
				}
				this.m_Flags &= -65;
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06002297 RID: 8855 RVA: 0x001E3273 File Offset: 0x001E1473
		// (set) Token: 0x06002298 RID: 8856 RVA: 0x001E327B File Offset: 0x001E147B
		public bool VerboseTracingEnabled
		{
			get
			{
				return this.m_verboseTracingEnabled;
			}
			set
			{
				this.m_verboseTracingEnabled = value;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06002299 RID: 8857 RVA: 0x001E3284 File Offset: 0x001E1484
		public IEnumerable<SPJobHistory> HistoryEntries
		{
			get
			{
				return new SPJobHistoryEntries(this);
			}
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x001E328C File Offset: 0x001E148C
		public override void Update()
		{
			if (this.Schedule != null && this.IsRecurring)
			{
				this.RandomizeJobStartTime();
			}
			if (!base.WasCreated && this.UsesTargetInstances)
			{
				bool isDisabled = this.IsDisabled;
				this.IsDisabled = true;
				base.Update();
				try
				{
					SPTimerStore.AddTargetInstances(this);
				}
				catch
				{
					base.Delete();
					throw;
				}
				if (isDisabled)
				{
					return;
				}
				this.IsDisabled = false;
			}
			base.Update();
		}

		// Token: 0x0600229B RID: 8859 RVA: 0x001E3308 File Offset: 0x001E1508
		private void RandomizeJobStartTime()
		{
			if (this.Schedule is SPMinuteSchedule || this.Schedule is SPHourlySchedule)
			{
				int num = 0;
				SPMinuteSchedule spminuteSchedule = this.Schedule as SPMinuteSchedule;
				if (spminuteSchedule != null)
				{
					lock (SPJobDefinition.s_randomStartGenerator)
					{
						num = SPJobDefinition.s_randomStartGenerator.Next(spminuteSchedule.BeginSecond, 59);
					}
					spminuteSchedule.BeginSecond = num;
				}
				else
				{
					SPHourlySchedule sphourlySchedule = this.Schedule as SPHourlySchedule;
					if (sphourlySchedule != null)
					{
						lock (SPJobDefinition.s_randomStartGenerator)
						{
							num = SPJobDefinition.s_randomStartGenerator.Next(sphourlySchedule.BeginMinute, 59);
						}
						sphourlySchedule.BeginMinute = num;
					}
				}
				ULS.SendTraceTag(1955213U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Adjusting the start time for job {0} to a start of {1}'.", new object[] { this.Name, num });
			}
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x001E3418 File Offset: 0x001E1618
		public override void Delete()
		{
			base.Delete();
			if (base.WasCreated)
			{
				try
				{
					SPTimerStore.DeleteRunningJobs(this);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(842032185U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An error occured while deleting the running job entries of job definition {0}, id {1}. {2}", new object[]
					{
						base.GetType().FullName,
						base.Id.ToString(),
						ex.Message
					});
				}
				try
				{
					SPTimerStore.DeleteScheduledJobs(this);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(842032225U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An error occured while deleting the scheduled job entries of job definition {0}, id {1}. {2}", new object[]
					{
						base.GetType().FullName,
						base.Id.ToString(),
						ex2.Message
					});
				}
			}
			if (this.UsesTargetInstances)
			{
				try
				{
					SPTimerStore.DeleteTargetInstances(this);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(842032226U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An error occured while deleting the target instances of job definition {0}, id {1}. {2}", new object[]
					{
						base.GetType().FullName,
						base.Id.ToString(),
						ex3.Message
					});
				}
			}
			if (this.m_LockType == SPJobLockType.Job)
			{
				try
				{
					SPTimerStore.DeleteTimerLock(this);
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(842032227U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An error occured while deleting the timer locks of job definition {0}, id {1}. {2}", new object[]
					{
						base.GetType().FullName,
						base.Id.ToString(),
						ex4.Message
					});
				}
			}
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x001E35F0 File Offset: 0x001E17F0
		public virtual void Execute(Guid targetInstanceId)
		{
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x001E35F4 File Offset: 0x001E17F4
		public void UpdateProgress(int newPercentage)
		{
			if (newPercentage < 0 || newPercentage > 100)
			{
				throw new ArgumentOutOfRangeException();
			}
			try
			{
				using (SPRequest request = SPFarm.Request)
				{
					request.UpdateTimerRunningJobProgress(this.Service.Id, (this.WebApplication != null) ? this.WebApplication.Id : Guid.Empty, base.Id, newPercentage);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946758242U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "The following exception was thrown when updating the progress of job definition {0}, id {1}. {2}", new object[]
				{
					base.GetType().FullName,
					base.Id.ToString(),
					ex.Message
				});
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x0600229F RID: 8863 RVA: 0x001E36C8 File Offset: 0x001E18C8
		internal string Recurrence
		{
			get
			{
				return this.m_Recurrence;
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x060022A0 RID: 8864 RVA: 0x001E36D0 File Offset: 0x001E18D0
		// (set) Token: 0x060022A1 RID: 8865 RVA: 0x001E36D8 File Offset: 0x001E18D8
		internal int Flags
		{
			get
			{
				return this.m_Flags;
			}
			set
			{
				this.m_Flags = value;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x060022A2 RID: 8866 RVA: 0x001E36E1 File Offset: 0x001E18E1
		internal bool IsRecurring
		{
			get
			{
				return this.m_Recurrence != null;
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x060022A3 RID: 8867 RVA: 0x001E36F0 File Offset: 0x001E18F0
		internal bool UsesTargetInstances
		{
			get
			{
				if (this is SPPausableJobDefinition)
				{
					return true;
				}
				switch (this.LockType)
				{
				case SPJobLockType.None:
					return !this.IsRecurring;
				case SPJobLockType.ContentDatabase:
					return !this.IsRecurring;
				case SPJobLockType.Job:
					return false;
				default:
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x060022A4 RID: 8868 RVA: 0x001E373D File Offset: 0x001E193D
		// (set) Token: 0x060022A5 RID: 8869 RVA: 0x001E3745 File Offset: 0x001E1945
		internal DateTime RunNowTime
		{
			get
			{
				return this.m_runNowTime;
			}
			set
			{
				this.m_runNowTime = value;
			}
		}

		// Token: 0x060022A6 RID: 8870 RVA: 0x001E3750 File Offset: 0x001E1950
		protected override void Validate()
		{
			if (this.m_LockType == SPJobLockType.ContentDatabase)
			{
				if (this.WebApplication == null)
				{
					throw new SPException(SPResource.GetString("JobDefinitionNoAppError", new object[0]));
				}
				if (this.m_Server != null)
				{
					throw new SPException(SPResource.GetString("JobDefinitionServerError", new object[0]));
				}
			}
			if (this.m_Recurrence != null && this.Retry)
			{
				throw new SPException(SPResource.GetString("JobDefinitionRetryRecurring", new object[0]));
			}
			if (!SPManager.PeekIsUpgradeRunning() && !this.Retry && this.m_Server != null && this.m_Server.ServiceInstances.GetValue<SPTimerServiceInstance>() == null)
			{
				throw new SPException(SPResource.GetString("JobDefinitionInvalidServer", new object[0]));
			}
		}

		// Token: 0x060022A7 RID: 8871 RVA: 0x001E3820 File Offset: 0x001E1A20
		public void RunNow()
		{
			if (this.IsDisabled)
			{
				throw new SPException(SPResource.GetString("CannotRunDisabledJob", new object[0]));
			}
			if (!this.IsRecurring)
			{
				this.Schedule = new SPOneTimeSchedule(DateTime.Now);
			}
			else
			{
				this.m_runNowTime = DateTime.UtcNow;
			}
			this.Update();
		}

		// Token: 0x060022A8 RID: 8872 RVA: 0x001E3878 File Offset: 0x001E1A78
		internal void WaitForCompletion(TimeSpan timeout)
		{
			if (this.IsRecurring)
			{
				throw new InvalidOperationException();
			}
			ULS.SendTraceTag(1647932721U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Blocking until timer job '{0}' has completed.", new object[] { base.Id.ToString() });
			DateTime dateTime = DateTime.UtcNow.Add(timeout);
			while (dateTime > DateTime.UtcNow)
			{
				if (SPJobDefinition.JobHasCompleted(base.Id))
				{
					bool flag = false;
					foreach (SPJobHistory spjobHistory in this.HistoryEntries)
					{
						if (spjobHistory.Status == SPRunningJobStatus.Failed)
						{
							ULS.SendTraceTag(1647932723U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Job '{0}' failed while running on server {1}. Error: {2}", new object[] { this.Name, spjobHistory.ServerName, spjobHistory.ErrorMessage });
							flag = true;
						}
					}
					if (flag)
					{
						throw new SPException(SPResource.GetString("WaitJobCompletedButFailed", new object[0]));
					}
					return;
				}
				else
				{
					Thread.Sleep(7000);
				}
			}
			ULS.SendTraceTag(1647932722U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Job '{0}' has not completed, but the timout has elapsed.", new object[] { this.Name });
			throw new TimeoutException(SPResource.GetString("WaitForJobTimeout", new object[0]));
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x001E39EC File Offset: 0x001E1BEC
		internal static bool JobHasCompleted(Guid jobDefinitionId)
		{
			SPJobDefinition spjobDefinition = SPFarm.LocalOrThrow.GetObject(jobDefinitionId) as SPJobDefinition;
			return null == spjobDefinition;
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x060022AA RID: 8874 RVA: 0x001E3A16 File Offset: 0x001E1C16
		// (set) Token: 0x060022AB RID: 8875 RVA: 0x001E3A1E File Offset: 0x001E1C1E
		internal bool SkipOriginatingServer
		{
			get
			{
				return this.m_skipOriginatingServer;
			}
			set
			{
				if (value && this.LockType != SPJobLockType.None)
				{
					throw new InvalidOperationException();
				}
				this.m_skipOriginatingServer = value;
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x060022AC RID: 8876 RVA: 0x001E3A38 File Offset: 0x001E1C38
		internal SPServer OriginatingServer
		{
			get
			{
				return base.Farm.GetObject(this.m_OriginatingServerId) as SPServer;
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x060022AD RID: 8877 RVA: 0x001E3A50 File Offset: 0x001E1C50
		public virtual bool EnableBackup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x060022AE RID: 8878 RVA: 0x001E3A53 File Offset: 0x001E1C53
		public virtual ulong DiskSizeRequired
		{
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x060022AF RID: 8879 RVA: 0x001E3A57 File Offset: 0x001E1C57
		// (set) Token: 0x060022B0 RID: 8880 RVA: 0x001E3A5F File Offset: 0x001E1C5F
		public virtual bool CanSelectForBackup
		{
			get
			{
				return this.m_CanSelectForBackup;
			}
			set
			{
				this.m_CanSelectForBackup = value;
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x060022B1 RID: 8881 RVA: 0x001E3A68 File Offset: 0x001E1C68
		public virtual bool CanRenameOnRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x060022B2 RID: 8882 RVA: 0x001E3A6B File Offset: 0x001E1C6B
		// (set) Token: 0x060022B3 RID: 8883 RVA: 0x001E3A73 File Offset: 0x001E1C73
		public bool CanSelectForRestore
		{
			get
			{
				return this.CanSelectForBackup;
			}
			set
			{
				this.CanSelectForBackup = value;
			}
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x001E3A7C File Offset: 0x001E1C7C
		public virtual bool OnAbort(object sender, SPBackupRestoreInformation info)
		{
			return true;
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x001E3A80 File Offset: 0x001E1C80
		internal void RefreshScheduleOverride()
		{
			SPScheduleOverride spscheduleOverride = new SPScheduleOverride(this.Name);
			SPSchedule spschedule = spscheduleOverride.GetSPSchedule();
			if (spschedule != null && !spschedule.Equals(this.Schedule))
			{
				ULS.SendTraceTag(9258694U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Refresh SPSchedule for job [{0}]. old schedule [{1}], new schedule [{2}]", new object[]
				{
					this.Name,
					(this.Schedule != null) ? this.Schedule.ToString() : "null",
					spschedule.ToString()
				});
				this.Schedule = spschedule;
				this.Update();
			}
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x001E3B0C File Offset: 0x001E1D0C
		protected override void OnPreCreate()
		{
			SPScheduleOverride spscheduleOverride = new SPScheduleOverride(this.Name);
			SPSchedule spschedule = spscheduleOverride.GetSPSchedule();
			if (spschedule != null)
			{
				ULS.SendTraceTag(4839073U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Override SPSchedule for job \"{0}\" with SPFarmInitializationSettings in farm \"{1}\". old schedule: \"{2}\", new schedule: \"{3}\"", new object[]
				{
					this.Name,
					SPFarm.Local.Name,
					(this.Schedule != null) ? this.Schedule.ToString() : "null",
					spschedule.ToString()
				});
				this.Schedule = spschedule;
			}
			else
			{
				ULS.SendTraceTag(4839074U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved SPSchedule from SPFarmInitializationSettings is null for job \"{0}\" in farm \"{1}\", no override is done", new object[]
				{
					this.Name,
					SPFarm.Local.Name
				});
			}
			base.OnPreCreate();
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x001E3BCC File Offset: 0x001E1DCC
		public virtual bool OnPrepareBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			return true;
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x001E3BE0 File Offset: 0x001E1DE0
		public virtual bool OnBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (this.m_Server != null)
			{
				info.SetParameter("SPServerName", this.m_Server.Name);
			}
			if (base.Parent is SPWebApplication)
			{
				info.SetParameter("SPWebApplicationName", base.Parent.Name);
			}
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x001E3C4B File Offset: 0x001E1E4B
		public virtual bool OnBackupComplete(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 100;
			return true;
		}

		// Token: 0x060022BA RID: 8890 RVA: 0x001E3C64 File Offset: 0x001E1E64
		public virtual bool OnPreRestore(object sender, SPRestoreInformation info)
		{
			if (!info.Initializing && info.RestoreMethod == SPRestoreMethodType.New)
			{
				base.Id = Guid.NewGuid();
				base.InvalidateRowVersion();
			}
			return true;
		}

		// Token: 0x060022BB RID: 8891 RVA: 0x001E3C89 File Offset: 0x001E1E89
		public virtual bool OnRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.CurrentProgress = 50;
			return true;
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x001E3CA4 File Offset: 0x001E1EA4
		public virtual bool OnPostRestore(object sender, SPRestoreInformation info)
		{
			SPWebApplication spwebApplication = null;
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			SPBackupRestoreParameter spbackupRestoreParameter = info.GetParameterObject("SPServerName");
			if (spbackupRestoreParameter != null)
			{
				SPServer spserver = base.Farm.Servers[spbackupRestoreParameter.Value];
				if (spserver == null)
				{
					info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("RestoreJobDefinitionServerNotFound", new object[] { spbackupRestoreParameter.Value }));
					return true;
				}
			}
			spbackupRestoreParameter = info.GetParameterObject("Url");
			if (spbackupRestoreParameter == null)
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreJobDefinitionWebApplicationNotFound", new object[0]));
				return true;
			}
			SPJobDefinition spjobDefinition = null;
			string value = spbackupRestoreParameter.Value;
			Uri uri = new Uri(value);
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreFindingWebApplication", new object[] { value }));
			spwebApplication = SPWebApplication.Lookup(uri);
			if (spwebApplication != null)
			{
				using (IEnumerator<SPJobDefinition> enumerator = spwebApplication.JobDefinitions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPJobDefinition spjobDefinition2 = enumerator.Current;
						if (spjobDefinition2.Name == this.Name)
						{
							spjobDefinition = spjobDefinition2;
							break;
						}
					}
					goto IL_0136;
				}
				goto IL_011D;
				try
				{
					IL_0136:
					if (spjobDefinition != null)
					{
						info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreJobDefinitionUpdatingLiveObject", new object[0]));
						spjobDefinition.m_Recurrence = this.m_Recurrence;
						spjobDefinition.m_Flags = this.m_Flags;
						spjobDefinition.Update();
					}
					else
					{
						info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreJobDefinitionUpdatingRestoredObject", new object[0]));
						info.ChangePersistedObjectParentId(spwebApplication.Id);
						this.Update(true);
					}
				}
				catch (Exception ex)
				{
					info.Log(SPBackupRestoreLogSeverity.Warning, ex.Message);
					info.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
				}
				info.CurrentProgress = 100;
				return true;
			}
			IL_011D:
			info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("RestoreWebApplicationNotFound", new object[0]));
			return true;
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x001E3E9C File Offset: 0x001E209C
		public void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (!this.EnableBackup || string.IsNullOrEmpty(this.Recurrence) || this.Schedule is SPOneTimeSchedule)
			{
				return;
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPTypeName", this.DisplayName);
			spbackupRestoreObject.Information.ObjectGroup = SPResource.GetString("BackupTimerJobsGroup", new object[0]);
		}

		// Token: 0x04001726 RID: 5926
		private const int JobPollingIntervalMS = 7000;

		// Token: 0x04001727 RID: 5927
		internal const int MaxProgressUpdates = 20;

		// Token: 0x04001728 RID: 5928
		[Persisted]
		private SPServer m_Server;

		// Token: 0x04001729 RID: 5929
		[Persisted]
		private Guid m_OriginatingServerId;

		// Token: 0x0400172A RID: 5930
		[Persisted]
		private bool m_skipOriginatingServer;

		// Token: 0x0400172B RID: 5931
		[Persisted]
		private SPJobLockType m_LockType;

		// Token: 0x0400172C RID: 5932
		[Persisted]
		private string m_Recurrence;

		// Token: 0x0400172D RID: 5933
		[Persisted]
		private DateTime m_OneTimeOccurrence = DateTime.Now;

		// Token: 0x0400172E RID: 5934
		[Persisted]
		private string m_Title = string.Empty;

		// Token: 0x0400172F RID: 5935
		[Persisted]
		private int m_Flags;

		// Token: 0x04001730 RID: 5936
		[Persisted]
		private DateTime m_runNowTime = DateTime.MinValue;

		// Token: 0x04001731 RID: 5937
		[Persisted]
		private bool m_verboseTracingEnabled;

		// Token: 0x04001732 RID: 5938
		private static Random s_randomStartGenerator = new Random(DateTime.Now.Millisecond);

		// Token: 0x04001733 RID: 5939
		private bool m_CanSelectForBackup;

		// Token: 0x020002B6 RID: 694
		internal enum JobFlags
		{
			// Token: 0x04001735 RID: 5941
			None,
			// Token: 0x04001736 RID: 5942
			Disabled,
			// Token: 0x04001737 RID: 5943
			ConfigRefresh,
			// Token: 0x04001738 RID: 5944
			Retry = 4,
			// Token: 0x04001739 RID: 5945
			DisableStatus = 8,
			// Token: 0x0400173A RID: 5946
			RunInWarning = 16,
			// Token: 0x0400173B RID: 5947
			RunWhenBusy = 32,
			// Token: 0x0400173C RID: 5948
			RunOnDisabledInstances = 64
		}
	}
}
