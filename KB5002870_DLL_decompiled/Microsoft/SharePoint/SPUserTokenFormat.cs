namespace Microsoft.SharePoint;

internal static class SPUserTokenFormat
{
	internal const int TokenHeaderSize = 40;

	internal const int FieldOffsetTokenSize = 8;

	internal const int FieldOffsetMagicNumber = 12;

	internal const int FieldOffsetAuthenticationMode = 16;

	internal const int FieldOffsetSidSize = 20;

	internal const int FieldOffsetGroupsSize = 24;

	internal const int FieldOffsetAppPrincipalType = 32;

	internal const int FieldOffsetAppPrincipalSize = 36;
}
