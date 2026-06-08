using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

public static class SPJobStateManager
{
	private static Hashtable s_cache = new Hashtable();

	private static object s_lock = new object();

	private static bool s_pauseAllJobs = false;

	private static bool s_pauseServerBusy = false;

	private static List<Guid> s_pauseJobIds = new List<Guid>();

	private static bool s_firePausedJobs = false;

	internal static SPJobState GetJobState(Guid jobId, Guid targetInstanceId)
	{
		string key = string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[2] { jobId, targetInstanceId });
		SPJobState sPJobState = s_cache[key] as SPJobState;
		if (sPJobState == null)
		{
			lock (s_lock)
			{
				sPJobState = new SPJobState(jobId, targetInstanceId);
				if (!AllowResume(jobId))
				{
					sPJobState.Pause();
				}
				s_cache[key] = sPJobState;
			}
		}
		return sPJobState;
	}

	internal static void PauseAllJobs()
	{
		ULS.SendTraceTag(3728709u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Pausing all running timer jobs.");
		lock (s_lock)
		{
			s_pauseAllJobs = true;
			s_firePausedJobs = false;
			foreach (object value in s_cache.Values)
			{
				if (value is SPJobState sPJobState)
				{
					sPJobState.Pause();
				}
			}
		}
	}

	internal static void PauseServerBusy()
	{
		lock (s_lock)
		{
			s_pauseServerBusy = true;
			s_firePausedJobs = false;
			SPJobState sPJobState = null;
			foreach (object value in s_cache.Values)
			{
				if (value is SPJobState sPJobState2 && !ShouldRunJobWhenBusy(sPJobState2.JobId) && !sPJobState2.ShouldStop)
				{
					if (!sPJobState2.IsExecuting)
					{
						sPJobState2.Pause();
					}
					else
					{
						sPJobState = sPJobState2;
					}
				}
			}
			sPJobState?.Pause();
		}
	}

	internal static void PauseJobDefinition(Guid jobId)
	{
		lock (s_lock)
		{
			if (!s_pauseJobIds.Contains(jobId))
			{
				s_pauseJobIds.Add(jobId);
			}
			foreach (object value in s_cache.Values)
			{
				if (value is SPJobState sPJobState && sPJobState.JobId == jobId)
				{
					sPJobState.Pause();
				}
			}
		}
	}

	internal static void AllowResumeAllJobs()
	{
		ULS.SendTraceTag(3728710u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Resuming all paused timer jobs.");
		lock (s_lock)
		{
			s_pauseAllJobs = false;
			foreach (object value in s_cache.Values)
			{
				if (value is SPJobState sPJobState && AllowResume(sPJobState.JobId))
				{
					sPJobState.AllowResume();
					s_firePausedJobs = true;
				}
			}
		}
	}

	internal static void AllowResumeServerNotBusy()
	{
		lock (s_lock)
		{
			s_pauseServerBusy = false;
			foreach (object value in s_cache.Values)
			{
				if (value is SPJobState sPJobState && AllowResume(sPJobState.JobId))
				{
					sPJobState.AllowResume();
					s_firePausedJobs = true;
				}
			}
		}
	}

	internal static void AllowResumeJobDefinition(Guid jobId)
	{
		lock (s_lock)
		{
			if (s_pauseJobIds.Contains(jobId))
			{
				s_pauseJobIds.Remove(jobId);
			}
			foreach (object value in s_cache.Values)
			{
				if (value is SPJobState sPJobState && sPJobState.JobId == jobId && AllowResume(jobId))
				{
					sPJobState.AllowResume();
					s_firePausedJobs = true;
				}
			}
		}
	}

	internal static void SaveState()
	{
		lock (s_lock)
		{
			foreach (object value in s_cache.Values)
			{
				if (value is SPJobState sPJobState)
				{
					try
					{
						sPJobState.SaveState();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(846082151u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Unable to save paused job state. JobId: {0}, TargetInstanceId {1}, Exception: {2}", sPJobState.JobId.ToString(), sPJobState.TargetInstanceId.ToString(), ex.ToString());
					}
				}
			}
		}
	}

	internal static Guid? GetOnePausedJobIdToRun()
	{
		if (!s_firePausedJobs)
		{
			ULS.SendTraceTag(3728711u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Skipping refresh check for paused timer jobs.");
			return null;
		}
		ULS.SendTraceTag(3728712u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Checking for paused timer jobs.");
		List<Guid> list = new List<Guid>();
		SPRunningJobCollection sPRunningJobCollection = new SPRunningJobCollection(SPServer.Local);
		foreach (SPRunningJob item in sPRunningJobCollection)
		{
			ULS.SendTraceTag(3728713u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Found running timer job [{0}] [{1}] with status [{2}].", item.JobDefinitionTitle, item.JobDefinitionId, item.Status);
			if (item.Status == SPRunningJobStatus.Paused)
			{
				ULS.SendTraceTag(3728714u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Found paused timer job: [{0}] [{1}]", item.JobDefinitionTitle, item.JobDefinitionId);
				list.Add(item.JobDefinitionId);
			}
		}
		lock (s_lock)
		{
			if (!s_firePausedJobs)
			{
				return null;
			}
			foreach (Guid item2 in list)
			{
				if (AllowResume(item2))
				{
					return item2;
				}
			}
			s_firePausedJobs = false;
			return null;
		}
	}

	internal static bool ShouldRunJobWhenBusy(Guid jobId)
	{
		SPPausableJobDefinition sPPausableJobDefinition = SPFarm.Local.GetObject(jobId) as SPPausableJobDefinition;
		if (sPPausableJobDefinition == null)
		{
			return true;
		}
		if (sPPausableJobDefinition.Schedule is SPOneTimeSchedule)
		{
			return true;
		}
		if ((sPPausableJobDefinition.Flags & 0x20) != 0)
		{
			return true;
		}
		return false;
	}

	private static bool AllowResume(Guid jobId)
	{
		if (s_pauseAllJobs)
		{
			return false;
		}
		if (s_pauseServerBusy && !ShouldRunJobWhenBusy(jobId))
		{
			return false;
		}
		if (s_pauseJobIds.Contains(jobId))
		{
			return false;
		}
		return true;
	}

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
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		database.SetDatabaseInformation(key, value);
	}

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
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		return database.GetDatabaseInformation(key);
	}
}
