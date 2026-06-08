using System;
using System.Xml;

namespace Microsoft.AnalysisServices.Turtle;

internal static class PropertyHelper
{
	internal static bool AreValuesIdentical_2262436(string oldVal, string newVal)
	{
		if (AreValuesIdentical(oldVal, newVal))
		{
			return true;
		}
		if (oldVal == null || newVal == null)
		{
			return false;
		}
		oldVal = oldVal.Replace("\r\n", "\n");
		newVal = newVal.Replace("\r\n", "\n");
		return string.Equals(oldVal, newVal, StringComparison.Ordinal);
	}

	internal static ObjectId ConvertDataToID(object value)
	{
		if (!(value is ulong))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (ulong)value;
	}

	internal static string ConvertIDToXml(ObjectId value)
	{
		return value.value.ToString();
	}

	internal static bool AreValuesIdentical(ObjectId oldVal, ObjectId newVal)
	{
		return oldVal == newVal;
	}

	internal static ObjectType ConvertDataToTypeID(object value)
	{
		if (!(value is int))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (ObjectType)(int)value;
	}

	internal static string ConvertTypeIDToXml(ObjectType value)
	{
		int num = (int)value;
		return num.ToString();
	}

	internal static bool AreValuesIdentical(ObjectType oldVal, ObjectType newVal)
	{
		return oldVal == newVal;
	}

