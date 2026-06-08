using System;
using System.Data.OleDb;

namespace Microsoft.AnalysisServices;

internal static class Defaults
{
	public const AggregationFunction Account_AggregationFunction = AggregationFunction.Sum;

	public const bool Action_CaptionIsMdx = false;

	public const ActionTargetType Action_TargetType = ActionTargetType.Cube;

	public const ActionType Action_Type = ActionType.Proprietary;

	public const ActionInvocation Action_Invocation = ActionInvocation.Interactive;

	public const AggregationType AggregationInstance_AggregationType = AggregationType.Table;

	public const string AttributePermission_VisualTotals = "0";

	public const RelationshipType AttributeRelationship_RelationshipType = RelationshipType.Flexible;

	public const Cardinality AttributeRelationship_Cardinality = Cardinality.Many;

	public const Optionality AttributeRelationship_Optionality = Optionality.Mandatory;

	public const OverrideBehavior AttributeRelationship_OverrideBehavior = OverrideBehavior.Strong;

	public const bool AttributeRelationship_Visible = true;

	public const AttributeBindingType AttributeBinding_Type = AttributeBindingType.Name;

	public const int AttributeBinding_Ordinal = 0;

	public const PersistenceType DimensionBinding_Persistence = PersistenceType.NotPersisted;

	public const RefreshPolicy DimensionBinding_RefreshPolicy = RefreshPolicy.ByQuery;

	public const DataEmbeddingStyle DsvTableBinding_DataEmbeddingStyle = DataEmbeddingStyle.NotEmbedded;

	public const PersistenceType MeasureGroupBinding_Persistence = PersistenceType.NotPersisted;

	public const RefreshPolicy MeasureGroupBinding_RefreshPolicy = RefreshPolicy.ByQuery;

	public const int TimeBinding_FirstDayOfWeek = 1;

	public const int TimeBinding_CalendarLanguage = 1033;

	public const int TimeBinding_FiscalFirstMonth = 1;

	public const int TimeBinding_FiscalFirstDayOfMonth = 1;

	public const FiscalYearName TimeBinding_FiscalYearName = FiscalYearName.NextCalendarYearName;

	public const int TimeBinding_ReportingFirstMonth = 1;

	public const int TimeBinding_ReportingFirstWeekOfMonth = 1;

	public const ReportingWeekToMonthPattern TimeBinding_ReportingWeekToMonthPattern = ReportingWeekToMonthPattern.Weeks445;

	public const int TimeBinding_ManufacturingFirstMonth = 1;

	public const int TimeBinding_ManufacturingFirstWeekOfMonth = 1;

	public const int TimeBinding_ManufacturingExtraMonthQuarter = 4;

	public const NotificationTechnique ProactiveCachingObjectNotificationBinding_NotificationTechnique = NotificationTechnique.Client;

	public const bool CalculationProperty_Visible = true;

	public const CellPermissionAccess CellPermission_Access = CellPermissionAccess.Read;

	public const StorageMode Cube_StorageMode = StorageMode.Molap;

	public const ProcessingMode Cube_ProcessingMode = ProcessingMode.Regular;

	public const bool Cube_Visible = true;

	public const int Cube_ProcessingPriority = 0;

	public const ScriptErrorHandlingMode Cube_ScriptErrorHandlingMode = ScriptErrorHandlingMode.IgnoreNone;

	public const ScriptCacheProcessingMode Cube_ScriptCacheProcessingMode = ScriptCacheProcessingMode.Regular;

	public const OptimizationType CubeHierarchy_OptimizedState = OptimizationType.FullyOptimized;

	public const AggregationUsage CubeAttribute_AggregationUsage = AggregationUsage.Default;

	public const bool CubeAttribute_AttributeHierarchyEnabled = true;

	public const bool CubeAttribute_AttributeHierarchyVisible = true;

	public const OptimizationType CubeAttribute_AttributeHierarchyOptimizedState = OptimizationType.FullyOptimized;

	public const AttributeBindingType CubeAttributeBinding_Type = AttributeBindingType.All;

	public const int CubeAttributeBinding_Ordinal = 0;

	public const bool CubeDimension_Visible = true;

	public const HierarchyUniqueNameStyle CubeDimension_HierarchyUniqueNameStyle = HierarchyUniqueNameStyle.IncludeDimensionName;

	public const MemberUniqueNameStyle CubeDimension_MemberUniqueNameStyle = MemberUniqueNameStyle.Native;

