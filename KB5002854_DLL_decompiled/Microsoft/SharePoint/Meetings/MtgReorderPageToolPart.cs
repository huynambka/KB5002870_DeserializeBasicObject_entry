using System;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings;

internal sealed class MtgReorderPageToolPart : MtgPageToolPart
{
	public const string m_strUpArrowActiveImage = "images/arrupa.gif";

	public const string m_strUpArrowInactiveImage = "images/arrupi.gif";

	public const string m_strDownArrowActiveImage = "images/arrdowna.gif";

	public const string m_strDownArrowInactiveImage = "images/arrdowni.gif";

	public const string m_strMoveUpName = "MtgTlPart_MoveUpName";

	public const string m_strMoveDownName = "MtgTlPart_MoveDownName";

	public MtgReorderPageToolPart()
	{
		ChromeType = PartChromeType.None;
	}

	protected override string GetNoPagesStrID()
	{
		return "MtgNoPagesToReorder";
	}

	public override void ApplyChanges()
	{
		try
		{
			SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(base.Web);
			string a = homepageLib.LastItemModifiedDate.ToString();
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "MtgTlPart_ListDTM", SPRequestParameterSource.Form);
			if (string.Equals(a, value))
			{
				SPFolder rootFolder = homepageLib.RootFolder;
				SPListItemCollection pageItems = MtgUtility.GetPageItems(homepageLib, rootFolder);
				ApplyPageReorder(pageItems);
				rootFolder = base.Web.GetFolder(homepageLib.RootFolder.Url + "/" + base.Web.MeetingInformation.InstanceId);
				SPListItemCollection pageItems2 = MtgUtility.GetPageItems(homepageLib, rootFolder);
				ApplyPageReorder(pageItems2);
				return;
			}
			throw new WebPartPageUserException(WebPartPageResource.GetString("MtgReorderPageStaleError"));
		}
		catch (Exception ex)
		{
			if (ex is WebPartPageUserException || ex is SPException)
			{
				base.ParentToolPane.ErrorText = ex.Message;
			}
			else
			{
				base.ParentToolPane.ErrorText = WebPartPageResource.GetString("MtgReorderPageGenericError");
			}
		}
	}

	private void ApplyPageReorder(SPListItemCollection spItems)
	{
		if (spItems.Count > 0)
		{
			int num = 0;
			int[] array = new int[spItems.Count];
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "MtgTlPart_MovedPages", SPRequestParameterSource.Form);
			string[] array2 = value.Split(',');
			bool[] array3 = new bool[spItems.Count];
			for (int i = 0; i < spItems.Count; i++)
			{
				SPListItem sPListItem = spItems[i];
				int iD = sPListItem.ID;
				array[num] = SPRequestParameterUtility.GetValue<int?>(Page.Request, "MtgTlPart_PagePos" + iD, SPRequestParameterSource.Form).Value;
				array3[num] = iD < array2.Length && array2[iD] == "1";
				num++;
			}
			spItems.ReorderItems(array3, array, 0);
		}
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		RenderPages(output);
		RenderOrderButtons(output);
	}

	private void RenderOrderButtons(HtmlTextWriter output)
	{
		string text = null;
		text = text + "<br><center><button id='" + SPHttpUtility.NoEncode("MtgTlPart_MoveUpName") + "'";
		text = text + "onclick='" + SPHttpUtility.NoEncode("MtgTlPart_MoveUp") + "()' ";
		text = text + "onkeydown='" + SPHttpUtility.NoEncode("MtgTlPart_KeyDown") + "()' tabindex=0 disabled='true'>";
		string text2 = text;
		text = text2 + "<img title='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MoveUp")) + "'src='" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/arrupi.gif")) + "'></button>&nbsp;&nbsp;";
		text += SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgOrder"));
		text = text + "&nbsp;&nbsp;<button id='" + SPHttpUtility.NoEncode("MtgTlPart_MoveDownName") + "'";
		text = text + "onclick='" + SPHttpUtility.NoEncode("MtgTlPart_MoveDown") + "()' ";
		text = text + "onkeydown=' " + SPHttpUtility.NoEncode("MtgTlPart_KeyDown") + "()' tabindex=0 disabled='true'>";
		string text3 = text;
		text = text3 + "<img title='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MoveDown")) + "'src='" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/arrdowni.gif")) + "'></button></center>";
		output.Write(SPHttpUtility.NoEncode(text));
	}

	public override void LoadScripts()
	{
		SPPageContentManager.RegisterHiddenField(Page, "MtgTlPart_MovedPages", "");
		ScriptBuilder script = new ScriptBuilder(includeScriptTags: false);
		script.AddVariable("ItemSelected", "''");
		script.AddVariable("arrMovedItems", "new Array()");
		LoadSelectScript(ref script);
		ScriptBuilder.ScriptFunction scriptFunction = script.AddFunction("MtgTlPart_MoveDown");
		scriptFunction.AddStatement("var topNode = MtgTlPart_GetTrObj(ItemSelected);");
		scriptFunction.AddStatement("var bottomNode = topNode.nextSibling;");
		scriptFunction.AddStatement("MtgTlPart_MoveCore(topNode, bottomNode);");
		scriptFunction.AddStatement("MtgTlPart_SetButtons();");
		scriptFunction.AddStatement("event.cancelBubble = true;");
		scriptFunction.AddStatement("event.returnValue = false;");
		scriptFunction.AddStatement("ItemSelected.focus();");
		scriptFunction.AddStatement("arrMovedItems[topNode.id] = 1;");
		scriptFunction.AddStatement("document.all['MtgTlPart_MovedPages'].value = arrMovedItems.toString();");
		ScriptBuilder.ScriptFunction scriptFunction2 = script.AddFunction("MtgTlPart_MoveUp");
		scriptFunction2.AddStatement("var bottomNode = MtgTlPart_GetTrObj(ItemSelected);");
		scriptFunction2.AddStatement("var topNode = bottomNode.previousSibling; ");
		scriptFunction2.AddStatement("MtgTlPart_MoveCore(topNode, bottomNode);");
		scriptFunction2.AddStatement("MtgTlPart_SetButtons();");
		scriptFunction2.AddStatement("event.cancelBubble = true;");
		scriptFunction2.AddStatement("event.returnValue = false;");
		scriptFunction2.AddStatement("ItemSelected.focus();");
		scriptFunction2.AddStatement("arrMovedItems[bottomNode.id] = 1;");
		scriptFunction2.AddStatement("document.all['MtgTlPart_MovedPages'].value = arrMovedItems.toString();");
		ScriptBuilder.ScriptFunction scriptFunction3 = script.AddFunction("MtgTlPart_MoveCore");
		scriptFunction3.AddParameter("topNode, bottomNode");
		scriptFunction3.AddStatement("var str = 'MtgTlPart_PagePos' + topNode.id; ");
		scriptFunction3.AddStatement("var val = Number(document.all[str].value);");
		scriptFunction3.AddStatement("document.all[str].value = val + 1;");
		scriptFunction3.AddStatement("document.all['MtgTlPart_PagePos' + bottomNode.id].value -= 1;");
		scriptFunction3.AddStatement(" topNode.swapNode(bottomNode);");
		ScriptBuilder.ScriptFunction scriptFunction4 = script.AddFunction("MtgTlPart_SelectCore");
		scriptFunction4.AddParameter("srcElement");
		scriptFunction4.AddStatement("if (ItemSelected != null) ");
		scriptFunction4.AddStatement(" ItemSelected.className='UserCell';");
		scriptFunction4.AddStatement("srcElement.className='UserCellSelected';");
		scriptFunction4.AddStatement("srcElement.focus();");
		scriptFunction4.AddStatement("ItemSelected = srcElement;");
		scriptFunction4.AddStatement("MtgTlPart_SetButtons();");
		ScriptBuilder.ScriptFunction scriptFunction5 = script.AddFunction("MtgTlPart_GetTrObj");
		scriptFunction5.AddParameter("spanObj");
		scriptFunction5.AddStatement("if (spanObj != null) return spanObj.parentElement.parentElement.parentElement;");
		scriptFunction5.AddStatement("else return spanObj;");
		ScriptBuilder.ScriptFunction scriptFunction6 = script.AddFunction("MtgTlPart_SetButtons");
		scriptFunction6.AddStatement("var upObj = document.all['MtgTlPart_MoveUpName'];");
		scriptFunction6.AddStatement("var downObj = document.all['MtgTlPart_MoveDownName'];");
		scriptFunction6.AddStatement("var item = MtgTlPart_GetTrObj(ItemSelected);");
		scriptFunction6.AddStatement(" if (item == null || item.nextSibling == null)");
		scriptFunction6.AddStatement("{ if (downObj.disabled == false)");
		scriptFunction6.AddStatement("  { downObj.disabled = true; ");
		scriptFunction6.AddStatement(" downObj.children[0].src = '" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/arrdowni.gif")) + "'; } }");
		scriptFunction6.AddStatement("else if (downObj.disabled == true) ");
		scriptFunction6.AddStatement(" { downObj.disabled = false; ");
		scriptFunction6.AddStatement("   downObj.children[0].src = '" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/arrdowna.gif")) + "'; }");
		scriptFunction6.AddStatement("if (item == null || item.previousSibling == null ) ");
		scriptFunction6.AddStatement("{ if(upObj.disabled == false) ");
		scriptFunction6.AddStatement(" { upObj.disabled = true; ");
		scriptFunction6.AddStatement("   upObj.children[0].src = '" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/arrupi.gif")) + "'; } }");
		scriptFunction6.AddStatement("else if (upObj.disabled == true) ");
		scriptFunction6.AddStatement(" { upObj.disabled = false; ");
		scriptFunction6.AddStatement("   upObj.children[0].src = '" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/arrupa.gif")) + "'; }");
		ScriptBuilder.ScriptFunction scriptFunction7 = script.AddFunction("MtgTlPart_KeyDown");
		scriptFunction7.AddStatement("var srcElement = event.srcElement;");
		scriptFunction7.AddStatement("var key = window.event.keyCode;");
		scriptFunction7.AddStatement("if (key == 32) ");
		scriptFunction7.AddStatement("MtgTlPart_Select();");
		scriptFunction7.AddStatement("else if (key == 38 && ItemSelected == srcElement)");
		scriptFunction7.AddStatement(" document.all['MtgTlPart_MoveUpName'].click();");
		scriptFunction7.AddStatement("else if (key == 40 && ItemSelected == srcElement)");
		scriptFunction7.AddStatement(" document.all['MtgTlPart_MoveDownName'].click();");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(MtgReorderPageToolPart), "MtgTlPart_Reorder", script.ScriptText);
	}
}
