using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Social;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class MySiteSitesPageStaticProvider : SPNavigationProvider
{
	private const string CURRENTNODE = "MySiteSitesPageStaticProvider_CurrentNode";

	private static SiteMapNode Current
	{
		get
		{
			return (SiteMapNode)_GetContextValue("MySiteSitesPageStaticProvider_CurrentNode");
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["MySiteSitesPageStaticProvider_CurrentNode"] = value;
			}
		}
	}

	public override SiteMapNode CurrentNode
	{
		get
		{
			if (Current == null)
			{
				((SiteMapProvider)(object)this).GetRootNodeCore();
			}
			return Current;
		}
	}

	protected override bool IsEditable => false;

	private static object _GetContextValue(string key)
	{
		if (HttpContext.Current == null)
		{
			return null;
		}
		return HttpContext.Current.Items[key];
	}

	private void AddStaticNode(SiteMapNodeCollection children, string nodeUrl, string title)
	{
		SiteMapNode siteMapNode = new SiteMapNode((SiteMapProvider)(object)this, nodeUrl, nodeUrl, title, title);
		children.Add(siteMapNode);
		if (SPAlternateUrl.ContextUri.AbsolutePath.ToUpperInvariant().Contains(nodeUrl.ToUpperInvariant()))
		{
			Current = siteMapNode;
		}
	}

	public override SiteMapNodeCollection GetChildNodes(SiteMapNode parent)
	{
		if (parent == null || SPContext.Current == null || SPContext.Current.Web == null)
		{
			return null;
		}
		SiteMapNodeCollection siteMapNodeCollection = null;
		SPWeb web = SPContext.Current.Web;
		checked
		{
			if (parent.Key == ((SiteMapProvider)(object)this).GetRootNodeCore().Key)
			{
				siteMapNodeCollection = new SiteMapNodeCollection();
				string localizedString;
				if (YammerSwitch.IsEnabled)
				{
					localizedString = SPUtility.GetLocalizedString("$Resources:spscore,GlobalQuickLaunch_Default_Text;", "spscore", (uint)CultureInfo.CurrentUICulture.LCID);
					AddStaticNode(siteMapNodeCollection, "/default.aspx", localizedString);
				}
				string nodeUrl = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "/Social/Sites.aspx");
				localizedString = SPUtility.GetLocalizedString("$Resources:spscore,ContentFollowingOnet_Views_FollowedSitesDisplayName;", "spscore", (uint)CultureInfo.CurrentUICulture.LCID);
				AddStaticNode(siteMapNodeCollection, nodeUrl, localizedString);
			}
			return siteMapNodeCollection;
		}
	}
}
