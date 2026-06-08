using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;

namespace Microsoft.Office.Project.Server.BusinessLayer.Perfmon;

internal class PerfmonTimerCountWindow
{
	internal const int OneHour = 60;

	internal const int OneMinute = 1;

	private PSError _error = new PSError();

	private object _lock;

	private Dictionary<PCID, CountWindow> _counterWindowsMap;

	internal PerfmonTimerCountWindow(PCID[] perfmonCounters)
		: this(perfmonCounters, 60)
	{
	}

	internal PerfmonTimerCountWindow(PCID[] perfmonCounters, int countWindowPeriodMinutes)
	{
		_lock = new object();
		_counterWindowsMap = new Dictionary<PCID, CountWindow>();
		if (perfmonCounters != null && 0 < perfmonCounters.Length)
		{
			_counterWindowsMap = new Dictionary<PCID, CountWindow>(perfmonCounters.Length);
			foreach (PCID key in perfmonCounters)
			{
				CountWindow value = new CountWindow(countWindowPeriodMinutes);
				_counterWindowsMap[key] = value;
			}
		}
	}

	internal void UpdateValue(PCID perfmonCounter, int itemCount)
	{
		try
		{
			lock (_lock)
			{
				if (_counterWindowsMap.ContainsKey(perfmonCounter))
				{
					_counterWindowsMap[perfmonCounter].Update(itemCount);
				}
			}
		}
		catch (Exception ex)
		{
			_error.SendTraceTag(6129869u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Incrementing perfmon counter {0} failed with error {1}", perfmonCounter, ex);
		}
	}

	internal void UpdateCounters()
	{
		try
		{
			lock (_lock)
			{
				foreach (KeyValuePair<PCID, CountWindow> item in _counterWindowsMap)
				{
					ULS.PerfmonSet(item.Key, item.Value.LastPeriodCount);
				}
			}
		}
		catch (Exception ex)
		{
			_error.SendTraceTag(1635087734u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Setting perfmon counters failed with error {0}", ex);
		}
	}
}
