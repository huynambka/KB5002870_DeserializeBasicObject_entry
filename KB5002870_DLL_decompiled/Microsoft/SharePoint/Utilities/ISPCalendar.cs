using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPCalendar
{
	bool IsSupportedYear(int year);

	bool IsSupportedMonth(int year, int month);

	bool IsSupportedDate(ref SimpleDate di);

	bool IsDateValid(ref SimpleDate di, int iAdvance, int jDayCurrent);

	int DateToJulianDay(ref SimpleDate di, int iAdvance, int jDayCurrent);

	void JulianDayToDate(int jDay, ref SimpleDate di, int iAdvance, int jDayCurrent);

	bool IsSupportedJulianDay(int JDay);

	bool IsYearLeap(int year);

	bool IsYearLeap(int year, int era);

	int MonthsInYear(ref SimpleDate di);

	int DaysInMonth(ref SimpleDate di);

	int DaysInMonth(ref SimpleDate di, int iAdvance);

	int GetEraOffset(int era);

	int GetEraJulianDay(int era);
}
