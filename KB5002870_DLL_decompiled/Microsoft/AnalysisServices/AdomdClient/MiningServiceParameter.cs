using System;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningServiceParameter : IAdomdBaseObject, IMetadataObject
{
	private BaseObjectData baseData;

	private PropertyCollection propertiesCollection;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string serviceNameColumn = "SERVICE_NAME";

	internal static string serviceParameterColumn = "PARAMETER_NAME";

	internal static string descriptionColumn = "DESCRIPTION";

	private static string isRequiredColumn = "IS_REQUIRED";

	private static string defaultValueColumn = "DEFAULT_VALUE";

	private static string valueEnumerationColumn = "VALUE_ENUMERATION";

	private static string parameterTypeColumn = "PARAMETER_TYPE";

	public string ServiceName => AdomdUtils.GetProperty(MiningServiceParameterRow, serviceNameColumn).ToString();

	public string Name => AdomdUtils.GetProperty(MiningServiceParameterRow, serviceParameterColumn).ToString();

	public string Description => AdomdUtils.GetProperty(MiningServiceParameterRow, descriptionColumn).ToString();

	public bool IsRequired => Convert.ToBoolean(AdomdUtils.GetProperty(MiningServiceParameterRow, isRequiredColumn), CultureInfo.InvariantCulture);

	public string DefaultValue => AdomdUtils.GetProperty(MiningServiceParameterRow, defaultValueColumn).ToString();

	public string ValueEnumeration => AdomdUtils.GetProperty(MiningServiceParameterRow, valueEnumerationColumn).ToString();

	public string ParameterType => AdomdUtils.GetProperty(MiningServiceParameterRow, parameterTypeColumn).ToString();

	public PropertyCollection Properties
	{
		get
		{
			if (propertiesCollection == null)
			{
				propertiesCollection = new PropertyCollection(MiningServiceParameterRow, this);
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

	SchemaObjectType IAdomdBaseObject.SchemaObjectType => SchemaObjectType.ObjectTypeMiningServiceParameter;

	string IAdomdBaseObject.InternalUniqueName => AdomdUtils.GetProperty(MiningServiceParameterRow, serviceParameterColumn).ToString();

	AdomdConnection IMetadataObject.Connection => baseData.Connection;

	string IMetadataObject.Catalog => baseData.Catalog;

	string IMetadataObject.SessionId => baseData.SessionID;

	string IMetadataObject.CubeName => ((IAdomdBaseObject)this).CubeName;

	string IMetadataObject.UniqueName => Name;

	Type IMetadataObject.Type => typeof(MiningServiceParameter);

	internal DataRow MiningServiceParameterRow => (DataRow)baseData.MetadataData;

	internal MiningServiceParameter(AdomdConnection connection, DataRow miningServiceParameterRow, IAdomdBaseObject parentObject, string catalog, string sessionId)
	{
		baseData = new BaseObjectData(connection, isMetadata: true, null, miningServiceParameterRow, parentObject, null, catalog, sessionId);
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

	public static bool operator ==(MiningServiceParameter o1, MiningServiceParameter o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(MiningServiceParameter o1, MiningServiceParameter o2)
	{
		return !(o1 == o2);
	}
}
