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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002424 RID: 9252
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ListSiteMapPath : SiteMapPath
	{
		// Token: 0x06016BCA RID: 93130 RVA: 0x008AE2C0 File Offset: 0x008AC4C0
		public ListSiteMapPath()
		{
			this.m_isRTL = SPResource.GetString("DirectionDirValue", new object[0]) == "rtl";
			this.SiteMapProvider = this.Providers[this.m_siteMapProviderIndex];
		}

		// Token: 0x17006D1F RID: 27935
		// (get) Token: 0x06016BCB RID: 93131 RVA: 0x008AE315 File Offset: 0x008AC515
		// (set) Token: 0x06016BCC RID: 93132 RVA: 0x008AE33B File Offset: 0x008AC53B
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

		// Token: 0x17006D20 RID: 27936
		// (get) Token: 0x06016BCD RID: 93133 RVA: 0x008AE344 File Offset: 0x008AC544
		// (set) Token: 0x06016BCE RID: 93134 RVA: 0x008AE34C File Offset: 0x008AC54C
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

		// Token: 0x17006D21 RID: 27937
		// (get) Token: 0x06016BCF RID: 93135 RVA: 0x008AE355 File Offset: 0x008AC555
		// (set) Token: 0x06016BD0 RID: 93136 RVA: 0x008AE35D File Offset: 0x008AC55D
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

		// Token: 0x17006D22 RID: 27938
		// (get) Token: 0x06016BD1 RID: 93137 RVA: 0x008AE366 File Offset: 0x008AC566
		// (set) Token: 0x06016BD2 RID: 93138 RVA: 0x008AE36E File Offset: 0x008AC56E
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

		// Token: 0x06016BD3 RID: 93139 RVA: 0x008AE378 File Offset: 0x008AC578
		protected override void InitializeItem(SiteMapNodeItem item)
		{
			SiteMapNodeItemType itemType = item.ItemType;
			SiteMapNode siteMapNode = item.SiteMapNode;
			if (itemType == SiteMapNodeItemType.PathSeparator)
			{
				Literal literal = new Literal();
				literal.Mode = LiteralMode.Encode;
				literal.Text = this.PathSeparator;
				item.Controls.Add(literal);
				return;
			}
			bool flag = false;
			string text;
			if (itemType == SiteMapNodeItemType.Current)
			{
				if ((this.PathDirection == PathDirection.CurrentToRoot && this.m_siteMapProviderIndex > 0) || (this.PathDirection == PathDirection.RootToCurrent && this.m_siteMapProviderIndex != this.Providers.Count - 1))
				{
					if (this.HideInteriorCurrentNodes)
					{
						return;
					}
					text = base.NodeStyle.CssClass;
					if (this.PathDirection == PathDirection.RootToCurrent && this.m_nodeCount == 0)
					{
						text = base.RootNodeStyle.CssClass;
					}
				}
				else
				{
					text = base.CurrentNodeStyle.CssClass;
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
					text = base.NodeStyle.CssClass;
					if (this.PathDirection == PathDirection.CurrentToRoot && this.m_nodeCount == 0)
					{
						text = base.CurrentNodeStyle.CssClass;
						flag = true;
					}
				}
				else
				{
					text = base.RootNodeStyle.CssClass;
				}
			}
			else
			{
				text = base.NodeStyle.CssClass;
			}
			this.m_nodeCount++;
			Literal literal2 = new Literal();
			literal2.Mode = LiteralMode.Transform;
			literal2.Text = string.Format(CultureInfo.InvariantCulture, "<li class=\"{0}\"><span class=\"s4-breadcrumb-arrowcont\">{1}</span>", new object[]
			{
				SPHttpUtility.HtmlEncode(text),
				this.m_clusteredImageString
			});
			item.Controls.Add(literal2);
			Literal literal3;
			if (this.RenderCurrentNodeAsLink || !flag)
			{
				HyperLink hyperLink = new HyperLink();
				hyperLink.EnableTheming = false;
				hyperLink.Enabled = this.Enabled;
				hyperLink.CssClass = text;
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
				if ((itemType == SiteMapNodeItemType.Current || itemType == SiteMapNodeItemType.Root) && this.PathDirection != ((itemType == SiteMapNodeItemType.Current) ? PathDirection.CurrentToRoot : PathDirection.RootToCurrent) && this.m_siteMapProviderIndex == this.Providers.Count - 1)
				{
					literal3.Text = "</li>";
				}
				else
				{
					literal3.Text = string.Format(CultureInfo.InvariantCulture, "<ul class=\"{0}\">", new object[] { SPHttpUtility.HtmlEncode(text) });
				}
				item.Controls.Add(literal3);
				return;
			}
			Literal literal4 = new Literal();
			literal4.Mode = LiteralMode.Transform;
			literal4.Text = string.Format(CultureInfo.InvariantCulture, "<span class=\"{0}\">{1}</span>", new object[]
			{
				SPHttpUtility.HtmlEncode(text),
				SPHttpUtility.HtmlEncode(siteMapNode.Title)
			});
			item.Controls.Add(literal4);
			literal3 = new Literal();
			literal3.Mode = LiteralMode.Transform;
			if (this.PathDirection != PathDirection.CurrentToRoot && this.m_siteMapProviderIndex == this.Providers.Count - 1)
			{
				literal3.Text = "</li>";
			}
			else
			{
				literal3.Text = string.Format(CultureInfo.InvariantCulture, "<ul class=\"{0}\">", new object[] { SPHttpUtility.HtmlEncode(text) });
			}
			item.Controls.Add(literal3);
		}

		// Token: 0x06016BD4 RID: 93140 RVA: 0x008AE740 File Offset: 0x008AC940
		protected override void CreateControlHierarchy()
		{
			Image image;
			if (this.m_IsClustered)
			{
				ClusteredImage clusteredImage = new ClusteredImage();
				if (this.m_isRTL)
				{
					clusteredImage.OffsetX = this.RTLNodeImageOffsetX;
					clusteredImage.OffsetY = this.RTLNodeImageOffsetY;
					clusteredImage.Height = this.RTLNodeImageWidth;
					clusteredImage.Width = this.RTLNodeImageHeight;
					clusteredImage.ImageUrl = this.RTLNodeImageUrl;
				}
				else
				{
					clusteredImage.OffsetX = this.NodeImageOffsetX;
					clusteredImage.OffsetY = this.NodeImageOffsetY;
					clusteredImage.Height = this.NodeImageHeight;
					clusteredImage.Width = this.NodeImageWidth;
					clusteredImage.ImageUrl = this.NodeImageUrl;
				}
				clusteredImage.ClassName = "s4-breadcrumb";
				image = clusteredImage;
			}
			else
			{
				Image image2 = new Image();
				image2.ImageUrl = this.NodeImageUrl;
				image2.Style["display"] = "inline-block";
				image2.Style["padding-top"] = "4px";
				image = image2;
			}
			image.GenerateEmptyAlternateText = true;
			StringBuilder stringBuilder = new StringBuilder();
			using (StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter))
				{
					image.RenderControl(htmlTextWriter);
					this.m_clusteredImageString = stringBuilder.ToString();
				}
			}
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
			if (!SPKillSwitch.IsActivated(ListSiteMapPath.EmptyProvidersKillSwitch, "09/13/2017", "Directly return if Providers is empty") && this.Providers.Count == 0)
			{
				return;
			}
			this.m_nodeCount = 0;
			this.ResetProviderIndex();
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
			Literal literal = new Literal();
			StringBuilder stringBuilder2 = new StringBuilder();
			for (int i = 0; i < this.m_nodeCount - 1; i++)
			{
				stringBuilder2.Append("</ul></li>");
			}
			literal.Text = stringBuilder2.ToString();
			literal.Mode = LiteralMode.Transform;
			this.Controls.Add(literal);
		}

		// Token: 0x17006D23 RID: 27939
		// (get) Token: 0x06016BD5 RID: 93141 RVA: 0x008AEA44 File Offset: 0x008ACC44
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Ul;
			}
		}

		// Token: 0x06016BD6 RID: 93142 RVA: 0x008AEA48 File Offset: 0x008ACC48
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

		// Token: 0x06016BD7 RID: 93143 RVA: 0x008AEA85 File Offset: 0x008ACC85
		private void ResetProviderIndex()
		{
			this.m_siteMapProviderIndex = 0;
			this.SiteMapProvider = this.Providers[this.m_siteMapProviderIndex];
		}

		// Token: 0x06016BD8 RID: 93144 RVA: 0x008AEAA8 File Offset: 0x008ACCA8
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

		// Token: 0x06016BD9 RID: 93145 RVA: 0x008AEB24 File Offset: 0x008ACD24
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

		// Token: 0x17006D24 RID: 27940
		// (get) Token: 0x06016BDA RID: 93146 RVA: 0x008AEB7A File Offset: 0x008ACD7A
		// (set) Token: 0x06016BDB RID: 93147 RVA: 0x008AEB82 File Offset: 0x008ACD82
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

		// Token: 0x17006D25 RID: 27941
		// (get) Token: 0x06016BDC RID: 93148 RVA: 0x008AEBA8 File Offset: 0x008ACDA8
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

		// Token: 0x17006D26 RID: 27942
		// (get) Token: 0x06016BDD RID: 93149 RVA: 0x008AEC09 File Offset: 0x008ACE09
		// (set) Token: 0x06016BDE RID: 93150 RVA: 0x008AEC11 File Offset: 0x008ACE11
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

		// Token: 0x17006D27 RID: 27943
		// (get) Token: 0x06016BDF RID: 93151 RVA: 0x008AEC1A File Offset: 0x008ACE1A
		// (set) Token: 0x06016BE0 RID: 93152 RVA: 0x008AEC22 File Offset: 0x008ACE22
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

		// Token: 0x17006D28 RID: 27944
		// (get) Token: 0x06016BE1 RID: 93153 RVA: 0x008AEC2C File Offset: 0x008ACE2C
		// (set) Token: 0x06016BE2 RID: 93154 RVA: 0x008AEC55 File Offset: 0x008ACE55
		public virtual int NodeImageOffsetX
		{
			get
			{
				object obj = this.ViewState["NodeImageOffsetX"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["NodeImageOffsetX"] = value;
				this.m_IsClustered = true;
			}
		}

		// Token: 0x17006D29 RID: 27945
		// (get) Token: 0x06016BE3 RID: 93155 RVA: 0x008AEC74 File Offset: 0x008ACE74
		// (set) Token: 0x06016BE4 RID: 93156 RVA: 0x008AEC9D File Offset: 0x008ACE9D
		public virtual int NodeImageOffsetY
		{
			get
			{
				object obj = this.ViewState["NodeImageOffsetY"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["NodeImageOffsetY"] = value;
				this.m_IsClustered = true;
			}
		}

		// Token: 0x17006D2A RID: 27946
		// (get) Token: 0x06016BE5 RID: 93157 RVA: 0x008AECBC File Offset: 0x008ACEBC
		// (set) Token: 0x06016BE6 RID: 93158 RVA: 0x008AECE5 File Offset: 0x008ACEE5
		public virtual int NodeImageWidth
		{
			get
			{
				object obj = this.ViewState["NodeImageWidth"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["NodeImageWidth"] = value;
			}
		}

		// Token: 0x17006D2B RID: 27947
		// (get) Token: 0x06016BE7 RID: 93159 RVA: 0x008AED00 File Offset: 0x008ACF00
		// (set) Token: 0x06016BE8 RID: 93160 RVA: 0x008AED29 File Offset: 0x008ACF29
		public virtual int NodeImageHeight
		{
			get
			{
				object obj = this.ViewState["NodeImageHeight"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["NodeImageHeight"] = value;
			}
		}

		// Token: 0x17006D2C RID: 27948
		// (get) Token: 0x06016BE9 RID: 93161 RVA: 0x008AED44 File Offset: 0x008ACF44
		// (set) Token: 0x06016BEA RID: 93162 RVA: 0x008AED80 File Offset: 0x008ACF80
		public virtual string NodeImageUrl
		{
			get
			{
				object obj = this.ViewState["NodeImageUrl"];
				if (obj == null)
				{
					return "/" + SPUtility.ContextLayoutsFolder + "/images/nodearrow.png";
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["NodeImageUrl"] = value;
			}
		}

		// Token: 0x17006D2D RID: 27949
		// (get) Token: 0x06016BEB RID: 93163 RVA: 0x008AED94 File Offset: 0x008ACF94
		// (set) Token: 0x06016BEC RID: 93164 RVA: 0x008AEDBD File Offset: 0x008ACFBD
		public virtual int RTLNodeImageOffsetX
		{
			get
			{
				object obj = this.ViewState["RTLNodeImageOffsetX"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["RTLNodeImageOffsetX"] = value;
				this.m_IsClustered = true;
			}
		}

		// Token: 0x17006D2E RID: 27950
		// (get) Token: 0x06016BED RID: 93165 RVA: 0x008AEDDC File Offset: 0x008ACFDC
		// (set) Token: 0x06016BEE RID: 93166 RVA: 0x008AEE05 File Offset: 0x008AD005
		public virtual int RTLNodeImageOffsetY
		{
			get
			{
				object obj = this.ViewState["RTLNodeImageOffsetY"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["RTLNodeImageOffsetY"] = value;
				this.m_IsClustered = true;
			}
		}

		// Token: 0x17006D2F RID: 27951
		// (get) Token: 0x06016BEF RID: 93167 RVA: 0x008AEE24 File Offset: 0x008AD024
		// (set) Token: 0x06016BF0 RID: 93168 RVA: 0x008AEE4D File Offset: 0x008AD04D
		public virtual int RTLNodeImageWidth
		{
			get
			{
				object obj = this.ViewState["RTLNodeImageWidth"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["RTLNodeImageWidth"] = value;
			}
		}

		// Token: 0x17006D30 RID: 27952
		// (get) Token: 0x06016BF1 RID: 93169 RVA: 0x008AEE68 File Offset: 0x008AD068
		// (set) Token: 0x06016BF2 RID: 93170 RVA: 0x008AEE91 File Offset: 0x008AD091
		public virtual int RTLNodeImageHeight
		{
			get
			{
				object obj = this.ViewState["RTLNodeImageHeight"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["RTLNodeImageHeight"] = value;
			}
		}

		// Token: 0x17006D31 RID: 27953
		// (get) Token: 0x06016BF3 RID: 93171 RVA: 0x008AEEAC File Offset: 0x008AD0AC
		// (set) Token: 0x06016BF4 RID: 93172 RVA: 0x008AEEE8 File Offset: 0x008AD0E8
		public virtual string RTLNodeImageUrl
		{
			get
			{
				object obj = this.ViewState["RTLNodeImageUrl"];
				if (obj == null)
				{
					return "/" + SPUtility.ContextLayoutsFolder + "/images/nodearrowRTL.png";
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["RTLNodeImageUrl"] = value;
			}
		}

		// Token: 0x0400E884 RID: 59524
		private static readonly Guid EmptyProvidersKillSwitch = new Guid("608F3363-9A5F-4097-95A0-2E13F0DE13FF");

		// Token: 0x0400E885 RID: 59525
		private int m_siteMapProviderIndex;

		// Token: 0x0400E886 RID: 59526
		private int m_nodeCount;

		// Token: 0x0400E887 RID: 59527
		private bool m_isRTL;

		// Token: 0x0400E888 RID: 59528
		private string m_clusteredImageString;

		// Token: 0x0400E889 RID: 59529
		private string m_siteMapProviders = "";

		// Token: 0x0400E88A RID: 59530
		private List<string> m_providers;

		// Token: 0x0400E88B RID: 59531
		private bool m_hideInteriorRootNodes;

		// Token: 0x0400E88C RID: 59532
		private bool m_hideInteriorCurrentNodes;

		// Token: 0x0400E88D RID: 59533
		private bool m_IsClustered;
	}
}
