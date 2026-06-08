using System;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

public interface IDiscoveryActionFederationProperties
{
	Guid FederationId { get; set; }

	Guid ExternalFederationId { get; set; }

	string ContainerId { get; set; }
}
