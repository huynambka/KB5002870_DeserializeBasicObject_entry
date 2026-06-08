using System;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal interface ISchedule
{
	string[] ExpandGroupId(string[] ids);

	string HolidayName(SimpleDate date);

	string AllHolidays(SimpleDate date, string stDelimiter);

	string AllHolidaysWithCategory(SimpleDate date, string stDelimiter);

	bool IsHoliday(SimpleDate date);

	bool IsHoliday(DateTime date);

	DateTime NormalizeDate(SimpleDate sDate);

	bool IsSunday(SimpleDate date);

	bool IsSaturday(SimpleDate date);

	void DataBind(SPCalendarItemContainer container, bool time24);
}
