using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal abstract class SummaryTableRenderer : AjaxCalendarTableRenderer
{
	protected const string c_cssSummaryItemRow = "ms-acal-summary-itemrow";

	protected const string c_cssSummaryDayRow = "ms-acal-summary-dayrow";

	protected const string c_cssDay0 = "ms-acal-day0";

	protected const string c_cssDay1 = "ms-acal-day1";

	protected const string c_cssDay2 = "ms-acal-day2";

	protected const string c_cssDay3 = "ms-acal-day3";

	protected const string c_cssDay4 = "ms-acal-day4";

	protected const string c_cssDay5 = "ms-acal-day5";

	protected const string c_cssDay6 = "ms-acal-day6";

	internal SummaryTableRenderer(DateOptions dateOpt, SPCalendarType alternateCal)
		: base(dateOpt, alternateCal)
	{
	}

	protected string GetDayStyle(DayOfWeek dow)
	{
		return dow switch
		{
			DayOfWeek.Sunday => "ms-acal-day0", 
			DayOfWeek.Monday => "ms-acal-day1", 
			DayOfWeek.Tuesday => "ms-acal-day2", 
			DayOfWeek.Wednesday => "ms-acal-day3", 
			DayOfWeek.Thursday => "ms-acal-day4", 
			DayOfWeek.Friday => "ms-acal-day5", 
			_ => "ms-acal-day6", 
		};
	}
}
