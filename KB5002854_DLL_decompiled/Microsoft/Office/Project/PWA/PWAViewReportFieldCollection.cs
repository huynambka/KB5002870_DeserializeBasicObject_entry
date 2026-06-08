using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PWAViewReportFieldCollection : List<PWAViewReportField>
{
	private static Dictionary<Type, int> _typeNumberMapping;

	protected static Dictionary<Type, int> TypeNumberMapping
	{
		get
		{
			if (_typeNumberMapping == null)
			{
				_typeNumberMapping = new Dictionary<Type, int>();
				_typeNumberMapping[typeof(string)] = 21;
				_typeNumberMapping[typeof(Guid)] = 42;
				_typeNumberMapping[typeof(DateTime)] = 4;
				_typeNumberMapping[typeof(bool)] = 17;
				_typeNumberMapping[typeof(short)] = 15;
				_typeNumberMapping[typeof(int)] = 15;
				_typeNumberMapping[typeof(long)] = 15;
				_typeNumberMapping[typeof(double)] = 15;
			}
			return _typeNumberMapping;
		}
	}

	public PWAViewReportFieldCollection(PWAViewReportField[] items)
		: base((IEnumerable<PWAViewReportField>)items)
	{
	}

	public PWAViewReportFieldCollection(DataColumnCollection dc)
		: this(CreateItemsFromColumns(dc))
	{
	}

	private static PWAViewReportField[] CreateItemsFromColumns(DataColumnCollection cols)
	{
		PWAViewReportField[] array = new PWAViewReportField[cols.Count];
		int num = 0;
		foreach (DataColumn col in cols)
		{
			PWAViewReportField pWAViewReportField = new PWAViewReportField();
			pWAViewReportField.ConvType = (TypeNumberMapping.ContainsKey(col.DataType) ? TypeNumberMapping[col.DataType] : 0);
			pWAViewReportField.Name = col.Caption;
			pWAViewReportField.SQLName = col.ColumnName;
			pWAViewReportField.Width = 100;
			array[num++] = pWAViewReportField;
		}
		return array;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return PWAViewManager.GenerateFieldListForAXGrid(ToArray(), showOutlineColumnAsLink: false, null);
	}

	public DataSet GenerateFieldTypeMap()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("FieldId");
		dataTable.Columns.Add("Type");
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				PWAViewReportField current = enumerator.Current;
				if (current != null)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["FieldId"] = current.SQLName;
					dataRow["Type"] = current.ConvType;
					dataTable.Rows.Add(dataRow);
				}
			}
		}
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		dataSet.Tables.Add(dataTable);
		return dataSet;
	}
}
