using System;

namespace Microsoft.SharePoint.Administration;

public sealed class SPMaintenanceWindow : SPAutoSerializingObject
{
	[Persisted]
	private SPMaintenanceWindowType m_type;

	[Persisted]
	private DateTime m_maintenanceStartDate;

	[Persisted]
	private DateTime m_maintenanceEndDate;

	[Persisted]
	private DateTime m_notificationStartDate;

	[Persisted]
	private DateTime m_notificationEndDate;

	[Persisted]
	private string m_MaintenanceLink;

	[Persisted]
	private TimeSpan m_Duration;

	public DateTime MaintenanceStartDate
	{
		get
		{
			return DateTime.SpecifyKind(m_maintenanceStartDate, DateTimeKind.Utc);
		}
		set
		{
			DateTime dateTime = value.ToUniversalTime();
			if (dateTime >= MaintenanceEndDate)
			{
				throw new ArgumentException("MaintenanceStartDate");
			}
			m_maintenanceStartDate = dateTime;
		}
	}

	public DateTime MaintenanceEndDate
	{
		get
		{
			return DateTime.SpecifyKind(m_maintenanceEndDate, DateTimeKind.Utc);
		}
		set
		{
			DateTime dateTime = value.ToUniversalTime();
			if (dateTime < MaintenanceStartDate)
			{
				throw new ArgumentException("MaintenanceEndDate");
			}
			m_maintenanceEndDate = dateTime;
		}
	}

	public TimeSpan Duration
	{
		get
		{
			return m_Duration;
		}
		set
		{
			m_Duration = value;
		}
	}

	public DateTime NotificationStartDate
	{
		get
		{
			return DateTime.SpecifyKind(m_notificationStartDate, DateTimeKind.Utc);
		}
		set
		{
			DateTime dateTime = value.ToUniversalTime();
			if (dateTime >= NotificationEndDate)
			{
				throw new ArgumentException("NotificationStartDate");
			}
			m_notificationStartDate = dateTime;
		}
	}

	public DateTime NotificationEndDate
	{
		get
		{
			return DateTime.SpecifyKind(m_notificationEndDate, DateTimeKind.Utc);
		}
		set
		{
			DateTime dateTime = value.ToUniversalTime();
			if (dateTime < NotificationStartDate)
			{
				throw new ArgumentException("NotificationEndDate");
			}
			m_notificationEndDate = dateTime;
		}
	}

	public SPMaintenanceWindowType MaintenanceType
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	public string MaintenanceLink
	{
		get
		{
			return m_MaintenanceLink;
		}
		set
		{
			m_MaintenanceLink = value;
		}
	}

	public bool ShouldNotify(DateTime date)
	{
		DateTime dateTime = date.ToUniversalTime();
		if (NotificationStartDate <= dateTime)
		{
			return dateTime <= NotificationEndDate;
		}
		return false;
	}

	public SPMaintenanceWindow()
	{
	}

	public SPMaintenanceWindow(SPMaintenanceWindowType type, DateTime maintenanceStartDate, DateTime maintenanceEndDate, DateTime notificationStartDate, DateTime notificationEndDate, TimeSpan duration, string link)
	{
		m_type = type;
		m_maintenanceStartDate = maintenanceStartDate.ToUniversalTime();
		MaintenanceEndDate = maintenanceEndDate;
		m_notificationStartDate = notificationStartDate.ToUniversalTime();
		NotificationEndDate = notificationEndDate;
		Duration = duration;
		MaintenanceLink = link;
	}
}
