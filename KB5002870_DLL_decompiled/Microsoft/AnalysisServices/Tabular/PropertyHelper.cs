using System;
using System.Xml;

namespace Microsoft.AnalysisServices.Tabular;

internal static class PropertyHelper
{
	internal static bool IsDefaultValueForString(string value)
	{
		return string.IsNullOrEmpty(value);
	}

	internal static bool IsDefaultValueForBoolean(bool value)
	{
		return !value;
	}

	internal static bool IsDefaultValueForInt32(int value)
	{
		return value == 0;
	}

	internal static bool IsDefaultValueForUInt32(uint value)
	{
		return value == 0;
	}

	internal static bool IsDefaultValueForDateTime(DateTime value)
	{
		return value.CompareTo(DateTime.MinValue) == 0;
	}

	internal static bool AreValuesIdentical(object oldVal, object newVal)
	{
		return oldVal == newVal;
	}

	internal static string ConvertIDToXml(ObjectId value)
	{
		return value.ToString();
	}

	internal static bool AreValuesIdentical(ObjectId oldVal, ObjectId newVal)
	{
		return oldVal == newVal;
	}

	internal static string ConvertStringToXml(string value)
	{
		return value;
	}

	internal static bool AreValuesIdentical(string oldVal, string newVal)
	{
		if (oldVal == null)
		{
			oldVal = "";
		}
		if (newVal == null)
		{
			newVal = "";
		}
		return oldVal.Equals(newVal, StringComparison.Ordinal);
	}

	internal static string ConvertBooleanToXml(bool value)
	{
		return XmlConvert.ToString(value);
	}

	internal static bool AreValuesIdentical(bool oldVal, bool newVal)
	{
		return oldVal == newVal;
	}

	internal static string ConvertInt32ToXml(int value)
	{
		return XmlConvert.ToString(value);
	}

	internal static bool AreValuesIdentical(int oldVal, int newVal)
	{
		return oldVal == newVal;
	}

	internal static string ConvertInt64ToXml(long value)
	{
		return XmlConvert.ToString(value);
	}

	internal static bool AreValuesIdentical(long oldVal, long newVal)
	{
		return oldVal == newVal;
	}

	internal static string ConvertDateTimeToXml(DateTime value)
	{
		return XmlConvert.ToString(value, XmlDateTimeSerializationMode.Utc);
	}

	internal static bool AreValuesIdentical(DateTime oldVal, DateTime newVal)
	{
		return oldVal == newVal;
	}

