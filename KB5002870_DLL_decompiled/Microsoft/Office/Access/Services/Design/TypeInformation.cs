using System.Data;
using Microsoft.Office.Access.Services.Design.Schema;

namespace Microsoft.Office.Access.Services.Design;

internal struct TypeInformation
{
	public SqlDbType Type;

	public string WidthString;

	public bool IsImage;

	public TypeInformation(SqlDbType varType)
	{
		Type = varType;
		WidthString = SqlUtil.GetWidthStringForSqlDbType(varType);
		IsImage = false;
		SetImageInfo();
	}

	public TypeInformation(SqlDbType varType, string varWidth)
	{
		Type = varType;
		WidthString = varWidth;
		IsImage = false;
		SetImageInfo();
	}

	public TypeInformation(Column column)
	{
		Type = column.SqlType;
		IsImage = false;
		WidthString = ((column.ComputedValue != null) ? Column.DefaultColumnWidth(Type) : column.ColumnWidthString);
		IsImage = column.Properties.Image;
		SetImageInfo();
	}

	public override string ToString()
	{
		return Type.ToString() + WidthString;
	}

	public void SetImageInfo()
	{
		if (Type == SqlDbType.Image)
		{
			IsImage = true;
			Type = SqlDbType.Int;
		}
	}
}
