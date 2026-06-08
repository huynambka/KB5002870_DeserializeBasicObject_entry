using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.AnalysisServices;

[CompilerGenerated]
internal class ValidationSR
{
	[CompilerGenerated]
	public class Keys
	{
		public const string ListStart = "ListStart";

		public const string List = "List";

		public const string RuleCategory_Database = "RuleCategory_Database";

		public const string RuleCategory_DataSource = "RuleCategory_DataSource";

		public const string RuleCategory_Dimension = "RuleCategory_Dimension";

		public const string RuleCategory_Cube = "RuleCategory_Cube";

		public const string RuleCategory_PartitionAndAggregation = "RuleCategory_PartitionAndAggregation";

		public const string DataSourceView_DataSourceNotSpecified = "DataSourceView_DataSourceNotSpecified";

		public const string Action_TargetNotDefined = "Action_TargetNotDefined";

		public const string Action_ExpressionNotDefined = "Action_ExpressionNotDefined";

		public const string Cube_NoDimensionsDefined = "Cube_NoDimensionsDefined";

		public const string Cube_NoDefaultMdxScriptDefined = "Cube_NoDefaultMdxScriptDefined";

		public const string Cube_MultipleDefaultMdxScriptsDefined = "Cube_MultipleDefaultMdxScriptsDefined";

		public const string Cube_PerspectiveNotAllow = "Cube_PerspectiveNotAllow";

		public const string Cube_CubeDimensionsWithExcludeDimensionNameAndDuplicateHierarchies = "Cube_CubeDimensionsWithExcludeDimensionNameAndDuplicateHierarchies";

		public const string DatabasePermission_WriteCannotBeAllowed = "DatabasePermission_WriteCannotBeAllowed";

		public const string Database_AssemblyNotAllowed = "Database_AssemblyNotAllowed";

		public const string Server_AssemblyNotAllowed = "Server_AssemblyNotAllowed";

		public const string Server_BackupNotAllowed = "Server_BackupNotAllowed";

		public const string Server_RestoreNotAllowed = "Server_RestoreNotAllowed";

		public const string Dimension_NoHierarchiesDefined = "Dimension_NoHierarchiesDefined";

		public const string Dimension_NoAttributesDefined = "Dimension_NoAttributesDefined";

		public const string Dimension_NoKeyAttributeDefined = "Dimension_NoKeyAttributeDefined";

		public const string Dimension_DependsOnDimensionIsUnknown = "Dimension_DependsOnDimensionIsUnknown";

		public const string Dimension_AttributesFormLoops = "Dimension_AttributesFormLoops";

		public const string Dimension_MultipleKeysDefined = "Dimension_MultipleKeysDefined";

		public const string Dimension_MultipleParentsDefined = "Dimension_MultipleParentsDefined";

		public const string Dimension_WritebackRequiresDataSourceViewBinding = "Dimension_WritebackRequiresDataSourceViewBinding";

		public const string Dimension_WritebackOnlyPossibleForStarSchemas = "Dimension_WritebackOnlyPossibleForStarSchemas";

		public const string Dimension_DM_DataMiningDimensionRequiresAnAttributeWithID = "Dimension_DM_DataMiningDimensionRequiresAnAttributeWithID";

		public const string Dimension_DM_ParentUniqueNameAttributeIsNotParent = "Dimension_DM_ParentUniqueNameAttributeIsNotParent";

		public const string Dimension_DM_NodeUniqueNameAttributeIsNotKey = "Dimension_DM_NodeUniqueNameAttributeIsNotKey";

		public const string Dimension_DM_AttributeIsNotRelatedWithTheKey = "Dimension_DM_AttributeIsNotRelatedWithTheKey";

		public const string Dimension_LinkedMeasureNotAllow = "Dimension_LinkedMeasureNotAllow";

		public const string Dimension_WritebackNotAllow = "Dimension_WritebackNotAllow";

		public const string Attribute_KeyColumns_Empty = "Attribute_KeyColumns_Empty";

		public const string Attribute_KeyColumn_InvalidSourceType = "Attribute_KeyColumn_InvalidSourceType";

		public const string Attribute_KeyColumn_InvalidTable = "Attribute_KeyColumn_InvalidTable";

		public const string Attribute_KeyColumn_InvalidColumn = "Attribute_KeyColumn_InvalidColumn";

		public const string Attribute_NameColumn_InvalidSourceType = "Attribute_NameColumn_InvalidSourceType";

		public const string Attribute_NameColumn_InvalidTable = "Attribute_NameColumn_InvalidTable";

		public const string Attribute_NameColumn_InvalidColumn = "Attribute_NameColumn_InvalidColumn";

		public const string Attribute_ParentAttributeMustBeRelatedToTheKeyAttribute = "Attribute_ParentAttributeMustBeRelatedToTheKeyAttribute";

		public const string Attribute_NotRelatedToTheKeyAttribute = "Attribute_NotRelatedToTheKeyAttribute";

		public const string Attribute_AttributeRelationshipIsUnknown = "Attribute_AttributeRelationshipIsUnknown";

		public const string Attribute_KeyColumnsOfParentAttributeDoNotCorrespondToOnesOfKeyAttribute = "Attribute_KeyColumnsOfParentAttributeDoNotCorrespondToOnesOfKeyAttribute";

		public const string Attribute_ParentAttributeCannotHaveAttributeRelationships = "Attribute_ParentAttributeCannotHaveAttributeRelationships";

		public const string Attribute_KeyRequiresAttributeHierarchyEnabled = "Attribute_KeyRequiresAttributeHierarchyEnabled";

		public const string Attribute_AttributeRelationshipsRequireAttributeHierarchyEnabled = "Attribute_AttributeRelationshipsRequireAttributeHierarchyEnabled";

		public const string Attribute_OrderByAttribute_IsSelf = "Attribute_OrderByAttribute_IsSelf";

		public const string Attribute_OrderByAttribute_IsUnknown = "Attribute_OrderByAttribute_IsUnknown";

		public const string Attribute_OrderByAttribute_IsNotRelated = "Attribute_OrderByAttribute_IsNotRelated";

		public const string Attribute_OrderBy_IsSetWithoutOrderByAttributeID = "Attribute_OrderBy_IsSetWithoutOrderByAttributeID";

		public const string Attribute_Type_ShouldBeDaysForTheKeyOfATimeDimension = "Attribute_Type_ShouldBeDaysForTheKeyOfATimeDimension";

		public const string Attribute_DiscretizationMethod_ShouldBeNoneForWriteEnabledDimensions = "Attribute_DiscretizationMethod_ShouldBeNoneForWriteEnabledDimensions";

		public const string Attribute_BrowsableRelatedAttributesRequireIsAggregatable = "Attribute_BrowsableRelatedAttributesRequireIsAggregatable";

		public const string AttributeRelationship_CreatesLoops = "AttributeRelationship_CreatesLoops";

		public const string AttributeRelationship_RelationshipTypeCannotBeNoneForTheKey = "AttributeRelationship_RelationshipTypeCannotBeNoneForTheKey";

		public const string Hierarchy_NoLevelsDefined = "Hierarchy_NoLevelsDefined";

		public const string Hierarchy_LevelBasedOnAttributeMarkedAsParentMustNotBeInHierarchy = "Hierarchy_LevelBasedOnAttributeMarkedAsParentMustNotBeInHierarchy";

		public const string Hierarchy_NoneAggregatableLevelCantHaveLevelsAboveIt = "Hierarchy_NoneAggregatableLevelCantHaveLevelsAboveIt";

		public const string Hierarchy_ManyLevelsReuseTheSameAttribute = "Hierarchy_ManyLevelsReuseTheSameAttribute";

		public const string Level_SourceAttributeIsUnknown = "Level_SourceAttributeIsUnknown";

		public const string Level_SourceAttributeOfParentChildLevelIsNotTheKeyAttribute = "Level_SourceAttributeOfParentChildLevelIsNotTheKeyAttribute";

		public const string Level_SourceAttributeDoesntHaveAttributeHierarchyEnabled = "Level_SourceAttributeDoesntHaveAttributeHierarchyEnabled";

		public const string Level_ParentAttributeDoesntHaveAttributeHierarchyEnabled = "Level_ParentAttributeDoesntHaveAttributeHierarchyEnabled";

		public const string DimensionPermission_WriteAccessRequiresRead = "DimensionPermission_WriteAccessRequiresRead";

		public const string DimensionPermission_WriteAccessRequiresNoAllowedOrDeniedSets = "DimensionPermission_WriteAccessRequiresNoAllowedOrDeniedSets";

		public const string DimensionPermission_AccessNoneRequiresAllAttributesAggregatable = "DimensionPermission_AccessNoneRequiresAllAttributesAggregatable";

		public const string MiningStructure_KeyTimeNotDefined = "MiningStructure_KeyTimeNotDefined";

		public const string MiningStructure_KeyTimeInNestedTableNotDefined = "MiningStructure_KeyTimeInNestedTableNotDefined";

		public const string MiningStructure_KeyTimeNotAllowed = "MiningStructure_KeyTimeNotAllowed";

		public const string MiningStructure_MultipleKeyTimeNotAllowed = "MiningStructure_MultipleKeyTimeNotAllowed";

		public const string MiningStructure_MultipleKeyNotAllowedInNestedTable = "MiningStructure_MultipleKeyNotAllowedInNestedTable";

		public const string MiningStructure_ContentTypeNotSupportedMessage = "MiningStructure_ContentTypeNotSupportedMessage";

		public const string MiningStructure_NestedTableForeignKeyNotCaseKey = "MiningStructure_NestedTableForeignKeyNotCaseKey";

		public const string MiningModel_KeyColumnNotDefined = "MiningModel_KeyColumnNotDefined";

		public const string MiningModel_PredictColumnNotDefined = "MiningModel_PredictColumnNotDefined";

		public const string MiningModel_ForeignKeyPresentMessage = "MiningModel_ForeignKeyPresentMessage";

		public const string MiningModel_PluginAlgorithmNotAllowed = "MiningModel_PluginAlgorithmNotAllowed";

		public const string MiningModelColumn_NoNestedColumnShouldBeDefinedBecauseSourceIsScalar = "MiningModelColumn_NoNestedColumnShouldBeDefinedBecauseSourceIsScalar";

		public const string MiningModelColumn_UnexpectedType = "MiningModelColumn_UnexpectedType";

