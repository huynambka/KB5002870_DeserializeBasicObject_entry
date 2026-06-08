using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200225E RID: 8798
	public class SPPromotedActionButton : LinkButton
	{
		// Token: 0x17006640 RID: 26176
		// (get) Token: 0x06015889 RID: 88201 RVA: 0x00844664 File Offset: 0x00842864
		// (set) Token: 0x0601588A RID: 88202 RVA: 0x00844691 File Offset: 0x00842891
		public virtual string ImageUrl
		{
			get
			{
				object obj = this.ViewState["ImageUrl"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["ImageUrl"] = value;
			}
		}

		// Token: 0x17006641 RID: 26177
		// (get) Token: 0x0601588B RID: 88203 RVA: 0x008446A4 File Offset: 0x008428A4
		// (set) Token: 0x0601588C RID: 88204 RVA: 0x008446CD File Offset: 0x008428CD
		public virtual int OffsetX
		{
			get
			{
				object obj = this.ViewState["OffsetX"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["OffsetX"] = value;
			}
		}

		// Token: 0x17006642 RID: 26178
		// (get) Token: 0x0601588D RID: 88205 RVA: 0x008446E8 File Offset: 0x008428E8
		// (set) Token: 0x0601588E RID: 88206 RVA: 0x00844711 File Offset: 0x00842911
		public virtual int OffsetY
		{
			get
			{
				object obj = this.ViewState["OffsetY"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["OffsetY"] = value;
			}
		}

		// Token: 0x17006643 RID: 26179
		// (get) Token: 0x0601588F RID: 88207 RVA: 0x0084472C File Offset: 0x0084292C
		// (set) Token: 0x06015890 RID: 88208 RVA: 0x00844755 File Offset: 0x00842955
		public virtual int HoverOffsetX
		{
			get
			{
				object obj = this.ViewState["HoverOffsetX"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["HoverOffsetX"] = value;
			}
		}

		// Token: 0x17006644 RID: 26180
		// (get) Token: 0x06015891 RID: 88209 RVA: 0x00844770 File Offset: 0x00842970
		// (set) Token: 0x06015892 RID: 88210 RVA: 0x00844799 File Offset: 0x00842999
		public virtual int HoverOffsetY
		{
			get
			{
				object obj = this.ViewState["HoverOffsetY"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["HoverOffsetY"] = value;
			}
		}

		// Token: 0x17006645 RID: 26181
		// (get) Token: 0x06015893 RID: 88211 RVA: 0x008447B4 File Offset: 0x008429B4
		// (set) Token: 0x06015894 RID: 88212 RVA: 0x008447E1 File Offset: 0x008429E1
		public override Unit Width
		{
			get
			{
				object obj = this.ViewState["Width"];
				if (obj == null)
				{
					return Unit.Empty;
				}
				return (Unit)obj;
			}
			set
			{
				this.ViewState["Width"] = value;
			}
		}

		// Token: 0x17006646 RID: 26182
		// (get) Token: 0x06015895 RID: 88213 RVA: 0x008447FC File Offset: 0x008429FC
		// (set) Token: 0x06015896 RID: 88214 RVA: 0x00844829 File Offset: 0x00842A29
		public override Unit Height
		{
			get
			{
				object obj = this.ViewState["Height"];
				if (obj == null)
				{
					return Unit.Empty;
				}
				return (Unit)obj;
			}
			set
			{
				this.ViewState["Height"] = value;
			}
		}

		// Token: 0x17006647 RID: 26183
		// (get) Token: 0x06015897 RID: 88215 RVA: 0x00844844 File Offset: 0x00842A44
		// (set) Token: 0x06015898 RID: 88216 RVA: 0x00844871 File Offset: 0x00842A71
		public virtual string ThemeKey
		{
			get
			{
				object obj = this.ViewState["ThemeKey"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["ThemeKey"] = value;
			}
		}

		// Token: 0x17006648 RID: 26184
		// (get) Token: 0x06015899 RID: 88217 RVA: 0x00844884 File Offset: 0x00842A84
		// (set) Token: 0x0601589A RID: 88218 RVA: 0x008448B1 File Offset: 0x00842AB1
		public virtual string AlternateText
		{
			get
			{
				object obj = this.ViewState["AlternateText"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["AlternateText"] = value;
			}
		}

		// Token: 0x17006649 RID: 26185
		// (get) Token: 0x0601589B RID: 88219 RVA: 0x008448C4 File Offset: 0x00842AC4
		// (set) Token: 0x0601589C RID: 88220 RVA: 0x008448F1 File Offset: 0x00842AF1
		public override string Text
		{
			get
			{
				object obj = this.ViewState["Text"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["Text"] = value;
			}
		}

		// Token: 0x0601589D RID: 88221 RVA: 0x00844904 File Offset: 0x00842B04
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			if (!string.IsNullOrEmpty(this.ImageUrl))
			{
				this.m_image = new ClusteredImage();
				this.m_image.Width = this.Width;
				this.m_image.Height = this.Height;
				this.m_image.OffsetX = this.OffsetX;
				this.m_image.OffsetY = this.OffsetY;
				this.m_image.ImageUrl = this.ImageUrl;
				this.m_image.ThemeKey = this.ThemeKey;
				this.m_image.ClassName = "ms-promotedActionButton-icon";
				this.m_image.AlternateText = (string.IsNullOrEmpty(this.AlternateText) ? this.Text : this.AlternateText);
				this.m_image.UseImportantRule = false;
				this.Controls.Add(this.m_image);
			}
		}

		// Token: 0x0601589E RID: 88222 RVA: 0x008449EB File Offset: 0x00842BEB
		protected override void OnPreRender(EventArgs e)
		{
			this.CssClass = "ms-promotedActionButton";
		}

		// Token: 0x0601589F RID: 88223 RVA: 0x008449F8 File Offset: 0x00842BF8
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			if (this.m_image != null)
			{
				writer.AddAttribute("onmouseover", string.Format(CultureInfo.InvariantCulture, "this.firstChild.firstChild.style.left='-{0}px'; this.firstChild.firstChild.style.top='-{1}px';", new object[] { this.HoverOffsetX, this.HoverOffsetY }));
				writer.AddAttribute("onmouseout", string.Format(CultureInfo.InvariantCulture, "this.firstChild.firstChild.style.left='-{0}px'; this.firstChild.firstChild.style.top='-{1}px';", new object[] { this.OffsetX, this.OffsetY }));
			}
			base.AddAttributesToRender(writer);
		}

		// Token: 0x060158A0 RID: 88224 RVA: 0x00844A90 File Offset: 0x00842C90
		protected override void RenderContents(HtmlTextWriter output)
		{
			if (this.m_image != null)
			{
				this.m_image.RenderControl(output);
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-promotedActionButton-text");
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.Write(SPHttpUtility.HtmlEncode(this.Text));
			output.RenderEndTag();
		}

		// Token: 0x0400DEB2 RID: 57010
		private ClusteredImage m_image;
	}
}
