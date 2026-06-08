using System;

namespace Microsoft.SharePoint.Administration;

public enum SPServerRole
{
	Invalid = 0,
	WebFrontEnd = 1,
	Application = 2,
	[Obsolete("Use SPServerRole.SingleServerFarm instead.")]
	SingleServer = 3,
	SingleServerFarm = 4,
	DistributedCache = 5,
	Search = 6,
	Custom = 8,
	ApplicationWithSearch = 9,
	WebFrontEndWithDistributedCache = 10
}