		public const string MiningModelColumn_Columns_KeyNotDefined = "MiningModelColumn_Columns_KeyNotDefined";

		public const string MiningModelColumn_NoFilterShouldBeDefinedBecauseSourceIsScalar = "MiningModelColumn_NoFilterShouldBeDefinedBecauseSourceIsScalar";

		public const string MiningStructureColumn_AttributeHierarchyNotEnabled = "MiningStructureColumn_AttributeHierarchyNotEnabled";

		public const string MiningStructureColumn_PropertyShouldNotBeDefinedInRelationalMiningStructure = "MiningStructureColumn_PropertyShouldNotBeDefinedInRelationalMiningStructure";

		public const string MiningStructureColumn_PropertyShouldNotBeDefinedInOlapMiningStructure = "MiningStructureColumn_PropertyShouldNotBeDefinedInOlapMiningStructure";

		public const string MiningStructureColumn_NoPathFromKeyColumnsTableToNameColumnTable = "MiningStructureColumn_NoPathFromKeyColumnsTableToNameColumnTable";

		public const string MiningStructureColumn_MultiPathsFromKeyColumnsTableToNameColumnTable = "MiningStructureColumn_MultiPathsFromKeyColumnsTableToNameColumnTable";

		public const string MiningStructureColumn_SourceCubeNeedsToBeTheSameAsForTheMiningStructure = "MiningStructureColumn_SourceCubeNeedsToBeTheSameAsForTheMiningStructure";

		public const string MiningStructureColumn_ForeignKeyColumns_Count = "MiningStructureColumn_ForeignKeyColumns_Count";

		public const string MiningStructureColumn_ForeignKeyColumns_DataType = "MiningStructureColumn_ForeignKeyColumns_DataType";

		public const string MiningStructureColumn_UnexpectedType = "MiningStructureColumn_UnexpectedType";

		public const string MiningStructureColumn_Columns_KeyNotTextType = "MiningStructureColumn_Columns_KeyNotTextType";

		public const string MiningStructureColumn_IncompatibleContentType = "MiningStructureColumn_IncompatibleContentType";

		public const string MiningStructureColumn_KeyColumnIsBasedOnGuidDataColumn = "MiningStructureColumn_KeyColumnIsBasedOnGuidDataColumn";

		public const string TableMiningStructureColumn_ForeignKeyColumns_NoPathToCaseTable = "TableMiningStructureColumn_ForeignKeyColumns_NoPathToCaseTable";

		public const string TableMiningStructureColumn_ForeignKeyColumns_MultiPathsToCaseTable = "TableMiningStructureColumn_ForeignKeyColumns_MultiPathsToCaseTable";

		public const string TableMiningStructureColumn_ForeignKeyColumns_NoPathFromTheNestedKey = "TableMiningStructureColumn_ForeignKeyColumns_NoPathFromTheNestedKey";

		public const string TableMiningStructureColumn_ForeignKeyColumns_MultiPathsFromTheNestedKey = "TableMiningStructureColumn_ForeignKeyColumns_MultiPathsFromTheNestedKey";

		public const string MiningStructureColumns_KeyColumnNotDefined = "MiningStructureColumns_KeyColumnNotDefined";

		public const string MiningStructureColumns_MultipleKeyColumnsDefined = "MiningStructureColumns_MultipleKeyColumnsDefined";

		public const string MiningStructureColumns_NoPathFromKeyToColumn = "MiningStructureColumns_NoPathFromKeyToColumn";

		public const string MiningStructureColumns_MultiPathsFromKeyToColumn = "MiningStructureColumns_MultiPathsFromKeyToColumn";

		public const string Kpi_Value_Missing = "Kpi_Value_Missing";

		public const string Kpi_AssociatedMeasureGroupIsUnknown = "Kpi_AssociatedMeasureGroupIsUnknown";

		public const string MeasureGroup_NoDimensionsDefined = "MeasureGroup_NoDimensionsDefined";

		public const string MeasureGroup_NoMeasuresDefined = "MeasureGroup_NoMeasuresDefined";

		public const string MeasureGroup_PartitionsWithSameSourceTableAndFilter = "MeasureGroup_PartitionsWithSameSourceTableAndFilter";

		public const string MeasureGroup_SemiadditiveMeasureRequiresTimeDimension = "MeasureGroup_SemiadditiveMeasureRequiresTimeDimension";

		public const string MeasureGroup_SourceMeasureGroupIsInTheSameCube = "MeasureGroup_SourceMeasureGroupIsInTheSameCube";

		public const string MeasureGroup_SourceIsSelf = "MeasureGroup_SourceIsSelf";

		public const string MeasureGroup_DegenerateDimensionsAreBasedOnDifferentDimensions = "MeasureGroup_DegenerateDimensionsAreBasedOnDifferentDimensions";

		public const string MeasureGroup_CubeDimensionIsNotIncludedAsDegenerate = "MeasureGroup_CubeDimensionIsNotIncludedAsDegenerate";

		public const string MeasureGroup_ContainsRelationshipsParticipatingInLoops = "MeasureGroup_ContainsRelationshipsParticipatingInLoops";

		public const string MeasureGroup_AtMostTwoNonWritebackPartition = "MeasureGroup_AtMostTwoNonWritebackPartition";

		public const string MeasureGroup_LinkingToAnotherDatabaseNotAllowed = "MeasureGroup_LinkingToAnotherDatabaseNotAllowed";

		public const string MeasureGroup_WriteEnabledWithNonSumOrUnsignedMeasures = "MeasureGroup_WriteEnabledWithNonSumOrUnsignedMeasures";

		public const string Measure_Source_ValueNotSupportedForNullProcessing = "Measure_Source_ValueNotSupportedForNullProcessing";

		public const string Measure_DistinctCountRequiresNumericDataType = "Measure_DistinctCountRequiresNumericDataType";

		public const string Measure_AggregateFunctionNotAllow = "Measure_AggregateFunctionNotAllow";

		public const string Measure_ByAccountRequiresAccountDimensionAndAttribute = "Measure_ByAccountRequiresAccountDimensionAndAttribute";

		public const string RegularMeasureGroupDimension_GranularityNotDefined = "RegularMeasureGroupDimension_GranularityNotDefined";

		public const string RegularMeasureGroupDimension_MultipleGranularitiesDefined = "RegularMeasureGroupDimension_MultipleGranularitiesDefined";

		public const string ManyToManyMeasureGroupDimension_MeasureGroupIsSameAsParent = "ManyToManyMeasureGroupDimension_MeasureGroupIsSameAsParent";

		public const string ManyToManyMeasureGroupDimension_MeasureGroupShouldContainTheCubeDimension = "ManyToManyMeasureGroupDimension_MeasureGroupShouldContainTheCubeDimension";

		public const string Partition_RemotePartitionNotAllowed = "Partition_RemotePartitionNotAllowed";

		public const string ReferenceMeasureGroupDimension_IntermediateCubeDimensionIsUnknown = "ReferenceMeasureGroupDimension_IntermediateCubeDimensionIsUnknown";

		public const string ReferenceMeasureGroupDimension_IntermediateCubeDimensionShouldBeIncludedInMeasureGroup = "ReferenceMeasureGroupDimension_IntermediateCubeDimensionShouldBeIncludedInMeasureGroup";

		public const string ReferenceMeasureGroupDimension_ChainingRequiresMaterialization = "ReferenceMeasureGroupDimension_ChainingRequiresMaterialization";

		public const string ReferenceMeasureGroupDimension_IntermediateReferenceDimensionIsNotMaterialized = "ReferenceMeasureGroupDimension_IntermediateReferenceDimensionIsNotMaterialized";

		public const string ReferenceMeasureGroupDimension_IntermediateDimensionIsReferenced = "ReferenceMeasureGroupDimension_IntermediateDimensionIsReferenced";

		public const string ReferenceMeasureGroupDimension_IntermediateGranularityAttributeIsUnknown = "ReferenceMeasureGroupDimension_IntermediateGranularityAttributeIsUnknown";

		public const string ReferenceMeasureGroupDimension_IntermediateGranularityAttribute_AttributeHierarchyShouldBeEnabled = "ReferenceMeasureGroupDimension_IntermediateGranularityAttribute_AttributeHierarchyShouldBeEnabled";

		public const string ReferenceMeasureGroupDimension_GranularityAttributeIsUnknown = "ReferenceMeasureGroupDimension_GranularityAttributeIsUnknown";

		public const string ReferenceMeasureGroupDimension_GranularityAttribute_AttributeHierarchyShouldBeEnabled = "ReferenceMeasureGroupDimension_GranularityAttribute_AttributeHierarchyShouldBeEnabled";

		public const string ReferenceMeasureGroupDimension_KeyColumnsCountDontMatch = "ReferenceMeasureGroupDimension_KeyColumnsCountDontMatch";

		public const string ReferenceMeasureGroupDimension_KeyColumnsDataTypesDontMatch = "ReferenceMeasureGroupDimension_KeyColumnsDataTypesDontMatch";

		public const string ReferenceMeasureGroupDimension_LoopDetected = "ReferenceMeasureGroupDimension_LoopDetected";

		public const string ReferenceMeasureGroupDimension_MaterializedCannotHaveIntermediateTimeDimension = "ReferenceMeasureGroupDimension_MaterializedCannotHaveIntermediateTimeDimension";

		public const string DataMiningMeasureGroupDimension_CaseCubeDimensionIsInvalid = "DataMiningMeasureGroupDimension_CaseCubeDimensionIsInvalid";

		public const string DataMiningMeasureGroupDimension_CubeDimensionShouldBeDataMiningDimension = "DataMiningMeasureGroupDimension_CubeDimensionShouldBeDataMiningDimension";

		public const string DataMiningMeasureGroupDimension_CaseDimensionsShouldMatch = "DataMiningMeasureGroupDimension_CaseDimensionsShouldMatch";

		public const string MeasureGroupAttribute_KeyColumnsCountDontMatch = "MeasureGroupAttribute_KeyColumnsCountDontMatch";

		public const string MeasureGroupAttribute_KeyColumnDataTypeDoesnMatch = "MeasureGroupAttribute_KeyColumnDataTypeDoesnMatch";

		public const string MeasureGroupAttribute_AParentAttributeCannotBeGranularity = "MeasureGroupAttribute_AParentAttributeCannotBeGranularity";

