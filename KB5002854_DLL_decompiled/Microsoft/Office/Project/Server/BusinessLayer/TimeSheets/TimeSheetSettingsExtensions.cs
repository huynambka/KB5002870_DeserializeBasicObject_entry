using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.TimeSheets;

internal static class TimeSheetSettingsExtensions
{
	internal class ValidationErrors
	{
		internal const string ErrorTag = "TimeSheet";

		internal const string ColumnCannotBeNull = "An invalid TimeSheet setting was found, the value for {0} cannot be null.";

		internal const string InvalidColumnValueSpecified = "An invalid TimeSheet setting was found, the value {1} cannot be specified for {0}.";

		internal const string MinHoursMustBeLessThanMaxHourPerTimeSheet = "The specified minimum hours per timesheet ({0}) must be less than the specified maximum hours per timesheet ({1}).";

		internal const string PerDayMaxCannotExceedPerTimeSheetMax = "The specified maximum hours per day ({0}) cannot exceed the specified maximum hours per timesheet ({1}).";

		internal const string InvalidTimeLimitSpecified = "The specified value ({0}) for {1} is not within the valid range of {2} to {3}.";
	}

	internal const decimal unspecifiedLimitValue = 59940000m;

	internal const decimal minimumTimeLimitValue = 0m;

	internal const decimal maximumTimeLimitValue = 59940000m;

	internal const decimal maximumHoursPerDay = 1440000m;

	internal const decimal maximumHoursPerWeek = 10080000m;

	public static void ValidateTimeSheetSettings(this TimeSheetSettingsDataSet item, IPSError error)
	{
		ValidateEnumsInTimeSheetSettings(item, error, new Dictionary<string, Type>
		{
			{
				"WADMIN_TS_DEF_DISPLAY_ENUM",
				typeof(TimesheetEnum.TimeSheetDefaultDisplay)
			},
			{
				"WADMIN_TS_CREATE_MODE_ENUM",
				typeof(TimesheetEnum.PreloadOptionsForTimeSheet)
			},
			{
				"WADMIN_TS_REPORT_UNIT_ENUM",
				typeof(TimesheetEnum.WorkReportingUnits)
			},
			{
				"WADMIN_TS_DEF_ENTRY_MODE_ENUM",
				typeof(TimesheetEnum.DefaultDataEntryMode)
			}
		});
		ValidateTimeLimitations(item, error);
	}

	private static void ValidateEnumsInTimeSheetSettings(TimeSheetSettingsDataSet item, IPSError error, Dictionary<string, Type> enumerationsInDataSet)
	{
		foreach (string key in enumerationsInDataSet.Keys)
		{
			object obj = item.TimeSheetSettings[0][key];
			if (obj == DBNull.Value)
			{
				error.SendTraceTag(1718892401u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "An invalid TimeSheet setting was found, the value for {0} cannot be null.", key);
				error.AddGeneralErrorTag(1718892402u, ULSCat.msoulscat_PS_ProjectTimesheet, "TimeSheet", PSErrorID.GeneralInvalidColumnValue, key);
				continue;
			}
			byte b = (byte)obj;
			bool flag = false;
			foreach (object value in Enum.GetValues(enumerationsInDataSet[key]))
			{
				if (b == (byte)value)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				error.SendTraceTag(1718892403u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "An invalid TimeSheet setting was found, the value {1} cannot be specified for {0}.", key, b);
				error.AddGeneralErrorTag(1718892404u, ULSCat.msoulscat_PS_ProjectTimesheet, "TimeSheet", PSErrorID.GeneralInvalidColumnValue, key);
			}
		}
	}

	private static void ValidateTimeLimitations(TimeSheetSettingsDataSet item, IPSError error)
	{
		decimal wADMIN_TS_MAX_HR_PER_DAY = item.TimeSheetSettings[0].WADMIN_TS_MAX_HR_PER_DAY;
		decimal wADMIN_TS_MAX_HR_PER_TS = item.TimeSheetSettings[0].WADMIN_TS_MAX_HR_PER_TS;
		decimal wADMIN_TS_MIN_HR_PER_TS = item.TimeSheetSettings[0].WADMIN_TS_MIN_HR_PER_TS;
		ValidateTimeLimitIsValid(wADMIN_TS_MAX_HR_PER_DAY, "WADMIN_TS_MAX_HR_PER_DAY", 59940000m, error);
		ValidateTimeLimitIsValid(wADMIN_TS_MAX_HR_PER_TS, "WADMIN_TS_MAX_HR_PER_TS", 59940000m, error);
		ValidateTimeLimitIsValid(wADMIN_TS_MIN_HR_PER_TS, "WADMIN_TS_MIN_HR_PER_TS", 59940000m, error);
		ValidateTimeLimitIsValid(item.TimeSheetSettings[0].WADMIN_TS_HOURS_PER_DAY, "WADMIN_TS_HOURS_PER_DAY", 1440000m, error);
		ValidateTimeLimitIsValid(item.TimeSheetSettings[0].WADMIN_TS_HOURS_PER_WEEK, "WADMIN_TS_HOURS_PER_WEEK", 10080000m, error);
		if (IsHourLimitSpecified(wADMIN_TS_MAX_HR_PER_TS))
		{
			if (IsHourLimitSpecified(wADMIN_TS_MAX_HR_PER_DAY) && wADMIN_TS_MAX_HR_PER_DAY > wADMIN_TS_MAX_HR_PER_TS)
			{
				error.SendTraceTag(1718892405u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "The specified maximum hours per day ({0}) cannot exceed the specified maximum hours per timesheet ({1}).", wADMIN_TS_MAX_HR_PER_DAY, wADMIN_TS_MAX_HR_PER_TS);
				error.AddGeneralErrorTag(1718892406u, ULSCat.msoulscat_PS_ProjectTimesheet, "TimeSheet", PSErrorID.GeneralInvalidColumnValue, "WADMIN_TS_MAX_HR_PER_DAY");
			}
			if (IsHourLimitSpecified(wADMIN_TS_MIN_HR_PER_TS) && wADMIN_TS_MIN_HR_PER_TS > wADMIN_TS_MAX_HR_PER_TS)
			{
				error.SendTraceTag(1718892407u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "The specified minimum hours per timesheet ({0}) must be less than the specified maximum hours per timesheet ({1}).", wADMIN_TS_MIN_HR_PER_TS, wADMIN_TS_MAX_HR_PER_TS);
				error.AddGeneralErrorTag(1718892408u, ULSCat.msoulscat_PS_ProjectTimesheet, "TimeSheet", PSErrorID.GeneralInvalidColumnValue, "WADMIN_TS_MIN_HR_PER_TS");
			}
		}
	}

	private static void ValidateTimeLimitIsValid(decimal timeLimit, string columnName, decimal maximumValue, IPSError error)
	{
		if (timeLimit < 0m || timeLimit > maximumValue)
		{
			error.SendTraceTag(1718892409u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "The specified value ({0}) for {1} is not within the valid range of {2} to {3}.", timeLimit, columnName, 0m, maximumValue);
			error.AddGeneralErrorTag(1718892410u, ULSCat.msoulscat_PS_ProjectTimesheet, "TimeSheet", PSErrorID.GeneralInvalidColumnValue, columnName);
		}
	}

	private static bool IsHourLimitSpecified(decimal hoursLimit)
	{
		return hoursLimit != 59940000m;
	}
}
