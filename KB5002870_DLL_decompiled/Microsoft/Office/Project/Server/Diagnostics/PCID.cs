namespace Microsoft.Office.Project.Server.Diagnostics;

internal sealed class PCID : PCIDBase
{
	private static PCID _MspsqsCurrentQueueDepth_Count;

	private static PCID _MspsqsAverageQueueDepth_Count;

	private static PCID _MspsqsActiveThread_Count;

	private static PCID _MspsqsNewJobsLastHour_Count;

	private static PCID _MspsqsSqlCallsPerHour;

	private static PCID _MspsqsPercentSqlRetries;

	private static PCID _MspsqsSqlCallsLastHour;

	private static PCID _MspsqsSqlRetriesLastHour;

	private static PCID _MspsqsSqlPercentRetriesLastHour;

	private static PCID _MspsqsJobsProcessedPerHour_Count;

	private static PCID _MspsqsJobsProcessedLastHour_Count;

	private static PCID _MspsqsJobsFailedLastHour_Count;

	private static PCID _MspsqsJobsRetriedLastHour_Count;

	private static PCID _MspsqsPercentJobsFailed;

	private static PCID _MspsqsPercentJobsRetried;

	private static PCID _MspsqsPercentJobsFailedLastHour;

	private static PCID _MspsqsPercentJobsRetriedLastHour;

	private static PCID _MspsqsAverageWaitTime;

	private static PCID _MspsqsAverageWaitTimeLastHour;

	private static PCID _MspsqsAverageProcessingTime;

	private static PCID _MspsqsAverageProcessingTimeLastHour;

	private static PCID _UserActivity_PSICallRate;

	private static PCID _SspJobExecuteRate;

	private static PCID _Winproj_PercentIncrementalSaveToFullSave;

	private static PCID _Winproj_AverageTimeTakenForOpen;

	private static PCID _Winproj_FullOpenCount_LastHour;

	private static PCID _Winproj_FullSaveCount_LastHour;

	private static PCID _Winproj_IncrementalOpenCount_LastHour;

	private static PCID _Winproj_IncrementalSaveCount_LastHour;

	private static PCID _Timesheets_Submitted_LastHour;

	private static PCID _PcsUsage_Workers_Loaded;

	private static PCID _PcsUsage_AvgMemory_UsedPerWorker;

	private static PCID _PcsUsage_AvgPeakMemory_UsedPerWorker;

	private static PCID _PcsUsage_PctMemory_UsedforWorkers;

	private static PCID _PcsUsage_PctPeakMemory_UsedforWorkers;

	private static PCID _PcsUsage_NumberOf_UserInactivityReached;

	private static PCID _PcsUsage_NumberOf_UserInactivityRecoveries;

	private static PCID _MspsqsJobTriggers_Count;

	private static PCID _MspsqsQueueRunningThreads_Count;

	private static PCID _MspsqsThreadsFinishedLastTenMinutes_Count;

	public static PCID MspsqsCurrentQueueDepth_Count
	{
		get
		{
			if (_MspsqsCurrentQueueDepth_Count == null)
			{
				_MspsqsCurrentQueueDepth_Count = new PCID(1893539724u);
			}
			return _MspsqsCurrentQueueDepth_Count;
		}
	}

	public static PCID MspsqsAverageQueueDepth_Count
	{
		get
		{
			if (_MspsqsAverageQueueDepth_Count == null)
			{
				_MspsqsAverageQueueDepth_Count = new PCID(1340070589u);
			}
			return _MspsqsAverageQueueDepth_Count;
		}
	}

	public static PCID MspsqsActiveThread_Count
	{
		get
		{
			if (_MspsqsActiveThread_Count == null)
			{
				_MspsqsActiveThread_Count = new PCID(2124201971u);
			}
			return _MspsqsActiveThread_Count;
		}
	}

