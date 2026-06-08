using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CustomFilterControl : Table
{
	internal const string sNON_BREAKING_SPACE = "&nbsp;";

	internal const string sNON_BREAKING_SPACE_X2 = "&nbsp;&nbsp;";

	internal const string sNON_BREAKING_SPACE_X3 = "&nbsp;&nbsp;&nbsp;";

	private CustomFilterDataViewStruct _FieldListStruct;

	private CustomFilterDataViewStruct _OperatorsStruct;

	private CustomFilterDataViewStruct _ConditionsStruct;

	private bool? _reverseTestAndValueFields;

	public CustomFilterDataViewStruct FieldListStruct
	{
		get
		{
			return _FieldListStruct;
		}
		set
		{
			_FieldListStruct = value;
		}
	}

	public CustomFilterDataViewStruct OperatorsStruct
	{
		get
		{
			return _OperatorsStruct;
		}
		set
		{
			_OperatorsStruct = value;
		}
	}

	public CustomFilterDataViewStruct ConditionsStruct
	{
		get
		{
			return _ConditionsStruct;
		}
		set
		{
			_ConditionsStruct = value;
		}
	}

	public bool ReverseTestAndValueFields
	{
		get
		{
			if (!_reverseTestAndValueFields.HasValue)
			{
				string localizedString = PJUtility.GetLocalizedString("SHARED_FILTER_CLAUSE_ORDERING");
				if (localizedString == "1")
				{
					_reverseTestAndValueFields = true;
				}
				else
				{
					_reverseTestAndValueFields = false;
				}
			}
			return _reverseTestAndValueFields.Value;
		}
	}

	public CustomFilterControl()
	{
		ID = "idFilterTable";
		BorderWidth = 0;
		CellPadding = 1;
		CellSpacing = 1;
		base.Style.Add("visibility", "hidden");
	}

	protected override void OnLoad(EventArgs e)
	{
		BuildCustomFilterRows();
		DataBind();
		ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWALibraryPath("CustomFilterDlg.js"), false);
	}

	private void BuildCustomFilterRows()
	{
		TableHeaderRow tableHeaderRow = new TableHeaderRow();
		Controls.Add(tableHeaderRow);
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		TableHeaderCell tableHeaderCell2 = new TableHeaderCell();
		TableHeaderCell tableHeaderCell3 = new TableHeaderCell();
		TableHeaderCell tableHeaderCell4 = new TableHeaderCell();
		TableHeaderCell tableHeaderCell5 = new TableHeaderCell();
		TableHeaderCell tableHeaderCell6 = new TableHeaderCell();
		TableHeaderCell tableHeaderCell7 = new TableHeaderCell();
		TableHeaderCell tableHeaderCell8 = new TableHeaderCell();
		TableHeaderCell tableHeaderCell9 = new TableHeaderCell();
		TableHeaderCell tableHeaderCell10 = new TableHeaderCell();
		TableHeaderCell tableHeaderCell11 = new TableHeaderCell();
		tableHeaderRow.Controls.Add(tableHeaderCell);
		tableHeaderRow.Controls.Add(tableHeaderCell2);
		tableHeaderRow.Controls.Add(tableHeaderCell3);
		tableHeaderRow.Controls.Add(tableHeaderCell4);
		if (!ReverseTestAndValueFields)
		{
			tableHeaderRow.Controls.Add(tableHeaderCell5);
		}
		else
		{
			tableHeaderRow.Controls.Add(tableHeaderCell7);
		}
		tableHeaderRow.Controls.Add(tableHeaderCell6);
		if (!ReverseTestAndValueFields)
		{
			tableHeaderRow.Controls.Add(tableHeaderCell7);
		}
		else
		{
			tableHeaderRow.Controls.Add(tableHeaderCell5);
		}
		tableHeaderRow.Controls.Add(tableHeaderCell8);
		tableHeaderRow.Controls.Add(tableHeaderCell9);
		tableHeaderRow.Controls.Add(tableHeaderCell10);
		tableHeaderRow.Controls.Add(tableHeaderCell11);
		tableHeaderCell2.Text = "&nbsp;";
		tableHeaderCell4.Text = "&nbsp;";
		tableHeaderCell6.Text = "&nbsp;";
		tableHeaderCell8.Text = "&nbsp;";
		tableHeaderCell10.Text = "&nbsp;";
		tableHeaderCell11.Text = "&nbsp;";
		tableHeaderCell.Text = PJUtility.GetLocalizedString("WEBCONTROLS_FILTERCONTROL_IS_VALID_TEXT");
		tableHeaderCell.Wrap = false;
		tableHeaderCell3.Text = PJUtility.GetLocalizedString("WEBCONTROLS_FILTERCONTROL_FIELD_NAME_TEXT");
		tableHeaderCell3.Wrap = false;
		tableHeaderCell5.Text = PJUtility.GetLocalizedString("WEBCONTROLS_FILTERCONTROL_TEST_TEXT");
		tableHeaderCell5.Wrap = false;
		tableHeaderCell7.Text = PJUtility.GetLocalizedString("WEBCONTROLS_FILTERCONTROL_VALUE_TEXT");
		tableHeaderCell7.Wrap = false;
		tableHeaderCell9.Text = PJUtility.GetLocalizedString("WEBCONTROLS_FILTERCONTROL_AND_OR_TEXT");
		tableHeaderCell9.Wrap = false;
		TableRow tableRow = new TableRow();
		Controls.Add(tableRow);
		tableRow.ID = "idFilterRow_0";
		TableCell tableCell = new TableCell();
		TableCell tableCell2 = new TableCell();
		TableCell tableCell3 = new TableCell();
		TableCell tableCell4 = new TableCell();
		TableCell tableCell5 = new TableCell();
		TableCell tableCell6 = new TableCell();
		TableCell tableCell7 = new TableCell();
		TableCell tableCell8 = new TableCell();
		TableCell tableCell9 = new TableCell();
		TableCell tableCell10 = new TableCell();
		TableCell tableCell11 = new TableCell();
		tableRow.Controls.Add(tableCell);
		tableRow.Controls.Add(tableCell2);
		tableRow.Controls.Add(tableCell3);
		tableRow.Controls.Add(tableCell4);
		if (!ReverseTestAndValueFields)
		{
			tableRow.Controls.Add(tableCell5);
		}
		else
		{
			tableRow.Controls.Add(tableCell7);
		}
		tableRow.Controls.Add(tableCell6);
		if (!ReverseTestAndValueFields)
		{
			tableRow.Controls.Add(tableCell7);
		}
		else
		{
			tableRow.Controls.Add(tableCell5);
		}
		tableRow.Controls.Add(tableCell8);
		tableRow.Controls.Add(tableCell9);
		tableRow.Controls.Add(tableCell10);
		tableRow.Controls.Add(tableCell11);
		tableCell.HorizontalAlign = HorizontalAlign.Center;
		tableCell.Style.Add("width", "10%");
		tableCell3.Style.Add("width", "29%");
		tableCell5.Style.Add("width", "29%");
		tableCell7.Style.Add("width", "29%");
		tableCell9.Style.Add("width", "13%");
		tableCell11.Style.Add("width", "10%");
		tableCell2.Text = "&nbsp;";
		tableCell4.Text = "&nbsp;";
		tableCell6.Text = "&nbsp;";
		tableCell8.Text = "&nbsp;";
		tableCell10.Text = "&nbsp;";
		HtmlImage htmlImage = new HtmlImage();
		tableCell.Controls.Add(htmlImage);
		htmlImage.ID = "idImgOK_0";
		htmlImage.Attributes.Add("isActive", "false");
		htmlImage.Alt = PJUtility.GetLocalizedString("WEBCONTROLS_FILTERCONTROL_IS_VALID_ALT_IMAGE_TEXT");
		htmlImage.Src = PJUtility.PWAImagePath("greencheck.gif");
		htmlImage.Style.Add("border-width", "0px;");
		htmlImage.Style.Add(HtmlTextWriterStyle.Display, "none");
		HtmlImage htmlImage2 = new HtmlImage();
		tableCell.Controls.Add(htmlImage2);
		htmlImage2.ID = "idImgError_0";
		htmlImage2.Attributes.Add("isActive", "false");
		htmlImage2.Alt = string.Empty;
		htmlImage2.Src = PJUtility.PWAImagePath("redx.gif");
		htmlImage2.Style.Add("border-width", "0px;");
		htmlImage2.Style.Add(HtmlTextWriterStyle.Display, "none");
		HtmlImage htmlImage3 = new HtmlImage();
		tableCell.Controls.Add(htmlImage3);
		htmlImage3.ID = "idImgNew_0";
		htmlImage3.Attributes.Add("isActive", "true");
		htmlImage3.Alt = PJUtility.GetLocalizedString("TOOLBAR_MENU_NEW_TEXT");
		htmlImage3.Src = PJUtility.FormatString("{0}", PJUtility.WSSLocalizedImagePath("new.gif"));
		htmlImage3.Style.Add("border-width", "0px;");
		htmlImage3.Style.Add(HtmlTextWriterStyle.Display, "");
		Label label = new Label();
		label.ID = "idHiddenLabel_0";
		label.Text = "";
		label.Style.Add("border", "0");
		label.Style.Add("clip", "rect(0 0 0 0)");
		label.Style.Add("height", "1px");
		label.Style.Add("margin", "-1px");
		label.Style.Add("overflow", "hidden");
		label.Style.Add("padding", "0");
		label.Style.Add("position", "absolute");
		label.Style.Add("width", "1px");
		label.Attributes.Add("aria-live", "polite");
		label.Attributes.Add("aria-relevant", "all");
		tableCell.Controls.Add(label);
		PWADropdown pWADropdown = new PWADropdown();
		pWADropdown.ItemBound += selFieldNames_ItemBound;
		tableCell3.Controls.Add(pWADropdown);
		pWADropdown.ID = "idSelFieldName_0";
		pWADropdown.Attributes.Add("onchange", "g_oCustomFilterDlg.SetRowDirty(this);");
		pWADropdown.Attributes.Add("onblur", "g_oCustomFilterDlg.ValidateAndNormalizeIfDirty(this);");
		pWADropdown.Style.Add("width", "100%");
		pWADropdown.ToolTip = PJUtility.GetLocalizedString("WEBCONTROLS_FILTERCONTROL_FIELD_NAME_TEXT");
		if (FieldListStruct.CustomFilterDataView != null)
		{
			pWADropdown.DataSource = FieldListStruct.CustomFilterDataView;
			pWADropdown.DataTextField = FieldListStruct.CustomFilterDataTextField;
			pWADropdown.DataValueField = FieldListStruct.CustomFilterDataValueField;
		}
		PWADropdown pWADropdown2 = new PWADropdown();
		pWADropdown2.ItemBound += selOperators_ItemBound;
		pWADropdown2.Style.Add("width", "100%");
		tableCell5.Controls.Add(pWADropdown2);
		pWADropdown2.ID = "idSelOperator_0";
		pWADropdown2.Attributes.Add("onchange", "g_oCustomFilterDlg.SetRowDirty(this);");
		pWADropdown2.Attributes.Add("onblur", "g_oCustomFilterDlg.ValidateAndNormalizeIfDirty(this);");
		pWADropdown2.Attributes.Add("title", PJUtility.GetLocalizedString("WEBCONTROLS_FILTERCONTROL_TEST_TEXT"));
		if (OperatorsStruct.CustomFilterDataView != null)
		{
			pWADropdown2.DataSource = OperatorsStruct.CustomFilterDataView;
			pWADropdown2.DataTextField = OperatorsStruct.CustomFilterDataTextField;
			pWADropdown2.DataValueField = OperatorsStruct.CustomFilterDataValueField;
		}
		HtmlInputText htmlInputText = new HtmlInputText();
		tableCell7.Controls.Add(htmlInputText);
		htmlInputText.ID = "idTxtText_0";
		htmlInputText.Value = string.Empty;
		htmlInputText.Style.Add("width", "100%");
		htmlInputText.Style.Add("padding-right", "0px");
		htmlInputText.Style.Add("padding-left", "0px");
		htmlInputText.Attributes.Add("onblur", "g_oCustomFilterDlg.ValidateAndNormalizeFilter(this);");
		htmlInputText.Attributes.Add("title", PJUtility.GetLocalizedString("WEBCONTROLS_FILTERCONTROL_VALUE_TEXT"));
		htmlInputText.MaxLength = 256;
		HtmlSelect htmlSelect = new HtmlSelect();
		htmlSelect.Style.Add("width", "100%");
		tableCell9.Controls.Add(htmlSelect);
		htmlSelect.ID = "idSelCondition_0";
		htmlSelect.Attributes.Add("onchange", "g_oCustomFilterDlg.AddRow(this);g_oCustomFilterDlg.SetRowDirty(this);");
		htmlSelect.Attributes.Add("onblur", "g_oCustomFilterDlg.ValidateAndNormalizeIfDirty(this);");
		htmlSelect.Attributes.Add("title", PJUtility.GetLocalizedString("WEBCONTROLS_FILTERCONTROL_AND_OR_TEXT"));
		HtmlButton htmlButton = new HtmlButton();
		tableCell11.Controls.Add(htmlButton);
		htmlButton.ID = "idBtnDelete_0";
		htmlButton.InnerText = PJUtility.GetLocalizedString("WEBPARTS_TASKPART_TOOLBAR_DELETE_TEXT");
		htmlButton.Attributes.Add("onclick", "g_oCustomFilterDlg.DeleteRow(this); return false;");
		htmlButton.Attributes.Add("type", "Button");
		if (ConditionsStruct.CustomFilterDataView != null)
		{
			htmlSelect.DataSource = ConditionsStruct.CustomFilterDataView;
			htmlSelect.DataTextField = ConditionsStruct.CustomFilterDataTextField;
			htmlSelect.DataValueField = ConditionsStruct.CustomFilterDataValueField;
		}
	}

	private void selOperators_ItemBound(PWADropdown sender, PWADropdownEventArgs args)
	{
		string propertyValue = DataBinder.GetPropertyValue(args.DataItem, "Text", null);
		args.Item.Attributes.Add("title", propertyValue);
	}

	private void selFieldNames_ItemBound(PWADropdown sender, PWADropdownEventArgs args)
	{
		string propertyValue = DataBinder.GetPropertyValue(args.DataItem, "WFIELD_TEXTCONV_TYPE", null);
		args.Item.Attributes.Add("TCType", propertyValue);
		string propertyValue2 = DataBinder.GetPropertyValue(args.DataItem, "WFIELD_IS_CUSTOM_FIELD", null);
		args.Item.Attributes.Add("CFEnum", propertyValue2);
		string propertyValue3 = DataBinder.GetPropertyValue(args.DataItem, "WFIELD_LOOKUP_TABLE_UID", null);
		args.Item.Attributes.Add("LTUID", propertyValue3);
		string propertyValue4 = DataBinder.GetPropertyValue(args.DataItem, "WFIELD_IS_MULTI_VALUE", null);
		args.Item.Attributes.Add("ISMULTIVALUE", string.IsNullOrEmpty(propertyValue4) ? "0" : propertyValue4);
		string propertyValue5 = DataBinder.GetPropertyValue(args.DataItem, "Text", null);
		args.Item.Attributes.Add("title", propertyValue5);
		string propertyValue6 = DataBinder.GetPropertyValue(args.DataItem, "Value", null);
		string value = "0";
		Guid guid;
		if (string.Compare(propertyValue6, "RES_NAMES", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(propertyValue6, "PROJ_PROP_KEYWORDS", StringComparison.OrdinalIgnoreCase) == 0)
		{
			value = "1";
		}
		else if (PSUtility.TryParseGuid(propertyValue6, out guid) && guid.Equals(ViewConstants.TaskPredecessors))
		{
			value = "1";
		}
		args.Item.Attributes.Add("IsIntrinsicMultiValue", value);
	}
}
