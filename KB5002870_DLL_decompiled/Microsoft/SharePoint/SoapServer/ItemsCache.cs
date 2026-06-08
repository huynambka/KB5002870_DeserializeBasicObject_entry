using System;

namespace Microsoft.SharePoint.SoapServer;

internal class ItemsCache
{
	private string m_strListID;

	private string m_strViewID;

	private SPBaseImpl m_baseImpl;

	private SPList m_List;

	private SPView m_View;

	private SPWeb m_Web;

	public SPList List
	{
		get
		{
			if (m_List == null)
			{
				if (m_Web != null)
				{
					m_List = m_baseImpl.GetSPList(m_Web, m_strListID);
				}
				else
				{
					m_List = m_baseImpl.GetSPList(m_strListID);
				}
			}
			return m_List;
		}
	}

	public SPView View
	{
		get
		{
			if (m_View == null)
			{
				m_View = m_baseImpl.GetSPView(List, m_strViewID);
			}
			return m_View;
		}
	}

	internal SPWeb Web
	{
		get
		{
			return m_Web;
		}
		set
		{
			m_Web = value;
		}
	}

	public ItemsCache(SPBaseImpl baseImpl, string strListID, string strViewID)
		: this(baseImpl, strListID, strViewID, null)
	{
	}

	public ItemsCache(SPBaseImpl baseImpl, string strListID, string strViewID, SPWeb web)
	{
		if (baseImpl == null || strListID == null || strListID == "")
		{
			throw new ArgumentException();
		}
		m_baseImpl = baseImpl;
		m_strListID = strListID;
		m_strViewID = strViewID;
		m_Web = web;
	}
}