	public static PCID MspsqsNewJobsLastHour_Count
	{
		get
		{
			if (_MspsqsNewJobsLastHour_Count == null)
			{
				_MspsqsNewJobsLastHour_Count = new PCID(128879855u);
			}
			return _MspsqsNewJobsLastHour_Count;
		}
	}

	public static PCID MspsqsSqlCallsPerHour
	{
		get
		{
			if (_MspsqsSqlCallsPerHour == null)
			{
				_MspsqsSqlCallsPerHour = new PCID(576812627u);
			}
			return _MspsqsSqlCallsPerHour;
		}
	}

	public static PCID MspsqsPercentSqlRetries
	{
		get
		{
			if (_MspsqsPercentSqlRetries == null)
			{
				_MspsqsPercentSqlRetries = new PCID(345450114u);
			}
			return _MspsqsPercentSqlRetries;
		}
	}

	public static PCID MspsqsSqlCallsLastHour
	{
		get
		{
			if (_MspsqsSqlCallsLastHour == null)
			{
				_MspsqsSqlCallsLastHour = new PCID(721843031u);
			}
			return _MspsqsSqlCallsLastHour;
		}
	}

	public static PCID MspsqsSqlRetriesLastHour
	{
		get
		{
			if (_MspsqsSqlRetriesLastHour == null)
			{
				_MspsqsSqlRetriesLastHour = new PCID(1819065958u);
			}
			return _MspsqsSqlRetriesLastHour;
		}
	}

	public static PCID MspsqsSqlPercentRetriesLastHour
	{
		get
		{
			if (_MspsqsSqlPercentRetriesLastHour == null)
			{
				_MspsqsSqlPercentRetriesLastHour = new PCID(2038496219u);
			}
			return _MspsqsSqlPercentRetriesLastHour;
		}
	}

	public static PCID MspsqsJobsProcessedPerHour_Count
	{
		get
		{
			if (_MspsqsJobsProcessedPerHour_Count == null)
			{
				_MspsqsJobsProcessedPerHour_Count = new PCID(1521056942u);
			}
			return _MspsqsJobsProcessedPerHour_Count;
		}
	}

	public static PCID MspsqsJobsProcessedLastHour_Count
	{
		get
		{
			if (_MspsqsJobsProcessedLastHour_Count == null)
			{
				_MspsqsJobsProcessedLastHour_Count = new PCID(2075236870u);
			}
			return _MspsqsJobsProcessedLastHour_Count;
		}
	}

	public static PCID MspsqsJobsFailedLastHour_Count
	{
		get
		{
			if (_MspsqsJobsFailedLastHour_Count == null)
			{
				_MspsqsJobsFailedLastHour_Count = new PCID(1371296062u);
			}
			return _MspsqsJobsFailedLastHour_Count;
		}
	}

	public static PCID MspsqsJobsRetriedLastHour_Count
	{
		get
		{
			if (_MspsqsJobsRetriedLastHour_Count == null)
			{
				_MspsqsJobsRetriedLastHour_Count = new PCID(1084605881u);
			}
			return _MspsqsJobsRetriedLastHour_Count;
		}
	}

	public static PCID MspsqsPercentJobsFailed
	{
		get
		{
			if (_MspsqsPercentJobsFailed == null)
			{
				_MspsqsPercentJobsFailed = new PCID(656945185u);
			}
			return _MspsqsPercentJobsFailed;
		}
	}

	public static PCID MspsqsPercentJobsRetried
	{
		get
		{
			if (_MspsqsPercentJobsRetried == null)
			{
				_MspsqsPercentJobsRetried = new PCID(1470303788u);
			}
			return _MspsqsPercentJobsRetried;
		}
	}

	public static PCID MspsqsPercentJobsFailedLastHour
	{
		get
		{
			if (_MspsqsPercentJobsFailedLastHour == null)
			{
				_MspsqsPercentJobsFailedLastHour = new PCID(1068385142u);
			}
			return _MspsqsPercentJobsFailedLastHour;
		}
	}

