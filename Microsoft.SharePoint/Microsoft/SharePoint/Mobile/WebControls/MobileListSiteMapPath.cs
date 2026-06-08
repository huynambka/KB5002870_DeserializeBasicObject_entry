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

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025A3 RID: 9635
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MobileListSiteMapPath : SiteMapPath
	{
		// Token: 0x060178B1 RID: 96433 RVA: 0x008F6F95 File Offset: 0x008F5195
		public MobileListSiteMapPath()
		{
			this.SiteMapProvider = this.Providers[this.m_siteMapProviderIndex];
		}

		// Token: 0x170070F3 RID: 28915
		// (get) Token: 0x060178B2 RID: 96434 RVA: 0x008F6FCA File Offset: 0x008F51CA
		// (set) Token: 0x060178B3 RID: 96435 RVA: 0x008F6FF0 File Offset: 0x008F51F0
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.Context != null && !SPContext.GetContext(this.Context).InSavePostBack && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x060178B4 RID: 96436 RVA: 0x008F6FFC File Offset: 0x008F51FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void InitializeItem(SiteMapNodeItem item)
		{
			SiteMapNodeItemType itemType = item.ItemType;
			SiteMapNode siteMapNode = item.SiteMapNode;
			string text = (string)HttpContext.GetGlobalResourceObject("wss", "NoTitle", CultureInfo.CurrentUICulture);
			if (string.Compare(siteMapNode.Title, text, StringComparison.Ordinal) == 0)
			{
				return;
			}
			if (itemType == SiteMapNodeItemType.PathSeparator)
			{
				Literal literal = new Literal();
				literal.Mode = LiteralMode.Encode;
				literal.Text = this.PathSeparator;
				item.Controls.Add(literal);
				return;
			}
			bool flag = false;
			string text2;
			if (itemType == SiteMapNodeItemType.Current)
			{
				if ((this.PathDirection == PathDirection.CurrentToRoot && this.m_siteMapProviderIndex > 0) || (this.PathDirection == PathDirection.RootToCurrent && this.m_siteMapProviderIndex != this.Providers.Count - 1))
				{
					if (this.HideInteriorCurrentNodes)
					{
						return;
					}
					text2 = base.NodeStyle.CssClass;
					if (this.PathDirection == PathDirection.RootToCurrent && this.m_nodeCount == 0)
					{
						text2 = base.RootNodeStyle.CssClass;
					}
				}
				else
				{
					text2 = base.CurrentNodeStyle.CssClass;
					flag = true;
				}
			}
			else if (itemType == SiteMapNodeItemType.Root)
			{
				if ((this.PathDirection == PathDirection.RootToCurrent && this.m_siteMapProviderIndex > 0) || (this.PathDirection == PathDirection.CurrentToRoot && this.m_siteMapProviderIndex != this.Providers.Count - 1))
				{
					if (this.HideInteriorRootNodes)
					{
						return;
					}
					text2 = base.NodeStyle.CssClass;
					if (this.PathDirection == PathDirection.CurrentToRoot && this.m_nodeCount == 0)
					{
						text2 = base.CurrentNodeStyle.CssClass;
						flag = true;
					}
				}
				else
				{
					text2 = base.RootNodeStyle.CssClass;
				}
			}
			else
			{
				text2 = base.NodeStyle.CssClass;
			}
			this.m_nodeCount++;
			Literal literal2 = new Literal();
			literal2.Mode = LiteralMode.Transform;
			literal2.Text = string.Format(CultureInfo.InvariantCulture, "<tr class=\"{0}\"><td class=\"mb-nav-sitemap-padding\"></td><td class=\"mb-nav-sitemap-text\">", new object[] { SPHttpUtility.HtmlEncode(text2) });
			item.Controls.Add(literal2);
			Literal literal3;
			if (this.RenderCurrentNodeAsLink || !flag)
			{
				HyperLink hyperLink = new HyperLink();
				hyperLink.EnableTheming = false;
				hyperLink.Enabled = this.Enabled;
				hyperLink.CssClass = text2;
				if (siteMapNode.Url.StartsWith("\\\\", StringComparison.Ordinal))
				{
					hyperLink.NavigateUrl = base.ResolveClientUrl(HttpUtility.UrlPathEncode(siteMapNode.Url));
				}
				else
				{
					hyperLink.NavigateUrl = ((this.Context != null) ? this.Context.Response.ApplyAppPathModifier(base.ResolveClientUrl(HttpUtility.UrlPathEncode(siteMapNode.Url))) : siteMapNode.Url);
				}
				hyperLink.Text = HttpUtility.HtmlEncode(siteMapNode.Title);
				if (this.ShowToolTips)
				{
					hyperLink.ToolTip = siteMapNode.Description;
				}
				item.Controls.Add(hyperLink);
				literal3 = new Literal();
				literal3.Mode = LiteralMode.Transform;
				literal3.Text = "</td></tr>";
				item.Controls.Add(literal3);
				return;
			}
			Literal literal4 = new Literal();
			literal4.Mode = LiteralMode.Transform;
			literal4.Text = string.Format(CultureInfo.InvariantCulture, "<span class=\"{0}\">{1}</span>", new object[]
			{
				SPHttpUtility.HtmlEncode(text2),
				SPHttpUtility.HtmlEncode(siteMapNode.Title)
			});
			item.Controls.Add(literal4);
			literal3 = new Literal();
			literal3.Mode = LiteralMode.Transform;
			literal3.Text = "</td></tr>";
			item.Controls.Add(literal3);
		}

		// Token: 0x060178B5 RID: 96437 RVA: 0x008F7344 File Offset: 0x008F5544
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateControlHierarchy()
		{
			List<string> list = new List<string>();
			foreach (string text in this.Providers)
			{
				SiteMapProvider siteMapProvider = SiteMap.Providers[text];
				if (siteMapProvider == null || siteMapProvider.CurrentNode == null)
				{
					list.Add(text);
				}
			}
			foreach (string text2 in list)
			{
				this.Providers.Remove(text2);
			}
			list = null;
			this.m_nodeCount = 0;
			this.ResetProviderIndex();
			Literal literal = new Literal();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<div id=\"MobileSiteMapCurrent\" class=\"mb-nav-sitemap-top\" onclick=\"NavigationItemchange('MobileSiteMapCurrent')\" >").Append("- " + this.SiteMapDescription).Append("</div> <table id=\"sub-MobileSiteMapCurrent\" class=\"mb-nav-sitemap-sub\" style=\"display:block\">");
			literal.Text = stringBuilder.ToString();
			literal.Mode = LiteralMode.Transform;
			this.Controls.Add(literal);
			do
			{
				if (base.Provider != null)
				{
					int num = 0;
					SiteMapNode currentNodeAndHintAncestorNodes = base.Provider.GetCurrentNodeAndHintAncestorNodes(-1);
					if (currentNodeAndHintAncestorNodes != null)
					{
						SiteMapNode parentNode = currentNodeAndHintAncestorNodes.ParentNode;
						if (parentNode != null)
						{
							this.CreateControlHierarchyRecursive(ref num, parentNode, this.ParentLevelsDisplayed);
						}
						this.CreateItem(num++, SiteMapNodeItemType.Current, currentNodeAndHintAncestorNodes);
					}
				}
			}
			while (this.ChooseNextProvider());
			this.ResetProviderIndex();
			Literal literal2 = new Literal();
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("</table>");
			literal2.Text = stringBuilder2.ToString();
			literal2.Mode = LiteralMode.Transform;
			this.Controls.Add(literal2);
		}

		// Token: 0x170070F4 RID: 28916
		// (get) Token: 0x060178B6 RID: 96438 RVA: 0x008F74FC File Offset: 0x008F56FC
		protected override HtmlTextWriterTag TagKey
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return HtmlTextWriterTag.Div;
			}
		}

		// Token: 0x060178B7 RID: 96439 RVA: 0x008F7500 File Offset: 0x008F5700
		private bool ChooseNextProvider()
		{
			this.m_siteMapProviderIndex++;
			if (this.m_siteMapProviderIndex >= this.Providers.Count)
			{
				return false;
			}
			this.SiteMapProvider = this.Providers[this.m_siteMapProviderIndex];
			return true;
		}

		// Token: 0x060178B8 RID: 96440 RVA: 0x008F753D File Offset: 0x008F573D
		private void ResetProviderIndex()
		{
			this.m_siteMapProviderIndex = 0;
			this.SiteMapProvider = this.Providers[this.m_siteMapProviderIndex];
		}

		// Token: 0x060178B9 RID: 96441 RVA: 0x008F7560 File Offset: 0x008F5760
		private ListSiteMapNodeItem CreateItem(int itemIndex, SiteMapNodeItemType itemType, SiteMapNode node)
		{
			if (itemType == SiteMapNodeItemType.PathSeparator && string.IsNullOrEmpty(this.PathSeparator))
			{
				return null;
			}
			ListSiteMapNodeItem listSiteMapNodeItem = new ListSiteMapNodeItem(itemIndex, itemType);
			int num = ((this.PathDirection == PathDirection.CurrentToRoot) ? 0 : (-1));
			SiteMapNodeItemEventArgs e = new SiteMapNodeItemEventArgs(listSiteMapNodeItem);
			listSiteMapNodeItem.SiteMapNode = node;
			this.InitializeItem(listSiteMapNodeItem);
			this.OnItemCreated(e);
			this.Controls.AddAt(num, listSiteMapNodeItem);
			listSiteMapNodeItem.DataBind();
			this.OnItemDataBound(e);
			listSiteMapNodeItem.SiteMapNode = null;
			listSiteMapNodeItem.EnableViewState = false;
			return listSiteMapNodeItem;
		}

		// Token: 0x060178BA RID: 96442 RVA: 0x008F75DC File Offset: 0x008F57DC
		private void CreateControlHierarchyRecursive(ref int index, SiteMapNode node, int parentLevels)
		{
			if (parentLevels != 0)
			{
				SiteMapNode parentNode = node.ParentNode;
				if (parentNode != null)
				{
					this.CreateControlHierarchyRecursive(ref index, parentNode, parentLevels - 1);
					this.CreateItem(index++, SiteMapNodeItemType.Parent, node);
				}
				else
				{
					this.CreateItem(index++, SiteMapNodeItemType.Root, node);
				}
				this.CreateItem(index, SiteMapNodeItemType.PathSeparator, null);
			}
		}

		// Token: 0x170070F5 RID: 28917
		// (get) Token: 0x060178BB RID: 96443 RVA: 0x008F7632 File Offset: 0x008F5832
		// (set) Token: 0x060178BC RID: 96444 RVA: 0x008F763A File Offset: 0x008F583A
		public string SiteMapProviders
		{
			get
			{
				return this.m_siteMapProviders;
			}
			set
			{
				this.m_siteMapProviders = value;
				this.m_providers = null;
			}
		}

		// Token: 0x170070F6 RID: 28918
		// (get) Token: 0x060178BD RID: 96445 RVA: 0x008F764A File Offset: 0x008F584A
		// (set) Token: 0x060178BE RID: 96446 RVA: 0x008F7652 File Offset: 0x008F5852
		public string SiteMapDescription
		{
			get
			{
				return this.m_siteMapDescription;
			}
			set
			{
				this.m_siteMapDescription = value;
			}
		}

		// Token: 0x170070F7 RID: 28919
		// (get) Token: 0x060178BF RID: 96447 RVA: 0x008F7670 File Offset: 0x008F5870
		private List<string> Providers
		{
			get
			{
				if (this.m_providers == null)
				{
					this.m_providers = new List<string>(this.SiteMapProviders.Length);
					Array.ForEach<string>(this.SiteMapProviders.Split(new char[] { ',' }), delegate(string x)
					{
						this.m_providers.Add(x.Trim());
					});
				}
				return this.m_providers;
			}
		}

		// Token: 0x170070F8 RID: 28920
		// (get) Token: 0x060178C0 RID: 96448 RVA: 0x008F76D1 File Offset: 0x008F58D1
		// (set) Token: 0x060178C1 RID: 96449 RVA: 0x008F76D9 File Offset: 0x008F58D9
		public bool HideInteriorRootNodes
		{
			get
			{
				return this.m_hideInteriorRootNodes;
			}
			set
			{
				this.m_hideInteriorRootNodes = value;
			}
		}

		// Token: 0x170070F9 RID: 28921
		// (get) Token: 0x060178C2 RID: 96450 RVA: 0x008F76E2 File Offset: 0x008F58E2
		// (set) Token: 0x060178C3 RID: 96451 RVA: 0x008F76EA File Offset: 0x008F58EA
		public bool HideInteriorCurrentNodes
		{
			get
			{
				return this.m_hideInteriorCurrentNodes;
			}
			set
			{
				this.m_hideInteriorCurrentNodes = value;
			}
		}

		// Token: 0x0400F232 RID: 62002
		private int m_siteMapProviderIndex;

		// Token: 0x0400F233 RID: 62003
		private int m_nodeCount;

		// Token: 0x0400F234 RID: 62004
		private string m_siteMapProviders = "";

		// Token: 0x0400F235 RID: 62005
		private string m_siteMapDescription = string.Empty;

		// Token: 0x0400F236 RID: 62006
		private List<string> m_providers;

		// Token: 0x0400F237 RID: 62007
		private bool m_hideInteriorRootNodes;

		// Token: 0x0400F238 RID: 62008
		private bool m_hideInteriorCurrentNodes;
	}
}
