using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Utility;

internal class TimephasedIntervals : IEnumerable<TimephasedInterval>, IEnumerable
{
	private class TimephasedIntervalEnumerator : IEnumerator<TimephasedInterval>, IDisposable, IEnumerator
	{
		private DateTime _start;

		private DateTime _end;

		private TimeScaleClass.TimeScale _timescale;

		private DayOfWeek _weekStartsOn;

		private TimephasedInterval _currentInterval;

		private int intervalIndex;

		private bool disposedValue;

		public TimephasedInterval Current => _currentInterval;

		object IEnumerator.Current => Current;

		internal TimephasedIntervalEnumerator(DateTime start, DateTime end, TimeScaleClass.TimeScale timescale, DayOfWeek firstDayOfWeek)
		{
			_start = start.Date;
			_end = end;
			_timescale = timescale;
			_weekStartsOn = firstDayOfWeek;
		}

		public bool MoveNext()
		{
			DateTime dateTime = ((_currentInterval != null) ? _currentInterval.IntervalEnd : _start);
			if (dateTime >= _end)
			{
				return false;
			}
			DateTime dateTime2 = TimePhasedUtility.GetEndDateBasedOnStartDateAndTimeScale(dateTime, (short)_timescale, (int)_weekStartsOn);
			if (dateTime2 > _end)
			{
				dateTime2 = _end;
			}
			_currentInterval = new TimephasedInterval
			{
				IntervalName = "Interval" + intervalIndex++,
				IntervalStart = dateTime,
				IntervalEnd = dateTime2
			};
			return true;
		}

		public void Reset()
		{
			_currentInterval = null;
			intervalIndex = 0;
		}

		protected virtual void Dispose(bool disposing)
		{
			if (!disposedValue)
			{
				if (disposing)
				{
					_currentInterval = null;
				}
				disposedValue = true;
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
		}
	}

	private DateTime _start;

	private DateTime _end;

	private TimeScaleClass.TimeScale _timescale;

	private DayOfWeek _weekStartsOn;

	private Lazy<List<TimephasedInterval>> _cachedList;

	public static readonly TimephasedIntervals Default = new TimephasedIntervals(DateTime.MaxValue, DateTime.MinValue, TimeScaleClass.TimeScale.Days, DayOfWeek.Sunday);

	public int Count => _cachedList.Value.Count;

	internal TimephasedIntervals(DateTime start, DateTime end, TimeScaleClass.TimeScale timescale, DayOfWeek firstDayOfWeek)
	{
		_start = start.Date;
		_end = end;
		_timescale = timescale;
		_weekStartsOn = firstDayOfWeek;
		Func<List<TimephasedInterval>> valueFactory = () => this.ToList();
		_cachedList = new Lazy<List<TimephasedInterval>>(valueFactory);
	}

	public IEnumerator<TimephasedInterval> GetEnumerator()
	{
		if (!_cachedList.IsValueCreated)
		{
			return new TimephasedIntervalEnumerator(_start, _end, _timescale, _weekStartsOn);
		}
		return _cachedList.Value.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
