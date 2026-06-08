using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Office.Web.Common;

internal class CapacityHelper : IDisposable
{
	private bool _disposed;

	private int _intervalMS;

	private Timer _timer;

	private ConcurrentDictionary<string, CapacityEntry> _entries = new ConcurrentDictionary<string, CapacityEntry>();

	public CapacityHelper(int intervalSeconds)
	{
		_intervalMS = checked(intervalSeconds * 1000);
	}

	private void EnsureTimer()
	{
		if (_timer != null)
		{
			return;
		}
		lock (this)
		{
			if (_timer == null)
			{
				_timer = new Timer(TimerCallback, null, _intervalMS, _intervalMS);
			}
		}
	}

	private void TimerCallback(object state)
	{
		KeyValuePair<string, CapacityEntry>[] array = _entries.ToArray();
		_entries.Clear();
		if (array == null || array.Length < 1)
		{
			Log.TraceTag(4585412u, (LogCategory)385, Log.Level.Verbose, "CapacityHelper.TimerCallback : no entries found");
			return;
		}
		KeyValuePair<string, CapacityEntry>[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			KeyValuePair<string, CapacityEntry> keyValuePair = array2[i];
			Log.TraceTag(4585413u, (LogCategory)385, Log.Level.Info, "Capacity Trace <{0}> at [{1}%] | {2}]", keyValuePair.Key, keyValuePair.Value.PercentFull, keyValuePair.Value.Message);
		}
	}

	internal void Note(string capacityMeasure, int percentFull, string message)
	{
		Log.TraceTag(4585414u, (LogCategory)385, Log.Level.Verbose, "CapacityLog.Note [capacityMeasure: {0}, value: {1}, message: {2}]", capacityMeasure, percentFull, message);
		if (_timer == null)
		{
			EnsureTimer();
		}
		if (percentFull < 0)
		{
			Log.TraceTag(4585415u, (LogCategory)385, Log.Level.Info, "PercentFull too low [capacityMeasure: {0}, value: {1}, message: {2}]", capacityMeasure, percentFull, message);
			percentFull = 0;
		}
		if (percentFull > 100)
		{
			Log.TraceTag(4585416u, (LogCategory)385, Log.Level.Info, "PercentFull too high [capacityMeasure: {0}, value: {1}, message: {2}]", capacityMeasure, percentFull, message);
			percentFull = 100;
		}
		if (_entries.TryGetValue(capacityMeasure, out var value) && value.PercentFull >= percentFull)
		{
			return;
		}
		CapacityEntry capacityEntry = new CapacityEntry(percentFull, message);
		int num;
		for (num = 4; num > 0; num = checked(num - 1))
		{
			if (_entries.TryGetValue(capacityMeasure, out value))
			{
				if (percentFull < value.PercentFull || _entries.TryUpdate(capacityMeasure, capacityEntry, value))
				{
					break;
				}
			}
			else if (_entries.TryAdd(capacityMeasure, capacityEntry))
			{
				break;
			}
		}
		if (num < 0)
		{
			Log.TraceTag(4585417u, (LogCategory)385, Log.Level.Info, "Failed to add entry for capacity log [capacityMeasure: {0}]", capacityMeasure);
		}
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
