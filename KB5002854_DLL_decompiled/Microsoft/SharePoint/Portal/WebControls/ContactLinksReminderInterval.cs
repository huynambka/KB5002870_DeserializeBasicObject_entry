using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

public enum ContactLinksReminderInterval
{
	[Resources("", "", "ColleaguesWP_Reminder_OneMonth")]
	OneMonth,
	[Resources("", "", "ColleaguesWP_Reminder_ThreeMonths")]
	ThreeMonths,
	[Resources("", "", "ColleaguesWP_Reminder_SixMonths")]
	SixMonths
}
