using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Perfmon;

internal class CountWindow : ICountWindow
{
	internal const int OneHour = 60;

	private int _periodLength;

	private int[] _countWindow;

	private DateTime _lastUpdated;

	private int _minute;

	private int _lastPeriodCount;

	public int LastPeriodCount
	{
		get
		{
			Update(0);
			return _lastPeriodCount;
		}
	}

	internal CountWindow()
		: this(60)
	{
	}

	internal CountWindow(int periodLength)
	{
		DateTime utcNow = DateTime.UtcNow;
		_periodLength = periodLength;
		_minute = utcNow.Minute % _periodLength;
		_countWindow = new int[_periodLength];
		for (int i = 0; i < _periodLength; i++)
		{
			_countWindow[i] = 0;
		}
		_lastUpdated = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, utcNow.Minute, 0);
	}

	public void Update(int itemCount)
	{
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, utcNow.Minute, 0);
		TimeSpan timeSpan = dateTime - _lastUpdated;
		if (timeSpan.Minutes > 0)
		{
			int num = timeSpan.Minutes % _periodLength;
			if (num == 0)
			{
				num = _periodLength;
			}
			for (int i = 0; i < num; i++)
			{
				_minute = (_minute + 1) % _periodLength;
				_lastPeriodCount -= _countWindow[_minute];
				_countWindow[_minute] = 0;
			}
		}
		_countWindow[_minute] += itemCount;
		_lastPeriodCount += itemCount;
		_lastUpdated = dateTime;
	}
}
