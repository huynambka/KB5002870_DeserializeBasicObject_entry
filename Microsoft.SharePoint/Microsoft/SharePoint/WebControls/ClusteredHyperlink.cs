using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002282 RID: 8834
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ClusteredHyperlink : HyperLink
	{
		// Token: 0x17006727 RID: 26407
		// (get) Token: 0x06015B34 RID: 88884 RVA: 0x00851258 File Offset: 0x0084F458
		// (set) Token: 0x06015B35 RID: 88885 RVA: 0x00851281 File Offset: 0x0084F481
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
				this.m_IsClustered = true;
			}
		}

		// Token: 0x17006728 RID: 26408
		// (get) Token: 0x06015B36 RID: 88886 RVA: 0x008512A0 File Offset: 0x0084F4A0
		// (set) Token: 0x06015B37 RID: 88887 RVA: 0x008512C9 File Offset: 0x0084F4C9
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
				this.m_IsClustered = true;
			}
		}

		// Token: 0x17006729 RID: 26409
		// (get) Token: 0x06015B38 RID: 88888 RVA: 0x008512E8 File Offset: 0x0084F4E8
		// (set) Token: 0x06015B39 RID: 88889 RVA: 0x008512F0 File Offset: 0x0084F4F0
		public bool TouchMode { get; set; }

		// Token: 0x1700672A RID: 26410
		// (get) Token: 0x06015B3A RID: 88890 RVA: 0x008512F9 File Offset: 0x0084F4F9
		// (set) Token: 0x06015B3B RID: 88891 RVA: 0x00851301 File Offset: 0x0084F501
		public int TouchModeHeight { get; set; }

		// Token: 0x1700672B RID: 26411
		// (get) Token: 0x06015B3C RID: 88892 RVA: 0x0085130A File Offset: 0x0084F50A
		// (set) Token: 0x06015B3D RID: 88893 RVA: 0x00851312 File Offset: 0x0084F512
		public int TouchModeWidth { get; set; }

		// Token: 0x1700672C RID: 26412
		// (get) Token: 0x06015B3E RID: 88894 RVA: 0x0085131B File Offset: 0x0084F51B
		// (set) Token: 0x06015B3F RID: 88895 RVA: 0x00851323 File Offset: 0x0084F523
		public int TouchModePaddingLeft { get; set; }

		// Token: 0x1700672D RID: 26413
		// (get) Token: 0x06015B40 RID: 88896 RVA: 0x0085132C File Offset: 0x0084F52C
		// (set) Token: 0x06015B41 RID: 88897 RVA: 0x00851334 File Offset: 0x0084F534
		public int TouchModePaddingTop { get; set; }

		// Token: 0x1700672E RID: 26414
		// (get) Token: 0x06015B42 RID: 88898 RVA: 0x0085133D File Offset: 0x0084F53D
		// (set) Token: 0x06015B43 RID: 88899 RVA: 0x00851345 File Offset: 0x0084F545
		public int TouchModePaddingRight { get; set; }

		// Token: 0x1700672F RID: 26415
		// (get) Token: 0x06015B44 RID: 88900 RVA: 0x0085134E File Offset: 0x0084F54E
		// (set) Token: 0x06015B45 RID: 88901 RVA: 0x00851356 File Offset: 0x0084F556
		public int TouchModePaddingBottom { get; set; }

		// Token: 0x17006730 RID: 26416
		// (get) Token: 0x06015B46 RID: 88902 RVA: 0x0085135F File Offset: 0x0084F55F
		// (set) Token: 0x06015B47 RID: 88903 RVA: 0x00851376 File Offset: 0x0084F576
		public string ThemeKey
		{
			get
			{
				return this.ViewState["ThemeKey"] as string;
			}
			set
			{
				this.ViewState["ThemeKey"] = value;
			}
		}

		// Token: 0x17006731 RID: 26417
		// (get) Token: 0x06015B48 RID: 88904 RVA: 0x0085138C File Offset: 0x0084F58C
		// (set) Token: 0x06015B49 RID: 88905 RVA: 0x008513B9 File Offset: 0x0084F5B9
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

		// Token: 0x17006732 RID: 26418
		// (get) Token: 0x06015B4A RID: 88906 RVA: 0x008513CC File Offset: 0x0084F5CC
		protected virtual bool UseImportant
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006733 RID: 26419
		// (get) Token: 0x06015B4B RID: 88907 RVA: 0x008513D0 File Offset: 0x0084F5D0
		// (set) Token: 0x06015B4C RID: 88908 RVA: 0x008513FD File Offset: 0x0084F5FD
		public virtual string OuterCssClass
		{
			get
			{
				object obj = this.ViewState["OuterCssClass"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["OuterCssClass"] = value;
			}
		}

		// Token: 0x06015B4D RID: 88909 RVA: 0x00851410 File Offset: 0x0084F610
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.m_IsClustered)
			{
				if (this.TouchMode)
				{
					double value = this.Height.Value;
					double value2 = this.Width.Value;
					this.Height = this.TouchModeHeight;
					this.Width = this.TouchModeWidth;
					if (!string.IsNullOrEmpty(this.OuterCssClass))
					{
						if (string.IsNullOrWhiteSpace(this.CssClass))
						{
							this.CssClass = SPHttpUtility.HtmlEncode(this.OuterCssClass);
						}
						else
						{
							this.CssClass = this.CssClass + " " + SPHttpUtility.HtmlEncode(this.OuterCssClass);
						}
					}
					base.RenderBeginTag(output);
					output.Write(string.Format(CultureInfo.InvariantCulture, "<span style=\"display:inline-block;overflow:hidden;height:{0}px;width:{1}px;padding-left:{2}px;padding-top:{3}px;padding-right:{4}px;padding-bottom:{5}px;\">", new object[]
					{
						value.ToString(CultureInfo.InvariantCulture),
						value2.ToString(CultureInfo.InvariantCulture),
						this.TouchModePaddingLeft,
						this.TouchModePaddingTop,
						this.TouchModePaddingRight,
						this.TouchModePaddingBottom
					}));
					if (!string.IsNullOrEmpty(this.ImageUrl))
					{
						string altText = this.GetAltText();
						string imageUrl = this.GetImageUrl();
						output.Write(string.Format(CultureInfo.InvariantCulture, "<span style=\"height:{0}px;width:{1}px;position:relative;display:inline-block;overflow:hidden;\" class=\"s4-clust\">", new object[]
						{
							value.ToString(CultureInfo.InvariantCulture),
							value2.ToString(CultureInfo.InvariantCulture)
						}));
						output.Write(string.Format(CultureInfo.InvariantCulture, "<img src=\"{0}\"{1} style=\"border:0;position:absolute;left:-{2}px{4};top:-{3}px{4};\" />", new object[]
						{
							imageUrl,
							string.Format(CultureInfo.InvariantCulture, " alt=\"{0}\"", new object[] { SPHttpUtility.HtmlEncode(altText) }),
							this.OffsetX,
							this.OffsetY,
							this.UseImportant ? " !important" : string.Empty
						}));
						output.Write("</span>");
						output.Write("</span>");
					}
					base.RenderChildren(output);
					base.RenderEndTag(output);
					return;
				}
				output.AddStyleAttribute(HtmlTextWriterStyle.Height, this.Height.Value.ToString(CultureInfo.InvariantCulture));
				output.AddStyleAttribute(HtmlTextWriterStyle.Width, this.Width.Value.ToString(CultureInfo.InvariantCulture));
				output.AddStyleAttribute(HtmlTextWriterStyle.Position, "relative");
				output.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline-block");
				output.AddStyleAttribute(HtmlTextWriterStyle.Overflow, "hidden");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "s4-clust" + (string.IsNullOrEmpty(this.OuterCssClass) ? string.Empty : (" " + SPHttpUtility.HtmlEncode(this.OuterCssClass))));
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				base.RenderBeginTag(output);
				if (!string.IsNullOrEmpty(this.ImageUrl))
				{
					string altText2 = this.GetAltText();
					string imageUrl2 = this.GetImageUrl();
					output.AddAttribute(HtmlTextWriterAttribute.Src, imageUrl2);
					output.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(altText2));
					output.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0");
					output.AddStyleAttribute(HtmlTextWriterStyle.Position, "absolute");
					output.AddStyleAttribute(HtmlTextWriterStyle.Left, string.Format(CultureInfo.InvariantCulture, "-{0}px{1}", new object[]
					{
						this.OffsetX.ToString(CultureInfo.InvariantCulture),
						this.UseImportant ? " !important" : string.Empty
					}));
					output.AddStyleAttribute(HtmlTextWriterStyle.Top, string.Format(CultureInfo.InvariantCulture, "-{0}px{1}", new object[]
					{
						this.OffsetY.ToString(CultureInfo.InvariantCulture),
						this.UseImportant ? " !important" : string.Empty
					}));
					output.RenderBeginTag(HtmlTextWriterTag.Img);
					output.RenderEndTag();
					base.RenderChildren(output);
					base.RenderEndTag(output);
					output.RenderEndTag();
					return;
				}
			}
			else
			{
				this.CssClass = this.CssClass + " " + this.OuterCssClass;
				base.Render(output);
			}
		}

		// Token: 0x06015B4E RID: 88910 RVA: 0x0085183C File Offset: 0x0084FA3C
		private string GetImageUrl()
		{
			string text = SPUtility.GetUrlFromLCIDTokenUrl(this.ImageUrl);
			if (!string.IsNullOrEmpty(this.ThemeKey))
			{
				text = SPUtility.GetThemedImageUrl(text, this.ThemeKey);
			}
			return SPHttpUtility.HtmlEncode(text);
		}

		// Token: 0x06015B4F RID: 88911 RVA: 0x00851878 File Offset: 0x0084FA78
		private string GetAltText()
		{
			string text;
			if (!string.IsNullOrEmpty(this.AlternateText))
			{
				text = this.AlternateText;
			}
			else if (!string.IsNullOrEmpty(this.Text))
			{
				text = this.Text;
			}
			else
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0400DFC5 RID: 57285
		private bool m_IsClustered;
	}
}
