using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E81 RID: 11905
	internal abstract class MtgPagePropertiesToolPart : ToolPart
	{
		// Token: 0x0601CCCE RID: 117966
		protected abstract string GetPageTitle();

		// Token: 0x0601CCCF RID: 117967
		protected abstract string GetPageFileName();

		// Token: 0x0601CCD0 RID: 117968
		protected abstract string GetID();

		// Token: 0x0601CCD1 RID: 117969
		protected abstract bool IsPageLocal();

		// Token: 0x0601CCD2 RID: 117970
		protected abstract bool IsSettingsPane();

		// Token: 0x0601CCD3 RID: 117971 RVA: 0x009D4524 File Offset: 0x009D2724
		protected SPWeb GetContextWeb()
		{
			return SPControl.GetContextWeb(this.Context);
		}

		// Token: 0x0601CCD4 RID: 117972 RVA: 0x009D4534 File Offset: 0x009D2734
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			SPPageContentManager.RegisterHiddenField(this.Page, "MtgTlPart_ID", SPHttpUtility.NoEncode(this.GetID()));
			output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-left:5px", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (this.IsSettingsPane() && MtgUtility.IsDefaultHomepage(this.GetContextWeb(), this.Page.Request))
			{
				output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgDefaultPageSettingsText")));
				output.RenderEndTag();
				return;
			}
			output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgPageNameLabel")));
			output.RenderBeginTag(HtmlTextWriterTag.Br);
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Type, "text");
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MtgTlPart_Title", false);
			output.AddAttribute(HtmlTextWriterAttribute.Name, "MtgTlPart_Title", false);
			output.AddAttribute(HtmlTextWriterAttribute.Maxlength, "32", false);
			output.AddAttribute(HtmlTextWriterAttribute.Size, "30", false);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-input", false);
			output.AddAttribute(HtmlTextWriterAttribute.Value, SPHttpUtility.HtmlDecode(this.GetPageTitle()), false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgPageNameToolTip")), false);
			output.RenderBeginTag(HtmlTextWriterTag.Input);
			output.RenderEndTag();
			output.RenderBeginTag(HtmlTextWriterTag.P);
			output.RenderEndTag();
			if (MtgUtility.IsRecurringOrMultipleMWS(this.GetContextWeb()))
			{
				output.RenderBeginTag(HtmlTextWriterTag.P);
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Type, "radio", false);
				output.AddAttribute(HtmlTextWriterAttribute.Id, "PageScopeLocal", false);
				output.AddAttribute(HtmlTextWriterAttribute.Name, "MtgTlPart_PageScope", false);
				output.AddAttribute(HtmlTextWriterAttribute.Value, "0", false);
				if (this.IsPageLocal())
				{
					output.AddAttribute(HtmlTextWriterAttribute.Checked, "true", false);
				}
				output.RenderBeginTag(HtmlTextWriterTag.Input);
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.For, "PageScopeLocal", false);
				output.RenderBeginTag(HtmlTextWriterTag.Label);
				output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgLocalScopeLabel")));
				output.RenderEndTag();
				output.RenderBeginTag(HtmlTextWriterTag.Br);
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Type, "radio", false);
				output.AddAttribute(HtmlTextWriterAttribute.Id, "PageScopeGlobal", false);
				output.AddAttribute(HtmlTextWriterAttribute.Name, "MtgTlPart_PageScope", false);
				output.AddAttribute(HtmlTextWriterAttribute.Value, "1", false);
				if (!this.IsPageLocal())
				{
					output.AddAttribute(HtmlTextWriterAttribute.Checked, "true", false);
				}
				output.RenderBeginTag(HtmlTextWriterTag.Input);
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.For, "PageScopeGlobal", false);
				output.RenderBeginTag(HtmlTextWriterTag.Label);
				output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgGlobalScopeLabel")));
				output.RenderEndTag();
			}
			else
			{
				SPPageContentManager.RegisterHiddenField(this.Page, "MtgTlPart_PageScope", "1");
			}
			output.RenderEndTag();
		}

		// Token: 0x0601CCD5 RID: 117973 RVA: 0x009D47D0 File Offset: 0x009D29D0
		protected void ValidatePageName(ref string strPageName)
		{
			strPageName = strPageName.Trim();
			strPageName = strPageName.TrimEnd(new char[0]);
			if (strPageName.Length == 0)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("MtgBlankTitle"));
			}
			for (int i = 0; i < strPageName.Length; i++)
			{
				char c = strPageName[i];
				if (!SPUrlUtility.IsLegalCharInUrl(c))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("MtgInvalidCharsInPageName"));
				}
			}
		}
	}
}
