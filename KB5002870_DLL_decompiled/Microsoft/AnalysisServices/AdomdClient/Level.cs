using System;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class Level : IAdomdBaseObject, IMetadataObject
{
	private BaseObjectData baseData;

	private Hierarchy parentHierarchy;

	private LevelPropertyCollection levelProperties;

	private PropertyCollection propertiesCollection;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string levelNameColumn = "LEVEL_NAME";

	private static string descriptionColumn = "DESCRIPTION";

	internal static string uniqueNameColumn = LevelCollectionInternal.levelUNameRest;

	private static string typeColumn = "LEVEL_TYPE";

	private static string captionColumn = "LEVEL_CAPTION";

	private static string levelNumberColumn = "LEVEL_NUMBER";

	private static string memberCountColumn = "LEVEL_CARDINALITY";

	public string Name => AdomdUtils.GetProperty(LevelRow, levelNameColumn).ToString();

	public string UniqueName => ((IAdomdBaseObject)this).InternalUniqueName;

	public string Description => AdomdUtils.GetProperty(LevelRow, descriptionColumn).ToString();

	public Hierarchy ParentHierarchy => parentHierarchy;

	public string Caption => AdomdUtils.GetProperty(LevelRow, captionColumn).ToString();

	public long MemberCount => Convert.ToInt32(AdomdUtils.GetProperty(LevelRow, memberCountColumn), CultureInfo.InvariantCulture);

	public int LevelNumber => Convert.ToInt16(AdomdUtils.GetProperty(LevelRow, levelNumberColumn), CultureInfo.InvariantCulture);

	public LevelTypeEnum LevelType
	{
		get
		{
			long num = Convert.ToInt32(AdomdUtils.GetProperty(LevelRow, typeColumn), CultureInfo.InvariantCulture);
			if (num >= 0 && num <= 8200)
			{
				return (LevelTypeEnum)num;
			}
			return LevelTypeEnum.Regular;
		}
	}

	public LevelPropertyCollection LevelProperties => levelProperties;

	public PropertyCollection Properties
	{
		get
		{
			if (propertiesCollection == null)
			{
				propertiesCollection = new PropertyCollection(LevelRow, this);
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

	string IAdomdBaseObject.CubeName => ((IAdomdBaseObject)parentHierarchy).CubeName;

	SchemaObjectType IAdomdBaseObject.SchemaObjectType => SchemaObjectType.ObjectTypeLevel;

	string IAdomdBaseObject.InternalUniqueName => AdomdUtils.GetProperty(LevelRow, uniqueNameColumn).ToString();

	AdomdConnection IMetadataObject.Connection => Connection;

	string IMetadataObject.Catalog => baseData.Catalog;

	string IMetadataObject.SessionId => baseData.SessionID;

	string IMetadataObject.CubeName => ((IAdomdBaseObject)parentHierarchy).CubeName;

	string IMetadataObject.UniqueName => UniqueName;

	Type IMetadataObject.Type => typeof(Level);

	internal DataRow LevelRow => (DataRow)baseData.MetadataData;

	private AdomdConnection Connection => baseData.Connection;

	internal Level(AdomdConnection connection, DataRow levelRow, Hierarchy hierarchy, string catalog, string sessionId)
	{
		baseData = new BaseObjectData(connection, isMetadata: true, null, levelRow, hierarchy, null, catalog, sessionId);
		parentHierarchy = hierarchy;
		levelProperties = new LevelPropertyCollection(connection, this);
	}

	public override string ToString()
	{
		return Name;
	}

	public MemberCollection GetMembers()
	{
		return InternalGetMembers(0L, -1L, new string[0]);
	}

	public MemberCollection GetMembers(long start, long count)
	{
		return GetMembers(start, count, new MemberFilter[0]);
	}

	public MemberCollection GetMembers(long start, long count, params MemberFilter[] filters)
	{
		return GetMembers(start, count, new string[0], filters);
	}

	public MemberCollection GetMembers(long start, long count, string[] properties, params MemberFilter[] filters)
	{
		if (start < 0)
		{
			throw new ArgumentOutOfRangeException("start");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		return InternalGetMembers(start, count, properties, filters);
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

	public static bool operator ==(Level o1, Level o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(Level o1, Level o2)
	{
		return !(o1 == o2);
	}

	private MemberCollection InternalGetMembers(long start, long count, string[] properties, params MemberFilter[] filters)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (filters == null)
		{
			throw new ArgumentNullException("filters");
		}
		CubeDef parentCube = ParentHierarchy.ParentDimension.ParentCube;
		string baseSetLevelMembers = MemberQueryGenerator.GetBaseSetLevelMembers(this);
		string filteredAndRangedMemberSet = MemberQueryGenerator.GetFilteredAndRangedMemberSet(baseSetLevelMembers, ParentHierarchy.UniqueName, start, count, filters);
		return parentCube.GetMembers(filteredAndRangedMemberSet, properties, this, null);
	}
}
