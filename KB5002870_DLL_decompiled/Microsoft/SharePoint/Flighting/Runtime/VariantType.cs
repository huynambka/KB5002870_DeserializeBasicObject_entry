using System;

namespace Microsoft.SharePoint.Flighting.Runtime;

public static class VariantType
{
	public const string Tenant = "tenant";

	public const string User = "user";

	public const string Farm = "farm";

	public const string FarmLabel = "farmlabel";

	public const string UILanguage = "uilanguage";

	[Obsolete("use TenantReleaseTrack")]
	public const string ReleaseTrack = "releasetrack";

	public const string TenantReleaseTrack = "tenantreleasetrack";

	public const string UserReleaseTrack = "userreleasetrack";
}
