using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

public interface IDiscoverySource : IDiscoveryActionFederationProperties
{
	string DisplayName { get; set; }

	Dictionary<string, object> PropertyBag { get; set; }
}
