using System;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class Hierarchy : IAdomdBaseObject, IMetadataObject, ISubordinateObject
{
	private BaseObjectData baseData;

	private LevelCollection levels;

	private PropertyCollection propertyCollection;

	private Axis axis;

	private int hierarchyOrdinal = -1;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string hierarchyNameColumn = "HIERARCHY_NAME";

	internal static string descriptionColumn = "DESCRIPTION";

	internal static string uniqueNameColumn = HierarchyCollectionInternal.hierUNameRest;

	internal static string defaultMemberColumn = "DEFAULT_MEMBER";

	internal static string captionColumn = "HIERARCHY_CAPTION";

	internal static string isAttribHierColumn = "HIERARCHY_ORIGIN";

	internal static string displayFolderColumn = "HIERARCHY_DISPLAY_FOLDER";

	internal static string structureColumn = "STRUCTURE";

	private static int structureUnbalanced = 2;

	private static int MD_USER_DEFINED = 1;

	private static int MD_SYSTEM_ENABLED = 2;

	private static int PC_MASK = MD_USER_DEFINED | MD_SYSTEM_ENABLED;

	public string Name
	{
		get
		{
			if (!baseData.IsMetadata)
			{
				AdomdUtils.PopulateSymetry(this);
			}
			string text = AdomdUtils.GetProperty(HierarchyRow, hierarchyNameColumn).ToString();
			if (text.Length == 0)
			{
				return ((Dimension)baseData.ParentObject).Name;
			}
			return text;
		}
	}

	public string UniqueName => ((IAdomdBaseObject)this).InternalUniqueName;

	public string Description
	{
		get
		{
			if (!baseData.IsMetadata)
			{
				AdomdUtils.PopulateSymetry(this);
			}
			return AdomdUtils.GetProperty(HierarchyRow, descriptionColumn).ToString();
		}
	}

	public Dimension ParentDimension
	{
		get
		{
			if (!baseData.IsMetadata)
			{
				AdomdUtils.PopulateSymetry(this);
			}
			if (baseData.ParentObject == null)
			{
				baseData.ParentObject = Connection.GetObjectData(SchemaObjectType.ObjectTypeDimension, baseData.CubeName, DimensionUniqueName) as IAdomdBaseObject;
			}
			return (Dimension)baseData.ParentObject;
		}
	}

	public string DefaultMember
	{
		get
		{
			if (!baseData.IsMetadata)
			{
				AdomdUtils.PopulateSymetry(this);
			}
			return AdomdUtils.GetProperty(HierarchyRow, defaultMemberColumn).ToString();
		}
	}

	public string DisplayFolder
	{
		get
		{
			if (Connection == null)
			{
				throw new NotSupportedException(SR.NotSupportedWhenConnectionMissing);
			}
			AdomdUtils.CheckConnectionOpened(Connection);
			if (!Connection.IsPostYukonProvider())
			{
				throw new NotSupportedException(SR.NotSupportedByProvider);
			}
			if (!baseData.IsMetadata)
			{
				AdomdUtils.PopulateSymetry(this);
			}
			return AdomdUtils.GetProperty(HierarchyRow, displayFolderColumn).ToString();
		}
	}

	public string Caption
	{
		get
		{
			if (!baseData.IsMetadata)
			{
				AdomdUtils.PopulateSymetry(this);
			}
			return AdomdUtils.GetProperty(HierarchyRow, captionColumn).ToString();
		}
	}

	public HierarchyOrigin HierarchyOrigin
	{
		get
		{
			if (Connection == null)
			{
				throw new NotSupportedException(SR.NotSupportedWhenConnectionMissing);
			}
			AdomdUtils.CheckConnectionOpened(Connection);
			if (!baseData.IsMetadata)
			{
				AdomdUtils.PopulateSymetry(this);
			}
			if (!Connection.IsPostYukonProvider())
			{
				int num = Convert.ToInt32(AdomdUtils.GetProperty(HierarchyRow, structureColumn), CultureInfo.InvariantCulture);
				if (structureUnbalanced == num)
				{
					return HierarchyOrigin.ParentChildHierarchy;
				}
				return HierarchyOrigin.UserHierarchy;
			}
			int num2 = Convert.ToInt16(AdomdUtils.GetProperty(HierarchyRow, isAttribHierColumn), CultureInfo.InvariantCulture);
			if ((num2 & PC_MASK) == PC_MASK)
			{
				return HierarchyOrigin.ParentChildHierarchy;
			}
			if ((num2 & MD_SYSTEM_ENABLED) == MD_SYSTEM_ENABLED)
			{
				return HierarchyOrigin.AttributeHierarchy;
			}
			if ((num2 & MD_USER_DEFINED) == MD_USER_DEFINED)
			{
				return HierarchyOrigin.UserHierarchy;
			}
			return HierarchyOrigin.UserHierarchy;
		}
	}

	public LevelCollection Levels
	{
		get
		{
			if (levels != null)
			{
				levels.CollectionInternal.CheckCache();
			}
			if (!baseData.IsMetadata)
			{
				AdomdUtils.PopulateSymetry(this);
			}
			if (levels == null)
			{
				levels = new LevelCollection(Connection, this);
			}
			return levels;
		}
	}

	public PropertyCollection Properties
	{
		get
		{
			if (propertyCollection == null)
			{
				if (!baseData.IsMetadata)
				{
					AdomdUtils.PopulateSymetry(this);
				}
				propertyCollection = new PropertyCollection(HierarchyRow, this);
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
				return ((Dimension)baseData.ParentObject).ParentCube.Name;
			}
			return baseData.CubeName;
		}
	}

	SchemaObjectType IAdomdBaseObject.SchemaObjectType => SchemaObjectType.ObjectTypeHierarchy;

	string IAdomdBaseObject.InternalUniqueName
	{
		get
		{
			if (!baseData.IsMetadata)
			{
				return HierarchyTable.TableName;
			}
			return AdomdUtils.GetProperty(HierarchyRow, uniqueNameColumn).ToString();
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
				return ParentDimension.ParentCube.Name;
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

	Type IMetadataObject.Type => typeof(Hierarchy);

	object ISubordinateObject.Parent
	{
		get
		{
			if (!IsFromCellSet)
			{
				return null;
			}
			return axis;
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
			return hierarchyOrdinal;
		}
	}

	Type ISubordinateObject.Type => typeof(Hierarchy);

	internal DataTable HierarchyTable => (DataTable)baseData.AxisData;

	internal DataRow HierarchyRow => (DataRow)baseData.MetadataData;

	internal string DimensionUniqueName => AdomdUtils.GetProperty(HierarchyRow, Dimension.uniqueNameColumn).ToString();

	private AdomdConnection Connection => baseData.Connection;

	private bool IsFromCellSet => HierarchyTable != null;

	internal Hierarchy(AdomdConnection connection, DataTable hierarchyTable, string cubeName, Axis axis, int hierarchyOrdinal)
	{
		baseData = new BaseObjectData(connection, isMetadata: false, hierarchyTable, null, null, cubeName, null, null);
		this.axis = axis;
		this.hierarchyOrdinal = hierarchyOrdinal;
	}

	internal Hierarchy(AdomdConnection connection, DataRow hierarchyRow, Dimension parentDimension, string catalog, string sessionId)
	{
		baseData = new BaseObjectData(connection, isMetadata: true, null, hierarchyRow, parentDimension, null, catalog, sessionId);
	}

	public override string ToString()
	{
		return Name;
	}

	public override int GetHashCode()
	{
		if (!hashCodeCalculated)
		{
			if (IsFromCellSet)
			{
				hashCode = AdomdUtils.GetHashCode((ISubordinateObject)this);
			}
			else
			{
				hashCode = AdomdUtils.GetHashCode((IMetadataObject)this);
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

	public static bool operator ==(Hierarchy o1, Hierarchy o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(Hierarchy o1, Hierarchy o2)
	{
		return !(o1 == o2);
	}
}
