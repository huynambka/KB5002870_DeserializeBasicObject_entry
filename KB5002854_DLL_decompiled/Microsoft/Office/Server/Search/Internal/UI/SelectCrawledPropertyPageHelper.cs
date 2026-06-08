using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal sealed class SelectCrawledPropertyPageHelper
{
	private readonly ISelectCrawledPropertyPage page;

	private readonly Control control;

	public SelectCrawledPropertyPageHelper(ISelectCrawledPropertyPage page, Control control)
	{
		this.page = page;
		this.control = control;
	}

	public IEnumerable GetMoreProperties(string findString, int count, Guid guid, string propertyName, bool forward)
	{
		return page.SchemaMgr.QueryCrawledProperties(page.Category, findString, count, guid, propertyName, forward, includeManagedMappedProperties: false);
	}

	public void RepopulateProperties(RepopulateMode mode, FocusControl focus)
	{
		page.PropertiesListBox.Items.Clear();
		string text = page.FirstPropertyHiddenTextBox.Text;
		Mapping mapping = ((!string.IsNullOrEmpty(text)) ? SchemaUtilities.CreateMappingFromString(text) : null);
		string text2 = page.LastPropertyHiddenTextBox.Text;
		Mapping mapping2 = ((!string.IsNullOrEmpty(text2)) ? SchemaUtilities.CreateMappingFromString(text2) : null);
		Guid guid = default(Guid);
		string propertyName = null;
		bool flag = true;
		switch (mode)
		{
		case RepopulateMode.PreviousPage:
			guid = mapping.CrawledPropset;
			propertyName = mapping.CrawledPropertyName;
			flag = false;
			break;
		case RepopulateMode.NextPage:
			guid = mapping2.CrawledPropset;
			propertyName = mapping2.CrawledPropertyName;
			break;
		}
		int rows = page.PropertiesListBox.Rows;
		int num = 0;
		bool flag2 = true;
		bool flag3 = false;
		List<CrawledPropertyInfo> list = new List<CrawledPropertyInfo>();
		while (flag2 && !flag3)
		{
			int num2 = rows * 4;
			int num3 = 0;
			CrawledPropertyInfo crawledPropertyInfo = null;
			foreach (CrawledPropertyInfo moreProperty in GetMoreProperties(page.FindString, num2, guid, propertyName, flag))
			{
				crawledPropertyInfo = moreProperty;
				num3++;
				if (!flag2)
				{
					flag3 = true;
					break;
				}
				list.Add(moreProperty);
				num++;
				flag2 = num < rows;
			}
			if (num3 < num2 || flag3)
			{
				break;
			}
			guid = crawledPropertyInfo.Propset;
			propertyName = crawledPropertyInfo.Name;
		}
		if (!flag)
		{
			list.Reverse();
		}
		foreach (CrawledPropertyInfo item2 in list)
		{
			string asFriendlyName = SchemaUtilities.GetAsFriendlyName(item2, displayFullName: false);
			string asString = SchemaUtilities.GetAsString(item2);
			ListItem item = new ListItem(asFriendlyName, asString);
			page.PropertiesListBox.Items.Add(item);
		}
		bool hasPrevious = false;
		bool hasNext = false;
		if (list.Count > 0)
		{
			if (flag)
			{
				switch (mode)
				{
				case RepopulateMode.FromBeginning:
					hasNext = flag3;
					break;
				case RepopulateMode.NextPage:
					hasPrevious = true;
					hasNext = flag3;
					break;
				}
			}
			else if (mode == RepopulateMode.PreviousPage)
			{
				hasPrevious = flag3;
				hasNext = true;
			}
		}
		AdjustControls(hasPrevious, hasNext, focus);
	}

	private void AdjustControls(bool hasPrevious, bool hasNext, FocusControl focus)
	{
		page.FirstPropertyHiddenTextBox.Text = (hasPrevious ? page.PropertiesListBox.Items[0].Value : string.Empty);
		page.LastPropertyHiddenTextBox.Text = (hasNext ? page.PropertiesListBox.Items[page.PropertiesListBox.Items.Count - 1].Value : string.Empty);
		page.PreviousButton.Enabled = hasPrevious;
		page.PreviousButton.ToolTip = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SelectCrawledProperty_PreviousPage_text);
		page.PreviousButton.AlternateText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SelectCrawledProperty_PreviousPage_text);
		page.NextButton.Enabled = hasNext;
		page.NextButton.ToolTip = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SelectCrawledProperty_NextPage_Text);
		page.NextButton.AlternateText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SelectCrawledProperty_NextPage_Text);
		if (SPContext.Current.Web.RegionalSettings.IsUIRightToLeft)
		{
			page.PreviousButton.ImageUrl = (hasPrevious ? "/_layouts/images/pnexton.gif" : "/_layouts/images/pnextoff.gif");
			page.NextButton.ImageUrl = (hasNext ? "/_layouts/images/pprevon.gif" : "/_layouts/images/pprevoff.gif");
		}
		else
		{
			page.PreviousButton.ImageUrl = (hasPrevious ? "/_layouts/images/pprevon.gif" : "/_layouts/images/pprevoff.gif");
			page.NextButton.ImageUrl = (hasNext ? "/_layouts/images/pnexton.gif" : "/_layouts/images/pnextoff.gif");
		}
		switch (focus)
		{
		case FocusControl.FindButton:
			page.FindButton.Focus();
			break;
		case FocusControl.CategoryDropDown:
			page.CategoriesDropDownList.Focus();
			break;
		case FocusControl.PreviousPage:
			if (page.PreviousButton.Enabled)
			{
				page.PreviousButton.Focus();
			}
			else
			{
				page.NextButton.Focus();
			}
			break;
		case FocusControl.NextPage:
			if (page.NextButton.Enabled)
			{
				page.NextButton.Focus();
			}
			else
			{
				page.PreviousButton.Focus();
			}
			break;
		}
		CreateClientScript();
		AttachClientScriptToControls();
	}

	private void CreateClientScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function Find()\r\n                        {\r\n                            var findStringBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.CrawledPropertyNameTextBox.ClientID));
		stringBuilder.Append("');\r\n                            var hiddenBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.FindStringHiddenTextBox.ClientID));
		stringBuilder.Append("');\r\n                            hiddenBox.value = findStringBox.value;\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(control.Page, GetType(), "__Find__", stringBuilder.ToString());
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(page.CancelButton.ClientID);
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n    //ESCAPE_KEY_CODE = 27\r\n    document.onkeyup = function(e) {\r\n        if (!e)\r\n        {\r\n            e = window.event;\r\n        }\r\n        var key = e.keyCode ? e.keyCode : e.which;  \r\n        if (key == 27)\r\n        {\r\n            var obj = document.getElementById(\"" + text + "\");\r\n            if (obj)\r\n            {\r\n                obj.click();\r\n            }\r\n        }\r\n    };");
		SPPageContentManager.RegisterClientScriptBlock(control.Page, GetType(), "__EscPressed", stringBuilder.ToString());
	}

	private void AttachClientScriptToControls()
	{
		page.FindButton.OnClientClick = "Find();return true;";
	}

	public void CategoriesDropDownListSelectedIndexChanged(object o, EventArgs ea)
	{
		RepopulateProperties(RepopulateMode.FromBeginning, FocusControl.CategoryDropDown);
	}

	public void FindButtonClicked(object o, EventArgs ea)
	{
		RepopulateProperties(RepopulateMode.FromBeginning, FocusControl.FindButton);
	}

	public void PreviousButtonClicked(object o, EventArgs ea)
	{
		RepopulateProperties(RepopulateMode.PreviousPage, FocusControl.PreviousPage);
	}

	public void NextButtonClicked(object o, EventArgs ea)
	{
		RepopulateProperties(RepopulateMode.NextPage, FocusControl.NextPage);
	}

	public void OkButtonClicked(object o, EventArgs ea)
	{
		control.Page.Validate();
		if (control.Page.IsValid)
		{
			int selectedIndex = page.PropertiesListBox.SelectedIndex;
			string text = ((selectedIndex <= -1) ? "null" : ("['" + SPHttpUtility.EcmaScriptStringLiteralEncode(page.PropertiesListBox.SelectedItem.Text) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(page.PropertiesListBox.SelectedItem.Value) + "']"));
			if (SPContext.Current.IsPopUI)
			{
				ScriptManager.RegisterStartupScript(control, page.GetType(), "__OKBUTTON__", "<script type=\"text/javascript\">\r\n                    window.frameElement.commonModalDialogClose(1, " + text + ");\r\n                    </script>", addScriptTags: false);
			}
			else
			{
				SPUtility.Redirect("/_admin/search/managedproperty.aspx?property=" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(page.ManagedPropertyName)) + "&appid=" + SearchApplicationAdminPageBase.GetCurrentSearchApplicationId(control.Page.Request).ToString(), (SPRedirectFlags)65, HttpContext.Current);
			}
		}
	}

	public void OnClickCancel(object sender, EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript(control, page.GetType(), "__CANCELBUTTON__", "<script type=\"text/javascript\">\r\n                    if(null!=window.frameElement) window.frameElement.cancelPopUp();\r\n                    </script>", addScriptTags: false);
		}
		else
		{
			SPUtility.Redirect("/_admin/search/managedproperty.aspx?property=" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlKeyValueEncode(page.ManagedPropertyName)) + "&appid=" + SearchApplicationAdminPageBase.GetCurrentSearchApplicationId(control.Page.Request).ToString(), (SPRedirectFlags)65, HttpContext.Current);
		}
	}
}
