namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

public enum ODataAuthenticationMode
{
	PassThrough,
	RevertToSelf,
	Credentials,
	WindowsCredentials,
	DigestCredentials,
	ClientCertificate,
	Anonymous
}
