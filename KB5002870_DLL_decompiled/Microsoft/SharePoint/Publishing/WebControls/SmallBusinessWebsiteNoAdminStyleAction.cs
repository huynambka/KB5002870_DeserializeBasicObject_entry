using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SmallBusinessWebsiteNoAdminStyleAction : Control
{
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		SPContext current = SPContext.Current;
		if (Page != null && HttpContext.Current != null && Page.Master != null && current.Site != null && current.Site.RootWeb != null && current.Site.RootWeb.MasterUrl != null && Page.Master.AppRelativeVirtualPath != null && Page.Master.AppRelativeVirtualPath.ToUpperInvariant().Contains(SPContext.Current.Site.RootWeb.MasterUrl.ToUpperInvariant()) && (current.List == null || current.List.TemplateFeatureId != WssFeatureIds.Blog))
		{
			HttpContext.Current.Items.Add("ThemeOverride", "none");
		}
	}
}
