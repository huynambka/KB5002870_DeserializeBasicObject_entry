using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PageStateActionButton : SPControl
{
	private ClusteredImage m_image;

	public PageStateAction Action
	{
		get
		{
			object obj = ViewState["Action"];
			if (obj == null)
			{
				return PageStateAction.Edit;
			}
			return (PageStateAction)obj;
		}
		set
		{
			ViewState["Action"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.Items[typeof(PageStateActionButton)] = this;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		m_image = new ClusteredImage();
		Controls.Add(m_image);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static PageStateActionButton GetCurrent(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return page.Items[typeof(PageStateActionButton)] as PageStateActionButton;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(PageStateActionButton), "controlId", "var _spPageStateActionControlId='" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "';");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		EnsureChildControls();
		bool flag = SPUtility.ContextCompatibilityLevel >= 15;
		string text = SPResource.GetString(CultureInfo.CurrentUICulture, "PageStateActionEdit");
		string source = "$Resources:core,cui_PageStateGroupSaveLabel;";
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			source = "$Resources:core,save;";
		}
		string text2 = HttpUtility.HtmlDecode(SPUtility.GetLocalizedString(source, "core", (uint)CultureInfo.CurrentUICulture.LCID));
		string imageUrl;
		int n;
		int n2;
		int offsetX;
		int offsetY;
		string value;
		string text3;
		if (Action == PageStateAction.Edit)
		{
			if (flag)
			{
				imageUrl = SPUtility.GetThemedImageUrl("/_layouts/15/images/spcommon.png?rev=43", "spcommon");
				n = 16;
				n2 = 16;
				offsetX = 236;
				offsetY = 84;
			}
			else
			{
				imageUrl = "/_layouts/images/fgimg.png";
				n = 16;
				n2 = 16;
				offsetX = 0;
				offsetY = 251;
			}
			value = "edit";
			text3 = text;
		}
		else
		{
			if (flag)
			{
				imageUrl = SPUtility.GetThemedImageUrl("/_layouts/15/images/fgimg.png?rev=43", "fgimg");
				n = 16;
				n2 = 16;
				offsetX = 0;
				offsetY = 433;
			}
			else
			{
				imageUrl = "/_layouts/images/fgimg.png";
				n = 16;
				n2 = 16;
				offsetX = 0;
				offsetY = 494;
			}
			value = "save";
			text3 = text2;
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, flag ? "ms-rtefocus-invalid ms-promotedActionButton" : "ms-qatbutton ms-rtefocus-invalid", fEncode: false);
		writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID, fEncode: false);
		writer.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:", fEncode: false);
		writer.AddAttribute(HtmlTextWriterAttribute.Onclick, "CoreInvoke('PageActionClick', this);return false;", fEncode: false);
		writer.AddAttribute("_action", value, fEndode: false);
		if (flag)
		{
			writer.AddAttribute("_editoffsetx", 236.ToString(CultureInfo.InvariantCulture), fEndode: false);
			writer.AddAttribute("_editoffsety", 84.ToString(CultureInfo.InvariantCulture), fEndode: false);
			writer.AddAttribute("_edithoveroffsetx", 181.ToString(CultureInfo.InvariantCulture), fEndode: false);
			writer.AddAttribute("_edithoveroffsety", 192.ToString(CultureInfo.InvariantCulture), fEndode: false);
			writer.AddAttribute("_saveoffsetx", 0.ToString(CultureInfo.InvariantCulture), fEndode: false);
			writer.AddAttribute("_saveoffsety", 433.ToString(CultureInfo.InvariantCulture), fEndode: false);
			writer.AddAttribute("_savehoveroffsetx", 0.ToString(CultureInfo.InvariantCulture), fEndode: false);
			writer.AddAttribute("_savehoveroffsety", 449.ToString(CultureInfo.InvariantCulture), fEndode: false);
		}
		else
		{
			writer.AddAttribute("_editoffsetx", 0.ToString(CultureInfo.InvariantCulture), fEndode: false);
			writer.AddAttribute("_editoffsety", 251.ToString(CultureInfo.InvariantCulture), fEndode: false);
			writer.AddAttribute("_saveoffsetx", 0.ToString(CultureInfo.InvariantCulture), fEndode: false);
			writer.AddAttribute("_saveoffsety", 494.ToString(CultureInfo.InvariantCulture), fEndode: false);
		}
		writer.AddAttribute("_edittooltip", text, fEndode: true);
		writer.AddAttribute("_savetooltip", text2, fEndode: true);
		writer.AddAttribute(HtmlTextWriterAttribute.Title, text3, fEncode: true);
		if (flag)
		{
			writer.AddAttribute("onmouseover", "this.firstChild.firstChild.style.left='-' + (this.getAttribute('_action') === 'edit' ? this.getAttribute('_edithoveroffsetx') : this.getAttribute('_savehoveroffsetx')) + 'px'; this.firstChild.firstChild.style.top='-' + (this.getAttribute('_action') === 'edit' ? this.getAttribute('_edithoveroffsety') : this.getAttribute('_savehoveroffsety')) + 'px';");
			writer.AddAttribute("onmouseout", "this.firstChild.firstChild.style.left='-' + (this.getAttribute('_action') === 'edit' ? this.getAttribute('_editoffsetx') : this.getAttribute('_saveoffsetx')) + 'px'; this.firstChild.firstChild.style.top='-' + (this.getAttribute('_action') === 'edit' ? this.getAttribute('_editoffsety') : this.getAttribute('_saveoffsety')) + 'px';");
		}
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		m_image.Width = Unit.Pixel(n);
		m_image.Height = Unit.Pixel(n2);
		m_image.OffsetX = offsetX;
		m_image.OffsetY = offsetY;
		m_image.ImageUrl = imageUrl;
		m_image.ClassName = (flag ? "ms-promotedActionButton-icon" : "ms-qatbutton-span");
		m_image.UseImportantRule = false;
		m_image.RenderControl(writer);
		if (flag)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-promotedActionButton-text");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.WriteEncodedText(text3);
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
	}
}