		public const string MeasureGroupAttribute_GranularityRequiresAttributeHierarchyEnabled = "MeasureGroupAttribute_GranularityRequiresAttributeHierarchyEnabled";

		public const string Perspective_NoDimensionsDefined = "Perspective_NoDimensionsDefined";

		public const string MdxScript_CommandHasNoText = "MdxScript_CommandHasNoText";

		public const string MdxScript_ThereAreOtherDefaultMdxScriptsInTheCube = "MdxScript_ThereAreOtherDefaultMdxScriptsInTheCube";

		public const string MdxScript_AnnotationsNotallowedOnCommand = "MdxScript_AnnotationsNotallowedOnCommand";

		public const string SourceIsMissing = "SourceIsMissing";

		public const string SourceTableIsUnknown = "SourceTableIsUnknown";

		public const string SourceColumnIsUnknown = "SourceColumnIsUnknown";

		public const string BindingProperty_CannotCheckReference = "BindingProperty_CannotCheckReference";

		public const string BindingProperty_InvalidType = "BindingProperty_InvalidType";

		public const string BindingProperty_UnspecifiedReference = "BindingProperty_UnspecifiedReference";

		public const string BindingProperty_UnknownReference = "BindingProperty_UnknownReference";

		public const string DataItems_DataType_IsInvalid = "DataItems_DataType_IsInvalid";

		public const string DataItem_DataType_IsInvalid = "DataItem_DataType_IsInvalid";

		public const string DataItem_DataType_IsUnexpected = "DataItem_DataType_IsUnexpected";

		public const string DataItems_Source_NotSpecified = "DataItems_Source_NotSpecified";

		public const string DataItem_Source_NotSpecified = "DataItem_Source_NotSpecified";

		public const string DataItems_Source_InvalidType = "DataItems_Source_InvalidType";

		public const string DataItem_Source_InvalidType = "DataItem_Source_InvalidType";

		public const string DataItems_Source_UndefinedTable = "DataItems_Source_UndefinedTable";

		public const string DataItem_Source_UndefinedTable = "DataItem_Source_UndefinedTable";

		public const string DataItems_Source_InvalidTable = "DataItems_Source_InvalidTable";

		public const string DataItem_Source_InvalidTable = "DataItem_Source_InvalidTable";

		public const string DataItems_Source_UndefinedColumn = "DataItems_Source_UndefinedColumn";

		public const string DataItem_Source_UndefinedColumn = "DataItem_Source_UndefinedColumn";

		public const string DataItems_Source_InvalidColumn = "DataItems_Source_InvalidColumn";

		public const string DataItem_Source_InvalidColumn = "DataItem_Source_InvalidColumn";

		public const string DataItems_AllNeedToBeInTheSameTable = "DataItems_AllNeedToBeInTheSameTable";

		public const string DataItem_NullProcessing_UnknownMember = "DataItem_NullProcessing_UnknownMember";

		public const string DataItem_NullProcessing_UnknownMemberForKey = "DataItem_NullProcessing_UnknownMemberForKey";

		public const string DataSourceIsUnknown = "DataSourceIsUnknown";

		public const string NameIsMissing = "NameIsMissing";

		public const string IDIsMissing = "IDIsMissing";

		public const string ParentIsMissing = "ParentIsMissing";

		public const string ParentOfParticularTypeIsMissing = "ParentOfParticularTypeIsMissing";

		public const string FullErrorText = "FullErrorText";

		public const string PropertiesCannotBeSpecifiedInTheSameTime = "PropertiesCannotBeSpecifiedInTheSameTime";

		public const string ReferenceIsInvalid = "ReferenceIsInvalid";

		public const string NameColumnShouldBeDefinedIfMoreThanOneKeyColumnIsDefined = "NameColumnShouldBeDefinedIfMoreThanOneKeyColumnIsDefined";

		public const string ParentServerIsMissing = "ParentServerIsMissing";

		public const string Translation_NotAllow = "Translation_NotAllow";

		public const string ProactiveCaching_CanNotEnable = "ProactiveCaching_CanNotEnable";

		public const string Partition_IsLargeWithNoAggs1 = "Partition_IsLargeWithNoAggs1";

		public const string Partition_IsLargeWithNoAggs2 = "Partition_IsLargeWithNoAggs2";

		public const string MeasureGroup_HasLargePartitions = "MeasureGroup_HasLargePartitions";

		public const string MeasureGroup_HasPartitionsToConsolidate = "MeasureGroup_HasPartitionsToConsolidate";

		public const string AggregationDesign_NotUsedByAnyPartition1 = "AggregationDesign_NotUsedByAnyPartition1";

		public const string AggregationDesign_NotUsedByAnyPartition2 = "AggregationDesign_NotUsedByAnyPartition2";

		public const string MeasureGroup_HasTooManyAggregationDesigns = "MeasureGroup_HasTooManyAggregationDesigns";

		public const string IntermediateGranularityNotAggregated1 = "IntermediateGranularityNotAggregated1";

		public const string IntermediateGranularityNotAggregated2 = "IntermediateGranularityNotAggregated2";

		public const string CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup1 = "CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup1";

		public const string CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup2 = "CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup2";

		public const string PartitionWithTooManyAggregations = "PartitionWithTooManyAggregations";

		public const string AggregationHasRelatedAttributes1 = "AggregationHasRelatedAttributes1";

		public const string AggregationHasRelatedAttributes2 = "AggregationHasRelatedAttributes2";

		public const string Partition_RolapWithNoSlice = "Partition_RolapWithNoSlice";

		public const string Dimension_IsNotParentChildAndHasNoHierarchy = "Dimension_IsNotParentChildAndHasNoHierarchy";

		public const string Hierarchy_IsUnNatural1 = "Hierarchy_IsUnNatural1";

		public const string Hierarchy_IsUnNatural2 = "Hierarchy_IsUnNatural2";

		public const string DimensionIgnoresDuplicateKeys = "DimensionIgnoresDuplicateKeys";

		public const string DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy = "DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy";

		public const string Dimension_HasMultipleNonAggregatableAttributes1 = "Dimension_HasMultipleNonAggregatableAttributes1";

		public const string Dimension_HasMultipleNonAggregatableAttributes2 = "Dimension_HasMultipleNonAggregatableAttributes2";

		public const string AggregationBelowGranularity1 = "AggregationBelowGranularity1";

		public const string AggregationBelowGranularity2 = "AggregationBelowGranularity2";

		public const string DimensionAttribute_IsNonAggregatableInParentChild = "DimensionAttribute_IsNonAggregatableInParentChild";

		public const string NonAggregatableAttributeNeedsDefaultMember = "NonAggregatableAttributeNeedsDefaultMember";

		public const string Dimension_KeyAttributeOfParentChildShouldHaveHierarchyNotVisible = "Dimension_KeyAttributeOfParentChildShouldHaveHierarchyNotVisible";

		public const string Dimension_HasUnknownMemberSetToHidden = "Dimension_HasUnknownMemberSetToHidden";

		public const string Attribute_LargeAttributeWithNonNumericKey = "Attribute_LargeAttributeWithNonNumericKey";

		public const string NonKeyLargeAttributeWithVisibleHierarchy = "NonKeyLargeAttributeWithVisibleHierarchy";

		public const string Dimension_RolapWithUnaryOperatorsOrCustomRollups = "Dimension_RolapWithUnaryOperatorsOrCustomRollups";

		public const string AttributeTypeAccountOrTimeNeedsMatchingDimension1 = "AttributeTypeAccountOrTimeNeedsMatchingDimension1";

		public const string AttributeTypeAccountOrTimeNeedsMatchingDimension2 = "AttributeTypeAccountOrTimeNeedsMatchingDimension2";

		public const string AttributeTypeNeedsMatchingDimension1 = "AttributeTypeNeedsMatchingDimension1";

		public const string AttributeTypeNeedsMatchingDimension2 = "AttributeTypeNeedsMatchingDimension2";

		public const string DimensionTypeAccountOrTimeNeedsMatchingAttribute1 = "DimensionTypeAccountOrTimeNeedsMatchingAttribute1";

		public const string DimensionTypeAccountOrTimeNeedsMatchingAttribute2 = "DimensionTypeAccountOrTimeNeedsMatchingAttribute2";

		public const string DimensionTypeNeedsMatchingAttribute1 = "DimensionTypeNeedsMatchingAttribute1";

		public const string DimensionTypeNeedsMatchingAttribute2 = "DimensionTypeNeedsMatchingAttribute2";

		public const string AttributesTypesDontMatch1 = "AttributesTypesDontMatch1";

		public const string AttributesTypesDontMatch2 = "AttributesTypesDontMatch2";

		public const string LevelHasFewerMembersThanUpperLevel = "LevelHasFewerMembersThanUpperLevel";

		public const string DimensionAndRelationshipTypes = "DimensionAndRelationshipTypes";

		public const string RedundantRelationship1 = "RedundantRelationship1";

		public const string RedundantRelationship2 = "RedundantRelationship2";

		public const string DiamondShapeRelationships1 = "DiamondShapeRelationships1";

		public const string DiamondShapeRelationships2 = "DiamondShapeRelationships2";

		public const string AttributeRelationshipName1 = "AttributeRelationshipName1";

		public const string AttributeRelationshipName2 = "AttributeRelationshipName2";

		public const string DimensionWithPollingQuery = "DimensionWithPollingQuery";

		public const string NoTimeDimension1 = "NoTimeDimension1";

		public const string NoTimeDimension2 = "NoTimeDimension2";

		public const string TooManyParentChildDimsWithOutlineCalcs = "TooManyParentChildDimsWithOutlineCalcs";

		public const string ParentChildDimensionWithLargeKey = "ParentChildDimensionWithLargeKey";

		public const string DimensionProcessByTable1 = "DimensionProcessByTable1";

		public const string DimensionProcessByTable2 = "DimensionProcessByTable2";

		public const string Database_TooManyDimensionsWithSingleAttribute = "Database_TooManyDimensionsWithSingleAttribute";

		public const string DistinctCountMeasure = "DistinctCountMeasure";

		public const string ManyToManyHasLargeIntermediate = "ManyToManyHasLargeIntermediate";

		public const string CubeWithSingleDimension = "CubeWithSingleDimension";

		public const string LinkedDimensionWithOutlineCalculations = "LinkedDimensionWithOutlineCalculations";