	public static PCID MspsqsPercentJobsRetriedLastHour
	{
		get
		{
			if (_MspsqsPercentJobsRetriedLastHour == null)
			{
				_MspsqsPercentJobsRetriedLastHour = new PCID(1142572500u);
			}
			return _MspsqsPercentJobsRetriedLastHour;
		}
	}

	public static PCID MspsqsAverageWaitTime
	{
		get
		{
			if (_MspsqsAverageWaitTime == null)
			{
				_MspsqsAverageWaitTime = new PCID(1821497825u);
			}
			return _MspsqsAverageWaitTime;
		}
	}

	public static PCID MspsqsAverageWaitTimeLastHour
	{
		get
		{
			if (_MspsqsAverageWaitTimeLastHour == null)
			{
				_MspsqsAverageWaitTimeLastHour = new PCID(1831852080u);
			}
			return _MspsqsAverageWaitTimeLastHour;
		}
	}

	public static PCID MspsqsAverageProcessingTime
	{
		get
		{
			if (_MspsqsAverageProcessingTime == null)
			{
				_MspsqsAverageProcessingTime = new PCID(759722383u);
			}
			return _MspsqsAverageProcessingTime;
		}
	}

	public static PCID MspsqsAverageProcessingTimeLastHour
	{
		get
		{
			if (_MspsqsAverageProcessingTimeLastHour == null)
			{
				_MspsqsAverageProcessingTimeLastHour = new PCID(1288218013u);
			}
			return _MspsqsAverageProcessingTimeLastHour;
		}
	}

	public static PCID UserActivity_PSICallRate
	{
		get
		{
			if (_UserActivity_PSICallRate == null)
			{
				_UserActivity_PSICallRate = new PCID(7302632u);
			}
			return _UserActivity_PSICallRate;
		}
	}

	public static PCID SspJobExecuteRate
	{
		get
		{
			if (_SspJobExecuteRate == null)
			{
				_SspJobExecuteRate = new PCID(1167288682u);
			}
			return _SspJobExecuteRate;
		}
	}

	public static PCID Winproj_PercentIncrementalSaveToFullSave
	{
		get
		{
			if (_Winproj_PercentIncrementalSaveToFullSave == null)
			{
				_Winproj_PercentIncrementalSaveToFullSave = new PCID(172017705u);
			}
			return _Winproj_PercentIncrementalSaveToFullSave;
		}
	}

	public static PCID Winproj_AverageTimeTakenForOpen
	{
		get
		{
			if (_Winproj_AverageTimeTakenForOpen == null)
			{
				_Winproj_AverageTimeTakenForOpen = new PCID(1411007633u);
			}
			return _Winproj_AverageTimeTakenForOpen;
		}
	}

	public static PCID Winproj_FullOpenCount_LastHour
	{
		get
		{
			if (_Winproj_FullOpenCount_LastHour == null)
			{
				_Winproj_FullOpenCount_LastHour = new PCID(211357167u);
			}
			return _Winproj_FullOpenCount_LastHour;
		}
	}

	public static PCID Winproj_FullSaveCount_LastHour
	{
		get
		{
			if (_Winproj_FullSaveCount_LastHour == null)
			{
				_Winproj_FullSaveCount_LastHour = new PCID(622228224u);
			}
			return _Winproj_FullSaveCount_LastHour;
		}
	}

	public static PCID Winproj_IncrementalOpenCount_LastHour
	{
		get
		{
			if (_Winproj_IncrementalOpenCount_LastHour == null)
			{
				_Winproj_IncrementalOpenCount_LastHour = new PCID(182910104u);
			}
			return _Winproj_IncrementalOpenCount_LastHour;
		}
	}

	public static PCID Winproj_IncrementalSaveCount_LastHour
	{
		get
		{
			if (_Winproj_IncrementalSaveCount_LastHour == null)
			{
				_Winproj_IncrementalSaveCount_LastHour = new PCID(594117511u);
			}
			return _Winproj_IncrementalSaveCount_LastHour;
		}
	}

