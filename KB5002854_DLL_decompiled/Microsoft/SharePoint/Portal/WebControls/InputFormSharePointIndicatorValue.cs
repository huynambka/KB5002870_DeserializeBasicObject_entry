using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormSharePointIndicatorValue : Control, IValidator
{
	private const int NumberOfPercentClauses = 5;

	private const int NumberOfDefaultPercentClauses = 2;

	private CustomValidator Validator;

	private CustomValidator listUrlValidator;

	private CustomValidator listViewValidator;

	private CustomValidator percentageValidator;

	private CustomValidator aggregationValidator;

	private Table listUrlTable;

	private Table viewTable;

	private Table valueCalculationTable;

	private AssetUrlSelector listUrlPicker;

	private DropDownList ViewDropDownList;

	private RadioButton listCountRadio;

	private RadioButton percentRadio;

	private RadioButton aggregationRadio;

	private LiteralControl percentTableDiv;

	private LiteralControl aggregationTableDiv;

	private Table[] percentTables;

	private DropDownList[] percentColumnDropDown;

	private DropDownList[] percentOptionDropDown;

	private TextBox[] percentValueTextBox;

	private RadioButton[] andRadioButton;

	private RadioButton[] orRadioButton;

	private TextBox hiddenColumnCount;

	private HyperLink showMoreColumnLink;

	private DropDownList aggregationOptionDropDown;

	private DropDownList aggregationColumnDropDown;

	private bool controlValid = true;

	private string percentQuery;

	private string aggregationQuery;

	private int numOfFilterColumn = -1;

	private string viewDropDownSelectedValue = string.Empty;

	private string viewDropDownSelectedText = string.Empty;

	public int NumberOfFilterColumn
	{
		get
		{
			if (numOfFilterColumn != -1)
			{
				return numOfFilterColumn;
			}
			string text = null;
			foreach (string key in Page.Request.Form.Keys)
			{
				if (key.EndsWith("FilterHiddenCount"))
				{
					text = key;
					break;
				}
			}
			if (text != null)
			{
				numOfFilterColumn = SPRequestParameterUtility.GetValue<int?>(Page.Request, text, (SPRequestParameterSource)1).Value;
			}
			if (numOfFilterColumn < 0)
			{
				return 2;
			}
			return numOfFilterColumn;
		}
		set
		{
			numOfFilterColumn = value;
		}
	}

	public bool ValidatorEnabled
	{
		get
		{
			if (ViewState["ValidatorEnabled"] == null)
			{
				ViewState["ValidatorEnabled"] = true;
				return true;
			}
			return (bool)ViewState["ValidatorEnabled"];
		}
		set
		{
			ViewState["ValidatorEnabled"] = value;
		}
	}

	public string ErrorMessage
	{
		get
		{
			return Validator.ErrorMessage;
		}
		set
		{
			Validator.ErrorMessage = value;
		}
	}

	public bool IsValid
	{
		get
		{
			if (ValidatorEnabled)
			{
				return controlValid;
			}
			return true;
		}
		set
		{
			controlValid = value;
		}
	}

	public string ValueChoice
	{
		get
		{
			if (listCountRadio.Checked)
			{
				return "ValueRadios_NumberOfItems";
			}
			if (percentRadio.Checked)
			{
				return "ValueRadios_Percentage";
			}
			return "ValueRadios_Aggregation";
		}
		set
		{
			if (value == "ValueRadios_NumberOfItems")
			{
				listCountRadio.Checked = true;
				percentRadio.Checked = false;
				aggregationRadio.Checked = false;
			}
			else if (value == "ValueRadios_Percentage")
			{
				listCountRadio.Checked = false;
				percentRadio.Checked = true;
				aggregationRadio.Checked = false;
			}
			else
			{
				listCountRadio.Checked = false;
				percentRadio.Checked = false;
				aggregationRadio.Checked = true;
			}
		}
	}

	public string ListUrl
	{
		get
		{
			EnsureChildControls();
			return listUrlPicker.AssetUrl;
		}
		set
		{
			EnsureChildControls();
			listUrlPicker.AssetUrl = value;
		}
	}

	public string ListView
	{
		get
		{
			return ViewDropDownList.SelectedValue;
		}
		set
		{
			viewDropDownSelectedValue = value;
		}
	}

	public string ListViewName
	{
		get
		{
			if (ViewDropDownList.SelectedItem != null)
			{
				return ViewDropDownList.SelectedItem.Text;
			}
			return string.Empty;
		}
		set
		{
			viewDropDownSelectedText = value;
		}
	}

	public InputFormSharePointIndicatorValue()
	{
		Validator = new CustomValidator();
		Validator.EnableClientScript = false;
		Validator.Display = ValidatorDisplay.Dynamic;
		listUrlValidator = new CustomValidator();
		listUrlValidator.EnableClientScript = false;
	}

	public void Validate()
	{
		if (ValidatorEnabled)
		{
			controlValid = true;
			if (percentRadio.Checked)
			{
				if (percentColumnDropDown[0].SelectedValue == "SelectColumn" || string.IsNullOrEmpty(percentValueTextBox[0].Text))
				{
					ErrorMessage = StringResourceManager.GetString((LocStringId)2470);
					controlValid = false;
					percentColumnDropDown[0].Focus();
				}
				else
				{
					checkPercentQueryOptions();
				}
			}
			else if (aggregationRadio.Checked && aggregationColumnDropDown.SelectedValue == "SelectColumn")
			{
				ErrorMessage = StringResourceManager.GetString((LocStringId)2470);
				controlValid = false;
				aggregationColumnDropDown.Focus();
			}
		}
		else
		{
			controlValid = true;
		}
	}

	public void PopulatePercentDropDown(string query)
	{
		percentQuery = query;
	}

	public void PopulateAggregationDropDown(string query)
	{
		aggregationQuery = query;
	}

	public string GetClause()
	{
		string empty = string.Empty;
		string[] array = new string[5];
		checked
		{
			for (int i = 0; i < 5 && !(percentColumnDropDown[i].SelectedValue == "SelectColumn"); i++)
			{
				array[i] = KPIHelper.BuildOneItem(percentColumnDropDown[i].SelectedValue, percentValueTextBox[i].Text, percentOptionDropDown[i].SelectedValue);
			}
			if (string.IsNullOrEmpty(array[0]))
			{
				return string.Empty;
			}
			empty = array[0];
			for (int j = 0; j < 4 && !string.IsNullOrEmpty(array[j + 1]); j++)
			{
				string andOr = "And";
				if (orRadioButton[j].Checked)
				{
					andOr = "Or";
				}
				empty = KPIHelper.CombineItems(empty, array[j + 1], andOr);
			}
			return empty;
		}
	}

	public string GetAggregation()
	{
		if (aggregationColumnDropDown.SelectedValue == "SelectColumn")
		{
			return string.Empty;
		}
		return aggregationOptionDropDown.SelectedValue + ";" + aggregationColumnDropDown.SelectedValue;
	}

	protected override void OnInit(EventArgs e)
	{
		Page.Validators.Add(this);
		Page.Validators.Add(listUrlValidator);
		SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), "KPIControl", GetCommonScriptBlock());
		EnsureChildControls();
		base.OnInit(e);
	}

	protected override void CreateChildControls()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		listUrlTable = new Table();
		listUrlTable.CssClass = "ms-authoringcontrols";
		listUrlTable.Attributes.Add("width", "100%");
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = 3;
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2298)));
		tableCell.Controls.Add(new LiteralControl("<span class=\"required\"> *</span>"));
		tableRow.Cells.Add(tableCell);
		listUrlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.ColumnSpan = 3;
		listUrlPicker = new AssetUrlSelector();
		listUrlPicker.ButtonType = ButtonType.Image;
		listUrlPicker.AutoPostBack = true;
		((Control)(object)listUrlPicker).ID = "ListUrlTextBox";
		((WebControl)(object)listUrlPicker).CssClass = "ms-authoringcontrols";
		((WebControl)(object)listUrlPicker).Width = new Unit(250.0, UnitType.Pixel);
		listUrlPicker.DefaultOpenLocationUrl = SPContext.Current.Web.ServerRelativeUrl;
		listUrlPicker.DefaultToLastUsedLocation = false;
		listUrlPicker.AssetUrlChanged += AssetUrlPicker_UrlChanged;
		tableCell.Controls.Add((Control)(object)listUrlPicker);
		tableRow.Cells.Add(tableCell);
		listUrlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.ColumnSpan = 2;
		listUrlValidator.Display = ValidatorDisplay.Dynamic;
		listUrlValidator.ServerValidate += ListUrlValidator_ServerValidate;
		tableCell.Controls.Add(listUrlValidator);
		tableRow.Cells.Add(tableCell);
		listUrlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.ColumnSpan = 2;
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2299)));
		tableRow.Cells.Add(tableCell);
		listUrlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableRow.Cells.Add(KPIHelper.CreateIndentCell(1));
		tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2300)));
		tableRow.Cells.Add(tableCell);
		listUrlTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.HorizontalAlign = HorizontalAlign.Center;
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2302)));
		tableRow.Cells.Add(tableCell);
		tableCell = new TableCell();
		Label label = new Label();
		label.Attributes.Add("dir", "ltr");
		label.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2301));
		tableCell.Controls.Add(label);
		tableRow.Cells.Add(tableCell);
		listUrlTable.Rows.Add(tableRow);
		viewTable = new Table();
		viewTable.CssClass = "ms-authoringcontrols";
		viewTable.Attributes.Add("width", "100%");
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2303)));
		tableCell.Controls.Add(new LiteralControl("<span class=\"required\"> *</span>"));
		tableRow.Cells.Add(tableCell);
		viewTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		ViewDropDownList = new DropDownList();
		ViewDropDownList.CssClass = "ms-long";
		ViewDropDownList.ID = "ViewDropDownList";
		ViewDropDownList.ToolTip = StringResourceManager.GetString((LocStringId)2303);
		ViewDropDownList.Enabled = false;
		ViewDropDownList.SelectedIndexChanged += ViewDropDownList_SelectedIndexChanged;
		ViewDropDownList.AutoPostBack = true;
		tableCell.Controls.Add(ViewDropDownList);
		tableRow.Cells.Add(tableCell);
		viewTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.ColumnSpan = 2;
		listViewValidator = new CustomValidator();
		listViewValidator.Display = ValidatorDisplay.Dynamic;
		listViewValidator.EnableClientScript = false;
		tableCell.Controls.Add(listViewValidator);
		tableRow.Cells.Add(tableCell);
		viewTable.Rows.Add(tableRow);
		valueCalculationTable = new Table();
		valueCalculationTable.CssClass = "ms-authoringcontrols";
		valueCalculationTable.Attributes.Add("width", "100%");
		tableRow = new TableRow();
		tableCell = new TableCell();
		tableCell.ColumnSpan = 2;
		tableCell.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2304)));
		tableCell.Controls.Add(new LiteralControl("<span class=\"required\"> *</span>"));
		tableRow.Cells.Add(tableCell);
		valueCalculationTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		listCountRadio = new RadioButton();
		listCountRadio.GroupName = "ValueRadios";
		listCountRadio.ID = "ValueRadios_NumberOfItems";
		listCountRadio.Checked = true;
		listCountRadio.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2326));
		listCountRadio.CssClass = "ms-authoringcontrols";
		listCountRadio.Attributes.Add("onclick", "setArrayOfItems(ValuePercentageArray,true);setArrayOfItems(ValueAggregationArray,true);");
		tableCell.Controls.Add(listCountRadio);
		tableCell.ColumnSpan = 2;
		tableRow.Cells.Add(tableCell);
		valueCalculationTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		percentRadio = new RadioButton();
		percentRadio.GroupName = "ValueRadios";
		percentRadio.ID = "ValueRadios_Percentage";
		percentRadio.Checked = false;
		percentRadio.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2327));
		percentRadio.CssClass = "ms-authoringcontrols";
		percentRadio.Attributes.Add("onclick", "setArrayOfItems(ValuePercentageArray,false);setArrayOfItems(ValueAggregationArray,true);");
		tableCell.Controls.Add(percentRadio);
		tableCell.ColumnSpan = 2;
		tableRow.Cells.Add(tableCell);
		valueCalculationTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableCell = new TableCell();
		hiddenColumnCount = new TextBox();
		hiddenColumnCount.Text = "-1";
		hiddenColumnCount.Style.Add("display", "none");
		hiddenColumnCount.ID = "FilterHiddenCount";
		tableCell.Controls.Add(hiddenColumnCount);
		tableRow.Cells.Add(tableCell);
		valueCalculationTable.Rows.Add(tableRow);
		tableRow = new TableRow();
		tableRow.Cells.Add(KPIHelper.CreateIndentCell(1));
		tableCell = new TableCell();
		tableCell.Attributes.Add("width", "100%");
		tableRow.Attributes.Add("width", "100%");
		Table table = new Table();
		table.CssClass = "ms-authoringcontrols";
		percentTableDiv = new LiteralControl("<div id='PercentTableDiv' disabled>");
		tableCell.Controls.Add(percentTableDiv);
		tableCell.Controls.Add(table);
		tableCell.Controls.Add(new LiteralControl("</div>"));
		tableRow.Cells.Add(tableCell);
		valueCalculationTable.Rows.Add(tableRow);
		percentTables = new Table[5];
		percentColumnDropDown = new DropDownList[5];
		percentOptionDropDown = new DropDownList[5];
		percentValueTextBox = new TextBox[5];
		andRadioButton = new RadioButton[4];
		orRadioButton = new RadioButton[4];
		checked
		{
			for (int i = 0; i < 5; i++)
			{
				TableRow tableRow2 = new TableRow();
				TableCell tableCell2 = new TableCell();
				percentTables[i] = new Table();
				percentTables[i].CellPadding = 0;
				percentTables[i].CellSpacing = 0;
				percentTables[i].CssClass = "ms-authoringcontrols";
				percentTables[i].Attributes.Add("width", "100%");
				percentTables[i].ID = "FilterBlock_" + i;
				if (i >= NumberOfFilterColumn)
				{
					percentTables[i].Style.Add("display", "none");
				}
				TableRow tableRow3;
				TableCell tableCell3;
				if (i != 0)
				{
					tableRow3 = new TableRow();
					tableRow3.Attributes.Add("width", "100%");
					tableCell3 = new TableCell();
					tableCell3.Attributes.Add("width", "100%");
					andRadioButton[i - 1] = new RadioButton();
					andRadioButton[i - 1].GroupName = "FilterAndOrGroup_" + i;
					andRadioButton[i - 1].ID = "And_" + i;
					andRadioButton[i - 1].Checked = false;
					andRadioButton[i - 1].Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2315));
					orRadioButton[i - 1] = new RadioButton();
					orRadioButton[i - 1].GroupName = "FilterAndOrGroup_" + i;
					orRadioButton[i - 1].ID = "Or_" + i;
					orRadioButton[i - 1].Checked = true;
					orRadioButton[i - 1].Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2316));
					tableCell3.Controls.Add(andRadioButton[i - 1]);
					tableCell3.Controls.Add(orRadioButton[i - 1]);
					tableRow3.Cells.Add(tableCell3);
					percentTables[i].Rows.Add(tableRow3);
				}
				tableRow3 = new TableRow();
				tableRow3.Attributes.Add("width", "100%");
				tableCell3 = new TableCell();
				tableCell3.Attributes.Add("width", "100%");
				percentColumnDropDown[i] = new DropDownList();
				percentColumnDropDown[i].ID = "ValuePercentageColumnDropDown_" + i.ToString(CultureInfo.InvariantCulture);
				percentColumnDropDown[i].Attributes.Add("width", "100%");
				percentColumnDropDown[i].CssClass = "ms-long";
				percentColumnDropDown[i].Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2314), "SelectColumn"));
				percentColumnDropDown[i].ToolTip = StringResourceManager.GetString((LocStringId)2314);
				tableCell3.Controls.Add(percentColumnDropDown[i]);
				tableRow3.Cells.Add(tableCell3);
				percentTables[i].Rows.Add(tableRow3);
				tableRow3 = new TableRow();
				tableRow3.Attributes.Add("width", "100%");
				tableCell3 = new TableCell();
				tableCell3.Attributes.Add("width", "100%");
				percentOptionDropDown[i] = KPIHelper.CreateFilterOption();
				percentOptionDropDown[i].ID = "ValuePercentageOptionDropDown_" + i.ToString(CultureInfo.InvariantCulture);
				percentOptionDropDown[i].ToolTip = StringResourceManager.GetString((LocStringId)6139);
				tableCell3.Controls.Add(percentOptionDropDown[i]);
				tableRow3.Cells.Add(tableCell3);
				percentTables[i].Rows.Add(tableRow3);
				tableRow3 = new TableRow();
				tableRow3.Attributes.Add("width", "100%");
				tableCell3 = new TableCell();
				tableCell3.Attributes.Add("width", "100%");
				percentValueTextBox[i] = new TextBox();
				percentValueTextBox[i].ID = "ValuePercentageValueTextBox_" + i.ToString(CultureInfo.InvariantCulture);
				percentValueTextBox[i].Attributes.Add("width", "100%");
				percentValueTextBox[i].CssClass = "ms-long";
				percentValueTextBox[i].ToolTip = StringResourceManager.GetString((LocStringId)5981);
				tableCell3.Controls.Add(percentValueTextBox[i]);
				tableRow3.Cells.Add(tableCell3);
				percentTables[i].Rows.Add(tableRow3);
				tableCell2.Controls.Add(percentTables[i]);
				tableRow2.Cells.Add(tableCell2);
				table.Rows.Add(tableRow2);
				percentTables[i].ID = "FilterBlock_" + i;
			}
			tableRow = new TableRow();
			tableCell = new TableCell();
			tableCell.HorizontalAlign = HorizontalAlign.Right;
			tableCell.ColumnSpan = 2;
			tableCell.CssClass = "ms-authoringcontrols";
			showMoreColumnLink = new HyperLink();
			showMoreColumnLink.ID = "FilterShowMoreColumn";
			showMoreColumnLink.NavigateUrl = "javascript:ShowOneMoreColumnBlock()";
			showMoreColumnLink.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2325));
			tableCell.Controls.Add(showMoreColumnLink);
			tableRow.Cells.Add(tableCell);
			table.Rows.Add(tableRow);
			tableRow = new TableRow();
			tableCell = new TableCell();
			tableCell.ColumnSpan = 2;
			percentageValidator = new CustomValidator();
			percentageValidator.Display = ValidatorDisplay.Dynamic;
			percentageValidator.EnableClientScript = false;
			tableCell.Controls.Add(percentageValidator);
			tableRow.Cells.Add(tableCell);
			valueCalculationTable.Rows.Add(tableRow);
			tableRow = new TableRow();
			tableCell = new TableCell();
			aggregationRadio = new RadioButton();
			aggregationRadio.GroupName = "ValueRadios";
			aggregationRadio.ID = "ValueRadios_Aggregation";
			aggregationRadio.Checked = false;
			aggregationRadio.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2328));
			aggregationRadio.CssClass = "ms-authoringcontrols";
			aggregationRadio.Attributes.Add("onclick", "setArrayOfItems(ValuePercentageArray,true);setArrayOfItems(ValueAggregationArray,false);");
			tableCell.Controls.Add(aggregationRadio);
			tableCell.ColumnSpan = 2;
			tableRow.Cells.Add(tableCell);
			valueCalculationTable.Rows.Add(tableRow);
			tableRow = new TableRow();
			tableRow.Cells.Add(KPIHelper.CreateIndentCell(1));
			tableCell = new TableCell();
			tableCell.ColumnSpan = 2;
			Table table2 = new Table();
			table2.CssClass = "ms-authoringcontrols";
			aggregationTableDiv = new LiteralControl("<div id='AggregationTableDiv' disabled>");
			tableCell.Controls.Add(aggregationTableDiv);
			tableCell.Controls.Add(table2);
			tableCell.Controls.Add(new LiteralControl("</div>"));
			tableRow.Cells.Add(tableCell);
			valueCalculationTable.Rows.Add(tableRow);
			TableRow tableRow4 = new TableRow();
			TableCell tableCell4 = new TableCell();
			aggregationOptionDropDown = new DropDownList();
			aggregationOptionDropDown.ID = "ValueAggregationOptionDropDown";
			aggregationOptionDropDown.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2330), "Total"));
			aggregationOptionDropDown.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2331), "Average"));
			aggregationOptionDropDown.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2332), "Maximum"));
			aggregationOptionDropDown.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2333), "Minimun"));
			aggregationOptionDropDown.ToolTip = StringResourceManager.GetString((LocStringId)2328);
			tableCell4.Controls.Add(aggregationOptionDropDown);
			tableRow4.Cells.Add(tableCell4);
			table2.Rows.Add(tableRow4);
			tableRow4 = new TableRow();
			tableCell4 = new TableCell();
			tableCell4.Controls.Add(new LiteralControl(StringResourceManager.GetString((LocStringId)2329)));
			tableRow4.Cells.Add(tableCell4);
			table2.Rows.Add(tableRow4);
			tableRow4 = new TableRow();
			tableCell4 = new TableCell();
			aggregationColumnDropDown = new DropDownList();
			aggregationColumnDropDown.ID = "ValueAggregationColumnDropDown";
			aggregationColumnDropDown.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2314), "SelectColumn"));
			aggregationColumnDropDown.CssClass = "ms-long";
			aggregationColumnDropDown.ToolTip = StringResourceManager.GetString((LocStringId)2314);
			tableCell4.Controls.Add(aggregationColumnDropDown);
			tableRow4.Cells.Add(tableCell4);
			table2.Rows.Add(tableRow4);
			tableRow4 = new TableRow();
			tableCell4 = new TableCell();
			tableCell4.ColumnSpan = 2;
			aggregationValidator = new CustomValidator();
			aggregationValidator.Display = ValidatorDisplay.Dynamic;
			aggregationValidator.EnableClientScript = false;
			tableCell4.Controls.Add(aggregationValidator);
			tableRow4.Cells.Add(tableCell4);
			table2.Rows.Add(tableRow4);
			Controls.Add(new LiteralControl("\n<!-- SharePoint Specify Value control begins -->\n"));
			Controls.Add(new LiteralControl("<tr width=\"100%\"><td class=ms-formspacer></td><td width=\"100%\">"));
			Controls.Add(listUrlTable);
			Controls.Add(viewTable);
			Controls.Add(new LiteralControl("<br>"));
			Controls.Add(valueCalculationTable);
			Controls.Add(new LiteralControl("</td></tr>"));
			Controls.Add(new LiteralControl("\n<!-- SharePoint Specify Value control ends -->\n"));
			StringBuilder stringBuilder = new StringBuilder();
			for (int j = 0; j < 5; j++)
			{
				stringBuilder.Append("'").Append(percentColumnDropDown[j].ClientID).Append("'")
					.Append(",")
					.Append("'")
					.Append(percentOptionDropDown[j].ClientID)
					.Append("'")
					.Append(",")
					.Append("'")
					.Append(percentValueTextBox[j].ClientID)
					.Append("'")
					.Append(",");
			}
			stringBuilder.Append("'PercentTableDiv','").Append(showMoreColumnLink.ClientID).Append("'");
			SPPageContentManager.RegisterArrayDeclaration(Page, "ValuePercentageArray", stringBuilder.ToString());
			string empty = string.Empty;
			empty = empty + "'" + aggregationColumnDropDown.ClientID + "'";
			empty += ",";
			empty = empty + "'" + aggregationOptionDropDown.ClientID + "'";
			empty += ",";
			empty += "'AggregationTableDiv'";
			SPPageContentManager.RegisterArrayDeclaration(Page, "ValueAggregationArray", empty);
			base.CreateChildControls();
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_01c2: Expected O, but got Unknown
		EnsureChildControls();
		if (listCountRadio.Checked)
		{
			enablePercentControls(enabled: false);
			enableAggregationControls(enabled: false);
		}
		else if (percentRadio.Checked)
		{
			enablePercentControls(enabled: true);
			enableAggregationControls(enabled: false);
		}
		else if (aggregationRadio.Checked)
		{
			enablePercentControls(enabled: false);
			enableAggregationControls(enabled: true);
		}
		for (int i = 0; i < 4; i = checked(i + 1))
		{
			if (!andRadioButton[i].Checked && !orRadioButton[i].Checked)
			{
				orRadioButton[i].Checked = true;
			}
		}
		if (!string.IsNullOrEmpty(ListUrl) && (ListUrl != (string)ViewState["OldListUrl"] || (string)ViewState["OldViewGuid"] != viewDropDownSelectedValue) && IsValid)
		{
			SPFieldCollection allFields;
			SPViewCollection allViews;
			SPList list;
			try
			{
				KPIHelper.GetInfoFromListUrl(ListUrl, out allFields, out allViews, out list);
			}
			catch (UriFormatException ex)
			{
				ViewDropDownList.Items.Clear();
				ViewDropDownList.Enabled = false;
				ViewState["OldListUrl"] = string.Empty;
				ViewState["OldViewGuid"] = string.Empty;
				listUrlValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)2464);
				listUrlValidator.IsValid = false;
				((Control)(object)listUrlPicker).Focus();
				ULS.SendTraceTag(930115440u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "List Url: {0} is not valid.  Exception: {1}", ListUrl, ex.ToString());
				base.OnPreRender(e);
				return;
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				ViewDropDownList.Items.Clear();
				ViewDropDownList.Enabled = false;
				ViewState["OldListUrl"] = string.Empty;
				ViewState["OldViewGuid"] = string.Empty;
				listUrlValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)2464);
				listUrlValidator.IsValid = false;
				((Control)(object)listUrlPicker).Focus();
				ULS.SendTraceTag(930115441u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "List Url: {0} is not valid.  Exception: {1}", ListUrl, ((object)ex3).ToString());
				base.OnPreRender(e);
				return;
			}
			catch (FileNotFoundException ex4)
			{
				ViewDropDownList.Items.Clear();
				ViewDropDownList.Enabled = false;
				ViewState["OldListUrl"] = string.Empty;
				ViewState["OldViewGuid"] = string.Empty;
				listUrlValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)2464);
				listUrlValidator.IsValid = false;
				((Control)(object)listUrlPicker).Focus();
				ULS.SendTraceTag(909342261u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "List Url: {0} is not valid.  Exception: {1}", ListUrl, ex4.ToString());
				base.OnPreRender(e);
				return;
			}
			catch (ArgumentException ex5)
			{
				ViewDropDownList.Items.Clear();
				ViewDropDownList.Enabled = false;
				ViewState["OldListUrl"] = string.Empty;
				ViewState["OldViewGuid"] = string.Empty;
				listUrlValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)2464);
				listUrlValidator.IsValid = false;
				((Control)(object)listUrlPicker).Focus();
				ULS.SendTraceTag(962948145u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "List Url: {0} is not valid.  Exception: {1}", ListUrl, ex5.ToString());
				base.OnPreRender(e);
				return;
			}
			catch (UnauthorizedAccessException ex6)
			{
				ViewDropDownList.Items.Clear();
				ViewDropDownList.Enabled = false;
				ViewState["OldListUrl"] = string.Empty;
				ViewState["OldViewGuid"] = string.Empty;
				listUrlValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)2465);
				listUrlValidator.IsValid = false;
				((Control)(object)listUrlPicker).Focus();
				ULS.SendTraceTag(963130168u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "List Url: {0} is not valid.  Exception: {1}", ListUrl, ex6.ToString());
				base.OnPreRender(e);
				return;
			}
			ViewDropDownList.Enabled = true;
			KPIHelper.PopulateViewsDropDown(allViews, ViewDropDownList, viewDropDownSelectedValue, viewDropDownSelectedText, list);
			if (!string.IsNullOrEmpty(ViewDropDownList.SelectedValue))
			{
				PopulateColumnsDropDown(allFields, list, new Guid(ViewDropDownList.SelectedValue));
			}
			string text = ((ViewDropDownList.SelectedItem != null) ? ViewDropDownList.SelectedItem.Text : string.Empty);
			if (!string.IsNullOrEmpty(viewDropDownSelectedValue) && ViewDropDownList.SelectedValue != viewDropDownSelectedValue && text != viewDropDownSelectedText)
			{
				listViewValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)2467);
				listViewValidator.IsValid = false;
				ViewState["OldViewGuid"] = string.Empty;
			}
			if (!string.IsNullOrEmpty(percentQuery))
			{
				PopulatePercentInfo();
			}
			if (!string.IsNullOrEmpty(aggregationQuery))
			{
				PopulateAggregationInfo();
			}
			ViewState["OldListUrl"] = ListUrl;
			ViewState["OldViewGuid"] = viewDropDownSelectedValue;
		}
		SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), "spkpipercentclauseControl", getFilterScript());
		base.OnPreRender(e);
	}

	protected void AssetUrlPicker_UrlChanged(object objSender, EventArgs ea)
	{
		InputFormTextBox inputFormTextBox = (InputFormTextBox)Page.FindControl("TextBoxAdditionalInformationLink");
		if (inputFormTextBox != null && KPIHelper.IsListUrlValid(listUrlPicker.AssetUrl) && !KPIHelper.IsVirtualList(listUrlPicker.AssetUrl) && (string.IsNullOrEmpty(inputFormTextBox.Text) || inputFormTextBox.Text == (string)ViewState["OldListUrl"]))
		{
			inputFormTextBox.Text = listUrlPicker.AssetUrl;
		}
	}

	protected void ViewDropDownList_SelectedIndexChanged(object objSender, EventArgs ea)
	{
		viewDropDownSelectedValue = ((DropDownList)objSender).SelectedValue;
	}

	protected void ListUrlValidator_ServerValidate(object source, ServerValidateEventArgs args)
	{
		if (string.IsNullOrEmpty(ListUrl))
		{
			listUrlValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)2463);
			args.IsValid = false;
			((Control)(object)listUrlPicker).Focus();
			ViewDropDownList.Items.Clear();
			ViewDropDownList.Enabled = false;
		}
		else if (!KPIHelper.IsListUrlValid(ListUrl))
		{
			listUrlValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)2464);
			listUrlValidator.IsValid = false;
			args.IsValid = false;
			((Control)(object)listUrlPicker).Focus();
			ViewDropDownList.Items.Clear();
			ViewDropDownList.Enabled = false;
		}
		else if (KPIHelper.IsVirtualList(ListUrl))
		{
			listUrlValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)2466);
			listUrlValidator.IsValid = false;
			args.IsValid = false;
			((Control)(object)listUrlPicker).Focus();
			ViewDropDownList.Items.Clear();
			ViewDropDownList.Enabled = false;
		}
		else
		{
			args.IsValid = true;
		}
	}

	private void PopulatePercentInfo()
	{
		KPIHelper.ParseQuery(percentQuery, out var queryAndOr, out var queryField, out var queryOperator, out var queryValue);
		int num = Math.Min(Math.Min(queryField.Count, 5), Math.Min(queryOperator.Count, queryValue.Count));
		Hashtable dropDownHashTable = KPIHelper.GetDropDownHashTable(percentColumnDropDown[0]);
		for (int i = 0; i < num && queryField[i] != null && queryOperator[i] != null && queryValue[i] != null; i = checked(i + 1))
		{
			if (dropDownHashTable[(string)queryField[i]] == null)
			{
				percentageValidator.IsValid = false;
				percentageValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)2469);
				break;
			}
			percentColumnDropDown[i].SelectedIndex = (int)dropDownHashTable[(string)queryField[i]];
			percentOptionDropDown[i].SelectedIndex = KPIHelper.OptionDropDownIndex((string)queryOperator[i]);
			percentValueTextBox[i].Text = (string)queryValue[i];
			if (queryAndOr.Count != 0)
			{
				if ((string)queryAndOr.Pop() == "And")
				{
					andRadioButton[i].Checked = true;
					orRadioButton[i].Checked = false;
				}
				else
				{
					andRadioButton[i].Checked = false;
					orRadioButton[i].Checked = true;
				}
			}
			NumberOfFilterColumn = num;
			percentTables[i].Style.Remove("display");
			percentTables[i].Style.Add("display", "inline");
		}
	}

	private void PopulateAggregationInfo()
	{
		int num = aggregationQuery.IndexOf(";");
		if (num >= 0)
		{
			string selectedValue = aggregationQuery.Substring(0, num);
			string text = aggregationQuery.Substring(checked(num + 1));
			if (aggregationColumnDropDown.Items.FindByValue(text) == null)
			{
				aggregationValidator.IsValid = false;
				aggregationColumnDropDown.Focus();
				aggregationValidator.ErrorMessage = StringResourceManager.GetString((LocStringId)2468);
			}
			else
			{
				aggregationOptionDropDown.SelectedValue = selectedValue;
				aggregationColumnDropDown.SelectedValue = text;
			}
		}
	}

	private void PopulateColumnsDropDown(SPFieldCollection fields, SPList list, Guid viewID)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Invalid comparison between Unknown and I4
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Invalid comparison between Unknown and I4
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Invalid comparison between Unknown and I4
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Invalid comparison between Unknown and I4
		SPView val = list.Views[viewID];
		SPViewFieldCollection viewFields = val.ViewFields;
		for (int i = 0; i < 5; i = checked(i + 1))
		{
			percentColumnDropDown[i].Items.Clear();
			percentColumnDropDown[i].Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2314), "SelectColumn"));
		}
		aggregationRadio.Enabled = true;
		aggregationColumnDropDown.Items.Clear();
		aggregationColumnDropDown.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2314), "SelectColumn"));
		foreach (string item in (SPBaseCollection)viewFields)
		{
			SPField fieldByInternalName = fields.GetFieldByInternalName(item);
			if ((!SharePointFilterUtil.IgnoreField(fieldByInternalName) || (int)fieldByInternalName.Type == 17) && fieldByInternalName.Filterable)
			{
				string value = fieldByInternalName.InternalName + ":" + KPIHelper.GetFieldTypeAsString(fieldByInternalName);
				for (int j = 0; j < 5; j = checked(j + 1))
				{
					percentColumnDropDown[j].Items.Add(new ListItem(fieldByInternalName.Title, value));
				}
				if (((int)fieldByInternalName.Type == 17 || (int)fieldByInternalName.Type == 1 || (int)fieldByInternalName.Type == 9 || (int)fieldByInternalName.Type == 10) && viewFields.Exists(fieldByInternalName.InternalName))
				{
					aggregationColumnDropDown.Items.Add(new ListItem(fieldByInternalName.Title, value));
				}
			}
		}
		if (aggregationColumnDropDown.Items.Count == 1)
		{
			if (aggregationRadio.Checked)
			{
				listCountRadio.Checked = true;
			}
			aggregationRadio.Checked = false;
			aggregationRadio.Enabled = false;
			enableAggregationControls(enabled: false);
		}
	}

	private void enablePercentControls(bool enabled)
	{
		for (int i = 0; i < 5; i = checked(i + 1))
		{
			percentColumnDropDown[i].Enabled = enabled;
			percentOptionDropDown[i].Enabled = enabled;
			percentValueTextBox[i].Enabled = enabled;
		}
		if (enabled)
		{
			percentTableDiv.Text = "<div id='PercentTableDiv'>";
		}
		else
		{
			percentTableDiv.Text = "<div id='PercentTableDiv' disabled>";
		}
	}

	private void enableAggregationControls(bool enabled)
	{
		aggregationColumnDropDown.Enabled = enabled;
		aggregationOptionDropDown.Enabled = enabled;
		if (enabled)
		{
			aggregationTableDiv.Text = "<div id='AggregationTableDiv'>";
		}
		else
		{
			aggregationTableDiv.Text = "<div id='AggregationTableDiv' disabled>";
		}
	}

	private void checkPercentQueryOptions()
	{
		for (int i = 0; i < 5 && !(percentColumnDropDown[i].SelectedValue == "SelectColumn"); i = checked(i + 1))
		{
			if (!checkOnePercentClause(i))
			{
				controlValid = false;
				break;
			}
		}
	}

	private bool checkOnePercentClause(int index)
	{
		string selectedValue = percentColumnDropDown[index].SelectedValue;
		string text = selectedValue.Substring(checked(selectedValue.LastIndexOf(':') + 1));
		string selectedValue2 = percentOptionDropDown[index].SelectedValue;
		string text2 = percentValueTextBox[index].Text;
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(930115442u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Why is column type empty?  Column Choice: {0}, Operator Choice: {1}, Value: {2}", selectedValue, percentOptionDropDown[index].SelectedValue, percentValueTextBox[index].Text);
			return true;
		}
		if (text == "Note" && selectedValue2 != "BeginsWith" && selectedValue2 != "Contains")
		{
			percentOptionDropDown[index].Focus();
			ErrorMessage = StringResourceManager.GetString((LocStringId)2370);
			return false;
		}
		if (text == "RichText" && selectedValue2 != "Contains")
		{
			percentOptionDropDown[index].Focus();
			ErrorMessage = StringResourceManager.GetString((LocStringId)2370);
			return false;
		}
		if (text == "MultiChoice" && selectedValue2 != "BeginsWith" && selectedValue2 != "Contains" && selectedValue2 != "IsEqualTo" && selectedValue2 != "IsNotEqualTo")
		{
			percentOptionDropDown[index].Focus();
			ErrorMessage = StringResourceManager.GetString((LocStringId)2371);
			return false;
		}
		if (selectedValue2 == "Contains" && text != "Note" && text != "RichText" && text != "Text" && text != "Calculated" && text != "MultiChoice" && text != "Choice" && text != "File")
		{
			percentOptionDropDown[index].Focus();
			ErrorMessage = StringResourceManager.GetString((LocStringId)2372);
			return false;
		}
		if (selectedValue2 == "BeginsWith" && text != "Note" && text != "Text" && text != "Calculated" && text != "MultiChoice" && text != "Choice" && text != "File")
		{
			percentOptionDropDown[index].Focus();
			ErrorMessage = StringResourceManager.GetString((LocStringId)2373);
			return false;
		}
		if (string.IsNullOrEmpty(text2.Trim()))
		{
			if (text == "DateTime" && selectedValue2 != "Eq" && selectedValue2 != "Neq")
			{
				percentValueTextBox[index].Focus();
				ErrorMessage = StringResourceManager.GetString((LocStringId)2374);
				return false;
			}
			return true;
		}
		switch (text)
		{
		case "Number":
		case "Currency":
		case "Counter":
		case "PercentageNumber":
		{
			NumberStyles style = NumberStyles.Number;
			if (text == "Currency")
			{
				style = NumberStyles.Currency;
			}
			if (!double.TryParse(text2, style, CultureInfo.CurrentCulture, out var _))
			{
				percentValueTextBox[index].Focus();
				ErrorMessage = StringResourceManager.GetString((LocStringId)2375);
				return false;
			}
			return true;
		}
		case "Boolean":
		case "Attachments":
		case "Recurrence":
		case "CrossProjectLink":
		case "AllDayEvent":
			if (!text2.Equals(StringResourceManager.GetString((LocStringId)2337), StringComparison.CurrentCultureIgnoreCase) && !text2.Equals(StringResourceManager.GetString((LocStringId)2338), StringComparison.CurrentCultureIgnoreCase))
			{
				percentValueTextBox[index].Focus();
				ErrorMessage = StringResourceManager.GetString((LocStringId)2376);
				return false;
			}
			return true;
		case "DateTime":
		case "Lookup":
			if (!text2.Equals("[today]", StringComparison.OrdinalIgnoreCase))
			{
				if (!DateTime.TryParse(text2, CultureInfo.CurrentCulture, DateTimeStyles.None, out var _) && text != "Lookup")
				{
					percentValueTextBox[index].Focus();
					ErrorMessage = StringResourceManager.GetString((LocStringId)2374);
					return false;
				}
				return true;
			}
			break;
		}
		return true;
	}

	private string getFilterScript()
	{
		string text = percentTables[0].ClientID.Substring(0, checked(percentTables[0].ClientID.Length - 2));
		return "\r\n\r\n            var nextFilterBlock = " + NumberOfFilterColumn + ";\r\n\r\n            function ShowOneMoreColumnBlock()\r\n            {\r\n                var strBlockName = '" + text + "' + '_' + nextFilterBlock;\r\n                var idBlock = document.getElementById(strBlockName);\r\n                if (idBlock != null)\r\n                {\r\n                    idBlock.style.display = 'inline';\r\n                    if (nextFilterBlock < " + 5 + " - 1) \r\n                    {\r\n                        nextFilterBlock ++;\r\n                        var hiddenColumnCount = document.getElementById('" + hiddenColumnCount.ClientID + "');\r\n                        hiddenColumnCount.value = nextFilterBlock;\r\n                    }\r\n                    else\r\n                    {\r\n                        var link = document.getElementById('" + showMoreColumnLink.ClientID + "');\r\n                        link.style.display = 'none';\r\n                    }\r\n                }        \r\n            }\r\n            ";
	}

	private static string GetCommonScriptBlock()
	{
		return "\r\n\r\n            function setArrayOfItems(elementsToChange, disableElement)\r\n            {\r\n                var i;\r\n                for(i=0; i<elementsToChange.length; i++)\r\n                {\r\n                    document.getElementById(elementsToChange[i]).disabled = disableElement;   \r\n                    if(document.getElementById(elementsToChange[i]).parentElement != null && document.getElementById(elementsToChange[i]).parentElement.tagName == 'div')\r\n                    {\r\n                         document.getElementById(elementsToChange[i]).parentElement.disabled = disableElement;\r\n                    }                            \r\n                }                                \r\n            }\r\n\r\n            function setArrayOfLabelItems(elementsToChange, disableElement)\r\n            {\r\n                var i;\r\n                for(i=0; i<elementsToChange.length; i++)\r\n                {\r\n                   var element = document.getElementById(elementsToChange[i]);\r\n                   if(element.firstChild.firstChild.tagName == 'SPAN')\r\n                   {\r\n                        element.firstChild.firstChild.disabled = disableElement;                    \r\n                   }\r\n                   else\r\n                   {\r\n                        element.disabled = disableElement;\r\n                    } \r\n                }                                \r\n            }\r\n            \r\n            ";
	}
}
