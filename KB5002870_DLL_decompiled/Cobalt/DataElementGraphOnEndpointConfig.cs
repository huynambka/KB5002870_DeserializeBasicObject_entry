using System;
using Cobalt.Base.IO;

namespace Cobalt;

public class DataElementGraphOnEndpointConfig
{
	public bool DisableTopologyFetch { get; set; }

	public bool OpportunisticallyReserveIds { get; set; }

	public Func<DataElementHashes, Atom> HashToData { get; set; }
}
