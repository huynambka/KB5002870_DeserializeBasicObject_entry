namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

public enum WcfAuthenticationMode
{
	PassThrough = 0,
	RevertToSelf = 2,
	Credentials = 3,
	WindowsCredentials = 4,
	DigestCredentials = 5
}
