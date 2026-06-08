using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E89 RID: 11913
	internal sealed class MtgDeletePageToolPart : MtgPageToolPart
	{
		// Token: 0x0601CD09 RID: 118025 RVA: 0x009D6560 File Offset: 0x009D4760
		public MtgDeletePageToolPart()
		{
			this.ChromeType = PartChromeType.None;
		}

		// Token: 0x0601CD0A RID: 118026 RVA: 0x009D656F File Offset: 0x009D476F
		protected override string GetNoPagesStrID()
		{
			return "MtgNoPagesToDelete";
		}

		// Token: 0x0601CD0B RID: 118027 RVA: 0x009D6576 File Offset: 0x009D4776
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			SPPageContentManager.RegisterHiddenField(this.Page, "MtgTlPart_PageType", "");
			SPPageContentManager.RegisterHiddenField(this.Page, "MtgTlPart_PageSelected", "");
			base.RenderPages(output);
		}

		// Token: 0x0601CD0C RID: 118028 RVA: 0x009D65AC File Offset: 0x009D47AC
		public override void LoadScripts()
		{
			ScriptBuilder scriptBuilder = new ScriptBuilder(false);
			scriptBuilder.AddVariable("ItemSelected", "''");
			base.LoadSelectScript(ref scriptBuilder);
			ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder.AddFunction("MtgTlPart_SelectCore");
			scriptFunction.AddParameter("srcElement");
			scriptFunction.AddStatement("if (ItemSelected != null) ");
			scriptFunction.AddStatement(" ItemSelected.className='UserCell';");
			scriptFunction.AddStatement("srcElement.className='UserCellSelected';");
			scriptFunction.AddStatement("srcElement.focus();");
			scriptFunction.AddStatement("ItemSelected = srcElement;");
			scriptFunction.AddStatement("var trObj = MtgTlPart_GetTrObj(ItemSelected);");
			scriptFunction.AddStatement("document.all['MtgTlPart_PageSelected'].value = trObj.id;");
			scriptFunction.AddStatement("document.all['MtgTlPart_PageType'].value = trObj['MtgTlPart_PageType'];");
			foreach (object obj in base.ParentToolPane.ButtonList)
			{
				Button button = (Button)obj;
				if (button.ID == "MtgTlPart_DeleteBtn")
				{
					button.Enabled = false;
					scriptFunction.AddStatement("document.all['" + button.UniqueID + "'].disabled = false;");
				}
			}
			ScriptBuilder.ScriptFunction scriptFunction2 = scriptBuilder.AddFunction("MtgTlPart_GetTrObj");
			scriptFunction2.AddParameter("spanObj");
			scriptFunction2.AddStatement("if (spanObj != null) return spanObj.parentElement.parentElement.parentElement;");
			scriptFunction2.AddStatement("else return spanObj;");
			ScriptBuilder.ScriptFunction scriptFunction3 = scriptBuilder.AddFunction("MtgTlPart_KeyDown");
			scriptFunction3.AddStatement("var srcElement = event.srcElement;");
			scriptFunction3.AddStatement("var key = window.event.keyCode;");
			scriptFunction3.AddStatement("if (key == 32) ");
			scriptFunction3.AddStatement("MtgTlPart_Select();");
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(PropertyBag), "MtgTlPart_DeletePage", scriptBuilder.ScriptText);
		}

		// Token: 0x0601CD0D RID: 118029 RVA: 0x009D6758 File Offset: 0x009D4958
		public void OnDeleteButtonClick()
		{
			try
			{
				this.EnsureChildControls();
				SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(base.Web);
				string text = homepageLib.LastItemModifiedDate.ToString();
				string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MtgTlPart_ListDTM", SPRequestParameterSource.Form);
				if (!string.Equals(text, value))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("MtgDeletePageError"));
				}
				string value2 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MtgTlPart_PageType", SPRequestParameterSource.Form);
				string text2 = homepageLib.RootFolder.Url;
				if (value2 == "MtgTlPart_LocalPage")
				{
					text2 = base.Web.MeetingInformation.MakeInstanceFolder(text2);
				}
				SPFolder folder = base.Web.GetFolder(text2);
				SPListItemCollection pageItems = MtgUtility.GetPageItems(homepageLib, folder);
				string value3 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MtgTlPart_PageSelected", SPRequestParameterSource.Form);
				if (value3.Length != 0)
				{
					string openToolPaneQuery = MtgUtility.GetOpenToolPaneQuery(this.Page);
					string serverRelativeUrlFromUrl = base.Web.GetServerRelativeUrlFromUrl(SPGlobal.GetVTIRequestUrl(this.Page.Request, base.Web.Request).ToString(), false, false);
					string text3;
					if (SPUtility.StsCompareStrings(serverRelativeUrlFromUrl, pageItems.GetItemById(Convert.ToInt32(value3)).GetValue("FileRef").ToString()))
					{
						SPListItem splistItem = null;
						foreach (object obj in pageItems)
						{
							SPListItem splistItem2 = (SPListItem)obj;
							if (Convert.ToInt32(value3) == splistItem2.ID)
							{
								break;
							}
							splistItem = splistItem2;
						}
						if (splistItem != null)
						{
							text3 = splistItem.GetValue("FileRef").ToString();
						}
						else
						{
							text3 = MtgUtility.GetServerRelativeUrl(base.Web) + "default.aspx";
						}
					}
					else
					{
						text3 = serverRelativeUrlFromUrl;
					}
					pageItems.DeleteItemById(Convert.ToInt32(value3));
					SPUtility.Redirect(text3 + openToolPaneQuery, SPRedirectFlags.Static, this.Context);
				}
			}
			catch (Exception ex)
			{
				if (ex is WebPartPageUserException || ex is SPException)
				{
					base.ParentToolPane.ErrorText = ex.Message;
				}
				else
				{
					base.ParentToolPane.ErrorText = WebPartPageResource.GetString("MtgDeletePageGenericError");
				}
			}
		}

		// Token: 0x04018029 RID: 98345
		private const string StrPageSelected = "MtgTlPart_PageSelected";
	}
}
