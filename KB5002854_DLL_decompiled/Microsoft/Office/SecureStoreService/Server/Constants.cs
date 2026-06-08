namespace Microsoft.Office.SecureStoreService.Server;

internal class Constants
{
	public const string ElementClaims = "Claims";

	public const string ElementClaim = "Claim";

	public const string ElementFields = "Fields";

	public const string ElementField = "Field";

	public const string AttributeClaimType = "claimType";

	public const string AttributeClaimIssuer = "claimIssuer";

	public const string AttributeClaimValue = "claimValue";

	public const string AttributeClaimHash = "claimHash";

	public const string AttributeFieldId = "id";

	public const string AttributeFieldName = "name";

	public const string AttributeFieldIsMasked = "ismasked";

	public const string AttributeFieldCredentialType = "credentialtype";

	public const int ApplicationNameLength = 256;

	public const int ClaimIssuerLength = 2084;

	public const int ClaimTypeLength = 2084;

	public const int ClaimValueLength = 2048;

	public const int ClaimValueHashLength = 32;

	public const int EncryptedClaimHashLength = 2048;

	public const int CredentialManagementUrlLength = 2084;

	public const int EmailLength = 128;

	public const int FieldLength = 256;

	public const int FieldNameLength = 256;

	public const int FriendlyNameLength = 256;

	public const int ChangeKeyStatusStateLength = 48;

	public const int ChangeKeyStatusMessageLength = 512;

	public const int ChangeKeyStatusDetailsLength = 2084;

	public const int ChangeKeyStatusKeyIdLength = 48;

	public const int SqlMaxRetryCount = 3;

	public const int ConnectionSettingsNameLength = 256;

	public const int ConnectionSettingsDescriptionLength = 1024;

	public const int ConnectionSettingsTargetLength = 2084;

	public const int ConnectionSettingsTypeLength = 256;

	public const int ConnectionSettingsAuthenticationModeLength = 256;

	public const int ConnectionSettingsPropertiesLength = 4000;

	public const int ConnectionSettingsSSOIdLength = 1024;
}
