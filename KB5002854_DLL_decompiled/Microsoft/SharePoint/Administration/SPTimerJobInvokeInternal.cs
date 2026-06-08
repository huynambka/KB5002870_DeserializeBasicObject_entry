using System;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration;

internal static class SPTimerJobInvokeInternal
{
	internal static void InvokeAdminCmdLineJob(SPJobDefinition jd)
	{
		if (jd == null)
		{
			throw new ArgumentNullException("jd");
		}
		Invoke(jd, jd.LockType switch
		{
			SPJobLockType.Job => jd.Id, 
			SPJobLockType.None => SPServer.Local.Id, 
			_ => throw new InvalidOperationException(), 
		}, isTimerService: false, out var result);
		if ((result & 0x100) != 0)
		{
			jd.Delete();
		}
	}

	internal static void Invoke(SPJobDefinition jd, Guid targetInstanceId, bool isTimerService, out int result)
	{
		result = 3;
		bool flag = true;
		DateTime utcNow = DateTime.UtcNow;
		string text = null;
		SPJobState sPJobState = null;
		try
		{
			if (jd == null)
			{
				throw new ArgumentNullException("jd");
			}
			SPAdministrationServiceJobDefinition sPAdministrationServiceJobDefinition = jd as SPAdministrationServiceJobDefinition;
			SPPausableJobDefinition sPPausableJobDefinition = jd as SPPausableJobDefinition;
			SPPersistedObject sPPersistedObject = ((targetInstanceId == Guid.Empty) ? null : SPConfigurationDatabase.Local.GetObject(targetInstanceId));
			if (!ShouldRunTargetInstance(jd, targetInstanceId))
			{
				result = 2;
				flag = false;
			}
			else if (sPPersistedObject != null && (sPPersistedObject.Status == SPObjectStatus.Upgrading || sPPersistedObject.Status == SPObjectStatus.Patching) && !jd.RunOnDisabledServiceInstances)
			{
				string empty = string.Empty;
				if (jd.Retry)
				{
					result = 4;
					empty = "Retry";
				}
				else if (sPPausableJobDefinition != null)
				{
					result = 7;
					empty = "Paused";
				}
				else
				{
					result = 5;
					empty = "Aborted";
				}
				text = SPResource.GetString("TimerJobNotExecutedForUpgrade", jd.Name, jd.Id.ToString(), sPPersistedObject.ToString(), targetInstanceId, empty);
				flag = false;
			}
			else if (sPAdministrationServiceJobDefinition != null && isTimerService && !SPAdvApi32.IsServiceRunning(SPConstants.AdminServiceName))
			{
				result = (jd.Retry ? 4 : 5);
				text = SPResource.GetString("AdminJobNotExecuted", jd.Name, jd.Id.ToString());
				flag = false;
			}
			else if (sPPausableJobDefinition != null)
			{
				sPJobState = SPJobStateManager.GetJobState(sPPausableJobDefinition.Id, targetInstanceId);
				if (sPJobState.ShouldStop)
				{
					result = 7;
					flag = false;
				}
			}
			string text2 = jd.Name;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = jd.GetType().FullName;
			}
			using (new SPTimerJobUsageMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Timer Job {0}", new object[1] { text2 })))
			{
				Thread.CurrentThread.CurrentCulture = SPGlobal.ServerCulture;
				Thread.CurrentThread.CurrentUICulture = SPGlobal.ServerCulture;
				while (flag)
				{
					try
					{
						if (jd.VerboseTracingEnabled)
						{
							ULS.TraceLevelOverrideStart(ULSTraceLevel.VerboseEx);
						}
						if (sPPausableJobDefinition != null)
						{
							ULS.SendTraceTag(2109907u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Preparing to invoke pausable job name =({0}) , defintion=({1})", jd.Name, jd.Id.ToString());
							sPJobState.IsExecuting = true;
							sPPausableJobDefinition.Execute(sPJobState);
							if (sPJobState.ShouldStop)
							{
								result = 7;
							}
							else
							{
								result = 2;
								sPJobState.Clear();
							}
						}
						else
						{
							ULS.SendTraceTag(2109908u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Preparing to invoke non-pausable job name=({0}) , defintion=({1})", jd.Name, jd.Id.ToString());
							if (sPAdministrationServiceJobDefinition != null)
							{
								sPAdministrationServiceJobDefinition.ExecuteAdminJob(targetInstanceId);
							}
							else
							{
								jd.Execute(targetInstanceId);
							}
							result = 2;
						}
					}
					catch (Exception ex)
					{
						Guid guid = ULS.CorrelationGetVisibleID();
						result = (jd.Retry ? 4 : 3);
						text = string.Format(CultureInfo.InvariantCulture, "{0}. (Correlation={1})", new object[2] { ex.Message, guid });
						ULSEvent.eventWSSJobExecutionFailed.Send(jd.GetType().FullName, jd.Id.ToString(), text);
						ULS.SendTraceTag(926048613u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Exception stack trace: {0}", ex.StackTrace);
					}
					finally
					{
						if (sPJobState != null)
						{
							sPJobState.IsExecuting = false;
						}
						if (jd.VerboseTracingEnabled)
						{
							ULS.TraceLevelOverrideStop();
						}
					}
					if (result == 7 && sPJobState.ResumeOnCompletion)
					{
						SPTimerStore.UpdateRunningJobStatus(jd.Id, 1, 6);
						sPJobState.AllowResume();
					}
					else
					{
						flag = false;
					}
				}
				DateTime utcNow2 = DateTime.UtcNow;
				if ((jd.Flags & 8) == 0)
				{
					try
					{
						SPTimerStore.AddJobHistory(jd, targetInstanceId, utcNow, utcNow2, result, text);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1681023851u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "An error occurred while logging the history for timer job ({0}): {1}", jd.Name, ex2.Message);
					}
				}
				try
				{
					SPTimerStore.JobResult jobResult = (SPTimerStore.JobResult)(result & 0xFF);
					ULSTraceLevel level = ULSTraceLevel.Medium;
					if (jobResult != SPTimerStore.JobResult.Succeeded)
					{
						level = ULSTraceLevel.High;
					}
					string text3 = string.Empty;
					if (sPPersistedObject != null)
					{
						text3 = sPPersistedObject.ToString();
					}
					TimeSpan timeSpan = utcNow2 - utcNow;
					ULS.SendTraceTag(3551778u, ULSCat.msoulscat_WSS_Timer, level, "Completed processing of timer job [{0}] with lock type [{1}] against target instance [{2}] [{3}]. Start time: [{4}]. Duration: [{5}]. Status result: [{6}]. Status ressage (if any): [{7}].", text2, jd.LockType, targetInstanceId, text3, utcNow, timeSpan, jobResult, text);
				}
				catch
				{
				}
			}
			if (!jd.IsRecurring && (result == 2 || result == 3))
			{
				bool bDeleteJob = true;
				if (jd.UsesTargetInstances)
				{
					SPTimerStore.DeleteTargetInstance(jd.Id, targetInstanceId, out bDeleteJob);
				}
				if (bDeleteJob)
				{
					result |= 256;
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1667314285u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "An internal error occurred while running a timer job: {0} {1}", ex3.Message, ex3.StackTrace);
			throw;
		}
		finally
		{
			SPRequestManager.ForceDisposal();
		}
	}

	private static bool ShouldRunTargetInstance(SPJobDefinition jd, Guid targetInstanceId)
	{
		if (jd.SkipOriginatingServer && jd.OriginatingServer != null && jd.OriginatingServer.Id == SPServer.Local.Id)
		{
			ULS.SendTraceTag(1647933548u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "The job ({0}) does not need to be run on the local server.", jd.Name);
			return false;
		}
		if (jd.UsesTargetInstances && !SPTimerStore.GetTargetInstance(jd, targetInstanceId))
		{
			if (!jd.IsRecurring)
			{
				ULS.SendTraceTag(1718514745u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "A target instance for the job ({0}) does not exist so the job will not be run.", jd.Name);
				return false;
			}
			SPTimerStore.AddTargetInstance(jd, targetInstanceId);
		}
		return true;
	}
}
