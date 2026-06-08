using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ListSiteMapPath : SiteMapPath
{
	private static readonly Guid EmptyProvidersKillSwitch = new Guid("608F3363-9A5F-4097-95A0-2E13F0DE13FF");

	private int m_siteMapProviderIndex;

	private int m_nodeCount;

	private bool m_isRTL;

	private string m_clusteredImageString;

	private string m_siteMapProviders = "";

	private List<string> m_providers;

	private bool m_hideInteriorRootNodes;

	private bool m_hideInteriorCurrentNodes;

	private bool m_IsClustered;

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

	[Category("Important")]
	public override string CssClass
	{
		get
		{
			return base.CssClass;
		}
		set
		{
			base.CssClass = value;
		}
	}

	[Category("Important")]
	public override string PathSeparator
	{
		get
		{
			return base.PathSeparator;
		}
		set
		{
			base.PathSeparator = value;
		}
	}

	[Category("Important")]
	public override bool RenderCurrentNodeAsLink
	{
		get
		{
			return base.RenderCurrentNodeAsLink;
		}
		set
		{
			base.RenderCurrentNodeAsLink = value;
		}
	}

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Ul;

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

	public virtual int NodeImageOffsetX
	{
		get
		{
			object obj = ViewState["NodeImageOffsetX"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["NodeImageOffsetX"] = value;
			m_IsClustered = true;
		}
	}

	public virtual int NodeImageOffsetY
	{
		get
		{
			object obj = ViewState["NodeImageOffsetY"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["NodeImageOffsetY"] = value;
			m_IsClustered = true;
		}
	}

	public virtual int NodeImageWidth
	{
		get
		{
			object obj = ViewState["NodeImageWidth"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["NodeImageWidth"] = value;
		}
	}

	public virtual int NodeImageHeight
	{
		get
		{
			object obj = ViewState["NodeImageHeight"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["NodeImageHeight"] = value;
		}
	}

	public virtual string NodeImageUrl
	{
		get
		{
			object obj = ViewState["NodeImageUrl"];
			if (obj == null)
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/images/nodearrow.png";
			}
			return (string)obj;
		}
		set
		{
			ViewState["NodeImageUrl"] = value;
		}
	}

	public virtual int RTLNodeImageOffsetX
	{
		get
		{
			object obj = ViewState["RTLNodeImageOffsetX"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["RTLNodeImageOffsetX"] = value;
			m_IsClustered = true;
		}
	}

	public virtual int RTLNodeImageOffsetY
	{
		get
		{
			object obj = ViewState["RTLNodeImageOffsetY"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["RTLNodeImageOffsetY"] = value;
			m_IsClustered = true;
		}
	}

	public virtual int RTLNodeImageWidth
	{
		get
		{
			object obj = ViewState["RTLNodeImageWidth"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["RTLNodeImageWidth"] = value;
		}
	}

	public virtual int RTLNodeImageHeight
	{
		get
		{
			object obj = ViewState["RTLNodeImageHeight"];
			if (obj == null)
			{
				return 0;
			}
			return (int)obj;
		}
		set
		{
			ViewState["RTLNodeImageHeight"] = value;
		}
	}

	public virtual string RTLNodeImageUrl
	{
		get
		{
			object obj = ViewState["RTLNodeImageUrl"];
			if (obj == null)
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/images/nodearrowRTL.png";
			}
			return (string)obj;
		}
		set
		{
			ViewState["RTLNodeImageUrl"] = value;
		}
	}

	public ListSiteMapPath()
	{
		m_isRTL = SPResource.GetString("DirectionDirValue") == "rtl";
		SiteMapProvider = Providers[m_siteMapProviderIndex];
	}

	protected override void InitializeItem(SiteMapNodeItem item)
	{
		SiteMapNodeItemType itemType = item.ItemType;
		SiteMapNode siteMapNode = item.SiteMapNode;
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
		literal2.Text = string.Format(CultureInfo.InvariantCulture, "<li class=\"{0}\"><span class=\"s4-breadcrumb-arrowcont\">{1}</span>", new object[2]
		{
			SPHttpUtility.HtmlEncode(cssClass),
			m_clusteredImageString
		});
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
			if ((itemType == SiteMapNodeItemType.Current || itemType == SiteMapNodeItemType.Root) && PathDirection != ((itemType == SiteMapNodeItemType.Current) ? PathDirection.CurrentToRoot : PathDirection.RootToCurrent) && m_siteMapProviderIndex == Providers.Count - 1)
			{
				literal3.Text = "</li>";
			}
			else
			{
				literal3.Text = string.Format(CultureInfo.InvariantCulture, "<ul class=\"{0}\">", new object[1] { SPHttpUtility.HtmlEncode(cssClass) });
			}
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
			if (PathDirection != PathDirection.CurrentToRoot && m_siteMapProviderIndex == Providers.Count - 1)
			{
				literal3.Text = "</li>";
			}
			else
			{
				literal3.Text = string.Format(CultureInfo.InvariantCulture, "<ul class=\"{0}\">", new object[1] { SPHttpUtility.HtmlEncode(cssClass) });
			}
			item.Controls.Add(literal3);
		}
	}

	protected override void CreateControlHierarchy()
	{
		Image image;
		if (m_IsClustered)
		{
			ClusteredImage clusteredImage = new ClusteredImage();
			if (m_isRTL)
			{
				clusteredImage.OffsetX = RTLNodeImageOffsetX;
				clusteredImage.OffsetY = RTLNodeImageOffsetY;
				clusteredImage.Height = RTLNodeImageWidth;
				clusteredImage.Width = RTLNodeImageHeight;
				clusteredImage.ImageUrl = RTLNodeImageUrl;
			}
			else
			{
				clusteredImage.OffsetX = NodeImageOffsetX;
				clusteredImage.OffsetY = NodeImageOffsetY;
				clusteredImage.Height = NodeImageHeight;
				clusteredImage.Width = NodeImageWidth;
				clusteredImage.ImageUrl = NodeImageUrl;
			}
			clusteredImage.ClassName = "s4-breadcrumb";
			image = clusteredImage;
		}
		else
		{
			Image image2 = new Image();
			image2.ImageUrl = NodeImageUrl;
			image2.Style["display"] = "inline-block";
			image2.Style["padding-top"] = "4px";
			image = image2;
		}
		image.GenerateEmptyAlternateText = true;
		StringBuilder stringBuilder = new StringBuilder();
		using (StringWriter writer = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			using HtmlTextWriter writer2 = new HtmlTextWriter(writer);
			image.RenderControl(writer2);
			m_clusteredImageString = stringBuilder.ToString();
		}
		stringBuilder = null;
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
		if (!SPKillSwitch.IsActivated(EmptyProvidersKillSwitch, "09/13/2017", "Directly return if Providers is empty") && Providers.Count == 0)
		{
			return;
		}
		m_nodeCount = 0;
		ResetProviderIndex();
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
		Literal literal = new Literal();
		StringBuilder stringBuilder2 = new StringBuilder();
		for (int i = 0; i < m_nodeCount - 1; i++)
		{
			stringBuilder2.Append("</ul></li>");
		}
		literal.Text = stringBuilder2.ToString();
		literal.Mode = LiteralMode.Transform;
		Controls.Add(literal);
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
