using System;

namespace Microsoft.SharePoint.Portal.ClaimProviders;

public static class ClaimTypes
{
	public static string AudienceClaimType => "http://schemas.microsoft.com/sharepoint/2009/08/claims/audienceid";

	[Obsolete("This property is no longer supported.")]
	public static string OrganizationClaimType => "http://schemas.microsoft.com/sharepoint/2009/08/claims/organizationid";
}
