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
	// Token: 0x020022F2 RID: 8946
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class PageStateActionButton : SPControl
	{
		// Token: 0x06015F54 RID: 89940 RVA: 0x00866938 File Offset: 0x00864B38
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Items[typeof(PageStateActionButton)] = this;
		}

		// Token: 0x06015F55 RID: 89941 RVA: 0x0086695C File Offset: 0x00864B5C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			this.m_image = new ClusteredImage();
			this.Controls.Add(this.m_image);
		}

		// Token: 0x06015F56 RID: 89942 RVA: 0x00866980 File Offset: 0x00864B80
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static PageStateActionButton GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(PageStateActionButton)] as PageStateActionButton;
		}

		// Token: 0x170068C2 RID: 26818
		// (get) Token: 0x06015F57 RID: 89943 RVA: 0x008669A4 File Offset: 0x00864BA4
		// (set) Token: 0x06015F58 RID: 89944 RVA: 0x008669CD File Offset: 0x00864BCD
		public PageStateAction Action
		{
			get
			{
				object obj = this.ViewState["Action"];
				if (obj == null)
				{
					return PageStateAction.Edit;
				}
				return (PageStateAction)obj;
			}
			set
			{
				this.ViewState["Action"] = value;
			}
		}

		// Token: 0x06015F59 RID: 89945 RVA: 0x008669E5 File Offset: 0x00864BE5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(PageStateActionButton), "controlId", "var _spPageStateActionControlId='" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID) + "';");
		}

		// Token: 0x06015F5A RID: 89946 RVA: 0x00866A24 File Offset: 0x00864C24
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			this.EnsureChildControls();
			bool flag = SPUtility.ContextCompatibilityLevel >= 15;
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "PageStateActionEdit", new object[0]);
			string text = "$Resources:core,cui_PageStateGroupSaveLabel;";
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				text = "$Resources:core,save;";
			}
			string text2 = HttpUtility.HtmlDecode(SPUtility.GetLocalizedString(text, "core", (uint)CultureInfo.CurrentUICulture.LCID));
			string text3;
			int num;
			int num2;
			int num3;
			int num4;
			string text4;
			string text5;
			if (this.Action == PageStateAction.Edit)
			{
				if (flag)
				{
					text3 = SPUtility.GetThemedImageUrl("/_layouts/15/images/spcommon.png?rev=43", "spcommon");
					num = 16;
					num2 = 16;
					num3 = 236;
					num4 = 84;
				}
				else
				{
					text3 = "/_layouts/images/fgimg.png";
					num = 16;
					num2 = 16;
					num3 = 0;
					num4 = 251;
				}
				text4 = "edit";
				text5 = @string;
			}
			else
			{
				if (flag)
				{
					text3 = SPUtility.GetThemedImageUrl("/_layouts/15/images/fgimg.png?rev=43", "fgimg");
					num = 16;
					num2 = 16;
					num3 = 0;
					num4 = 433;
				}
				else
				{
					text3 = "/_layouts/images/fgimg.png";
					num = 16;
					num2 = 16;
					num3 = 0;
					num4 = 494;
				}
				text4 = "save";
				text5 = text2;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, flag ? "ms-rtefocus-invalid ms-promotedActionButton" : "ms-qatbutton ms-rtefocus-invalid", false);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID, false);
			writer.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:", false);
			writer.AddAttribute(HtmlTextWriterAttribute.Onclick, "CoreInvoke('PageActionClick', this);return false;", false);
			writer.AddAttribute("_action", text4, false);
			if (flag)
			{
				writer.AddAttribute("_editoffsetx", 236.ToString(CultureInfo.InvariantCulture), false);
				writer.AddAttribute("_editoffsety", 84.ToString(CultureInfo.InvariantCulture), false);
				writer.AddAttribute("_edithoveroffsetx", 181.ToString(CultureInfo.InvariantCulture), false);
				writer.AddAttribute("_edithoveroffsety", 192.ToString(CultureInfo.InvariantCulture), false);
				writer.AddAttribute("_saveoffsetx", 0.ToString(CultureInfo.InvariantCulture), false);
				writer.AddAttribute("_saveoffsety", 433.ToString(CultureInfo.InvariantCulture), false);
				writer.AddAttribute("_savehoveroffsetx", 0.ToString(CultureInfo.InvariantCulture), false);
				writer.AddAttribute("_savehoveroffsety", 449.ToString(CultureInfo.InvariantCulture), false);
			}
			else
			{
				writer.AddAttribute("_editoffsetx", 0.ToString(CultureInfo.InvariantCulture), false);
				writer.AddAttribute("_editoffsety", 251.ToString(CultureInfo.InvariantCulture), false);
				writer.AddAttribute("_saveoffsetx", 0.ToString(CultureInfo.InvariantCulture), false);
				writer.AddAttribute("_saveoffsety", 494.ToString(CultureInfo.InvariantCulture), false);
			}
			writer.AddAttribute("_edittooltip", @string, true);
			writer.AddAttribute("_savetooltip", text2, true);
			writer.AddAttribute(HtmlTextWriterAttribute.Title, text5, true);
			if (flag)
			{
				writer.AddAttribute("onmouseover", "this.firstChild.firstChild.style.left='-' + (this.getAttribute('_action') === 'edit' ? this.getAttribute('_edithoveroffsetx') : this.getAttribute('_savehoveroffsetx')) + 'px'; this.firstChild.firstChild.style.top='-' + (this.getAttribute('_action') === 'edit' ? this.getAttribute('_edithoveroffsety') : this.getAttribute('_savehoveroffsety')) + 'px';");
				writer.AddAttribute("onmouseout", "this.firstChild.firstChild.style.left='-' + (this.getAttribute('_action') === 'edit' ? this.getAttribute('_editoffsetx') : this.getAttribute('_saveoffsetx')) + 'px'; this.firstChild.firstChild.style.top='-' + (this.getAttribute('_action') === 'edit' ? this.getAttribute('_editoffsety') : this.getAttribute('_saveoffsety')) + 'px';");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			this.m_image.Width = Unit.Pixel(num);
			this.m_image.Height = Unit.Pixel(num2);
			this.m_image.OffsetX = num3;
			this.m_image.OffsetY = num4;
			this.m_image.ImageUrl = text3;
			this.m_image.ClassName = (flag ? "ms-promotedActionButton-icon" : "ms-qatbutton-span");
			this.m_image.UseImportantRule = false;
			this.m_image.RenderControl(writer);
			if (flag)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-promotedActionButton-text");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.WriteEncodedText(text5);
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		// Token: 0x0400E135 RID: 57653
		private ClusteredImage m_image;
	}
}
