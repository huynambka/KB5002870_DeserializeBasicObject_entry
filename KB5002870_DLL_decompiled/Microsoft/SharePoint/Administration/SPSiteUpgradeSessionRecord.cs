using System;

namespace Microsoft.SharePoint.Administration;

internal class SPSiteUpgradeSessionRecord
{
	private Guid m_SiteId;

	private Guid m_SessionId;

	public Guid SiteId
	{
		get
		{
			return m_SiteId;
		}
		set
		{
			m_SiteId = value;
		}
	}

	public Guid SessionId
	{
		get
		{
			return m_SessionId;
		}
		set
		{
			m_SessionId = value;
		}
	}

	public SPSiteUpgradeSessionRecord()
	{
		m_SiteId = Guid.Empty;
		m_SessionId = Guid.Empty;
	}
}
