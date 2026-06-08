using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal class AnalyticsJobBaseWrapper : IAnalyticsJobBaseWrapper
{
	private AnalyticsJobBase job;

	private IAnalyticsJobBaseWrapper mock;

	public DateTime ProvisionTime
	{
		get
		{
			if (!((SPPersistedObject)(object)job != (SPPersistedObject)null))
			{
				return mock.ProvisionTime;
			}
			return job.ProvisionTime;
		}
	}

	public DateTime LastRunCompletedStartTime
	{
		get
		{
			if (!((SPPersistedObject)(object)job != (SPPersistedObject)null))
			{
				return mock.LastRunCompletedStartTime;
			}
			return job.LastRunCompletedStartTime;
		}
	}

	public DateTime CurrentRunStartTime
	{
		get
		{
			if (!((SPPersistedObject)(object)job != (SPPersistedObject)null))
			{
				return mock.CurrentRunStartTime;
			}
			return job.CurrentRunStartTime;
		}
	}

	public DateTime NextScheduledRun
	{
		get
		{
			if (!((SPPersistedObject)(object)job != (SPPersistedObject)null))
			{
				return mock.NextScheduledRun;
			}
			return job.NextScheduledRun;
		}
		set
		{
			if (mock != null)
			{
				mock.NextScheduledRun = value;
			}
		}
	}

	public TimeSpan SchedulingInterval
	{
		get
		{
			if (!((SPPersistedObject)(object)job != (SPPersistedObject)null))
			{
				return mock.SchedulingInterval;
			}
			return job.SchedulingInterval;
		}
		set
		{
			if (mock != null)
			{
				mock.SchedulingInterval = value;
			}
		}
	}

	public TimeSpan SchedulingStartTime
	{
		get
		{
			if (!((SPPersistedObject)(object)job != (SPPersistedObject)null))
			{
				return mock.SchedulingStartTime;
			}
			return job.SchedulingStartTime;
		}
		set
		{
			if (mock != null)
			{
				mock.SchedulingStartTime = value;
			}
		}
	}

	public AnalyticsJobBaseWrapper(AnalyticsJobBase job)
	{
		this.job = job;
	}

	public AnalyticsJobBaseWrapper(IAnalyticsJobBaseWrapper mock)
	{
		this.mock = mock;
	}
}
