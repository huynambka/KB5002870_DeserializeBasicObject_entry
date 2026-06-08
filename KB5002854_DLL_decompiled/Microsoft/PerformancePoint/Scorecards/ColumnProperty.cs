using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
internal class ColumnProperty : ICloneable, IDiffable
{
	private string propertyDisplayName;

	private string columnDisplayName;

	private ColumnPropertyType columnPropertyType;

	[XmlAttribute]
	public string PropertyDisplayName
	{
		get
		{
			return propertyDisplayName;
		}
		set
		{
			propertyDisplayName = value;
		}
	}

	[XmlAttribute]
	public string ColumnDisplayName
	{
		get
		{
			return columnDisplayName;
		}
		set
		{
			columnDisplayName = value;
		}
	}

	[XmlAttribute]
	public ColumnPropertyType ColumnPropertyType
	{
		get
		{
			return columnPropertyType;
		}
		set
		{
			columnPropertyType = value;
		}
	}

	public virtual object Clone()
	{
		ColumnProperty columnProperty = new ColumnProperty();
		columnProperty.CopyFrom(this);
		return columnProperty;
	}

	public virtual void CopyFrom(ColumnProperty columnProperty)
	{
		propertyDisplayName = columnProperty.propertyDisplayName;
		columnDisplayName = columnProperty.columnDisplayName;
		columnPropertyType = columnProperty.columnPropertyType;
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is ColumnProperty columnProperty))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, Helper.GetString("ColumnPropertyProperty_DisplayName", Helper.GetCurrentUICulture()), PropertyDisplayName, columnProperty.PropertyDisplayName);
		Helper.CheckDiff(diffCollection, Helper.GetString("ColumnProperty_DisplayName", Helper.GetCurrentUICulture()), ColumnDisplayName, columnProperty.ColumnDisplayName);
		Helper.CheckDiff(diffCollection, Helper.GetString("ColumnProperty_Type", Helper.GetCurrentUICulture()), ColumnPropertyType, columnProperty.ColumnPropertyType);
		return diffCollection;
	}
}
