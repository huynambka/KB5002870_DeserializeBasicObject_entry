using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings;

internal abstract class MtgPageToolPart : ToolPart
{
	protected const string MtgToolPartQualifier = "MtgTlPart_";

	protected const string MoveDownFunctionName = "MtgTlPart_MoveDown";

	protected const string MoveUpFunctionName = "MtgTlPart_MoveUp";

	protected const string MoveCoreFunctionName = "MtgTlPart_MoveCore";

	protected const string SelectFunctionName = "MtgTlPart_Select";

	protected const string SelectCoreFunctionName = "MtgTlPart_SelectCore";

	protected const string GetTrObjFunctionName = "MtgTlPart_GetTrObj";

	protected const string SetButtonsFunctionName = "MtgTlPart_SetButtons";

	protected const string MouseOverFunctionName = "MtgTlPart_MouseOver";

	protected const string MouseOutFunctionName = "MtgTlPart_MouseOut";

	protected const string KeyDownFunctionName = "MtgTlPart_KeyDown";

	protected const string StrPagePos = "MtgTlPart_PagePos";

	protected const string StrGlobalPage = "MtgTlPart_GlobalPage";

	protected const string StrLocalPage = "MtgTlPart_LocalPage";

	protected const string StrListDTM = "MtgTlPart_ListDTM";

	protected const string StrPageType = "MtgTlPart_PageType";

	protected const string StrPageItem = "MtgTlPart_PageItem";

	public abstract void LoadScripts();

	protected abstract string GetNoPagesStrID();

	protected override void CreateChildControls()
	{
		LoadScripts();
	}

	protected void LoadSelectScript(ref ScriptBuilder script)
	{
		ScriptBuilder.ScriptFunction scriptFunction = script.AddFunction("MtgTlPart_Select");
		scriptFunction.AddStatement("var srcElement = event.srcElement;\t");
		scriptFunction.AddStatement("MtgTlPart_SelectCore(srcElement);");
		scriptFunction.AddStatement("event.cancelBubble = true;");
	}

	protected void SelectDefaultPageItem(HtmlTextWriter output, string strId)
	{
		string text = "new Function(\"if (ItemSelected == '') MtgTlPart_SelectCore(document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(strId) + "'));\")";
		output.Write("<script type=\"text/javascript\">AttachEvent('load'," + text + ",window);</script>");
		if (!(this is MtgDeletePageToolPart))
		{
			return;
		}
		foreach (Button button in base.ParentToolPane.ButtonList)
		{
			if (button.ID == "MSOTlPn_DeleteBtn")
			{
				button.Enabled = true;
				break;
			}
		}
	}

	protected void RenderPages(HtmlTextWriter output)
	{
		SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(base.Web);
		bool flag = MtgUtility.IsRecurringOrMultipleMWS(base.Web);
		SPPageContentManager.RegisterHiddenField(Page, "MtgTlPart_ListDTM", SPHttpUtility.NoEncode(homepageLib.LastItemModifiedDate.ToString()));
		output.AddAttribute(HtmlTextWriterAttribute.Style, "padding:4px;", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		SPFolder rootFolder = homepageLib.RootFolder;
		SPListItemCollection pageItems = MtgUtility.GetPageItems(homepageLib, rootFolder);
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0px", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0px", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		string strHeading = WebPartPageResource.GetString(flag ? "MtgGlobalPageLabel" : "MtgLocalPageLabel");
		RenderPageHeading(output, strHeading);
		RenderPageList(output, pageItems, "MtgTlPart_GlobalPage");
		if (pageItems.Count > 0)
		{
			SelectDefaultPageItem(output, "MtgTlPart_PageItem" + pageItems[0].ID.ToString(CultureInfo.InvariantCulture));
		}
		output.RenderEndTag();
		if (flag)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Br);
			rootFolder = base.Web.GetFolder(base.Web.MeetingInformation.MakeInstanceFolder(homepageLib.RootFolder.Url));
			SPListItemCollection pageItems2 = MtgUtility.GetPageItems(homepageLib, rootFolder);
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0px", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0px", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			RenderPageHeading(output, WebPartPageResource.GetString("MtgLocalPageLabel"));
			RenderPageList(output, pageItems2, "MtgTlPart_LocalPage");
			if (pageItems.Count == 0 && pageItems2.Count > 0)
			{
				SelectDefaultPageItem(output, "MtgTlPart_PageItem" + pageItems2[0].ID.ToString(CultureInfo.InvariantCulture));
			}
			output.RenderEndTag();
		}
		output.RenderEndTag();
	}

	private void RenderPageHeading(HtmlTextWriter output, string strHeading)
	{
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionTitle", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.Write(SPHttpUtility.HtmlEncode(strHeading));
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}

	private void RenderPageList(HtmlTextWriter output, SPListItemCollection items, string pageTypeId)
	{
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-left:4px;padding-right:4px;", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "1px", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Id, pageTypeId + "List", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		int num = 0;
		foreach (SPListItem item in items)
		{
			object obj = item.ID;
			string displayName = SPHttpUtility.HtmlDecode(MtgUtility.GetLeafName(item));
			SPPageContentManager.RegisterHiddenField(Page, "MtgTlPart_PagePos" + obj.ToString(), SPHttpUtility.NoEncode(num.ToString()));
			RenderPageItem(output, pageTypeId, displayName, obj.ToString());
			num++;
		}
		if (num == 0)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-left:3px", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			string value = "width:" + (Utility.IsToolPaneMaximized(Page) ? (210 + Utility.ChangeInToolPaneWidthWhenMaximized) : 210) + "px";
			output.AddAttribute(HtmlTextWriterAttribute.Style, value, fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserCell", fEncode: false);
			output.AddAttribute(Utility.ToolpaneWidenAttribute, "true", fEndode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(GetNoPagesStrID())));
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}

	private void RenderPageItem(HtmlTextWriter output, string pageTypeId, string displayName, string id)
	{
		output.AddAttribute("MtgTlPart_PageType", SPHttpUtility.HtmlEncode(pageTypeId), fEndode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Id, SPHttpUtility.HtmlEncode(id.ToString()), fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-left:3px", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.RenderBeginTag(HtmlTextWriterTag.Nobr);
		output.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0", fEncode: false);
		output.AddAttribute(Utility.ToolpaneWidenAttribute, "true", fEndode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserCell", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Id, SPHttpUtility.HtmlEncode("MtgTlPart_PageItem" + id), fEncode: false);
		string value = "cursor:default;text-overflow:ellipsis;overflow:hidden;width:" + (Utility.IsToolPaneMaximized(Page) ? (210 + Utility.ChangeInToolPaneWidthWhenMaximized) : 210) + "px";
		output.AddAttribute(HtmlTextWriterAttribute.Style, value, fEncode: false);
		output.AddAttribute("onmousedown", "MtgTlPart_Select()", fEndode: false);
		output.AddAttribute("onkeydown", "MtgTlPart_KeyDown()", fEndode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Span);
		output.Write(SPHttpUtility.HtmlEncode(displayName));
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}
}
