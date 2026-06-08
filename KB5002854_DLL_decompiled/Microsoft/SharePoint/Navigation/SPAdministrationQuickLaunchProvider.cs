using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAdministrationQuickLaunchProvider : SPNavigationProvider
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNodeCollection GetChildNodes(SiteMapNode parent)
	{
		if (parent == null || parent.Key == null)
		{
			return null;
		}
		SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection();
		SiteMapNode rootNodeCore = ((SiteMapProvider)(object)this).GetRootNodeCore();
		SiteMapNode siteMapNode = ((SiteMapProvider)(object)this).FindSiteMapNode("sid:1001");
		if (rootNodeCore != null && rootNodeCore.Key.Equals(parent.Key, StringComparison.OrdinalIgnoreCase))
		{
			siteMapNodeCollection.Add(siteMapNode);
		}
		else if (parent.Key.Equals(siteMapNode.Key, StringComparison.OrdinalIgnoreCase))
		{
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			List<SPCustomActionGroupElement> list = availableProvider.QueryForCustomActionGroups(((SPNavigationProvider)this).Web, "Web", "Microsoft.SharePoint.Administration.Default");
			SPAdministrationPermissionsValidator sPAdministrationPermissionsValidator = new SPAdministrationPermissionsValidator();
			foreach (SPCustomActionGroupElement item in list)
			{
				if (sPAdministrationPermissionsValidator.ValidateCustomActionGroup(item))
				{
					siteMapNodeCollection.Add(new SiteMapNode((SiteMapProvider)(object)this, ((SPElementDefinition)item).Id, item.ServerRelativeUrlAction, item.Title, item.Description));
				}
			}
		}
		return siteMapNodeCollection;
	}
}
