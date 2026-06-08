using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002593 RID: 9619
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileStripLink : HyperLink
	{
		// Token: 0x170070E6 RID: 28902
		// (get) Token: 0x0601787B RID: 96379 RVA: 0x008F6513 File Offset: 0x008F4713
		// (set) Token: 0x0601787C RID: 96380 RVA: 0x008F651B File Offset: 0x008F471B
		internal int SPImageHeight
		{
			get
			{
				return this.m_ImageHeight;
			}
			set
			{
				this.m_ImageHeight = value;
			}
		}

		// Token: 0x170070E7 RID: 28903
		// (get) Token: 0x0601787D RID: 96381 RVA: 0x008F6524 File Offset: 0x008F4724
		// (set) Token: 0x0601787E RID: 96382 RVA: 0x008F652C File Offset: 0x008F472C
		internal int SPImageWidth
		{
			get
			{
				return this.m_ImageWidth;
			}
			set
			{
				this.m_ImageWidth = value;
			}
		}

		// Token: 0x170070E8 RID: 28904
		// (get) Token: 0x0601787F RID: 96383 RVA: 0x008F6535 File Offset: 0x008F4735
		// (set) Token: 0x06017880 RID: 96384 RVA: 0x008F653D File Offset: 0x008F473D
		public override string ImageUrl
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_UrlImage;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_UrlImage = value ?? string.Empty;
			}
		}

		// Token: 0x170070E9 RID: 28905
		// (get) Token: 0x06017881 RID: 96385 RVA: 0x008F654F File Offset: 0x008F474F
		// (set) Token: 0x06017882 RID: 96386 RVA: 0x008F6557 File Offset: 0x008F4757
		public override string Text
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_Text;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_Text = value ?? string.Empty;
			}
		}

		// Token: 0x170070EA RID: 28906
		// (get) Token: 0x06017883 RID: 96387 RVA: 0x008F6569 File Offset: 0x008F4769
		// (set) Token: 0x06017884 RID: 96388 RVA: 0x008F6571 File Offset: 0x008F4771
		internal string SPTimeLastModified
		{
			get
			{
				return this.m_TimeLastModified;
			}
			set
			{
				this.m_TimeLastModified = value ?? string.Empty;
			}
		}

		// Token: 0x06017885 RID: 96389 RVA: 0x008F6584 File Offset: 0x008F4784
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			SPMobilePageViewMode viewMode = (SPMobilePageViewMode)SPMobileUtility.GetViewMode();
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-item");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			if (!string.IsNullOrEmpty(base.NavigateUrl))
			{
				string text = SPMobileUtility.EncodePathAndQueryStrings(base.NavigateUrl);
				if (viewMode == SPMobilePageViewMode.Simple)
				{
					if (!string.IsNullOrEmpty(this.m_UrlImage))
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
						writer.AddAttribute(HtmlTextWriterAttribute.Href, text);
						writer.AddAttribute(HtmlTextWriterAttribute.Style, "text-decoration:none");
						writer.RenderBeginTag(HtmlTextWriterTag.A);
						this.RenderIcon(writer);
						writer.RenderEndTag();
						writer.RenderEndTag();
					}
					else
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-empty-td");
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
						writer.RenderEndTag();
					}
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-strip");
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.AddAttribute(HtmlTextWriterAttribute.Href, text);
				writer.AddAttribute(HtmlTextWriterAttribute.Style, "text-decoration:none");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				this.RenderFileAttributes(writer);
				writer.RenderEndTag();
				writer.RenderEndTag();
				if (viewMode == SPMobilePageViewMode.Detail && !string.IsNullOrEmpty(this.m_UrlImage))
				{
					if (!string.IsNullOrEmpty(this.m_UrlImage))
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
						writer.AddAttribute(HtmlTextWriterAttribute.Href, text);
						writer.AddAttribute(HtmlTextWriterAttribute.Style, "text-decoration:none");
						writer.RenderBeginTag(HtmlTextWriterTag.A);
						this.RenderIcon(writer);
						writer.RenderEndTag();
						writer.RenderEndTag();
					}
					else
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-empty-td");
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
						writer.RenderEndTag();
					}
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(this.m_UrlImage))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-icon-td");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					this.RenderIcon(writer);
					writer.RenderEndTag();
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-empty-td");
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.RenderEndTag();
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-strip");
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				this.RenderFileAttributes(writer);
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06017886 RID: 96390 RVA: 0x008F67A8 File Offset: 0x008F49A8
		private void RenderIcon(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.HtmlEncode(this.m_UrlImage));
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Width, this.SPImageWidth.ToString(CultureInfo.InvariantCulture));
			writer.AddAttribute(HtmlTextWriterAttribute.Height, this.SPImageHeight.ToString(CultureInfo.InvariantCulture));
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
		}

		// Token: 0x06017887 RID: 96391 RVA: 0x008F6818 File Offset: 0x008F4A18
		private void RenderFileAttributes(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.m_Text))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-1tier");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				if (SPResource.GetString(CultureInfo.CurrentUICulture, "DirectionDirValue", new object[0]) == "rtl" && this.m_Text.Equals("http://"))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Dir, "ltr");
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
					writer.Write(SPHttpUtility.HtmlEncode(this.m_Text));
					writer.RenderEndTag();
				}
				else
				{
					writer.Write(SPHttpUtility.HtmlEncode(this.m_Text));
				}
				writer.RenderEndTag();
			}
			if (!string.IsNullOrEmpty(this.m_TimeLastModified))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "mb-list-2tier");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.Write(SPHttpUtility.HtmlEncode(this.m_TimeLastModified));
				writer.RenderEndTag();
			}
		}

		// Token: 0x0400F227 RID: 61991
		private string m_UrlImage = string.Empty;

		// Token: 0x0400F228 RID: 61992
		private string m_Text = string.Empty;

		// Token: 0x0400F229 RID: 61993
		private string m_TimeLastModified = string.Empty;

		// Token: 0x0400F22A RID: 61994
		private int m_ImageHeight = 32;

		// Token: 0x0400F22B RID: 61995
		private int m_ImageWidth = 32;
	}
}
