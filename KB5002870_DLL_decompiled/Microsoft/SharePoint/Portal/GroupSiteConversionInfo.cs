using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{FFE97C3F-5BB0-4575-8352-9A8F8B814E01}", ValueObject = true, IsBeta = true)]
public class GroupSiteConversionInfo
{
	[ClientCallable]
	internal int GroupType { get; set; }

	[ClientCallable]
	internal string[] SuggestedMembers { get; set; }

	[ClientCallable]
	internal string[] SuggestedOwners { get; set; }

	[ClientCallable]
	internal string[] UnsuggestablePrincipals { get; set; }

	[ClientCallable]
	internal bool IsRegionRestricted { get; set; }

	[ClientCallable]
	internal bool IsWrongPdl { get; set; }
}
