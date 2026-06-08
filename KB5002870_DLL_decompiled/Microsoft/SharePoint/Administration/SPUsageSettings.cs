using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("61CA9E43-225E-4c7e-8FCB-1F7B1DF8B8A3")]
[Obsolete("Use SPUsageManager instead.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPUsageSettings : SPPersistedObject
{
	public const uint MaxNumberLogFiles = 30u;

	private const string strDaily = "daily";

	private const string strBetween = "between";

	private const string strAnd = "and";

	private const string strBlank = " ";

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_logFilesDirectory;

	[Persisted]
	private uint m_NumberLogFiles = 1u;

	[Persisted]
	private uint m_LogBufferSize = 65536u;

	[Persisted]
	private bool m_UsageProcessingEnabled;

	[Persisted]
	private bool m_LoggingEnabled;

	[Persisted]
	private uint m_MonthsToKeepData = 31u;

	[Persisted]
	private string m_Recurrence;

	private DateTime m_ProcessingStartTime;

	private DateTime m_ProcessingEndTime;

	public SPUsageIdentityTable UsageIdentities => GetChild<SPUsageIdentityTable>();

	public string LogFilesDirectory
	{
		get
		{
			return m_logFilesDirectory;
		}
		set
		{
			m_logFilesDirectory = value;
		}
	}

	public uint NumberLogFiles
	{
		get
		{
			return m_NumberLogFiles;
		}
		set
		{
			m_NumberLogFiles = value;
		}
	}

	internal uint LogBufferSize
	{
		get
		{
			return m_LogBufferSize;
		}
		set
		{
			m_LogBufferSize = value;
		}
	}

	public bool LoggingEnabled
	{
		get
		{
			return m_LoggingEnabled;
		}
		set
		{
			m_LoggingEnabled = value;
		}
	}

	public bool UsageProcessingEnabled
	{
		get
		{
			return m_UsageProcessingEnabled;
		}
		set
		{
			m_UsageProcessingEnabled = value;
		}
	}

	internal uint MonthsToKeepData
	{
		get
		{
			return m_MonthsToKeepData;
		}
		set
		{
			m_MonthsToKeepData = value;
		}
	}

	public string Recurrence
	{
		get
		{
			if (m_Recurrence == null)
			{
				m_Recurrence = "daily between 01:00:00 and 01:00:00";
			}
			return m_Recurrence;
		}
		set
		{
			m_Recurrence = value;
			SetIntervalFromRecurrenceString();
		}
	}

	public DateTime ProcessingStartTime
	{
		get
		{
			SetIntervalFromRecurrenceString();
			return m_ProcessingStartTime;
		}
	}

	public DateTime ProcessingEndTime
	{
		get
		{
			SetIntervalFromRecurrenceString();
			return m_ProcessingEndTime;
		}
	}

	internal void SetRecurrenceStringFromInterval()
	{
		Recurrence = ((!UsageProcessingEnabled) ? "" : ("daily between " + m_ProcessingStartTime.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + " and " + m_ProcessingEndTime.ToString("HH:mm:ss", CultureInfo.InvariantCulture)));
	}

	internal bool SetIntervalFromRecurrenceString()
	{
		bool result = true;
		char[] separator = new char[1] { ' ' };
		string[] array = Recurrence.Split(separator, 5);
		if (array.Length == 5 && SPUtility.StsCompareStrings(array[0], "daily") && SPUtility.StsCompareStrings(array[1], "between") && SPUtility.StsCompareStrings(array[3], "and"))
		{
			ParseHourMin(array[2], out var hour, out var min);
			ParseHourMin(array[4], out var hour2, out var min2);
			SetIntervalFromHourMinute(hour, min, hour2, min2);
		}
		else
		{
			m_ProcessingStartTime = new DateTime(1899, 1, 1, 1, 0, 0);
			m_ProcessingEndTime = m_ProcessingStartTime;
			result = false;
		}
		return result;
	}

	public void SetProcessingInterval(int hourBegin, int minBegin, int hourEnd, int minEnd)
	{
		SetIntervalFromHourMinute(hourBegin, minBegin, hourEnd, minEnd);
		SetRecurrenceStringFromInterval();
	}

	internal void SetIntervalFromHourMinute(int hourBegin, int minBegin, int hourEnd, int minEnd)
	{
		m_ProcessingStartTime = new DateTime(1899, 1, 1, hourBegin, minBegin, 0);
		m_ProcessingEndTime = new DateTime(1899, 1, 1, hourEnd, minEnd, 0);
	}

	private static void ParseHourMin(string strTime, out int hour, out int min)
	{
		char[] separator = new char[1] { ':' };
		string[] array = strTime.Split(separator, 3);
		hour = Convert.ToInt32(array[0]);
		min = Convert.ToInt32(array[1]);
	}
}
