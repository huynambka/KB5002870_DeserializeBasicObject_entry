using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002423 RID: 9251
	[ParseChildren(false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class PopoutMenu : WebControl, INamingContainer
	{
		// Token: 0x17006D0F RID: 27919
		// (get) Token: 0x06016BA6 RID: 93094 RVA: 0x008ADA14 File Offset: 0x008ABC14
		// (set) Token: 0x06016BA7 RID: 93095 RVA: 0x008ADA1C File Offset: 0x008ABC1C
		public string IconUrl
		{
			get
			{
				return this.m_iconUrl;
			}
			set
			{
				this.m_iconUrl = value;
			}
		}

		// Token: 0x17006D10 RID: 27920
		// (get) Token: 0x06016BA8 RID: 93096 RVA: 0x008ADA25 File Offset: 0x008ABC25
		// (set) Token: 0x06016BA9 RID: 93097 RVA: 0x008ADA2D File Offset: 0x008ABC2D
		public string HoverIconUrl
		{
			get
			{
				return this.m_hoverIconUrl;
			}
			set
			{
				this.m_hoverIconUrl = value;
			}
		}

		// Token: 0x17006D11 RID: 27921
		// (get) Token: 0x06016BAA RID: 93098 RVA: 0x008ADA36 File Offset: 0x008ABC36
		// (set) Token: 0x06016BAB RID: 93099 RVA: 0x008ADA3E File Offset: 0x008ABC3E
		public string IconAlt
		{
			get
			{
				return this.m_iconAlt;
			}
			set
			{
				this.m_iconAlt = value;
			}
		}

		// Token: 0x17006D12 RID: 27922
		// (get) Token: 0x06016BAC RID: 93100 RVA: 0x008ADA47 File Offset: 0x008ABC47
		// (set) Token: 0x06016BAD RID: 93101 RVA: 0x008ADA4F File Offset: 0x008ABC4F
		public string LabelText
		{
			get
			{
				return this.m_labelText;
			}
			set
			{
				this.m_labelText = value;
			}
		}

		// Token: 0x17006D13 RID: 27923
		// (get) Token: 0x06016BAE RID: 93102 RVA: 0x008ADA58 File Offset: 0x008ABC58
		// (set) Token: 0x06016BAF RID: 93103 RVA: 0x008ADA60 File Offset: 0x008ABC60
		public string AnchorCss
		{
			get
			{
				return this.m_anchorCss;
			}
			set
			{
				this.m_anchorCss = value;
			}
		}

		// Token: 0x17006D14 RID: 27924
		// (get) Token: 0x06016BB0 RID: 93104 RVA: 0x008ADA69 File Offset: 0x008ABC69
		// (set) Token: 0x06016BB1 RID: 93105 RVA: 0x008ADA7F File Offset: 0x008ABC7F
		public string AnchorOpenCss
		{
			get
			{
				if (this.m_anchorOpenCss == null)
				{
					return "";
				}
				return this.m_anchorOpenCss;
			}
			set
			{
				this.m_anchorOpenCss = value;
			}
		}

		// Token: 0x17006D15 RID: 27925
		// (get) Token: 0x06016BB2 RID: 93106 RVA: 0x008ADA88 File Offset: 0x008ABC88
		// (set) Token: 0x06016BB3 RID: 93107 RVA: 0x008ADA90 File Offset: 0x008ABC90
		public string MenuCss
		{
			get
			{
				return this.m_menuCss;
			}
			set
			{
				this.m_menuCss = value;
			}
		}

		// Token: 0x17006D16 RID: 27926
		// (get) Token: 0x06016BB4 RID: 93108 RVA: 0x008ADA99 File Offset: 0x008ABC99
		// (set) Token: 0x06016BB5 RID: 93109 RVA: 0x008ADAA1 File Offset: 0x008ABCA1
		public string ThemeKey
		{
			get
			{
				return this.m_themeKey;
			}
			set
			{
				this.m_themeKey = value;
			}
		}

		// Token: 0x17006D17 RID: 27927
		// (get) Token: 0x06016BB6 RID: 93110 RVA: 0x008ADAAA File Offset: 0x008ABCAA
		// (set) Token: 0x06016BB7 RID: 93111 RVA: 0x008ADAB2 File Offset: 0x008ABCB2
		public int IconOffsetX
		{
			get
			{
				return this.m_iconOffsetX;
			}
			set
			{
				this.m_iconOffsetX = value;
				this.m_IsClustered = true;
			}
		}

		// Token: 0x17006D18 RID: 27928
		// (get) Token: 0x06016BB8 RID: 93112 RVA: 0x008ADAC2 File Offset: 0x008ABCC2
		// (set) Token: 0x06016BB9 RID: 93113 RVA: 0x008ADACA File Offset: 0x008ABCCA
		public int IconOffsetY
		{
			get
			{
				return this.m_iconOffsetY;
			}
			set
			{
				this.m_iconOffsetY = value;
				this.m_IsClustered = true;
			}
		}

		// Token: 0x17006D19 RID: 27929
		// (get) Token: 0x06016BBA RID: 93114 RVA: 0x008ADADA File Offset: 0x008ABCDA
		// (set) Token: 0x06016BBB RID: 93115 RVA: 0x008ADAE2 File Offset: 0x008ABCE2
		public int IconWidth
		{
			get
			{
				return this.m_iconWidth;
			}
			set
			{
				this.m_iconWidth = value;
			}
		}

		// Token: 0x17006D1A RID: 27930
		// (get) Token: 0x06016BBC RID: 93116 RVA: 0x008ADAEB File Offset: 0x008ABCEB
		// (set) Token: 0x06016BBD RID: 93117 RVA: 0x008ADAF3 File Offset: 0x008ABCF3
		public int IconHeight
		{
			get
			{
				return this.m_iconHeight;
			}
			set
			{
				this.m_iconHeight = value;
			}
		}

		// Token: 0x17006D1B RID: 27931
		// (get) Token: 0x06016BBE RID: 93118 RVA: 0x008ADAFC File Offset: 0x008ABCFC
		// (set) Token: 0x06016BBF RID: 93119 RVA: 0x008ADB04 File Offset: 0x008ABD04
		public int HoverIconOffsetX
		{
			get
			{
				return this.m_hoverIconOffsetX;
			}
			set
			{
				this.m_hoverIconOffsetX = value;
				this.m_HoverIsClustered = true;
			}
		}

		// Token: 0x17006D1C RID: 27932
		// (get) Token: 0x06016BC0 RID: 93120 RVA: 0x008ADB14 File Offset: 0x008ABD14
		// (set) Token: 0x06016BC1 RID: 93121 RVA: 0x008ADB1C File Offset: 0x008ABD1C
		public int HoverIconOffsetY
		{
			get
			{
				return this.m_hoverIconOffsetY;
			}
			set
			{
				this.m_hoverIconOffsetY = value;
				this.m_HoverIsClustered = true;
			}
		}

		// Token: 0x17006D1D RID: 27933
		// (get) Token: 0x06016BC2 RID: 93122 RVA: 0x008ADB2C File Offset: 0x008ABD2C
		// (set) Token: 0x06016BC3 RID: 93123 RVA: 0x008ADB34 File Offset: 0x008ABD34
		public int HoverIconWidth
		{
			get
			{
				return this.m_hoverIconWidth;
			}
			set
			{
				this.m_hoverIconWidth = value;
			}
		}

		// Token: 0x17006D1E RID: 27934
		// (get) Token: 0x06016BC4 RID: 93124 RVA: 0x008ADB3D File Offset: 0x008ABD3D
		// (set) Token: 0x06016BC5 RID: 93125 RVA: 0x008ADB45 File Offset: 0x008ABD45
		public int HoverIconHeight
		{
			get
			{
				return this.m_hoverIconHeight;
			}
			set
			{
				this.m_hoverIconHeight = value;
			}
		}

		// Token: 0x06016BC6 RID: 93126 RVA: 0x008ADB4E File Offset: 0x008ABD4E
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.IconUrl = SPUtility.GetThemedImageUrl(this.IconUrl, this.ThemeKey);
			this.HoverIconUrl = SPUtility.GetThemedImageUrl(this.HoverIconUrl, this.ThemeKey);
		}

		// Token: 0x06016BC7 RID: 93127 RVA: 0x008ADB88 File Offset: 0x008ABD88
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			ScriptLink.RegisterOnDemand(this.Page, "SP.js", false);
			if (!string.IsNullOrEmpty(this.HoverIconUrl) && (this.m_IsClustered ^ this.m_HoverIsClustered))
			{
				throw new SPException(SPResource.GetString("PopoutMenuBothImagesMustBeClustered", new object[0]));
			}
			ImageLink.AddImageToPage(this.IconUrl);
			ImageLink.AddImageToPage(this.HoverIconUrl);
		}

		// Token: 0x06016BC8 RID: 93128 RVA: 0x008ADBF8 File Offset: 0x008ABDF8
		protected override void Render(HtmlTextWriter writer)
		{
			string text = string.Empty;
			if (this.m_HoverIsClustered)
			{
				text = (string.IsNullOrEmpty(this.HoverIconUrl) ? "" : string.Format("CoreInvoke('PopoutMenuMaybeSwapImageClustered', '{0}', '{1}', '{2}', {3}, {4}, {5}, {6});", new object[]
				{
					this.ID + "-anchor",
					this.ID + "-img",
					this.HoverIconUrl,
					this.HoverIconOffsetX,
					this.HoverIconOffsetY,
					this.HoverIconHeight,
					this.HoverIconWidth
				}));
			}
			else
			{
				text = (string.IsNullOrEmpty(this.HoverIconUrl) ? "" : string.Format("CoreInvoke('PopoutMenuMaybeSwapImage', '{0}', '{1}', '{2}');", this.ID + "-anchor", this.ID + "-img", this.HoverIconUrl));
			}
			string text2 = string.Empty;
			if (this.m_IsClustered && !string.IsNullOrEmpty(this.HoverIconUrl))
			{
				text2 = string.Format("CoreInvoke('callOpenBreadcrumbMenu', event, '{0}', '{1}', '{2}', '{3}', '{4}', '{5}', {6}, {7}, {8}, {9}, {10});{11} return false;", new object[]
				{
					this.ID + "-anchor",
					this.ID + "-menu",
					this.ID + "-img",
					this.AnchorOpenCss,
					SPResource.GetString("DirectionDirValue", new object[0]),
					this.IconUrl,
					"true",
					this.IconOffsetX,
					this.IconOffsetY,
					this.IconHeight,
					this.IconWidth,
					text
				});
			}
			else
			{
				text2 = string.Format("CoreInvoke('callOpenBreadcrumbMenu', event, '{0}', '{1}', '{2}', '{3}', '{4}', '{5}', {6});{7} return false;", new object[]
				{
					this.ID + "-anchor",
					this.ID + "-menu",
					this.ID + "-img",
					this.AnchorOpenCss,
					SPResource.GetString("DirectionDirValue", new object[0]),
					string.IsNullOrEmpty(this.HoverIconUrl) ? "" : this.IconUrl,
					"false",
					text
				});
			}
			string text3 = "";
			string text4 = "";
			if (!string.IsNullOrEmpty(this.HoverIconUrl))
			{
				string text5 = "CoreInvoke('PopoutMenuMaybeSwapImageClustered', '{0}-anchor', '{0}-img', '{1}', {2}, {3}, {4}, {5});";
				string text6 = "CoreInvoke('PopoutMenuMaybeSwapImage', '{0}-anchor', '{0}-img', '{1}');";
				if (this.m_HoverIsClustered)
				{
					text3 = string.Format(text5, new object[] { this.ID, this.HoverIconUrl, this.HoverIconOffsetX, this.HoverIconOffsetY, this.HoverIconHeight, this.HoverIconWidth });
				}
				else
				{
					text3 = string.Format(text6, this.ID, this.HoverIconUrl);
				}
				if (this.m_IsClustered)
				{
					text4 = string.Format(text5, new object[] { this.ID, this.IconUrl, this.IconOffsetX, this.IconOffsetY, this.IconHeight, this.IconWidth });
				}
				else
				{
					text4 = string.Format(text6, this.ID, this.IconUrl);
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (this.m_IsClustered)
			{
				stringBuilder.Append(string.Format("<span class=\"{0}\">", this.AnchorCss));
				ClusteredHyperlink clusteredHyperlink = new ClusteredHyperlink();
				clusteredHyperlink.OffsetX = this.m_iconOffsetX;
				clusteredHyperlink.OffsetY = this.m_iconOffsetY;
				clusteredHyperlink.Height = this.m_iconHeight;
				clusteredHyperlink.Width = this.m_iconWidth;
				clusteredHyperlink.ImageUrl = SPHttpUtility.UrlPathEncode(this.m_iconUrl, false, true);
				clusteredHyperlink.ID = this.ID + "-anchor";
				clusteredHyperlink.Text = SPHttpUtility.NoEncode(this.IconAlt);
				clusteredHyperlink.NavigateUrl = "javascript:;";
				clusteredHyperlink.Attributes.Add("onclick", text2);
				clusteredHyperlink.Attributes.Add("onmouseover", text3);
				clusteredHyperlink.Attributes.Add("onmouseout", text4);
				clusteredHyperlink.Attributes.Add("title", this.IconAlt);
				using (StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
				{
					using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter))
					{
						clusteredHyperlink.RenderControl(htmlTextWriter);
					}
				}
				stringBuilder.Append("</span>");
			}
			else
			{
				stringBuilder.Append(string.Format("<a href=\"#\" class=\"{0}\" id=\"{1}\" onclick=\"{2}\" onmouseover=\"{3}\" onmouseout=\"{4}\" title=\"{5}\">", new object[]
				{
					this.AnchorCss,
					this.ID + "-anchor",
					text2,
					text3,
					text4,
					this.IconAlt
				}));
				if (!string.IsNullOrEmpty(this.IconUrl))
				{
					stringBuilder.Append(string.Format("<img src=\"{0}\" id=\"{1}\" />", this.IconUrl, this.ID + "-img"));
				}
				if (!string.IsNullOrEmpty(this.LabelText))
				{
					stringBuilder.Append(string.Format("{0}", this.LabelText));
				}
				stringBuilder.Append("</a>");
			}
			stringBuilder.Append(string.Format("<div class=\"ms-popoutMenu {0}\" id=\"{1}\" style=\"display:none;\">", this.MenuCss, this.ID + "-menu"));
			writer.Write(stringBuilder.ToString());
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				control.RenderControl(writer);
			}
			string text7 = "</div>";
			writer.Write(text7);
		}

		// Token: 0x0400E872 RID: 59506
		private string m_iconUrl = "";

		// Token: 0x0400E873 RID: 59507
		private string m_hoverIconUrl;

		// Token: 0x0400E874 RID: 59508
		private string m_iconAlt = "";

		// Token: 0x0400E875 RID: 59509
		private string m_labelText = "";

		// Token: 0x0400E876 RID: 59510
		private string m_anchorCss = "";

		// Token: 0x0400E877 RID: 59511
		private string m_anchorOpenCss = "";

		// Token: 0x0400E878 RID: 59512
		private string m_menuCss = "";

		// Token: 0x0400E879 RID: 59513
		private string m_themeKey;

		// Token: 0x0400E87A RID: 59514
		private bool m_IsClustered;

		// Token: 0x0400E87B RID: 59515
		private int m_iconOffsetX;

		// Token: 0x0400E87C RID: 59516
		private int m_iconOffsetY;

		// Token: 0x0400E87D RID: 59517
		private int m_iconWidth;

		// Token: 0x0400E87E RID: 59518
		private int m_iconHeight;

		// Token: 0x0400E87F RID: 59519
		private bool m_HoverIsClustered;

		// Token: 0x0400E880 RID: 59520
		private int m_hoverIconOffsetX;

		// Token: 0x0400E881 RID: 59521
		private int m_hoverIconOffsetY;

		// Token: 0x0400E882 RID: 59522
		private int m_hoverIconWidth;

		// Token: 0x0400E883 RID: 59523
		private int m_hoverIconHeight;
	}
}
