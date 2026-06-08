using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.SiteRetention.WebControls;

[DefaultProperty("Text")]
[ToolboxData("<{0}:TableViewerControl runat=server></{0}:TableViewerControl>")]
public class TableViewerControl : WebControl, INamingContainer
{
	private const string Add = "0";

	private const string Update = "1";

	private const string Delete = "2";

	private const string NewItemIdPrefix = "NEW";

	private const string TableDataAttr = "TableData";

	private const string TransactionLogAttr = "TransactionLogId";

	private const string CellClassName = "CellClass";

	private const string RowIdAttr = "RowId";

	private const string ColumnValueAttr = "ColumnValue";

	private const string NoItemsMessageId = "noItemsMessageId";

	private const char ColumnTypeDelimiter = ',';

	private HiddenField m_tableUpdates;

	private HtmlTable m_dataTable;

	private ITableViewerData m_data;

	public ITableViewerData Data
	{
		get
		{
			return m_data;
		}
		set
		{
			m_data = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Page.IsPostBack)
		{
			TransactionLogItem[] itemUpdates = GetItemUpdates();
			TransactionLogItem[] array = itemUpdates;
			foreach (TransactionLogItem transactionLogItem in array)
			{
				if (transactionLogItem.logType == TransactionLogItemType.Add)
				{
					Data.AddRow(transactionLogItem.id, transactionLogItem.values);
					continue;
				}
				if (transactionLogItem.logType == TransactionLogItemType.Update)
				{
					Data.UpdateRow(transactionLogItem.id, transactionLogItem.values);
					continue;
				}
				if (transactionLogItem.logType == TransactionLogItemType.Remove)
				{
					Data.RemoveRow(transactionLogItem.id);
					continue;
				}
				throw new InvalidOperationException("malformed tableviewer log: unrecognized row operation");
			}
		}
		m_dataTable = new HtmlTable();
		m_dataTable.Attributes["Class"] = "retention-scope tableViewer-table ms-listviewtable ms-webpart-chrome";
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		htmlTableRow.Attributes["Class"] = "tableViewer-Header ms-viewheadertr ms-vhltr";
		IEnumerator<TableViewerHeader> enumerator = Data.Headers.GetEnumerator();
		for (int j = 0; j < Data.Columns; j++)
		{
			if (!enumerator.MoveNext())
			{
				throw new InvalidOperationException("ITableViewerData.Headers does not have same number of columns as the ITableViewerData");
			}
			HtmlTableCell htmlTableCell = new HtmlTableCell("TH");
			htmlTableCell.Attributes["class"] = "ms-vh2";
			if (!string.IsNullOrEmpty(enumerator.Current.Class))
			{
				System.Web.UI.AttributeCollection attributes;
				(attributes = htmlTableCell.Attributes)["class"] = attributes["class"] + " " + enumerator.Current.Class;
			}
			if (!string.IsNullOrEmpty(enumerator.Current.CellClass))
			{
				htmlTableCell.Attributes["CellClass"] = enumerator.Current.CellClass;
			}
			htmlTableCell.InnerText = enumerator.Current.Caption;
			htmlTableRow.Cells.Add(htmlTableCell);
		}
		m_dataTable.Rows.Add(htmlTableRow);
		IEnumerator<ITableViewerRow> enumerator2 = Data.Rows.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			HtmlTableRow htmlTableRow2 = new HtmlTableRow();
			htmlTableRow2.Attributes["onclick"] = "SiteRetention.TableViewer.selectRow(event.currentTarget || event.srcElement)";
			htmlTableRow2.Attributes["RowId"] = enumerator2.Current.Id.ToString(CultureInfo.InvariantCulture);
			htmlTableRow2.Attributes["class"] += " ms-itmHoverEnabled ms-itmhover";
			if (m_dataTable.Rows.Count % 2 == 0)
			{
				htmlTableRow2.Attributes["Class"] += " ms-alternating";
			}
			IEnumerator<string> enumerator3 = enumerator2.Current.Data.GetEnumerator();
			IEnumerator<string> enumerator4 = enumerator2.Current.DisplayValues.GetEnumerator();
			for (int k = 0; k < Data.Columns; k++)
			{
				if (!enumerator3.MoveNext() || !enumerator4.MoveNext())
				{
					throw new InvalidOperationException("ITableViewerRow does not have same number of columns as the ITableViewerData");
				}
				HtmlTableCell htmlTableCell2 = new HtmlTableCell("TD");
				htmlTableCell2.InnerText = enumerator4.Current;
				htmlTableCell2.Attributes["ColumnValue"] = enumerator3.Current;
				string text = htmlTableRow.Cells[k].Attributes["CellClass"];
				htmlTableCell2.Attributes["class"] = "ms-cellstyle ms-vb2";
				if (!string.IsNullOrEmpty(text))
				{
					System.Web.UI.AttributeCollection attributes2;
					(attributes2 = htmlTableCell2.Attributes)["class"] = attributes2["class"] + " " + text;
				}
				if (htmlTableRow2.Cells.Count == Data.Columns - 1)
				{
					htmlTableCell2.Attributes["class"] += " ms-vb-lastCell";
				}
				htmlTableRow2.Cells.Add(htmlTableCell2);
			}
			m_dataTable.Rows.Add(htmlTableRow2);
		}
		Controls.Add(m_dataTable);
		base.Attributes["TableData"] = m_dataTable.ClientID;
		Controls.Add(CreateNoItemsMessage(m_dataTable.Rows.Count > 1));
		CssRegistration.Register("ediscovery.css");
	}

	private TransactionLogItem[] GetItemUpdates()
	{
		using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(m_tableUpdates.Value));
		return (TransactionLogItem[])new DataContractJsonSerializer(typeof(TransactionLogItem[])).ReadObject(stream);
	}

	private static Control CreateNoItemsMessage(bool hide)
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlGenericControl.ID = "noItemsMessageId";
		htmlGenericControl.ClientIDMode = ClientIDMode.Static;
		htmlGenericControl.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionTableViewerNoRulesMessage;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		HtmlGenericControl htmlGenericControl2 = htmlGenericControl;
		htmlGenericControl2.Attributes["class"] = "ms-textLarge retention-smallSection" + (hide ? " ms-hide" : "");
		return htmlGenericControl2;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		m_tableUpdates = new HiddenField();
		m_tableUpdates.Value = "[]";
		Controls.Add(m_tableUpdates);
		base.Attributes["TransactionLogId"] = m_tableUpdates.ClientID;
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterOnDemand(Page, "SP.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "SiteRetention.TableViewer.js", false);
		base.OnPreRender(e);
	}
}
