using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200227E RID: 8830
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ClusteredSPLinkButton : SPLinkButton
	{
		// Token: 0x06015AFF RID: 88831 RVA: 0x0084FBAC File Offset: 0x0084DDAC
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
				ClusteredImage clusteredImage = new ClusteredImage();
				clusteredImage.ImageUrl = text;
				clusteredImage.Width = this.ImageWidth;
				clusteredImage.Height = this.ImageHeight;
				clusteredImage.OffsetX = this.OffsetX;
				clusteredImage.OffsetY = this.OffsetY;
				clusteredImage.ClassName = this.ImageClass;
				clusteredImage.Style.Add(HtmlTextWriterStyle.BorderWidth, "0px");
				if (!string.IsNullOrEmpty(altText))
				{
					clusteredImage.AlternateText = SPHttpUtility.HtmlEncode(altText);
				}
				clusteredImage.RenderControl(htmlTextWriter);
			}
		}

		// Token: 0x1700671A RID: 26394
		// (get) Token: 0x06015B00 RID: 88832 RVA: 0x0084FC7E File Offset: 0x0084DE7E
		// (set) Token: 0x06015B01 RID: 88833 RVA: 0x0084FC95 File Offset: 0x0084DE95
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

		// Token: 0x1700671B RID: 26395
		// (get) Token: 0x06015B02 RID: 88834 RVA: 0x0084FCA8 File Offset: 0x0084DEA8
		// (set) Token: 0x06015B03 RID: 88835 RVA: 0x0084FCBF File Offset: 0x0084DEBF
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

		// Token: 0x1700671C RID: 26396
		// (get) Token: 0x06015B04 RID: 88836 RVA: 0x0084FCD4 File Offset: 0x0084DED4
		// (set) Token: 0x06015B05 RID: 88837 RVA: 0x0084FD02 File Offset: 0x0084DF02
		public int ImageWidth
		{
			get
			{
				int num;
				if (!int.TryParse(this.ViewState["ImageWidth"] as string, out num))
				{
					num = 0;
				}
				return num;
			}
			set
			{
				this.ViewState["ImageWidth"] = value.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x1700671D RID: 26397
		// (get) Token: 0x06015B06 RID: 88838 RVA: 0x0084FD20 File Offset: 0x0084DF20
		// (set) Token: 0x06015B07 RID: 88839 RVA: 0x0084FD4E File Offset: 0x0084DF4E
		public int ImageHeight
		{
			get
			{
				int num;
				if (!int.TryParse(this.ViewState["ImageHeight"] as string, out num))
				{
					num = 0;
				}
				return num;
			}
			set
			{
				this.ViewState["ImageHeight"] = value.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x1700671E RID: 26398
		// (get) Token: 0x06015B08 RID: 88840 RVA: 0x0084FD6C File Offset: 0x0084DF6C
		// (set) Token: 0x06015B09 RID: 88841 RVA: 0x0084FD9A File Offset: 0x0084DF9A
		public int OffsetX
		{
			get
			{
				int num;
				if (!int.TryParse(this.ViewState["OffsetX"] as string, out num))
				{
					num = 0;
				}
				return num;
			}
			set
			{
				this.ViewState["OffsetX"] = value.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x1700671F RID: 26399
		// (get) Token: 0x06015B0A RID: 88842 RVA: 0x0084FDB8 File Offset: 0x0084DFB8
		// (set) Token: 0x06015B0B RID: 88843 RVA: 0x0084FDE6 File Offset: 0x0084DFE6
		public int OffsetY
		{
			get
			{
				int num;
				if (!int.TryParse(this.ViewState["OffsetY"] as string, out num))
				{
					num = 0;
				}
				return num;
			}
			set
			{
				this.ViewState["OffsetY"] = value.ToString(CultureInfo.InvariantCulture);
			}
		}
	}
}
