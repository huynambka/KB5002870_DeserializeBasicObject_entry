using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class DataColumnMapping : ICloneable
{
	private string keyColumnName;

	private string uniqueName;

	private string sourceColumnName;

	private string friendlyColumnName;

	private MappedColumnTypes columnType;

	private FactAggregations factAggregation;

	private MappedColumnDataTypes columnDataType;

	[XmlAttribute]
	public string UniqueName
	{
		get
		{
			return uniqueName;
		}
		set
		{
			uniqueName = value;
		}
	}

	[XmlAttribute]
	public string KeyColumnName
	{
		get
		{
			return keyColumnName;
		}
		set
		{
			keyColumnName = value;
		}
	}

	[XmlAttribute]
	public string SourceColumnName
	{
		get
		{
			return sourceColumnName;
		}
		set
		{
			sourceColumnName = value;
		}
	}

	[XmlAttribute]
	public string FriendlyColumnName
	{
		get
		{
			return friendlyColumnName;
		}
		set
		{
			friendlyColumnName = value;
		}
	}

	[XmlAttribute]
	public MappedColumnTypes ColumnType
	{
		get
		{
			return columnType;
		}
		set
		{
			columnType = value;
		}
	}

	[XmlAttribute]
	public FactAggregations FactAggregation
	{
		get
		{
			return factAggregation;
		}
		set
		{
			factAggregation = value;
		}
	}

	[XmlAttribute]
	public MappedColumnDataTypes ColumnDataType
	{
		get
		{
			return columnDataType;
		}
		set
		{
			columnDataType = value;
		}
	}

	public DataColumnMapping(DataColumnMapping dataColumnMapping)
	{
		if (dataColumnMapping == null)
		{
			throw new ArgumentNullException("dataColumnMapping");
		}
		columnDataType = dataColumnMapping.columnDataType;
		columnType = dataColumnMapping.columnType;
		factAggregation = dataColumnMapping.factAggregation;
		friendlyColumnName = dataColumnMapping.friendlyColumnName;
		sourceColumnName = dataColumnMapping.sourceColumnName;
		keyColumnName = dataColumnMapping.keyColumnName;
		uniqueName = dataColumnMapping.uniqueName;
	}

	public virtual object Clone()
	{
		return new DataColumnMapping(this);
	}

	public DataColumnMapping()
	{
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		DataColumnMapping dataColumnMapping = (DataColumnMapping)obj;
		if (dataColumnMapping == null)
		{
			return false;
		}
		if (uniqueName == dataColumnMapping.UniqueName && keyColumnName == dataColumnMapping.KeyColumnName && sourceColumnName == dataColumnMapping.SourceColumnName && friendlyColumnName == dataColumnMapping.FriendlyColumnName && columnType == dataColumnMapping.ColumnType && factAggregation == dataColumnMapping.FactAggregation && columnDataType == dataColumnMapping.ColumnDataType)
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
