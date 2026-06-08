namespace Microsoft.SharePoint.ApplicationServices;

internal static class SPOAuthErrorCategory
{
	public const string InvalidRequest = "invalid_request";

	public const string InvalidClient = "invalid_client";

	public const string InvalidGrant = "invalid_grant";

	public const string UnauthorizedClient = "unauthorized_client";

	public const string UnauthorizedGrantType = "unsupported_grant_type";

	public const string InvalidScope = "invalid_scope";

	public const string PolicyEnforced = "policy_enforced";
}
