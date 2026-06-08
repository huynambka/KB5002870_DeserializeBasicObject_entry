using System;

namespace Microsoft.SharePoint.Session;

internal interface ISiteSessionMeta
{
	Guid SiteId { get; }

	string SessionId { get; }

	DateTime Expiration { get; set; }
}
