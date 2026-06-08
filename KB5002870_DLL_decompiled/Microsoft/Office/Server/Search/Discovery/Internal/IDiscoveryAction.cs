using System;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

public interface IDiscoveryAction : IDiscoveryActionCoreProperties, IDiscoveryActionFederationProperties
{
	Guid WebId { get; set; }

	string Query { get; set; }

	string PreservationListQuery { get; set; }

	Guid CorrelationId { get; set; }

	Guid PartitionId { get; set; }
}