	public const AggregationUsage CubeDimension_AllMemberAggregationUsage = AggregationUsage.Default;

	public const ReadAccess CubeDimensionPermission_Read = ReadAccess.Allowed;

	public const bool CubeHierarchy_Visible = true;

	public const bool CubeHierarchy_Enabled = true;

	public const ReadSourceDataAccess CubePermission_ReadSourceData = ReadSourceDataAccess.None;

	public const OleDbType DataItem_DataType = OleDbType.WChar;

	public const NullProcessing DataItem_NullProcessing = NullProcessing.Automatic;

	public const Trimming DataItem_Trimming = Trimming.Right;

	public const InvalidXmlCharacters DataItem_InvalidXmlCharacters = InvalidXmlCharacters.Preserve;

	public const DataSourceIsolation DataSource_Isolation = DataSourceIsolation.ReadCommitted;

	public const int DataSource_MaxActiveConnections = 10;

	public const ConnectionStringSecurity DataSource_ConnectionStringSecurity = ConnectionStringSecurity.Unchanged;

	public const StorageSharingMode DegenerateMeasureGroupDimension_ShareDimensionStorage = StorageSharingMode.Distinct;

	public const UnknownMemberBehavior Dimension_UnknownMember = UnknownMemberBehavior.None;

	public const MdxMissingMemberMode Dimension_MdxMissingMemberMode = MdxMissingMemberMode.Default;

	public const DimensionType Dimension_Type = DimensionType.Regular;

	public const DimensionStorageMode Dimension_StorageMode = DimensionStorageMode.Molap;

	public const DimensionStorageMode Dimension_CurrentStorageMode = DimensionStorageMode.Molap;

	public const ProcessingMode Dimension_ProcessingMode = ProcessingMode.Regular;

	public const int Dimension_ProcessingPriority = 0;

	public const ProcessingGroup Dimension_ProcessingGroup = ProcessingGroup.ByAttribute;

	public const ProcessingRecommendation Dimension_ProcessingRecommendation = ProcessingRecommendation.None;

	public const int Dimension_StringStoresCompatibilityLevel = 1050;

	public const int Dimension_CurrentStringStoresCompatibilityLevel = 1050;

	public const ProcessingState Dimension_ProcessingState = ProcessingState.Unprocessed;

	public const MembersWithData DimensionAttribute_MembersWithData = MembersWithData.NonLeafDataVisible;

	public const bool DimensionAttribute_AttributeHierarchyOrdered = true;

	public const bool DimensionAttribute_AttributeHierarchyEnabled = true;

	public const OptimizationType DimensionAttribute_AttributeHierarchyOptimizedState = OptimizationType.FullyOptimized;

	public const ColumnUsage DimensionAttribute_ColumnUsage = ColumnUsage.UnrestrictedUsage;

	public const DataEncodingHint DimensionAttribute_DataEncodingHint = DataEncodingHint.AutomaticEncoding;

	public const VertipaqCompressionHint DimensionAttribute_VertipaqCompressionHint = VertipaqCompressionHint.VertipaqAutomatic;

	public const TokenizationBehavior DimensionAttribute_TokenizationBehavior = TokenizationBehavior.TokenizationNone;

	public const bool DimensionAttribute_AttributeHierarchyVisible = true;

	public const bool DimensionAttribute_KeyUniquenessGuarantee = false;

	public const AttributeType DimensionAttribute_Type = AttributeType.Regular;

	public const AttributeUsage DimensionAttribute_Usage = AttributeUsage.Regular;

	public const DiscretizationMethod DimensionAttribute_DiscretizationMethod = DiscretizationMethod.None;

	public const RootIfValue DimensionAttribute_RootMemberIf = RootIfValue.ParentIsBlankSelfOrMissing;

	public const OrderBy DimensionAttribute_OrderBy = OrderBy.Name;

	public const bool DimensionAttribute_MemberNamesUnique = false;

	public const bool DimensionAttribute_IsAggregatable = true;

	public const GroupingBehavior DimensionAttribute_GroupingBehavior = GroupingBehavior.EncourageGrouping;

	public const InstanceSelection DimensionAttribute_InstanceSelection = InstanceSelection.None;

	public const ProcessingState DimensionAttribute_ProcessingState = ProcessingState.Unprocessed;

	public const ProcessingState DimensionAttribute_AttributeHierarchyProcessingState = ProcessingState.Unprocessed;

