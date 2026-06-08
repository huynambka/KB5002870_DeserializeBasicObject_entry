using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "D6F0AC8C-049B-4B6C-9F13-70306C926454")]
public enum FixedCostAccrual
{
	NotSpecified,
	Start,
	End,
	Prorated
}
