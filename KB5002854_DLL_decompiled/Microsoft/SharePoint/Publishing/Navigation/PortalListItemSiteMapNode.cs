using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PortalListItemSiteMapNode : CachedObjectSiteMapNode
{
	internal ICachedListItem CachedListItem => (ICachedListItem)base.CachedObject;

	public new object this[string index]
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return CachedListItem[index];
		}
	}

	public object this[Guid index] => CachedListItem[index];

	internal PortalListItemSiteMapNode(PortalWebSiteMapNode webNode, ICachedListItem cachedListItem)
		: base(webNode, cachedListItem)
	{
	}
}