	public const long DrillThroughAction_MaximumRows = -1L;

	public const int FoldingParameters_Index = 0;

	public const int FoldingParameters_Count = 0;

	public const long FoldingParameters_MaxCases = 0L;

	public const bool Hierarchy_MemberNamesUnique = false;

	public const MemberKeysUnique Hierarchy_MemberKeysUnique = MemberKeysUnique.NotUnique;

	public const bool Hierarchy_AllowDuplicateNames = true;

	public const ProcessingState Hierarchy_ProcessingState = ProcessingState.Unprocessed;

	public const HierarchyStructureType Hierarchy_StructureType = HierarchyStructureType.Unknown;

	public const HideIfValue Level_HideMemberIf = HideIfValue.Never;

	public const bool MdxScript_DefaultScript = true;

	public const AggregationFunction Measure_AggregationFunction = AggregationFunction.Sum;

	public const MeasureDataType Measure_DataType = MeasureDataType.Inherited;

	public const bool Measure_Visible = true;

	public const MeasureGroupType MeasureGroup_Type = MeasureGroupType.Regular;

	public const DataAggregationMode MeasureGroup_DataAggregation = DataAggregationMode.DataAndCacheAggregatable;

	public const StorageMode MeasureGroup_StorageMode = StorageMode.Molap;

	public const bool MeasureGroup_IgnoreUnrelatedDimensions = true;

	public const ProcessingMode MeasureGroup_ProcessingMode = ProcessingMode.Regular;

	public const int MeasureGroup_ProcessingPriority = 0;

	public const ShardingMode MeasureGroup_ShardedMode = ShardingMode.NotSharded;

	public const MeasureGroupAttributeType MeasureGroupAttribute_Type = MeasureGroupAttributeType.Regular;

	public const string MiningModelColumn_Usage = "Input";

	public const bool MiningModelPermission_AllowDrillThrough = false;

	public const bool MiningModelPermission_AllowBrowsing = true;

	public const MiningStructureCacheMode MiningStructure_CacheMode = MiningStructureCacheMode.KeepTrainingCases;

	public const bool MiningStructurePermission_AllowDrillThrough = false;

	public const bool ScalarMiningStructureColumn_IsKey = false;

	public const int ScalarMiningStructureColumn_DiscretizationBucketCount = 0;

	public const PartitionType Partition_Type = PartitionType.Data;

	public const StorageMode Partition_StorageMode = StorageMode.Molap;

	public const StorageMode Partition_CurrentStorageMode = StorageMode.Molap;

	public const ProcessingMode Partition_ProcessingMode = ProcessingMode.Regular;

	public const int Partition_ProcessingPriority = 0;

	public const int Partition_StringStoresCompatibilityLevel = 1050;

	public const int Partition_CurrentStringStoresCompatibilityLevel = 1050;

	public const DirectQueryUsage Partition_DirectQueryUsage = DirectQueryUsage.InMemoryWithDirectQuery;

	public const bool Permission_Process = false;

	public const ReadDefinitionAccess Permission_ReadDefinition = ReadDefinitionAccess.None;

	public const ReadAccess Permission_Read = ReadAccess.None;

	public const WriteAccess Permission_Write = WriteAccess.None;

	public const bool PerspectiveAttribute_AttributeHierarchyVisible = true;

	public const bool ProactiveCaching_Enabled = false;

	public const ProactiveCachingOnlineMode ProactiveCaching_OnlineMode = ProactiveCachingOnlineMode.Immediate;

	public const ProactiveCachingAggregationStorage ProactiveCaching_AggregationStorage = ProactiveCachingAggregationStorage.Regular;

	public const ReferenceDimensionMaterialization ReferenceMeasureGroupDimension_Materialization = ReferenceDimensionMaterialization.Indirect;

	public const ProcessingState ReferenceMeasureGroupDimension_ProcessingState = ProcessingState.Unprocessed;

	public const Cardinality RegularMeasureGroupDimension_Cardinality = Cardinality.Many;

	public const bool Relationship_Visible = true;

	public const ProcessingState Relationship_ProcessingState = ProcessingState.Unprocessed;

	public const DefinitionType Relationship_DefinitionType = DefinitionType.Identity;

	public const CrossFilterDirection Relationship_CFDirection = CrossFilterDirection.ToEndFiltersFromEnd;

	public const ActiveState Relationship_ActiveState = ActiveState.ActiveStateIgnore;

