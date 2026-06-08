using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002224 RID: 8740
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AlphaImage : SPControl
	{
		// Token: 0x170065F8 RID: 26104
		// (get) Token: 0x0601574E RID: 87886 RVA: 0x0083F9E0 File Offset: 0x0083DBE0
		// (set) Token: 0x0601574F RID: 87887 RVA: 0x0083F9E8 File Offset: 0x0083DBE8
		public virtual string Src
		{
			get
			{
				return this.m_imageUrl;
			}
			set
			{
				this.m_imageUrl = value;
			}
		}

		// Token: 0x170065F9 RID: 26105
		// (get) Token: 0x06015750 RID: 87888 RVA: 0x0083F9F1 File Offset: 0x0083DBF1
		// (set) Token: 0x06015751 RID: 87889 RVA: 0x0083F9F9 File Offset: 0x0083DBF9
		public string Alt
		{
			get
			{
				return this.m_alt;
			}
			set
			{
				this.m_alt = value;
			}
		}

		// Token: 0x170065FA RID: 26106
		// (get) Token: 0x06015752 RID: 87890 RVA: 0x0083FA02 File Offset: 0x0083DC02
		// (set) Token: 0x06015753 RID: 87891 RVA: 0x0083FA0A File Offset: 0x0083DC0A
		public int Width
		{
			get
			{
				return this.m_width;
			}
			set
			{
				this.m_width = value;
			}
		}

		// Token: 0x170065FB RID: 26107
		// (get) Token: 0x06015754 RID: 87892 RVA: 0x0083FA13 File Offset: 0x0083DC13
		// (set) Token: 0x06015755 RID: 87893 RVA: 0x0083FA1B File Offset: 0x0083DC1B
		public int Height
		{
			get
			{
				return this.m_height;
			}
			set
			{
				this.m_height = value;
			}
		}

		// Token: 0x06015756 RID: 87894 RVA: 0x0083FA24 File Offset: 0x0083DC24
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			ImageLink.AddImageToPage(this.Src);
		}

		// Token: 0x06015757 RID: 87895 RVA: 0x0083FA38 File Offset: 0x0083DC38
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("AlphaImage Control Render"))
			{
				string src = this.Src;
				if (!string.IsNullOrEmpty(src))
				{
					AlphaImage.OutputImageTag(output, this.Context.Request, base.InDesign, this.ClientID, src, this.Width, this.Height, this.Alt);
				}
			}
		}

		// Token: 0x06015758 RID: 87896 RVA: 0x0083FAAC File Offset: 0x0083DCAC
		private static void OutputImageTag(HtmlTextWriter output, HttpRequest req, bool inDesign, string id, string imageUrl, int width, int height, string alt)
		{
			string text = SPHttpUtility.UrlPathEncodeEx(imageUrl, true);
			bool flag = imageUrl.EndsWith(".png", true, CultureInfo.InvariantCulture);
			int num;
			double num2;
			bool flag2 = flag && !inDesign && SPUtility.IEVersion(req, out num, out num2) && num <= 6;
			if (flag2)
			{
				output.Write("<script type=\"text/javascript\">");
				if (!string.IsNullOrEmpty(id))
				{
					output.Write("displayPNGImage(\"" + id + "\",\"");
				}
				else
				{
					output.Write("displayPNGImage(null,\"");
				}
				output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
				output.Write("\",");
				output.Write(width);
				output.Write(",");
				output.Write(height);
				output.Write(",\"");
				if (!string.IsNullOrEmpty(alt))
				{
					output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(alt)));
				}
				output.Write("\"");
				output.Write(");</script>");
				return;
			}
			output.Write("<img ");
			if (!string.IsNullOrEmpty(id))
			{
				output.Write("id=\"" + id + "\" ");
			}
			if (width > 0)
			{
				output.Write("width=\"");
				output.Write(width);
				output.Write("\" ");
			}
			if (height > 0)
			{
				output.Write("height=\"");
				output.Write(height);
				output.Write("\" ");
			}
			output.Write("src=\"");
			output.Write(SPHttpUtility.HtmlUrlAttributeEncode(text));
			output.Write("\" ");
			output.Write("alt=\"");
			if (!string.IsNullOrEmpty(alt))
			{
				output.Write(SPHttpUtility.HtmlEncode(alt));
			}
			output.Write("\" ");
			output.Write("/>");
		}

		// Token: 0x0400DE5A RID: 56922
		private string m_imageUrl;

		// Token: 0x0400DE5B RID: 56923
		private string m_alt;

		// Token: 0x0400DE5C RID: 56924
		private int m_width;

		// Token: 0x0400DE5D RID: 56925
		private int m_height;
	}
}
