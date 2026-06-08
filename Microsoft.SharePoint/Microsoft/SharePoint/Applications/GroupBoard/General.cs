using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034BA RID: 13498
	internal static class General
	{
		// Token: 0x04019D05 RID: 105733
		internal const string WhereaboutsWebPartGuidString = "B7E6AEDD-20D5-4D56-A8F0-3F1D7D83E4ED";

		// Token: 0x04019D06 RID: 105734
		internal const string DefaultTopPageName = "default.aspx";

		// Token: 0x04019D07 RID: 105735
		internal const string HttpHandlerGbwContextKey = "HttpHandlerGbwContextKey";

		// Token: 0x04019D08 RID: 105736
		internal const string NormalHeaderDateClass = "ms-cal-navheader";

		// Token: 0x04019D09 RID: 105737
		internal const string HolidayHeaderDateClass = "ms-cal-navheaderholiday";

		// Token: 0x04019D0A RID: 105738
		public const string FieldValueSeparator = ";#";

		// Token: 0x04019D0B RID: 105739
		public const int AllFacilitiesId = -2;

		// Token: 0x04019D0C RID: 105740
		public const int NoFacilityId = -3;

		// Token: 0x04019D0D RID: 105741
		public const int GbwTemplateId = 15;

		// Token: 0x04019D0E RID: 105742
		internal const string GbwUserFilterHistory = "GbwUserFilterHistory";

		// Token: 0x04019D0F RID: 105743
		internal const string GbwGroupFilterHistory = "GbwGroupFilterHistory";

		// Token: 0x04019D10 RID: 105744
		internal const string GbwFacilityGroupFilterHistory = "GbwFacilityGroupFilterHistory";

		// Token: 0x04019D11 RID: 105745
		internal const string GbwFacilityFilterHistory = "GbwFacilityFilterHistory";

		// Token: 0x04019D12 RID: 105746
		internal const string FilterPersonalizeSeparator = ";#";

		// Token: 0x04019D13 RID: 105747
		public const string SRSettingsWeeklyPagingKey = "GbwSchedulePagingSettings";

		// Token: 0x04019D14 RID: 105748
		public const int WeeklyDefaultMaxItemsPerPage = 10;

		// Token: 0x04019D15 RID: 105749
		public const int WeeklyNormalSlots = 3;

		// Token: 0x04019D16 RID: 105750
		public const string ExpandedEntityName = "ExpandedEntity";

		// Token: 0x04019D17 RID: 105751
		public const string WeeklyEntityTDClass = "ms-gbw-entity-td";

		// Token: 0x04019D18 RID: 105752
		public const string WeeklyMyEntityTDClass = "ms-gbw-entity-td-myitem";

		// Token: 0x04019D19 RID: 105753
		public const string CssClassSaturdayItem = "ms-cal-gb-saturday";

		// Token: 0x04019D1A RID: 105754
		public const string CssClassSundayItem = "ms-cal-gb-sunday";

		// Token: 0x04019D1B RID: 105755
		public const string CssClassHolidayItem = "ms-cal-gb-holiday";

		// Token: 0x04019D1C RID: 105756
		public const string CssClassMyItem = "ms-cal-gb-myitem";

		// Token: 0x04019D1D RID: 105757
		public const string CssClassTopdayHoliday = "ms-cal-gb-topday-holiday";

		// Token: 0x04019D1E RID: 105758
		public const string CssClassTopdaySaturday = "ms-cal-gb-topday-saturday";

		// Token: 0x04019D1F RID: 105759
		public const string CssClassTopdaySunday = "ms-cal-gb-topday-sunday";

		// Token: 0x04019D20 RID: 105760
		public const string OrganizationFilterTableClass = "ms-gbw-orgfilter-table";

		// Token: 0x04019D21 RID: 105761
		public const string OrganizationFilterTRClass = "ms-gbw-orgfilter-tr";

		// Token: 0x04019D22 RID: 105762
		public const string OrganizationFilterTDLeftClass = "ms-gbw-orgfilter-td-l";

		// Token: 0x04019D23 RID: 105763
		public const string OrganizationFilterTDRightClass = "ms-gbw-orgfilter-td-r";

		// Token: 0x04019D24 RID: 105764
		public const string SummaryBaseViewId = "0";

		// Token: 0x04019D25 RID: 105765
		public const string HolidaysDisplayHolidayBaseViewId = "2";

		// Token: 0x04019D26 RID: 105766
		public const string HolidaysNonWorkingDaysBaseViewId = "3";

		// Token: 0x04019D27 RID: 105767
		public const string HolidaysRelativePath = "template\\layouts\\";

		// Token: 0x04019D28 RID: 105768
		public const string HolidaysFileName = "GBHolidays.gbh";

		// Token: 0x04019D29 RID: 105769
		public const string CLAlertTemplateName = "CLCustomAlertTemplate";

		// Token: 0x04019D2A RID: 105770
		public const string CTAlertTemplateName = "CTCustomAlertTemplate";

		// Token: 0x04019D2B RID: 105771
		public const string TCContainerStartId = "Start";

		// Token: 0x04019D2C RID: 105772
		public const string TCContainerOutId = "Out";

		// Token: 0x04019D2D RID: 105773
		public const string TCContainerInId = "In";

		// Token: 0x04019D2E RID: 105774
		public const string TCContainerEndId = "End";

		// Token: 0x04019D2F RID: 105775
		public const string TCContainerBreakId = "Break";

		// Token: 0x04019D30 RID: 105776
		public const string TCContainerVacationId = "Vacation";

		// Token: 0x04019D31 RID: 105777
		public const string TCContainerPatternOfVacationId = "PatternOfVacation";

		// Token: 0x04019D32 RID: 105778
		public const string TCContainerWorkingHourHiddenTextId = "WorkingHourHiddenText";

		// Token: 0x04019D33 RID: 105779
		public const string TCContainerOvertimeWorkHiddenTextId = "OvertimeWorkHiddenText";

		// Token: 0x04019D34 RID: 105780
		public const string TCContainerLateNightWorkHiddenTextId = "LateNightWorkHiddenText";

		// Token: 0x04019D35 RID: 105781
		public const string TCContainerHolidayWorkHiddenTextId = "HolidayWorkHiddenText";

		// Token: 0x04019D36 RID: 105782
		public const string TCContainerHolidayAndLateNightWorkHiddenTextId = "HolidayAndLateNightWorkHiddenText";

		// Token: 0x04019D37 RID: 105783
		public const string TCContainerLateWorkHiddenTextId = "LateWorkHiddenText";

		// Token: 0x04019D38 RID: 105784
		public const string TCContainerEarlyWorkHiddenTextId = "EarlyWorkHiddenText";

		// Token: 0x04019D39 RID: 105785
		public const string TCContainerPrivateOutOfOfficeHiddenTextId = "PrivateOutOfOfficeHiddenText";

		// Token: 0x04019D3A RID: 105786
		public const string TCContainerCommentsId = "Comments";

		// Token: 0x04019D3B RID: 105787
		public const string TCRowClassName = "ms-gb-tc-day-tr";

		// Token: 0x04019D3C RID: 105788
		public const string TCRowHolidayClassName = "ms-gb-tc-holiday-tr";

		// Token: 0x04019D3D RID: 105789
		public const string TCRowUpdateJSFuncCall = "updateUserInput(this)";

		// Token: 0x04019D3E RID: 105790
		public const string TCRowHolidayUpdateJSFuncCall = "updateUserInputHoliday(this)";

		// Token: 0x04019D3F RID: 105791
		public const string TCWebPartInButtonId = "InButton";

		// Token: 0x04019D40 RID: 105792
		public const string TCWebPartOutButtonId = "OutButton";

		// Token: 0x04019D41 RID: 105793
		public const string TCWebPartStartButtonId = "StartButton";

		// Token: 0x04019D42 RID: 105794
		public const string TCWebPartEndButtonId = "EndButton";

		// Token: 0x04019D43 RID: 105795
		public const string TCWebPartTodayId = "TodayControl";

		// Token: 0x04019D44 RID: 105796
		public const string TCWebPartUpdateJSFuncCall = "wpUpdateUserInput(this)";

		// Token: 0x04019D45 RID: 105797
		public const string TCWebPartHolidayUpdateJSFuncCall = "wpUpdateUserInputHoliday(this)";

		// Token: 0x04019D46 RID: 105798
		public const string TCSettingsSunday = "su";

		// Token: 0x04019D47 RID: 105799
		public const string TCSettingsMonday = "mo";

		// Token: 0x04019D48 RID: 105800
		public const string TCSettingsTuesday = "tu";

		// Token: 0x04019D49 RID: 105801
		public const string TCSettingsWednesday = "we";

		// Token: 0x04019D4A RID: 105802
		public const string TCSettingsThursday = "th";

		// Token: 0x04019D4B RID: 105803
		public const string TCSettingsFriday = "fr";

		// Token: 0x04019D4C RID: 105804
		public const string TCSettingsSaturday = "sa";

		// Token: 0x04019D4D RID: 105805
		public const string TCSettingsOfficeStartKey = "OfficeStart";

		// Token: 0x04019D4E RID: 105806
		public const string TCSettingsOfficeEndKey = "OfficeEnd";

		// Token: 0x04019D4F RID: 105807
		public const string TCSettingsMidnightStartKey = "MidnightStart";

		// Token: 0x04019D50 RID: 105808
		public const string TCSettingsMidnightEndKey = "MidnightEnd";

		// Token: 0x04019D51 RID: 105809
		public const string TCSettingsMorningStartKey = "MorningStart";

		// Token: 0x04019D52 RID: 105810
		public const string TCSettingsMorningEndKey = "MorningEnd";

		// Token: 0x04019D53 RID: 105811
		public const string TCSettingsAfternoonStartKey = "AfternoonStart";

		// Token: 0x04019D54 RID: 105812
		public const string TCSettingsAfternoonEndKey = "AfternoonEnd";

		// Token: 0x04019D55 RID: 105813
		public const string TCSettingsStartTimeOfADay = "StartTimeOfADay";

		// Token: 0x04019D56 RID: 105814
		public const string TCSettingsCoreTimeStartKey = "CoreTimeStart";

		// Token: 0x04019D57 RID: 105815
		public const string TCSettingsCoreTimeEndKey = "CoreTimeEnd";

		// Token: 0x04019D58 RID: 105816
		public const string TCSettingsEndOfMonthKey = "EndOfMonth";

		// Token: 0x04019D59 RID: 105817
		public const string TCSettingsTimeUnitKey = "TimeUnit";

		// Token: 0x04019D5A RID: 105818
		public const string TCSettingsRestTimeUnitKey = "RestTimeUnit";

		// Token: 0x04019D5B RID: 105819
		public const string TCSettingsFlexKey = "FlexKey";

		// Token: 0x04019D5C RID: 105820
		public const string TCSettingsCalcDetailsKey = "CalcDetails";

		// Token: 0x04019D5D RID: 105821
		public const string TCSettingsNonWorkDayKey = "NonWorkDayKey";

		// Token: 0x04019D5E RID: 105822
		public const string TCSettingsNonWorkDaysViewKey = "NonWorkDaysViewKey";

		// Token: 0x04019D5F RID: 105823
		public const string TCSettingsDefaultBreakTime = "01:00";

		// Token: 0x04019D60 RID: 105824
		public const string CirculationCmdConfirm = "Confirm";

		// Token: 0x04019D61 RID: 105825
		public const string CirculationCmdDisconfirm = "Disconfirm";

		// Token: 0x04019D62 RID: 105826
		public const string CirculationCmdCopy = "CopyCirculation";

		// Token: 0x04019D63 RID: 105827
		public const string CallTrackCmdResolve = "Resolve";

		// Token: 0x04019D64 RID: 105828
		public const string CallTrackCmdUnresolve = "Unresolve";
	}
}
