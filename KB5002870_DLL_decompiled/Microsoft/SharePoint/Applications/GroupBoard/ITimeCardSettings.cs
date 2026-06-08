using System;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal interface ITimeCardSettings
{
	bool CalcDetails { get; set; }

	DateTime CoreTimeEnd { get; set; }

	DateTime CoreTimeStart { get; set; }

	DateTime AfternoonEnd { get; set; }

	DateTime AfternoonStart { get; set; }

	DateTime StartTimeOfADay { get; set; }

	int EndOfMonth { get; set; }

	bool Flex { get; set; }

	string NonWorkingDaysView { get; set; }

	DateTime MidnightEnd { get; set; }

	DateTime MidnightStart { get; set; }

	DateTime MorningEnd { get; set; }

	DateTime MorningStart { get; set; }

	DateTime OfficeEnd { get; set; }

	DateTime OfficeStart { get; set; }

	string RestTimeUnit { get; set; }

	int TimeUnit { get; set; }

	string ListName { get; set; }

	string ListDescription { get; set; }

	bool OnQuickLaunch { get; set; }

	bool IsNonWorkingDay(int dayOfWeek);

	void Update();
}
