using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("5669B3E1-5BB4-40d1-A944-2CAFE00D8C3F")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPLargeListThrottleSettings : SPPersistedObject
{
	[Persisted]
	private uint m_MaximumResultSet = 5000u;

	[Persisted]
	private uint m_MaximumResultSetOverride = 20000u;

	[Persisted]
	private uint m_WarningLevelItems = 3000u;

	[Persisted]
	private bool m_UnthrottledWindowEnabled;

	[Persisted]
	private uint m_StartHour;

	[Persisted]
	private uint m_StartMinute;

	[Persisted]
	private uint m_DurationHour;

	[Persisted]
	private bool m_AllowOMOverride = true;

	[Persisted]
	private uint m_MaximumQueryLookupFields = 12u;

	[Persisted]
	private uint m_MaximumListItemRowStorage = 1u;

	[Persisted]
	private uint m_MaxUniqueScopesPerList = 50000u;

	public uint MaximumResultSet
	{
		get
		{
			return m_MaximumResultSet;
		}
		set
		{
			if (value > int.MaxValue)
			{
				value = 2147483647u;
			}
			if (value < 2000)
			{
				throw new ArgumentException(SPResource.GetString("LargeListSetMaxResultSetTooLow", 2000));
			}
			if (value < m_WarningLevelItems)
			{
				m_WarningLevelItems = (uint)((double)value * 0.6);
				ULS.SendTraceTag(880373090u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, SPResource.GetString("LargeListLimitAndWarningNotMatch"));
			}
			m_MaximumResultSet = value;
			ULS.SendTraceTag(963196784u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListSetMaxResultSet", value));
		}
	}

	public uint MaximumResultSetOverride
	{
		get
		{
			return m_MaximumResultSetOverride;
		}
		set
		{
			if (value > int.MaxValue)
			{
				value = 2147483647u;
			}
			m_MaximumResultSetOverride = value;
			ULS.SendTraceTag(1651258987u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListSetMaxResultSetOverride", value));
		}
	}

	public uint WarningLevelItems
	{
		get
		{
			return m_WarningLevelItems;
		}
		set
		{
			if (value > int.MaxValue)
			{
				value = 2147483647u;
			}
			if (value > m_MaximumResultSet)
			{
				if (value < 1288490188)
				{
					m_MaximumResultSet = (uint)((double)value / 0.6);
				}
				else
				{
					m_MaximumResultSet = 2147483647u;
				}
				ULS.SendTraceTag(880373095u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, SPResource.GetString("LargeListLimitAndWarningNotMatch"));
			}
			m_WarningLevelItems = value;
			ULS.SendTraceTag(963196785u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListSetWarningLevel", value));
		}
	}

	internal uint InternalMaximumResultSet
	{
		get
		{
			return m_MaximumResultSet;
		}
		set
		{
			m_MaximumResultSet = value;
			m_WarningLevelItems = (uint)((double)value * 0.6);
		}
	}

	public uint StartHourInUTC => m_StartHour;

	public uint StartMinutesInUTC => m_StartMinute;

	public uint DurationHour
	{
		get
		{
			return m_DurationHour;
		}
		set
		{
			m_DurationHour = value;
		}
	}

	public bool UnthrottledWindowEnabled
	{
		get
		{
			return m_UnthrottledWindowEnabled;
		}
		set
		{
			m_UnthrottledWindowEnabled = value;
			ULS.SendTraceTag(963196786u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListEnableUnthrottledWindow", value));
		}
	}

	public bool AllowOMOverride
	{
		get
		{
			return m_AllowOMOverride;
		}
		set
		{
			m_AllowOMOverride = value;
			ULS.SendTraceTag(963196787u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListSetAllowOMOverride", value));
		}
	}

	public uint MaxUniquePermScopesPerList
	{
		get
		{
			return m_MaxUniqueScopesPerList;
		}
		set
		{
			if (value > int.MaxValue)
			{
				value = 2147483647u;
			}
			m_MaxUniqueScopesPerList = value;
		}
	}

	public uint MaximumQueryLookupFields
	{
		get
		{
			return m_MaximumQueryLookupFields;
		}
		set
		{
			if (value > int.MaxValue)
			{
				value = 2147483647u;
			}
			m_MaximumQueryLookupFields = value;
		}
	}

	public uint MaximumListItemRowStorage
	{
		get
		{
			return m_MaximumListItemRowStorage;
		}
		set
		{
			if (value > int.MaxValue)
			{
				value = 2147483647u;
			}
			m_MaximumListItemRowStorage = value;
		}
	}

	public SPLargeListThrottleSettings()
	{
	}

	internal SPLargeListThrottleSettings(SPPersistedObject parent)
		: base(string.Empty, parent)
	{
	}

	public bool IsInUnthrottledWindow(DateTime timeStamp)
	{
		if (!UnthrottledWindowEnabled)
		{
			return false;
		}
		bool flag = false;
		DateTime t = timeStamp.ToUniversalTime();
		DateTime uTCStartTime = GetUTCStartTime(timeStamp);
		DateTime t2 = uTCStartTime.AddHours(m_DurationHour);
		if (DateTime.Compare(t, uTCStartTime) < 0)
		{
			DateTime t3 = t2.Subtract(TimeSpan.FromDays(1.0));
			return DateTime.Compare(t, t3) < 0;
		}
		return DateTime.Compare(t, t2) < 0;
	}

	public bool IsInUnthrottledWindowNow()
	{
		return IsInUnthrottledWindow(DateTime.Now);
	}

	public void SetValues(uint hour, uint minute, uint duration, SPTimeZone zone)
	{
		if (hour > 23)
		{
			throw new ArgumentOutOfRangeException(SPResource.GetString("UnthrottleWindowHourOutOfRange"));
		}
		if (minute > 59)
		{
			throw new ArgumentOutOfRangeException(SPResource.GetString("UnthrottleWindowMinuteOutOfRange"));
		}
		if (duration > 24)
		{
			throw new ArgumentOutOfRangeException(SPResource.GetString("UnthrottleWindowDurationOutOfRange"));
		}
		ULS.SendTraceTag(963196788u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListSetUnthrottledWindow", hour, minute, duration));
		DateTime date = DateTime.Today.AddHours(hour).AddMinutes(minute);
		DateTime dateTime = zone.LocalTimeToUTC(date);
		m_StartHour = (uint)dateTime.Hour;
		m_StartMinute = (uint)dateTime.Minute;
		m_DurationHour = duration;
	}

	public void SetValues(uint hour, uint minute, uint duration, TimeZone zone)
	{
		if (hour > 23)
		{
			throw new ArgumentOutOfRangeException("The parameter hour is out of range. It should be between 0 and 23");
		}
		if (minute > 59)
		{
			throw new ArgumentOutOfRangeException("The parameter minute is out of range. It should be between 0 to 59");
		}
		if (duration > 24)
		{
			throw new ArgumentOutOfRangeException("The parameter minute is out of range. It should be between from 0 to 24");
		}
		ULS.SendTraceTag(963196789u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, SPResource.GetString("LargeListSetUnthrottledWindow", hour, minute, duration));
		DateTime time = DateTime.Today.AddHours(hour).AddMinutes(minute);
		DateTime dateTime = zone.ToUniversalTime(time);
		m_StartHour = (uint)dateTime.Hour;
		m_StartMinute = (uint)dateTime.Minute;
		m_DurationHour = duration;
	}

	public DateTime GetTodayStartTime(SPTimeZone zone)
	{
		DateTime uTCStartTime = GetUTCStartTime(DateTime.Now);
		return zone.UTCToLocalTime(uTCStartTime);
	}

	internal DateTime GetUTCStartTime(DateTime timeStamp)
	{
		DateTime dateTime = timeStamp.ToUniversalTime();
		return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, (int)m_StartHour, (int)m_StartMinute, 0, DateTimeKind.Utc);
	}

	internal static SPLargeListThrottleSettings EnsureDefaultSettings(SPPersistedObject parent)
	{
		if (parent != null)
		{
			SPLargeListThrottleSettings sPLargeListThrottleSettings = new SPLargeListThrottleSettings(parent);
			SPWebApplication sPWebApplication = parent as SPWebApplication;
			if (sPWebApplication != null)
			{
				if (sPWebApplication.DefaultTimeZone >= 0)
				{
					sPLargeListThrottleSettings.SetValues(22u, 0u, 0u, new SPTimeZone((ushort)sPWebApplication.DefaultTimeZone));
				}
				else
				{
					sPLargeListThrottleSettings.SetValues(22u, 0u, 0u, TimeZone.CurrentTimeZone);
				}
			}
			sPLargeListThrottleSettings.Update(ensure: true);
			return sPLargeListThrottleSettings;
		}
		return null;
	}

	public uint StartHourInTimeZone(SPTimeZone zone)
	{
		return (uint)GetTodayStartTime(zone).Hour;
	}

	public uint StartMinuteInTimeZone(SPTimeZone zone)
	{
		return (uint)GetTodayStartTime(zone).Minute;
	}

	public uint StartHourInTimeZone(TimeZone zone)
	{
		DateTime uTCStartTime = GetUTCStartTime(DateTime.Now);
		return (uint)zone.ToLocalTime(uTCStartTime).Hour;
	}

	public uint StartMinuteInTimeZone(TimeZone zone)
	{
		DateTime uTCStartTime = GetUTCStartTime(DateTime.Now);
		return (uint)zone.ToLocalTime(uTCStartTime).Minute;
	}
}
