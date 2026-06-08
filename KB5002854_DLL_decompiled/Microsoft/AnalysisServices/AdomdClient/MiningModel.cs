using System;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningModel : IAdomdBaseObject, IMetadataObject
{
	private BaseObjectData baseData;

	private DateTime populationTime;

	private MiningModelColumnCollection miningModelColumns;

	private MiningContentNodeCollection content;

	private MiningParameterCollection parameters;

	private PropertyCollection propertyCollection;

	private MiningAttributeCollection attributes;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string miningModelNameColumn = "MODEL_NAME";

	internal static string miningModelNameRest = miningModelNameColumn;

	internal static string descriptionColumn = "DESCRIPTION";

	internal static string lastModifiedColumn = "DATE_MODIFIED";

	internal static string lastProcessedColumn = "LAST_PROCESSED";

	internal static string miningModelParameters = "MINING_PARAMETERS";

	internal static string miningModelService = "SERVICE_NAME";

	internal static string miningModelIsPopulated = "IS_POPULATED";

	internal static string createdColumn = "DATE_CREATED";

	internal static string drillThroughEnabledColumn = "MSOLAP_IS_DRILLTHROUGH_ENABLED";

	internal static string caseFilterColumn = "FILTER";

	internal static string trainingSetSizeColumn = "TRAINING_SET_SIZE";

	internal static string structureNameColumn = "MINING_STRUCTURE";

	public string Name => AdomdUtils.GetProperty(MiningModelRow, miningModelNameColumn).ToString();

	public string Description => AdomdUtils.GetProperty(MiningModelRow, descriptionColumn).ToString();

	public string Algorithm => AdomdUtils.GetProperty(MiningModelRow, miningModelService).ToString();

	public bool IsProcessed => Convert.ToBoolean(AdomdUtils.GetProperty(MiningModelRow, miningModelIsPopulated), CultureInfo.InvariantCulture);

	public DateTime LastUpdated => Convert.ToDateTime(AdomdUtils.GetProperty(MiningModelRow, lastModifiedColumn), CultureInfo.InvariantCulture);

	public DateTime LastProcessed => Convert.ToDateTime(AdomdUtils.GetProperty(MiningModelRow, lastProcessedColumn), CultureInfo.InvariantCulture);

	public DateTime Created => Convert.ToDateTime(AdomdUtils.GetProperty(MiningModelRow, createdColumn), CultureInfo.InvariantCulture);

	public AdomdConnection ParentConnection => Connection;

	public MiningModelColumnCollection Columns
	{
		get
		{
			if (miningModelColumns == null)
			{
				miningModelColumns = new MiningModelColumnCollection(Connection, this);
			}
			else
			{
				miningModelColumns.CollectionInternal.CheckCache();
			}
			return miningModelColumns;
		}
	}

	public MiningContentNodeCollection Content
	{
		get
		{
			if (content == null)
			{
				content = new MiningContentNodeCollection(Connection, this);
			}
			else
			{
				content.CollectionInternal.CheckCache();
			}
			return content;
		}
	}

	public bool AllowDrillThrough => Convert.ToBoolean(AdomdUtils.GetProperty(MiningModelRow, drillThroughEnabledColumn), CultureInfo.InvariantCulture);

	public string Filter => AdomdUtils.GetProperty(MiningModelRow, caseFilterColumn).ToString();

	public long TrainingSetSize => Convert.ToInt64(AdomdUtils.GetProperty(MiningModelRow, trainingSetSizeColumn), CultureInfo.InvariantCulture);

	public MiningStructure Parent
	{
		get
		{
			if (baseData.ParentObject == null)
			{
				string index = AdomdUtils.GetProperty(MiningModelRow, structureNameColumn).ToString();
				MiningStructure parentObject = ParentConnection.MiningStructures[index];
				baseData.ParentObject = parentObject;
			}
			return (MiningStructure)baseData.ParentObject;
		}
	}

	public PropertyCollection Properties
	{
		get
		{
			if (propertyCollection == null)
			{
				propertyCollection = new PropertyCollection(MiningModelRow, this);
			}
			return propertyCollection;
		}
	}

	public MiningParameterCollection Parameters
	{
		get
		{
			if (parameters == null)
			{
				parameters = new MiningParameterCollection(AdomdUtils.GetProperty(MiningModelRow, miningModelParameters).ToString());
			}
			return parameters;
		}
	}

	public MiningAttributeCollection Attributes
	{
		get
		{
			if (attributes == null)
			{
				attributes = new MiningAttributeCollection(this);
			}
			return attributes;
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

	Type IMetadataObject.Type => typeof(MiningModel);

	internal DataRow MiningModelRow => (DataRow)baseData.MetadataData;

	internal DateTime PopulatedTime => populationTime;

	private AdomdConnection Connection => baseData.Connection;

	internal MiningModel(DataRow miningModelRow, AdomdConnection connection, DateTime populationTime, string catalog, string sessionId, MiningStructure parentObject)
	{
		baseData = new BaseObjectData(connection, isMetadata: true, null, miningModelRow, parentObject, null, catalog, sessionId);
		this.populationTime = populationTime;
	}

	public override string ToString()
	{
		return Name;
	}

	public MiningContentNode GetNodeFromUniqueName(string nodeUniqueName)
	{
		MiningContentNodeCollection miningContentNodeCollection = new MiningContentNodeCollection(Connection, this, nodeUniqueName);
		MiningContentNode result = null;
		if (miningContentNodeCollection.Count > 0)
		{
			result = miningContentNodeCollection[0];
		}
		return result;
	}

	public MiningAttributeCollection GetAttributes(MiningFeatureSelection filter)
	{
		if (filter == MiningFeatureSelection.All)
		{
			return Attributes;
		}
		return new MiningAttributeCollection(this, filter);
	}

	public MiningAttribute FindAttribute(int attributeId)
	{
		return Attributes[attributeId];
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

	public static bool operator ==(MiningModel o1, MiningModel o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(MiningModel o1, MiningModel o2)
	{
		return !(o1 == o2);
	}
}
