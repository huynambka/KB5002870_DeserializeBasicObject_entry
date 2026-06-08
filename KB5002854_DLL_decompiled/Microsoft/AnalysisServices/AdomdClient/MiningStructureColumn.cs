using System;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningStructureColumn : IAdomdBaseObject, IMetadataObject
{
	private BaseObjectData baseData;

	private PropertyCollection propertiesCollection;

	private MiningStructureColumnCollection columns;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string miningStructureColumnNameColumn = "COLUMN_NAME";

	internal static string miningStructureColumnModelingFlag = "MODELING_FLAG";

	private static string contentColumn = "CONTENT_TYPE";

	private static string dataTypeColumn = "DATA_TYPE";

	private static string containingColumn = "CONTAINING_COLUMN";

	private static string descriptionColumn = "DESCRIPTION";

	private static string distributionColumn = "DISTRIBUTION";

	private static string isRelatedToKeyColumn = "IS_RELATED_TO_KEY";

	private static string relatedAttributeColumn = "RELATED_ATTRIBUTE";

	private static string isProcessedColumn = "IS_POPULATED";

	public string Name => AdomdUtils.GetProperty(MiningStructureColumnRow, miningStructureColumnNameColumn).ToString();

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

	public string Flags => AdomdUtils.GetProperty(MiningStructureColumnRow, miningStructureColumnModelingFlag).ToString();

	public string Description => AdomdUtils.GetProperty(MiningStructureColumnRow, descriptionColumn).ToString();

	public string Content => AdomdUtils.GetProperty(MiningStructureColumnRow, contentColumn).ToString();

	public MiningColumnType Type
	{
		get
		{
			uint type = Convert.ToUInt32(AdomdUtils.GetProperty(MiningStructureColumnRow, dataTypeColumn).ToString(), 10);
			return MiningModelColumn.DBTYPEToMiningColumnType(type);
		}
	}

	public MiningColumnDistribution Distribution
	{
		get
		{
			string strDist = AdomdUtils.GetProperty(MiningStructureColumnRow, distributionColumn).ToString();
			return MiningModelColumn.DistributionFromString(strDist);
		}
	}

	public bool IsRelatedToKey => Convert.ToBoolean(AdomdUtils.GetProperty(MiningStructureColumnRow, isRelatedToKeyColumn), CultureInfo.InvariantCulture);

	public string RelatedAttribute => AdomdUtils.GetProperty(MiningStructureColumnRow, relatedAttributeColumn).ToString();

	public bool IsProcessed => Convert.ToBoolean(AdomdUtils.GetProperty(MiningStructureColumnRow, isProcessedColumn), CultureInfo.InvariantCulture);

	public string ContainingColumn => AdomdUtils.GetProperty(MiningStructureColumnRow, containingColumn).ToString();

	public string UniqueName => ((IAdomdBaseObject)this).InternalUniqueName;

	public DateTime LastUpdated => ParentMiningStructure.LastUpdated;

	public DateTime LastProcessed => ParentMiningStructure.LastProcessed;

	public MiningStructure ParentMiningStructure
	{
		get
		{
			object parentObject = baseData.ParentObject;
			if (parentObject is MiningStructure)
			{
				return (MiningStructure)parentObject;
			}
			if (parentObject is MiningStructureColumn)
			{
				MiningStructureColumn miningStructureColumn = (MiningStructureColumn)parentObject;
				return miningStructureColumn.ParentMiningStructure;
			}
			return null;
		}
	}

	public object Parent => baseData.ParentObject;

	public MiningStructureColumnCollection Columns => columns;

	public PropertyCollection Properties
	{
		get
		{
			if (propertiesCollection == null)
			{
				propertiesCollection = new PropertyCollection(MiningStructureColumnRow, this);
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

	SchemaObjectType IAdomdBaseObject.SchemaObjectType => SchemaObjectType.ObjectTypeMiningStructureColumn;

	string IAdomdBaseObject.InternalUniqueName => AdomdUtils.GetProperty(MiningStructureColumnRow, miningStructureColumnNameColumn).ToString();

	AdomdConnection IMetadataObject.Connection => baseData.Connection;

	string IMetadataObject.Catalog => baseData.Catalog;

	string IMetadataObject.SessionId => baseData.SessionID;

	string IMetadataObject.CubeName => ((IAdomdBaseObject)this).CubeName;

	string IMetadataObject.UniqueName => UniqueName;

	Type IMetadataObject.Type => typeof(MiningStructureColumn);

	internal DataRow MiningStructureColumnRow => (DataRow)baseData.MetadataData;

	internal MiningStructureColumn(AdomdConnection connection, DataRow miningStructureColumnRow, IAdomdBaseObject parentObject, string catalog, string sessionId)
	{
		baseData = new BaseObjectData(connection, isMetadata: true, null, miningStructureColumnRow, parentObject, null, catalog, sessionId);
		columns = new MiningStructureColumnCollection(connection, this);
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

	public static bool operator ==(MiningStructureColumn o1, MiningStructureColumn o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(MiningStructureColumn o1, MiningStructureColumn o2)
	{
		return !(o1 == o2);
	}
}