		public const string ReferencedMeasureGroupDimensionNotMaterialized = "ReferencedMeasureGroupDimensionNotMaterialized";

		public const string IndependentMeasureGroup1 = "IndependentMeasureGroup1";

		public const string IndependentMeasureGroup2 = "IndependentMeasureGroup2";

		public const string PartitionWithPollingQuery = "PartitionWithPollingQuery";

		public const string MeasureGroupsWithTheSameDimensionalityAndGranularity1 = "MeasureGroupsWithTheSameDimensionalityAndGranularity1";

		public const string MeasureGroupsWithTheSameDimensionalityAndGranularity2 = "MeasureGroupsWithTheSameDimensionalityAndGranularity2";

		public const string CubeHasTooManyMeasureGroups1 = "CubeHasTooManyMeasureGroups1";

		public const string CubeHasTooManyMeasureGroups2 = "CubeHasTooManyMeasureGroups2";

		public const string PerspectiveDefaultMeasureNotIncluded1 = "PerspectiveDefaultMeasureNotIncluded1";

		public const string PerspectiveDefaultMeasureNotIncluded2 = "PerspectiveDefaultMeasureNotIncluded2";

		public const string MeasureGroupWithSemiAdditiveMeasuresAndRolapDimensions1 = "MeasureGroupWithSemiAdditiveMeasuresAndRolapDimensions1";

		public const string MeasureGroupWithSemiAdditiveMeasuresAndRolapDimensions2 = "MeasureGroupWithSemiAdditiveMeasuresAndRolapDimensions2";

		public const string DotNetSqlClientProvider = "DotNetSqlClientProvider";

		public const string UnsupportedOledbProvider = "UnsupportedOledbProvider";

		public const string MeasureGroupWithNoPartitions = "MeasureGroupWithNoPartitions";

		public const string PartitionIsRemoteRolap = "PartitionIsRemoteRolap";

		public const string AggregationDesignWithNoEstimatedRows1 = "AggregationDesignWithNoEstimatedRows1";

		public const string AggregationDesignWithNoEstimatedRows2 = "AggregationDesignWithNoEstimatedRows2";

		public const string AggregationsForTimeGranularityWithSemiAdditiveMeasures = "AggregationsForTimeGranularityWithSemiAdditiveMeasures";

		public const string AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures = "AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures";

		public const string AttributeRelationshipNamedDescription = "AttributeRelationshipNamedDescription";

		public const string MeasureExpressionSKUError = "MeasureExpressionSKUError";

		private static ResourceManager resourceManager = new ResourceManager(typeof(ValidationSR).FullName, typeof(ValidationSR).Module.Assembly);

		private static CultureInfo _culture = null;

		public static CultureInfo Culture
		{
			get
			{
				return _culture;
			}
			set
			{
				_culture = value;
			}
		}

		private Keys()
		{
		}

		public static string GetString(string key)
		{
			return resourceManager.GetString(key, _culture);
		}

		public static string GetString(string key, object arg0)
		{
			return string.Format(CultureInfo.CurrentCulture, resourceManager.GetString(key, _culture), arg0);
		}

		public static string GetString(string key, object arg0, object arg1)
		{
			return string.Format(CultureInfo.CurrentCulture, resourceManager.GetString(key, _culture), arg0, arg1);
		}

		public static string GetString(string key, object arg0, object arg1, object arg2)
		{
			return string.Format(CultureInfo.CurrentCulture, resourceManager.GetString(key, _culture), arg0, arg1, arg2);
		}

		public static string GetString(string key, object arg0, object arg1, object arg2, object arg3)
		{
			return string.Format(CultureInfo.CurrentCulture, resourceManager.GetString(key, _culture), arg0, arg1, arg2, arg3);
		}
	}

	public static CultureInfo Culture
	{
		get
		{
			return Keys.Culture;
		}
		set
		{
			Keys.Culture = value;
		}
	}

	public static string RuleCategory_Database => Keys.GetString("RuleCategory_Database");

	public static string RuleCategory_DataSource => Keys.GetString("RuleCategory_DataSource");

	public static string RuleCategory_Dimension => Keys.GetString("RuleCategory_Dimension");

	public static string RuleCategory_Cube => Keys.GetString("RuleCategory_Cube");

	public static string RuleCategory_PartitionAndAggregation => Keys.GetString("RuleCategory_PartitionAndAggregation");

	public static string DataSourceView_DataSourceNotSpecified => Keys.GetString("DataSourceView_DataSourceNotSpecified");

	public static string Action_TargetNotDefined => Keys.GetString("Action_TargetNotDefined");

	public static string Action_ExpressionNotDefined => Keys.GetString("Action_ExpressionNotDefined");

	public static string Cube_NoDimensionsDefined => Keys.GetString("Cube_NoDimensionsDefined");

	public static string Cube_NoDefaultMdxScriptDefined => Keys.GetString("Cube_NoDefaultMdxScriptDefined");

	public static string Cube_PerspectiveNotAllow => Keys.GetString("Cube_PerspectiveNotAllow");

	public static string DatabasePermission_WriteCannotBeAllowed => Keys.GetString("DatabasePermission_WriteCannotBeAllowed");

	public static string Database_AssemblyNotAllowed => Keys.GetString("Database_AssemblyNotAllowed");

	public static string Server_AssemblyNotAllowed => Keys.GetString("Server_AssemblyNotAllowed");

	public static string Server_BackupNotAllowed => Keys.GetString("Server_BackupNotAllowed");

	public static string Server_RestoreNotAllowed => Keys.GetString("Server_RestoreNotAllowed");

	public static string Dimension_NoHierarchiesDefined => Keys.GetString("Dimension_NoHierarchiesDefined");

	public static string Dimension_NoAttributesDefined => Keys.GetString("Dimension_NoAttributesDefined");

	public static string Dimension_NoKeyAttributeDefined => Keys.GetString("Dimension_NoKeyAttributeDefined");

	public static string Dimension_AttributesFormLoops => Keys.GetString("Dimension_AttributesFormLoops");

	public static string Dimension_WritebackRequiresDataSourceViewBinding => Keys.GetString("Dimension_WritebackRequiresDataSourceViewBinding");

	public static string Dimension_WritebackOnlyPossibleForStarSchemas => Keys.GetString("Dimension_WritebackOnlyPossibleForStarSchemas");

	public static string Dimension_DM_ParentUniqueNameAttributeIsNotParent => Keys.GetString("Dimension_DM_ParentUniqueNameAttributeIsNotParent");

	public static string Dimension_DM_NodeUniqueNameAttributeIsNotKey => Keys.GetString("Dimension_DM_NodeUniqueNameAttributeIsNotKey");

	public static string Dimension_DM_AttributeIsNotRelatedWithTheKey => Keys.GetString("Dimension_DM_AttributeIsNotRelatedWithTheKey");

	public static string Dimension_LinkedMeasureNotAllow => Keys.GetString("Dimension_LinkedMeasureNotAllow");

	public static string Dimension_WritebackNotAllow => Keys.GetString("Dimension_WritebackNotAllow");

	public static string Attribute_KeyColumns_Empty => Keys.GetString("Attribute_KeyColumns_Empty");

	public static string Attribute_ParentAttributeMustBeRelatedToTheKeyAttribute => Keys.GetString("Attribute_ParentAttributeMustBeRelatedToTheKeyAttribute");

	public static string Attribute_ParentAttributeCannotHaveAttributeRelationships => Keys.GetString("Attribute_ParentAttributeCannotHaveAttributeRelationships");

	public static string Attribute_KeyRequiresAttributeHierarchyEnabled => Keys.GetString("Attribute_KeyRequiresAttributeHierarchyEnabled");

	public static string Attribute_AttributeRelationshipsRequireAttributeHierarchyEnabled => Keys.GetString("Attribute_AttributeRelationshipsRequireAttributeHierarchyEnabled");

	public static string Attribute_OrderByAttribute_IsSelf => Keys.GetString("Attribute_OrderByAttribute_IsSelf");

	public static string Attribute_Type_ShouldBeDaysForTheKeyOfATimeDimension => Keys.GetString("Attribute_Type_ShouldBeDaysForTheKeyOfATimeDimension");

	public static string Attribute_DiscretizationMethod_ShouldBeNoneForWriteEnabledDimensions => Keys.GetString("Attribute_DiscretizationMethod_ShouldBeNoneForWriteEnabledDimensions");

	public static string Attribute_BrowsableRelatedAttributesRequireIsAggregatable => Keys.GetString("Attribute_BrowsableRelatedAttributesRequireIsAggregatable");

	public static string AttributeRelationship_CreatesLoops => Keys.GetString("AttributeRelationship_CreatesLoops");

	public static string Hierarchy_NoLevelsDefined => Keys.GetString("Hierarchy_NoLevelsDefined");

	public static string Hierarchy_LevelBasedOnAttributeMarkedAsParentMustNotBeInHierarchy => Keys.GetString("Hierarchy_LevelBasedOnAttributeMarkedAsParentMustNotBeInHierarchy");

	public static string Hierarchy_NoneAggregatableLevelCantHaveLevelsAboveIt => Keys.GetString("Hierarchy_NoneAggregatableLevelCantHaveLevelsAboveIt");

	public static string Level_SourceAttributeIsUnknown => Keys.GetString("Level_SourceAttributeIsUnknown");

	public static string Level_SourceAttributeOfParentChildLevelIsNotTheKeyAttribute => Keys.GetString("Level_SourceAttributeOfParentChildLevelIsNotTheKeyAttribute");

	public static string Level_SourceAttributeDoesntHaveAttributeHierarchyEnabled => Keys.GetString("Level_SourceAttributeDoesntHaveAttributeHierarchyEnabled");

	public static string Level_ParentAttributeDoesntHaveAttributeHierarchyEnabled => Keys.GetString("Level_ParentAttributeDoesntHaveAttributeHierarchyEnabled");

	public static string DimensionPermission_WriteAccessRequiresRead => Keys.GetString("DimensionPermission_WriteAccessRequiresRead");

	public static string DimensionPermission_WriteAccessRequiresNoAllowedOrDeniedSets => Keys.GetString("DimensionPermission_WriteAccessRequiresNoAllowedOrDeniedSets");

	public static string DimensionPermission_AccessNoneRequiresAllAttributesAggregatable => Keys.GetString("DimensionPermission_AccessNoneRequiresAllAttributesAggregatable");

