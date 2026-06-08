using System;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningModelColumn : IAdomdBaseObject, IMetadataObject
{
	private BaseObjectData baseData;

	private PropertyCollection propertiesCollection;

	private MiningModelColumnCollection columns;

	private MiningValueCollection values;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string miningModelColumnNameColumn = "COLUMN_NAME";

	internal static string miningModelColumnModelingFlag = "MODELING_FLAG";

	internal static string isInputColumn = "IS_INPUT";

	internal static string isPredictableColumn = "IS_PREDICTABLE";

	private static string contentColumn = "CONTENT_TYPE";

	private static string dataTypeColumn = "DATA_TYPE";

	private static string containingColumn = "CONTAINING_COLUMN";

	private static string descriptionColumn = "DESCRIPTION";

	private static string distributionColumn = "DISTRIBUTION";

	private static string isRelatedToKeyColumn = "IS_RELATED_TO_KEY";

	private static string relatedAttributeColumn = "RELATED_ATTRIBUTE";

	private static string isProcessedColumn = "IS_POPULATED";

	private static string predictionScoreColumn = "PREDICTION_SCORE";

	private static string sourceColumn = "SOURCE_COLUMN";

	private static string filterColumn = "FILTER";

	public string Name => AdomdUtils.GetProperty(MiningModelColumnRow, miningModelColumnNameColumn).ToString();

	public string FullyQualifiedName
	{
		get
		{
			if (ContainingColumn.Length == 0)
			{
				return "[" + Name + "]";
			}
			return "[" + ContainingColumn + "].[" + Name + "]";
		}
	}

	public string Flags => AdomdUtils.GetProperty(MiningModelColumnRow, miningModelColumnModelingFlag).ToString();

	public string Description => AdomdUtils.GetProperty(MiningModelColumnRow, descriptionColumn).ToString();

	public MiningColumnDistribution Distribution
	{
		get
		{
			string strDist = AdomdUtils.GetProperty(MiningModelColumnRow, distributionColumn).ToString();
			return DistributionFromString(strDist);
		}
	}

	public bool IsInput => Convert.ToBoolean(AdomdUtils.GetProperty(MiningModelColumnRow, isInputColumn), CultureInfo.InvariantCulture);

	public bool IsPredictable => Convert.ToBoolean(AdomdUtils.GetProperty(MiningModelColumnRow, isPredictableColumn), CultureInfo.InvariantCulture);

	public bool IsTable
	{
		get
		{
			if (Type == MiningColumnType.Table)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsRelatedToKey => Convert.ToBoolean(AdomdUtils.GetProperty(MiningModelColumnRow, isRelatedToKeyColumn), CultureInfo.InvariantCulture);

	public string RelatedAttribute => AdomdUtils.GetProperty(MiningModelColumnRow, relatedAttributeColumn).ToString();

	public string Content => AdomdUtils.GetProperty(MiningModelColumnRow, contentColumn).ToString();

	public MiningColumnType Type
	{
		get
		{
			uint type = Convert.ToUInt32(AdomdUtils.GetProperty(MiningModelColumnRow, dataTypeColumn).ToString(), 10);
			return DBTYPEToMiningColumnType(type);
		}
	}

	public string ContainingColumn => AdomdUtils.GetProperty(MiningModelColumnRow, containingColumn).ToString();

	public string UniqueName => ((IAdomdBaseObject)this).InternalUniqueName;

	public bool IsProcessed => Convert.ToBoolean(AdomdUtils.GetProperty(MiningModelColumnRow, isProcessedColumn), CultureInfo.InvariantCulture);

	public DateTime LastUpdated => ParentMiningModel.LastUpdated;

	public DateTime LastProcessed => ParentMiningModel.LastProcessed;

	public double PredictionScore => Convert.ToDouble(AdomdUtils.GetProperty(MiningModelColumnRow, predictionScoreColumn), CultureInfo.InvariantCulture);

	public string StructureColumn => AdomdUtils.GetProperty(MiningModelColumnRow, sourceColumn).ToString();

	public string Filter => AdomdUtils.GetProperty(MiningModelColumnRow, filterColumn).ToString();

	public MiningModel ParentMiningModel
	{
		get
		{
			object parentObject = baseData.ParentObject;
			if (parentObject is MiningModel)
			{
				return (MiningModel)parentObject;
			}
			if (parentObject is MiningModelColumn)
			{
				MiningModelColumn miningModelColumn = (MiningModelColumn)parentObject;
				return miningModelColumn.ParentMiningModel;
			}
			return null;
		}
	}

	public object Parent => baseData.ParentObject;

	public MiningModelColumnCollection Columns => columns;

	public MiningValueCollection Values
	{
		get
		{
			if (values == null)
			{
				values = new MiningValueCollection(this);
			}
			return values;
		}
	}

	public PropertyCollection Properties
	{
		get
		{
			if (propertiesCollection == null)
			{
				propertiesCollection = new PropertyCollection(MiningModelColumnRow, this);
			}
			return propertiesCollection;
		}
	}

	AdomdConnection IAdomdBaseObject.Connection => baseData.Connection;

	bool IAdomdBaseObject.IsMetadata
	{
		get
		{
			return baseData.IsMetadata;
		}
		set
		{
			baseData.IsMetadata = value;
		}
	}

	object IAdomdBaseObject.MetadataData
	{
		get
		{
			return baseData.MetadataData;
		}
		set
		{
			baseData.MetadataData = value;
		}
	}

	IAdomdBaseObject IAdomdBaseObject.ParentObject
	{
		get
		{
			return baseData.ParentObject;
		}
		set
		{
			baseData.ParentObject = value;
		}
	}

	string IAdomdBaseObject.CubeName => baseData.ParentObject.CubeName;

	SchemaObjectType IAdomdBaseObject.SchemaObjectType => SchemaObjectType.ObjectTypeMiningModelColumn;

	string IAdomdBaseObject.InternalUniqueName => AdomdUtils.GetProperty(MiningModelColumnRow, miningModelColumnNameColumn).ToString();

	AdomdConnection IMetadataObject.Connection => baseData.Connection;

	string IMetadataObject.Catalog => baseData.Catalog;

	string IMetadataObject.SessionId => baseData.SessionID;

	string IMetadataObject.CubeName => ((IAdomdBaseObject)this).CubeName;

	string IMetadataObject.UniqueName => UniqueName;

	Type IMetadataObject.Type => typeof(MiningModelColumn);

	internal DataRow MiningModelColumnRow => (DataRow)baseData.MetadataData;

	internal static MiningColumnType DBTYPEToMiningColumnType(uint type)
	{
		MiningColumnType result = MiningColumnType.Missing;
		switch (type)
		{
		case 0u:
			result = MiningColumnType.Missing;
			break;
		case 20u:
			result = MiningColumnType.Long;
			break;
		case 11u:
			result = MiningColumnType.Boolean;
			break;
		case 130u:
			result = MiningColumnType.Text;
			break;
		case 5u:
			result = MiningColumnType.Double;
			break;
		case 7u:
			result = MiningColumnType.Date;
			break;
		case 136u:
			result = MiningColumnType.Table;
			break;
		}
		return result;
	}

	internal MiningModelColumn(AdomdConnection connection, DataRow miningModelColumnRow, IAdomdBaseObject parentObject, string catalog, string sessionId)
	{
		baseData = new BaseObjectData(connection, isMetadata: true, null, miningModelColumnRow, parentObject, null, catalog, sessionId);
		columns = new MiningModelColumnCollection(connection, this);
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
		return AdomdUtils.Equals(this, obj as IMetadataObject);
	}

	public static bool operator ==(MiningModelColumn o1, MiningModelColumn o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(MiningModelColumn o1, MiningModelColumn o2)
	{
		return !(o1 == o2);
	}

	internal static MiningColumnDistribution DistributionFromString(string strDist)
	{
		if (string.Compare(strDist, "Normal", StringComparison.Ordinal) == 0)
		{
			return MiningColumnDistribution.Normal;
		}
		if (string.Compare(strDist, "Missing", StringComparison.Ordinal) == 0 || strDist.Length == 0)
		{
			return MiningColumnDistribution.Missing;
		}
		if (string.Compare(strDist, "Uniform", StringComparison.Ordinal) == 0)
		{
			return MiningColumnDistribution.Uniform;
		}
		if (string.Compare(strDist, "Normal", StringComparison.Ordinal) == 0)
		{
			return MiningColumnDistribution.Normal;
		}
		if (string.Compare(strDist, "LogNormal", StringComparison.Ordinal) == 0)
		{
			return MiningColumnDistribution.LogNormal;
		}
		return MiningColumnDistribution.Custom;
	}
}
