using System;
using System.Data;
using System.Globalization;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal class ListViewRowProviderInterface : ListPartInterfaceBase, IRowProvider
{
	internal const string ListViewRowProviderId = "ListViewRowProvider_WPQ_";

	private string _rowSchemaXml;

	private string _rowDataXml;

	private DataTable dataTable;

	private static string _owsIDColName = "ID";

	private bool rowReadyFired;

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

	private RowProviderInitEventArgs InitArgs
	{
		get
		{
			if (rowProviderInitArgs != null)
			{
				return rowProviderInitArgs;
			}
			if (viewFieldsCache == null)
			{
				return null;
			}
			int num = viewFieldsCache.Count;
			int num2 = 0;
			if (num == 0)
			{
				return null;
			}
			foreach (string item in viewFieldsCache)
			{
				if (ListPartInterfaceBase.FieldShouldBeHidden(item))
				{
					num--;
				}
			}
			bool flag = NeedVirtualDocUrlField();
			rowProviderInitArgs = new RowProviderInitEventArgs();
			if (flag)
			{
				num++;
			}
			rowProviderInitArgs.FieldList = new string[num];
			rowProviderInitArgs.FieldDisplayList = new string[num];
			if (flag)
			{
				GetDocumentUrlFieldInfo(list, out var name, out var display);
				rowProviderInitArgs.FieldList[0] = name;
				rowProviderInitArgs.FieldDisplayList[0] = display;
				num2++;
			}
			foreach (string item2 in viewFieldsCache)
			{
				if (!ListPartInterfaceBase.FieldShouldBeHidden(item2))
				{
					SPField field = list.Fields.GetField(item2);
					rowProviderInitArgs.FieldList[num2] = field.InternalName;
					rowProviderInitArgs.FieldDisplayList[num2] = field.Title;
					num2++;
				}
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

	private bool NeedVirtualDocUrlField()
	{
		return list.BaseType == SPBaseType.DocumentLibrary;
	}

	public ListViewRowProviderInterface(WebPart parentWebPart)
	{
		if (parentWebPart != null)
		{
			myParentWebPart = parentWebPart;
			base.InterfaceName = "ListViewRowProvider_WPQ_";
			base.InterfaceType = "IRowProvider";
			base.InterfaceParameter = "ROWCONNECT";
			base.MenuName = WebPartPageResource.GetString("RowProviderMenuName");
			base.Description = WebPartPageResource.GetString("RowProviderDescription");
			maxConnections = -1;
		}
	}

	internal static void GetDocumentUrlFieldInfo(SPList list, out string name, out string display)
	{
		name = "";
		display = "";
		string format = WebPartPageResource.GetString("DocumentUrlExtraFieldId");
		int num = 0;
		while (string.IsNullOrEmpty(name) && num < 100)
		{
			string text = "";
			if (num > 0)
			{
				text = num.ToString(CultureInfo.InvariantCulture);
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "DocUrl {0}", new object[1] { text }).Trim();
			if (!list.Fields.ContainsField(text2))
			{
				name = text2;
			}
			display = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text }).Trim();
			foreach (SPField field in list.Fields)
			{
				if (field.Title == display)
				{
					name = "";
					break;
				}
			}
			num++;
		}
		if (num == 100 && string.IsNullOrEmpty(name))
		{
			throw new InvalidOperationException();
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
		string selectedID = ((ListViewWebPart)myParentWebPart).SelectedID;
		e.SelectionStatus = "None";
		e.Rows = null;
		if (this.dataTable != null && selectedID != null)
		{
			int num = this.dataTable.Rows.Count;
			if (num > 0)
			{
				e.Rows = new DataRow[1];
				while (num > 0)
				{
					num--;
					if (!(this.dataTable.Rows[num][_owsIDColName].ToString() == selectedID))
					{
						continue;
					}
					MatchViewToData(ref this.dataTable);
					e.SelectionStatus = "Standard";
					if (!NeedVirtualDocUrlField())
					{
						e.Rows[0] = this.dataTable.Rows[num];
						break;
					}
					DataTable dataTable = new DataTable();
					dataTable.Locale = this.dataTable.Locale;
					GetDocumentUrlFieldInfo(list, out var name, out var display);
					DataColumn dataColumn = new DataColumn(name, typeof(string));
					dataColumn.Caption = display;
					dataTable.Columns.Add(dataColumn);
					foreach (DataColumn column in this.dataTable.Columns)
					{
						DataColumn dataColumn3 = new DataColumn(column.ColumnName, column.DataType);
						dataColumn3.Caption = column.Caption;
						dataTable.Columns.Add(dataColumn3);
					}
					DataRow dataRow = dataTable.NewRow();
					if (!int.TryParse(selectedID, out var result))
					{
						throw new InvalidOperationException();
					}
					string text = base.List.ParentWeb.ServerRelativeUrl;
					if (!text.EndsWith("/"))
					{
						text += "/";
					}
					dataRow[0] = text + base.List.GetItemById(result).Url;
					for (int i = 1; i <= this.dataTable.Columns.Count; i++)
					{
						dataRow[i] = this.dataTable.Rows[num][i - 1];
					}
					e.Rows[0] = dataRow;
					break;
				}
			}
		}
		this.RowReady(this, e);
		rowReadyFired = true;
	}

	public override void EnsureNecessaryFields()
	{
		if (base.ConnectionCount == 1 && base.RunAt == ConnectionRunAt.Server)
		{
			((ListViewWebPart)myParentWebPart).ShowSelectFieldInView();
		}
	}
}
