using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteMapProvider : SiteMapProvider
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Initialize(string name, NameValueCollection attributes)
	{
		base.Initialize(name, attributes);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNode(string rawUrl)
	{
		SiteMapNode result = null;
		if (rawUrl == null)
		{
			throw new ArgumentNullException();
		}
		SPWeb currentContextWeb = GetCurrentContextWeb();
		if (currentContextWeb != null)
		{
			result = ((!(currentContextWeb.Url == rawUrl)) ? currentContextWeb.GetWebAncestorByUrl(this, rawUrl) : SPContentMapProvider.CreateWebNode(this, currentContextWeb, SPSiteMapNodeType.WebAncestor));
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNode(HttpContext context)
	{
		SiteMapNode result = null;
		if (context == null)
		{
			throw new ArgumentNullException();
		}
		SPWeb contextWeb = SPControl.GetContextWeb(context);
		if (contextWeb != null)
		{
			result = contextWeb.GetFirstUniqueNavWebNode(this);
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNodeFromKey(string key)
	{
		SiteMapNode result = null;
		if (key == null)
		{
			throw new ArgumentNullException();
		}
		SPWeb currentContextWeb = GetCurrentContextWeb();
		if (currentContextWeb != null)
		{
			result = ((!(key == currentContextWeb.ID.ToString())) ? currentContextWeb.GetWebAncestorById(this, key) : SPContentMapProvider.CreateWebNode(this, currentContextWeb, SPSiteMapNodeType.WebAncestor));
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode GetParentNode(SiteMapNode node)
	{
		SiteMapNode siteMapNode = null;
		SPWeb sPWeb = null;
		if (node == null)
		{
			throw new ArgumentNullException();
		}
		sPWeb = GetCurrentContextWeb();
		if (sPWeb == null)
		{
			return null;
		}
		bool bInContextWeb = true;
		siteMapNode = sPWeb.GetWebAncestorParent(this, node, ref bInContextWeb);
		if (siteMapNode == null && !bInContextWeb)
		{
			SPWeb sPWeb2 = OpenWebById(sPWeb, node.Key);
			if (sPWeb2 != null)
			{
				if (sPWeb2.ParentWeb != null)
				{
					siteMapNode = SPContentMapProvider.CreateWebNode(this, sPWeb2.ParentWeb, SPSiteMapNodeType.WebAncestor);
				}
				sPWeb2.Close();
			}
		}
		return siteMapNode;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException();
		}
		SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection();
		SPWeb currentContextWeb = GetCurrentContextWeb();
		if (currentContextWeb != null)
		{
			SPWeb sPWeb = null;
			SPWebCollection sPWebCollection = null;
			if (node.Key == currentContextWeb.ID.ToString())
			{
				sPWebCollection = currentContextWeb.GetSubwebsForCurrentUser();
			}
			else
			{
				sPWeb = OpenWebById(currentContextWeb, node.Key);
				if (sPWeb != null)
				{
					sPWebCollection = sPWeb.GetSubwebsForCurrentUser();
				}
			}
			foreach (SPWeb item in sPWebCollection)
			{
				SiteMapNode value = SPContentMapProvider.CreateWebNode(this, item, SPSiteMapNodeType.WebAncestor);
				siteMapNodeCollection.Add(value);
			}
			sPWeb?.Close();
		}
		return siteMapNodeCollection;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override SiteMapNode GetRootNodeCore()
	{
		SiteMapNode result = null;
		SPWeb currentContextWeb = GetCurrentContextWeb();
		if (currentContextWeb != null)
		{
			result = ((!currentContextWeb.IsRootWeb) ? SPContentMapProvider.CreateWebNode(this, currentContextWeb.Site.RootWeb, SPSiteMapNodeType.WebAncestor) : SPContentMapProvider.CreateWebNode(this, currentContextWeb, SPSiteMapNodeType.WebAncestor));
		}
		return result;
	}

	private static SPWeb GetCurrentContextWeb()
	{
		return SPControl.GetContextWeb(HttpContext.Current);
	}

	private static SPWeb OpenWebById(SPWeb webContext, string strId)
	{
		return webContext.Site.OpenWeb(new Guid(strId));
	}
}
