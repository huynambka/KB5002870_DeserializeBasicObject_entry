using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings;

internal abstract class MtgPagePropertiesToolPart : ToolPart
{
	protected abstract string GetPageTitle();

	protected abstract string GetPageFileName();

	protected abstract string GetID();

	protected abstract bool IsPageLocal();

	protected abstract bool IsSettingsPane();

	protected SPWeb GetContextWeb()
	{
		return SPControl.GetContextWeb(Context);
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		SPPageContentManager.RegisterHiddenField(Page, "MtgTlPart_ID", SPHttpUtility.NoEncode(GetID()));
		output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-left:5px", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (IsSettingsPane() && MtgUtility.IsDefaultHomepage(GetContextWeb(), Page.Request))
		{
			output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgDefaultPageSettingsText")));
			output.RenderEndTag();
			return;
		}
		output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgPageNameLabel")));
		output.RenderBeginTag(HtmlTextWriterTag.Br);
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Type, "text");
		output.AddAttribute(HtmlTextWriterAttribute.Id, "MtgTlPart_Title", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Name, "MtgTlPart_Title", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Maxlength, "32", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Size, "30", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-input", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Value, SPHttpUtility.HtmlDecode(GetPageTitle()), fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgPageNameToolTip")), fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Input);
		output.RenderEndTag();
		output.RenderBeginTag(HtmlTextWriterTag.P);
		output.RenderEndTag();
		if (MtgUtility.IsRecurringOrMultipleMWS(GetContextWeb()))
		{
			output.RenderBeginTag(HtmlTextWriterTag.P);
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Type, "radio", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "PageScopeLocal", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Name, "MtgTlPart_PageScope", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Value, "0", fEncode: false);
			if (IsPageLocal())
			{
				output.AddAttribute(HtmlTextWriterAttribute.Checked, "true", fEncode: false);
			}
			output.RenderBeginTag(HtmlTextWriterTag.Input);
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.For, "PageScopeLocal", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Label);
			output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgLocalScopeLabel")));
			output.RenderEndTag();
			output.RenderBeginTag(HtmlTextWriterTag.Br);
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Type, "radio", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "PageScopeGlobal", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Name, "MtgTlPart_PageScope", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Value, "1", fEncode: false);
			if (!IsPageLocal())
			{
				output.AddAttribute(HtmlTextWriterAttribute.Checked, "true", fEncode: false);
			}
			output.RenderBeginTag(HtmlTextWriterTag.Input);
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.For, "PageScopeGlobal", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Label);
			output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgGlobalScopeLabel")));
			output.RenderEndTag();
		}
		else
		{
			SPPageContentManager.RegisterHiddenField(Page, "MtgTlPart_PageScope", "1");
		}
		output.RenderEndTag();
	}

	protected void ValidatePageName(ref string strPageName)
	{
		strPageName = strPageName.Trim();
		strPageName = strPageName.TrimEnd();
		if (strPageName.Length == 0)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("MtgBlankTitle"));
		}
		for (int i = 0; i < strPageName.Length; i++)
		{
			char character = strPageName[i];
			if (!SPUrlUtility.IsLegalCharInUrl(character))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("MtgInvalidCharsInPageName"));
			}
		}
	}
}
