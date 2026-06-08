using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000924 RID: 2340
	public static class SPJobStateManager
	{
		// Token: 0x06006117 RID: 24855 RVA: 0x002DE0FC File Offset: 0x002DC2FC
		internal static SPJobState GetJobState(Guid jobId, Guid targetInstanceId)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[] { jobId, targetInstanceId });
			SPJobState spjobState = SPJobStateManager.s_cache[text] as SPJobState;
			if (spjobState == null)
			{
				lock (SPJobStateManager.s_lock)
				{
					spjobState = new SPJobState(jobId, targetInstanceId);
					if (!SPJobStateManager.AllowResume(jobId))
					{
						spjobState.Pause();
					}
					SPJobStateManager.s_cache[text] = spjobState;
				}
			}
			return spjobState;
		}

		// Token: 0x06006118 RID: 24856 RVA: 0x002DE198 File Offset: 0x002DC398
		internal static void PauseAllJobs()
		{
			ULS.SendTraceTag(3728709U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Pausing all running timer jobs.");
			lock (SPJobStateManager.s_lock)
			{
				SPJobStateManager.s_pauseAllJobs = true;
				SPJobStateManager.s_firePausedJobs = false;
				foreach (object obj2 in SPJobStateManager.s_cache.Values)
				{
					SPJobState spjobState = obj2 as SPJobState;
					if (spjobState != null)
					{
						spjobState.Pause();
					}
				}
			}
		}

		// Token: 0x06006119 RID: 24857 RVA: 0x002DE24C File Offset: 0x002DC44C
		internal static void PauseServerBusy()
		{
			lock (SPJobStateManager.s_lock)
			{
				SPJobStateManager.s_pauseServerBusy = true;
				SPJobStateManager.s_firePausedJobs = false;
				SPJobState spjobState = null;
				foreach (object obj2 in SPJobStateManager.s_cache.Values)
				{
					SPJobState spjobState2 = obj2 as SPJobState;
					if (spjobState2 != null && !SPJobStateManager.ShouldRunJobWhenBusy(spjobState2.JobId) && !spjobState2.ShouldStop)
					{
						if (!spjobState2.IsExecuting)
						{
							spjobState2.Pause();
						}
						else
						{
							spjobState = spjobState2;
						}
					}
				}
				if (spjobState != null)
				{
					spjobState.Pause();
				}
			}
		}

		// Token: 0x0600611A RID: 24858 RVA: 0x002DE318 File Offset: 0x002DC518
		internal static void PauseJobDefinition(Guid jobId)
		{
			lock (SPJobStateManager.s_lock)
			{
				if (!SPJobStateManager.s_pauseJobIds.Contains(jobId))
				{
					SPJobStateManager.s_pauseJobIds.Add(jobId);
				}
				foreach (object obj2 in SPJobStateManager.s_cache.Values)
				{
					SPJobState spjobState = obj2 as SPJobState;
					if (spjobState != null && spjobState.JobId == jobId)
					{
						spjobState.Pause();
					}
				}
			}
		}

		// Token: 0x0600611B RID: 24859 RVA: 0x002DE3D0 File Offset: 0x002DC5D0
		internal static void AllowResumeAllJobs()
		{
			ULS.SendTraceTag(3728710U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Resuming all paused timer jobs.");
			lock (SPJobStateManager.s_lock)
			{
				SPJobStateManager.s_pauseAllJobs = false;
				foreach (object obj2 in SPJobStateManager.s_cache.Values)
				{
					SPJobState spjobState = obj2 as SPJobState;
					if (spjobState != null && SPJobStateManager.AllowResume(spjobState.JobId))
					{
						spjobState.AllowResume();
						SPJobStateManager.s_firePausedJobs = true;
					}
				}
			}
		}

		// Token: 0x0600611C RID: 24860 RVA: 0x002DE490 File Offset: 0x002DC690
		internal static void AllowResumeServerNotBusy()
		{
			lock (SPJobStateManager.s_lock)
			{
				SPJobStateManager.s_pauseServerBusy = false;
				foreach (object obj2 in SPJobStateManager.s_cache.Values)
				{
					SPJobState spjobState = obj2 as SPJobState;
					if (spjobState != null && SPJobStateManager.AllowResume(spjobState.JobId))
					{
						spjobState.AllowResume();
						SPJobStateManager.s_firePausedJobs = true;
					}
				}
			}
		}

		// Token: 0x0600611D RID: 24861 RVA: 0x002DE53C File Offset: 0x002DC73C
		internal static void AllowResumeJobDefinition(Guid jobId)
		{
			lock (SPJobStateManager.s_lock)
			{
				if (SPJobStateManager.s_pauseJobIds.Contains(jobId))
				{
					SPJobStateManager.s_pauseJobIds.Remove(jobId);
				}
				foreach (object obj2 in SPJobStateManager.s_cache.Values)
				{
					SPJobState spjobState = obj2 as SPJobState;
					if (spjobState != null && spjobState.JobId == jobId && SPJobStateManager.AllowResume(jobId))
					{
						spjobState.AllowResume();
						SPJobStateManager.s_firePausedJobs = true;
					}
				}
			}
		}

		// Token: 0x0600611E RID: 24862 RVA: 0x002DE604 File Offset: 0x002DC804
		internal static void SaveState()
		{
			lock (SPJobStateManager.s_lock)
			{
				foreach (object obj2 in SPJobStateManager.s_cache.Values)
				{
					SPJobState spjobState = obj2 as SPJobState;
					if (spjobState != null)
					{
						try
						{
							spjobState.SaveState();
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(846082151U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Unable to save paused job state. JobId: {0}, TargetInstanceId {1}, Exception: {2}", new object[]
							{
								spjobState.JobId.ToString(),
								spjobState.TargetInstanceId.ToString(),
								ex.ToString()
							});
						}
					}
				}
			}
		}

		// Token: 0x0600611F RID: 24863 RVA: 0x002DE708 File Offset: 0x002DC908
		internal static Guid? GetOnePausedJobIdToRun()
		{
			if (!SPJobStateManager.s_firePausedJobs)
			{
				ULS.SendTraceTag(3728711U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Skipping refresh check for paused timer jobs.");
				return null;
			}
			ULS.SendTraceTag(3728712U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Checking for paused timer jobs.");
			List<Guid> list = new List<Guid>();
			SPRunningJobCollection sprunningJobCollection = new SPRunningJobCollection(SPServer.Local);
			foreach (object obj in sprunningJobCollection)
			{
				SPRunningJob sprunningJob = (SPRunningJob)obj;
				ULS.SendTraceTag(3728713U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Found running timer job [{0}] [{1}] with status [{2}].", new object[] { sprunningJob.JobDefinitionTitle, sprunningJob.JobDefinitionId, sprunningJob.Status });
				if (sprunningJob.Status == SPRunningJobStatus.Paused)
				{
					ULS.SendTraceTag(3728714U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Found paused timer job: [{0}] [{1}]", new object[] { sprunningJob.JobDefinitionTitle, sprunningJob.JobDefinitionId });
					list.Add(sprunningJob.JobDefinitionId);
				}
			}
			Guid? guid;
			lock (SPJobStateManager.s_lock)
			{
				if (!SPJobStateManager.s_firePausedJobs)
				{
					guid = null;
				}
				else
				{
					foreach (Guid guid2 in list)
					{
						if (SPJobStateManager.AllowResume(guid2))
						{
							return new Guid?(guid2);
						}
					}
					SPJobStateManager.s_firePausedJobs = false;
					guid = null;
				}
			}
			return guid;
		}

		// Token: 0x06006120 RID: 24864 RVA: 0x002DE8E8 File Offset: 0x002DCAE8
		internal static bool ShouldRunJobWhenBusy(Guid jobId)
		{
			SPPausableJobDefinition sppausableJobDefinition = SPFarm.Local.GetObject(jobId) as SPPausableJobDefinition;
			return sppausableJobDefinition == null || sppausableJobDefinition.Schedule is SPOneTimeSchedule || (sppausableJobDefinition.Flags & 32) != 0;
		}

		// Token: 0x06006121 RID: 24865 RVA: 0x002DE92E File Offset: 0x002DCB2E
		private static bool AllowResume(Guid jobId)
		{
			return !SPJobStateManager.s_pauseAllJobs && (!SPJobStateManager.s_pauseServerBusy || SPJobStateManager.ShouldRunJobWhenBusy(jobId)) && !SPJobStateManager.s_pauseJobIds.Contains(jobId);
		}

		// Token: 0x06006122 RID: 24866 RVA: 0x002DE95C File Offset: 0x002DCB5C
		public static void WriteToken(SPContentDatabase database, string key, string value)
		{
			if (null == database)
			{
				throw new ArgumentNullException("database");
			}
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (!database.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			database.SetDatabaseInformation(key, value);
		}

		// Token: 0x06006123 RID: 24867 RVA: 0x002DE9BC File Offset: 0x002DCBBC
		public static string ReadToken(SPContentDatabase database, string key)
		{
			if (null == database)
			{
				throw new ArgumentNullException("database");
			}
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (!database.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			return database.GetDatabaseInformation(key);
		}

		// Token: 0x04003A23 RID: 14883
		private static Hashtable s_cache = new Hashtable();

		// Token: 0x04003A24 RID: 14884
		private static object s_lock = new object();

		// Token: 0x04003A25 RID: 14885
		private static bool s_pauseAllJobs = false;

		// Token: 0x04003A26 RID: 14886
		private static bool s_pauseServerBusy = false;

		// Token: 0x04003A27 RID: 14887
		private static List<Guid> s_pauseJobIds = new List<Guid>();

		// Token: 0x04003A28 RID: 14888
		private static bool s_firePausedJobs = false;
	}
}
