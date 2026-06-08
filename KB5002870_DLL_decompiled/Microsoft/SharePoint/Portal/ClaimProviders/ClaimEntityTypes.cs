using System;

namespace Microsoft.SharePoint.Portal.ClaimProviders;

public static class ClaimEntityTypes
{
	public static string AudienceEntityType => "Audience";

	[Obsolete("This property is no longer supported.")]
	public static string OrganizationEntityType => "Organization";
}
