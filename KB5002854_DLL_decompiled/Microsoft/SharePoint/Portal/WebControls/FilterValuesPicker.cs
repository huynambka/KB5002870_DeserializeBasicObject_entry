using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class FilterValuesPicker<T, V> : WebControl, INamingContainer where T : new() where V : FilterValuesPickerUI<T>
{
	private TextBox selectionBox;

	private T context = new T();

	private HiddenField selectionHiddenField;

	private List<FilterValuePair> selectedItems;

	private bool autoPostBack;

	private string onValueChangedClientScript;

	public string OnValueChangedClientScript
	{
		get
		{
			return onValueChangedClientScript;
		}
		set
		{
			onValueChangedClientScript = value;
		}
	}

	public string UpdatePickerValuesScriptFunction => "UpdateSelectedValuesHelper_" + ClientID;

	public bool AutoPostBack
	{
		get
		{
			return autoPostBack;
		}
		set
		{
			autoPostBack = value;
		}
	}

	public ICollection<FilterValuePair> SelectedItems
	{
		get
		{
			if (selectedItems == null)
			{
				EnsureChildControls();
				string str = SPHttpUtility.UrlKeyValueDecode(selectionHiddenField.Value);
				FilterValuePair[] array = FilterValues.StringToPairs(str);
				if (array == null)
				{
					selectedItems = new List<FilterValuePair>();
				}
				else
				{
					selectedItems = new List<FilterValuePair>(array);
				}
			}
			return selectedItems;
		}
	}

	public T Configuration => context;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		TextBox textBox = new TextBox();
		textBox.ID = "SelectionBox";
		textBox.BorderColor = Color.Gray;
		textBox.BorderWidth = new Unit("1px", CultureInfo.InvariantCulture);
		textBox.ReadOnly = true;
		textBox.ToolTip = WCUtil.Text(LocStringId.FilterValuesPicker_Selections_MSSA);
		textBox.Style.Add(HtmlTextWriterStyle.BackgroundColor, "window");
		textBox.Style.Add(HtmlTextWriterStyle.Color, "windowtext");
		textBox.Style.Add(HtmlTextWriterStyle.Width, "100%");
		textBox.Style.Add(HtmlTextWriterStyle.Padding, "2px 0px");
		HiddenField hiddenField = new HiddenField();
		hiddenField.ID = "Selection";
		selectionBox = textBox;
		Controls.Add(selectionBox);
		selectionHiddenField = hiddenField;
		Controls.Add(selectionHiddenField);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (Width == Unit.Empty)
		{
			Width = Unit.Pixel(200);
		}
		selectionHiddenField.Value = SPHttpUtility.UrlKeyValueEncode(FilterValues.PairsToString(SelectedItems));
		T configuration = Configuration;
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
		xmlSerializer.Serialize(xmlWriter, configuration);
		string text = (autoPostBack ? Page.ClientScript.GetPostBackEventReference(this, null) : (string.IsNullOrEmpty(OnValueChangedClientScript) ? string.Empty : OnValueChangedClientScript));
		string text2 = "\r\nfunction LaunchPickerDialog_" + ClientID + "()\r\n{\r\n    LaunchPickerDialogHelper(PickerDialogCallback_" + ClientID + ",'" + selectionHiddenField.ClientID + "','" + SPHttpUtility.UrlKeyValueEncode(stringWriter.ToString()) + "','" + SPHttpUtility.UrlKeyValueEncode(typeof(V).AssemblyQualifiedName) + "')\r\n}\r\n\r\nfunction PickerDialogCallback_" + ClientID + "(rv)\r\n{\r\n    if(PickerDialogCallbackHelper(rv,'" + selectionHiddenField.ClientID + "','" + selectionBox.ClientID + "'))\r\n    {\r\n        " + text + "\r\n    }\r\n}\r\n\r\nfunction " + UpdatePickerValuesScriptFunction + "(values)\r\n{\r\n    UpdateSelectedValuesHelper(values, '" + selectionHiddenField.ClientID + "','" + selectionBox.ClientID + "');\r\n}\r\n";
		ScriptLink.Register(Page, "ows.js", SPUtility.ContextCompatibilityLevel < 15);
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "DialogScripts" + ClientID, text2);
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "RefreshPickerSelection" + ClientID, "RefreshPickerSelection('" + selectionHiddenField.ClientID + "','" + selectionBox.ClientID + "');");
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, "FilterDialogHelperScripts"))
		{
			UriBuilder uriBuilder = new UriBuilder(SPContext.Current.Web.Url + "/" + SPUtility.ContextLayoutsFolder + "/FilterValuesPickerDialog.aspx");
			string text3 = uriBuilder.Uri.ToString();
			string text4 = "resizable: yes; status: no; scroll: no; help: no; center: yes; dialogWidth: 475px; dialogHeight: 550px;";
			string text5 = "\r\nfunction LaunchPickerDialogHelper(callbackId, hiddenFieldId, selectedValues, uiType)\r\n{\r\n    var hf = document.getElementById(hiddenFieldId);\r\n    var sDialogUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "?PickerUIType='+uiType;\r\n    var sFeatures  = '" + text4 + "';\r\n\r\n    var args = new Array(2);\r\n    args[0] = selectedValues;\r\n    args[1] = hf.value;\r\n\r\n    commonShowModalDialog(sDialogUrl,sFeatures,callbackId,args);\r\n}\r\n\r\nfunction PickerDialogCallbackHelper(rv, hiddenFieldId, textboxId)\r\n{\r\n    var changed = false;\r\n    if(rv != null)\r\n    {\r\n        var hf  = document.getElementById(hiddenFieldId);\r\n        changed = hf.value!=rv;\r\n        UpdateSelectedValuesHelper(rv, hiddenFieldId, textboxId);\r\n    }\r\n    return changed;\r\n}\r\n\r\nfunction UpdateSelectedValuesHelper(values, hiddenFieldId, textboxId)\r\n{\r\n    var hf = document.getElementById(hiddenFieldId);\r\n    if(hf!=null)\r\n    {\r\n        hf.value = values;\r\n        RefreshPickerSelection(hiddenFieldId, textboxId);\r\n    }    \r\n}\r\n\r\nfunction RefreshPickerSelection(hiddenFieldId, textboxId)\r\n{\r\n    var hf      = document.getElementById(hiddenFieldId);\r\n    var textbox = document.getElementById(textboxId);\r\n\r\n    if(hf!=null && textbox!=null)\r\n    {\r\n        var vals = unescapeProperly(hf.value).split('&');\r\n        var text = '';\r\n        var i    = 0;\r\n        var sep  = false;\r\n\r\n        for(i=0; vals!=null && i<vals.length; i++)\r\n        {\r\n            var valParts = vals[i].split('=');\r\n            if(valParts!=null)\r\n            {\r\n                if(sep) text += '; ';\r\n                else sep = true;\r\n\r\n                var value = valParts[0];\r\n                if(valParts.length==2 && valParts[1]!=null && valParts[1]!='')\r\n                    value = valParts[1];\r\n\r\n                if(value == '" + FilterValues.EmptyValue + "')\r\n                {\r\n                    value = '" + WCUtil.EcmaText(LocStringId.Filters_EmptyValueLabel) + "';\r\n                }\r\n                else\r\n                {\r\n                    value = unescapeProperly(value);\r\n                }\r\n\r\n                text += value;\r\n            }\r\n        }\r\n\r\n        textbox.value = text;\r\n    }\r\n}\r\n";
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(Page), "FilterDialogHelperScripts", text5);
			SPPageContentManager.RegisterHiddenField(Page, "__spPickerHasReturnValue", "");
			SPPageContentManager.RegisterHiddenField(Page, "__spPickerReturnValueHolder", "");
		}
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderContents(HtmlTextWriter writer)
	{
		EnsureChildControls();
		writer.Write("<table cellpadding=\"0\" cellspacing=\"0\" style=\"width:");
		writer.Write(Width.ToString());
		writer.Write("\"><tr valign=\"top\"><td style=\"width:100%;\">");
		selectionBox.RenderControl(writer);
		writer.Write("</td><td valign=\"middle\" style=\"padding-left:5px;\">");
		if (Enabled)
		{
			string value = string.Format(CultureInfo.InvariantCulture, "<a href=\"#\" id=\"{0}_BrowseButton\" title=\"{1}\" onclick=\"LaunchPickerDialog_{0}(); return false;\"><img class=\"ms-button\" alt=\"{1}\" src=\"/" + SPUtility.ContextLayoutsFolder + "/images/filterbrowse.gif\" border=\"0\"/></a>", new object[2]
			{
				ClientID,
				WCUtil.Text(LocStringId.ListValuePicker_BrowseButtonText)
			});
			writer.Write(value);
		}
		else
		{
			writer.Write("<img style=\"filter:progid:DXImageTransform.Microsoft.Alpha(Opacity=50), progid:DXImageTransform.Microsoft.BasicImage(grayscale=1)\" alt=\"\" src=\"/" + SPUtility.ContextLayoutsFolder + "/images/filterbrowse.gif\" border=\"0\"/>");
		}
		writer.Write("</td></tr></table>");
		selectionHiddenField.RenderControl(writer);
	}
}