	public const Multiplicity RelationshipEnd_Multiplicity = Multiplicity.Many;

	public const int RelationshipEndVisualizationProperties_FolderPosition = -1;

	public const ContextualNameRule RelationshipEndVisualizationProperties_ContextualNameRule = ContextualNameRule.None;

	public const int RelationshipEndVisualizationProperties_DefaultDetailsPosition = -1;

	public const int RelationshipEndVisualizationProperties_DisplayKeyPosition = -1;

	public const int RelationshipEndVisualizationProperties_CommonIdentifierPosition = -1;

	public const bool RelationshipEndVisualizationProperties_IsDefaultMeasure = false;

	public const bool RelationshipEndVisualizationProperties_IsDefaultImage = false;

	public const int RelationshipEndVisualizationProperties_SortPropertiesPosition = -1;

	public const int DimensionAttributeVisualizationProperties_DefaultDetailsPosition = -1;

	public const int DimensionAttributeVisualizationProperties_SortPropertiesPosition = -1;

	public const bool DimensionAttributeVisualizationProperties_IsDefaultImage = false;

	public const int DimensionAttributeVisualizationProperties_FolderPosition = -1;

	public const DefaultAggregateFunction DimensionAttributeVisualizationProperties_DefaultAggregateFunction = DefaultAggregateFunction.Default;

	public const Alignment DimensionAttributeVisualizationProperties_Alignment = Alignment.Default;

	public const ContextualNameRule DimensionAttributeVisualizationProperties_ContextualNameRule = ContextualNameRule.None;

	public const bool DimensionAttributeVisualizationProperties_IsFolderDefault = false;

	public const bool DimensionAttributeVisualizationProperties_IsRightToLeft = false;

	public const SortDirection DimensionAttributeVisualizationProperties_SortDirection = SortDirection.Default;

	public const int DimensionAttributeVisualizationProperties_Width = -1;

	public const int DimensionAttributeVisualizationProperties_CommonIdentifierPosition = -1;

	public const int DimensionAttributeVisualizationProperties_DisplayKeyPosition = -1;

	public const bool CalculationPropertyVisualizationProperties_IsDefaultMeasure = false;

	public const int CalculationPropertyVisualizationProperties_FolderPosition = -1;

	public const Alignment CalculationPropertyVisualizationProperties_Alignment = Alignment.Default;

	public const ContextualNameRule CalculationPropertyVisualizationProperties_ContextualNameRule = ContextualNameRule.None;

	public const bool CalculationPropertyVisualizationProperties_IsFolderDefault = false;

	public const bool CalculationPropertyVisualizationProperties_IsRightToLeft = false;

	public const SortDirection CalculationPropertyVisualizationProperties_SortDirection = SortDirection.Default;

	public const int CalculationPropertyVisualizationProperties_Width = -1;

	public const int CalculationPropertyVisualizationProperties_DefaultDetailsPosition = -1;

	public const int CalculationPropertyVisualizationProperties_SortPropertiesPosition = -1;

	public const bool CalculationPropertyVisualizationProperties_IsSimpleMeasure = false;

	public const int HierarchyVisualizationProperties_FolderPosition = -1;

	public const ContextualNameRule HierarchyVisualizationProperties_ContextualNameRule = ContextualNameRule.None;

	public static readonly TimeSpan DimensionBinding_RefreshInterval = new TimeSpan(0, 0, 0, 1, 0);

	public static readonly TimeSpan MeasureGroupBinding_RefreshInterval = new TimeSpan(0, 0, 0, 1, 0);

	public static readonly TimeSpan ProactiveCachingQueryBinding_RefreshInterval = new TimeSpan(0, 0, -1);

	public static readonly TimeSpan ProactiveCachingIncrementalProcessingBinding_RefreshInterval = new TimeSpan(0, 0, -1);

	public static readonly TimeSpan DataSource_Timeout = new TimeSpan(0L);

	public static readonly TimeSpan ProactiveCaching_SilenceInterval = new TimeSpan(0, 0, -1);

	public static readonly TimeSpan ProactiveCaching_Latency = new TimeSpan(0, 0, -1);

	public static readonly TimeSpan ProactiveCaching_SilenceOverrideInterval = new TimeSpan(0, 0, -1);

	public static readonly TimeSpan ProactiveCaching_ForceRebuildInterval = new TimeSpan(0, 0, -1);
}
