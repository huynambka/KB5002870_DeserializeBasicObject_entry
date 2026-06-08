using System;
using System.Data;
using System.Globalization;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal class ListFormRowProviderInterface : ListPartInterfaceBase, IRowProvider
{
	private string _rowSchemaXml;

	private string _rowDataXml;

	private SPContext _itemContext;

	private DataTable dataTable;

	private bool rowReadyFired;

	private bool m_idFieldFound;

	private RowProviderInitEventArgs rowProviderInitArgs;

	public string RowSchemaXml
	{
		get
		{
			return _rowSchemaXml;
		}
		set
		{
			_rowSchemaXml = value;
		}
	}

	public string RowDataXml
	{
		get
		{
			return _rowDataXml;
		}
		set
		{
			_rowDataXml = value;
		}
	}

	public SPContext ItemContext
	{
		get
		{
			return _itemContext;
		}
		set
		{
			_itemContext = value;
		}
	}

	private RowProviderInitEventArgs InitArgs
	{
		get
		{
			if (rowProviderInitArgs != null)
			{
				return rowProviderInitArgs;
			}
			int num = ItemContext.Fields.Count;
			int num2 = 0;
			if (num == 0)
			{
				return null;
			}
			rowProviderInitArgs = new RowProviderInitEventArgs();
			foreach (SPField field in ItemContext.Fields)
			{
				if (field.InternalName == "ID")
				{
					m_idFieldFound = true;
					break;
				}
			}
			if (!m_idFieldFound)
			{
				num++;
			}
			rowProviderInitArgs.FieldList = new string[num];
			rowProviderInitArgs.FieldDisplayList = new string[num];
			if (!m_idFieldFound)
			{
				rowProviderInitArgs.FieldList[num2] = "ID";
				rowProviderInitArgs.FieldDisplayList[num2] = "ID";
				num2++;
			}
			foreach (SPField field2 in ItemContext.Fields)
			{
				rowProviderInitArgs.FieldList[num2] = field2.InternalName;
				rowProviderInitArgs.FieldDisplayList[num2] = field2.Title;
				num2++;
			}
			return rowProviderInitArgs;
		}
	}

	public event RowProviderInitEventHandler RowProviderInit;

	public event RowReadyEventHandler RowReady;

	public void SetDataTable(DataTable dt)
	{
		dataTable = dt;
	}

	public ListFormRowProviderInterface(WebPart parentWebPart)
	{
		if (parentWebPart != null)
		{
			myParentWebPart = parentWebPart;
			base.InterfaceName = "ListFormRowProvider_WPQ_";
			base.InterfaceType = "IRowProvider";
			base.InterfaceParameter = "ROWCONNECT";
			base.MenuName = WebPartPageResource.GetString("RowProviderMenuName");
			base.Description = WebPartPageResource.GetString("RowProviderDescription");
			maxConnections = -1;
		}
	}

	public override InitEventArgs GetInitEventArgs()
	{
		return InitArgs;
	}

	public override void FireInitIfAppropriate()
	{
		if (base.ConnectionCount > 0 && base.RunAt == ConnectionRunAt.Server)
		{
			this.RowProviderInit(this, InitArgs);
		}
	}

	public override void FireMainIfAppropriate()
	{
		if (base.ConnectionCount <= 0 || base.RunAt != ConnectionRunAt.Server || rowReadyFired)
		{
			return;
		}
		RowReadyEventArgs e = new RowReadyEventArgs();
		e.SelectionStatus = "Standard";
		e.Rows = new DataRow[1];
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		if (!m_idFieldFound)
		{
			DataColumn column = new DataColumn("ID");
			dataTable.Columns.Add(column);
		}
		for (int i = 0; i < ItemContext.Fields.Count; i++)
		{
			DataColumn column2 = new DataColumn(ItemContext.Fields[i].InternalName);
			dataTable.Columns.Add(column2);
		}
		DataRow dataRow = dataTable.NewRow();
		int num = 0;
		if (!m_idFieldFound)
		{
			dataRow[num] = ItemContext.ItemId;
			num++;
		}
		foreach (SPField field in ItemContext.Fields)
		{
			Guid id = field.Id;
			dataRow[num] = ItemContext.ListItem[id];
			num++;
		}
		e.Rows[0] = dataRow;
		this.RowReady(this, e);
		rowReadyFired = true;
	}
}
