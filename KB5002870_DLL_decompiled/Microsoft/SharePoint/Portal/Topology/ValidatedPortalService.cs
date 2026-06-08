using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Flags]
[Obsolete]
internal enum ValidatedPortalService
{
	Unknown = 0,
	WebService = 1,
	DatabaseService = 2,
	SearchService = 4,
	IndexService = 8,
	DocumentService = 0x10
}
