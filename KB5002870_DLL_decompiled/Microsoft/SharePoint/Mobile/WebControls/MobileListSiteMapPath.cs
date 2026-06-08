using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MobileListSiteMapPath : SiteMapPath
{
	private int m_siteMapProviderIndex;

	private int m_nodeCount;

	private string m_siteMapProviders = "";

	private string m_siteMapDescription = string.Empty;

	private List<string> m_providers;

	private bool m_hideInteriorRootNodes;

	private bool m_hideInteriorCurrentNodes;

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (Context == null)
			{
				return false;
			}
			if (SPContext.GetContext(Context).InSavePostBack)
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	protected override HtmlTextWriterTag TagKey
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return HtmlTextWriterTag.Div;
		}
	}

	public string SiteMapProviders
	{
		get
		{
			return m_siteMapProviders;
		}
		set
		{
			m_siteMapProviders = value;
			m_providers = null;
		}
	}

	public string SiteMapDescription
	{
		get
		{
			return m_siteMapDescription;
		}
		set
		{
			m_siteMapDescription = value;
		}
	}

	private List<string> Providers
	{
		get
		{
			if (m_providers == null)
			{
				m_providers = new List<string>(SiteMapProviders.Length);
				Array.ForEach(SiteMapProviders.Split(','), delegate(string x)
				{
					m_providers.Add(x.Trim());
				});
			}
			return m_providers;
		}
	}

	public bool HideInteriorRootNodes
	{
		get
		{
			return m_hideInteriorRootNodes;
		}
		set
		{
			m_hideInteriorRootNodes = value;
		}
	}

	public bool HideInteriorCurrentNodes
	{
		get
		{
			return m_hideInteriorCurrentNodes;
		}
		set
		{
			m_hideInteriorCurrentNodes = value;
		}
	}

	public MobileListSiteMapPath()
	{
		SiteMapProvider = Providers[m_siteMapProviderIndex];
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void InitializeItem(SiteMapNodeItem item)
	{
		SiteMapNodeItemType itemType = item.ItemType;
		SiteMapNode siteMapNode = item.SiteMapNode;
		string strB = (string)HttpContext.GetGlobalResourceObject("wss", "NoTitle", CultureInfo.CurrentUICulture);
		if (string.Compare(siteMapNode.Title, strB, StringComparison.Ordinal) == 0)
		{
			return;
		}
		if (itemType == SiteMapNodeItemType.PathSeparator)
		{
			Literal literal = new Literal();
			literal.Mode = LiteralMode.Encode;
			literal.Text = PathSeparator;
			item.Controls.Add(literal);
			return;
		}
		bool flag = false;
		string cssClass;
		switch (itemType)
		{
		case SiteMapNodeItemType.Current:
			if ((PathDirection == PathDirection.CurrentToRoot && m_siteMapProviderIndex > 0) || (PathDirection == PathDirection.RootToCurrent && m_siteMapProviderIndex != Providers.Count - 1))
			{
				if (HideInteriorCurrentNodes)
				{
					return;
				}
				cssClass = base.NodeStyle.CssClass;
				if (PathDirection == PathDirection.RootToCurrent && m_nodeCount == 0)
				{
					cssClass = base.RootNodeStyle.CssClass;
				}
			}
			else
			{
				cssClass = base.CurrentNodeStyle.CssClass;
				flag = true;
			}
			break;
		case SiteMapNodeItemType.Root:
			if ((PathDirection == PathDirection.RootToCurrent && m_siteMapProviderIndex > 0) || (PathDirection == PathDirection.CurrentToRoot && m_siteMapProviderIndex != Providers.Count - 1))
			{
				if (HideInteriorRootNodes)
				{
					return;
				}
				cssClass = base.NodeStyle.CssClass;
				if (PathDirection == PathDirection.CurrentToRoot && m_nodeCount == 0)
				{
					cssClass = base.CurrentNodeStyle.CssClass;
					flag = true;
				}
			}
			else
			{
				cssClass = base.RootNodeStyle.CssClass;
			}
			break;
		default:
			cssClass = base.NodeStyle.CssClass;
			break;
		}
		m_nodeCount++;
		Literal literal2 = new Literal();
		literal2.Mode = LiteralMode.Transform;
		literal2.Text = string.Format(CultureInfo.InvariantCulture, "<tr class=\"{0}\"><td class=\"mb-nav-sitemap-padding\"></td><td class=\"mb-nav-sitemap-text\">", new object[1] { SPHttpUtility.HtmlEncode(cssClass) });
		item.Controls.Add(literal2);
		if (RenderCurrentNodeAsLink || !flag)
		{
			HyperLink hyperLink = new HyperLink();
			hyperLink.EnableTheming = false;
			hyperLink.Enabled = Enabled;
			hyperLink.CssClass = cssClass;
			if (siteMapNode.Url.StartsWith("\\\\", StringComparison.Ordinal))
			{
				hyperLink.NavigateUrl = ResolveClientUrl(HttpUtility.UrlPathEncode(siteMapNode.Url));
			}
			else
			{
				hyperLink.NavigateUrl = ((Context != null) ? Context.Response.ApplyAppPathModifier(ResolveClientUrl(HttpUtility.UrlPathEncode(siteMapNode.Url))) : siteMapNode.Url);
			}
			hyperLink.Text = HttpUtility.HtmlEncode(siteMapNode.Title);
			if (ShowToolTips)
			{
				hyperLink.ToolTip = siteMapNode.Description;
			}
			item.Controls.Add(hyperLink);
			Literal literal3 = new Literal();
			literal3.Mode = LiteralMode.Transform;
			literal3.Text = "</td></tr>";
			item.Controls.Add(literal3);
		}
		else
		{
			Literal literal4 = new Literal();
			literal4.Mode = LiteralMode.Transform;
			literal4.Text = string.Format(CultureInfo.InvariantCulture, "<span class=\"{0}\">{1}</span>", new object[2]
			{
				SPHttpUtility.HtmlEncode(cssClass),
				SPHttpUtility.HtmlEncode(siteMapNode.Title)
			});
			item.Controls.Add(literal4);
			Literal literal3 = new Literal();
			literal3.Mode = LiteralMode.Transform;
			literal3.Text = "</td></tr>";
			item.Controls.Add(literal3);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateControlHierarchy()
	{
		List<string> list = new List<string>();
		foreach (string provider in Providers)
		{
			SiteMapProvider siteMapProvider = SiteMap.Providers[provider];
			if (siteMapProvider == null || siteMapProvider.CurrentNode == null)
			{
				list.Add(provider);
			}
		}
		foreach (string item in list)
		{
			Providers.Remove(item);
		}
		list = null;
		m_nodeCount = 0;
		ResetProviderIndex();
		Literal literal = new Literal();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<div id=\"MobileSiteMapCurrent\" class=\"mb-nav-sitemap-top\" onclick=\"NavigationItemchange('MobileSiteMapCurrent')\" >").Append("- " + SiteMapDescription).Append("</div> <table id=\"sub-MobileSiteMapCurrent\" class=\"mb-nav-sitemap-sub\" style=\"display:block\">");
		literal.Text = stringBuilder.ToString();
		literal.Mode = LiteralMode.Transform;
		Controls.Add(literal);
		do
		{
			if (base.Provider == null)
			{
				continue;
			}
			int index = 0;
			SiteMapNode currentNodeAndHintAncestorNodes = base.Provider.GetCurrentNodeAndHintAncestorNodes(-1);
			if (currentNodeAndHintAncestorNodes != null)
			{
				SiteMapNode parentNode = currentNodeAndHintAncestorNodes.ParentNode;
				if (parentNode != null)
				{
					CreateControlHierarchyRecursive(ref index, parentNode, ParentLevelsDisplayed);
				}
				CreateItem(index++, SiteMapNodeItemType.Current, currentNodeAndHintAncestorNodes);
			}
		}
		while (ChooseNextProvider());
		ResetProviderIndex();
		Literal literal2 = new Literal();
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.Append("</table>");
		literal2.Text = stringBuilder2.ToString();
		literal2.Mode = LiteralMode.Transform;
		Controls.Add(literal2);
	}

	private bool ChooseNextProvider()
	{
		m_siteMapProviderIndex++;
		if (m_siteMapProviderIndex >= Providers.Count)
		{
			return false;
		}
		SiteMapProvider = Providers[m_siteMapProviderIndex];
		return true;
	}

	private void ResetProviderIndex()
	{
		m_siteMapProviderIndex = 0;
		SiteMapProvider = Providers[m_siteMapProviderIndex];
	}

	private ListSiteMapNodeItem CreateItem(int itemIndex, SiteMapNodeItemType itemType, SiteMapNode node)
	{
		if (itemType == SiteMapNodeItemType.PathSeparator && string.IsNullOrEmpty(PathSeparator))
		{
			return null;
		}
		ListSiteMapNodeItem listSiteMapNodeItem = new ListSiteMapNodeItem(itemIndex, itemType);
		int index = ((PathDirection != PathDirection.CurrentToRoot) ? (-1) : 0);
		SiteMapNodeItemEventArgs e = new SiteMapNodeItemEventArgs(listSiteMapNodeItem);
		listSiteMapNodeItem.SiteMapNode = node;
		InitializeItem(listSiteMapNodeItem);
		OnItemCreated(e);
		Controls.AddAt(index, listSiteMapNodeItem);
		listSiteMapNodeItem.DataBind();
		OnItemDataBound(e);
		listSiteMapNodeItem.SiteMapNode = null;
		listSiteMapNodeItem.EnableViewState = false;
		return listSiteMapNodeItem;
	}

	private void CreateControlHierarchyRecursive(ref int index, SiteMapNode node, int parentLevels)
	{
		if (parentLevels != 0)
		{
			SiteMapNode parentNode = node.ParentNode;
			if (parentNode != null)
			{
				CreateControlHierarchyRecursive(ref index, parentNode, parentLevels - 1);
				CreateItem(index++, SiteMapNodeItemType.Parent, node);
			}
			else
			{
				CreateItem(index++, SiteMapNodeItemType.Root, node);
			}
			CreateItem(index, SiteMapNodeItemType.PathSeparator, null);
		}
	}
}
