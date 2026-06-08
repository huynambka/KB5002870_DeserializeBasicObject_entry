using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

[ClientCallableType(ServerTypeId = "5B3E109B-1EBD-4975-B624-28A346B9AC49", Name = "TrackingMode")]
public enum PSTrackingModeEnum
{
	None,
	TimePhased,
	PercentComplete,
	ActualHours
}
