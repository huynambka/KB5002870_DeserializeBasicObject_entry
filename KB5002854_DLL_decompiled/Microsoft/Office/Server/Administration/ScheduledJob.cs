using System;
using System.Data;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Administration;

internal abstract class ScheduledJob
{
	private Guid m_Id = Guid.Empty;

	private SPSchedule m_Schedule;

	private string m_JobData;

	private ScheduledJobCollection m_Collection;

	private bool m_IsDirty;

	private DateTime m_NextOccurrence = DateTime.MinValue;

	private string m_Name;

	private bool m_Disabled;

	private string m_DisplayName;

	protected bool IsDirty => m_IsDirty;

	internal string Name
	{
		get
		{
			if (m_Name == null)
			{
				m_Name = GetType().Name;
			}
			return m_Name;
		}
	}

	internal DateTime NextOccurrence => m_NextOccurrence;

	internal DateTime NextOccurrenceFromNow
	{
		get
		{
			if (Schedule == null || Schedule is SPOneTimeSchedule)
			{
				throw new InvalidOperationException();
			}
			DateTime result = DateTime.MaxValue;
			if (!Disabled)
			{
				result = ((NextOccurrence.CompareTo(DateTime.UtcNow) >= 0) ? Schedule.NextOccurrence(NextOccurrence) : Schedule.NextOccurrence(DateTime.UtcNow));
			}
			return result;
		}
	}

	internal ScheduledJobCollection Collection
	{
		get
		{
			return m_Collection;
		}
		set
		{
			m_Collection = value;
		}
	}

	internal string Recurrence
	{
		get
		{
			string result = null;
			if (m_Schedule != null)
			{
				result = ((object)m_Schedule).ToString();
			}
			return result;
		}
	}

	public Guid Id => m_Id;

	public string Data
	{
		get
		{
			return m_JobData;
		}
		set
		{
			m_JobData = value;
			m_IsDirty = true;
		}
	}

	public SPSchedule Schedule
	{
		get
		{
			return m_Schedule;
		}
		set
		{
			if (m_Schedule == null)
			{
				throw new ArgumentNullException("Schedule");
			}
			if (m_Schedule is SPOneTimeSchedule || value is SPOneTimeSchedule)
			{
				throw new InvalidOperationException(StringResourceManager.GetString("ScheduledJob_NonRecurringScheduleUpdate_Error"));
			}
			m_Schedule = value;
			m_NextOccurrence = m_Schedule.NextOccurrence(DateTime.UtcNow);
			m_IsDirty = true;
		}
	}

	public bool Disabled
	{
		get
		{
			return m_Disabled;
		}
		set
		{
			m_Disabled = value;
			if (m_Disabled)
			{
				m_NextOccurrence = DateTime.MaxValue;
			}
			else
			{
				m_NextOccurrence = m_Schedule.NextOccurrence(DateTime.UtcNow);
			}
			m_IsDirty = true;
		}
	}

	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrEmpty(m_DisplayName))
			{
				return m_DisplayName;
			}
			return Name;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("DisplayName");
			}
			if (value.Length > 256)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("ScheduledJob_DisplayNameLengthLimit_Error"), new object[2] { "DisplayName", 256 }));
			}
			m_DisplayName = value;
			m_IsDirty = true;
		}
	}

	protected internal ScheduledJob(ScheduledJobCollection collection, IDataRecord record)
	{
		m_Collection = collection;
		m_Id = record.GetGuid(2);
		m_Schedule = null;
		if (!record.IsDBNull(3))
		{
			string text = record.GetString(3);
			m_Schedule = SPSchedule.FromString(text);
		}
		m_JobData = null;
		if (!record.IsDBNull(4))
		{
			m_JobData = record.GetString(4);
		}
		m_NextOccurrence = record.GetDateTime(5);
		m_Disabled = false;
		if (!record.IsDBNull(6))
		{
			m_Disabled = record.GetBoolean(6);
		}
		m_DisplayName = null;
		if (!record.IsDBNull(7))
		{
			m_DisplayName = record.GetString(7);
		}
	}

	public ScheduledJob(SPSchedule schedule, string jobData, bool disabled)
	{
		m_Schedule = schedule;
		m_Disabled = disabled;
		if (m_Disabled)
		{
			m_NextOccurrence = DateTime.MaxValue;
		}
		else if (schedule == null)
		{
			m_NextOccurrence = DateTime.UtcNow;
		}
		else
		{
			m_NextOccurrence = schedule.NextOccurrence(DateTime.UtcNow);
		}
		m_JobData = jobData;
		m_Id = Guid.NewGuid();
	}

	public ScheduledJob(SPSchedule schedule, string jobData)
		: this(schedule, jobData, disabled: false)
	{
	}

	public void Update()
	{
		Update(force: false);
	}

	public void Update(bool force)
	{
		ULS.SendTraceTag(913336943u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Beginning Update() of ScheduledJob with force = {0}", force.ToString());
		if (Collection == null)
		{
			ULS.SendTraceTag(913336944u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Cannot update a job that hasn't been added to a collection yet");
			throw new InvalidOperationException(StringResourceManager.GetString("Exception_ScheduledJob_cs0"));
		}
		if (IsDirty || force)
		{
			Collection.Update(this);
		}
		m_IsDirty = false;
		ULS.SendTraceTag(913336945u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Exiting Update() of ScheduledJob");
	}

	public abstract void Execute();
}
