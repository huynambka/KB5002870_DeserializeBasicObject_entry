using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class UserPropertyNames
{
	public const string Email = "Email";

	public const string IsEmailAuthenticationGuestUser = "IsEmailAuthenticationGuestUser";

	public const string IsShareByEmailGuestUser = "IsShareByEmailGuestUser";

	public const string IsSiteAdmin = "IsSiteAdmin";

	public const string UserId = "UserId";
}
