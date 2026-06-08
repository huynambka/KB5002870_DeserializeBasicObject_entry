using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPCalendarItem : IComparable
{
	string DisplayFormUrl { get; }

	string Direction { get; }

	DateTime StartDate { get; }

	DateTime EndDate { get; }

	int CalendarType { get; }

	bool hasEndDate { get; }

	bool IsAllDayEvent { get; }

	bool IsRecurrence { get; }

	bool IsRecurrenceException { get; }

	string ItemID { get; }

	string Title { get; }

	string Description { get; }

	string Location { get; }

	string WorkSpaceLink { get; }

	string BackgroundColorClassName { get; }
}
