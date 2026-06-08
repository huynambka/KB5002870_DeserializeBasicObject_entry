using System;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal interface IHolidays
{
	string HolidayName(DateTime dt);

	string AllHolidays(DateTime dt, string stDelimiter);

	string AllHolidaysWithCategory(DateTime dt, string stDelimiter);

	bool IsHoliday(DateTime dt);
}
