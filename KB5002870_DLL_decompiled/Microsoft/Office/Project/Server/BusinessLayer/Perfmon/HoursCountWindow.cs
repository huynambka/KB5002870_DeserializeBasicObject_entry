using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Perfmon;

internal class HoursCountWindow : ICountWindow
{
	internal const int OneDay = 24;

	private int _periodLength;

	private int[] _countWindow;

	private DateTime _lastUpdated;

	private int _hour;

	private int _lastPeriodCount;

	public int LastPeriodCount
	{
		get
		{
			Update(0);
			return _lastPeriodCount;
		}
	}

	internal HoursCountWindow()
		: this(24)
	{
	}

	internal HoursCountWindow(int periodLength)
	{
		DateTime utcNow = DateTime.UtcNow;
		_periodLength = periodLength;
		_hour = utcNow.Hour % _periodLength;
		_countWindow = new int[_periodLength];
		for (int i = 0; i < _periodLength; i++)
		{
			_countWindow[i] = 0;
		}
		_lastUpdated = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, 0, 0);
	}

	public void Update(int itemCount)
	{
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, 0, 0);
		TimeSpan timeSpan = dateTime - _lastUpdated;
		if (timeSpan.Hours > 0)
		{
			int num = timeSpan.Hours % _periodLength;
			if (num == 0)
			{
				num = _periodLength;
			}
			for (int i = 0; i < num; i++)
			{
				_hour = (_hour + 1) % _periodLength;
				_lastPeriodCount -= _countWindow[_hour];
				_countWindow[_hour] = 0;
			}
		}
		_countWindow[_hour] += itemCount;
		_lastPeriodCount += itemCount;
		_lastUpdated = dateTime;
	}
}
