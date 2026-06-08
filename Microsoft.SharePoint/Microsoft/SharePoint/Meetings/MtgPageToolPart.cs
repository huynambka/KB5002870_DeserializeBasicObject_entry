using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E88 RID: 11912
	internal abstract class MtgPageToolPart : ToolPart
	{
		// Token: 0x0601CCFF RID: 118015
		public abstract void LoadScripts();

		// Token: 0x0601CD00 RID: 118016
		protected abstract string GetNoPagesStrID();

		// Token: 0x0601CD01 RID: 118017 RVA: 0x009D5F49 File Offset: 0x009D4149
		protected override void CreateChildControls()
		{
			this.LoadScripts();
		}

		// Token: 0x0601CD02 RID: 118018 RVA: 0x009D5F54 File Offset: 0x009D4154
		protected void LoadSelectScript(ref ScriptBuilder script)
		{
			ScriptBuilder.ScriptFunction scriptFunction = script.AddFunction("MtgTlPart_Select");
			scriptFunction.AddStatement("var srcElement = event.srcElement;\t");
			scriptFunction.AddStatement("MtgTlPart_SelectCore(srcElement);");
			scriptFunction.AddStatement("event.cancelBubble = true;");
		}

		// Token: 0x0601CD03 RID: 118019 RVA: 0x009D5F90 File Offset: 0x009D4190
		protected void SelectDefaultPageItem(HtmlTextWriter output, string strId)
		{
			string text = "new Function(\"if (ItemSelected == '') MtgTlPart_SelectCore(document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(strId) + "'));\")";
			output.Write("<script type=\"text/javascript\">AttachEvent('load'," + text + ",window);</script>");
			if (this is MtgDeletePageToolPart)
			{
				foreach (object obj in base.ParentToolPane.ButtonList)
				{
					Button button = (Button)obj;
					if (button.ID == "MSOTlPn_DeleteBtn")
					{
						button.Enabled = true;
						break;
					}
				}
			}
		}

		// Token: 0x0601CD04 RID: 118020 RVA: 0x009D6038 File Offset: 0x009D4238
		protected void RenderPages(HtmlTextWriter output)
		{
			SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(base.Web);
			bool flag = MtgUtility.IsRecurringOrMultipleMWS(base.Web);
			SPPageContentManager.RegisterHiddenField(this.Page, "MtgTlPart_ListDTM", SPHttpUtility.NoEncode(homepageLib.LastItemModifiedDate.ToString()));
			output.AddAttribute(HtmlTextWriterAttribute.Style, "padding:4px;", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			SPFolder spfolder = homepageLib.RootFolder;
			SPListItemCollection pageItems = MtgUtility.GetPageItems(homepageLib, spfolder);
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0px", false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0px", false);
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			string @string = WebPartPageResource.GetString(flag ? "MtgGlobalPageLabel" : "MtgLocalPageLabel");
			this.RenderPageHeading(output, @string);
			this.RenderPageList(output, pageItems, "MtgTlPart_GlobalPage");
			if (pageItems.Count > 0)
			{
				this.SelectDefaultPageItem(output, "MtgTlPart_PageItem" + pageItems[0].ID.ToString(CultureInfo.InvariantCulture));
			}
			output.RenderEndTag();
			if (flag)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Br);
				spfolder = base.Web.GetFolder(base.Web.MeetingInformation.MakeInstanceFolder(homepageLib.RootFolder.Url));
				SPListItemCollection pageItems2 = MtgUtility.GetPageItems(homepageLib, spfolder);
				output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0px", false);
				output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0px", false);
				output.RenderBeginTag(HtmlTextWriterTag.Table);
				this.RenderPageHeading(output, WebPartPageResource.GetString("MtgLocalPageLabel"));
				this.RenderPageList(output, pageItems2, "MtgTlPart_LocalPage");
				if (pageItems.Count == 0 && pageItems2.Count > 0)
				{
					this.SelectDefaultPageItem(output, "MtgTlPart_PageItem" + pageItems2[0].ID.ToString(CultureInfo.InvariantCulture));
				}
				output.RenderEndTag();
			}
			output.RenderEndTag();
		}

		// Token: 0x0601CD05 RID: 118021 RVA: 0x009D6200 File Offset: 0x009D4400
		private void RenderPageHeading(HtmlTextWriter output, string strHeading)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionTitle", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.Write(SPHttpUtility.HtmlEncode(strHeading));
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x0601CD06 RID: 118022 RVA: 0x009D6254 File Offset: 0x009D4454
		private void RenderPageList(HtmlTextWriter output, SPListItemCollection items, string pageTypeId)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-left:4px;padding-right:4px;", false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "1px", false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, pageTypeId + "List", false);
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			int num = 0;
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				object obj2 = splistItem.ID;
				string text = SPHttpUtility.HtmlDecode(MtgUtility.GetLeafName(splistItem));
				SPPageContentManager.RegisterHiddenField(this.Page, "MtgTlPart_PagePos" + obj2.ToString(), SPHttpUtility.NoEncode(num.ToString()));
				this.RenderPageItem(output, pageTypeId, text, obj2.ToString());
				num++;
			}
			if (num == 0)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-left:3px", false);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				string text2 = "width:" + (Utility.IsToolPaneMaximized(this.Page) ? (210 + Utility.ChangeInToolPaneWidthWhenMaximized) : 210).ToString() + "px";
				output.AddAttribute(HtmlTextWriterAttribute.Style, text2, false);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserCell", false);
				output.AddAttribute(Utility.ToolpaneWidenAttribute, "true", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(this.GetNoPagesStrID())));
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x0601CD07 RID: 118023 RVA: 0x009D6428 File Offset: 0x009D4628
		private void RenderPageItem(HtmlTextWriter output, string pageTypeId, string displayName, string id)
		{
			output.AddAttribute("MtgTlPart_PageType", SPHttpUtility.HtmlEncode(pageTypeId), false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, SPHttpUtility.HtmlEncode(id.ToString()), false);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-left:3px", false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.RenderBeginTag(HtmlTextWriterTag.Nobr);
			output.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0", false);
			output.AddAttribute(Utility.ToolpaneWidenAttribute, "true", false);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserCell", false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, SPHttpUtility.HtmlEncode("MtgTlPart_PageItem" + id), false);
			string text = "cursor:default;text-overflow:ellipsis;overflow:hidden;width:" + (Utility.IsToolPaneMaximized(this.Page) ? (210 + Utility.ChangeInToolPaneWidthWhenMaximized) : 210).ToString() + "px";
			output.AddAttribute(HtmlTextWriterAttribute.Style, text, false);
			output.AddAttribute("onmousedown", "MtgTlPart_Select()", false);
			output.AddAttribute("onkeydown", "MtgTlPart_KeyDown()", false);
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.Write(SPHttpUtility.HtmlEncode(displayName));
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x04018018 RID: 98328
		protected const string MtgToolPartQualifier = "MtgTlPart_";

		// Token: 0x04018019 RID: 98329
		protected const string MoveDownFunctionName = "MtgTlPart_MoveDown";

		// Token: 0x0401801A RID: 98330
		protected const string MoveUpFunctionName = "MtgTlPart_MoveUp";

		// Token: 0x0401801B RID: 98331
		protected const string MoveCoreFunctionName = "MtgTlPart_MoveCore";

		// Token: 0x0401801C RID: 98332
		protected const string SelectFunctionName = "MtgTlPart_Select";

		// Token: 0x0401801D RID: 98333
		protected const string SelectCoreFunctionName = "MtgTlPart_SelectCore";

		// Token: 0x0401801E RID: 98334
		protected const string GetTrObjFunctionName = "MtgTlPart_GetTrObj";

		// Token: 0x0401801F RID: 98335
		protected const string SetButtonsFunctionName = "MtgTlPart_SetButtons";

		// Token: 0x04018020 RID: 98336
		protected const string MouseOverFunctionName = "MtgTlPart_MouseOver";

		// Token: 0x04018021 RID: 98337
		protected const string MouseOutFunctionName = "MtgTlPart_MouseOut";

		// Token: 0x04018022 RID: 98338
		protected const string KeyDownFunctionName = "MtgTlPart_KeyDown";

		// Token: 0x04018023 RID: 98339
		protected const string StrPagePos = "MtgTlPart_PagePos";

		// Token: 0x04018024 RID: 98340
		protected const string StrGlobalPage = "MtgTlPart_GlobalPage";

		// Token: 0x04018025 RID: 98341
		protected const string StrLocalPage = "MtgTlPart_LocalPage";

		// Token: 0x04018026 RID: 98342
		protected const string StrListDTM = "MtgTlPart_ListDTM";

		// Token: 0x04018027 RID: 98343
		protected const string StrPageType = "MtgTlPart_PageType";

		// Token: 0x04018028 RID: 98344
		protected const string StrPageItem = "MtgTlPart_PageItem";
	}
}
