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
public class PortalListSiteMapNode : CachedObjectSiteMapNode
{
	internal ICachedList CachedList => (ICachedList)base.CachedObject;

	public string RootFolderUrl => CachedList.RootFolderPath.DecodedUrl;

	public SPListTemplateType ListTemplateType => CachedList.ListTemplateType;

	internal PortalListSiteMapNode(PortalWebSiteMapNode webNode, ICachedList cachedList)
		: base(webNode, cachedList)
	{
	}

	public string GetQueryForView(Guid viewId)
	{
		return CachedList.GetQueryForView(viewId);
	}
}
