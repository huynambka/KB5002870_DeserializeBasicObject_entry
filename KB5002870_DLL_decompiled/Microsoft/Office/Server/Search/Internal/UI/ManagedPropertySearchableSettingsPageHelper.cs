using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal sealed class ManagedPropertySearchableSettingsPageHelper
{
	internal const string DefaultFti = "Default";

	private readonly IManagedPropertySearchableSettingsPage page;

	private readonly Control control;

	public ManagedPropertySearchableSettingsPageHelper(IManagedPropertySearchableSettingsPage page, Control control)
	{
		this.page = page;
		this.control = control;
	}

	public void FillFullTextIndexDropDown()
	{
		IEnumerable<string> allFullTextIndexes = page.SchemaMgr.GetAllFullTextIndexes();
		page.FullTextIndexDropDownList.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.ManagedPropertySearchableSettings_FTI_Default_label), "Default"));
		foreach (string item in allFullTextIndexes)
		{
			page.FullTextIndexDropDownList.Items.Add(new ListItem(item, item));
		}
		string value = ((page.Property == null) ? "Default" : (page.Property.FullTextIndex ?? "Default"));
		ListItem listItem = page.FullTextIndexDropDownList.Items.FindByValue(value);
		if (listItem != null)
		{
			listItem.Selected = true;
		}
	}

	public void FillWeightGroupDropDown()
	{
		for (int i = 0; i < 15; i++)
		{
			string text = StringResourceManager.GetString(LocStringId.ManagedPropertySearchableSettings_WeightGroup_label) + i;
			ListItem item = new ListItem(text, i.ToString("D"));
			page.WeightGroupDropDownList.Items.Add(item);
		}
		int num = ((page.Property != null) ? page.Property.Context : 0);
		ListItem listItem = page.WeightGroupDropDownList.Items.FindByValue(num.ToString("D"));
		if (listItem != null)
		{
			listItem.Selected = true;
		}
	}

	public void OkButtonClicked(object sender, EventArgs e)
	{
		int selectedIndex = page.FullTextIndexDropDownList.SelectedIndex;
		int selectedIndex2 = page.WeightGroupDropDownList.SelectedIndex;
		string text = ((selectedIndex > -1) ? SPHttpUtility.EcmaScriptStringLiteralEncode(page.FullTextIndexDropDownList.SelectedItem.Value) : "null");
		string text2 = ((selectedIndex2 > -1) ? SPHttpUtility.EcmaScriptStringLiteralEncode(page.WeightGroupDropDownList.SelectedItem.Value) : "null");
		string text3 = "['" + text + "', '" + text2 + "']";
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript(control, page.GetType(), "__OKBUTTON__", "<script type=\"text/javascript\">\r\n                    window.frameElement.commonModalDialogClose(1, " + text3 + ");\r\n                    </script>", addScriptTags: false);
			return;
		}
		SPUtility.Redirect("/_admin/search/managedproperty.aspx?property=" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(page.ManagedPropertyName)) + "&appid=" + SearchApplicationAdminPageBase.GetCurrentSearchApplicationId(control.Page.Request), (SPRedirectFlags)65, HttpContext.Current);
	}

	public void OnClickCancel(object sender, EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript(control, page.GetType(), "__CANCELBUTTON__", "<script type=\"text/javascript\">\r\n                    if(null!=window.frameElement) window.frameElement.cancelPopUp();\r\n                    </script>", addScriptTags: false);
			return;
		}
		SPUtility.Redirect("/_admin/search/managedproperty.aspx?property=" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(page.ManagedPropertyName)) + "&appid=" + SearchApplicationAdminPageBase.GetCurrentSearchApplicationId(control.Page.Request), (SPRedirectFlags)65, HttpContext.Current);
	}

	public void CreateClientScript()
	{
		string value = SPHttpUtility.EcmaScriptStringLiteralEncode(page.FullTextIndexDropDownList.ClientID);
		string value2 = SPHttpUtility.EcmaScriptStringLiteralEncode(page.WeightGroupDropDownList.ClientID);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        window.onload=PageSettingsOnWindowLoad;\r\n                        function PageSettingsOnWindowLoad()\r\n                        {\r\n                            var fullTextIndexDropDownList = document.getElementById('");
		stringBuilder.Append(value);
		stringBuilder.Append("').options;\r\n                            var weightGroupDropDownList = document.getElementById('");
		stringBuilder.Append(value2);
		stringBuilder.Append("').options;\r\n                            if (window.frameElement.dialogArgs[0] != '')\r\n                            {\r\n                                for (var i=0; i<fullTextIndexDropDownList.length; i++)\r\n                                {\r\n                                    if (fullTextIndexDropDownList[i].value.indexOf( window.frameElement.dialogArgs[0]) == 0)\r\n                                    {\r\n                                        fullTextIndexDropDownList[i].selected=true;\r\n                                        break;\r\n                                    }\r\n                                }\r\n                            }\r\n                            if (window.frameElement.dialogArgs[1] != '')\r\n                            {\r\n                                for (var i=0; i<weightGroupDropDownList.length; i++)\r\n                                {\r\n                                    if (weightGroupDropDownList[i].value.indexOf( window.frameElement.dialogArgs[1]) == 0)\r\n                                    {\r\n                                        weightGroupDropDownList[i].selected=true;\r\n                                        break;\r\n                                    }\r\n                                }\r\n                            }\r\n                            if (window.frameElement.dialogArgs[2] == 'view')\r\n                            {\r\n                                fullTextIndexDropDownList.disabled = true;\r\n                                weightGroupDropDownList.disabled = true;\r\n                            }\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(control.Page, GetType(), "__PageSettingsOnWindowLoad__", stringBuilder.ToString());
	}
}
