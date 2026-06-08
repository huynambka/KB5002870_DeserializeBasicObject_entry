using System;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E99 RID: 11929
	internal sealed class MtgReorderPageToolPart : MtgPageToolPart
	{
		// Token: 0x0601CDB8 RID: 118200 RVA: 0x009DB1EF File Offset: 0x009D93EF
		public MtgReorderPageToolPart()
		{
			this.ChromeType = PartChromeType.None;
		}

		// Token: 0x0601CDB9 RID: 118201 RVA: 0x009DB1FE File Offset: 0x009D93FE
		protected override string GetNoPagesStrID()
		{
			return "MtgNoPagesToReorder";
		}

		// Token: 0x0601CDBA RID: 118202 RVA: 0x009DB208 File Offset: 0x009D9408
		public override void ApplyChanges()
		{
			try
			{
				SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(base.Web);
				string text = homepageLib.LastItemModifiedDate.ToString();
				string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MtgTlPart_ListDTM", SPRequestParameterSource.Form);
				if (!string.Equals(text, value))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("MtgReorderPageStaleError"));
				}
				SPFolder spfolder = homepageLib.RootFolder;
				SPListItemCollection pageItems = MtgUtility.GetPageItems(homepageLib, spfolder);
				this.ApplyPageReorder(pageItems);
				spfolder = base.Web.GetFolder(homepageLib.RootFolder.Url + "/" + base.Web.MeetingInformation.InstanceId);
				SPListItemCollection pageItems2 = MtgUtility.GetPageItems(homepageLib, spfolder);
				this.ApplyPageReorder(pageItems2);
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

		// Token: 0x0601CDBB RID: 118203 RVA: 0x009DB31C File Offset: 0x009D951C
		private void ApplyPageReorder(SPListItemCollection spItems)
		{
			if (spItems.Count > 0)
			{
				int num = 0;
				int[] array = new int[spItems.Count];
				string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MtgTlPart_MovedPages", SPRequestParameterSource.Form);
				string[] array2 = value.Split(new char[] { ',' });
				bool[] array3 = new bool[spItems.Count];
				for (int i = 0; i < spItems.Count; i++)
				{
					SPListItem splistItem = spItems[i];
					int id = splistItem.ID;
					array[num] = SPRequestParameterUtility.GetValue<int?>(this.Page.Request, "MtgTlPart_PagePos" + id.ToString(), SPRequestParameterSource.Form).Value;
					array3[num] = id < array2.Length && array2[id] == "1";
					num++;
				}
				spItems.ReorderItems(array3, array, 0);
			}
		}

		// Token: 0x0601CDBC RID: 118204 RVA: 0x009DB3FE File Offset: 0x009D95FE
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			base.RenderPages(output);
			this.RenderOrderButtons(output);
		}

		// Token: 0x0601CDBD RID: 118205 RVA: 0x009DB410 File Offset: 0x009D9610
		private void RenderOrderButtons(HtmlTextWriter output)
		{
			string text = null;
			text = text + "<br><center><button id='" + SPHttpUtility.NoEncode("MtgTlPart_MoveUpName") + "'";
			text = text + "onclick='" + SPHttpUtility.NoEncode("MtgTlPart_MoveUp") + "()' ";
			text = text + "onkeydown='" + SPHttpUtility.NoEncode("MtgTlPart_KeyDown") + "()' tabindex=0 disabled='true'>";
			string text2 = text;
			text = string.Concat(new string[]
			{
				text2,
				"<img title='",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MoveUp")),
				"'src='",
				SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/arrupi.gif")),
				"'></button>&nbsp;&nbsp;"
			});
			text += SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgOrder"));
			text = text + "&nbsp;&nbsp;<button id='" + SPHttpUtility.NoEncode("MtgTlPart_MoveDownName") + "'";
			text = text + "onclick='" + SPHttpUtility.NoEncode("MtgTlPart_MoveDown") + "()' ";
			text = text + "onkeydown=' " + SPHttpUtility.NoEncode("MtgTlPart_KeyDown") + "()' tabindex=0 disabled='true'>";
			string text3 = text;
			text = string.Concat(new string[]
			{
				text3,
				"<img title='",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MoveDown")),
				"'src='",
				SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/arrdowni.gif")),
				"'></button></center>"
			});
			output.Write(SPHttpUtility.NoEncode(text));
		}

		// Token: 0x0601CDBE RID: 118206 RVA: 0x009DB58C File Offset: 0x009D978C
		public override void LoadScripts()
		{
			SPPageContentManager.RegisterHiddenField(this.Page, "MtgTlPart_MovedPages", "");
			ScriptBuilder scriptBuilder = new ScriptBuilder(false);
			scriptBuilder.AddVariable("ItemSelected", "''");
			scriptBuilder.AddVariable("arrMovedItems", "new Array()");
			base.LoadSelectScript(ref scriptBuilder);
			ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder.AddFunction("MtgTlPart_MoveDown");
			scriptFunction.AddStatement("var topNode = MtgTlPart_GetTrObj(ItemSelected);");
			scriptFunction.AddStatement("var bottomNode = topNode.nextSibling;");
			scriptFunction.AddStatement("MtgTlPart_MoveCore(topNode, bottomNode);");
			scriptFunction.AddStatement("MtgTlPart_SetButtons();");
			scriptFunction.AddStatement("event.cancelBubble = true;");
			scriptFunction.AddStatement("event.returnValue = false;");
			scriptFunction.AddStatement("ItemSelected.focus();");
			scriptFunction.AddStatement("arrMovedItems[topNode.id] = 1;");
			scriptFunction.AddStatement("document.all['MtgTlPart_MovedPages'].value = arrMovedItems.toString();");
			ScriptBuilder.ScriptFunction scriptFunction2 = scriptBuilder.AddFunction("MtgTlPart_MoveUp");
			scriptFunction2.AddStatement("var bottomNode = MtgTlPart_GetTrObj(ItemSelected);");
			scriptFunction2.AddStatement("var topNode = bottomNode.previousSibling; ");
			scriptFunction2.AddStatement("MtgTlPart_MoveCore(topNode, bottomNode);");
			scriptFunction2.AddStatement("MtgTlPart_SetButtons();");
			scriptFunction2.AddStatement("event.cancelBubble = true;");
			scriptFunction2.AddStatement("event.returnValue = false;");
			scriptFunction2.AddStatement("ItemSelected.focus();");
			scriptFunction2.AddStatement("arrMovedItems[bottomNode.id] = 1;");
			scriptFunction2.AddStatement("document.all['MtgTlPart_MovedPages'].value = arrMovedItems.toString();");
			ScriptBuilder.ScriptFunction scriptFunction3 = scriptBuilder.AddFunction("MtgTlPart_MoveCore");
			scriptFunction3.AddParameter("topNode, bottomNode");
			scriptFunction3.AddStatement("var str = 'MtgTlPart_PagePos' + topNode.id; ");
			scriptFunction3.AddStatement("var val = Number(document.all[str].value);");
			scriptFunction3.AddStatement("document.all[str].value = val + 1;");
			scriptFunction3.AddStatement("document.all['MtgTlPart_PagePos' + bottomNode.id].value -= 1;");
			scriptFunction3.AddStatement(" topNode.swapNode(bottomNode);");
			ScriptBuilder.ScriptFunction scriptFunction4 = scriptBuilder.AddFunction("MtgTlPart_SelectCore");
			scriptFunction4.AddParameter("srcElement");
			scriptFunction4.AddStatement("if (ItemSelected != null) ");
			scriptFunction4.AddStatement(" ItemSelected.className='UserCell';");
			scriptFunction4.AddStatement("srcElement.className='UserCellSelected';");
			scriptFunction4.AddStatement("srcElement.focus();");
			scriptFunction4.AddStatement("ItemSelected = srcElement;");
			scriptFunction4.AddStatement("MtgTlPart_SetButtons();");
			ScriptBuilder.ScriptFunction scriptFunction5 = scriptBuilder.AddFunction("MtgTlPart_GetTrObj");
			scriptFunction5.AddParameter("spanObj");
			scriptFunction5.AddStatement("if (spanObj != null) return spanObj.parentElement.parentElement.parentElement;");
			scriptFunction5.AddStatement("else return spanObj;");
			ScriptBuilder.ScriptFunction scriptFunction6 = scriptBuilder.AddFunction("MtgTlPart_SetButtons");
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
			ScriptBuilder.ScriptFunction scriptFunction7 = scriptBuilder.AddFunction("MtgTlPart_KeyDown");
			scriptFunction7.AddStatement("var srcElement = event.srcElement;");
			scriptFunction7.AddStatement("var key = window.event.keyCode;");
			scriptFunction7.AddStatement("if (key == 32) ");
			scriptFunction7.AddStatement("MtgTlPart_Select();");
			scriptFunction7.AddStatement("else if (key == 38 && ItemSelected == srcElement)");
			scriptFunction7.AddStatement(" document.all['MtgTlPart_MoveUpName'].click();");
			scriptFunction7.AddStatement("else if (key == 40 && ItemSelected == srcElement)");
			scriptFunction7.AddStatement(" document.all['MtgTlPart_MoveDownName'].click();");
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(MtgReorderPageToolPart), "MtgTlPart_Reorder", scriptBuilder.ScriptText);
		}

		// Token: 0x04018072 RID: 98418
		public const string m_strUpArrowActiveImage = "images/arrupa.gif";

		// Token: 0x04018073 RID: 98419
		public const string m_strUpArrowInactiveImage = "images/arrupi.gif";

		// Token: 0x04018074 RID: 98420
		public const string m_strDownArrowActiveImage = "images/arrdowna.gif";

		// Token: 0x04018075 RID: 98421
		public const string m_strDownArrowInactiveImage = "images/arrdowni.gif";

		// Token: 0x04018076 RID: 98422
		public const string m_strMoveUpName = "MtgTlPart_MoveUpName";

		// Token: 0x04018077 RID: 98423
		public const string m_strMoveDownName = "MtgTlPart_MoveDownName";
	}
}
