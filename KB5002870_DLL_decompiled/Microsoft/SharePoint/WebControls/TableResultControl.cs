using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TableResultControl : PickerResultControlBase
{
	private const string strColumnNames = "COLUMNNAMES";

	private const string strColumnDisplayNames = "COLUMNDISPLAYNAMES";

	private const string strColumnWidths = "COLUMNWIDTHS";

	private const string ResultTableId = "resultTable";

	private Unit[] m_columnWidths;

	private string m_nameOnClickScript;

	public ArrayList ColumnNames
	{
		get
		{
			ArrayList arrayList = (ArrayList)ViewState["COLUMNNAMES"];
			if (arrayList == null)
			{
				ViewState["COLUMNNAMES"] = new ArrayList();
			}
			return (ArrayList)ViewState["COLUMNNAMES"];
		}
	}

	public ArrayList ColumnDisplayNames
	{
		get
		{
			ArrayList arrayList = (ArrayList)ViewState["COLUMNDISPLAYNAMES"];
			if (arrayList == null)
			{
				ViewState["COLUMNDISPLAYNAMES"] = new ArrayList();
			}
			return (ArrayList)ViewState["COLUMNDISPLAYNAMES"];
		}
	}

	public ArrayList ColumnWidths
	{
		get
		{
			ArrayList arrayList = (ArrayList)ViewState["COLUMNWIDTHS"];
			if (arrayList == null)
			{
				ViewState["COLUMNWIDTHS"] = new ArrayList();
			}
			return (ArrayList)ViewState["COLUMNWIDTHS"];
		}
	}

	private Unit GetColumnWidth(int column)
	{
		if (m_columnWidths == null)
		{
			m_columnWidths = new Unit[ColumnWidths.Count];
			for (int i = 0; i < ColumnWidths.Count; i++)
			{
				ref Unit reference = ref m_columnWidths[i];
				reference = Unit.Parse((string)ColumnWidths[i], CultureInfo.InvariantCulture);
			}
		}
		return m_columnWidths[column];
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderControl(HtmlTextWriter writer)
	{
		CreateTable().RenderControl(writer);
	}

	private Table CreateTable()
	{
		Table table = new Table();
		table.Width = Unit.Percentage(100.0);
		table.ID = "resultTable";
		table.CssClass = "ms-pickerresulttable";
		table.CellSpacing = 0;
		table.CellPadding = 0;
		table.BackColor = Color.White;
		table.Attributes.Add("hideFocus", "true");
		table.Attributes.Add("EditorControlClientId", base.PickerDialog.EditorControl.ClientID);
		m_columnWidths = null;
		TableRow tableRow = new TableRow();
		tableRow.CssClass = "ms-pickerresultheadertr";
		foreach (string columnDisplayName in ColumnDisplayNames)
		{
			TableHeaderCell tableHeaderCell = new TableHeaderCell();
			tableHeaderCell.CssClass = "ms-ph";
			tableHeaderCell.Attributes.Add("UNSELECTABLE", "on");
			Literal literal = new Literal();
			literal.Text = SPHttpUtility.HtmlEncode(columnDisplayName);
			tableHeaderCell.Controls.Add(literal);
			tableRow.Controls.Add(tableHeaderCell);
		}
		table.Controls.Add(tableRow);
		if (base.PickerDialog.Results == null || base.PickerDialog.Results.Rows.Count == 0)
		{
			tableRow = new TableRow();
			tableRow.CssClass = "ms-pickeremptyresulttexttr";
			TableCell tableCell = new TableCell();
			tableCell.CssClass = "ms-descriptiontext";
			tableCell.ColumnSpan = ColumnDisplayNames.Count;
			Literal literal2 = new Literal();
			literal2.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("PikcerEmptyResultText"));
			tableCell.Controls.Add(literal2);
			tableRow.Controls.Add(tableCell);
			table.Controls.Add(tableRow);
		}
		else
		{
			int num = 0;
			string value = "PickerResultsMultiSelectOnDblClick(this);";
			string value2 = "PickerResultsSingleSelectOnClick(this);";
			string value3 = "PickerResultsSingleSelectOnDblClick(this);";
			if (base.PickerDialog.MultiSelect)
			{
				m_nameOnClickScript = "return PickerResultsMultiSelectOnNameClick(this, event);";
			}
			else
			{
				m_nameOnClickScript = "return PickerResultsSingleSelectOnNameClick(this, event);";
			}
			foreach (DataRow row in base.PickerDialog.Results.Rows)
			{
				PickerEntity entity = base.PickerDialog.QueryControl.GetEntity(row);
				if (entity != null)
				{
					tableRow = new TableRow();
					tableRow.ID = string.Format(CultureInfo.InvariantCulture, "row{0}", new object[1] { num });
					tableRow.Attributes.Add("tabindex", "-1");
					tableRow.Attributes.Add("resultRow", "resultRow");
					if (num % 2 == 0)
					{
						tableRow.CssClass = "ms-alternating";
					}
					ArrayList arrayList = new ArrayList();
					arrayList.Add(entity);
					if (base.PickerDialog.MultiSelect)
					{
						string value4 = base.PickerDialog.EditorControl.GenerateCallbackData(arrayList, append: true);
						tableRow.Attributes.Add("entityXml", value4);
						tableRow.Attributes.Add("onmousedown", "return multiselectevent(event);");
						tableRow.Attributes.Add("ondblclick", value);
						tableRow.Attributes.Add("onkeydown", "PickerResultsNameOnKeyDown(this, event,true);");
						tableRow.Attributes.Add("onfocus", "PickerResultsNameOnFocus(this, event, true);");
					}
					else
					{
						string value5 = base.PickerDialog.EditorControl.GenerateCallbackData(arrayList, append: false);
						tableRow.Attributes.Add("entityXml", value5);
						tableRow.Attributes.Add("onmousedown", "return singleselectevent(event);");
						tableRow.Attributes.Add("onclick", value2);
						tableRow.Attributes.Add("ondblclick", value3);
						tableRow.Attributes.Add("onkeydown", "PickerResultsNameOnKeyDown(this, event,false);");
						tableRow.Attributes.Add("onfocus", "PickerResultsNameOnFocus(this, event, false);");
					}
					tableRow.Attributes.Add("key", entity.Key);
					for (int i = 0; i < ColumnNames.Count; i++)
					{
						RenderRowColumn(row, i, tableRow);
					}
					table.Controls.Add(tableRow);
					num++;
				}
			}
			if (base.PickerDialog.Results.Rows.Count > 1)
			{
				tableRow = new TableRow();
				tableRow.CssClass = "ms-pickersearchsummarytr";
				tableRow.ID = "PickerSearchResultSummaryRow";
				TableCell tableCell2 = new TableCell();
				tableCell2.CssClass = "ms-descriptiontext";
				tableCell2.ColumnSpan = ColumnNames.Count;
				tableCell2.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(SPResource.GetString("PickerDialogFoundMatches", base.PickerDialog.Results.Rows.Count))));
				tableRow.Controls.Add(tableCell2);
				table.Controls.Add(tableRow);
			}
		}
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "__SELECTION__HELPER__", "\r\n                function " + SPHttpUtility.EcmaScriptStringLiteralEncode(base.PickerDialog.GetSelectedClientSideFunctionName) + "()\r\n                {\r\n                    var selKeys=new Array(selected.length);\r\n                    for(i=0;i<selected.length;i++)\r\n                    {\r\n                        var uniquekey=selected[i].getAttribute('key').toString();\r\n                        selKeys[i]=uniquekey;\r\n                    }\r\n                    return selKeys;\r\n                }\r\n");
		return table;
	}

	protected override void RenderRowColumn(DataRow row, int iColumn, Control parent)
	{
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-pb";
		tableCell.Attributes.Add("nowrap", "true");
		tableCell.Attributes.Add("UNSELECTABLE", "on");
		tableCell.Width = GetColumnWidth(iColumn);
		Literal literal = new Literal();
		Type dataType = base.PickerDialog.Results.Columns[iColumn].DataType;
		object obj = row[(string)ColumnNames[iColumn]];
		string text = ((!dataType.IsEnum || !Enum.IsDefined(dataType, obj)) ? SPHttpUtility.HtmlEncode(obj.ToString()) : SPHttpUtility.HtmlEncode(Enum.Format(dataType, obj, "G")));
		if (iColumn == 0 && !string.IsNullOrEmpty(m_nameOnClickScript))
		{
			string empty = string.Empty;
			empty = ((!base.PickerDialog.MultiSelect) ? "false" : "true");
			text = "<a href='javascript:' onfocus='PickerResultsNameOnFocus(this, event, " + empty + " );' onkeydown='PickerResultsNameOnKeyDown(this, event," + empty + ");' onclick='" + m_nameOnClickScript + "' id='resultTable_" + parent.ID + "_Link'><img width='1' height='1' border='0' src='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif ' alt='" + text + "'/></a>" + text;
		}
		literal.Text = text;
		tableCell.Controls.Add(literal);
		parent.Controls.Add(tableCell);
	}

	public override string GenerateResults()
	{
		Table table = CreateTable();
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		table.RenderControl(writer);
		return stringWriter.ToString();
	}
}