	public static PCID Timesheets_Submitted_LastHour
	{
		get
		{
			if (_Timesheets_Submitted_LastHour == null)
			{
				_Timesheets_Submitted_LastHour = new PCID(111449965u);
			}
			return _Timesheets_Submitted_LastHour;
		}
	}

	public static PCID PcsUsage_Workers_Loaded
	{
		get
		{
			if (_PcsUsage_Workers_Loaded == null)
			{
				_PcsUsage_Workers_Loaded = new PCID(1998816563u);
			}
			return _PcsUsage_Workers_Loaded;
		}
	}

	public static PCID PcsUsage_AvgMemory_UsedPerWorker
	{
		get
		{
			if (_PcsUsage_AvgMemory_UsedPerWorker == null)
			{
				_PcsUsage_AvgMemory_UsedPerWorker = new PCID(1990156265u);
			}
			return _PcsUsage_AvgMemory_UsedPerWorker;
		}
	}

	public static PCID PcsUsage_AvgPeakMemory_UsedPerWorker
	{
		get
		{
			if (_PcsUsage_AvgPeakMemory_UsedPerWorker == null)
			{
				_PcsUsage_AvgPeakMemory_UsedPerWorker = new PCID(2009118130u);
			}
			return _PcsUsage_AvgPeakMemory_UsedPerWorker;
		}
	}

	public static PCID PcsUsage_PctMemory_UsedforWorkers
	{
		get
		{
			if (_PcsUsage_PctMemory_UsedforWorkers == null)
			{
				_PcsUsage_PctMemory_UsedforWorkers = new PCID(1853845717u);
			}
			return _PcsUsage_PctMemory_UsedforWorkers;
		}
	}

	public static PCID PcsUsage_PctPeakMemory_UsedforWorkers
	{
		get
		{
			if (_PcsUsage_PctPeakMemory_UsedforWorkers == null)
			{
				_PcsUsage_PctPeakMemory_UsedforWorkers = new PCID(247969643u);
			}
			return _PcsUsage_PctPeakMemory_UsedforWorkers;
		}
	}

	public static PCID PcsUsage_NumberOf_UserInactivityReached
	{
		get
		{
			if (_PcsUsage_NumberOf_UserInactivityReached == null)
			{
				_PcsUsage_NumberOf_UserInactivityReached = new PCID(2048833672u);
			}
			return _PcsUsage_NumberOf_UserInactivityReached;
		}
	}

	public static PCID PcsUsage_NumberOf_UserInactivityRecoveries
	{
		get
		{
			if (_PcsUsage_NumberOf_UserInactivityRecoveries == null)
			{
				_PcsUsage_NumberOf_UserInactivityRecoveries = new PCID(1754370133u);
			}
			return _PcsUsage_NumberOf_UserInactivityRecoveries;
		}
	}

	public static PCID MspsqsJobTriggers_Count
	{
		get
		{
			if (_MspsqsJobTriggers_Count == null)
			{
				_MspsqsJobTriggers_Count = new PCID(810621594u);
			}
			return _MspsqsJobTriggers_Count;
		}
	}

	public static PCID MspsqsQueueRunningThreads_Count
	{
		get
		{
			if (_MspsqsQueueRunningThreads_Count == null)
			{
				_MspsqsQueueRunningThreads_Count = new PCID(527982971u);
			}
			return _MspsqsQueueRunningThreads_Count;
		}
	}

	public static PCID MspsqsThreadsFinishedLastTenMinutes_Count
	{
		get
		{
			if (_MspsqsThreadsFinishedLastTenMinutes_Count == null)
			{
				_MspsqsThreadsFinishedLastTenMinutes_Count = new PCID(858167397u);
			}
			return _MspsqsThreadsFinishedLastTenMinutes_Count;
		}
	}

	private PCID(uint value)
		: base(value)
	{
	}
}
