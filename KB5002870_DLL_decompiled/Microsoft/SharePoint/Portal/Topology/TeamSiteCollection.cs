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
public class TeamSiteCollection : TopologyObjectCollectionBase
{
	public TeamSite this[Guid siteId]
	{
		get
		{
			TeamSite result = null;
			SPSite site = GetSite(base.Farm, siteId);
			if (site != null)
			{
				result = new TeamSite(base.TopologyManager, site);
			}
			return result;
		}
	}

	internal TeamSiteCollection(TopologyManager tm)
		: base(tm)
	{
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
		SPGlobalAdmin spGlobalAdmin = new SPGlobalAdmin();
		try
		{
			foreach (SPVirtualServer item in (SPBaseCollection)spGlobalAdmin.VirtualServers)
			{
				SPVirtualServer spVirtualServer = item;
				foreach (SPSite item2 in (SPBaseCollection)spVirtualServer.Sites)
				{
					yield return (object)item2;
				}
			}
		}
		finally
		{
			spGlobalAdmin.Close();
		}
	}

	protected override object CreateCollectionItem(object spSite)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return new TeamSite(base.TopologyManager, (SPSite)spSite);
	}

	public TeamSite Add(TeamSite teamSite)
	{
		throw new NotSupportedException();
	}

	public void Remove(Guid siteId)
	{
		if (Guid.Empty == siteId)
		{
			throw new ArgumentException("Value cannot be Guid.Empty.", "siteId");
		}
		SPSite site = GetSite(base.Farm, siteId);
		try
		{
			if (site != null)
			{
				site.Delete();
			}
		}
		finally
		{
			site.Close();
		}
	}

	internal static SPSite GetSite(SPFarm farm, Guid siteId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		SPSite val = null;
		if (Guid.Empty != siteId)
		{
			string text = null;
			try
			{
				val = new SPSite(siteId);
				text = val.ServerRelativeUrl;
			}
			catch (FileNotFoundException)
			{
			}
			if (val != null && text == null)
			{
				val.Close();
				val = null;
			}
		}
		return val;
	}

	internal static SPSite GetSite(SPFarm farm, Uri siteUri)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		SPSite val = null;
		if (null != siteUri)
		{
			Guid guid = Guid.Empty;
			try
			{
				val = new SPSite(siteUri.AbsoluteUri);
				guid = val.ID;
			}
			catch (FileNotFoundException)
			{
			}
			if (val != null && Guid.Empty == guid)
			{
				val.Close();
				val = null;
			}
		}
		return val;
	}
}
