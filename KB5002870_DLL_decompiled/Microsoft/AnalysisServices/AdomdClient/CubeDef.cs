using System;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class CubeDef : IAdomdBaseObject, IMetadataObject
{
	private const string cubeSourceColumn = "CUBE_SOURCE";

	private const int cubeSourceCube = 1;

	private const int cubeSourceDimension = 2;

	private BaseObjectData baseData;

	private DimensionCollection dimensions;

	private KpiCollection kpis;

	private MeasureCollection measures;

	private NamedSetCollection namedSets;

	private PropertyCollection propertyCollection;

	private DateTime populationTime;

	internal IMetadataCache metadataCache;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string cubeNameColumn = "CUBE_NAME";

	internal static string cubeNameRest = cubeNameColumn;

	internal static string cubeCaption = "CUBE_CAPTION";

	internal static string descriptionColumn = "DESCRIPTION";

	internal static string lastDataUpdateColumn = "LAST_DATA_UPDATE";

	internal static string lastSchemaUpdateColumn = "LAST_SCHEMA_UPDATE";

	public string Name => AdomdUtils.GetProperty(CubeRow, cubeNameColumn).ToString();

	public string Description => AdomdUtils.GetProperty(CubeRow, descriptionColumn).ToString();

	public DateTime LastUpdated => Convert.ToDateTime(AdomdUtils.GetProperty(CubeRow, lastSchemaUpdateColumn), CultureInfo.InvariantCulture);

	public DateTime LastProcessed => Convert.ToDateTime(AdomdUtils.GetProperty(CubeRow, lastDataUpdateColumn), CultureInfo.InvariantCulture);

	public string Caption
	{
		get
		{
			if (CubeRow.Table.Columns.Contains(cubeCaption))
			{
				return AdomdUtils.GetProperty(CubeRow, cubeCaption).ToString();
			}
			return Name;
		}
	}

	public CubeType Type
	{
		get
		{
			if (CubeRow.Table.Columns.Contains("CUBE_SOURCE"))
			{
				return Convert.ToInt32(AdomdUtils.GetProperty(CubeRow, "CUBE_SOURCE"), CultureInfo.InvariantCulture) switch
				{
					1 => CubeType.Cube, 
					2 => CubeType.Dimension, 
					_ => CubeType.Unknown, 
				};
			}
			return CubeType.Cube;
		}
	}

	public AdomdConnection ParentConnection => Connection;

	public DimensionCollection Dimensions
	{
		get
		{
			if (dimensions == null)
			{
				dimensions = new DimensionCollection(Connection, this);
			}
			else
			{
				dimensions.CollectionInternal.CheckCache();
			}
			return dimensions;
		}
	}

	public KpiCollection Kpis
	{
		get
		{
			if (!Connection.IsPostYukonProvider())
			{
				throw new NotSupportedException(SR.NotSupportedByProvider);
			}
			if (kpis == null)
			{
				kpis = new KpiCollection(Connection, this);
			}
			else
			{
				kpis.CollectionInternal.CheckCache();
			}
			return kpis;
		}
	}

	public NamedSetCollection NamedSets
	{
		get
		{
			if (namedSets == null)
			{
				namedSets = new NamedSetCollection(Connection, this);
			}
			else
			{
				namedSets.CollectionInternal.Refresh();
			}
			return namedSets;
		}
	}

	public MeasureCollection Measures
	{
		get
		{
			if (measures == null)
			{
				measures = new MeasureCollection(Connection, this);
			}
			else
			{
				measures.CollectionInternal.Refresh();
			}
			return measures;
		}
	}

	public PropertyCollection Properties
	{
		get
		{
			if (propertyCollection == null)
			{
				propertyCollection = new PropertyCollection(CubeRow, this);
			}
			return propertyCollection;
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

	Type IMetadataObject.Type => typeof(CubeDef);

	internal DataRow CubeRow => (DataRow)baseData.MetadataData;

	internal DateTime PopulatedTime => populationTime;

	private AdomdConnection Connection => baseData.Connection;

	internal CubeDef(DataRow cubeRow, AdomdConnection connection, DateTime populationTime, string catalog, string sessionId)
	{
		baseData = new BaseObjectData(connection, isMetadata: true, null, cubeRow, null, null, catalog, sessionId);
		this.populationTime = populationTime;
		metadataCache = new CubeMetadataCache(connection, this);
	}

	public override string ToString()
	{
		return Name;
	}

	public object GetSchemaObject(SchemaObjectType schemaObjectType, string uniqueName)
	{
		return GetSchemaObject(schemaObjectType, uniqueName, retryUniqueNameOnServer: true);
	}

	public object GetSchemaObject(SchemaObjectType schemaObjectType, string uniqueName, bool retryUniqueNameOnServer)
	{
		if (uniqueName == null)
		{
			throw new ArgumentNullException("uniqueName");
		}
		if (uniqueName.Length == 0)
		{
			throw new ArgumentException(SR.ArgumentErrorUniqueNameEmpty, "uniqueName");
		}
		if (!SchemaObjectTypeChecker.IsValidSchemaObjectType(schemaObjectType))
		{
			throw new ArgumentException(SR.ArgumentErrorInvalidSchemaObjectType, "schemaObjectType");
		}
		return InternalGetSchemaObject(schemaObjectType, uniqueName, retryUniqueNameOnServer);
	}

	internal object InternalGetSchemaObject(SchemaObjectType schemaObjectType, string uniqueName)
	{
		return InternalGetSchemaObject(schemaObjectType, uniqueName, retryUniqueName: false);
	}

	internal object InternalGetSchemaObject(SchemaObjectType schemaObjectType, string uniqueName, bool retryUniqueName)
	{
		DataRow dataRow;
		if (SchemaObjectType.ObjectTypeMember == schemaObjectType)
		{
			string text = null;
			string text2 = null;
			ListDictionary listDictionary = new ListDictionary();
			listDictionary.Add(CubeCollectionInternal.cubeNameRest, Name);
			AdomdUtils.AddCubeSourceRestrictionIfApplicable(Connection, listDictionary);
			text = "MDSCHEMA_MEMBERS";
			text2 = "MEMBER_UNIQUE_NAME";
			listDictionary.Add(text2, uniqueName);
			AdomdUtils.AddMemberBinaryRestrictionIfApplicable(Connection, listDictionary);
			DataRowCollection rows = AdomdUtils.GetRows(Connection, text, listDictionary);
			if (rows.Count != 1)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(uniqueName), "uniqueName");
			}
			dataRow = rows[0];
		}
		else
		{
			dataRow = metadataCache.FindObjectByUniqueName(schemaObjectType, uniqueName);
			if (dataRow == null && retryUniqueName)
			{
				string text3 = null;
				string text4 = null;
				ListDictionary listDictionary2 = new ListDictionary();
				listDictionary2.Add(CubeCollectionInternal.cubeNameRest, Name);
				AdomdUtils.AddCubeSourceRestrictionIfApplicable(Connection, listDictionary2);
				switch (schemaObjectType)
				{
				case SchemaObjectType.ObjectTypeDimension:
					text3 = DimensionCollectionInternal.schemaName;
					text4 = DimensionCollectionInternal.dimUNameRest;
					break;
				case SchemaObjectType.ObjectTypeHierarchy:
					text3 = HierarchyCollectionInternal.schemaName;
					text4 = HierarchyCollectionInternal.hierUNameRest;
					break;
				case SchemaObjectType.ObjectTypeLevel:
					text3 = LevelCollectionInternal.schemaName;
					text4 = LevelCollectionInternal.levelUNameRest;
					break;
				case SchemaObjectType.ObjectTypeMeasure:
					text3 = MeasureCollectionInternal.schemaName;
					text4 = Measure.uniqueNameColumn;
					break;
				case SchemaObjectType.ObjectTypeKpi:
					text3 = KpiCollectionInternal.schemaName;
					text4 = Kpi.kpiNameColumn;
					break;
				case SchemaObjectType.ObjectTypeNamedSet:
					text3 = NamedSetCollectionInternal.schemaName;
					text4 = "SET_NAME";
					break;
				default:
					throw new ArgumentOutOfRangeException("schemaObjectType");
				}
				listDictionary2.Add(text4, uniqueName);
				AdomdUtils.AddObjectVisibilityRestrictionIfApplicable(Connection, text3, listDictionary2);
				DataRowCollection rows2 = AdomdUtils.GetRows(Connection, text3, listDictionary2);
				if (rows2.Count > 0)
				{
					uniqueName = rows2[0][text4] as string;
					if (uniqueName != null)
					{
						dataRow = metadataCache.FindObjectByUniqueName(schemaObjectType, uniqueName);
					}
				}
			}
		}
		if (dataRow == null)
		{
			throw new ArgumentException(SR.Indexer_ObjectNotFound(uniqueName), "uniqueName");
		}
		string text5 = null;
		switch (schemaObjectType)
		{
		case SchemaObjectType.ObjectTypeDimension:
			return DimensionCollectionInternal.GetDimensionByRow(Connection, dataRow, this, baseData.Catalog, baseData.SessionID);
		case SchemaObjectType.ObjectTypeHierarchy:
		{
			Dimension parentDimension = (Dimension)InternalGetSchemaObject(SchemaObjectType.ObjectTypeDimension, dataRow[Dimension.uniqueNameColumn].ToString());
			return HierarchyCollectionInternal.GetHiearchyByRow(Connection, dataRow, parentDimension, baseData.Catalog, baseData.SessionID);
		}
		case SchemaObjectType.ObjectTypeLevel:
		{
			text5 = dataRow[Hierarchy.uniqueNameColumn].ToString();
			Hierarchy parentHierarchy = (Hierarchy)InternalGetSchemaObject(SchemaObjectType.ObjectTypeHierarchy, text5);
			return LevelCollectionInternal.GetLevelByRow(Connection, dataRow, parentHierarchy, baseData.Catalog, baseData.SessionID);
		}
		case SchemaObjectType.ObjectTypeMember:
			return new Member(Connection, dataRow, null, null, MemberOrigin.Metadata, Name, null, -1, baseData.Catalog, baseData.SessionID);
		case SchemaObjectType.ObjectTypeMeasure:
			return MeasureCollectionInternal.GetMeasureByRow(Connection, dataRow, this, baseData.Catalog, baseData.SessionID);
		case SchemaObjectType.ObjectTypeKpi:
			return KpiCollectionInternal.GetKpiByRow(Connection, dataRow, this, baseData.Catalog, baseData.SessionID);
		case SchemaObjectType.ObjectTypeNamedSet:
			return NamedSetCollectionInternal.GetNamedSetByRow(Connection, dataRow, this, baseData.Catalog, baseData.SessionID);
		default:
			throw new ArgumentOutOfRangeException("schemaObjectType");
		}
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

	public static bool operator ==(CubeDef o1, CubeDef o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(CubeDef o1, CubeDef o2)
	{
		return !(o1 == o2);
	}

	internal MemberCollection GetMembers(string memberSet, string[] properties, Level parentLevel, Member parentMember)
	{
		string dimensionPropertiesClause = MemberQueryGenerator.GetDimensionPropertiesClause(properties);
		string memberQuery = MemberQueryGenerator.GetMemberQuery(memberSet, dimensionPropertiesClause, this);
		return ExecuteMembersQuery(memberQuery, parentLevel, parentMember);
	}

	private MemberCollection ExecuteMembersQuery(string memberMdxQuery, Level parentLevel, Member parentMember)
	{
		return ExecuteMembersQuery(memberMdxQuery, parentLevel, parentMember, 0, 0);
	}

	private MemberCollection ExecuteMembersQuery(string memberMdxQuery, Level parentLevel, Member parentMember, int memberAxisPosition, int memberHierarhcyPosition)
	{
		if (memberAxisPosition < 0)
		{
			throw new ArgumentOutOfRangeException("memberAxisPosition");
		}
		if (memberHierarhcyPosition < 0)
		{
			throw new ArgumentOutOfRangeException("memberHierarhcyPosition");
		}
		AdomdConnection connection = Connection;
		if (connection == null)
		{
			throw new NotSupportedException(SR.NotSupportedWhenConnectionMissing);
		}
		AdomdUtils.CheckConnectionOpened(connection);
		AdomdCommand adomdCommand = new AdomdCommand(memberMdxQuery, connection);
		CellSet cellSet = adomdCommand.ExecuteCellSet();
		if (memberAxisPosition >= cellSet.Axes.Count)
		{
			throw new ArgumentOutOfRangeException("memberAxisPosition");
		}
		Axis axis = cellSet.Axes[memberAxisPosition];
		IDSFDataSet axisDataset = axis.Set.AxisDataset;
		DataTable memberHierarchyDataTable = null;
		if (memberHierarhcyPosition != 0 || axisDataset.Count != 0)
		{
			if (memberHierarhcyPosition >= axisDataset.Count)
			{
				throw new ArgumentOutOfRangeException("memberHierarhcyPosition");
			}
			memberHierarchyDataTable = axisDataset[memberHierarhcyPosition];
		}
		return new MemberCollection(connection, memberHierarchyDataTable, Name, parentLevel, parentMember);
	}
}
