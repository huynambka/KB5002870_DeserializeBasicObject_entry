using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PickerQueryControlBase : WebControl, INamingContainer, ICallbackEventHandler
{
	private const string strQueryText = "QUERYTEXT";

	private string inputArgument;

	private int itemCount;

	protected DropDownList mColumnList;

	protected DropDownList ViewPicker;

	protected PickerDialog mDialogControl;

	protected ImageButton QueryButton;

	protected ImageButton TreeToggleButton;

	protected TextBox QueryTextBox;

	public PickerDialog PickerDialog
	{
		get
		{
			return mDialogControl;
		}
		set
		{
			mDialogControl = value;
		}
	}

	public DropDownList ColumnList
	{
		get
		{
			return mColumnList;
		}
		set
		{
			mColumnList = value;
		}
	}

	public string QueryText
	{
		get
		{
			if (ViewState["QUERYTEXT"] == null)
			{
				return string.Empty;
			}
			return (string)ViewState["QUERYTEXT"];
		}
		set
		{
			ViewState["QUERYTEXT"] = value;
		}
	}

	protected virtual int IssueQuery(string search, string groupName, int pageIndex, int pageSize)
	{
		return 0;
	}

	protected virtual int IssueQuery(string search, string groupName, string providerID, string hierarchynodeID, int pageIndex, int pageSize)
	{
		return 0;
	}

	protected void ExecuteQuery(string group, string search)
	{
		PickerDialog.ErrorMessage = string.Empty;
		SPControl.GetContextWeb(Context);
		itemCount = 0;
		itemCount = IssueQuery(search, group, PickerDialog.ResultControl.CurrentPageIndex, PickerDialog.ResultControl.PageSize);
	}

	protected void ExecuteQuery(string group, string search, string providerID, string hierarchynodeid)
	{
		PickerDialog.ErrorMessage = string.Empty;
		SPControl.GetContextWeb(Context);
		itemCount = 0;
		itemCount = IssueQuery(search, group, providerID, hierarchynodeid, PickerDialog.ResultControl.CurrentPageIndex, PickerDialog.ResultControl.PageSize);
	}

	public virtual PickerEntity GetEntity(DataRow dr)
	{
		return new PickerEntity();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		base.CreateChildControls();
		Table table = new Table();
		table.Width = Unit.Percentage(100.0);
		table.Attributes.Add("cellspacing", "0");
		table.Attributes.Add("cellpadding", "0");
		TableRow tableRow = new TableRow();
		tableRow.Width = Unit.Percentage(100.0);
		Label label = new Label();
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-descriptiontext";
		tableCell.Attributes.Add("style", "white-space:nowrap");
		string text = SPHttpUtility.HtmlEncode(SPResource.GetString("PickerDialogDefaultSearchLabel"));
		text = string.Format(CultureInfo.InvariantCulture, "<b>{0}</b>&#160;", new object[1] { text });
		label.Text = text;
		tableCell.Controls.Add(label);
		ColumnList = new DropDownList();
		ColumnList.ID = "columnList";
		ColumnList.CssClass = "ms-pickerdropdown";
		tableCell.Controls.Add(ColumnList);
		tableRow.Cells.Add(tableCell);
		tableCell = new TableCell();
		tableCell.Width = Unit.Percentage(100.0);
		QueryTextBox = new InputFormTextBox();
		QueryTextBox.ID = "queryTextBox";
		QueryTextBox.CssClass = "ms-pickersearchbox";
		QueryTextBox.AccessKey = SPResource.GetString("PickerDialogSearchAccessKey");
		QueryTextBox.Width = Unit.Percentage(100.0);
		QueryTextBox.MaxLength = 1000;
		tableCell.Controls.Add(QueryTextBox);
		tableRow.Cells.Add(tableCell);
		label.AssociatedControlID = "queryTextBox";
		tableCell = new TableCell();
		QueryButton = new ImageButton();
		QueryButton.ID = "queryButton";
		if (!PickerDialog.ResultTypeIsJson || !PickerDialog.HierarchyDisplayEnabled)
		{
			QueryButton.OnClientClick = "executeQuery();return false;";
		}
		QueryButton.ToolTip = SPResource.GetString("PickerDialogSearchToolTip");
		QueryButton.AlternateText = SPResource.GetString("PickerDialogSearchToolTip");
		if (contextWeb.RegionalSettings.IsRightToLeft)
		{
			QueryButton.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gortl.gif";
		}
		else
		{
			QueryButton.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gosearch.gif";
		}
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlGenericControl.Attributes.Add("class", "ms-searchimage");
		htmlGenericControl.Controls.Add(QueryButton);
		tableCell.Controls.Add(htmlGenericControl);
		tableRow.Cells.Add(tableCell);
		if (PickerDialog.ResultTypeIsJson && PickerDialog.DetailedViewEnabled)
		{
			tableCell = new TableCell();
			ViewPicker = new DropDownList();
			ViewPicker.ID = "viewPicker";
			ViewPicker.CssClass = "ms-pickerdropdown";
			ViewPicker.Items.Add(new ListItem(SPResource.GetString("ListView"), ""));
			ViewPicker.Items.Add(new ListItem(SPResource.GetString("DetailedView"), ""));
			tableCell.Controls.Add(ViewPicker);
			tableRow.Cells.Add(tableCell);
		}
		table.Rows.Add(tableRow);
		Controls.Add(table);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		string empty = string.Empty;
		empty = ((!PickerDialog.ResultTypeIsJson) ? Page.ClientScript.GetCallbackEventReference(this, "search", "PickerDialogHandleQueryResult", "pickerDlgCtx", "PickerDialogHandleQueryError", useAsync: true) : Page.ClientScript.GetCallbackEventReference(this, "search", "PeoplePickerDialogHandleQueryResult", "pickerDlgCtx", "PickerDialogHandleQueryError", useAsync: true));
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "__SEARCH__", "\r\n                var pickerDlgCtx = new PickerDialogCallbackContext();\r\n                pickerDlgCtx.resultTableId = 'resultTable';" + ((ViewPicker == null) ? "" : ("pickerDlgCtx.viewPickerId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ViewPicker.ClientID) + "';")) + "\r\n                pickerDlgCtx.queryTextBoxElementId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(QueryTextBox.ClientID) + "';\r\n                pickerDlgCtx.errorElementId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(PickerDialog.ErrorLabel.ClientID) + "';\r\n                pickerDlgCtx.htmlMessageElementId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(PickerDialog.HtmlMessageLabel.ClientID) + "';\r\n                pickerDlgCtx.queryButtonElementId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(QueryButton.ClientID) + "';\r\n                pickerDlgCtx.dialogControlElementId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(mDialogControl.EditorControl.ClientID) + "';\r\n\r\n                function executeQuery()\r\n                {\r\n                    var query=document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(QueryTextBox.ClientID) + "');\r\n                    var list=document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ColumnList.ClientID) + "');\r\n                    var search='';\r\n                    var multiParts = new Array();\r\n                    if(list!=null)\r\n                        multiParts.push(list.value);\r\n                    else\r\n                        multiParts.push('');\r\n                    multiParts.push(query.value);\r\n                    var hierarchynodeid = Microsoft.SharePoint.ApplicationPages.GenericPicker.getHierarchyNodeID();\r\n                    if(hierarchynodeid == null)\r\n                        hierarchynodeid = ('');\r\n                    multiParts.push(hierarchynodeid);\r\n                    var providerid = Microsoft.SharePoint.ApplicationPages.GenericPicker.getClaimsID();\r\n                    if(providerid == null)\r\n                        providerid = ('');\r\n                    multiParts.push(providerid); \r\n                    search = ConvertMultiColumnValueToString(multiParts);\r\n                    PickerDialogSetClearState();\r\n                    PickerDialogShowWait(pickerDlgCtx);\r\n                    " + empty + ";\r\n                }\r\n");
		QueryTextBox.Text = QueryText;
		QueryTextBox.Attributes.Add("onkeydown", "var e=event; if(!e) e=window.event; if(!browseris.safari && e.keyCode==13) { document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(QueryButton.ClientID) + "').click(); return false; }");
		if (QueryTextBox.Text.Length > 0 && !Page.IsPostBack)
		{
			string text = string.Empty;
			if (ColumnList.SelectedItem != null)
			{
				text = ColumnList.SelectedItem.Value;
			}
			ExecuteQuery(text, QueryText);
		}
		string text2 = string.Empty;
		if (PickerDialog is PeoplePickerDialog { ResultTypeIsJson: not false } peoplePickerDialog)
		{
			string text3 = peoplePickerDialog.StrJsonHierarchyTreeFromSPGroup();
			if (!string.IsNullOrEmpty(text3))
			{
				text2 = "g_strJsonSPGroup='" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "';_spBodyOnLoadFunctionNames.push('RenderGroupOnStartup');";
				ScriptLink.RegisterOnDemand(Page, "PickerScriptResources.resx", localizable: false);
				ScriptLink.RegisterOnDemand(Page, "SP.Core.js", localizable: false);
				ScriptLink.RegisterOnDemand(Page, "SP.js", localizable: false);
				ScriptLink.RegisterOnDemand(Page, "PickerHierarchyControl.js", localizable: false);
			}
		}
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "SetFocus", "var objQueryTextBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(QueryTextBox.ClientID) + "'); \r\n                                if (objQueryTextBox != null)\r\n                                {\r\n                                    try\r\n                                    {\r\n                                        objQueryTextBox.focus();\r\n                                    }\r\n                                    catch(e)\r\n                                    {\r\n                                    }\r\n                                }" + text2 + "\r\n                                ");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaiseCallbackEvent(string eventArgument)
	{
		inputArgument = eventArgument;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		return InvokeCallbackEvent(inputArgument);
	}

	private string InvokeCallbackEvent(string eventArgument)
	{
		EnsureChildControls();
		string hierarchynodeid = string.Empty;
		string text = string.Empty;
		string text2;
		string search;
		if (string.IsNullOrEmpty(eventArgument))
		{
			text2 = string.Empty;
			search = string.Empty;
		}
		else
		{
			List<string> list = SPUtility.ParseMultiColumnValue(eventArgument);
			if (list.Count < 2)
			{
				throw new ArgumentException();
			}
			text2 = list[0];
			search = list[1];
			if (list.Count == 4)
			{
				hierarchynodeid = list[2];
				text = list[3];
				if (string.Compare(text, PickerDialog.DefaultTreeName, StringComparison.Ordinal) == 0)
				{
					text = "";
				}
			}
		}
		PickerDialog.ResultControl.CurrentPageIndex = 1;
		if (PickerDialog.ResultTypeIsJson)
		{
			ExecuteQuery(text2, search, text, hierarchynodeid);
		}
		else
		{
			ExecuteQuery(text2, search);
		}
		List<string> list2 = new List<string>();
		list2.Add(itemCount.ToString(CultureInfo.InvariantCulture));
		list2.Add(PickerDialog.ErrorMessage);
		list2.Add(PickerDialog.HtmlMessage);
		list2.Add(PickerDialog.ResultControl.GenerateResults());
		return SPUtility.ConvertMultiColumnValueToString(list2, bAddLeadingTailingDelimiter: true);
	}
}
