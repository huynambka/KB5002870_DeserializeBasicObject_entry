using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "CheckinType")]
[SubsetCallableType]
public enum SPCheckinType
{
	MinorCheckIn,
	MajorCheckIn,
	OverwriteCheckIn
}
