using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class Member : IAdomdBaseObject, IMetadataObject, ISubordinateObject
{
	internal const string memberNameColumn = "MEMBER_NAME";

	internal const string uniqueNameColumn = "MEMBER_UNIQUE_NAME";

	internal const string MemberUNameRest = "MEMBER_UNIQUE_NAME";

	private const int memberUnknown = 0;

	private const int memberRegular = 1;

	private const int memberAll = 2;

	private const int memberMeasure = 3;

	private const int memberFormula = 4;

	private const int drilledDownBitMask = 65536;

	private const int parentAsPrevBitMask = 131072;

	private const int childCountBitMask = 65535;

	internal const string SchemaName = "MDSCHEMA_MEMBERS";

	private const string treeOpRest = "TREE_OP";

	private const int treeOpParent = 4;

	private static string captionColumn = "MEMBER_CAPTION";

	private static string descriptionColumn = "DESCRIPTION";

	private static string levelDepthColumn = "LEVEL_NUMBER";

	private static string typeColumn = "MEMBER_TYPE";

	private static string childCountColumn = "CHILDREN_CARDINALITY";

	private static string levelUNameColumn = LevelCollectionInternal.levelUNameRest;

	private BaseObjectData baseData;

	private MemberPropertyCollection memberProperties;

	private Member parent;

	private Tuple parentTuple;

	private int memberOrdinal = -1;

	private Level parentLevel;

	private PropertyCollection propertyCollection;

	private MemberOrigin memberOrigin;

	private int hashCode;

	private bool hashCodeCalculated;

	public string Name
	{
		get
		{
			DataRow dataRow;
			string propertyName;
			if (baseData.IsMetadata)
			{
				dataRow = (DataRow)baseData.MetadataData;
				propertyName = ((memberOrigin == MemberOrigin.UserQuery) ? "MEMBER_UNIQUE_NAME" : "MEMBER_NAME");
			}
			else
			{
				dataRow = (DataRow)baseData.AxisData;
				propertyName = ((memberOrigin == MemberOrigin.UserQuery) ? "UName" : "MEMBER_NAME");
			}
			return AdomdUtils.GetProperty(dataRow, propertyName).ToString();
		}
	}

	public string UniqueName => ((IAdomdBaseObject)this).InternalUniqueName;

	public string LevelName
	{
		get
		{
			if (baseData.IsMetadata)
			{
				DataRow dataRow = (DataRow)baseData.MetadataData;
				return AdomdUtils.GetProperty(dataRow, levelUNameColumn).ToString();
			}
			DataRow dataRow2 = (DataRow)baseData.AxisData;
			if (dataRow2.Table.Columns.Contains("LName"))
			{
				return AdomdUtils.GetProperty(dataRow2, "LName").ToString();
			}
			throw new NotSupportedException(SR.Member_MissingLevelName);
		}
	}

	public int LevelDepth
	{
		get
		{
			if (baseData.IsMetadata)
			{
				DataRow dataRow = (DataRow)baseData.MetadataData;
				return Convert.ToInt32(AdomdUtils.GetProperty(dataRow, levelDepthColumn), CultureInfo.InvariantCulture);
			}
			DataRow dataRow2 = (DataRow)baseData.AxisData;
			if (dataRow2.Table.Columns.Contains("LNum"))
			{
				return Convert.ToInt32(AdomdUtils.GetProperty(dataRow2, "LNum"), CultureInfo.InvariantCulture);
			}
			throw new NotSupportedException(SR.Member_MissingLevelDepth);
		}
	}

	public Level ParentLevel
	{
		get
		{
			if (null == parentLevel)
			{
				PopulateParentLevel();
			}
			return parentLevel;
		}
	}

	public string Caption
	{
		get
		{
			if (baseData.IsMetadata)
			{
				DataRow dataRow = (DataRow)baseData.MetadataData;
				return AdomdUtils.GetProperty(dataRow, captionColumn).ToString();
			}
			DataRow dataRow2 = (DataRow)baseData.AxisData;
			if (dataRow2.Table.Columns.Contains("Caption"))
			{
				return AdomdUtils.GetProperty(dataRow2, "Caption").ToString();
			}
			return string.Empty;
		}
	}

	public string Description
	{
		get
		{
			if (baseData.IsMetadata)
			{
				DataRow dataRow = (DataRow)baseData.MetadataData;
				return AdomdUtils.GetProperty(dataRow, descriptionColumn).ToString();
			}
			DataRow dataRow2 = (DataRow)baseData.AxisData;
			if (dataRow2.Table.Columns.Contains("Description"))
			{
				return AdomdUtils.GetProperty(dataRow2, "Description").ToString();
			}
			return string.Empty;
		}
	}

	public Member Parent
	{
		get
		{
			if (null == parent)
			{
				if (baseData.CubeName == null)
				{
					throw new NotSupportedException(SR.NotSupportedByProvider);
				}
				if (Connection == null)
				{
					throw new NotSupportedException(SR.NotSupportedWhenConnectionMissing);
				}
				AdomdUtils.CheckConnectionOpened(Connection);
				ListDictionary listDictionary = new ListDictionary();
				listDictionary.Add(CubeCollectionInternal.cubeNameRest, baseData.CubeName);
				AdomdUtils.AddCubeSourceRestrictionIfApplicable(Connection, listDictionary);
				listDictionary.Add("MEMBER_UNIQUE_NAME", UniqueName);
				listDictionary.Add("TREE_OP", 4);
				DataRowCollection rows = AdomdUtils.GetRows(Connection, "MDSCHEMA_MEMBERS", listDictionary);
				if (rows.Count > 0)
				{
					parent = new Member(Connection, rows[0], null, null, MemberOrigin.Metadata, baseData.CubeName, null, -1, baseData.Catalog, baseData.SessionID);
				}
			}
			return parent;
		}
	}

	public MemberPropertyCollection MemberProperties
	{
		get
		{
			if (memberProperties == null)
			{
				memberProperties = new MemberPropertyCollection((DataRow)baseData.AxisData, this, GetInternallyAddedDimensionPropertyCount());
			}
			return memberProperties;
		}
	}

	public PropertyCollection Properties
	{
		get
		{
			if (propertyCollection == null)
			{
				propertyCollection = new PropertyCollection((DataRow)baseData.MetadataData, this, 0);
			}
			return propertyCollection;
		}
	}

	public long ChildCount
	{
		get
		{
			if (baseData.AxisData == null)
			{
				DataRow dataRow = (DataRow)baseData.MetadataData;
				return Convert.ToInt32(AdomdUtils.GetProperty(dataRow, childCountColumn), CultureInfo.InvariantCulture);
			}
			DataRow dataRow2 = (DataRow)baseData.AxisData;
			if (dataRow2.Table.Columns.Contains("DisplayInfo"))
			{
				return Convert.ToInt32(AdomdUtils.GetProperty(dataRow2, "DisplayInfo"), CultureInfo.InvariantCulture) & 0xFFFF;
			}
			throw new NotSupportedException(SR.Member_MissingDisplayInfo);
		}
	}

	public MemberTypeEnum Type
	{
		get
		{
			int num = 0;
			if (baseData.IsMetadata)
			{
				DataRow dataRow = (DataRow)baseData.MetadataData;
				num = Convert.ToInt32(AdomdUtils.GetProperty(dataRow, typeColumn), CultureInfo.InvariantCulture);
			}
			else
			{
				DataRow dataRow = (DataRow)baseData.AxisData;
				if (dataRow.Table.Columns.Contains(typeColumn))
				{
					num = Convert.ToInt32(AdomdUtils.GetProperty(dataRow, typeColumn), CultureInfo.InvariantCulture);
				}
				else
				{
					Hashtable orCreateNamesHashtable = MemberPropertyCollection.GetOrCreateNamesHashtable(dataRow.Table, GetInternallyAddedDimensionPropertyCount());
					if (!(orCreateNamesHashtable[typeColumn] is int))
					{
						throw new InvalidOperationException(SR.InvalidOperationPriorToFetchAllProperties);
					}
					num = Convert.ToInt32(AdomdUtils.GetProperty(dataRow, (int)orCreateNamesHashtable[typeColumn]), CultureInfo.InvariantCulture);
				}
			}
			return num switch
			{
				0 => MemberTypeEnum.Unknown, 
				1 => MemberTypeEnum.Regular, 
				2 => MemberTypeEnum.All, 
				3 => MemberTypeEnum.Measure, 
				4 => MemberTypeEnum.Formula, 
				_ => MemberTypeEnum.Unknown, 
			};
		}
	}

	public bool DrilledDown
	{
		get
		{
			if (baseData.AxisData != null && memberOrigin == MemberOrigin.UserQuery)
			{
				DataRow dataRow = (DataRow)baseData.AxisData;
				if (dataRow.Table.Columns.Contains("DisplayInfo"))
				{
					return 0 != (Convert.ToInt32(AdomdUtils.GetProperty(dataRow, "DisplayInfo"), CultureInfo.InvariantCulture) & 0x10000);
				}
				throw new NotSupportedException(SR.Member_MissingDisplayInfo);
			}
			throw new NotSupportedException(SR.NotSupportedOnNonCellsetMember);
		}
	}

	public bool ParentSameAsPrevious
	{
		get
		{
			if (baseData.AxisData != null && memberOrigin == MemberOrigin.UserQuery)
			{
				DataRow dataRow = (DataRow)baseData.AxisData;
				if (dataRow.Table.Columns.Contains("DisplayInfo"))
				{
					return 0 != (Convert.ToInt32(AdomdUtils.GetProperty(dataRow, "DisplayInfo"), CultureInfo.InvariantCulture) & 0x20000);
				}
				throw new NotSupportedException(SR.Member_MissingDisplayInfo);
			}
			throw new NotSupportedException(SR.NotSupportedOnNonCellsetMember);
		}
	}

	private string ParentLevelUName
	{
		get
		{
			if (baseData.IsMetadata)
			{
				DataRow dataRow = (DataRow)baseData.MetadataData;
				return AdomdUtils.GetProperty(dataRow, levelUNameColumn).ToString();
			}
			DataRow dataRow2 = (DataRow)baseData.AxisData;
			if (dataRow2.Table.Columns.Contains("LName"))
			{
				return AdomdUtils.GetProperty(dataRow2, "LName").ToString();
			}
			throw new NotSupportedException(SR.Property_UnknownProperty("LName"));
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

	string IAdomdBaseObject.CubeName
	{
		get
		{
			if (baseData.IsMetadata)
			{
				return parentLevel.ParentHierarchy.ParentDimension.ParentCube.Name;
			}
			return baseData.CubeName;
		}
	}

	SchemaObjectType IAdomdBaseObject.SchemaObjectType => SchemaObjectType.ObjectTypeMember;

	string IAdomdBaseObject.InternalUniqueName
	{
		get
		{
			if (baseData.IsMetadata)
			{
				DataRow dataRow = (DataRow)baseData.MetadataData;
				return AdomdUtils.GetProperty(dataRow, "MEMBER_UNIQUE_NAME").ToString();
			}
			DataRow dataRow2 = (DataRow)baseData.AxisData;
			if (dataRow2.Table.Columns.Contains("UName"))
			{
				return AdomdUtils.GetProperty(dataRow2, "UName").ToString();
			}
			throw new NotSupportedException(SR.Property_UnknownProperty("UName"));
		}
	}

	AdomdConnection IMetadataObject.Connection
	{
		get
		{
			if (!IsFromCellSet)
			{
				return Connection;
			}
			return null;
		}
	}

	string IMetadataObject.Catalog
	{
		get
		{
			if (!IsFromCellSet)
			{
				return baseData.Catalog;
			}
			return null;
		}
	}

	string IMetadataObject.SessionId
	{
		get
		{
			if (!IsFromCellSet)
			{
				return baseData.SessionID;
			}
			return null;
		}
	}

	string IMetadataObject.CubeName
	{
		get
		{
			if (!IsFromCellSet)
			{
				return baseData.CubeName;
			}
			return null;
		}
	}

	string IMetadataObject.UniqueName
	{
		get
		{
			if (!IsFromCellSet)
			{
				return UniqueName;
			}
			return null;
		}
	}

	Type IMetadataObject.Type => typeof(Member);

	object ISubordinateObject.Parent
	{
		get
		{
			if (!IsFromCellSet)
			{
				return null;
			}
			return parentTuple;
		}
	}

	int ISubordinateObject.Ordinal
	{
		get
		{
			if (!IsFromCellSet)
			{
				return -1;
			}
			return memberOrdinal;
		}
	}

	Type ISubordinateObject.Type => typeof(Member);

	private AdomdConnection Connection => baseData.Connection;

	private bool IsFromCellSet => memberOrigin == MemberOrigin.UserQuery;

	internal Member(AdomdConnection connection, DataRow memberRow, Level parentLevel, Member parentMember, MemberOrigin memberOrigin, string cubeName, Tuple parentTuple, int memberOrdinal, string catalog, string sessionId)
	{
		bool flag = memberOrigin == MemberOrigin.Metadata;
		baseData = new BaseObjectData(connection, flag, flag ? null : memberRow, flag ? memberRow : null, parentLevel, cubeName, catalog, sessionId);
		this.parentLevel = parentLevel;
		parent = parentMember;
		memberProperties = null;
		this.parentTuple = parentTuple;
		this.memberOrdinal = memberOrdinal;
		this.memberOrigin = memberOrigin;
	}

	public override string ToString()
	{
		return Name;
	}

	public MemberCollection GetChildren()
	{
		return InternalGetChildren(0L, -1L, new string[0]);
	}

	public MemberCollection GetChildren(long start, long count)
	{
		return GetChildren(start, count, new MemberFilter[0]);
	}

	public MemberCollection GetChildren(long start, long count, params MemberFilter[] filters)
	{
		return GetChildren(start, count, new string[0], filters);
	}

	public MemberCollection GetChildren(long start, long count, string[] properties, params MemberFilter[] filters)
	{
		if (start < 0)
		{
			throw new ArgumentOutOfRangeException("start");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		return InternalGetChildren(start, count, properties, filters);
	}

	public void FetchAllProperties()
	{
		if (!baseData.IsMetadata)
		{
			AdomdUtils.PopulateSymetry(this);
			propertyCollection = null;
		}
	}

	internal void PopulateParentLevel()
	{
		if (Connection == null)
		{
			throw new NotSupportedException(SR.NotSupportedWhenConnectionMissing);
		}
		AdomdUtils.CheckConnectionOpened(Connection);
		string parentLevelUName = ParentLevelUName;
		parentLevel = Connection.GetObjectData(SchemaObjectType.ObjectTypeLevel, baseData.CubeName, parentLevelUName) as Level;
	}

	public override int GetHashCode()
	{
		if (!hashCodeCalculated)
		{
			if (!IsFromCellSet)
			{
				hashCode = AdomdUtils.GetHashCode((IMetadataObject)this);
			}
			else
			{
				hashCode = AdomdUtils.GetHashCode((ISubordinateObject)this);
			}
			hashCodeCalculated = true;
		}
		return hashCode;
	}

	public override bool Equals(object obj)
	{
		if (!IsFromCellSet)
		{
			return AdomdUtils.Equals(this, obj as IMetadataObject);
		}
		return AdomdUtils.Equals(this, obj as ISubordinateObject);
	}

	public static bool operator ==(Member o1, Member o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(Member o1, Member o2)
	{
		return !(o1 == o2);
	}

	private MemberCollection InternalGetChildren(long start, long count, string[] properties, params MemberFilter[] filters)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (filters == null)
		{
			throw new ArgumentNullException("filters");
		}
		Hierarchy parentHierarchy = ParentLevel.ParentHierarchy;
		CubeDef parentCube = parentHierarchy.ParentDimension.ParentCube;
		string baseSetMemberChilden = MemberQueryGenerator.GetBaseSetMemberChilden(this);
		string filteredAndRangedMemberSet = MemberQueryGenerator.GetFilteredAndRangedMemberSet(baseSetMemberChilden, parentHierarchy.UniqueName, start, count, filters);
		return parentCube.GetMembers(filteredAndRangedMemberSet, properties, null, this);
	}

	private int GetInternallyAddedDimensionPropertyCount()
	{
		if (memberOrigin != MemberOrigin.InternalMemberQuery)
		{
			return 0;
		}
		return 2;
	}
}
