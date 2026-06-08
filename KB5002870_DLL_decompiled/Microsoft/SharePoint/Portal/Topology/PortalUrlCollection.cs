using System;
using System.Collections;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PortalUrlCollection : TopologyObjectCollectionBase
{
	private SPAlternateUrlCollectionManager m_UrlManager;

	public PortalUrl this[Guid portalUrlId]
	{
		get
		{
			SPAlternateUrlCollection value = ((SPPersistedObjectCollection<SPAlternateUrlCollection>)(object)m_UrlManager).GetValue<SPAlternateUrlCollection>(portalUrlId);
			if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
			{
				return null;
			}
			return new PortalUrl(base.TopologyManager, value);
		}
	}

	public PortalUrl this[Uri url]
	{
		get
		{
			SPAlternateUrl val = m_UrlManager.LookupAlternateUrl(url);
			if (val == null || (SPPersistedObject)null == (SPPersistedObject)(object)val.Collection)
			{
				return null;
			}
			return new PortalUrl(base.TopologyManager, val.Collection);
		}
	}

	internal PortalUrlCollection(TopologyManager tm)
		: base(tm)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new ApplicationException("Farm is not properly configured.");
		}
		m_UrlManager = local.AlternateUrlCollections;
	}

	protected override SqlDataReader InitializeSqlCollection()
	{
		throw new NotSupportedException();
	}

	protected override object CreateSqlCollectionItem(SqlDataReader dr)
	{
		throw new NotSupportedException();
	}

	protected override IEnumerator InitializeCollection()
	{
		foreach (SPAlternateUrlCollection item in (SPPersistedObjectCollection<SPAlternateUrlCollection>)(object)m_UrlManager)
		{
			yield return item;
		}
	}

	protected override object CreateCollectionItem(object obj)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return new PortalUrl(base.TopologyManager, (SPAlternateUrlCollection)obj);
	}

	public PortalUrl Add(PortalUrl portalUrl)
	{
		if (portalUrl == null)
		{
			throw new ArgumentNullException("portalUrl");
		}
		portalUrl.TopologyManager = base.TopologyManager;
		portalUrl.Commit();
		return portalUrl;
	}

	public void Remove(Guid portalUrlId)
	{
		if (Guid.Empty == portalUrlId)
		{
			throw new ArgumentException("Value cannot be Guid.Empty.", "portalUrlId");
		}
		((SPPersistedChildCollection<SPAlternateUrlCollection>)(object)m_UrlManager).Remove(portalUrlId);
	}
}
