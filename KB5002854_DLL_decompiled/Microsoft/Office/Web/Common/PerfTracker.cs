using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

namespace Microsoft.Office.Web.Common;

internal class PerfTracker : IDisposable
{
	private bool _disposed;

	private Timer _timer;

	private bool _perfCounterInitializationFailed;

	private Dictionary<string, PerfCounterLogEntry> _perfCounterLogEntries = new Dictionary<string, PerfCounterLogEntry>();

	public PerfTracker(int intervalSeconds)
	{
		int num = checked(intervalSeconds * 1000);
		_timer = new Timer(PerfTrackerTimerCallback, null, num, num);
	}

	private void NoteCounter(PerformanceCounter counter, string measure, float ceiling)
	{
		int num = 0;
		float num2 = counter.NextValue();
		num = ((!(num2 <= 0f)) ? ((!(num2 >= ceiling)) ? checked((int)(num2 / ceiling * 100f)) : 100) : 0);
		string message = $"{num2:00.####} / {ceiling:00.0}";
		CapacityLog.Note(measure, num, message);
	}

	private void PerfTrackerTimerCallback(object state)
	{
		List<string> list = new List<string>();
		lock (this)
		{
			foreach (PerfCounterLogEntry value in _perfCounterLogEntries.Values)
			{
				try
				{
					NoteCounter(value.PerfCounter, value.MeasurementName, value.Ceiling);
				}
				catch (Exception ex)
				{
					Log.TraceTag(17404225u, (LogCategory)385, Log.Level.Warning, "Failed to get {0} value in this process. [e: {1}]", value.MeasurementName, ex);
					if (value.RecreateAction != null)
					{
						list.Add(value.MeasurementName);
					}
				}
			}
		}
		foreach (string item in list)
		{
			PerfCounterLogEntry perfCounterLogEntry;
			lock (this)
			{
				perfCounterLogEntry = _perfCounterLogEntries[item];
				_perfCounterLogEntries.Remove(item);
			}
			perfCounterLogEntry.RecreateAction(perfCounterLogEntry.Measure, perfCounterLogEntry.Ceiling);
		}
	}

	public void TrackDisk(string measure, float ceiling)
	{
		if (!_perfCounterInitializationFailed)
		{
			CreateAndAddPerfCounter(measure, "_DiskTime", "PhysicalDisk", "% Disk Time", "_Total", ceiling, null);
			CreateAndAddPerfCounter(measure, "_DiskSecondsPerWrite", "PhysicalDisk", "Avg. Disk sec/Write", "_Total", ceiling, null);
			CreateAndAddPerfCounter(measure, "_DiskSecondsPerRead", "PhysicalDisk", "Avg. Disk sec/Read", "_Total", ceiling, null);
			TrackDiskInThisProcess(measure, ceiling);
		}
	}

	public void TrackMemory(string measure, float ceiling)
	{
		if (!_perfCounterInitializationFailed)
		{
			CreateAndAddPerfCounter(measure, "_Memory", "Memory", "% Committed bytes in use", "", ceiling, null);
			TrackMemoryInThisProcess(measure, ceiling);
		}
	}

	public void TrackCPU(string measure, float ceiling)
	{
		if (!_perfCounterInitializationFailed)
		{
			CreateAndAddPerfCounter(measure, "_CPU", "Processor", "% Processor Time", "_Total", ceiling, null);
			TrackCPUInThisProcess(measure, ceiling);
		}
	}

	private void CreateAndAddPerfCounter(string measure, string measurementNameTemp, string categoryName, string counterName, string instanceName, float ceiling, Action<string, float> recreateAction)
	{
		lock (this)
		{
			string text = measure + measurementNameTemp;
			foreach (string key in _perfCounterLogEntries.Keys)
			{
				if (key.EndsWith(measurementNameTemp) && key != text)
				{
					Log.TraceTag(17404226u, (LogCategory)385, Log.Level.Warning, "{0} with two different measures initiated for the same process.  New measure being ignored [old: {1} / {2:00.0} new {3} {4:00.0}]", measurementNameTemp, key, _perfCounterLogEntries[key].Ceiling, measure, ceiling);
					return;
				}
			}
			if (!_perfCounterLogEntries.ContainsKey(text))
			{
				try
				{
					PerfCounterLogEntry value = new PerfCounterLogEntry(measure, text, new PerformanceCounter(categoryName, counterName, instanceName), ceiling, recreateAction);
					value.PerfCounter.NextValue();
					_perfCounterLogEntries.Add(text, value);
					return;
				}
				catch (Exception ex)
				{
					Log.TraceTag(17404227u, (LogCategory)385, Log.Level.Warning, "Failed to initalize {0} performance counter [e: {1}]", text, ex);
					_perfCounterInitializationFailed = true;
					return;
				}
			}
		}
	}

	private void TrackMemoryInThisProcess(string measure, float ceiling)
	{
		if (!_perfCounterInitializationFailed)
		{
			CreateAndAddPerfCounter(measure, "_Memory_" + Process.GetCurrentProcess().ProcessName, "Process", "Working Set - Private", GetInstanceForCurrentProcess(), ceiling, TrackMemoryInThisProcess);
		}
	}

	private void TrackCPUInThisProcess(string measure, float ceiling)
	{
		if (!_perfCounterInitializationFailed)
		{
			CreateAndAddPerfCounter(measure, "_CPU_" + Process.GetCurrentProcess().ProcessName, "Process", "% Processor Time", GetInstanceForCurrentProcess(), ceiling, TrackCPUInThisProcess);
		}
	}

	private void TrackDiskInThisProcess(string measure, float ceiling)
	{
		if (!_perfCounterInitializationFailed)
		{
			CreateAndAddPerfCounter(measure, "_DiskWriteBytesPerSecond_" + Process.GetCurrentProcess().ProcessName, "Process", "IO Write Bytes/sec", GetInstanceForCurrentProcess(), ceiling, null);
			CreateAndAddPerfCounter(measure, "_DiskReadBytesPerSecond_" + Process.GetCurrentProcess().ProcessName, "Process", "IO Read Bytes/sec", GetInstanceForCurrentProcess(), ceiling, null);
		}
	}

	private string GetInstanceForCurrentProcess()
	{
		try
		{
			Process currentProcess = Process.GetCurrentProcess();
			string processName = Path.GetFileNameWithoutExtension(currentProcess.ProcessName);
			foreach (string item in from inst in new PerformanceCounterCategory("Process").GetInstanceNames()
				where inst.StartsWith(processName)
				select inst)
			{
				using PerformanceCounter performanceCounter = new PerformanceCounter("Process", "ID Process", item, readOnly: true);
				if (checked((int)performanceCounter.RawValue) == currentProcess.Id)
				{
					return item;
				}
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(17404228u, (LogCategory)385, Log.Level.Warning, "Failed to get instance for current process [e: {0}]", ex);
		}
		return string.Empty;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && _timer != null)
			{
				_timer.Dispose();
			}
			_disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
