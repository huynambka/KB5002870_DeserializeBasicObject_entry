using System;

namespace Microsoft.Office.Server.Search.Analytics;

internal class JobScheduler
{
	private readonly IAnalyticsJobBaseWrapper job;

	private DateTime currentTime = DateTime.MinValue;

	internal DateTime CurrentTime
	{
		get
		{
			if (currentTime != DateTime.MinValue)
			{
				return currentTime;
			}
			return DateTime.Now;
		}
		set
		{
			currentTime = value;
		}
	}

	internal virtual DateTime NextStartTime
	{
		get
		{
			DateTime dateTime = CurrentTime;
			if (NeverScheduledRun || job.LastRunCompletedStartTime.Ticks == 0)
			{
				return dateTime.AddMinutes(30.0);
			}
			DateTime intervalStartTime = GetIntervalStartTime(job.LastRunCompletedStartTime);
			TimeSpan timeSpan = dateTime - intervalStartTime;
			if (timeSpan > job.SchedulingInterval)
			{
				return dateTime;
			}
			return GetNextIntervalStartTime(dateTime);
		}
	}

	private int SkewInMinutes => (int)job.SchedulingStartTime.TotalMinutes;

	internal virtual bool TimeToStart => job.NextScheduledRun <= CurrentTime;

	internal virtual bool IsRunning => job.CurrentRunStartTime != DateTime.MinValue;

	internal virtual bool NeverScheduledRun => job.NextScheduledRun.Ticks == 0;

	public JobScheduler(AnalyticsJobBase job)
		: this(new AnalyticsJobBaseWrapper(job))
	{
	}

	public JobScheduler(IAnalyticsJobBaseWrapper job)
	{
		this.job = job;
	}

	internal DateTime GetIntervalStartTime(DateTime t)
	{
		if (t.Ticks == 0)
		{
			return t;
		}
		return GetNextIntervalStartTime(t) - job.SchedulingInterval;
	}

	internal DateTime GetNextIntervalStartTime(DateTime current)
	{
		int num = (int)job.SchedulingInterval.TotalMinutes;
		if (num == 0)
		{
			return current;
		}
		int num2 = SkewInMinutes % num;
		int num3 = (int)current.TimeOfDay.TotalMinutes;
		int num4 = (num3 - num2 + num) / num;
		int minutes = num2 + num4 * num;
		return current.Date.Add(new TimeSpan(0, minutes, 0));
	}
}
