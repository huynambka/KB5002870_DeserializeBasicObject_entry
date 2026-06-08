namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory;

public enum CredentialType
{
	Other = -1,
	Password = 0,
	MobilePhone = 1,
	SecretQuestion = 2,
	SecurePin = 3,
	SecurePinReset = 4,
	EasyID = 11,
	PasswordIndexCredentialType = 14,
	Device = 16,
	ForeignRealmIndex = 17
}
