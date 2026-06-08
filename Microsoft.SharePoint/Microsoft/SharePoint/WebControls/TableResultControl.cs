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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F8A RID: 3978
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class TableResultControl : PickerResultControlBase
	{
		// Token: 0x1700317F RID: 12671
		// (get) Token: 0x0600A22E RID: 41518 RVA: 0x00419CE8 File Offset: 0x00417EE8
		public ArrayList ColumnNames
		{
			get
			{
				if ((ArrayList)this.ViewState["COLUMNNAMES"] == null)
				{
					this.ViewState["COLUMNNAMES"] = new ArrayList();
				}
				return (ArrayList)this.ViewState["COLUMNNAMES"];
			}
		}

		// Token: 0x17003180 RID: 12672
		// (get) Token: 0x0600A22F RID: 41519 RVA: 0x00419D38 File Offset: 0x00417F38
		public ArrayList ColumnDisplayNames
		{
			get
			{
				if ((ArrayList)this.ViewState["COLUMNDISPLAYNAMES"] == null)
				{
					this.ViewState["COLUMNDISPLAYNAMES"] = new ArrayList();
				}
				return (ArrayList)this.ViewState["COLUMNDISPLAYNAMES"];
			}
		}

		// Token: 0x17003181 RID: 12673
		// (get) Token: 0x0600A230 RID: 41520 RVA: 0x00419D88 File Offset: 0x00417F88
		public ArrayList ColumnWidths
		{
			get
			{
				if ((ArrayList)this.ViewState["COLUMNWIDTHS"] == null)
				{
					this.ViewState["COLUMNWIDTHS"] = new ArrayList();
				}
				return (ArrayList)this.ViewState["COLUMNWIDTHS"];
			}
		}

		// Token: 0x0600A231 RID: 41521 RVA: 0x00419DD8 File Offset: 0x00417FD8
		private Unit GetColumnWidth(int column)
		{
			if (this.m_columnWidths == null)
			{
				this.m_columnWidths = new Unit[this.ColumnWidths.Count];
				for (int i = 0; i < this.ColumnWidths.Count; i++)
				{
					this.m_columnWidths[i] = Unit.Parse((string)this.ColumnWidths[i], CultureInfo.InvariantCulture);
				}
			}
			return this.m_columnWidths[column];
		}

		// Token: 0x0600A232 RID: 41522 RVA: 0x00419E56 File Offset: 0x00418056
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderControl(HtmlTextWriter writer)
		{
			this.CreateTable().RenderControl(writer);
		}

		// Token: 0x0600A233 RID: 41523 RVA: 0x00419E64 File Offset: 0x00418064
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
			this.m_columnWidths = null;
			TableRow tableRow = new TableRow();
			tableRow.CssClass = "ms-pickerresultheadertr";
			foreach (object obj in this.ColumnDisplayNames)
			{
				string text = (string)obj;
				TableHeaderCell tableHeaderCell = new TableHeaderCell();
				tableHeaderCell.CssClass = "ms-ph";
				tableHeaderCell.Attributes.Add("UNSELECTABLE", "on");
				Literal literal = new Literal();
				literal.Text = SPHttpUtility.HtmlEncode(text);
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
				tableCell.ColumnSpan = this.ColumnDisplayNames.Count;
				Literal literal2 = new Literal();
				literal2.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("PikcerEmptyResultText", new object[0]));
				tableCell.Controls.Add(literal2);
				tableRow.Controls.Add(tableCell);
				table.Controls.Add(tableRow);
			}
			else
			{
				int num = 0;
				string text2 = "PickerResultsMultiSelectOnDblClick(this);";
				string text3 = "PickerResultsSingleSelectOnClick(this);";
				string text4 = "PickerResultsSingleSelectOnDblClick(this);";
				if (base.PickerDialog.MultiSelect)
				{
					this.m_nameOnClickScript = "return PickerResultsMultiSelectOnNameClick(this, event);";
				}
				else
				{
					this.m_nameOnClickScript = "return PickerResultsSingleSelectOnNameClick(this, event);";
				}
				foreach (object obj2 in base.PickerDialog.Results.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					PickerEntity entity = base.PickerDialog.QueryControl.GetEntity(dataRow);
					if (entity != null)
					{
						tableRow = new TableRow();
						tableRow.ID = string.Format(CultureInfo.InvariantCulture, "row{0}", new object[] { num });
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
							string text5 = base.PickerDialog.EditorControl.GenerateCallbackData(arrayList, true);
							tableRow.Attributes.Add("entityXml", text5);
							tableRow.Attributes.Add("onmousedown", "return multiselectevent(event);");
							tableRow.Attributes.Add("ondblclick", text2);
							tableRow.Attributes.Add("onkeydown", "PickerResultsNameOnKeyDown(this, event,true);");
							tableRow.Attributes.Add("onfocus", "PickerResultsNameOnFocus(this, event, true);");
						}
						else
						{
							string text6 = base.PickerDialog.EditorControl.GenerateCallbackData(arrayList, false);
							tableRow.Attributes.Add("entityXml", text6);
							tableRow.Attributes.Add("onmousedown", "return singleselectevent(event);");
							tableRow.Attributes.Add("onclick", text3);
							tableRow.Attributes.Add("ondblclick", text4);
							tableRow.Attributes.Add("onkeydown", "PickerResultsNameOnKeyDown(this, event,false);");
							tableRow.Attributes.Add("onfocus", "PickerResultsNameOnFocus(this, event, false);");
						}
						tableRow.Attributes.Add("key", entity.Key);
						for (int i = 0; i < this.ColumnNames.Count; i++)
						{
							this.RenderRowColumn(dataRow, i, tableRow);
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
					tableCell2.ColumnSpan = this.ColumnNames.Count;
					tableCell2.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(SPResource.GetString("PickerDialogFoundMatches", new object[] { base.PickerDialog.Results.Rows.Count }))));
					tableRow.Controls.Add(tableCell2);
					table.Controls.Add(tableRow);
				}
			}
			SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), "__SELECTION__HELPER__", "\r\n                function " + SPHttpUtility.EcmaScriptStringLiteralEncode(base.PickerDialog.GetSelectedClientSideFunctionName) + "()\r\n                {\r\n                    var selKeys=new Array(selected.length);\r\n                    for(i=0;i<selected.length;i++)\r\n                    {\r\n                        var uniquekey=selected[i].getAttribute('key').toString();\r\n                        selKeys[i]=uniquekey;\r\n                    }\r\n                    return selKeys;\r\n                }\r\n");
			return table;
		}

		// Token: 0x0600A234 RID: 41524 RVA: 0x0041A3F8 File Offset: 0x004185F8
		protected override void RenderRowColumn(DataRow row, int iColumn, Control parent)
		{
			TableCell tableCell = new TableCell();
			tableCell.CssClass = "ms-pb";
			tableCell.Attributes.Add("nowrap", "true");
			tableCell.Attributes.Add("UNSELECTABLE", "on");
			tableCell.Width = this.GetColumnWidth(iColumn);
			Literal literal = new Literal();
			Type dataType = base.PickerDialog.Results.Columns[iColumn].DataType;
			object obj = row[(string)this.ColumnNames[iColumn]];
			string text;
			if (dataType.IsEnum && Enum.IsDefined(dataType, obj))
			{
				text = SPHttpUtility.HtmlEncode(Enum.Format(dataType, obj, "G"));
			}
			else
			{
				text = SPHttpUtility.HtmlEncode(obj.ToString());
			}
			if (iColumn == 0 && !string.IsNullOrEmpty(this.m_nameOnClickScript))
			{
				string text2 = string.Empty;
				if (base.PickerDialog.MultiSelect)
				{
					text2 = "true";
				}
				else
				{
					text2 = "false";
				}
				text = string.Concat(new string[]
				{
					"<a href='javascript:' onfocus='PickerResultsNameOnFocus(this, event, ",
					text2,
					" );' onkeydown='PickerResultsNameOnKeyDown(this, event,",
					text2,
					");' onclick='",
					this.m_nameOnClickScript,
					"' id='resultTable_",
					parent.ID,
					"_Link'><img width='1' height='1' border='0' src='/",
					SPUtility.ContextLayoutsFolder,
					"/images/blank.gif ' alt='",
					text,
					"'/></a>",
					text
				});
			}
			literal.Text = text;
			tableCell.Controls.Add(literal);
			parent.Controls.Add(tableCell);
		}

		// Token: 0x0600A235 RID: 41525 RVA: 0x0041A5A0 File Offset: 0x004187A0
		public override string GenerateResults()
		{
			Table table = this.CreateTable();
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			table.RenderControl(htmlTextWriter);
			return stringWriter.ToString();
		}

		// Token: 0x04005D30 RID: 23856
		private const string strColumnNames = "COLUMNNAMES";

		// Token: 0x04005D31 RID: 23857
		private const string strColumnDisplayNames = "COLUMNDISPLAYNAMES";

		// Token: 0x04005D32 RID: 23858
		private const string strColumnWidths = "COLUMNWIDTHS";

		// Token: 0x04005D33 RID: 23859
		private const string ResultTableId = "resultTable";

		// Token: 0x04005D34 RID: 23860
		private Unit[] m_columnWidths;

		// Token: 0x04005D35 RID: 23861
		private string m_nameOnClickScript;
	}
}
