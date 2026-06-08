using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal enum ApplicationPoolIdentityType
{
	Undefined = -1,
	LocalSystem,
	LocalService,
	NetworkService,
	Configurable
}