	public static string MiningStructure_KeyTimeNotDefined => Keys.GetString("MiningStructure_KeyTimeNotDefined");

	public static string MiningStructure_KeyTimeNotAllowed => Keys.GetString("MiningStructure_KeyTimeNotAllowed");

	public static string MiningStructure_MultipleKeyTimeNotAllowed => Keys.GetString("MiningStructure_MultipleKeyTimeNotAllowed");

	public static string MiningModel_KeyColumnNotDefined => Keys.GetString("MiningModel_KeyColumnNotDefined");

	public static string MiningModel_PredictColumnNotDefined => Keys.GetString("MiningModel_PredictColumnNotDefined");

	public static string MiningModelColumn_NoNestedColumnShouldBeDefinedBecauseSourceIsScalar => Keys.GetString("MiningModelColumn_NoNestedColumnShouldBeDefinedBecauseSourceIsScalar");

	public static string MiningModelColumn_Columns_KeyNotDefined => Keys.GetString("MiningModelColumn_Columns_KeyNotDefined");

	public static string MiningModelColumn_NoFilterShouldBeDefinedBecauseSourceIsScalar => Keys.GetString("MiningModelColumn_NoFilterShouldBeDefinedBecauseSourceIsScalar");

	public static string MiningStructureColumn_SourceCubeNeedsToBeTheSameAsForTheMiningStructure => Keys.GetString("MiningStructureColumn_SourceCubeNeedsToBeTheSameAsForTheMiningStructure");

	public static string MiningStructureColumn_Columns_KeyNotTextType => Keys.GetString("MiningStructureColumn_Columns_KeyNotTextType");

	public static string MiningStructureColumns_KeyColumnNotDefined => Keys.GetString("MiningStructureColumns_KeyColumnNotDefined");

	public static string Kpi_Value_Missing => Keys.GetString("Kpi_Value_Missing");

	public static string MeasureGroup_NoMeasuresDefined => Keys.GetString("MeasureGroup_NoMeasuresDefined");

	public static string MeasureGroup_SemiadditiveMeasureRequiresTimeDimension => Keys.GetString("MeasureGroup_SemiadditiveMeasureRequiresTimeDimension");

	public static string MeasureGroup_SourceMeasureGroupIsInTheSameCube => Keys.GetString("MeasureGroup_SourceMeasureGroupIsInTheSameCube");

	public static string MeasureGroup_SourceIsSelf => Keys.GetString("MeasureGroup_SourceIsSelf");

	public static string MeasureGroup_DegenerateDimensionsAreBasedOnDifferentDimensions => Keys.GetString("MeasureGroup_DegenerateDimensionsAreBasedOnDifferentDimensions");

	public static string MeasureGroup_AtMostTwoNonWritebackPartition => Keys.GetString("MeasureGroup_AtMostTwoNonWritebackPartition");

	public static string MeasureGroup_LinkingToAnotherDatabaseNotAllowed => Keys.GetString("MeasureGroup_LinkingToAnotherDatabaseNotAllowed");

	public static string Measure_DistinctCountRequiresNumericDataType => Keys.GetString("Measure_DistinctCountRequiresNumericDataType");

	public static string Measure_ByAccountRequiresAccountDimensionAndAttribute => Keys.GetString("Measure_ByAccountRequiresAccountDimensionAndAttribute");

	public static string RegularMeasureGroupDimension_GranularityNotDefined => Keys.GetString("RegularMeasureGroupDimension_GranularityNotDefined");

	public static string RegularMeasureGroupDimension_MultipleGranularitiesDefined => Keys.GetString("RegularMeasureGroupDimension_MultipleGranularitiesDefined");

	public static string Partition_RemotePartitionNotAllowed => Keys.GetString("Partition_RemotePartitionNotAllowed");

	public static string ReferenceMeasureGroupDimension_MaterializedCannotHaveIntermediateTimeDimension => Keys.GetString("ReferenceMeasureGroupDimension_MaterializedCannotHaveIntermediateTimeDimension");

	public static string DataMiningMeasureGroupDimension_CaseCubeDimensionIsInvalid => Keys.GetString("DataMiningMeasureGroupDimension_CaseCubeDimensionIsInvalid");

	public static string DataMiningMeasureGroupDimension_CaseDimensionsShouldMatch => Keys.GetString("DataMiningMeasureGroupDimension_CaseDimensionsShouldMatch");

	public static string MeasureGroupAttribute_AParentAttributeCannotBeGranularity => Keys.GetString("MeasureGroupAttribute_AParentAttributeCannotBeGranularity");

	public static string MeasureGroupAttribute_GranularityRequiresAttributeHierarchyEnabled => Keys.GetString("MeasureGroupAttribute_GranularityRequiresAttributeHierarchyEnabled");

	public static string Perspective_NoDimensionsDefined => Keys.GetString("Perspective_NoDimensionsDefined");

	public static string MdxScript_ThereAreOtherDefaultMdxScriptsInTheCube => Keys.GetString("MdxScript_ThereAreOtherDefaultMdxScriptsInTheCube");

	public static string MdxScript_AnnotationsNotallowedOnCommand => Keys.GetString("MdxScript_AnnotationsNotallowedOnCommand");

	public static string SourceIsMissing => Keys.GetString("SourceIsMissing");

	public static string DataSourceIsUnknown => Keys.GetString("DataSourceIsUnknown");

	public static string NameIsMissing => Keys.GetString("NameIsMissing");

	public static string IDIsMissing => Keys.GetString("IDIsMissing");

	public static string ParentIsMissing => Keys.GetString("ParentIsMissing");

	public static string NameColumnShouldBeDefinedIfMoreThanOneKeyColumnIsDefined => Keys.GetString("NameColumnShouldBeDefinedIfMoreThanOneKeyColumnIsDefined");

	public static string ParentServerIsMissing => Keys.GetString("ParentServerIsMissing");

	public static string Translation_NotAllow => Keys.GetString("Translation_NotAllow");

	public static string ProactiveCaching_CanNotEnable => Keys.GetString("ProactiveCaching_CanNotEnable");

	public static string AggregationDesign_NotUsedByAnyPartition1 => Keys.GetString("AggregationDesign_NotUsedByAnyPartition1");

	public static string AggregationDesign_NotUsedByAnyPartition2 => Keys.GetString("AggregationDesign_NotUsedByAnyPartition2");

	public static string MeasureGroup_HasTooManyAggregationDesigns => Keys.GetString("MeasureGroup_HasTooManyAggregationDesigns");

	public static string IntermediateGranularityNotAggregated1 => Keys.GetString("IntermediateGranularityNotAggregated1");

	public static string CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup1 => Keys.GetString("CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup1");

	public static string CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup2 => Keys.GetString("CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup2");

	public static string AggregationHasRelatedAttributes1 => Keys.GetString("AggregationHasRelatedAttributes1");

	public static string Partition_RolapWithNoSlice => Keys.GetString("Partition_RolapWithNoSlice");

	public static string Dimension_IsNotParentChildAndHasNoHierarchy => Keys.GetString("Dimension_IsNotParentChildAndHasNoHierarchy");

	public static string Hierarchy_IsUnNatural1 => Keys.GetString("Hierarchy_IsUnNatural1");

	public static string Hierarchy_IsUnNatural2 => Keys.GetString("Hierarchy_IsUnNatural2");

	public static string DimensionIgnoresDuplicateKeys => Keys.GetString("DimensionIgnoresDuplicateKeys");

	public static string DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy => Keys.GetString("DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy");

	public static string Dimension_HasMultipleNonAggregatableAttributes1 => Keys.GetString("Dimension_HasMultipleNonAggregatableAttributes1");

	public static string AggregationBelowGranularity1 => Keys.GetString("AggregationBelowGranularity1");

	public static string DimensionAttribute_IsNonAggregatableInParentChild => Keys.GetString("DimensionAttribute_IsNonAggregatableInParentChild");

	public static string NonAggregatableAttributeNeedsDefaultMember => Keys.GetString("NonAggregatableAttributeNeedsDefaultMember");

	public static string Dimension_KeyAttributeOfParentChildShouldHaveHierarchyNotVisible => Keys.GetString("Dimension_KeyAttributeOfParentChildShouldHaveHierarchyNotVisible");

	public static string Dimension_HasUnknownMemberSetToHidden => Keys.GetString("Dimension_HasUnknownMemberSetToHidden");

	public static string Dimension_RolapWithUnaryOperatorsOrCustomRollups => Keys.GetString("Dimension_RolapWithUnaryOperatorsOrCustomRollups");

	public static string AttributeTypeAccountOrTimeNeedsMatchingDimension1 => Keys.GetString("AttributeTypeAccountOrTimeNeedsMatchingDimension1");

	public static string AttributeTypeNeedsMatchingDimension1 => Keys.GetString("AttributeTypeNeedsMatchingDimension1");

	public static string DimensionTypeAccountOrTimeNeedsMatchingAttribute1 => Keys.GetString("DimensionTypeAccountOrTimeNeedsMatchingAttribute1");

	public static string DimensionTypeNeedsMatchingAttribute1 => Keys.GetString("DimensionTypeNeedsMatchingAttribute1");

	public static string AttributesTypesDontMatch1 => Keys.GetString("AttributesTypesDontMatch1");

	public static string AttributesTypesDontMatch2 => Keys.GetString("AttributesTypesDontMatch2");

	public static string LevelHasFewerMembersThanUpperLevel => Keys.GetString("LevelHasFewerMembersThanUpperLevel");

	public static string DimensionAndRelationshipTypes => Keys.GetString("DimensionAndRelationshipTypes");

	public static string RedundantRelationship1 => Keys.GetString("RedundantRelationship1");

	public static string RedundantRelationship2 => Keys.GetString("RedundantRelationship2");

	public static string DiamondShapeRelationships1 => Keys.GetString("DiamondShapeRelationships1");

	public static string DiamondShapeRelationships2 => Keys.GetString("DiamondShapeRelationships2");

	public static string AttributeRelationshipName1 => Keys.GetString("AttributeRelationshipName1");

	public static string AttributeRelationshipName2 => Keys.GetString("AttributeRelationshipName2");

	public static string DimensionWithPollingQuery => Keys.GetString("DimensionWithPollingQuery");

	public static string NoTimeDimension1 => Keys.GetString("NoTimeDimension1");

