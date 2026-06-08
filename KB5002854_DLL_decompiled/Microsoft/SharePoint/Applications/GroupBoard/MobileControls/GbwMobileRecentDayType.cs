using System.ComponentModel;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[EditorBrowsable(EditorBrowsableState.Never)]
public enum GbwMobileRecentDayType
{
	None = -1,
	Today,
	PrevDay,
	NextDay
}
