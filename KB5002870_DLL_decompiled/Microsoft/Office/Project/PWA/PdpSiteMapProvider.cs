using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PdpSiteMapProvider : SPNavigationProvider
{
	private LocalizedSiteMapInfo _pdpcache;

	private SiteMapValue _titleSMV;

	private string _curUrl;

	private int _order;

	public SiteMapNode PreviousNode
	{
		get
		{
			SiteMapNode siteMapNode = null;
			bool flag = false;
			if (((SiteMapProvider)(object)this).CurrentNode.ChildNodes[0].Url != ((SiteMapProvider)(object)this).CurrentNode.Url)
			{
				siteMapNode = ((SiteMapProvider)(object)this).CurrentNode.ChildNodes[0];
			}
			foreach (SiteMapNode childNode in ((SiteMapProvider)(object)this).GetChildNodes(((SiteMapProvider)(object)this).CurrentNode.ChildNodes[0]))
			{
				if (childNode.Key == ((SiteMapProvider)(object)this).CurrentNode.Key)
				{
					flag = true;
					break;
				}
				siteMapNode = childNode;
			}
			if (!flag || siteMapNode == null)
			{
				return null;
			}
			if (((SiteMapProvider)(object)this).IsAccessibleToUser(HttpContext.Current, siteMapNode))
			{
				return siteMapNode;
			}
			return null;
		}
	}

	public SiteMapNode NextNode
	{
		get
		{
			SiteMapNode siteMapNode = null;
			bool flag = false;
			foreach (SiteMapNode childNode in ((SiteMapProvider)(object)this).GetChildNodes(((SiteMapProvider)(object)this).CurrentNode.ChildNodes[0]))
			{
				if (flag)
				{
					siteMapNode = childNode;
					break;
				}
				if (childNode.Key == ((SiteMapProvider)(object)this).CurrentNode.Key)
				{
					flag = true;
				}
			}
			if (siteMapNode == null)
			{
				if (flag || ((SiteMapProvider)(object)this).GetChildNodes(((SiteMapProvider)(object)this).CurrentNode.ChildNodes[0])[0] == null)
				{
					return null;
				}
				siteMapNode = ((SiteMapProvider)(object)this).GetChildNodes(((SiteMapProvider)(object)this).CurrentNode.ChildNodes[0])[0];
			}
			if (((SiteMapProvider)(object)this).IsAccessibleToUser(HttpContext.Current, siteMapNode))
			{
				return siteMapNode;
			}
			return null;
		}
	}

	public override SiteMapNode CurrentNode
	{
		get
		{
			SiteMapNode siteMapNode = ((SiteMapProvider)(object)this).FindSiteMapNode(_curUrl);
			if (siteMapNode == null)
			{
				return null;
			}
			if (((SiteMapProvider)(object)this).IsAccessibleToUser(HttpContext.Current, siteMapNode))
			{
				return siteMapNode;
			}
			return null;
		}
	}

	public override SiteMapNode RootNode => CreateSiteMapNode(_pdpcache.RootNode.Key, _pdpcache.RootNode.ReadUrlForReturnToClient(), _pdpcache.RootNode.Title);

	public PdpSiteMapProvider(string Title)
	{
		_curUrl = HttpContext.Current.Request.RawUrl.ToLowerInvariant();
		_pdpcache = new LocalizedSiteMapInfo(expandedLinks: true);
		_pdpcache.RootNode = new SiteMapValue
		{
			Key = _curUrl,
			Title = "RootNode",
			Url = _curUrl,
			CustomTitle = "RootNode",
			CustomUrl = _curUrl,
			BuiltIn = true,
			Order = _order++
		};
		SiteMapValue siteMapValue = new SiteMapValue
		{
			Key = _curUrl,
			Title = "RootToTitle",
			Url = _curUrl,
			CustomTitle = "RootToTitle",
			CustomUrl = _curUrl,
			BuiltIn = true,
			Order = _order++
		};
		_pdpcache.RootNode.AddChild(siteMapValue);
		_pdpcache.AddToKeyLookup(siteMapValue.Key, siteMapValue);
		SiteMapValue siteMapValue2 = siteMapValue;
		_titleSMV = new SiteMapValue
		{
			Key = "TitleNode",
			Title = Title,
			Url = "",
			CustomTitle = Title,
			BuiltIn = true,
			Order = _order++
		};
		siteMapValue2.AddChild(_titleSMV);
		_pdpcache.AddToKeyLookup(_titleSMV.Key, _titleSMV);
		SiteMapValue siteMapValue3 = new SiteMapValue
		{
			Key = "ProjectWorkspace",
			Title = PJUtility.GetLocalizedString("PDP_GO_TO_WORKSPACE"),
			Url = "javascript:PDPInfrastructure.NavigateWSSPage(0,true)",
			CustomUrl = "javascript:PDPInfrastructure.NavigateWSSPage(0,true)",
			CustomTitle = PJUtility.GetLocalizedString("PDP_GO_TO_WORKSPACE"),
			BuiltIn = true,
			Order = _order++
		};
		siteMapValue2.AddChild(siteMapValue3);
		_pdpcache.AddToKeyLookup(siteMapValue3.Key, siteMapValue3);
	}

	public void AddToTitle(string Title, string Url)
	{
		SiteMapValue siteMapValue = new SiteMapValue();
		siteMapValue.Key = Url;
		siteMapValue.Title = Title;
		siteMapValue.Url = Url;
		siteMapValue.CustomTitle = Title;
		siteMapValue.CustomUrl = Url;
		siteMapValue.BuiltIn = true;
		siteMapValue.Order = _order++;
		SiteMapValue value = siteMapValue;
		if (_titleSMV.Url == null || _titleSMV.Url.Trim().Length == 0)
		{
			_titleSMV.Url = Url;
			_titleSMV.CustomUrl = Url;
		}
		_titleSMV.AddChild(value);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNode(string rawUrl)
	{
		if (string.IsNullOrWhiteSpace(rawUrl))
		{
			throw new ArgumentException("rawUrl cannot be null or empty", "rawUrl");
		}
		SiteMapNode result = null;
		SiteMapValue siteMapValue = _pdpcache.LookupSiteMapValue(rawUrl.ToLowerInvariant());
		if (siteMapValue != null)
		{
			SiteMapNode siteMapNode = CreateSiteMapNode(siteMapValue.Key, siteMapValue.ReadUrlForReturnToClient(), siteMapValue.Title);
			if (((SiteMapProvider)(object)this).IsAccessibleToUser(HttpContext.Current, siteMapNode))
			{
				result = siteMapNode;
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node");
		}
		SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection();
		SiteMapValue siteMapValue = _pdpcache.LookupSiteMapValue(node.Key);
		if (siteMapValue != null)
		{
			List<SiteMapValue> children = siteMapValue.Children;
			children.Sort();
			foreach (SiteMapValue item in children)
			{
				SiteMapNode siteMapNode = CreateSiteMapNode(item.Key, item.ReadUrlForReturnToClient(), item.Title);
				if (((SiteMapProvider)(object)this).IsAccessibleToUser(HttpContext.Current, siteMapNode))
				{
					siteMapNodeCollection.Add(siteMapNode);
				}
			}
		}
		return siteMapNodeCollection;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode GetParentNode(SiteMapNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node");
		}
		SiteMapNode result = null;
		SiteMapValue siteMapValue = _pdpcache.LookupSiteMapValue(node.Key);
		if (((SiteMapProvider)(object)this).RootNode.Key == siteMapValue.Key)
		{
			return null;
		}
		if (siteMapValue != null)
		{
			SiteMapValue parent = siteMapValue.Parent;
			if (parent != null)
			{
				result = CreateSiteMapNode(parent.Key, parent.ReadUrlForReturnToClient(), parent.Title);
			}
		}
		return result;
	}

	private SiteMapNode CreateSiteMapNode(string key, string url, string title)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		SiteMapNode siteMapNode = null;
		try
		{
			return new SiteMapNode((SiteMapProvider)(object)this, key, url, title);
		}
		catch (HttpException ex)
		{
			throw new SPException(PJUtility.FormatString(PJUtility.GetLocalizedString("CORE_PWASITEMAPPROVIDER_INVALID_URL_ERROR"), url, ex.Message));
		}
	}

	public void SetNotUpdateTitleUrl(string Url)
	{
		if (string.IsNullOrEmpty(_titleSMV.Url))
		{
			_titleSMV.Url = Url;
			_titleSMV.CustomUrl = Url;
		}
	}
}
