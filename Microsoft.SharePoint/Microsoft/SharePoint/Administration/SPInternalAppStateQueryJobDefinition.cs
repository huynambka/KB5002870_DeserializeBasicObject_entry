using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006A3 RID: 1699
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("A4F6066E-DBB7-42F4-A486-9306311880C7")]
	internal sealed class SPInternalAppStateQueryJobDefinition : SPPausableJobDefinition
	{
		// Token: 0x17001271 RID: 4721
		// (get) Token: 0x060042EE RID: 17134 RVA: 0x00212AAC File Offset: 0x00210CAC
		// (set) Token: 0x060042EF RID: 17135 RVA: 0x00212AB4 File Offset: 0x00210CB4
		public DateTime LastAppStateSyncTime
		{
			get
			{
				return this.lastAppStateSyncTime;
			}
			set
			{
				this.lastAppStateSyncTime = value;
			}
		}

		// Token: 0x17001272 RID: 4722
		// (get) Token: 0x060042F0 RID: 17136 RVA: 0x00212ABD File Offset: 0x00210CBD
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "InternalSPAppStateQueryJobTitle", new object[0]);
			}
		}

		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x060042F1 RID: 17137 RVA: 0x00212AD4 File Offset: 0x00210CD4
		internal SPInternalAppStateTimerJobSettings TimerJobData
		{
			get
			{
				return this.timerJobData;
			}
		}

		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x060042F2 RID: 17138 RVA: 0x00212ADC File Offset: 0x00210CDC
		internal SPInternalAppStateTimerJobState TimerJobState
		{
			get
			{
				return this.timerJobState;
			}
		}

		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x060042F3 RID: 17139 RVA: 0x00212AE4 File Offset: 0x00210CE4
		public override string Description
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "InternalSPAppStateQueryJobDescription", new object[0]);
			}
		}

		// Token: 0x060042F4 RID: 17140 RVA: 0x00212AFB File Offset: 0x00210CFB
		public SPInternalAppStateQueryJobDefinition()
		{
		}

		// Token: 0x060042F5 RID: 17141 RVA: 0x00212B04 File Offset: 0x00210D04
		public SPInternalAppStateQueryJobDefinition(string name)
			: base(name, SPFarm.Local.TimerService, null, SPJobLockType.Job)
		{
			this.timerJobData = new SPInternalAppStateTimerJobSettings(SPFarm.Local.TimerService, 24);
			this.timerJobState = new SPInternalAppStateTimerJobState(SPFarm.Local.TimerService);
		}

		// Token: 0x060042F6 RID: 17142 RVA: 0x00212B50 File Offset: 0x00210D50
		public override void Delete()
		{
			base.Delete();
			if (this.timerJobData != null)
			{
				this.timerJobData.Delete();
			}
			if (this.timerJobState != null)
			{
				this.timerJobState.Delete();
			}
		}

		// Token: 0x060042F7 RID: 17143 RVA: 0x00212B8A File Offset: 0x00210D8A
		public override void Update()
		{
			if (this.timerJobData != null)
			{
				this.timerJobData.Update();
			}
			if (this.timerJobState != null)
			{
				this.timerJobState.Update();
			}
			base.Update();
		}

		// Token: 0x060042F8 RID: 17144 RVA: 0x00212BC4 File Offset: 0x00210DC4
		public override void Execute(SPJobState jobState)
		{
			bool flag = true;
			DateTime dateTime = this.timerJobState.LastAppStateSyncTime;
			DateTime dateTime2 = this.timerJobState.LastAppStateSyncTime.AddHours((double)this.timerJobData.AppStateTimeInterval);
			if (DateTime.Compare(dateTime2, DateTime.UtcNow) > 0)
			{
				ULS.SendTraceTag(1975765U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Internal app state sync time has not been reached yet. Skip internal app state sync.");
				flag = false;
			}
			if (flag)
			{
				try
				{
					DateTime utcNow = DateTime.UtcNow;
					this.timerJobState.LastAppStateSyncTime = utcNow;
					ULS.SendTraceTag(1975766U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Internal SharePoint app state sync job triggered at {0}. Time interval is set as {1} hours.", new object[]
					{
						utcNow,
						this.timerJobData.AppStateTimeInterval
					}));
					SPAppStateUpdate spappStateUpdate = new SPInternalAppStateUpdate();
					try
					{
						spappStateUpdate.SyncAppState(false);
					}
					catch (Exception ex)
					{
						if (MarketplaceUtilities.IsCriticalException(ex))
						{
							try
							{
								this.MarkFailureForTelemetry();
							}
							finally
							{
								throw ex;
							}
						}
						this.MarkFailureForTelemetry();
						throw;
					}
					this.TimerJobState.NumberOfSubsequentAppStateSyncFailures = 0;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(2762138U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Internal SharePoint app state sync job failed. Exception: {0}", new object[] { ex2.ToString() }));
					throw;
				}
				finally
				{
					this.timerJobState.Update();
				}
			}
		}

		// Token: 0x060042F9 RID: 17145 RVA: 0x00212D40 File Offset: 0x00210F40
		private void MarkFailureForTelemetry()
		{
			if (++this.TimerJobState.NumberOfSubsequentAppStateSyncFailures >= 3)
			{
				string text = "This failure requires on-call engineer attention from SharePoint team";
				ULSEvent.eventWSS_InternalAppStateSyncTimerJobExecutionFailed.Send(typeof(SPInternalAppStateQueryJobDefinition).FullName, this.TimerJobState.NumberOfSubsequentAppStateSyncFailures.ToString(CultureInfo.InvariantCulture), text);
				this.TimerJobState.NumberOfSubsequentAppStateSyncFailures = 0;
			}
		}

		// Token: 0x04002ABD RID: 10941
		private const int SubsequentAppStateSyncFailuresBeforeAlert = 3;

		// Token: 0x04002ABE RID: 10942
		internal const string DefaultName = "job-internalspapp-statequery";

		// Token: 0x04002ABF RID: 10943
		internal const int AppStateTimeInterval = 24;

		// Token: 0x04002AC0 RID: 10944
		[Persisted]
		private SPInternalAppStateTimerJobSettings timerJobData;

		// Token: 0x04002AC1 RID: 10945
		[Persisted]
		private SPInternalAppStateTimerJobState timerJobState;

		// Token: 0x04002AC2 RID: 10946
		[Persisted]
		private DateTime lastAppStateSyncTime;
	}
}
