using System;

namespace Microsoft.FileServices;

internal sealed class SharingLinkSpecification
{
	public SharingLinkType LinkType { get; set; }

	public ScopeType LinkScope { get; set; }

	public DateTime? LinkExpiry { get; set; }
}
