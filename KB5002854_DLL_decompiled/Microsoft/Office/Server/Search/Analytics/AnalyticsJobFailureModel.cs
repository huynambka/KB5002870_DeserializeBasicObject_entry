using System;

namespace Microsoft.Office.Server.Search.Analytics;

internal class AnalyticsJobFailureModel
{
	private readonly JobScheduler scheduler;

	private TimeSpan _onFailedBackoff = new TimeSpan(2, 0, 0);

	private TimeSpan _afterClearBackoff = new TimeSpan(0, 1, 0);

	private int retriesBeforeClearCache = 3;

	private TimeSpan _onHardDepFailedBackoff = new TimeSpan(0, -5, 0);

	internal TimeSpan OnFailedBackoff
	{
		get
		{
			return _onFailedBackoff;
		}
		set
		{
			_onFailedBackoff = value;
		}
	}

	internal virtual DateTime NextStartTimeAfterFailure => scheduler.CurrentTime.Add(OnFailedBackoff);

	internal TimeSpan AfterClearBackoff
	{
		get
		{
			return _afterClearBackoff;
		}
		set
		{
			_afterClearBackoff = value;
		}
	}

	internal virtual DateTime NextStartTimeAfterClear => scheduler.CurrentTime.Add(AfterClearBackoff);

	internal virtual int RetriesBeforeClearCache
	{
		get
		{
			return retriesBeforeClearCache;
		}
		set
		{
			retriesBeforeClearCache = value;
		}
	}

	internal TimeSpan OnFailedHardDepBackoff
	{
		get
		{
			return _onHardDepFailedBackoff;
		}
		set
		{
			_onHardDepFailedBackoff = value;
		}
	}

	internal virtual DateTime NextStartTimeAfterHardDependencyFailure => scheduler.CurrentTime.Add(OnFailedHardDepBackoff);

	public AnalyticsJobFailureModel(JobScheduler scheduler)
	{
		this.scheduler = scheduler;
	}
}
