using System;
using System.Collections;
using System.Data.SqlClient;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PortalSiteCollection : TopologyObjectCollectionBase
{
	private VirtualServer m_VirtualServer;

	public PortalSite this[Guid siteId]
	{
		get
		{
			PortalSite result = null;
			if (Guid.Empty != siteId)
			{
				SPSite val = TeamSiteCollection.GetSite(base.Farm, siteId);
				try
				{
					if (val != null && UriFormatter.FormatRelativeUri(val.ServerRelativeUrl) == "/")
					{
						result = new PortalSite(base.TopologyManager, val);
						val = null;
					}
				}
				finally
				{
					if (val != null)
					{
						val.Close();
					}
				}
			}
			return result;
		}
	}

	public PortalSite this[Uri siteUrl]
	{
		get
		{
			if (null == siteUrl)
			{
				throw new ArgumentNullException("siteUrl");
			}
			PortalSite result = null;
			if ("/" == UriFormatter.FormatRelativeUri(siteUrl.AbsolutePath))
			{
				SPSite val = TeamSiteCollection.GetSite(base.Farm, siteUrl);
				try
				{
					if (val != null)
					{
						result = new PortalSite(base.TopologyManager, val);
						val = null;
					}
				}
				finally
				{
					if (val != null)
					{
						val.Close();
					}
				}
			}
			return result;
		}
	}

	internal PortalSiteCollection(TopologyManager tm)
		: base(tm)
	{
		m_VirtualServer = null;
	}

	internal PortalSiteCollection(TopologyManager tm, VirtualServer virtualServer)
		: base(tm)
	{
		if (virtualServer == null)
		{
			throw new ArgumentNullException("virtualServer");
		}
		m_VirtualServer = virtualServer;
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
		if (m_VirtualServer == null)
		{
			SPWebService spWssService = ((SPPersistedObjectCollection<SPService>)(object)base.Farm.Services).GetValue<SPWebService>();
			if (!((SPPersistedObject)null != (SPPersistedObject)(object)spWssService))
			{
				yield break;
			}
			{
				foreach (SPWebApplication spWssWebApplication in (SPPersistedObjectCollection<SPWebApplication>)(object)spWssService.WebApplications)
				{
					SPSite spSite = spWssWebApplication.Sites["/"];
					if (spSite != null)
					{
						if (IsValidSite(spSite))
						{
							yield return spSite;
						}
						else
						{
							spSite.Close();
						}
					}
				}
				yield break;
			}
		}
		SPWebApplication spWssWebApplication2 = m_VirtualServer.WebApplication;
		if (!((SPPersistedObject)null != (SPPersistedObject)(object)spWssWebApplication2))
		{
			yield break;
		}
		SPSite spSite2 = spWssWebApplication2.Sites["/"];
		if (spSite2 != null)
		{
			if (IsValidSite(spSite2))
			{
				yield return spSite2;
			}
			else
			{
				spSite2.Close();
			}
		}
	}

	protected override object CreateCollectionItem(object spSite)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return new PortalSite(base.TopologyManager, (SPSite)spSite);
	}

	public PortalSite Add(PortalSite portalSite)
	{
		if (portalSite == null)
		{
			throw new ArgumentNullException("portalSite");
		}
		portalSite.TopologyManager = base.TopologyManager;
		portalSite.Commit();
		return portalSite;
	}

	public void Remove(Guid siteId)
	{
		if (Guid.Empty == siteId)
		{
			throw new ArgumentException("Value cannot be Guid.Empty.", "siteId");
		}
		SPSite site = TeamSiteCollection.GetSite(base.Farm, siteId);
		if (site != null)
		{
			site.Delete();
		}
	}

	private static bool IsValidSite(SPSite site)
	{
		Guid guid = Guid.Empty;
		if (site != null)
		{
			try
			{
				guid = site.ID;
			}
			catch (FileNotFoundException)
			{
			}
		}
		return Guid.Empty != guid;
	}
}
