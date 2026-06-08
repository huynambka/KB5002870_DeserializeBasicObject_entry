namespace Microsoft.SharePoint;

public sealed class SPSiteAppPrincipalInfo
{
	private int m_id;

	private string m_identityClaim;

	private string m_displayName;

	public int Id => m_id;

	public string EncodedIdentityClaim => m_identityClaim;

	public string DisplayName => m_displayName;

	internal SPSiteAppPrincipalInfo(int id, string identityClaim, string displayName)
	{
		m_id = id;
		m_identityClaim = identityClaim;
		m_displayName = displayName;
	}
}
