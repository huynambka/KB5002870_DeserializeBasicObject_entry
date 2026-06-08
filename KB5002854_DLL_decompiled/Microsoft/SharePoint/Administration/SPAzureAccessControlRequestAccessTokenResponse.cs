namespace Microsoft.SharePoint.Administration;

internal sealed class SPAzureAccessControlRequestAccessTokenResponse
{
	private string m_AccessToken;

	public string Access_Token
	{
		get
		{
			return m_AccessToken;
		}
		set
		{
			m_AccessToken = value;
		}
	}
}
