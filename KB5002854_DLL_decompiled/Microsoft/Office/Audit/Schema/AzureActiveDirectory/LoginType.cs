namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory;

public enum LoginType
{
	Other = -1,
	InitialAuth = 1,
	CookieCopy = 2,
	SilentReAuth = 3
}
