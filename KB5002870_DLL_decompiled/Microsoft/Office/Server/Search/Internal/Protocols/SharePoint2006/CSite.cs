using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal class CSite
{
	public string m_strUrl;

	public string m_strMetadataXml;

	public Dictionary<string, sSecurityUser[]> m_htUserInGroups = new Dictionary<string, sSecurityUser[]>();

	public List<sSecurityGroup> m_liGroups = new List<sSecurityGroup>();

	private bool m_fIsAllUsersNT = true;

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
		m_htUserInGroups.Clear();
		m_liGroups.Clear();
	}
}
