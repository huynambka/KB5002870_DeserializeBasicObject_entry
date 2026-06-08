namespace Microsoft.SharePoint.ApplicationServices;

internal enum SPIncomingOAuthIdentityType
{
	NotSet,
	UserOnly,
	ApplicationOnly,
	UserAndApplication,
	AnonymousUser,
	AnonymousUserAndApplication
}
