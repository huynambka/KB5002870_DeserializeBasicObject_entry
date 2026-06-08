using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Perfmon;

internal class SecondsCountWindow : ICountWindow
{
	internal const int OneMinute = 60;

	private int _periodLength;

	private int[] _countWindow;

	private DateTime _lastUpdated;

	private int _second;

	private int _lastPeriodCount;

	public int LastPeriodCount
	{
		get
		{
			Update(0);
			return _lastPeriodCount;
		}
	}

	internal SecondsCountWindow()
		: this(60)
	{
	}

	internal SecondsCountWindow(int periodLength)
	{
		DateTime utcNow = DateTime.UtcNow;
		_periodLength = periodLength;
		_second = utcNow.Second % _periodLength;
		_countWindow = new int[_periodLength];
		for (int i = 0; i < _periodLength; i++)
		{
			_countWindow[i] = 0;
		}
		_lastUpdated = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, utcNow.Minute, utcNow.Second);
	}

	public void Update(int itemCount)
	{
		DateTime utcNow = DateTime.UtcNow;
		utcNow = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, utcNow.Minute, utcNow.Second);
		TimeSpan timeSpan = utcNow - _lastUpdated;
		if (timeSpan.Seconds > 0)
		{
			int num = timeSpan.Seconds % _periodLength;
			if (num == 0)
			{
				num = _periodLength;
			}
			for (int i = 0; i < num; i++)
			{
				_second = (_second + 1) % _periodLength;
				_lastPeriodCount -= _countWindow[_second];
				_countWindow[_second] = 0;
			}
		}
		_countWindow[_second] += itemCount;
		_lastPeriodCount += itemCount;
		_lastUpdated = utcNow;
	}
}
