using System;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class TimeCardSettings : ITimeCardSettings
{
	private SPList m_list;

	private IGbwListProperty m_listProperty;

	private short m_workDays;

	private SPList List => m_list;

	public IGbwListProperty ListProperty => m_listProperty;

	public DateTime OfficeStart
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["OfficeStart"]))
			{
				return new DateTime(2006, 1, 1, 9, 0, 0);
			}
			return DateTime.Parse(ListProperty["OfficeStart"], DateTimeFormatInfo.InvariantInfo);
		}
		set
		{
			ListProperty["OfficeStart"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
		}
	}

	public DateTime OfficeEnd
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["OfficeEnd"]))
			{
				return new DateTime(2006, 1, 1, 17, 0, 0);
			}
			return DateTime.Parse(ListProperty["OfficeEnd"], DateTimeFormatInfo.InvariantInfo);
		}
		set
		{
			ListProperty["OfficeEnd"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
		}
	}

	public DateTime MidnightStart
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["MidnightStart"]))
			{
				return new DateTime(2006, 1, 1, 22, 0, 0);
			}
			return DateTime.Parse(ListProperty["MidnightStart"], DateTimeFormatInfo.InvariantInfo);
		}
		set
		{
			ListProperty["MidnightStart"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
		}
	}

	public DateTime MidnightEnd
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["MidnightEnd"]))
			{
				return new DateTime(2006, 1, 1, 5, 0, 0);
			}
			return DateTime.Parse(ListProperty["MidnightEnd"], DateTimeFormatInfo.InvariantInfo);
		}
		set
		{
			ListProperty["MidnightEnd"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
		}
	}

	public DateTime MorningStart
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["MorningStart"]))
			{
				return new DateTime(2006, 1, 1, 9, 0, 0);
			}
			return DateTime.Parse(ListProperty["MorningStart"], DateTimeFormatInfo.InvariantInfo);
		}
		set
		{
			ListProperty["MorningStart"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
		}
	}

	public DateTime MorningEnd
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["MorningEnd"]))
			{
				return new DateTime(2006, 1, 1, 12, 0, 0);
			}
			return DateTime.Parse(ListProperty["MorningEnd"], DateTimeFormatInfo.InvariantInfo);
		}
		set
		{
			ListProperty["MorningEnd"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
		}
	}

	public DateTime AfternoonStart
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["AfternoonStart"]))
			{
				return new DateTime(2006, 1, 1, 13, 0, 0);
			}
			return DateTime.Parse(ListProperty["AfternoonStart"], DateTimeFormatInfo.InvariantInfo);
		}
		set
		{
			ListProperty["AfternoonStart"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
		}
	}

	public DateTime AfternoonEnd
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["AfternoonEnd"]))
			{
				return new DateTime(2006, 1, 1, 17, 0, 0);
			}
			return DateTime.Parse(ListProperty["AfternoonEnd"], DateTimeFormatInfo.InvariantInfo);
		}
		set
		{
			ListProperty["AfternoonEnd"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
		}
	}

	public DateTime StartTimeOfADay
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["StartTimeOfADay"]))
			{
				return new DateTime(2006, 1, 1, 5, 0, 0);
			}
			return DateTime.Parse(ListProperty["StartTimeOfADay"], DateTimeFormatInfo.InvariantInfo);
		}
		set
		{
			ListProperty["StartTimeOfADay"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
		}
	}

	public int EndOfMonth
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["EndOfMonth"]))
			{
				return 31;
			}
			return Convert.ToInt32(ListProperty["EndOfMonth"], CultureInfo.InvariantCulture);
		}
		set
		{
			ListProperty["EndOfMonth"] = value.ToString(CultureInfo.InvariantCulture);
		}
	}

	public int TimeUnit
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["TimeUnit"]))
			{
				return 5;
			}
			return Convert.ToInt32(ListProperty["TimeUnit"], CultureInfo.InvariantCulture);
		}
		set
		{
			ListProperty["TimeUnit"] = value.ToString(CultureInfo.InvariantCulture);
		}
	}

	public string RestTimeUnit
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["RestTimeUnit"]))
			{
				return "01:00";
			}
			return ListProperty["RestTimeUnit"];
		}
		set
		{
			ListProperty["RestTimeUnit"] = value.ToString(CultureInfo.InvariantCulture);
		}
	}

	public bool CalcDetails
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["CalcDetails"]))
			{
				return false;
			}
			return ListProperty["CalcDetails"] == "1";
		}
		set
		{
			if (value)
			{
				ListProperty["CalcDetails"] = "1";
			}
			else
			{
				ListProperty["CalcDetails"] = "0";
			}
		}
	}

	public bool Flex
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["FlexKey"]))
			{
				return false;
			}
			return ListProperty["FlexKey"] == "1";
		}
		set
		{
			if (value)
			{
				ListProperty["FlexKey"] = "1";
			}
			else
			{
				ListProperty["FlexKey"] = "0";
			}
		}
	}

	public string NonWorkingDaysView
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["NonWorkDaysViewKey"]))
			{
				SPView defaultNonWorkingDaysView = GroupBoardUtility.GetDefaultNonWorkingDaysView();
				if (defaultNonWorkingDaysView == null)
				{
					return string.Empty;
				}
				return defaultNonWorkingDaysView.ID.ToString();
			}
			return ListProperty["NonWorkDaysViewKey"];
		}
		set
		{
			ListProperty["NonWorkDaysViewKey"] = value.ToString(CultureInfo.InvariantCulture);
		}
	}

	public DateTime CoreTimeEnd
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["CoreTimeEnd"]))
			{
				return new DateTime(2006, 1, 1, 15, 0, 0);
			}
			return DateTime.Parse(ListProperty["CoreTimeEnd"], DateTimeFormatInfo.InvariantInfo);
		}
		set
		{
			ListProperty["CoreTimeEnd"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
		}
	}

	public DateTime CoreTimeStart
	{
		get
		{
			if (string.IsNullOrEmpty(ListProperty["CoreTimeStart"]))
			{
				return new DateTime(2006, 1, 1, 11, 0, 0);
			}
			return DateTime.Parse(ListProperty["CoreTimeStart"], DateTimeFormatInfo.InvariantInfo);
		}
		set
		{
			ListProperty["CoreTimeStart"] = value.ToString("G", DateTimeFormatInfo.InvariantInfo);
		}
	}

	public string ListName
	{
		get
		{
			return List.Title;
		}
		set
		{
			List.Title = value;
		}
	}

	public string ListDescription
	{
		get
		{
			return List.Description;
		}
		set
		{
			List.Description = value;
		}
	}

	public bool OnQuickLaunch
	{
		get
		{
			return List.OnQuickLaunch;
		}
		set
		{
			List.OnQuickLaunch = value;
		}
	}

	public static ITimeCardSettings Create(Guid listGuid)
	{
		return new TimeCardSettings(GroupBoardUtility.GetSharePointWeb().RegionalSettings.WorkDays, GroupBoardUtility.GetSharePointWeb().Lists.GetList(listGuid, fetchMetadata: true));
	}

	public TimeCardSettings(short workDays, SPList list)
	{
		m_workDays = workDays;
		m_list = list;
		m_listProperty = new TimecardV4Property(list);
	}

	public bool IsNonWorkingDay(int dayOfWeek)
	{
		GroupBoardUtility.Assert(dayOfWeek <= 6);
		if ((m_workDays & (short)Math.Pow(2.0, 6 - dayOfWeek)) > 0)
		{
			return false;
		}
		return true;
	}

	public void Update()
	{
		ListProperty.Update();
		List.Update();
	}
}
