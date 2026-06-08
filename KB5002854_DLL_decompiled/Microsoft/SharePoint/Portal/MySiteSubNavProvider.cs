using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class MySiteSubNavProvider : SPNavigationProvider
{
	private const string CURRENTNODE = "MySiteSubNavProvider_CurrentNode";

	private static SiteMapNode Current
	{
		get
		{
			return (SiteMapNode)_GetContextValue("MySiteSubNavProvider_CurrentNode");
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["MySiteSubNavProvider_CurrentNode"] = value;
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

	private static object _GetContextValue(string key)
	{
		if (HttpContext.Current == null)
		{
			return null;
		}
		return HttpContext.Current.Items[key];
	}

	public override SiteMapNodeCollection GetChildNodes(SiteMapNode parent)
	{
		if (parent == null)
		{
			return null;
		}
		SiteMapNodeCollection siteMapNodeCollection = null;
		if (parent.Key == ((SiteMapProvider)(object)this).GetRootNodeCore().Key)
		{
			UserProfile ownerProfile = IdentityControl.GetOwnerProfile(HttpContext.Current.Handler as Page, ((SPNavigationProvider)this).Web);
			if (ownerProfile != null)
			{
				siteMapNodeCollection = new SiteMapNodeCollection();
				foreach (SiteMapNode childNode in ((SPNavigationProvider)this).GetChildNodes(parent))
				{
					string text = UrlUtility.SafeAppendQueryStringParameter(childNode.Url, "accountname", (string)ownerProfile["AccountName"].Value);
					SiteMapNode siteMapNode2 = new SiteMapNode((SiteMapProvider)(object)this, text, text, childNode.Title, childNode.Title);
					siteMapNodeCollection.Add(siteMapNode2);
					if (SPAlternateUrl.ContextUri.AbsolutePath.ToUpperInvariant().Contains(Path.GetFileName(childNode.Url).ToUpperInvariant()))
					{
						Current = siteMapNode2;
					}
				}
			}
		}
		return siteMapNodeCollection;
	}
}
