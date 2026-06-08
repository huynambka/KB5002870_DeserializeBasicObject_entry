using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPCalendarSettings
{
	string ViewName { get; set; }

	string SelectedDate { get; set; }

	string NewItemFormUrl { get; set; }

	string EditItemFormUrl { get; set; }

	string DisplayItemFormUrl { get; set; }

	int LocaleId { get; }

	SPCalendarType CalendarType { get; }

	SPCalendarType AlternateCalendarType { get; }

	bool Time24 { get; }

	int FirstDayOfWeek { get; }

	string WorkWeek { get; }

	int HijriAdjustment { get; }

	TimeSpan TimeZoneSpan { get; }

	short WorkDayStartHour { get; }

	short WorkDayEndHour { get; }
}