	public static string NoTimeDimension2 => Keys.GetString("NoTimeDimension2");

	public static string DimensionProcessByTable1 => Keys.GetString("DimensionProcessByTable1");

	public static string DimensionProcessByTable2 => Keys.GetString("DimensionProcessByTable2");

	public static string Database_TooManyDimensionsWithSingleAttribute => Keys.GetString("Database_TooManyDimensionsWithSingleAttribute");

	public static string DistinctCountMeasure => Keys.GetString("DistinctCountMeasure");

	public static string ManyToManyHasLargeIntermediate => Keys.GetString("ManyToManyHasLargeIntermediate");

	public static string CubeWithSingleDimension => Keys.GetString("CubeWithSingleDimension");

	public static string LinkedDimensionWithOutlineCalculations => Keys.GetString("LinkedDimensionWithOutlineCalculations");

	public static string ReferencedMeasureGroupDimensionNotMaterialized => Keys.GetString("ReferencedMeasureGroupDimensionNotMaterialized");

	public static string IndependentMeasureGroup1 => Keys.GetString("IndependentMeasureGroup1");

	public static string IndependentMeasureGroup2 => Keys.GetString("IndependentMeasureGroup2");

	public static string PartitionWithPollingQuery => Keys.GetString("PartitionWithPollingQuery");

	public static string MeasureGroupsWithTheSameDimensionalityAndGranularity1 => Keys.GetString("MeasureGroupsWithTheSameDimensionalityAndGranularity1");

	public static string CubeHasTooManyMeasureGroups1 => Keys.GetString("CubeHasTooManyMeasureGroups1");

	public static string CubeHasTooManyMeasureGroups2 => Keys.GetString("CubeHasTooManyMeasureGroups2");

	public static string PerspectiveDefaultMeasureNotIncluded1 => Keys.GetString("PerspectiveDefaultMeasureNotIncluded1");

	public static string MeasureGroupWithSemiAdditiveMeasuresAndRolapDimensions1 => Keys.GetString("MeasureGroupWithSemiAdditiveMeasuresAndRolapDimensions1");

	public static string DotNetSqlClientProvider => Keys.GetString("DotNetSqlClientProvider");

	public static string UnsupportedOledbProvider => Keys.GetString("UnsupportedOledbProvider");

	public static string MeasureGroupWithNoPartitions => Keys.GetString("MeasureGroupWithNoPartitions");

	public static string PartitionIsRemoteRolap => Keys.GetString("PartitionIsRemoteRolap");

	public static string AggregationDesignWithNoEstimatedRows1 => Keys.GetString("AggregationDesignWithNoEstimatedRows1");

	public static string AggregationDesignWithNoEstimatedRows2 => Keys.GetString("AggregationDesignWithNoEstimatedRows2");

	public static string AggregationsForTimeGranularityWithSemiAdditiveMeasures => Keys.GetString("AggregationsForTimeGranularityWithSemiAdditiveMeasures");

	public static string AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures => Keys.GetString("AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures");

	public static string AttributeRelationshipNamedDescription => Keys.GetString("AttributeRelationshipNamedDescription");

	public static string MeasureExpressionSKUError => Keys.GetString("MeasureExpressionSKUError");

	protected ValidationSR()
	{
	}

	public static string ListStart(string firstElement)
	{
		return Keys.GetString("ListStart", firstElement);
	}

	public static string List(string existingList, string nextElement)
	{
		return Keys.GetString("List", existingList, nextElement);
	}

	public static string Cube_MultipleDefaultMdxScriptsDefined(string list)
	{
		return Keys.GetString("Cube_MultipleDefaultMdxScriptsDefined", list);
	}

	public static string Cube_CubeDimensionsWithExcludeDimensionNameAndDuplicateHierarchies(string cubeDimensionName1, string cubeDimensionName2)
	{
		return Keys.GetString("Cube_CubeDimensionsWithExcludeDimensionNameAndDuplicateHierarchies", cubeDimensionName1, cubeDimensionName2);
	}

	public static string Dimension_DependsOnDimensionIsUnknown(string dependsOnDimensionID)
	{
		return Keys.GetString("Dimension_DependsOnDimensionIsUnknown", dependsOnDimensionID);
	}

	public static string Dimension_MultipleKeysDefined(string keyAttributesList)
	{
		return Keys.GetString("Dimension_MultipleKeysDefined", keyAttributesList);
	}

	public static string Dimension_MultipleParentsDefined(string parentAttributesList)
	{
		return Keys.GetString("Dimension_MultipleParentsDefined", parentAttributesList);
	}

	public static string Dimension_DM_DataMiningDimensionRequiresAnAttributeWithID(string id)
	{
		return Keys.GetString("Dimension_DM_DataMiningDimensionRequiresAnAttributeWithID", id);
	}

	public static string Attribute_KeyColumn_InvalidSourceType(int keyColumnIndex, string sourceType)
	{
		return Keys.GetString("Attribute_KeyColumn_InvalidSourceType", keyColumnIndex, sourceType);
	}

	public static string Attribute_KeyColumn_InvalidTable(int keyColumnIndex, string tableName, string dataSourceName)
	{
		return Keys.GetString("Attribute_KeyColumn_InvalidTable", keyColumnIndex, tableName, dataSourceName);
	}

	public static string Attribute_KeyColumn_InvalidColumn(int keyColumnIndex, string tableName, string columnName, string dataSourceName)
	{
		return Keys.GetString("Attribute_KeyColumn_InvalidColumn", keyColumnIndex, tableName, columnName, dataSourceName);
	}

	public static string Attribute_NameColumn_InvalidSourceType(string sourceType)
	{
		return Keys.GetString("Attribute_NameColumn_InvalidSourceType", sourceType);
	}

	public static string Attribute_NameColumn_InvalidTable(string tableName, string dataSourceName)
	{
		return Keys.GetString("Attribute_NameColumn_InvalidTable", tableName, dataSourceName);
	}

	public static string Attribute_NameColumn_InvalidColumn(string tableName, string columnName, string dataSourceName)
	{
		return Keys.GetString("Attribute_NameColumn_InvalidColumn", tableName, columnName, dataSourceName);
	}

	public static string Attribute_NotRelatedToTheKeyAttribute(string keyAttributeName)
	{
		return Keys.GetString("Attribute_NotRelatedToTheKeyAttribute", keyAttributeName);
	}

	public static string Attribute_AttributeRelationshipIsUnknown(string attributeID)
	{
		return Keys.GetString("Attribute_AttributeRelationshipIsUnknown", attributeID);
	}

	public static string Attribute_KeyColumnsOfParentAttributeDoNotCorrespondToOnesOfKeyAttribute(string parentAttributeName, string keyAttributeName)
	{
		return Keys.GetString("Attribute_KeyColumnsOfParentAttributeDoNotCorrespondToOnesOfKeyAttribute", parentAttributeName, keyAttributeName);
	}

	public static string Attribute_OrderByAttribute_IsUnknown(string orderByAttributeID)
	{
		return Keys.GetString("Attribute_OrderByAttribute_IsUnknown", orderByAttributeID);
	}

	public static string Attribute_OrderByAttribute_IsNotRelated(string orderByAttributeName)
	{
		return Keys.GetString("Attribute_OrderByAttribute_IsNotRelated", orderByAttributeName);
	}

	public static string Attribute_OrderBy_IsSetWithoutOrderByAttributeID(string orderByValue)
	{
		return Keys.GetString("Attribute_OrderBy_IsSetWithoutOrderByAttributeID", orderByValue);
	}

	public static string AttributeRelationship_RelationshipTypeCannotBeNoneForTheKey(string relationshipName)
	{
		return Keys.GetString("AttributeRelationship_RelationshipTypeCannotBeNoneForTheKey", relationshipName);
	}

	public static string Hierarchy_ManyLevelsReuseTheSameAttribute(string levelList, string attributeName)
	{
		return Keys.GetString("Hierarchy_ManyLevelsReuseTheSameAttribute", levelList, attributeName);
	}

	public static string MiningStructure_KeyTimeInNestedTableNotDefined(string columnName)
	{
		return Keys.GetString("MiningStructure_KeyTimeInNestedTableNotDefined", columnName);
	}

	public static string MiningStructure_MultipleKeyNotAllowedInNestedTable(string columnName)
	{
		return Keys.GetString("MiningStructure_MultipleKeyNotAllowedInNestedTable", columnName);
	}

	public static string MiningStructure_ContentTypeNotSupportedMessage(string columnName, string contentType)
	{
		return Keys.GetString("MiningStructure_ContentTypeNotSupportedMessage", columnName, contentType);
	}

	public static string MiningStructure_NestedTableForeignKeyNotCaseKey(string tableName, string columnName)
	{
		return Keys.GetString("MiningStructure_NestedTableForeignKeyNotCaseKey", tableName, columnName);
	}

	public static string MiningModel_ForeignKeyPresentMessage(string columnName, string tableName)
	{
		return Keys.GetString("MiningModel_ForeignKeyPresentMessage", columnName, tableName);
	}

	public static string MiningModel_PluginAlgorithmNotAllowed(string algorithm)
	{
		return Keys.GetString("MiningModel_PluginAlgorithmNotAllowed", algorithm);
	}

	public static string MiningModelColumn_UnexpectedType(string typeName, string expectedTypeName)
	{
		return Keys.GetString("MiningModelColumn_UnexpectedType", typeName, expectedTypeName);
	}

	public static string MiningStructureColumn_AttributeHierarchyNotEnabled(string attributeName)
	{
		return Keys.GetString("MiningStructureColumn_AttributeHierarchyNotEnabled", attributeName);
	}

	public static string MiningStructureColumn_PropertyShouldNotBeDefinedInRelationalMiningStructure(string propertyName)
	{
		return Keys.GetString("MiningStructureColumn_PropertyShouldNotBeDefinedInRelationalMiningStructure", propertyName);
	}

	public static string MiningStructureColumn_PropertyShouldNotBeDefinedInOlapMiningStructure(string propertyName)
	{
		return Keys.GetString("MiningStructureColumn_PropertyShouldNotBeDefinedInOlapMiningStructure", propertyName);
	}

	public static string MiningStructureColumn_NoPathFromKeyColumnsTableToNameColumnTable(string keyColumnsTable, string nameColumnTable)
	{
		return Keys.GetString("MiningStructureColumn_NoPathFromKeyColumnsTableToNameColumnTable", keyColumnsTable, nameColumnTable);
	}

