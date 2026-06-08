using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDeletedSiteCollection : SPBaseCollection
{
	private enum CollectionType
	{
		SitePath,
		SiteId,
		Query
	}

	private SPWebApplication m_wa;

	private SPConfigurationDatabase m_dbCfg;

	private string m_sitePath;

	private Guid m_siteId = Guid.Empty;

	private SPDeletedSiteQuery m_query;

	private CollectionType m_ct;

	private int m_rowLimit = 100;

	private bool m_bIsDirty = true;

	private int m_count;

	private ArrayList m_rgsli;

	internal override bool IsDirty => m_bIsDirty;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			InitCollection();
			return m_count;
		}
	}

	public int RowLimit
	{
		get
		{
			return m_rowLimit;
		}
		set
		{
			if (m_rowLimit != value)
			{
				m_rowLimit = value;
				m_bIsDirty = true;
			}
		}
	}

	public SPDeletedSite this[int iIndex]
	{
		get
		{
			InitCollection();
			if (iIndex < 0 || iIndex >= m_count)
			{
				throw new ArgumentOutOfRangeException();
			}
			SPDeletedSiteLookupInfo sPDeletedSiteLookupInfo = (SPDeletedSiteLookupInfo)m_rgsli[iIndex];
			SPContentDatabase db = m_wa.ContentDatabases[sPDeletedSiteLookupInfo.DatabaseId];
			return new SPDeletedSite(db, sPDeletedSiteLookupInfo);
		}
	}

	internal SPDeletedSiteCollection(SPWebApplication wa, string sitePath)
	{
		m_wa = wa;
		m_dbCfg = wa.Farm.ConfigurationDatabase;
		m_sitePath = sitePath;
		m_ct = CollectionType.SitePath;
	}

	internal SPDeletedSiteCollection(SPWebApplication wa, Guid siteId)
	{
		m_wa = wa;
		m_dbCfg = wa.Farm.ConfigurationDatabase;
		m_siteId = siteId;
		m_ct = CollectionType.SiteId;
	}

	internal SPDeletedSiteCollection(SPWebApplication wa, SPDeletedSiteQuery query)
	{
		m_wa = wa;
		m_dbCfg = wa.Farm.ConfigurationDatabase;
		m_query = query;
		m_ct = CollectionType.Query;
	}

	internal void InitCollection()
	{
		if (!m_bIsDirty)
		{
			return;
		}
		if (!m_dbCfg.IsSiteRestoreCapable)
		{
			m_count = 0;
			m_bIsDirty = false;
			return;
		}
		if (m_ct == CollectionType.SitePath)
		{
			m_rgsli = m_dbCfg.GetDeletedSites(m_wa, m_sitePath, m_rowLimit);
		}
		else if (m_ct == CollectionType.SiteId)
		{
			m_rgsli = m_dbCfg.GetDeletedSites(m_wa, m_siteId, m_rowLimit);
		}
		else
		{
			m_rgsli = m_dbCfg.GetDeletedSites(m_wa, m_query.SiteSubscriptionId, m_query.PathLike, m_query.From, m_query.To, m_query.SiteId, m_rowLimit);
		}
		m_count = ((m_rgsli != null) ? m_rgsli.Count : 0);
		m_bIsDirty = false;
	}

	internal override object ItemAtIndex(int rowIndex)
	{
		return this[rowIndex];
	}

	internal override void Undirty()
	{
		InitCollection();
	}
}
