namespace Microsoft.SharePoint.Applications.GroupBoard;

internal static class General
{
	internal const string WhereaboutsWebPartGuidString = "B7E6AEDD-20D5-4D56-A8F0-3F1D7D83E4ED";

	internal const string DefaultTopPageName = "default.aspx";

	internal const string HttpHandlerGbwContextKey = "HttpHandlerGbwContextKey";

	internal const string NormalHeaderDateClass = "ms-cal-navheader";

	internal const string HolidayHeaderDateClass = "ms-cal-navheaderholiday";

	public const string FieldValueSeparator = ";#";

	public const int AllFacilitiesId = -2;

	public const int NoFacilityId = -3;

	public const int GbwTemplateId = 15;

	internal const string GbwUserFilterHistory = "GbwUserFilterHistory";

	internal const string GbwGroupFilterHistory = "GbwGroupFilterHistory";

	internal const string GbwFacilityGroupFilterHistory = "GbwFacilityGroupFilterHistory";

	internal const string GbwFacilityFilterHistory = "GbwFacilityFilterHistory";

	internal const string FilterPersonalizeSeparator = ";#";

	public const string SRSettingsWeeklyPagingKey = "GbwSchedulePagingSettings";

	public const int WeeklyDefaultMaxItemsPerPage = 10;

	public const int WeeklyNormalSlots = 3;

	public const string ExpandedEntityName = "ExpandedEntity";

	public const string WeeklyEntityTDClass = "ms-gbw-entity-td";

	public const string WeeklyMyEntityTDClass = "ms-gbw-entity-td-myitem";

	public const string CssClassSaturdayItem = "ms-cal-gb-saturday";

	public const string CssClassSundayItem = "ms-cal-gb-sunday";

	public const string CssClassHolidayItem = "ms-cal-gb-holiday";

	public const string CssClassMyItem = "ms-cal-gb-myitem";

	public const string CssClassTopdayHoliday = "ms-cal-gb-topday-holiday";

	public const string CssClassTopdaySaturday = "ms-cal-gb-topday-saturday";

	public const string CssClassTopdaySunday = "ms-cal-gb-topday-sunday";

	public const string OrganizationFilterTableClass = "ms-gbw-orgfilter-table";

	public const string OrganizationFilterTRClass = "ms-gbw-orgfilter-tr";

	public const string OrganizationFilterTDLeftClass = "ms-gbw-orgfilter-td-l";

	public const string OrganizationFilterTDRightClass = "ms-gbw-orgfilter-td-r";

	public const string SummaryBaseViewId = "0";

	public const string HolidaysDisplayHolidayBaseViewId = "2";

	public const string HolidaysNonWorkingDaysBaseViewId = "3";

	public const string HolidaysRelativePath = "template\\layouts\\";

	public const string HolidaysFileName = "GBHolidays.gbh";

	public const string CLAlertTemplateName = "CLCustomAlertTemplate";

	public const string CTAlertTemplateName = "CTCustomAlertTemplate";

	public const string TCContainerStartId = "Start";

	public const string TCContainerOutId = "Out";

	public const string TCContainerInId = "In";

	public const string TCContainerEndId = "End";

	public const string TCContainerBreakId = "Break";

	public const string TCContainerVacationId = "Vacation";

	public const string TCContainerPatternOfVacationId = "PatternOfVacation";

	public const string TCContainerWorkingHourHiddenTextId = "WorkingHourHiddenText";

	public const string TCContainerOvertimeWorkHiddenTextId = "OvertimeWorkHiddenText";

	public const string TCContainerLateNightWorkHiddenTextId = "LateNightWorkHiddenText";

	public const string TCContainerHolidayWorkHiddenTextId = "HolidayWorkHiddenText";

	public const string TCContainerHolidayAndLateNightWorkHiddenTextId = "HolidayAndLateNightWorkHiddenText";

	public const string TCContainerLateWorkHiddenTextId = "LateWorkHiddenText";

	public const string TCContainerEarlyWorkHiddenTextId = "EarlyWorkHiddenText";

	public const string TCContainerPrivateOutOfOfficeHiddenTextId = "PrivateOutOfOfficeHiddenText";

	public const string TCContainerCommentsId = "Comments";

	public const string TCRowClassName = "ms-gb-tc-day-tr";

	public const string TCRowHolidayClassName = "ms-gb-tc-holiday-tr";

	public const string TCRowUpdateJSFuncCall = "updateUserInput(this)";

	public const string TCRowHolidayUpdateJSFuncCall = "updateUserInputHoliday(this)";

	public const string TCWebPartInButtonId = "InButton";

	public const string TCWebPartOutButtonId = "OutButton";

	public const string TCWebPartStartButtonId = "StartButton";

	public const string TCWebPartEndButtonId = "EndButton";

	public const string TCWebPartTodayId = "TodayControl";

	public const string TCWebPartUpdateJSFuncCall = "wpUpdateUserInput(this)";

	public const string TCWebPartHolidayUpdateJSFuncCall = "wpUpdateUserInputHoliday(this)";

	public const string TCSettingsSunday = "su";

	public const string TCSettingsMonday = "mo";

	public const string TCSettingsTuesday = "tu";

	public const string TCSettingsWednesday = "we";

	public const string TCSettingsThursday = "th";

	public const string TCSettingsFriday = "fr";

	public const string TCSettingsSaturday = "sa";

	public const string TCSettingsOfficeStartKey = "OfficeStart";

	public const string TCSettingsOfficeEndKey = "OfficeEnd";

	public const string TCSettingsMidnightStartKey = "MidnightStart";

	public const string TCSettingsMidnightEndKey = "MidnightEnd";

	public const string TCSettingsMorningStartKey = "MorningStart";

	public const string TCSettingsMorningEndKey = "MorningEnd";

	public const string TCSettingsAfternoonStartKey = "AfternoonStart";

	public const string TCSettingsAfternoonEndKey = "AfternoonEnd";

	public const string TCSettingsStartTimeOfADay = "StartTimeOfADay";

	public const string TCSettingsCoreTimeStartKey = "CoreTimeStart";

	public const string TCSettingsCoreTimeEndKey = "CoreTimeEnd";

	public const string TCSettingsEndOfMonthKey = "EndOfMonth";

	public const string TCSettingsTimeUnitKey = "TimeUnit";

	public const string TCSettingsRestTimeUnitKey = "RestTimeUnit";

	public const string TCSettingsFlexKey = "FlexKey";

	public const string TCSettingsCalcDetailsKey = "CalcDetails";

	public const string TCSettingsNonWorkDayKey = "NonWorkDayKey";

	public const string TCSettingsNonWorkDaysViewKey = "NonWorkDaysViewKey";

	public const string TCSettingsDefaultBreakTime = "01:00";

	public const string CirculationCmdConfirm = "Confirm";

	public const string CirculationCmdDisconfirm = "Disconfirm";

	public const string CirculationCmdCopy = "CopyCirculation";

	public const string CallTrackCmdResolve = "Resolve";

	public const string CallTrackCmdUnresolve = "Unresolve";
}
