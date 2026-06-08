using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("66A59C0B-31C7-42FF-B2D4-B62D935BBCF4")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPContentDatabaseJobDefinition : SPPausableJobDefinition
{
	[Persisted]
	private long m_fetchlimit = 100L;

	[Persisted]
	private int m_jobruntime = 2;

	[Persisted]
	private int m_dailyScheduleLimitInHours;

	protected bool ReachedDailyScheduleHourLimit
	{
		get
		{
			bool result = false;
			TimeSpan timeSpan = DateTime.UtcNow - base.RunNowTime;
			if (DailyScheduleLimitInHours > 0 && base.Schedule is SPDailySchedule && timeSpan.TotalHours < 24.0)
			{
				SPDailySchedule sPDailySchedule = base.Schedule as SPDailySchedule;
				int beginHour = sPDailySchedule.BeginHour;
				int hour = DateTime.Now.Hour;
				int num = hour - beginHour;
				if (num < 0)
				{
					num += 24;
				}
				if (num >= DailyScheduleLimitInHours)
				{
					result = true;
				}
			}
			return result;
		}
	}

	public long FetchLimit
	{
		get
		{
			return m_fetchlimit;
		}
		set
		{
			m_fetchlimit = value;
		}
	}

	public int JobRunTime
	{
		get
		{
			return m_jobruntime;
		}
		set
		{
			m_jobruntime = value;
		}
	}

	public int DailyScheduleLimitInHours
	{
		get
		{
			return m_dailyScheduleLimitInHours;
		}
		set
		{
			if (value < 0 || value >= 24)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_dailyScheduleLimitInHours = value;
		}
	}

	protected SPContentDatabaseJobDefinition()
	{
	}

	protected SPContentDatabaseJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, null, SPJobLockType.ContentDatabase)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ContentDatabaseJob", TaggingUtilities.ReserveTag(7222922u), TaggingUtilities.ReserveTag(7222923u), TaggingUtilities.ReserveTag(7222924u), SPLogType.Diagnostic);
		try
		{
			if (jobState == null)
			{
				string message = $"JobState for ContentDatabaseJob {Name} was null";
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("Name", Name);
				dictionary.Add("ContentDBId", null);
				Dictionary<string, object> properties = dictionary;
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222925u), message, properties);
				throw new ArgumentNullException("jobState");
			}
			SPContentDatabase sPContentDatabase = base.Farm.GetObject(jobState.TargetInstanceId) as SPContentDatabase;
			if (sPContentDatabase == null)
			{
				string message2 = $"Instance {jobState.TargetInstanceId} of SPContentDatabase for ContentDatabaseJob {Name} was null";
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.Add("Name", Name);
				dictionary2.Add("ContentDBId", jobState.TargetInstanceId);
				Dictionary<string, object> properties2 = dictionary2;
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222926u), message2, properties2);
			}
			else if (ReachedDailyScheduleHourLimit)
			{
				ULS.SendTraceTag(5002206u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} for [{1}]: skip executing content database job because reached daily hour limit.", Name, sPContentDatabase);
				string message3 = $"{Name} for [{jobState.TargetInstanceId}]: skip executing content database job because reached daily hour limit.";
				Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
				dictionary3.Add("Name", Name);
				dictionary3.Add("ContentDBId", jobState.TargetInstanceId);
				Dictionary<string, object> properties3 = dictionary3;
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222927u), message3, properties3);
			}
			else
			{
				Execute(sPContentDatabase, jobState);
				Dictionary<string, object> dictionary4 = new Dictionary<string, object>();
				dictionary4.Add("Name", Name);
				dictionary4.Add("ContentDBId", jobState.TargetInstanceId);
				Dictionary<string, object> properties4 = dictionary4;
				sPReliabilityMonitor.Success(properties4);
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw ex;
		}
	}

	public abstract void Execute(SPContentDatabase contentDatabase, SPJobState jobState);

	public static bool CanProcessContentDatabase(SPContentDatabase contentDatabase)
	{
		return SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase);
	}
}
