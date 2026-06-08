using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CatalogSourceFieldControl : UrlField
{
	private const int UrlDisplaySize = 100;

	protected Button browseButton;

	protected override string DefaultTemplateName => "CatalogSourceFieldControl";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (((FieldMetadata)this).Field != null && (int)((FormComponent)this).ControlMode != 1)
		{
			((UrlField)this).CreateChildControls();
			((FieldMetadata)this).DisplaySize = 100;
			browseButton = ((Control)(object)((TemplateBasedControl)this).TemplateContainer).FindControl("browseButton") as Button;
			if (browseButton == null)
			{
				throw new ArgumentException("Template did not have a browse button");
			}
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Search.Configuration.js", false, true);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Srch.Resources.resx", false, true);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((UrlField)this).OnPreRender(e);
		if (browseButton != null)
		{
			base.textBox.Style.Add(HtmlTextWriterStyle.Display, "none");
			string text = "function ShowCatalogSourcePickerOnBrowseClick(urlClientId, catalogClientId)\r\n                {\r\n                    var callback = function(result, resultValue)\r\n                    {\r\n                        if (resultValue != null)\r\n                        {\r\n                            var pickerData = resultValue.pickerState;\r\n                            var pickerDict = pickerData.PDQueryData;\r\n                            document.getElementById(urlClientId).value = pickerDict['CatalogItemValue'];\r\n                            document.getElementById(catalogClientId).value = pickerDict['CatalogValue'];\r\n                        }\r\n                    };\r\n                    var itemUrl = document.getElementById(urlClientId).value;\r\n                    var catalogUrl = document.getElementById(catalogClientId).value;\r\n                    Search.Configuration.CatalogItemPicker.launchCatalogPicker('Item_CatalogItemPicker', callback, catalogUrl, itemUrl);\r\n                    return false;\r\n                }";
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(CatalogSourceFieldControl), "launchPickerScript", text);
			browseButton.OnClientClick = "ShowCatalogSourcePickerOnBrowseClick('" + base.urlBox.ClientID + "', '" + base.textBox.ClientID + "');return false;";
		}
	}
}
