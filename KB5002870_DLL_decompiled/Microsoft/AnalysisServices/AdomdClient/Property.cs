using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class Property : ISubordinateObject
{
	private DataRow dataRow;

	private DataColumn propColumn;

	private int propIndex;

	private object propertyParent;

	private int hashCode;

	private bool hashCodeCalculated;

	public string Name => propColumn.Caption;

	public object Value
	{
		get
		{
			object property = AdomdUtils.GetProperty(dataRow, propIndex);
			if (property is DBNull)
			{
				return null;
			}
			return property;
		}
	}

	public Type Type => FormattersHelpers.GetColumnType(propColumn);

	object ISubordinateObject.Parent => propertyParent;

	int ISubordinateObject.Ordinal => propIndex;

	Type ISubordinateObject.Type => typeof(Property);

	internal Property(DataRow dataRow, int propIndex, object propertyParent)
	{
		this.dataRow = dataRow;
		propColumn = this.dataRow.Table.Columns[propIndex];
		this.propIndex = propIndex;
		this.propertyParent = propertyParent;
	}

	public override string ToString()
	{
		return Name;
	}

	public override int GetHashCode()
	{
		if (!hashCodeCalculated)
		{
			hashCode = AdomdUtils.GetHashCode(this);
			hashCodeCalculated = true;
		}
		return hashCode;
	}

	public override bool Equals(object obj)
	{
		return AdomdUtils.Equals(this, obj as ISubordinateObject);
	}

	public static bool operator ==(Property o1, Property o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(Property o1, Property o2)
	{
		return !(o1 == o2);
	}
}
