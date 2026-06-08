using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Threading;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A2E RID: 2606
	[Guid("276DDA0A-BBFB-40C1-BE93-D03B0A27707E")]
	internal sealed class SPTimerRecycleJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x17001EDF RID: 7903
		// (get) Token: 0x06006CE3 RID: 27875 RVA: 0x003307AC File Offset: 0x0032E9AC
		// (set) Token: 0x06006CE4 RID: 27876 RVA: 0x003307EC File Offset: 0x0032E9EC
		internal static SPTimerRecycleJobDefinition.RecycleMode Mode
		{
			get
			{
				SPTimerRecycleJobDefinition.RecycleMode recycleMode;
				lock (SPTimerRecycleJobDefinition.lockObject)
				{
					recycleMode = SPTimerRecycleJobDefinition.s_Mode;
				}
				return recycleMode;
			}
			private set
			{
				lock (SPTimerRecycleJobDefinition.lockObject)
				{
					SPTimerRecycleJobDefinition.s_Mode = value;
				}
			}
		}

		// Token: 0x06006CE5 RID: 27877 RVA: 0x0033082C File Offset: 0x0032EA2C
		public SPTimerRecycleJobDefinition()
		{
		}

		// Token: 0x06006CE6 RID: 27878 RVA: 0x00330834 File Offset: 0x0032EA34
		internal SPTimerRecycleJobDefinition(SPTimerService timerService)
			: base("job-timer-recycle", timerService, null, SPJobLockType.None)
		{
			base.Flags |= 32;
			bool flag = SPServer.LocalServerRole == SPServerRole.SingleServer;
			if (flag)
			{
				ULS.SendTraceTag(7905493U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			}
			int localMachineRegistryValue = Microsoft.SharePoint.Utilities.SPUtilityInternal.GetLocalMachineRegistryValue<int>(Microsoft.SharePoint.Utilities.SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "DisableTimerRecycleUponCreation", flag ? 1 : 0);
			base.IsDisabled = localMachineRegistryValue == 1;
		}

		// Token: 0x17001EE0 RID: 7904
		// (get) Token: 0x06006CE7 RID: 27879 RVA: 0x003308AB File Offset: 0x0032EAAB
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerRecycleJobTitle", new object[0]);
			}
		}

		// Token: 0x06006CE8 RID: 27880 RVA: 0x003308C0 File Offset: 0x0032EAC0
		public override void Execute(Guid targetInstanceId)
		{
			try
			{
				Process currentProcess = Process.GetCurrentProcess();
				if (DateTime.UtcNow.Subtract(currentProcess.StartTime).TotalMinutes < 60.0)
				{
					ULS.SendTraceTag(7436320U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Skipping timer recycle since the process has been running less than 1 hour.");
					return;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7436321U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Exception checking process start time, continuing with timer service recycle. Exception: {0}", new object[] { ex.ToString() });
			}
			try
			{
				ULS.SendTraceTag(963016503U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Setting flag to begin recycle warning");
				SPTimerRecycleJobDefinition.Mode = SPTimerRecycleJobDefinition.RecycleMode.Warning;
				SPJobStateManager.PauseAllJobs();
				int recycleWarningMinutes = (int)base.Farm.TimerService.RecycleWarningMinutes;
				Thread.Sleep(recycleWarningMinutes * 60 * 1000);
				ULS.SendTraceTag(963016504U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Setting flag to begin recycle countdown");
				SPTimerRecycleJobDefinition.Mode = SPTimerRecycleJobDefinition.RecycleMode.Countdown;
				Thread.Sleep(30000);
				List<string> list = new List<string>();
				List<SPRunningJob> list2 = new List<SPRunningJob>();
				list2 = SPTimerRecycleJobDefinition.GetRunningJobs(base.Id);
				if (list2.Count > 0)
				{
					if (!SPGlobal.IsSPO)
					{
						foreach (SPRunningJob sprunningJob in list2)
						{
							list.Add(sprunningJob.JobDefinitionTitle);
						}
						string @string = SPResource.GetString("TimerCouldNotRecycle", new object[] { string.Join(", ", list.ToArray()) });
						throw new SPException(@string);
					}
					foreach (SPRunningJob sprunningJob2 in list2)
					{
						SPJobStateManager.PauseJobDefinition(sprunningJob2.JobDefinitionId);
					}
					list2 = SPTimerRecycleJobDefinition.GetRunningJobs(base.Id);
					foreach (SPRunningJob sprunningJob3 in list2)
					{
						list.Add(sprunningJob3.JobDefinitionTitle);
					}
					if (list2.Count > 0)
					{
						ULS.SendTraceTag(17331010U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "These Jobs are still running even after trying to pause them twice but we'll still proceed to recycle the timer service: {0}", list.ToArray());
					}
				}
				ULS.SendTraceTag(963016505U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Attempting to recycle the timer service process.");
				try
				{
					try
					{
						SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
						administrationOperation.DoTimerServiceRestart();
					}
					catch (RemotingException)
					{
						throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(963016545U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "The following error occured while attempting to recycle the timer service: {0}", new object[] { ex2.ToString() });
					throw ex2;
				}
			}
			finally
			{
				SPTimerRecycleJobDefinition.Mode = SPTimerRecycleJobDefinition.RecycleMode.None;
				SPJobStateManager.AllowResumeAllJobs();
			}
		}

		// Token: 0x06006CE9 RID: 27881 RVA: 0x00330C20 File Offset: 0x0032EE20
		internal static List<SPRunningJob> GetRunningJobs(Guid guid)
		{
			SPRunningJobCollection sprunningJobCollection = new SPRunningJobCollection(SPServer.Local);
			List<SPRunningJob> list = new List<SPRunningJob>();
			foreach (object obj in sprunningJobCollection)
			{
				SPRunningJob sprunningJob = (SPRunningJob)obj;
				if (!(sprunningJob.JobDefinitionId == guid) && !(sprunningJob.JobDefinition is SPDiagnosticsPerformanceCounterProvider) && (sprunningJob.Status == SPRunningJobStatus.Initialized || sprunningJob.Status == SPRunningJobStatus.Pausing))
				{
					list.Add(sprunningJob);
				}
			}
			return list;
		}

		// Token: 0x04003FE5 RID: 16357
		internal const string DefaultName = "job-timer-recycle";

		// Token: 0x04003FE6 RID: 16358
		internal static object lockObject = new object();

		// Token: 0x04003FE7 RID: 16359
		private static SPTimerRecycleJobDefinition.RecycleMode s_Mode = SPTimerRecycleJobDefinition.RecycleMode.None;

		// Token: 0x02000A2F RID: 2607
		internal enum RecycleMode
		{
			// Token: 0x04003FE9 RID: 16361
			None,
			// Token: 0x04003FEA RID: 16362
			Warning,
			// Token: 0x04003FEB RID: 16363
			Countdown
		}
	}
}
