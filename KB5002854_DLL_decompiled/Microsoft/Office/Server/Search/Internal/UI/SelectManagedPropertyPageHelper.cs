using System;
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

internal sealed class SelectManagedPropertyPageHelper
{
	private readonly ISelectManagedPropertyPage page;

	private readonly Control control;

	private readonly Func<string, string> formatUrlDelegate;

	public SelectManagedPropertyPageHelper(ISelectManagedPropertyPage page, Control control, Func<string, string> formatUrlDelegate)
	{
		this.page = page;
		this.control = control;
		this.formatUrlDelegate = formatUrlDelegate;
	}

	public void RepopulateProperties()
	{
		page.PropertiesListBox.Items.Clear();
		foreach (ManagedPropertyInfo managedProperty in page.SchemaMgr.GetManagedProperties(page.FindString))
		{
			string asFriendlyName = SchemaUtilities.GetAsFriendlyName(managedProperty);
			ListItem listItem = new ListItem(asFriendlyName, managedProperty.Name);
			if (managedProperty.MappingDisallowed || managedProperty.IsImplicit)
			{
				listItem.Attributes["style"] = "color:gray";
			}
			page.PropertiesListBox.Items.Add(listItem);
		}
		CreateClientScript();
		AttachClientScriptToControls();
	}

	public void CreateClientScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                        function Find()\r\n                        {\r\n                            var findStringBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.ManagedPropertyNameTextBox.ClientID));
		stringBuilder.Append("');\r\n                            var hiddenBox = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(page.FindStringHiddenTextBox.ClientID));
		stringBuilder.Append("');\r\n                            hiddenBox.value = findStringBox.value;\r\n                        }");
		SPPageContentManager.RegisterClientScriptBlock(control.Page, GetType(), "__Find__", stringBuilder.ToString());
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(page.CancelButton.ClientID);
		stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n    //ESCAPE_KEY_CODE = 27\r\n    document.onkeydown = function(e) {\r\n        if (!e)\r\n        {\r\n            e = window.event;\r\n        }\r\n        var key = e.keyCode ? e.keyCode : e.which;\r\n        if (key == 27)\r\n        {\r\n            var obj = document.getElementById(\"" + text + "\");\r\n            if (obj)\r\n            {\r\n                obj.click();\r\n            }\r\n        }\r\n    };");
		SPPageContentManager.RegisterClientScriptBlock(control.Page, GetType(), "__EscPressed", stringBuilder.ToString());
	}

	private void AttachClientScriptToControls()
	{
		page.FindButton.OnClientClick = "Find();return true;";
	}

	public void FindButtonClicked(object o, EventArgs ea)
	{
		RepopulateProperties();
	}

	public void OkButtonClicked(object o, EventArgs ea)
	{
		control.Page.Validate();
		if (control.Page.IsValid)
		{
			int selectedIndex = page.PropertiesListBox.SelectedIndex;
			string text = ((selectedIndex == -1) ? "null" : ("['" + SPHttpUtility.EcmaScriptStringLiteralEncode(page.PropertiesListBox.SelectedItem.Text) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(page.PropertiesListBox.SelectedItem.Value) + "']"));
			if (SPContext.Current.IsPopUI)
			{
				ScriptManager.RegisterStartupScript(control, GetType(), "__OKBUTTON__", "<script type=\"text/javascript\">\r\n                    window.frameElement.commonModalDialogClose(1, " + text + ");\r\n                    </script>", addScriptTags: false);
			}
			else
			{
				SPUtility.Redirect(formatUrlDelegate("listmanagedproperties.aspx"), (SPRedirectFlags)65, HttpContext.Current);
			}
		}
	}

	public void OnClickCancel(object sender, EventArgs e)
	{
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript(control, GetType(), "__CANCELBUTTON__", "<script type=\"text/javascript\">\r\n                    if(null!=window.frameElement) window.frameElement.cancelPopUp();\r\n                    </script>", addScriptTags: false);
		}
		else
		{
			SPUtility.Redirect(formatUrlDelegate("listmanagedproperties.aspx"), (SPRedirectFlags)65, HttpContext.Current);
		}
	}

	public void ValidateSelectedProperty(object o, ServerValidateEventArgs ea)
	{
		if (ea == null)
		{
			throw new ArgumentNullException("ea");
		}
		ea.IsValid = true;
		int selectedIndex = page.PropertiesListBox.SelectedIndex;
		if (selectedIndex != -1)
		{
			ManagedPropertyInfo managedProperty = page.SchemaMgr.GetManagedProperty(page.PropertiesListBox.SelectedItem.Value);
			if (managedProperty.MappingDisallowed || managedProperty.IsImplicit)
			{
				ea.IsValid = false;
				((BaseValidator)(object)page.SelectedPropertyValidator).ErrorMessage = SchemaUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Schema_Error_MappingDisallowed_FormatText, managedProperty.Name);
			}
		}
	}
}
