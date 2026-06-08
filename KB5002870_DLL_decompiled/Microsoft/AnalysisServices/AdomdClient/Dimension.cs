using System;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class Dimension : IAdomdBaseObject, IMetadataObject
{
	private BaseObjectData baseData;

	internal HierarchyCollection hierarchies;

	private HierarchyCollection attribHierarchies;

	private PropertyCollection propertiesCollection;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string dimensionNameColumn = "DIMENSION_NAME";

	private static string descriptionColumn = "DESCRIPTION";

	internal static string uniqueNameColumn = "DIMENSION_UNIQUE_NAME";

	private static string typeColumn = "DIMENSION_TYPE";

	private static string writeEnabledColumn = "IS_READWRITE";

	private static string captionColumn = "DIMENSION_CAPTION";

	public string Name => AdomdUtils.GetProperty(DimensionRow, dimensionNameColumn).ToString();

	public string UniqueName => ((IAdomdBaseObject)this).InternalUniqueName;

	public string Description => AdomdUtils.GetProperty(DimensionRow, descriptionColumn).ToString();

	public CubeDef ParentCube => (CubeDef)baseData.ParentObject;

	public DimensionTypeEnum DimensionType
	{
		get
		{
			long num = Convert.ToInt32(AdomdUtils.GetProperty(DimensionRow, typeColumn), CultureInfo.InvariantCulture);
			if (num >= 0 && num <= 17)
			{
				return (DimensionTypeEnum)num;
			}
			return DimensionTypeEnum.Other;
		}
	}

	public bool WriteEnabled => Convert.ToBoolean(AdomdUtils.GetProperty(DimensionRow, writeEnabledColumn), CultureInfo.InvariantCulture);

	public string Caption => AdomdUtils.GetProperty(DimensionRow, captionColumn).ToString();

	public HierarchyCollection Hierarchies
	{
		get
		{
			if (hierarchies == null)
			{
				hierarchies = new HierarchyCollection(baseData.Connection, this, isAttribute: false);
			}
			else
			{
				hierarchies.CollectionInternal.CheckCache();
			}
			return hierarchies;
		}
	}

	public HierarchyCollection AttributeHierarchies
	{
		get
		{
			if (!baseData.Connection.IsPostYukonProvider())
			{
				throw new NotSupportedException(SR.NotSupportedByProvider);
			}
			if (attribHierarchies == null)
			{
				attribHierarchies = new HierarchyCollection(baseData.Connection, this, isAttribute: true);
			}
			return attribHierarchies;
		}
	}

	public PropertyCollection Properties
	{
		get
		{
			if (propertiesCollection == null)
			{
				propertiesCollection = new PropertyCollection(DimensionRow, this);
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

	string IAdomdBaseObject.CubeName => ((CubeDef)baseData.ParentObject).Name;

	SchemaObjectType IAdomdBaseObject.SchemaObjectType => SchemaObjectType.ObjectTypeDimension;

	string IAdomdBaseObject.InternalUniqueName => AdomdUtils.GetProperty(DimensionRow, uniqueNameColumn).ToString();

	AdomdConnection IMetadataObject.Connection => baseData.Connection;

	string IMetadataObject.Catalog => baseData.Catalog;

	string IMetadataObject.SessionId => baseData.SessionID;

	string IMetadataObject.CubeName => ((IAdomdBaseObject)this).CubeName;

	string IMetadataObject.UniqueName => UniqueName;

	Type IMetadataObject.Type => typeof(Dimension);

	internal DataRow DimensionRow => (DataRow)baseData.MetadataData;

	internal Dimension(AdomdConnection connection, DataRow dimensionRow, CubeDef parentCube, string catalog, string sessionId)
	{
		baseData = new BaseObjectData(connection, isMetadata: true, null, dimensionRow, parentCube, null, catalog, sessionId);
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

	public static bool operator ==(Dimension o1, Dimension o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(Dimension o1, Dimension o2)
	{
		return !(o1 == o2);
	}
}
