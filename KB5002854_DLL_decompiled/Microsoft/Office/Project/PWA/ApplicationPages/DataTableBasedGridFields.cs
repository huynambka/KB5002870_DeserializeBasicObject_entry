using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Conversion;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class DataTableBasedGridFields
{
	private string[] dataOnlyColumns;

	private string[] nonVisibleGridColumns;

	private Dictionary<string, int> columnWidthMap;

	private IDictionary<Type, ConversionType> _convTypeMap = new Dictionary<Type, ConversionType>
	{
		{
			typeof(Guid),
			ConversionType.String
		},
		{
			typeof(string),
			ConversionType.String
		},
		{
			typeof(bool),
			ConversionType.String
		},
		{
			typeof(int),
			ConversionType.Number
		}
	};

	protected string[] DataOnlyColumns => dataOnlyColumns;

	protected string[] NonVisibleGridColumns => nonVisibleGridColumns;

	protected Dictionary<string, int> ColumnWidthMap => columnWidthMap;

	protected IDictionary<Type, ConversionType> ConvTypeMap => _convTypeMap;

	protected virtual int DefaultColumnWidth => 0;

	protected DataTableBasedGridFields(string[] dataOnlyColumnNames, Dictionary<string, int> columnWidths)
	{
		dataOnlyColumns = dataOnlyColumnNames;
		nonVisibleGridColumns = dataOnlyColumns;
		columnWidthMap = columnWidths;
	}

	protected DataTableBasedGridFields(string[] dataOnlyColumnNames, string[] nonVisibleGridColumnNames, Dictionary<string, int> columnWidths)
	{
		dataOnlyColumns = dataOnlyColumnNames;
		nonVisibleGridColumns = nonVisibleGridColumnNames;
		columnWidthMap = columnWidths;
	}

	protected int ColumnWidth(string columnName)
	{
		if (!ColumnWidthMap.TryGetValue(columnName, out var value))
		{
			return DefaultColumnWidth;
		}
		return value;
	}

	protected bool IsDataOnlyColumn(string columnName)
	{
		string[] array = DataOnlyColumns;
		if (array != null && array.Length > 0)
		{
			string[] array2 = array;
			foreach (string value in array2)
			{
				if (columnName.Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected bool IsNonVisibleColumn(string columnName)
	{
		string[] array = NonVisibleGridColumns;
		if (array != null && array.Length > 0)
		{
			string[] array2 = array;
			foreach (string value in array2)
			{
				if (columnName.Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	public IList<GridField> GetGridFields(PJContext pjContext, DataTable table)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		List<GridField> list = new List<GridField>();
		TextConverter tc = new TextConverter(pjContext);
		IEnumerator enumerator = table.Columns.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ValueLocalizer val = null;
				DataColumn dc = (DataColumn)enumerator.Current;
				GridField val2 = new GridField();
				val2.FieldKey = dc.ColumnName;
				val2.SerializeDataValue = true;
				val2.PropertyTypeId = ConvTypeMap[dc.DataType].ToString();
				if (!IsDataOnlyColumn(dc.ColumnName))
				{
					val2.SerializeLocalizedValue = true;
					if (val == null)
					{
						val = (ValueLocalizer)((DataRow row, object toConvert) => tc.ToString(ConvTypeMap[dc.DataType], toConvert));
					}
					val2.Localizer = val;
				}
				val2.EditMode = (EditMode)0;
				list.Add(val2);
			}
			return list;
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	public IList<GridColumn> GetGridColumns(DataTable table)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		foreach (DataColumn column in table.Columns)
		{
			if (!IsNonVisibleColumn(column.ColumnName))
			{
				GridColumn val = new GridColumn();
				val.FieldKey = column.ColumnName;
				val.IsHidable = true;
				val.IsResizable = true;
				val.IsVisible = !column.ColumnName.Equals("UID", StringComparison.OrdinalIgnoreCase);
				((BaseGridColumn)val).Width = ColumnWidth(column.ColumnName);
				((BaseGridColumn)val).Name = column.Caption;
				list.Add(val);
			}
		}
		return list;
	}
}
