using System;

namespace Microsoft.SharePoint.Session;

internal interface ISiteSessionItem
{
	SiteSessionItemCategory Category { get; set; }

	Guid Key { get; set; }

	int IntValue { get; set; }

	DateTime? Expiration { get; set; }
}