	public static string MiningStructureColumn_MultiPathsFromKeyColumnsTableToNameColumnTable(string keyColumnsTable, string nameColumnTable)
	{
		return Keys.GetString("MiningStructureColumn_MultiPathsFromKeyColumnsTableToNameColumnTable", keyColumnsTable, nameColumnTable);
	}

	public static string MiningStructureColumn_ForeignKeyColumns_Count(string keyColumnName, int foreignKeysCount, int keysCount)
	{
		return Keys.GetString("MiningStructureColumn_ForeignKeyColumns_Count", keyColumnName, foreignKeysCount, keysCount);
	}

	public static string MiningStructureColumn_ForeignKeyColumns_DataType(string keyColumnName, int foreignKeyIndex, string foreignKeyType, string keyType)
	{
		return Keys.GetString("MiningStructureColumn_ForeignKeyColumns_DataType", keyColumnName, foreignKeyIndex, foreignKeyType, keyType);
	}

	public static string MiningStructureColumn_UnexpectedType(string typeName, string expectedTypeName)
	{
		return Keys.GetString("MiningStructureColumn_UnexpectedType", typeName, expectedTypeName);
	}

	public static string MiningStructureColumn_IncompatibleContentType(string content)
	{
		return Keys.GetString("MiningStructureColumn_IncompatibleContentType", content);
	}

	public static string MiningStructureColumn_KeyColumnIsBasedOnGuidDataColumn(string table, string column)
	{
		return Keys.GetString("MiningStructureColumn_KeyColumnIsBasedOnGuidDataColumn", table, column);
	}

	public static string TableMiningStructureColumn_ForeignKeyColumns_NoPathToCaseTable(string foreignKeyColumnsTableName, string caseTableName)
	{
		return Keys.GetString("TableMiningStructureColumn_ForeignKeyColumns_NoPathToCaseTable", foreignKeyColumnsTableName, caseTableName);
	}

	public static string TableMiningStructureColumn_ForeignKeyColumns_MultiPathsToCaseTable(string foreignKeyColumnsTableName, string caseTableName)
	{
		return Keys.GetString("TableMiningStructureColumn_ForeignKeyColumns_MultiPathsToCaseTable", foreignKeyColumnsTableName, caseTableName);
	}

	public static string TableMiningStructureColumn_ForeignKeyColumns_NoPathFromTheNestedKey(string foreignKeyColumnsTableName, string keyTableName)
	{
		return Keys.GetString("TableMiningStructureColumn_ForeignKeyColumns_NoPathFromTheNestedKey", foreignKeyColumnsTableName, keyTableName);
	}

	public static string TableMiningStructureColumn_ForeignKeyColumns_MultiPathsFromTheNestedKey(string foreignKeyColumnsTableName, string keyTableName)
	{
		return Keys.GetString("TableMiningStructureColumn_ForeignKeyColumns_MultiPathsFromTheNestedKey", foreignKeyColumnsTableName, keyTableName);
	}

	public static string MiningStructureColumns_MultipleKeyColumnsDefined(string localizedKeyColumnNameList)
	{
		return Keys.GetString("MiningStructureColumns_MultipleKeyColumnsDefined", localizedKeyColumnNameList);
	}

	public static string MiningStructureColumns_NoPathFromKeyToColumn(string caseTableName, string lookupTableName, string columnName)
	{
		return Keys.GetString("MiningStructureColumns_NoPathFromKeyToColumn", caseTableName, lookupTableName, columnName);
	}

	public static string MiningStructureColumns_MultiPathsFromKeyToColumn(string caseTableName, string lookupTableName, string columnName)
	{
		return Keys.GetString("MiningStructureColumns_MultiPathsFromKeyToColumn", caseTableName, lookupTableName, columnName);
	}

	public static string Kpi_AssociatedMeasureGroupIsUnknown(string measureGroupID)
	{
		return Keys.GetString("Kpi_AssociatedMeasureGroupIsUnknown", measureGroupID);
	}

	public static string MeasureGroup_NoDimensionsDefined(string measureGroupName)
	{
		return Keys.GetString("MeasureGroup_NoDimensionsDefined", measureGroupName);
	}

	public static string MeasureGroup_PartitionsWithSameSourceTableAndFilter(string list)
	{
		return Keys.GetString("MeasureGroup_PartitionsWithSameSourceTableAndFilter", list);
	}

	public static string MeasureGroup_CubeDimensionIsNotIncludedAsDegenerate(string cubeDimensionName, string measureGroupName)
	{
		return Keys.GetString("MeasureGroup_CubeDimensionIsNotIncludedAsDegenerate", cubeDimensionName, measureGroupName);
	}

	public static string MeasureGroup_ContainsRelationshipsParticipatingInLoops(string measureGroupName)
	{
		return Keys.GetString("MeasureGroup_ContainsRelationshipsParticipatingInLoops", measureGroupName);
	}

	public static string MeasureGroup_WriteEnabledWithNonSumOrUnsignedMeasures(string partitionsList, string measuresList)
	{
		return Keys.GetString("MeasureGroup_WriteEnabledWithNonSumOrUnsignedMeasures", partitionsList, measuresList);
	}

	public static string Measure_Source_ValueNotSupportedForNullProcessing(string enumValueName, string nullProcessingPropertyName)
	{
		return Keys.GetString("Measure_Source_ValueNotSupportedForNullProcessing", enumValueName, nullProcessingPropertyName);
	}

	public static string Measure_AggregateFunctionNotAllow(string function)
	{
		return Keys.GetString("Measure_AggregateFunctionNotAllow", function);
	}

	public static string ManyToManyMeasureGroupDimension_MeasureGroupIsSameAsParent(string measureGroupName)
	{
		return Keys.GetString("ManyToManyMeasureGroupDimension_MeasureGroupIsSameAsParent", measureGroupName);
	}

	public static string ManyToManyMeasureGroupDimension_MeasureGroupShouldContainTheCubeDimension(string cubeDimensionName, string measureGroupName)
	{
		return Keys.GetString("ManyToManyMeasureGroupDimension_MeasureGroupShouldContainTheCubeDimension", cubeDimensionName, measureGroupName);
	}

	public static string ReferenceMeasureGroupDimension_IntermediateCubeDimensionIsUnknown(string intermediateCubeDimensionID)
	{
		return Keys.GetString("ReferenceMeasureGroupDimension_IntermediateCubeDimensionIsUnknown", intermediateCubeDimensionID);
	}

	public static string ReferenceMeasureGroupDimension_IntermediateCubeDimensionShouldBeIncludedInMeasureGroup(string cubeDimensionName, string measureGroupName)
	{
		return Keys.GetString("ReferenceMeasureGroupDimension_IntermediateCubeDimensionShouldBeIncludedInMeasureGroup", cubeDimensionName, measureGroupName);
	}

	public static string ReferenceMeasureGroupDimension_ChainingRequiresMaterialization(string intermediateCubeDimensionName)
	{
		return Keys.GetString("ReferenceMeasureGroupDimension_ChainingRequiresMaterialization", intermediateCubeDimensionName);
	}

	public static string ReferenceMeasureGroupDimension_IntermediateReferenceDimensionIsNotMaterialized(string intermediateCubeDimensionName, string measureGroupName)
	{
		return Keys.GetString("ReferenceMeasureGroupDimension_IntermediateReferenceDimensionIsNotMaterialized", intermediateCubeDimensionName, measureGroupName);
	}

	public static string ReferenceMeasureGroupDimension_IntermediateDimensionIsReferenced(string cubeDimensionName, string measureGroupName)
	{
		return Keys.GetString("ReferenceMeasureGroupDimension_IntermediateDimensionIsReferenced", cubeDimensionName, measureGroupName);
	}

	public static string ReferenceMeasureGroupDimension_IntermediateGranularityAttributeIsUnknown(string intermediateGranularityAttributeID)
	{
		return Keys.GetString("ReferenceMeasureGroupDimension_IntermediateGranularityAttributeIsUnknown", intermediateGranularityAttributeID);
	}

	public static string ReferenceMeasureGroupDimension_IntermediateGranularityAttribute_AttributeHierarchyShouldBeEnabled(string attributeName)
	{
		return Keys.GetString("ReferenceMeasureGroupDimension_IntermediateGranularityAttribute_AttributeHierarchyShouldBeEnabled", attributeName);
	}

	public static string ReferenceMeasureGroupDimension_GranularityAttributeIsUnknown(string granularityAttributeID)
	{
		return Keys.GetString("ReferenceMeasureGroupDimension_GranularityAttributeIsUnknown", granularityAttributeID);
	}

	public static string ReferenceMeasureGroupDimension_GranularityAttribute_AttributeHierarchyShouldBeEnabled(string attributeName)
	{
		return Keys.GetString("ReferenceMeasureGroupDimension_GranularityAttribute_AttributeHierarchyShouldBeEnabled", attributeName);
	}

	public static string ReferenceMeasureGroupDimension_KeyColumnsCountDontMatch(int granularityAttributeKeysCount, int intermediateGranularityAttributeKeysCount)
	{
		return Keys.GetString("ReferenceMeasureGroupDimension_KeyColumnsCountDontMatch", granularityAttributeKeysCount, intermediateGranularityAttributeKeysCount);
	}

	public static string ReferenceMeasureGroupDimension_KeyColumnsDataTypesDontMatch(int keyColumnIndex, string granularityAttributeKeyColumnDataType, string intermediateGranularityAttributeKeyColumnDataType)
	{
		return Keys.GetString("ReferenceMeasureGroupDimension_KeyColumnsDataTypesDontMatch", keyColumnIndex, granularityAttributeKeyColumnDataType, intermediateGranularityAttributeKeyColumnDataType);
	}

	public static string ReferenceMeasureGroupDimension_LoopDetected(string loopDefinition, string measureGroupName)
	{
		return Keys.GetString("ReferenceMeasureGroupDimension_LoopDetected", loopDefinition, measureGroupName);
	}

	public static string DataMiningMeasureGroupDimension_CubeDimensionShouldBeDataMiningDimension(string cubeDimensionName)
	{
		return Keys.GetString("DataMiningMeasureGroupDimension_CubeDimensionShouldBeDataMiningDimension", cubeDimensionName);
	}

