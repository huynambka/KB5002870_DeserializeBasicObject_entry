using System;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningStructure : IAdomdBaseObject, IMetadataObject
{
	private BaseObjectData baseData;

	private DateTime populationTime;

	private MiningStructureColumnCollection miningStructureColumns;

	private PropertyCollection propertyCollection;

	private MiningModelCollection miningModels;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string miningStructureNameColumn = "STRUCTURE_NAME";

	internal static string miningStructureNameRest = miningStructureNameColumn;

	internal static string miningStructureCaption = "STRUCTURE_CAPTION";

	internal static string descriptionColumn = "DESCRIPTION";

	internal static string lastProcessedColumn = "LAST_PROCESSED";

	internal static string lastModifiedColumn = "DATE_MODIFIED";

	internal static string createdColumn = "DATE_CREATED";

	internal static string isPopulatedColumn = "IS_POPULATED";

	internal static string holdoutMaxPercentColumn = "HOLDOUT_MAXPERCENT";

	internal static string holdoutMaxCasesColumn = "HOLDOUT_MAXCASES";

	internal static string holdoutSeedColumn = "HOLDOUT_SEED";

	internal static string holdoutActualSizeColumn = "HOLDOUT_ACTUAL_SIZE";

	public string Name => AdomdUtils.GetProperty(MiningStructureRow, miningStructureNameColumn).ToString();

	public string Description => AdomdUtils.GetProperty(MiningStructureRow, descriptionColumn).ToString();

	public bool IsProcessed => Convert.ToBoolean(AdomdUtils.GetProperty(MiningStructureRow, isPopulatedColumn), CultureInfo.InvariantCulture);

	public DateTime LastUpdated => Convert.ToDateTime(AdomdUtils.GetProperty(MiningStructureRow, lastModifiedColumn), CultureInfo.InvariantCulture);

	public DateTime LastProcessed => Convert.ToDateTime(AdomdUtils.GetProperty(MiningStructureRow, lastProcessedColumn), CultureInfo.InvariantCulture);

	public DateTime Created => Convert.ToDateTime(AdomdUtils.GetProperty(MiningStructureRow, createdColumn), CultureInfo.InvariantCulture);

	public string Caption
	{
		get
		{
			if (MiningStructureRow.Table.Columns.Contains(miningStructureCaption))
			{
				return AdomdUtils.GetProperty(MiningStructureRow, miningStructureCaption).ToString();
			}
			return Name;
		}
	}

	public AdomdConnection ParentConnection => Connection;

	public MiningStructureColumnCollection Columns
	{
		get
		{
			if (miningStructureColumns == null)
			{
				miningStructureColumns = new MiningStructureColumnCollection(Connection, this);
			}
			else
			{
				miningStructureColumns.CollectionInternal.CheckCache();
			}
			return miningStructureColumns;
		}
	}

	public MiningModelCollection MiningModels
	{
		get
		{
			if (miningModels == null)
			{
				miningModels = new MiningModelCollection(this);
			}
			else
			{
				miningModels.CollectionInternal.CheckCache();
			}
			return miningModels;
		}
	}

	public PropertyCollection Properties
	{
		get
		{
			if (propertyCollection == null)
			{
				propertyCollection = new PropertyCollection(MiningStructureRow, this);
			}
			return propertyCollection;
		}
	}

	public int HoldoutMaxPercent => Convert.ToInt32(AdomdUtils.GetProperty(MiningStructureRow, holdoutMaxPercentColumn), CultureInfo.InvariantCulture);

	public long HoldoutMaxCases => Convert.ToInt64(AdomdUtils.GetProperty(MiningStructureRow, holdoutMaxCasesColumn), CultureInfo.InvariantCulture);

	public long HoldoutSeed => Convert.ToInt64(AdomdUtils.GetProperty(MiningStructureRow, holdoutSeedColumn), CultureInfo.InvariantCulture);

	public long HoldoutActualSize => Convert.ToInt64(AdomdUtils.GetProperty(MiningStructureRow, holdoutActualSizeColumn), CultureInfo.InvariantCulture);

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
			return null;
		}
		set
		{
		}
	}

	string IAdomdBaseObject.CubeName => Name;

	SchemaObjectType IAdomdBaseObject.SchemaObjectType => SchemaObjectType.ObjectTypeDimension;

	string IAdomdBaseObject.InternalUniqueName => Name;

	AdomdConnection IMetadataObject.Connection => Connection;

	string IMetadataObject.Catalog => baseData.Catalog;

	string IMetadataObject.SessionId => baseData.SessionID;

	string IMetadataObject.CubeName => Name;

	string IMetadataObject.UniqueName => Name;

	Type IMetadataObject.Type => typeof(MiningStructure);

	internal DataRow MiningStructureRow => (DataRow)baseData.MetadataData;

	internal DateTime PopulatedTime => populationTime;

	private AdomdConnection Connection => baseData.Connection;

	internal MiningStructure(DataRow miningStructureRow, AdomdConnection connection, DateTime populationTime, string catalog, string sessionId)
	{
		baseData = new BaseObjectData(connection, isMetadata: true, null, miningStructureRow, null, null, catalog, sessionId);
		this.populationTime = populationTime;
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

	public static bool operator ==(MiningStructure o1, MiningStructure o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(MiningStructure o1, MiningStructure o2)
	{
		return !(o1 == o2);
	}
}
