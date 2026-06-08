using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002433 RID: 9267
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPDirectionalHoverLinkButton : SPLinkButton
	{
		// Token: 0x17006D4F RID: 27983
		// (get) Token: 0x06016C63 RID: 93283 RVA: 0x008B1BAE File Offset: 0x008AFDAE
		// (set) Token: 0x06016C64 RID: 93284 RVA: 0x008B1BDC File Offset: 0x008AFDDC
		public int OffsetX
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (SPResource.GetString("DirectionDirValue", new object[0]) == "ltr")
				{
					return this.LTROffsetX;
				}
				return this.RTLOffsetX;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.RTLOffsetX = value;
				this.LTROffsetX = value;
			}
		}

		// Token: 0x17006D50 RID: 27984
		// (get) Token: 0x06016C65 RID: 93285 RVA: 0x008B1BF9 File Offset: 0x008AFDF9
		// (set) Token: 0x06016C66 RID: 93286 RVA: 0x008B1C24 File Offset: 0x008AFE24
		public int OffsetY
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (SPResource.GetString("DirectionDirValue", new object[0]) == "ltr")
				{
					return this.LTROffsetY;
				}
				return this.RTLOffsetY;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.RTLOffsetY = value;
				this.LTROffsetY = value;
			}
		}

		// Token: 0x17006D51 RID: 27985
		// (get) Token: 0x06016C67 RID: 93287 RVA: 0x008B1C41 File Offset: 0x008AFE41
		// (set) Token: 0x06016C68 RID: 93288 RVA: 0x008B1C6C File Offset: 0x008AFE6C
		public int LTROffsetX
		{
			get
			{
				if (this.ViewState["LTROffsetX"] == null)
				{
					return 0;
				}
				return (int)this.ViewState["LTROffsetX"];
			}
			set
			{
				this.ViewState["LTROffsetX"] = value;
			}
		}

		// Token: 0x17006D52 RID: 27986
		// (get) Token: 0x06016C69 RID: 93289 RVA: 0x008B1C84 File Offset: 0x008AFE84
		// (set) Token: 0x06016C6A RID: 93290 RVA: 0x008B1CAF File Offset: 0x008AFEAF
		public int LTROffsetY
		{
			get
			{
				if (this.ViewState["LTROffsetY"] == null)
				{
					return 0;
				}
				return (int)this.ViewState["LTROffsetY"];
			}
			set
			{
				this.ViewState["LTROffsetY"] = value;
			}
		}

		// Token: 0x17006D53 RID: 27987
		// (get) Token: 0x06016C6B RID: 93291 RVA: 0x008B1CC7 File Offset: 0x008AFEC7
		// (set) Token: 0x06016C6C RID: 93292 RVA: 0x008B1CF2 File Offset: 0x008AFEF2
		public int RTLOffsetX
		{
			get
			{
				if (this.ViewState["RTLOffsetX"] == null)
				{
					return 0;
				}
				return (int)this.ViewState["RTLOffsetX"];
			}
			set
			{
				this.ViewState["RTLOffsetX"] = value;
			}
		}

		// Token: 0x17006D54 RID: 27988
		// (get) Token: 0x06016C6D RID: 93293 RVA: 0x008B1D0A File Offset: 0x008AFF0A
		// (set) Token: 0x06016C6E RID: 93294 RVA: 0x008B1D35 File Offset: 0x008AFF35
		public int RTLOffsetY
		{
			get
			{
				if (this.ViewState["RTLOffsetY"] == null)
				{
					return 0;
				}
				return (int)this.ViewState["RTLOffsetY"];
			}
			set
			{
				this.ViewState["RTLOffsetY"] = value;
			}
		}

		// Token: 0x17006D55 RID: 27989
		// (get) Token: 0x06016C6F RID: 93295 RVA: 0x008B1D4D File Offset: 0x008AFF4D
		// (set) Token: 0x06016C70 RID: 93296 RVA: 0x008B1D78 File Offset: 0x008AFF78
		public int HoverOffsetX
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (SPResource.GetString("DirectionDirValue", new object[0]) == "ltr")
				{
					return this.LTRHoverOffsetX;
				}
				return this.RTLHoverOffsetX;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.RTLHoverOffsetX = value;
				this.LTRHoverOffsetX = value;
			}
		}

		// Token: 0x17006D56 RID: 27990
		// (get) Token: 0x06016C71 RID: 93297 RVA: 0x008B1D95 File Offset: 0x008AFF95
		// (set) Token: 0x06016C72 RID: 93298 RVA: 0x008B1DC0 File Offset: 0x008AFFC0
		public int HoverOffsetY
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (SPResource.GetString("DirectionDirValue", new object[0]) == "ltr")
				{
					return this.LTRHoverOffsetY;
				}
				return this.RTLHoverOffsetY;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.RTLHoverOffsetY = value;
				this.LTRHoverOffsetY = value;
			}
		}

		// Token: 0x17006D57 RID: 27991
		// (get) Token: 0x06016C73 RID: 93299 RVA: 0x008B1DDD File Offset: 0x008AFFDD
		// (set) Token: 0x06016C74 RID: 93300 RVA: 0x008B1E08 File Offset: 0x008B0008
		public int LTRHoverOffsetX
		{
			get
			{
				if (this.ViewState["LTRHoverOffsetX"] == null)
				{
					return 0;
				}
				return (int)this.ViewState["LTRHoverOffsetX"];
			}
			set
			{
				this.ViewState["LTRHoverOffsetX"] = value;
			}
		}

		// Token: 0x17006D58 RID: 27992
		// (get) Token: 0x06016C75 RID: 93301 RVA: 0x008B1E20 File Offset: 0x008B0020
		// (set) Token: 0x06016C76 RID: 93302 RVA: 0x008B1E4B File Offset: 0x008B004B
		public int LTRHoverOffsetY
		{
			get
			{
				if (this.ViewState["LTRHoverOffsetY"] == null)
				{
					return 0;
				}
				return (int)this.ViewState["LTRHoverOffsetY"];
			}
			set
			{
				this.ViewState["LTRHoverOffsetY"] = value;
			}
		}

		// Token: 0x17006D59 RID: 27993
		// (get) Token: 0x06016C77 RID: 93303 RVA: 0x008B1E63 File Offset: 0x008B0063
		// (set) Token: 0x06016C78 RID: 93304 RVA: 0x008B1E8E File Offset: 0x008B008E
		public int RTLHoverOffsetX
		{
			get
			{
				if (this.ViewState["RTLHoverOffsetX"] == null)
				{
					return 0;
				}
				return (int)this.ViewState["RTLHoverOffsetX"];
			}
			set
			{
				this.ViewState["RTLHoverOffsetX"] = value;
			}
		}

		// Token: 0x17006D5A RID: 27994
		// (get) Token: 0x06016C79 RID: 93305 RVA: 0x008B1EA6 File Offset: 0x008B00A6
		// (set) Token: 0x06016C7A RID: 93306 RVA: 0x008B1ED1 File Offset: 0x008B00D1
		public int RTLHoverOffsetY
		{
			get
			{
				if (this.ViewState["RTLHoverOffsetY"] == null)
				{
					return 0;
				}
				return (int)this.ViewState["RTLHoverOffsetY"];
			}
			set
			{
				this.ViewState["RTLHoverOffsetY"] = value;
			}
		}

		// Token: 0x17006D5B RID: 27995
		// (get) Token: 0x06016C7B RID: 93307 RVA: 0x008B1EE9 File Offset: 0x008B00E9
		// (set) Token: 0x06016C7C RID: 93308 RVA: 0x008B1F14 File Offset: 0x008B0114
		public int PressedOffsetX
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (SPResource.GetString("DirectionDirValue", new object[0]) == "ltr")
				{
					return this.LTRPressedOffsetX;
				}
				return this.RTLPressedOffsetX;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.RTLPressedOffsetX = value;
				this.LTRPressedOffsetX = value;
			}
		}

		// Token: 0x17006D5C RID: 27996
		// (get) Token: 0x06016C7D RID: 93309 RVA: 0x008B1F31 File Offset: 0x008B0131
		// (set) Token: 0x06016C7E RID: 93310 RVA: 0x008B1F5C File Offset: 0x008B015C
		public int PressedOffsetY
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (SPResource.GetString("DirectionDirValue", new object[0]) == "ltr")
				{
					return this.LTRPressedOffsetY;
				}
				return this.RTLPressedOffsetY;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.RTLPressedOffsetY = value;
				this.LTRPressedOffsetY = value;
			}
		}

		// Token: 0x17006D5D RID: 27997
		// (get) Token: 0x06016C7F RID: 93311 RVA: 0x008B1F79 File Offset: 0x008B0179
		// (set) Token: 0x06016C80 RID: 93312 RVA: 0x008B1FA4 File Offset: 0x008B01A4
		public int LTRPressedOffsetX
		{
			get
			{
				if (this.ViewState["LTRPressedOffsetX"] == null)
				{
					return 0;
				}
				return (int)this.ViewState["LTRPressedOffsetX"];
			}
			set
			{
				this.ViewState["LTRPressedOffsetX"] = value;
			}
		}

		// Token: 0x17006D5E RID: 27998
		// (get) Token: 0x06016C81 RID: 93313 RVA: 0x008B1FBC File Offset: 0x008B01BC
		// (set) Token: 0x06016C82 RID: 93314 RVA: 0x008B1FE7 File Offset: 0x008B01E7
		public int LTRPressedOffsetY
		{
			get
			{
				if (this.ViewState["LTRPressedOffsetY"] == null)
				{
					return 0;
				}
				return (int)this.ViewState["LTRPressedOffsetY"];
			}
			set
			{
				this.ViewState["LTRPressedOffsetY"] = value;
			}
		}

		// Token: 0x17006D5F RID: 27999
		// (get) Token: 0x06016C83 RID: 93315 RVA: 0x008B1FFF File Offset: 0x008B01FF
		// (set) Token: 0x06016C84 RID: 93316 RVA: 0x008B202A File Offset: 0x008B022A
		public int RTLPressedOffsetX
		{
			get
			{
				if (this.ViewState["RTLPressedOffsetX"] == null)
				{
					return 0;
				}
				return (int)this.ViewState["RTLPressedOffsetX"];
			}
			set
			{
				this.ViewState["RTLPressedOffsetX"] = value;
			}
		}

		// Token: 0x17006D60 RID: 28000
		// (get) Token: 0x06016C85 RID: 93317 RVA: 0x008B2042 File Offset: 0x008B0242
		// (set) Token: 0x06016C86 RID: 93318 RVA: 0x008B206D File Offset: 0x008B026D
		public int RTLPressedOffsetY
		{
			get
			{
				if (this.ViewState["RTLPressedOffsetY"] == null)
				{
					return 0;
				}
				return (int)this.ViewState["RTLPressedOffsetY"];
			}
			set
			{
				this.ViewState["RTLPressedOffsetY"] = value;
			}
		}

		// Token: 0x17006D61 RID: 28001
		// (get) Token: 0x06016C87 RID: 93319 RVA: 0x008B2085 File Offset: 0x008B0285
		// (set) Token: 0x06016C88 RID: 93320 RVA: 0x008B20B5 File Offset: 0x008B02B5
		public Unit ImageWidth
		{
			get
			{
				if (this.ViewState["ImageWidth"] == null)
				{
					return 0;
				}
				return (Unit)this.ViewState["ImageWidth"];
			}
			set
			{
				this.ViewState["ImageWidth"] = value;
			}
		}

		// Token: 0x17006D62 RID: 28002
		// (get) Token: 0x06016C89 RID: 93321 RVA: 0x008B20CD File Offset: 0x008B02CD
		// (set) Token: 0x06016C8A RID: 93322 RVA: 0x008B20FD File Offset: 0x008B02FD
		public Unit ImageHeight
		{
			get
			{
				if (this.ViewState["ImageHeight"] == null)
				{
					return 0;
				}
				return (Unit)this.ViewState["ImageHeight"];
			}
			set
			{
				this.ViewState["ImageHeight"] = value;
			}
		}

		// Token: 0x17006D63 RID: 28003
		// (get) Token: 0x06016C8B RID: 93323 RVA: 0x008B2115 File Offset: 0x008B0315
		// (set) Token: 0x06016C8C RID: 93324 RVA: 0x008B212C File Offset: 0x008B032C
		public string ImageClass
		{
			get
			{
				return this.ViewState["ImageClass"] as string;
			}
			set
			{
				this.ViewState["ImageClass"] = value;
			}
		}

		// Token: 0x17006D64 RID: 28004
		// (get) Token: 0x06016C8D RID: 93325 RVA: 0x008B213F File Offset: 0x008B033F
		// (set) Token: 0x06016C8E RID: 93326 RVA: 0x008B2156 File Offset: 0x008B0356
		public string LabelClass
		{
			get
			{
				return this.ViewState["LabelClass"] as string;
			}
			set
			{
				this.ViewState["LabelClass"] = value;
			}
		}

		// Token: 0x17006D65 RID: 28005
		// (get) Token: 0x06016C8F RID: 93327 RVA: 0x008B2169 File Offset: 0x008B0369
		// (set) Token: 0x06016C90 RID: 93328 RVA: 0x008B2180 File Offset: 0x008B0380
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

		// Token: 0x17006D66 RID: 28006
		// (get) Token: 0x06016C91 RID: 93329 RVA: 0x008B2194 File Offset: 0x008B0394
		// (set) Token: 0x06016C92 RID: 93330 RVA: 0x008B21BD File Offset: 0x008B03BD
		public bool RenderImageAfterText
		{
			get
			{
				object obj = this.ViewState["RenderImageAfterText"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["RenderImageAfterText"] = value;
			}
		}

		// Token: 0x06016C93 RID: 93331 RVA: 0x008B21D8 File Offset: 0x008B03D8
		internal override void RenderImageInternal(TextWriter output, string altText, string extraAttribute)
		{
			HtmlTextWriter htmlTextWriter = output as HtmlTextWriter;
			if (htmlTextWriter == null)
			{
				return;
			}
			string text = base.ImageUrl;
			if (!string.IsNullOrEmpty(text))
			{
				text = base.ResolveClientUrl(SPUtility.GetServerRelativeUrlFromPrefixedUrl(text));
				if (!string.IsNullOrEmpty(this.ThemeKey))
				{
					text = SPUtility.GetThemedImageUrl(text, this.ThemeKey);
				}
				ClusteredDirectionalImage clusteredDirectionalImage = new ClusteredDirectionalImage();
				clusteredDirectionalImage.ImageUrl = text;
				clusteredDirectionalImage.Width = this.ImageWidth;
				clusteredDirectionalImage.Height = this.ImageHeight;
				clusteredDirectionalImage.LTROffsetX = this.LTROffsetX;
				clusteredDirectionalImage.LTROffsetY = this.LTROffsetY;
				clusteredDirectionalImage.RTLOffsetX = this.RTLOffsetX;
				clusteredDirectionalImage.RTLOffsetY = this.RTLOffsetY;
				clusteredDirectionalImage.ClassName = this.ImageClass;
				clusteredDirectionalImage.UseImportantRule = false;
				clusteredDirectionalImage.Style.Add(HtmlTextWriterStyle.BorderWidth, "0px");
				if (!string.IsNullOrEmpty(altText))
				{
					clusteredDirectionalImage.AlternateText = SPHttpUtility.HtmlEncode(altText);
				}
				clusteredDirectionalImage.RenderControl(htmlTextWriter);
			}
		}

		// Token: 0x06016C94 RID: 93332 RVA: 0x008B22C0 File Offset: 0x008B04C0
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			string text = "this.querySelector('img').style.left='-{0}px'; this.querySelector('img').style.top='-{1}px';";
			writer.AddAttribute("onmouseover", string.Format(CultureInfo.InvariantCulture, text, new object[] { this.HoverOffsetX, this.HoverOffsetY }));
			writer.AddAttribute("onmouseout", string.Format(CultureInfo.InvariantCulture, text, new object[] { this.OffsetX, this.OffsetY }));
			writer.AddAttribute("onmousedown", string.Format(CultureInfo.InvariantCulture, text, new object[] { this.PressedOffsetX, this.PressedOffsetY }));
			base.AddAttributesToRender(writer);
		}

		// Token: 0x06016C95 RID: 93333 RVA: 0x008B2388 File Offset: 0x008B0588
		protected override void RenderContents(HtmlTextWriter output)
		{
			if (this.HasControls())
			{
				base.RenderContents(output);
				return;
			}
			if (this.RenderImageAfterText)
			{
				this.RenderTextCore(output);
			}
			else
			{
				this.RenderImageCore(output);
			}
			if (!string.IsNullOrEmpty(base.ImageUrl) && !string.IsNullOrEmpty(base.Text))
			{
				output.Write("&#160;");
			}
			if (this.RenderImageAfterText)
			{
				this.RenderImageCore(output);
				return;
			}
			this.RenderTextCore(output);
		}

		// Token: 0x06016C96 RID: 93334 RVA: 0x008B23F9 File Offset: 0x008B05F9
		private void RenderImageCore(HtmlTextWriter output)
		{
			if (!string.IsNullOrEmpty(this.ToolTip))
			{
				base.RenderImage(output, this.ToolTip, null);
				return;
			}
			base.RenderImage(output, null, null);
		}

		// Token: 0x06016C97 RID: 93335 RVA: 0x008B2420 File Offset: 0x008B0620
		private void RenderTextCore(HtmlTextWriter output)
		{
			if (!string.IsNullOrEmpty(this.LabelClass))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, this.LabelClass);
			}
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.Write(SPHttpUtility.HtmlEncode(base.Text));
			output.RenderEndTag();
		}
	}
}