	public static string MeasureGroupAttribute_KeyColumnsCountDontMatch(int count, int dimensionAttributeKeysCount)
	{
		return Keys.GetString("MeasureGroupAttribute_KeyColumnsCountDontMatch", count, dimensionAttributeKeysCount);
	}

	public static string MeasureGroupAttribute_KeyColumnDataTypeDoesnMatch(int keyColumnIndex, string keyColumnDataType, string attributeKeyColumnDataType)
	{
		return Keys.GetString("MeasureGroupAttribute_KeyColumnDataTypeDoesnMatch", keyColumnIndex, keyColumnDataType, attributeKeyColumnDataType);
	}

	public static string MdxScript_CommandHasNoText(int commandIndex)
	{
		return Keys.GetString("MdxScript_CommandHasNoText", commandIndex);
	}

	public static string SourceTableIsUnknown(string table, string dsvName)
	{
		return Keys.GetString("SourceTableIsUnknown", table, dsvName);
	}

	public static string SourceColumnIsUnknown(string table, string column, string dsvName)
	{
		return Keys.GetString("SourceColumnIsUnknown", table, column, dsvName);
	}

	public static string BindingProperty_CannotCheckReference(string propertyName, string typeName, string missingParentTypeName)
	{
		return Keys.GetString("BindingProperty_CannotCheckReference", propertyName, typeName, missingParentTypeName);
	}

	public static string BindingProperty_InvalidType(string propertyName, string typeName, string allowedTypesList)
	{
		return Keys.GetString("BindingProperty_InvalidType", propertyName, typeName, allowedTypesList);
	}

	public static string BindingProperty_UnspecifiedReference(string propertyName, string referenceTypeName)
	{
		return Keys.GetString("BindingProperty_UnspecifiedReference", propertyName, referenceTypeName);
	}

	public static string BindingProperty_UnknownReference(string propertyName, string referenceTypeName, string id)
	{
		return Keys.GetString("BindingProperty_UnknownReference", propertyName, referenceTypeName, id);
	}

	public static string DataItems_DataType_IsInvalid(string propertyName, int index, string oleDbTypeEnumName)
	{
		return Keys.GetString("DataItems_DataType_IsInvalid", propertyName, index, oleDbTypeEnumName);
	}

	public static string DataItem_DataType_IsInvalid(string propertyName, string oleDbTypeEnumName)
	{
		return Keys.GetString("DataItem_DataType_IsInvalid", propertyName, oleDbTypeEnumName);
	}

	public static string DataItem_DataType_IsUnexpected(string propertyName, string actualDataType, string expectedDataType)
	{
		return Keys.GetString("DataItem_DataType_IsUnexpected", propertyName, actualDataType, expectedDataType);
	}

	public static string DataItems_Source_NotSpecified(string propertyName, int index)
	{
		return Keys.GetString("DataItems_Source_NotSpecified", propertyName, index);
	}

	public static string DataItem_Source_NotSpecified(string propertyName)
	{
		return Keys.GetString("DataItem_Source_NotSpecified", propertyName);
	}

	public static string DataItems_Source_InvalidType(string propertyName, int index, string actualType, string allowedTypesList)
	{
		return Keys.GetString("DataItems_Source_InvalidType", propertyName, index, actualType, allowedTypesList);
	}

	public static string DataItem_Source_InvalidType(string propertyName, string actualType, string allowedTypesList)
	{
		return Keys.GetString("DataItem_Source_InvalidType", propertyName, actualType, allowedTypesList);
	}

	public static string DataItems_Source_UndefinedTable(string propertyName, int index)
	{
		return Keys.GetString("DataItems_Source_UndefinedTable", propertyName, index);
	}

	public static string DataItem_Source_UndefinedTable(string propertyName)
	{
		return Keys.GetString("DataItem_Source_UndefinedTable", propertyName);
	}

	public static string DataItems_Source_InvalidTable(string propertyName, int index, string table)
	{
		return Keys.GetString("DataItems_Source_InvalidTable", propertyName, index, table);
	}

	public static string DataItem_Source_InvalidTable(string propertyName, string table)
	{
		return Keys.GetString("DataItem_Source_InvalidTable", propertyName, table);
	}

	public static string DataItems_Source_UndefinedColumn(string propertyName, int index)
	{
		return Keys.GetString("DataItems_Source_UndefinedColumn", propertyName, index);
	}

	public static string DataItem_Source_UndefinedColumn(string propertyName)
	{
		return Keys.GetString("DataItem_Source_UndefinedColumn", propertyName);
	}

	public static string DataItems_Source_InvalidColumn(string propertyName, int index, string table, string column)
	{
		return Keys.GetString("DataItems_Source_InvalidColumn", propertyName, index, table, column);
	}

	public static string DataItem_Source_InvalidColumn(string propertyName, string table, string column)
	{
		return Keys.GetString("DataItem_Source_InvalidColumn", propertyName, table, column);
	}

	public static string DataItems_AllNeedToBeInTheSameTable(string propertyName)
	{
		return Keys.GetString("DataItems_AllNeedToBeInTheSameTable", propertyName);
	}

	public static string DataItem_NullProcessing_UnknownMember(string propertyName)
	{
		return Keys.GetString("DataItem_NullProcessing_UnknownMember", propertyName);
	}

	public static string DataItem_NullProcessing_UnknownMemberForKey(string propertyName, int index)
	{
		return Keys.GetString("DataItem_NullProcessing_UnknownMemberForKey", propertyName, index);
	}

	public static string ParentOfParticularTypeIsMissing(string parentTypeNameLocalized)
	{
		return Keys.GetString("ParentOfParticularTypeIsMissing", parentTypeNameLocalized);
	}

	public static string FullErrorText(string path, string errorText)
	{
		return Keys.GetString("FullErrorText", path, errorText);
	}

	public static string PropertiesCannotBeSpecifiedInTheSameTime(string propertyName1, string propertyName2)
	{
		return Keys.GetString("PropertiesCannotBeSpecifiedInTheSameTime", propertyName1, propertyName2);
	}

	public static string ReferenceIsInvalid(string referencedTypeNameLocalized, string id, string propertyName)
	{
		return Keys.GetString("ReferenceIsInvalid", referencedTypeNameLocalized, id, propertyName);
	}

	public static string Partition_IsLargeWithNoAggs1(long rowsThreshold)
	{
		return Keys.GetString("Partition_IsLargeWithNoAggs1", rowsThreshold);
	}

	public static string Partition_IsLargeWithNoAggs2(long rowsThreshold)
	{
		return Keys.GetString("Partition_IsLargeWithNoAggs2", rowsThreshold);
	}

	public static string MeasureGroup_HasLargePartitions(int rowsMillions, int sizeMB)
	{
		return Keys.GetString("MeasureGroup_HasLargePartitions", rowsMillions, sizeMB);
	}

	public static string MeasureGroup_HasPartitionsToConsolidate(int maxSmallPartitions, int rowsMillions, int sizeMB)
	{
		return Keys.GetString("MeasureGroup_HasPartitionsToConsolidate", maxSmallPartitions, rowsMillions, sizeMB);
	}

	public static string IntermediateGranularityNotAggregated2(string cubeDimension, string attribute)
	{
		return Keys.GetString("IntermediateGranularityNotAggregated2", cubeDimension, attribute);
	}

	public static string PartitionWithTooManyAggregations(int threshold)
	{
		return Keys.GetString("PartitionWithTooManyAggregations", threshold);
	}

	public static string AggregationHasRelatedAttributes2(string attribute, string relatedAttribute)
	{
		return Keys.GetString("AggregationHasRelatedAttributes2", attribute, relatedAttribute);
	}

	public static string Dimension_HasMultipleNonAggregatableAttributes2(string attributeList)
	{
		return Keys.GetString("Dimension_HasMultipleNonAggregatableAttributes2", attributeList);
	}

	public static string AggregationBelowGranularity2(string attribute, string granularityAttribute)
	{
		return Keys.GetString("AggregationBelowGranularity2", attribute, granularityAttribute);
	}

	public static string Attribute_LargeAttributeWithNonNumericKey(long threshold)
	{
		return Keys.GetString("Attribute_LargeAttributeWithNonNumericKey", threshold);
	}

	public static string NonKeyLargeAttributeWithVisibleHierarchy(int membersThreshold, int percentThreshold)
	{
		return Keys.GetString("NonKeyLargeAttributeWithVisibleHierarchy", membersThreshold, percentThreshold);
	}

	public static string AttributeTypeAccountOrTimeNeedsMatchingDimension2(string attributeType, string dimensionType)
	{
		return Keys.GetString("AttributeTypeAccountOrTimeNeedsMatchingDimension2", attributeType, dimensionType);
	}

	public static string AttributeTypeNeedsMatchingDimension2(string attributeType, string dimensionType)
	{
		return Keys.GetString("AttributeTypeNeedsMatchingDimension2", attributeType, dimensionType);
	}

	public static string DimensionTypeAccountOrTimeNeedsMatchingAttribute2(string dimensionType)
	{
		return Keys.GetString("DimensionTypeAccountOrTimeNeedsMatchingAttribute2", dimensionType);
	}

	public static string DimensionTypeNeedsMatchingAttribute2(string dimensionType)
	{
		return Keys.GetString("DimensionTypeNeedsMatchingAttribute2", dimensionType);
	}

	public static string TooManyParentChildDimsWithOutlineCalcs(int threshold)
	{
		return Keys.GetString("TooManyParentChildDimsWithOutlineCalcs", threshold);
	}

	public static string ParentChildDimensionWithLargeKey(long keyMembersThreshold)
	{
		return Keys.GetString("ParentChildDimensionWithLargeKey", keyMembersThreshold);
	}

	public static string MeasureGroupsWithTheSameDimensionalityAndGranularity2(string mgName1, string mgName2)
	{
		return Keys.GetString("MeasureGroupsWithTheSameDimensionalityAndGranularity2", mgName1, mgName2);
	}

	public static string PerspectiveDefaultMeasureNotIncluded2(string measureName)
	{
		return Keys.GetString("PerspectiveDefaultMeasureNotIncluded2", measureName);
	}

	public static string MeasureGroupWithSemiAdditiveMeasuresAndRolapDimensions2(string cubeDimensionName)
	{
		return Keys.GetString("MeasureGroupWithSemiAdditiveMeasuresAndRolapDimensions2", cubeDimensionName);
	}
}
