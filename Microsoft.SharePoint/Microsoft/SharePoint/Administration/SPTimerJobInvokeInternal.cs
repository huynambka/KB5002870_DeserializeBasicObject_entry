using System;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A2B RID: 2603
	internal static class SPTimerJobInvokeInternal
	{
		// Token: 0x06006CDA RID: 27866 RVA: 0x0032FEDC File Offset: 0x0032E0DC
		internal static void InvokeAdminCmdLineJob(SPJobDefinition jd)
		{
			if (jd == null)
			{
				throw new ArgumentNullException("jd");
			}
			Guid guid;
			switch (jd.LockType)
			{
			case SPJobLockType.None:
				guid = SPServer.Local.Id;
				goto IL_004B;
			case SPJobLockType.Job:
				guid = jd.Id;
				goto IL_004B;
			}
			throw new InvalidOperationException();
			IL_004B:
			int num;
			SPTimerJobInvokeInternal.Invoke(jd, guid, false, out num);
			if ((num & 256) != 0)
			{
				jd.Delete();
			}
		}

		// Token: 0x06006CDB RID: 27867 RVA: 0x0032FF50 File Offset: 0x0032E150
		internal static void Invoke(SPJobDefinition jd, Guid targetInstanceId, bool isTimerService, out int result)
		{
			result = 3;
			bool flag = true;
			DateTime utcNow = DateTime.UtcNow;
			string text = null;
			SPJobState spjobState = null;
			try
			{
				if (jd == null)
				{
					throw new ArgumentNullException("jd");
				}
				SPAdministrationServiceJobDefinition spadministrationServiceJobDefinition = jd as SPAdministrationServiceJobDefinition;
				SPPausableJobDefinition sppausableJobDefinition = jd as SPPausableJobDefinition;
				SPPersistedObject sppersistedObject = ((targetInstanceId == Guid.Empty) ? null : SPConfigurationDatabase.Local.GetObject(targetInstanceId));
				if (!SPTimerJobInvokeInternal.ShouldRunTargetInstance(jd, targetInstanceId))
				{
					result = 2;
					flag = false;
				}
				else if (sppersistedObject != null && (sppersistedObject.Status == SPObjectStatus.Upgrading || sppersistedObject.Status == SPObjectStatus.Patching) && !jd.RunOnDisabledServiceInstances)
				{
					string text2 = string.Empty;
					if (jd.Retry)
					{
						result = 4;
						text2 = "Retry";
					}
					else if (sppausableJobDefinition != null)
					{
						result = 7;
						text2 = "Paused";
					}
					else
					{
						result = 5;
						text2 = "Aborted";
					}
					text = SPResource.GetString("TimerJobNotExecutedForUpgrade", new object[]
					{
						jd.Name,
						jd.Id.ToString(),
						sppersistedObject.ToString(),
						targetInstanceId,
						text2
					});
					flag = false;
				}
				else if (spadministrationServiceJobDefinition != null && isTimerService && !SPAdvApi32.IsServiceRunning(SPConstants.AdminServiceName))
				{
					result = (jd.Retry ? 4 : 5);
					text = SPResource.GetString("AdminJobNotExecuted", new object[]
					{
						jd.Name,
						jd.Id.ToString()
					});
					flag = false;
				}
				else if (sppausableJobDefinition != null)
				{
					spjobState = SPJobStateManager.GetJobState(sppausableJobDefinition.Id, targetInstanceId);
					if (spjobState.ShouldStop)
					{
						result = 7;
						flag = false;
					}
				}
				string text3 = jd.Name;
				if (string.IsNullOrEmpty(text3))
				{
					text3 = jd.GetType().FullName;
				}
				using (new SPTimerJobUsageMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Timer Job {0}", new object[] { text3 })))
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
							if (sppausableJobDefinition != null)
							{
								ULS.SendTraceTag(2109907U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Preparing to invoke pausable job name =({0}) , defintion=({1})", new object[]
								{
									jd.Name,
									jd.Id.ToString()
								});
								spjobState.IsExecuting = true;
								sppausableJobDefinition.Execute(spjobState);
								if (spjobState.ShouldStop)
								{
									result = 7;
								}
								else
								{
									result = 2;
									spjobState.Clear();
								}
							}
							else
							{
								ULS.SendTraceTag(2109908U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Preparing to invoke non-pausable job name=({0}) , defintion=({1})", new object[]
								{
									jd.Name,
									jd.Id.ToString()
								});
								if (spadministrationServiceJobDefinition != null)
								{
									spadministrationServiceJobDefinition.ExecuteAdminJob(targetInstanceId);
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
							text = string.Format(CultureInfo.InvariantCulture, "{0}. (Correlation={1})", new object[] { ex.Message, guid });
							ULSEvent.eventWSSJobExecutionFailed.Send(jd.GetType().FullName, jd.Id.ToString(), text);
							ULS.SendTraceTag(926048613U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Exception stack trace: {0}", new object[] { ex.StackTrace });
						}
						finally
						{
							if (spjobState != null)
							{
								spjobState.IsExecuting = false;
							}
							if (jd.VerboseTracingEnabled)
							{
								ULS.TraceLevelOverrideStop();
							}
						}
						if (result == 7 && spjobState.ResumeOnCompletion)
						{
							SPTimerStore.UpdateRunningJobStatus(jd.Id, 1, 6);
							spjobState.AllowResume();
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
							ULS.SendTraceTag(1681023851U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "An error occurred while logging the history for timer job ({0}): {1}", new object[] { jd.Name, ex2.Message });
						}
					}
					try
					{
						SPTimerStore.JobResult jobResult = (SPTimerStore.JobResult)(result & 255);
						ULSTraceLevel ulstraceLevel = ULSTraceLevel.Medium;
						if (jobResult != SPTimerStore.JobResult.Succeeded)
						{
							ulstraceLevel = ULSTraceLevel.High;
						}
						string text4 = string.Empty;
						if (sppersistedObject != null)
						{
							text4 = sppersistedObject.ToString();
						}
						TimeSpan timeSpan = utcNow2 - utcNow;
						ULS.SendTraceTag(3551778U, ULSCat.msoulscat_WSS_Timer, ulstraceLevel, "Completed processing of timer job [{0}] with lock type [{1}] against target instance [{2}] [{3}]. Start time: [{4}]. Duration: [{5}]. Status result: [{6}]. Status ressage (if any): [{7}].", new object[] { text3, jd.LockType, targetInstanceId, text4, utcNow, timeSpan, jobResult, text });
					}
					catch
					{
					}
				}
				if (!jd.IsRecurring && (result == 2 || result == 3))
				{
					bool flag2 = true;
					if (jd.UsesTargetInstances)
					{
						SPTimerStore.DeleteTargetInstance(new Guid?(jd.Id), targetInstanceId, out flag2);
					}
					if (flag2)
					{
						result |= 256;
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1667314285U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "An internal error occurred while running a timer job: {0} {1}", new object[] { ex3.Message, ex3.StackTrace });
				throw;
			}
			finally
			{
				SPRequestManager.ForceDisposal();
			}
		}

		// Token: 0x06006CDC RID: 27868 RVA: 0x00330584 File Offset: 0x0032E784
		private static bool ShouldRunTargetInstance(SPJobDefinition jd, Guid targetInstanceId)
		{
			if (jd.SkipOriginatingServer && jd.OriginatingServer != null && jd.OriginatingServer.Id == SPServer.Local.Id)
			{
				ULS.SendTraceTag(1647933548U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "The job ({0}) does not need to be run on the local server.", new object[] { jd.Name });
				return false;
			}
			if (jd.UsesTargetInstances && !SPTimerStore.GetTargetInstance(jd, targetInstanceId))
			{
				if (!jd.IsRecurring)
				{
					ULS.SendTraceTag(1718514745U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "A target instance for the job ({0}) does not exist so the job will not be run.", new object[] { jd.Name });
					return false;
				}
				SPTimerStore.AddTargetInstance(jd, targetInstanceId);
			}
			return true;
		}
	}
}
