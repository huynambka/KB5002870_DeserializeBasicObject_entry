using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
public enum TopologyClassification
{
	Unsupported,
	Standalone,
	Developer,
	Minifarm,
	Divisional,
	Enterprise,
	FederatedDeveloper,
	FederatedMinifarm,
	FederatedClient
}
