using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "96DC1400-31F7-407F-A4C6-D57CB6680821")]
public enum BookingType
{
	NotSpecified,
	Committed,
	Proposed
}
