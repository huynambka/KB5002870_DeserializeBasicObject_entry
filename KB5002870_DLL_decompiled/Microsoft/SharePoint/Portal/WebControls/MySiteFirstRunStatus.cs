using System;

namespace Microsoft.SharePoint.Portal.WebControls;

[Flags]
internal enum MySiteFirstRunStatus
{
	None = 0,
	NotificationSync = 1,
	NotificationUpload = 2,
	TaskVideo = 4,
	PersonImmersive = 8,
	ExperiencedUser = 0x10
}
