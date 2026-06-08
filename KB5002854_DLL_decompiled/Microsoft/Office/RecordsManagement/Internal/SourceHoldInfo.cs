using Microsoft.Office.Server.Discovery;
using Microsoft.Office.Server.Search.Discovery.Internal;

namespace Microsoft.Office.RecordsManagement.Internal;

public class SourceHoldInfo
{
	public Source Source { get; set; }

	public DiscoveryStatus HoldPreservationStatus { get; set; }
}
