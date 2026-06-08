using System;
using System.ComponentModel;
using System.Data;

namespace Microsoft.Office.Project.PWA.GridStructs;

internal sealed class XmlGridPropertyDescriptor : PropertyDescriptor
{
	private DataColumn column;

	public DataColumn Column => column;

	public override Type ComponentType => typeof(DataRowView);

	public override bool IsReadOnly => column.ReadOnly;

	public override Type PropertyType => column.DataType;

	public override bool IsBrowsable
	{
		get
		{
			if (column.ColumnMapping != MappingType.Hidden)
			{
				return base.IsBrowsable;
			}
			return false;
		}
	}

	public XmlGridPropertyDescriptor(DataColumn dataColumn)
		: base(dataColumn.ColumnName, null)
	{
		column = dataColumn;
	}

	public override bool Equals(object obj)
	{
		if (obj is XmlGridPropertyDescriptor)
		{
			XmlGridPropertyDescriptor xmlGridPropertyDescriptor = (XmlGridPropertyDescriptor)obj;
			return xmlGridPropertyDescriptor.Column == Column;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Column.GetHashCode();
	}

	public override bool CanResetValue(object component)
	{
		DataRowView dataRowView = (DataRowView)component;
		return dataRowView.Row[column] != DBNull.Value;
	}

	public override void ResetValue(object component)
	{
		DataRowView dataRowView = (DataRowView)component;
		dataRowView.Row[column] = DBNull.Value;
	}

	public override object GetValue(object component)
	{
		XmlGridRow xmlGridRow = (XmlGridRow)component;
		return xmlGridRow[column.ColumnName];
	}

	public override void SetValue(object component, object value)
	{
		XmlGridRow xmlGridRow = (XmlGridRow)component;
		xmlGridRow[column.ColumnName] = value;
	}

	public override bool ShouldSerializeValue(object component)
	{
		return false;
	}
}
