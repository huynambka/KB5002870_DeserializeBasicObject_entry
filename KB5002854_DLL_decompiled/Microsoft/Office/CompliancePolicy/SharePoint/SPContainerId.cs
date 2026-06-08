using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPContainerId
{
	internal const int LatestVersion = 1;

	internal const int LowestSupportedVersion = 1;

	public SPContainerType ContainerType { get; internal set; }

	public int Version { get; internal set; }

	public string Title { get; internal set; }

	public Guid TenantId { get; internal set; }

	public Guid SiteId { get; internal set; }

	public Uri SiteUrl { get; internal set; }

	public Guid WebId { get; internal set; }

	public Guid ListId { get; internal set; }

	internal SPContainerId()
	{
	}

	public static SPContainerId CreateFromList(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		SPContainerId sPContainerId = new SPContainerId();
		sPContainerId.ContainerType = SPContainerType.List;
		sPContainerId.Version = 1;
		sPContainerId.Title = list.Title;
		sPContainerId.ListId = list.ID;
		sPContainerId.WebId = list.ParentWeb.ID;
		sPContainerId.SiteId = list.ParentWeb.Site.ID;
		sPContainerId.SiteUrl = new Uri(list.ParentWeb.Site.Url);
		sPContainerId.TenantId = ((list.ParentWeb.Site.SiteSubscription != null) ? list.ParentWeb.Site.SiteSubscription.Id.Id : Guid.Empty);
		return sPContainerId;
	}

	public static SPContainerId CreateFromWeb(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPContainerId sPContainerId = new SPContainerId();
		sPContainerId.ContainerType = SPContainerType.Web;
		sPContainerId.Version = 1;
		sPContainerId.Title = web.Title;
		sPContainerId.WebId = web.ID;
		sPContainerId.SiteId = web.Site.ID;
		sPContainerId.SiteUrl = new Uri(web.Site.Url);
		sPContainerId.TenantId = ((web.Site.SiteSubscription != null) ? web.Site.SiteSubscription.Id.Id : Guid.Empty);
		return sPContainerId;
	}

	public static SPContainerId CreateFromSite(SPSite site)
	{
		return CreateFromSite(site, bIncludeTitle: false);
	}

	internal static SPContainerId CreateFromSite(SPSite site, bool bIncludeTitle)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPContainerId sPContainerId = new SPContainerId();
		sPContainerId.ContainerType = SPContainerType.Site;
		sPContainerId.Version = 1;
		sPContainerId.Title = (bIncludeTitle ? site.RootWeb.Title : null);
		sPContainerId.SiteId = site.ID;
		sPContainerId.SiteUrl = new Uri(site.Url);
		sPContainerId.TenantId = ((site.SiteSubscription != null) ? site.SiteSubscription.Id.Id : Guid.Empty);
		return sPContainerId;
	}

	public static SPContainerId Create(string containerId)
	{
		return SPComplianceUtility.DeSerializeSPContainerId(containerId);
	}

	public override string ToString()
	{
		return Serialize();
	}

	public string Serialize()
	{
		return SPComplianceUtility.SerializeSPContainerId(this);
	}
}
