using System;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

public interface IDiscoveryActionCoreProperties
{
	Guid ActionId { get; set; }

	DiscoveryActionType ActionType { get; set; }

	Guid DiscoveryConsoleId { get; set; }

	Guid CaseId { get; set; }

	Guid HoldId { get; set; }

	DateTime TimeCreated { get; set; }
}
