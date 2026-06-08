namespace Microsoft.SharePoint.SoapServer;

public struct LoginResult
{
	public string CookieName;

	public LoginErrorCode ErrorCode;

	public int TimeoutSeconds;
}
