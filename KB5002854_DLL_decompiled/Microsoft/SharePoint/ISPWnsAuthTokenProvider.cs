namespace Microsoft.SharePoint;

internal interface ISPWnsAuthTokenProvider
{
	string GetAuthorizationToken();

	void ClearAuthorizationToken(string strToken);
}
