namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal class CWeb
{
	public string m_strUrl;

	public string m_strMetadataXml;

	public sSecurityUser[] m_users;

	public string m_strWebsXml;

	public string m_strListsXml;

	private bool m_fIsAllUsersNT = true;

	public bool m_fEnumerate;

	public sPermission3[] m_Permissions;

	public bool IsAllUsersNT
	{
		get
		{
			return m_fIsAllUsersNT;
		}
		set
		{
			m_fIsAllUsersNT = value;
		}
	}

	public void Reset()
	{
		m_strUrl = null;
		m_strMetadataXml = null;
		m_fEnumerate = false;
	}
}
