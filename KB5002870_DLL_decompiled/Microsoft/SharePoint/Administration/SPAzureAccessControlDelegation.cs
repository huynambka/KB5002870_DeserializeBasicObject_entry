namespace Microsoft.SharePoint.Administration;

internal sealed class SPAzureAccessControlDelegation
{
	private string m_ClientId;

	private string m_NameId;

	private string m_IdentityProvider;

	private string m_AuthorizationCode;

	public string ClientId
	{
		get
		{
			return m_ClientId;
		}
		set
		{
			m_ClientId = value;
		}
	}

	public string NameId
	{
		get
		{
			return m_NameId;
		}
		set
		{
			m_NameId = value;
		}
	}

	public string IdentityProvider
	{
		get
		{
			return m_IdentityProvider;
		}
		set
		{
			m_IdentityProvider = value;
		}
	}

	public string AuthorizationCode
	{
		get
		{
			return m_AuthorizationCode;
		}
		set
		{
			m_AuthorizationCode = value;
		}
	}
}