	internal static string ConvertDataToString(object value)
	{
		if (value is string)
		{
			return (string)value;
		}
		if (value is XmlReader)
		{
			return ((XmlReader)value).ReadOuterXml();
		}
		throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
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

	internal static bool ConvertDataToBoolean(object value)
	{
		if (!(value is bool))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (bool)value;
	}

	internal static string ConvertBooleanToXml(bool value)
	{
		return XmlConvert.ToString(value);
	}

	internal static bool AreValuesIdentical(bool oldVal, bool newVal)
	{
		return oldVal == newVal;
	}

	internal static bool BooleanDefaultFromXsd(bool value)
	{
		return value;
	}

	internal static double ConvertDataToDouble(object value)
	{
		if (!(value is double))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (double)value;
	}

	internal static string ConvertDoubleToXml(double value)
	{
		return XmlConvert.ToString(value);
	}

	internal static bool AreValuesIdentical(double oldVal, double newVal)
	{
		return oldVal == newVal;
	}

	internal static int ConvertDataToInt32(object value)
	{
		if (!(value is int))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (int)value;
	}

	internal static string ConvertInt32ToXml(int value)
	{
		return XmlConvert.ToString(value);
	}

	internal static bool AreValuesIdentical(int oldVal, int newVal)
	{
		return oldVal == newVal;
	}

	internal static int Int32DefaultFromXsd(int value)
	{
		return value;
	}

	internal static uint ConvertDataToUInt32(object value)
	{
		if (!(value is uint))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (uint)value;
	}

	internal static string ConvertUInt32ToXml(uint value)
	{
		return XmlConvert.ToString(value);
	}

	internal static bool AreValuesIdentical(uint oldVal, uint newVal)
	{
		return oldVal == newVal;
	}

	internal static uint UInt32DefaultFromXsd(uint value)
	{
		return value;
	}

	internal static long ConvertDataToInt64(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (long)value;
	}

	internal static string ConvertInt64ToXml(long value)
	{
		return XmlConvert.ToString(value);
	}

	internal static bool AreValuesIdentical(long oldVal, long newVal)
	{
		return oldVal == newVal;
	}

	internal static ulong ConvertDataToUInt64(object value)
	{
		if (!(value is ulong))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (ulong)value;
	}

	internal static string ConvertUInt64ToXml(ulong value)
	{
		return XmlConvert.ToString(value);
	}

	internal static bool AreValuesIdentical(ulong oldVal, ulong newVal)
	{
		return oldVal == newVal;
	}

	internal static DateTime ConvertDataToDateTime(object value)
	{
		if (!(value is DateTime))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (DateTime)value;
	}

	internal static bool AreValuesIdentical(DateTime oldVal, DateTime newVal)
	{
		return oldVal == newVal;
	}

	internal static ObjectState ConvertDataToObjectState(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (ObjectState)(long)value;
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

	internal static ImpersonationMode ConvertDataToImpersonationMode(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (ImpersonationMode)(long)value;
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

	internal static Alignment ConvertDataToAlignment(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (Alignment)(long)value;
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

	internal static AggregateFunction ConvertDataToAggregateFunction(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (AggregateFunction)(long)value;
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

	internal static DatasourceIsolation ConvertDataToDatasourceIsolation(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (DatasourceIsolation)(long)value;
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

	internal static ColumnType ConvertDataToColumnType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (ColumnType)(long)value;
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

	internal static PartitionSourceType ConvertDataToPartitionSourceType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (PartitionSourceType)(long)value;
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

	internal static DataType ConvertDataToDataType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (DataType)(long)value;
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

	internal static RefreshType ConvertDataToRefreshType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (RefreshType)(long)value;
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

	internal static RelationshipEndCardinality ConvertDataToRelationshipEndCardinality(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (RelationshipEndCardinality)(long)value;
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

	internal static CrossFilteringBehavior ConvertDataToCrossFilteringBehavior(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (CrossFilteringBehavior)(long)value;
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

	internal static SecurityFilteringBehavior ConvertDataToSecurityFilteringBehavior(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (SecurityFilteringBehavior)(long)value;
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

	internal static SystemObjectType ConvertDataToSystemObjectType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (SystemObjectType)(long)value;
	}

	internal static string ConvertSystemObjectTypeToXml(SystemObjectType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(SystemObjectType oldVal, SystemObjectType newVal)
	{
		return oldVal == newVal;
	}

	internal static SystemObjectType SystemObjectTypeDefaultFromXsd(int value)
	{
		return (SystemObjectType)value;
	}

	internal static SystemFlags ConvertDataToSystemFlags(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (SystemFlags)(long)value;
	}

	internal static string ConvertSystemFlagsToXml(SystemFlags value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(SystemFlags oldVal, SystemFlags newVal)
	{
		return oldVal == newVal;
	}

	internal static SystemFlags SystemFlagsDefaultFromXsd(int value)
	{
		return (SystemFlags)value;
	}

	internal static TranslatedProperty ConvertDataToTranslatedProperty(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (TranslatedProperty)(long)value;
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

	internal static DataSourceType ConvertDataToDataSourceType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (DataSourceType)(long)value;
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

	internal static RelationshipType ConvertDataToRelationshipType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (RelationshipType)(long)value;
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

	internal static DateTimeRelationshipBehavior ConvertDataToDateTimeRelationshipBehavior(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (DateTimeRelationshipBehavior)(long)value;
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

	internal static ModeType ConvertDataToModeType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (ModeType)(long)value;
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

	internal static DataViewType ConvertDataToDataViewType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (DataViewType)(long)value;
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

	internal static ModelPermission ConvertDataToModelPermission(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (ModelPermission)(long)value;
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

	internal static RoleMemberType ConvertDataToRoleMemberType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (RoleMemberType)(long)value;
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

	internal static RelationshipDefinitionType ConvertDataToRelationshipDefinitionType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (RelationshipDefinitionType)(long)value;
	}

	internal static string ConvertRelationshipDefinitionTypeToXml(RelationshipDefinitionType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(RelationshipDefinitionType oldVal, RelationshipDefinitionType newVal)
	{
		return oldVal == newVal;
	}

	internal static RelationshipDefinitionType RelationshipDefinitionTypeDefaultFromXsd(int value)
	{
		return (RelationshipDefinitionType)value;
	}

	internal static RelationshipStorageCardinality ConvertDataToRelationshipStorageCardinality(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (RelationshipStorageCardinality)(long)value;
	}

	internal static string ConvertRelationshipStorageCardinalityToXml(RelationshipStorageCardinality value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(RelationshipStorageCardinality oldVal, RelationshipStorageCardinality newVal)
	{
		return oldVal == newVal;
	}

	internal static RelationshipStorageCardinality RelationshipStorageCardinalityDefaultFromXsd(int value)
	{
		return (RelationshipStorageCardinality)value;
	}

	internal static RelationshipIndexType ConvertDataToRelationshipIndexType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (RelationshipIndexType)(long)value;
	}

	internal static string ConvertRelationshipIndexTypeToXml(RelationshipIndexType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(RelationshipIndexType oldVal, RelationshipIndexType newVal)
	{
		return oldVal == newVal;
	}

	internal static RelationshipIndexType RelationshipIndexTypeDefaultFromXsd(int value)
	{
		return (RelationshipIndexType)value;
	}

	internal static HierarchySortOrder ConvertDataToHierarchySortOrder(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (HierarchySortOrder)(long)value;
	}

	internal static string ConvertHierarchySortOrderToXml(HierarchySortOrder value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(HierarchySortOrder oldVal, HierarchySortOrder newVal)
	{
		return oldVal == newVal;
	}

	internal static HierarchySortOrder HierarchySortOrderDefaultFromXsd(int value)
	{
		return (HierarchySortOrder)value;
	}

	internal static HierarchyOptimizationLevel ConvertDataToHierarchyOptimizationLevel(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (HierarchyOptimizationLevel)(long)value;
	}

	internal static string ConvertHierarchyOptimizationLevelToXml(HierarchyOptimizationLevel value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(HierarchyOptimizationLevel oldVal, HierarchyOptimizationLevel newVal)
	{
		return oldVal == newVal;
	}

	internal static HierarchyOptimizationLevel HierarchyOptimizationLevelDefaultFromXsd(int value)
	{
		return (HierarchyOptimizationLevel)value;
	}

	internal static AttributeHierarchyMaterializationType ConvertDataToAttributeHierarchyMaterializationType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (AttributeHierarchyMaterializationType)(long)value;
	}

	internal static string ConvertAttributeHierarchyMaterializationTypeToXml(AttributeHierarchyMaterializationType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(AttributeHierarchyMaterializationType oldVal, AttributeHierarchyMaterializationType newVal)
	{
		return oldVal == newVal;
	}

	internal static AttributeHierarchyMaterializationType AttributeHierarchyMaterializationTypeDefaultFromXsd(int value)
	{
		return (AttributeHierarchyMaterializationType)value;
	}

	internal static HierarchyMaterializationType ConvertDataToHierarchyMaterializationType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (HierarchyMaterializationType)(long)value;
	}

	internal static string ConvertHierarchyMaterializationTypeToXml(HierarchyMaterializationType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(HierarchyMaterializationType oldVal, HierarchyMaterializationType newVal)
	{
		return oldVal == newVal;
	}

	internal static HierarchyMaterializationType HierarchyMaterializationTypeDefaultFromXsd(int value)
	{
		return (HierarchyMaterializationType)value;
	}

	internal static DictionaryType ConvertDataToDictionaryType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (DictionaryType)(long)value;
	}

	internal static string ConvertDictionaryTypeToXml(DictionaryType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(DictionaryType oldVal, DictionaryType newVal)
	{
		return oldVal == newVal;
	}

	internal static DictionaryType DictionaryTypeDefaultFromXsd(int value)
	{
		return (DictionaryType)value;
	}

	internal static HierarchyStructureType ConvertDataToHierarchyStructureType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (HierarchyStructureType)(long)value;
	}

	internal static string ConvertHierarchyStructureTypeToXml(HierarchyStructureType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(HierarchyStructureType oldVal, HierarchyStructureType newVal)
	{
		return oldVal == newVal;
	}

	internal static HierarchyStructureType HierarchyStructureTypeDefaultFromXsd(int value)
	{
		return (HierarchyStructureType)value;
	}

	internal static ExtendedMetadataValueType ConvertDataToExtendedMetadataValueType(object value)
	{
		if (!(value is long))
		{
			throw new Exception("Received unexpected type in discover rowset - need to run genschemas.bat?");
		}
		return (ExtendedMetadataValueType)(long)value;
	}

	internal static string ConvertExtendedMetadataValueTypeToXml(ExtendedMetadataValueType value)
	{
		return ((long)value).ToString();
	}

	internal static bool AreValuesIdentical(ExtendedMetadataValueType oldVal, ExtendedMetadataValueType newVal)
	{
		return oldVal == newVal;
	}

	internal static ExtendedMetadataValueType ExtendedMetadataValueTypeDefaultFromXsd(int value)
	{
		return (ExtendedMetadataValueType)value;
	}
}
