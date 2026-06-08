using System;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class TasksAndToolsWebPartToolPart : ToolPart, ICallbackEventHandler, INamingContainer
{
	private const string ToolPartQualifier = "TasksAndToolsToolPart";

	private TasksAndToolsWebPart tandtwp;

	private string toolPartTitle = StringResourceManager.GetString((LocStringId)7120);

	private string listNameLabelText = StringResourceManager.GetString((LocStringId)7121);

	private string listNameToolTip = StringResourceManager.GetString((LocStringId)7122);

	private string fieldDropDownLabelText = StringResourceManager.GetString((LocStringId)7123);

	private string fieldValuesDropDownLabelText = StringResourceManager.GetString((LocStringId)7124);

	private string showPickerBrowseButtonLabelText = StringResourceManager.GetString((LocStringId)7205);

	private string browseListSmtButtonAccessibilityLabelText = StringResourceManager.GetString((LocStringId)7204);

	private string dropDownWidthLabelText = StringResourceManager.GetString((LocStringId)7208);

	private string dropDownWidthUnitsLabelText = StringResourceManager.GetString((LocStringId)7209);

	private Table mainTable;

	private TableRow row;

	private TableCell cell;

	private HtmlInputHidden hiddenWebUrlTextBox;

	private HtmlInputHidden hiddenListNameTextBox;

	private Label listNameLabel;

	private Label listNameTextBox;

	private HtmlInputButton browseListSmtButton;

	private Label fieldDropDownLabel;

	private HtmlSelect fieldDropDown;

	private Label fieldValuesDropDownLabel;

	private HtmlSelect fieldValuesDropDown;

	private Label dropDownWidthLabel;

	private TextBox dropDownWidthTextBox;

	private Label dropDownWidthUnitsLabel;

	private string _eventArgument;

	protected override void OnInit(EventArgs e)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Part)(object)this).Title = toolPartTitle;
		tandtwp = ((ToolPart)this).ParentToolPane.SelectedWebPart as TasksAndToolsWebPart;
		if (tandtwp == null)
		{
			throw new WebPartPageUserException(StringResourceManager.GetString((LocStringId)7125));
		}
		((ToolPart)this).OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.Register(((Control)(object)this).Page, "PickerTreeDialog.js", SPUtility.ContextCompatibilityLevel < 15, true);
		addListSmtPickerControlClientScript();
		RegisterRePopulateFieldDDClientCallback();
		((EditorPart)this).OnPreRender(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (((Control)(object)this).Page.IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new WebPartPageUserException(StringResourceManager.GetString((LocStringId)7206));
		}
		((Control)this).OnLoad(e);
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public override void ApplyChanges()
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		tandtwp.TasksAndToolsWebUrl = hiddenWebUrlTextBox.Value;
		tandtwp.TasksAndToolsListName = hiddenListNameTextBox.Value;
		tandtwp.TasksAndToolsWidth = dropDownWidthTextBox.Text + "px;";
		tandtwp.FilterCategory = "";
		tandtwp.FilterFieldValue = "";
		foreach (string key in ((Control)(object)this).Page.Request.Form.Keys)
		{
			if (key.Contains("FieldsDropDown") && SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, key, (SPRequestParameterSource)1) != null)
			{
				tandtwp.FilterCategory = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, key, (SPRequestParameterSource)1);
			}
			if (key.Contains("FieldValuesDropDown") && SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, key, (SPRequestParameterSource)1) != null)
			{
				tandtwp.FilterFieldValue = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, key, (SPRequestParameterSource)1);
			}
		}
		if (string.IsNullOrEmpty(tandtwp.FilterCategory) || string.IsNullOrEmpty(tandtwp.FilterFieldValue))
		{
			throw new WebPartPageUserException(StringResourceManager.GetString((LocStringId)7323));
		}
		((ToolPart)this).ApplyChanges();
	}

	private SPList GetList(string webUrl, string listName)
	{
		//IL_0050: Expected O, but got Unknown
		try
		{
			SPSite site = SPContext.Current.Site;
			SPWeb val = null;
			val = site.OpenWeb(webUrl);
			return val.Lists[listName];
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(926509158u, ULSCat.msoulscat_tasksandtools_cs, ULSTraceLevel.Medium, "Tasks And Tools WebPart ToolPart: Exception trying to get selected list. " + ex.StackTrace);
			return null;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(926509159u, ULSCat.msoulscat_tasksandtools_cs, ULSTraceLevel.Medium, "Tasks And Tools WebPart ToolPart: Exception trying to get selected list. " + ((Exception)(object)ex3).StackTrace);
			return null;
		}
		catch (FileNotFoundException ex4)
		{
			ULS.SendTraceTag(926509160u, ULSCat.msoulscat_tasksandtools_cs, ULSTraceLevel.Medium, "Tasks And Tools WebPart ToolPart: Exception trying to get selected list. " + ex4.StackTrace);
			return null;
		}
	}

	protected override void CreateChildControls()
	{
		CreateToolPartControls();
		((Control)this).CreateChildControls();
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
		_eventArgument = eventArgument;
	}

	public string GetCallbackResult()
	{
		return InvokeCallbackEvent(_eventArgument);
	}

	protected virtual string InvokeCallbackEvent(string eventArg)
	{
		string[] array = eventArg.Split('|');
		string text = "";
		string listName = "";
		string webUrl = "";
		string text2 = "";
		if (array.Length == 3)
		{
			text = array[0];
			listName = array[1];
			text2 = array[2];
		}
		else if (array.Length == 4)
		{
			text = array[0];
			listName = array[1];
			webUrl = array[2];
			text2 = array[3];
		}
		string result = "";
		switch (text2)
		{
		case "fld":
			result = GetFieldData(text, listName);
			break;
		case "fldVals":
			result = GetFieldValuesData(text, listName, webUrl);
			break;
		}
		return result;
	}

	private string GetFieldData(string webUrl, string listName)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		string text = "";
		SPList list = GetList(webUrl, listName);
		if (list != null)
		{
			foreach (SPField item in (SPBaseCollection)list.Fields)
			{
				SPField val = item;
				if (val.Hidden || !val.Filterable)
				{
					continue;
				}
				SPFieldType type = val.Type;
				if ((int)type != 6)
				{
					if ((int)type == 15)
					{
						SPFieldMultiChoice val2 = (SPFieldMultiChoice)val;
						text += ((SPField)val2).Title;
						text += "^";
						text += ((SPField)val2).InternalName;
						text += "|";
					}
				}
				else
				{
					SPFieldChoice val3 = (SPFieldChoice)val;
					text += ((SPField)val3).Title;
					text += "^";
					text += ((SPField)val3).InternalName;
					text += "|";
				}
			}
		}
		return text;
	}

	private string GetFieldValuesData(string fieldName, string listName, string webUrl)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		string text = "";
		SPList list = GetList(webUrl, listName);
		if (list != null)
		{
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(fieldName);
			StringCollection stringCollection = new StringCollection();
			SPFieldType type = fieldByInternalName.Type;
			if ((int)type != 6)
			{
				if ((int)type == 15)
				{
					SPFieldMultiChoice val = (SPFieldMultiChoice)fieldByInternalName;
					stringCollection = val.Choices;
				}
			}
			else
			{
				SPFieldChoice val2 = (SPFieldChoice)fieldByInternalName;
				stringCollection = ((SPFieldMultiChoice)val2).Choices;
			}
			StringEnumerator enumerator = stringCollection.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					text += current;
					text += "^";
					text += current;
					text += "|";
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		return text;
	}

	private void CreateToolPartControls()
	{
		mainTable = new Table();
		mainTable.CellPadding = 2;
		mainTable.CellSpacing = 2;
		mainTable.Style["border-collapse"] = "collapse";
		listNameLabel = new Label();
		listNameLabel.Text = SPHttpUtility.HtmlEncode(listNameLabelText);
		row = new TableRow();
		cell = new TableCell();
		cell.Controls.Add(listNameLabel);
		row.Cells.Add(cell);
		mainTable.Rows.Add(row);
		listNameTextBox = new Label();
		listNameTextBox.Width = Unit.Pixel(300);
		listNameTextBox.ID = "TasksAndToolsToolPartListNameTextBox";
		listNameTextBox.ToolTip = listNameToolTip;
		if (!string.IsNullOrEmpty(tandtwp.TasksAndToolsListName) && !string.IsNullOrEmpty(tandtwp.TasksAndToolsWebUrl))
		{
			listNameTextBox.Text = SPHttpUtility.HtmlEncode(tandtwp.TasksAndToolsWebUrl + "/" + tandtwp.TasksAndToolsListName);
		}
		browseListSmtButton = new HtmlInputButton();
		browseListSmtButton.Attributes.Add("Title", browseListSmtButtonAccessibilityLabelText);
		browseListSmtButton.ID = "TasksAndToolsToolPartbrowseListSmtButton";
		browseListSmtButton.Attributes.Add("onClick", "mso_launchListSmtPicker()");
		browseListSmtButton.Value = showPickerBrowseButtonLabelText;
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(new LiteralControl("<div>"));
		tableCell.Controls.Add(listNameTextBox);
		tableCell.Controls.Add(browseListSmtButton);
		tableCell.Controls.Add(new LiteralControl("</div>"));
		row = new TableRow();
		row.Cells.Add(tableCell);
		mainTable.Rows.Add(row);
		fieldDropDownLabel = new Label();
		fieldDropDownLabel.Text = SPHttpUtility.HtmlEncode(fieldDropDownLabelText);
		row = new TableRow();
		cell = new TableCell();
		cell.Controls.Add(fieldDropDownLabel);
		row.Cells.Add(cell);
		mainTable.Rows.Add(row);
		fieldDropDown = new HtmlSelect();
		fieldDropDown.ID = "TasksAndToolsToolPartFieldsDropDown";
		fieldDropDown.EnableViewState = false;
		row = new TableRow();
		cell = new TableCell();
		cell.Controls.Add(fieldDropDown);
		row.Cells.Add(cell);
		mainTable.Rows.Add(row);
		fieldValuesDropDownLabel = new Label();
		fieldValuesDropDownLabel.Text = SPHttpUtility.HtmlEncode(fieldValuesDropDownLabelText);
		row = new TableRow();
		cell = new TableCell();
		cell.Controls.Add(fieldValuesDropDownLabel);
		row.Cells.Add(cell);
		mainTable.Rows.Add(row);
		fieldValuesDropDown = new HtmlSelect();
		fieldValuesDropDown.ID = "TasksAndToolsToolPartFieldValuesDropDown";
		fieldValuesDropDown.EnableViewState = false;
		row = new TableRow();
		cell = new TableCell();
		cell.Controls.Add(fieldValuesDropDown);
		row.Cells.Add(cell);
		mainTable.Rows.Add(row);
		dropDownWidthLabel = new Label();
		dropDownWidthLabel.Text = SPHttpUtility.HtmlEncode(dropDownWidthLabelText);
		row = new TableRow();
		cell = new TableCell();
		cell.Controls.Add(dropDownWidthLabel);
		row.Cells.Add(cell);
		mainTable.Rows.Add(row);
		dropDownWidthTextBox = new TextBox();
		dropDownWidthTextBox.Width = Unit.Pixel(100);
		dropDownWidthTextBox.ID = "TasksAndToolsToolPartDropDownWidth";
		if (!string.IsNullOrEmpty(tandtwp.TasksAndToolsWidth))
		{
			string text = tandtwp.TasksAndToolsWidth.Substring(0, checked(tandtwp.TasksAndToolsWidth.Length - 3));
			dropDownWidthTextBox.Text = text;
		}
		row = new TableRow();
		cell = new TableCell();
		cell.Controls.Add(dropDownWidthTextBox);
		dropDownWidthUnitsLabel = new Label();
		dropDownWidthUnitsLabel.Text = SPHttpUtility.HtmlEncode(dropDownWidthUnitsLabelText);
		cell.Controls.Add(dropDownWidthUnitsLabel);
		row.Cells.Add(cell);
		mainTable.Rows.Add(row);
		((Control)(object)this).Controls.Add(mainTable);
		hiddenWebUrlTextBox = new HtmlInputHidden();
		hiddenWebUrlTextBox.ID = "TasksAndToolsToolPartHiddenWebUrlTextBox";
		if (!string.IsNullOrEmpty(tandtwp.TasksAndToolsWebUrl))
		{
			hiddenWebUrlTextBox.Value = tandtwp.TasksAndToolsWebUrl;
		}
		hiddenListNameTextBox = new HtmlInputHidden();
		hiddenListNameTextBox.ID = "TasksAndToolsToolPartHiddenListNameTextBox";
		if (!string.IsNullOrEmpty(tandtwp.TasksAndToolsListName))
		{
			hiddenListNameTextBox.Value = tandtwp.TasksAndToolsListName;
		}
		((Control)(object)this).Controls.Add(hiddenWebUrlTextBox);
		((Control)(object)this).Controls.Add(hiddenListNameTextBox);
		if (!string.IsNullOrEmpty(tandtwp.FilterCategory))
		{
			PopulateFilterFieldDropDown();
		}
		if (!string.IsNullOrEmpty(tandtwp.FilterFieldValue))
		{
			PopulateFilterValueDropDown();
		}
		RegisterFieldsDDClientCallBackCode();
	}

	private void PopulateFilterFieldDropDown()
	{
		//IL_01a9: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Invalid comparison between Unknown and I4
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		try
		{
			fieldDropDown.Items.Clear();
			ListItem listItem = null;
			string value = hiddenWebUrlTextBox.Value;
			string value2 = hiddenListNameTextBox.Value;
			if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(value2))
			{
				return;
			}
			SPList list = GetList(value, value2);
			if (list == null)
			{
				return;
			}
			foreach (SPField item in (SPBaseCollection)list.Fields)
			{
				SPField val = item;
				if (val.Hidden || !val.Filterable)
				{
					continue;
				}
				SPFieldType type = val.Type;
				if ((int)type != 6)
				{
					if ((int)type == 15)
					{
						SPFieldMultiChoice val2 = (SPFieldMultiChoice)val;
						listItem = new ListItem(((SPField)val2).Title, ((SPField)val2).InternalName);
						if (!string.IsNullOrEmpty(tandtwp.FilterCategory))
						{
							listItem.Selected = ((SPField)val2).InternalName == tandtwp.FilterCategory;
						}
						fieldDropDown.Items.Add(listItem);
					}
				}
				else
				{
					SPFieldChoice val3 = (SPFieldChoice)val;
					listItem = new ListItem(((SPField)val3).Title, ((SPField)val3).InternalName);
					if (!string.IsNullOrEmpty(tandtwp.FilterCategory))
					{
						listItem.Selected = ((SPField)val3).Title == tandtwp.FilterCategory;
					}
					fieldDropDown.Items.Add(listItem);
				}
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(926509161u, ULSCat.msoulscat_tasksandtools_cs, ULSTraceLevel.Medium, "TasksAndToolsWebPartToolPart: Exception caught populating Filter Field dropdown." + ex.StackTrace);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(926509162u, ULSCat.msoulscat_tasksandtools_cs, ULSTraceLevel.Medium, "TasksAndToolsWebPartToolPart: Exception caught populating Filter Field dropdown." + ((Exception)(object)ex3).StackTrace);
		}
		catch (InvalidCastException ex4)
		{
			ULS.SendTraceTag(926509163u, ULSCat.msoulscat_tasksandtools_cs, ULSTraceLevel.Medium, "TasksAndToolsWebPartToolPart: Exception caught populating Filter Field dropdown." + ex4.StackTrace);
		}
	}

	private void PopulateFilterValueDropDown()
	{
		//IL_019e: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		try
		{
			fieldValuesDropDown.Items.Clear();
			ListItem listItem = null;
			string value = hiddenWebUrlTextBox.Value;
			string value2 = hiddenListNameTextBox.Value;
			if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(value2))
			{
				return;
			}
			SPList list = GetList(value, value2);
			if (list == null || fieldDropDown.Items.Count <= 0 || string.IsNullOrEmpty(fieldDropDown.Value))
			{
				return;
			}
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(fieldDropDown.Value);
			StringCollection stringCollection = new StringCollection();
			SPFieldType type = fieldByInternalName.Type;
			if ((int)type != 6)
			{
				if ((int)type == 15)
				{
					SPFieldMultiChoice val = (SPFieldMultiChoice)fieldByInternalName;
					stringCollection = val.Choices;
				}
			}
			else
			{
				SPFieldChoice val2 = (SPFieldChoice)fieldByInternalName;
				stringCollection = ((SPFieldMultiChoice)val2).Choices;
			}
			StringEnumerator enumerator = stringCollection.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					listItem = new ListItem(current, current);
					if (!string.IsNullOrEmpty(tandtwp.FilterFieldValue))
					{
						listItem.Selected = current == tandtwp.FilterFieldValue;
					}
					fieldValuesDropDown.Items.Add(listItem);
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		catch (InvalidCastException ex)
		{
			ULS.SendTraceTag(947206266u, ULSCat.msoulscat_tasksandtools_cs, ULSTraceLevel.Medium, "TasksAndToolsWebPartToolPart: Exception caught populating Filter Value dropdown." + ex.StackTrace);
		}
		catch (ArgumentException ex2)
		{
			ULS.SendTraceTag(947206448u, ULSCat.msoulscat_tasksandtools_cs, ULSTraceLevel.Medium, "TasksAndToolsWebPartToolPart: Exception caught populating Filter Value dropdown." + ex2.StackTrace);
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			ULS.SendTraceTag(947206449u, ULSCat.msoulscat_tasksandtools_cs, ULSTraceLevel.Medium, "TasksAndToolsWebPartToolPart: Exception caught populating Filter Value dropdown." + ((Exception)(object)ex4).StackTrace);
		}
	}

	private void RegisterFieldsDDClientCallBackCode()
	{
		fieldDropDown.Attributes.Add("onchange", "GetFieldValues(this.options[this.selectedIndex].value  + '|' + document.getElementById('" + hiddenListNameTextBox.ClientID + "').value + '|' + document.getElementById('" + hiddenWebUrlTextBox.ClientID + "').value + '|fldVals' , 'context');");
		string callbackEventReference = ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "evntarg", "FieldDDClientCallback", "context", "FieldDDClientCallbackError", useAsync: true);
		string text = "function GetFieldValues(evntarg, context){ " + callbackEventReference + "; }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(TasksAndToolsWebPartToolPart), "GetFieldValues", text);
		string text2 = " function FieldDDClientCallback(result,context)\r\n                                {\r\n                                    var fieldValDropDown = document.getElementById(\"" + fieldValuesDropDown.ClientID + "\");\r\n                                    if(!fieldValDropDown)\r\n                                        return;\r\n                                    fieldValDropDown.length = 0;\r\n                                    if(!result)\r\n                                        return;\r\n                                    var rows = result.split('|'); \r\n                                    for (var i = 0; i < (rows.length -1 ); ++i)\r\n                                    {\r\n                                        var values = rows[i].split('^');\r\n                                        var option = document.createElement(\"OPTION\");\r\n                                        option.text = values[0];     \r\n                                        option.value = values[1];\r\n                                        fieldValDropDown.options.add(option);\r\n\t\t\t                        }\r\n                                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(TasksAndToolsWebPartToolPart), "FieldDDClientCallback", text2);
		string text3 = "\r\n            function FieldDDClientCallbackError(result, clientsideString)\r\n            { \r\n                alert(result);               \r\n            }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(TasksAndToolsWebPartToolPart), "FieldDDClientCallbackError", text3);
	}

	private void addListSmtPickerControlClientScript()
	{
		string text = "\r\n                function mso_launchListSmtPicker()\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var listTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(listNameTextBox.ClientID) + "');\r\n                    if (listTextBox == null) return;\r\n\r\n                    var serverUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPContext.Current.Site.ServerRelativeUrl) + "';\r\n                    var hiddenWebUrlTextbox = null;\r\n                    var hiddenListNameTextbox = null;\r\n\r\n                    var callback = function(results)\r\n                    {\r\n                        if (results == null \r\n                        || results[1] == null\r\n                        || results[2] == null) return;\r\n\r\n                        var listUrl = '';\r\n                        if (listUrl.substring(listUrl.length-1) != '/') listUrl = listUrl + '/';\r\n                        if (results[1].charAt(0) == '/') results[1] = results[1].substring(1);\r\n                        listUrl = listUrl + results[1];\r\n\r\n                        hiddenWebUrlTextbox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(hiddenWebUrlTextBox.ClientID) + "');\r\n                        hiddenWebUrlTextbox.value = listUrl;\r\n                        hiddenListNameTextbox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(hiddenListNameTextBox.ClientID) + "');\r\n                        hiddenListNameTextbox.value = results[2];\r\n\r\n                        if (listUrl.substring(listUrl.length-1) != '/') listUrl = listUrl + '/';\r\n                        if (results[2].charAt(0) == '/') results[2] = results[2].substring(1);\r\n                        listUrl = listUrl + results[2];\r\n                        listTextBox.innerText = listUrl;\r\n                    };\r\n                    LaunchPickerTreeDialog('TasksAndToolsPickerSelectListTitle','TasksAndToolsPickerSelectListText','websLists','', serverUrl,'','','','/_layouts/images/smt_icon.gif','', callback, '', '');\r\n                    \r\n                    var fieldValsDropDown = document.getElementById(\"" + fieldValuesDropDown.ClientID + "\");\r\n                    fieldValsDropDown.length = 0;\r\n                    if(hiddenWebUrlTextbox != null && hiddenListNameTextbox != null)\r\n                    {\r\n                        RePopulateFieldValues(hiddenWebUrlTextbox.value + '|' +  hiddenListNameTextbox.value + '|fld', 'context');\r\n                    }\r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(TasksAndToolsWebPartToolPart), "mso_launchListSmtPicker", text);
	}

	private void RegisterRePopulateFieldDDClientCallback()
	{
		string callbackEventReference = ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "evntArg", "RePopulateFieldDDClientCallback", "context", "RePopulateFieldDDClientCallbackError", useAsync: true);
		string text = "function RePopulateFieldValues(evntArg, context) { " + callbackEventReference + "; }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(TasksAndToolsWebPartToolPart), "RePopulateFieldValues", text);
		string text2 = "\r\n                function RePopulateFieldDDClientCallback(result,context)\r\n                {\r\n                    var fieldDropDown = document.getElementById(\"" + fieldDropDown.ClientID + "\");\r\n                    if(!fieldDropDown)\r\n                        return;\r\n                    fieldDropDown.length = 0;\r\n                    if(!result)\r\n                        return;\r\n                    var rows = result.split('|'); \r\n                    if(rows.length == 2)\r\n                    {\r\n                        var option = document.createElement(\"OPTION\");\r\n                        option.innerText = '';\r\n                        option.value= '';\r\n                        fieldDropDown.appendChild(option);\r\n                    }\r\n                    for (var i = 0; i < (rows.length -1 ); ++i)\r\n                    {\r\n                        var values = rows[i].split('^');\r\n                        var option = document.createElement(\"OPTION\");\r\n                        option.text = values[0];     \r\n                        option.value = values[1];\r\n                        fieldDropDown.options.add(option);\r\n                    }\r\n                    if (fieldDropDown.fireEvent)\r\n                        fieldDropDown.fireEvent('onchange');\r\n                    else if (fieldDropDown.onchange)\r\n                        fieldDropDown.onchange();\r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(TasksAndToolsWebPartToolPart), "RegisterRePopulateFieldDDClientCallback", text2);
		string text3 = "\r\n            function RePopulateFieldDDClientCallbackError(result, clientsideString)\r\n            { \r\n                alert(result);               \r\n            }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(TasksAndToolsWebPartToolPart), "RePopulateFieldDDClientCallbackError", text3);
	}
}
