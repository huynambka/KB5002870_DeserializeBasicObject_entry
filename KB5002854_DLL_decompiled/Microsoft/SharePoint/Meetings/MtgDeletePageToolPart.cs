using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings;

internal sealed class MtgDeletePageToolPart : MtgPageToolPart
{
	private const string StrPageSelected = "MtgTlPart_PageSelected";

	public MtgDeletePageToolPart()
	{
		ChromeType = PartChromeType.None;
	}

	protected override string GetNoPagesStrID()
	{
		return "MtgNoPagesToDelete";
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		SPPageContentManager.RegisterHiddenField(Page, "MtgTlPart_PageType", "");
		SPPageContentManager.RegisterHiddenField(Page, "MtgTlPart_PageSelected", "");
		RenderPages(output);
	}

	public override void LoadScripts()
	{
		ScriptBuilder script = new ScriptBuilder(includeScriptTags: false);
		script.AddVariable("ItemSelected", "''");
		LoadSelectScript(ref script);
		ScriptBuilder.ScriptFunction scriptFunction = script.AddFunction("MtgTlPart_SelectCore");
		scriptFunction.AddParameter("srcElement");
		scriptFunction.AddStatement("if (ItemSelected != null) ");
		scriptFunction.AddStatement(" ItemSelected.className='UserCell';");
		scriptFunction.AddStatement("srcElement.className='UserCellSelected';");
		scriptFunction.AddStatement("srcElement.focus();");
		scriptFunction.AddStatement("ItemSelected = srcElement;");
		scriptFunction.AddStatement("var trObj = MtgTlPart_GetTrObj(ItemSelected);");
		scriptFunction.AddStatement("document.all['MtgTlPart_PageSelected'].value = trObj.id;");
		scriptFunction.AddStatement("document.all['MtgTlPart_PageType'].value = trObj['MtgTlPart_PageType'];");
		foreach (Button button in base.ParentToolPane.ButtonList)
		{
			if (button.ID == "MtgTlPart_DeleteBtn")
			{
				button.Enabled = false;
				scriptFunction.AddStatement("document.all['" + button.UniqueID + "'].disabled = false;");
			}
		}
		ScriptBuilder.ScriptFunction scriptFunction2 = script.AddFunction("MtgTlPart_GetTrObj");
		scriptFunction2.AddParameter("spanObj");
		scriptFunction2.AddStatement("if (spanObj != null) return spanObj.parentElement.parentElement.parentElement;");
		scriptFunction2.AddStatement("else return spanObj;");
		ScriptBuilder.ScriptFunction scriptFunction3 = script.AddFunction("MtgTlPart_KeyDown");
		scriptFunction3.AddStatement("var srcElement = event.srcElement;");
		scriptFunction3.AddStatement("var key = window.event.keyCode;");
		scriptFunction3.AddStatement("if (key == 32) ");
		scriptFunction3.AddStatement("MtgTlPart_Select();");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(PropertyBag), "MtgTlPart_DeletePage", script.ScriptText);
	}

	public void OnDeleteButtonClick()
	{
		try
		{
			EnsureChildControls();
			SPDocumentLibrary homepageLib = MtgUtility.GetHomepageLib(base.Web);
			string a = homepageLib.LastItemModifiedDate.ToString();
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "MtgTlPart_ListDTM", SPRequestParameterSource.Form);
			if (string.Equals(a, value))
			{
				string value2 = SPRequestParameterUtility.GetValue<string>(Page.Request, "MtgTlPart_PageType", SPRequestParameterSource.Form);
				string text = homepageLib.RootFolder.Url;
				if (value2 == "MtgTlPart_LocalPage")
				{
					text = base.Web.MeetingInformation.MakeInstanceFolder(text);
				}
				SPFolder folder = base.Web.GetFolder(text);
				SPListItemCollection pageItems = MtgUtility.GetPageItems(homepageLib, folder);
				string value3 = SPRequestParameterUtility.GetValue<string>(Page.Request, "MtgTlPart_PageSelected", SPRequestParameterSource.Form);
				if (value3.Length == 0)
				{
					return;
				}
				string openToolPaneQuery = MtgUtility.GetOpenToolPaneQuery(Page);
				string serverRelativeUrlFromUrl = base.Web.GetServerRelativeUrlFromUrl(SPGlobal.GetVTIRequestUrl(Page.Request, base.Web.Request).ToString(), includeQueryString: false, canonicalizeUrl: false);
				string text2;
				if (SPUtility.StsCompareStrings(serverRelativeUrlFromUrl, pageItems.GetItemById(Convert.ToInt32(value3)).GetValue("FileRef").ToString()))
				{
					SPListItem sPListItem = null;
					foreach (SPListItem item in pageItems)
					{
						if (Convert.ToInt32(value3) != item.ID)
						{
							sPListItem = item;
							continue;
						}
						break;
					}
					text2 = ((sPListItem == null) ? (MtgUtility.GetServerRelativeUrl(base.Web) + "default.aspx") : sPListItem.GetValue("FileRef").ToString());
				}
				else
				{
					text2 = serverRelativeUrlFromUrl;
				}
				pageItems.DeleteItemById(Convert.ToInt32(value3));
				SPUtility.Redirect(text2 + openToolPaneQuery, SPRedirectFlags.Static, Context);
				return;
			}
			throw new WebPartPageUserException(WebPartPageResource.GetString("MtgDeletePageError"));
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
}
