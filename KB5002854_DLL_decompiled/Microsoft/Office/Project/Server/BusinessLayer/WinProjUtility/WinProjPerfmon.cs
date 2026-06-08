using System;
using Microsoft.Office.Project.Server.BusinessLayer.Perfmon;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class WinProjPerfmon
{
	private static WinProjPerfmon _instance = new WinProjPerfmon();

	private PSError _error = new PSError();

	private int _incrementalProjectSaveCount;

	private int _fullProjectSaveCount;

	private int _incrementalProjectOpenCount;

	private int _fullProjectOpenCount;

	private PerfmonTimerCountWindow _perfmonTimerCountWindow;

	private long _projectOpenTime;

	private object _lockObj;

	internal static WinProjPerfmon GetInstance()
	{
		return _instance;
	}

	private WinProjPerfmon()
	{
		_lockObj = new object();
		_perfmonTimerCountWindow = new PerfmonTimerCountWindow(new PCID[4]
		{
			PCID.Winproj_FullOpenCount_LastHour,
			PCID.Winproj_FullSaveCount_LastHour,
			PCID.Winproj_IncrementalOpenCount_LastHour,
			PCID.Winproj_IncrementalSaveCount_LastHour
		});
	}

	internal void ProjectSaved(bool isFullSave)
	{
		lock (_lockObj)
		{
			try
			{
				if (isFullSave)
				{
					_fullProjectSaveCount++;
					_perfmonTimerCountWindow.UpdateValue(PCID.Winproj_FullSaveCount_LastHour, 1);
				}
				else
				{
					_incrementalProjectSaveCount++;
					_perfmonTimerCountWindow.UpdateValue(PCID.Winproj_IncrementalSaveCount_LastHour, 1);
				}
				if (0 < _incrementalProjectSaveCount + _fullProjectSaveCount)
				{
					ULS.PerfmonSet(PCID.Winproj_PercentIncrementalSaveToFullSave, (long)((double)_incrementalProjectSaveCount / (double)(_incrementalProjectSaveCount + _fullProjectSaveCount) * 100.0));
				}
			}
			catch (Exception ex)
			{
				_error.SendTraceTag(947544949u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Setting perfmon counters failed with error {0}", ex);
			}
		}
	}

	internal void ProjectOpenCompleted(long millis)
	{
		lock (_lockObj)
		{
			try
			{
				_projectOpenTime += millis / 1000;
				if (0 < _incrementalProjectOpenCount + _fullProjectOpenCount)
				{
					ULS.PerfmonSet(PCID.Winproj_AverageTimeTakenForOpen, (long)((double)_projectOpenTime / (double)(_incrementalProjectOpenCount + _fullProjectOpenCount)));
				}
			}
			catch (Exception ex)
			{
				_error.SendTraceTag(947544950u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Setting perfmon counters failed with error {0}", ex);
			}
		}
	}

	internal void AddProjectOpenTime(long millis)
	{
		lock (_lockObj)
		{
			_projectOpenTime += millis / 1000;
		}
	}

	internal void ProjectOpened(bool isFullOpen)
	{
		lock (_lockObj)
		{
			try
			{
				if (isFullOpen)
				{
					_fullProjectOpenCount++;
					_perfmonTimerCountWindow.UpdateValue(PCID.Winproj_FullOpenCount_LastHour, 1);
				}
				else
				{
					_incrementalProjectOpenCount++;
					_perfmonTimerCountWindow.UpdateValue(PCID.Winproj_IncrementalOpenCount_LastHour, 1);
				}
			}
			catch (Exception ex)
			{
				_error.SendTraceTag(947544951u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Setting perfmon counters failed with error {0}", ex);
			}
		}
	}
}