	internal static string ConvertObjectStateToXml(ObjectState value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(ObjectState oldVal, ObjectState newVal)
	{
		return oldVal == newVal;
	}

	internal static ObjectState ObjectStateDefaultFromXsd(int value)
	{
		return (ObjectState)value;
	}

	internal static string ConvertImpersonationModeToXml(ImpersonationMode value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(ImpersonationMode oldVal, ImpersonationMode newVal)
	{
		return oldVal == newVal;
	}

	internal static ImpersonationMode ImpersonationModeDefaultFromXsd(int value)
	{
		return (ImpersonationMode)value;
	}

	internal static string ConvertAlignmentToXml(Alignment value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(Alignment oldVal, Alignment newVal)
	{
		return oldVal == newVal;
	}

	internal static Alignment AlignmentDefaultFromXsd(int value)
	{
		return (Alignment)value;
	}

	internal static string ConvertAggregateFunctionToXml(AggregateFunction value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(AggregateFunction oldVal, AggregateFunction newVal)
	{
		return oldVal == newVal;
	}

	internal static AggregateFunction AggregateFunctionDefaultFromXsd(int value)
	{
		return (AggregateFunction)value;
	}

	internal static string ConvertDatasourceIsolationToXml(DatasourceIsolation value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(DatasourceIsolation oldVal, DatasourceIsolation newVal)
	{
		return oldVal == newVal;
	}

	internal static DatasourceIsolation DatasourceIsolationDefaultFromXsd(int value)
	{
		return (DatasourceIsolation)value;
	}

	internal static string ConvertColumnTypeToXml(ColumnType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(ColumnType oldVal, ColumnType newVal)
	{
		return oldVal == newVal;
	}

	internal static ColumnType ColumnTypeDefaultFromXsd(int value)
	{
		return (ColumnType)value;
	}

	internal static string ConvertPartitionSourceTypeToXml(PartitionSourceType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(PartitionSourceType oldVal, PartitionSourceType newVal)
	{
		return oldVal == newVal;
	}

	internal static PartitionSourceType PartitionSourceTypeDefaultFromXsd(int value)
	{
		return (PartitionSourceType)value;
	}

	internal static string ConvertDataTypeToXml(DataType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(DataType oldVal, DataType newVal)
	{
		return oldVal == newVal;
	}

	internal static DataType DataTypeDefaultFromXsd(int value)
	{
		return (DataType)value;
	}

	internal static string ConvertRefreshTypeToXml(RefreshType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(RefreshType oldVal, RefreshType newVal)
	{
		return oldVal == newVal;
	}

	internal static RefreshType RefreshTypeDefaultFromXsd(int value)
	{
		return (RefreshType)value;
	}

	internal static string ConvertRelationshipEndCardinalityToXml(RelationshipEndCardinality value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(RelationshipEndCardinality oldVal, RelationshipEndCardinality newVal)
	{
		return oldVal == newVal;
	}

	internal static RelationshipEndCardinality RelationshipEndCardinalityDefaultFromXsd(int value)
	{
		return (RelationshipEndCardinality)value;
	}

	internal static string ConvertCrossFilteringBehaviorToXml(CrossFilteringBehavior value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(CrossFilteringBehavior oldVal, CrossFilteringBehavior newVal)
	{
		return oldVal == newVal;
	}

	internal static CrossFilteringBehavior CrossFilteringBehaviorDefaultFromXsd(int value)
	{
		return (CrossFilteringBehavior)value;
	}

	internal static string ConvertSecurityFilteringBehaviorToXml(SecurityFilteringBehavior value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(SecurityFilteringBehavior oldVal, SecurityFilteringBehavior newVal)
	{
		return oldVal == newVal;
	}

	internal static SecurityFilteringBehavior SecurityFilteringBehaviorDefaultFromXsd(int value)
	{
		return (SecurityFilteringBehavior)value;
	}

	internal static string ConvertTranslatedPropertyToXml(TranslatedProperty value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(TranslatedProperty oldVal, TranslatedProperty newVal)
	{
		return oldVal == newVal;
	}

	internal static TranslatedProperty TranslatedPropertyDefaultFromXsd(int value)
	{
		return (TranslatedProperty)value;
	}

	internal static string ConvertDataSourceTypeToXml(DataSourceType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(DataSourceType oldVal, DataSourceType newVal)
	{
		return oldVal == newVal;
	}

	internal static DataSourceType DataSourceTypeDefaultFromXsd(int value)
	{
		return (DataSourceType)value;
	}

	internal static string ConvertRelationshipTypeToXml(RelationshipType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(RelationshipType oldVal, RelationshipType newVal)
	{
		return oldVal == newVal;
	}

	internal static RelationshipType RelationshipTypeDefaultFromXsd(int value)
	{
		return (RelationshipType)value;
	}

	internal static string ConvertDateTimeRelationshipBehaviorToXml(DateTimeRelationshipBehavior value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(DateTimeRelationshipBehavior oldVal, DateTimeRelationshipBehavior newVal)
	{
		return oldVal == newVal;
	}

	internal static DateTimeRelationshipBehavior DateTimeRelationshipBehaviorDefaultFromXsd(int value)
	{
		return (DateTimeRelationshipBehavior)value;
	}

	internal static string ConvertModeTypeToXml(ModeType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(ModeType oldVal, ModeType newVal)
	{
		return oldVal == newVal;
	}

	internal static ModeType ModeTypeDefaultFromXsd(int value)
	{
		return (ModeType)value;
	}

	internal static string ConvertDataViewTypeToXml(DataViewType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(DataViewType oldVal, DataViewType newVal)
	{
		return oldVal == newVal;
	}

	internal static DataViewType DataViewTypeDefaultFromXsd(int value)
	{
		return (DataViewType)value;
	}

	internal static string ConvertModelPermissionToXml(ModelPermission value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(ModelPermission oldVal, ModelPermission newVal)
	{
		return oldVal == newVal;
	}

	internal static ModelPermission ModelPermissionDefaultFromXsd(int value)
	{
		return (ModelPermission)value;
	}

	internal static string ConvertRoleMemberTypeToXml(RoleMemberType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(RoleMemberType oldVal, RoleMemberType newVal)
	{
		return oldVal == newVal;
	}

	internal static RoleMemberType RoleMemberTypeDefaultFromXsd(int value)
	{
		return (RoleMemberType)value;
	}
}
