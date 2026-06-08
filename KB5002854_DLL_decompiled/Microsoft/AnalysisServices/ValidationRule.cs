using System;
using System.Collections;
using System.Reflection;

namespace Microsoft.AnalysisServices;

public sealed class ValidationRule
{
	private class WarningCollection : ICollection, IEnumerable
	{
		private ArrayList list;

		int ICollection.Count => list.Count;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => null;

		internal WarningCollection(ArrayList list)
		{
			this.list = list;
		}

		void ICollection.CopyTo(Array array, int index)
		{
			list.CopyTo(array, index);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return list.GetEnumerator();
		}
	}

	private const string HelpPrefix = "sql13.asvs.amovalidationwarning.";

	private readonly int id;

	private readonly ValidationRuleType type;

	private readonly ValidationRulePriority priority;

	private readonly string category;

	private readonly string description;

	private readonly string helpID;

	private static readonly WarningCollection warnings;

	internal static readonly ValidationRule LargePartitionWithNoAggs;

	internal static readonly ValidationRule MeasureGroupHasLargePartitions;

	internal static readonly ValidationRule MeasureGroupHasPartitionsToConsolidate;

	internal static readonly ValidationRule AggregationDesignIsNotUsedByAnyPartition;

	internal static readonly ValidationRule MeasureGroupHasTooManyAggregationDesigns;

	internal static readonly ValidationRule IntermediateGranularityNotAggregated;

	internal static readonly ValidationRule CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup;

	internal static readonly ValidationRule PartitionWithTooManyAggregations;

	internal static readonly ValidationRule AggregationHasRelatedAttributes;

	internal static readonly ValidationRule Partition_RolapWithNoSlice;

	internal static readonly ValidationRule PartitionWithPollingQuery;

	internal static readonly ValidationRule PartitionIsRemoteRolap;

	internal static readonly ValidationRule AggregationBelowGranularity;

	internal static readonly ValidationRule AggregationDesignWithNoEstimatedRows;

	internal static readonly ValidationRule AggregationsForTimeGranularityWithSemiAdditiveMeasures;

	internal static readonly ValidationRule AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures;

	internal static readonly ValidationRule Dimension_IsNotParentChildAndHasNoHierarchy;

	internal static readonly ValidationRule HierarchyIsUnNatural;

	internal static readonly ValidationRule DimensionIgnoresDuplicateKeys;

	internal static readonly ValidationRule DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy;

	internal static readonly ValidationRule DimensionHasMultipleNonAggregatableAttributes;

	internal static readonly ValidationRule ParentChildDimensionWithNonAggregatableAttribute;

	internal static readonly ValidationRule NonAggregatableAttributeNeedsDefaultMember;

	internal static readonly ValidationRule KeyAttributeOfParentChildHasVisibleHierarchy;

	internal static readonly ValidationRule DimensionHasUnknownMemberSetToHidden;

	internal static readonly ValidationRule AttributeIsLargeWithNonNumericKey;

	internal static readonly ValidationRule NonKeyLargeAttributeWithVisibleHierarchy;

	internal static readonly ValidationRule Dimension_RolapWithUnaryOperatorsOrCustomRollups;

	internal static readonly ValidationRule AttributeTypeAccountOrTimeNeedsMatchingDimension;

	internal static readonly ValidationRule AttributeTypeNeedsMatchingDimension;

	internal static readonly ValidationRule DimensionTypeAccountOrTimeNeedsMatchingAttribute;

	internal static readonly ValidationRule DimensionTypeNeedsMatchingAttribute;

	internal static readonly ValidationRule AttributesTypesDontMatch;

	internal static readonly ValidationRule LevelHasFewerMembersThanUpperLevel;

	internal static readonly ValidationRule DimensionAndRelationshipTypes;

	internal static readonly ValidationRule RedundantRelationship;

	internal static readonly ValidationRule DiamondShapeRelationships;

	internal static readonly ValidationRule AttributeRelationshipName;

	internal static readonly ValidationRule DimensionWithPollingQuery;

	internal static readonly ValidationRule ParentChildDimensionWithLargeKey;

	internal static readonly ValidationRule DimensionProcessByTable;

	internal static readonly ValidationRule LinkedDimensionWithOutlineCalculations;

	internal static readonly ValidationRule AttributeRelationshipNamedDescription;

	internal static readonly ValidationRule NoTimeDimension;

	internal static readonly ValidationRule TooManyParentChildDimsWithOutlineCalcs;

	internal static readonly ValidationRule DatabaseHasTooManyDimensionsWithSingleAttribute;

	internal static readonly ValidationRule DistinctCountMeasure;

	internal static readonly ValidationRule ManyToManyHasLargeIntermediate;

	internal static readonly ValidationRule CubeWithSingleDimension;

	internal static readonly ValidationRule ReferencedMeasureGroupDimensionNotMaterialized;

	internal static readonly ValidationRule IndependentMeasureGroup;

	internal static readonly ValidationRule MeasureGroupsWithTheSameDimensionalityAndGranularity;

	internal static readonly ValidationRule CubeHasTooManyMeasureGroups;

	internal static readonly ValidationRule PerspectiveDefaultMeasureNotIncluded;

	internal static readonly ValidationRule MeasureGroupWithSemiAdditiveMeasuresAndRolapDimension;

	internal static readonly ValidationRule MeasureGroupWithNoPartitions;

	internal static readonly ValidationRule DotNetSqlClientProvider;

	internal static readonly ValidationRule UnsupportedOledbProvider;

	internal static readonly ValidationRule ErrorHigh;

	internal static readonly ValidationRule ErrorMedium;

	internal static readonly ValidationRule NoDimensionsDefined;

	internal static readonly ValidationRule MeasureGroupHasMoreThanOneDegenerateDimension;

	internal static readonly ValidationRule MeasureGroupHasSemiadditiveMeasureWithNoTimeDimension;

	public int ID => id;

	public ValidationRuleType Type => type;

	public ValidationRulePriority Priority => priority;

	public string Category => category;

	public string Description => description;

	public string HelpID => helpID;

	public static ICollection Warnings => warnings;

	private ValidationRule(ValidationRuleID id, ValidationRuleType type, ValidationRulePriority priority, string category, string description, string helpID, string bpaHelpID)
	{
		this.id = (int)id;
		this.type = type;
		this.priority = priority;
		this.category = category;
		this.description = description;
		this.helpID = helpID;
	}

	internal string GetDescription(string[] parameters)
	{
		return (ValidationRuleID)id switch
		{
			ValidationRuleID.LargePartitionWithNoAggs => ValidationSR.Partition_IsLargeWithNoAggs2(500000L), 
			ValidationRuleID.MeasureGroupHasLargePartitions => ValidationSR.MeasureGroup_HasLargePartitions(20, 250), 
			ValidationRuleID.MeasureGroupHasPartitionsToConsolidate => ValidationSR.MeasureGroup_HasPartitionsToConsolidate(5, 2, 50), 
			ValidationRuleID.AggregationDesignIsNotUsedByAnyPartition => ValidationSR.AggregationDesign_NotUsedByAnyPartition2, 
			ValidationRuleID.MeasureGroupHasTooManyAggregationDesigns => ValidationSR.MeasureGroup_HasTooManyAggregationDesigns, 
			ValidationRuleID.IntermediateGranularityNotAggregated => ValidationSR.IntermediateGranularityNotAggregated2(parameters[0], parameters[1]), 
			ValidationRuleID.CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup => ValidationSR.CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup2, 
			ValidationRuleID.PartitionWithTooManyAggregations => ValidationSR.PartitionWithTooManyAggregations(500), 
			ValidationRuleID.AggregationHasRelatedAttributes => ValidationSR.AggregationHasRelatedAttributes2(parameters[0], parameters[1]), 
			ValidationRuleID.Partition_RolapWithNoSlice => ValidationSR.Partition_RolapWithNoSlice, 
			ValidationRuleID.PartitionWithPollingQuery => ValidationSR.PartitionWithPollingQuery, 
			ValidationRuleID.PartitionIsRemoteRolap => ValidationSR.PartitionIsRemoteRolap, 
			ValidationRuleID.AggregationBelowGranularity => ValidationSR.AggregationBelowGranularity2(parameters[0], parameters[1]), 
			ValidationRuleID.AggregationDesignWithNoEstimatedRows => ValidationSR.AggregationDesignWithNoEstimatedRows2, 
			ValidationRuleID.AggregationsForTimeGranularityWithSemiAdditiveMeasures => ValidationSR.AggregationsForTimeGranularityWithSemiAdditiveMeasures, 
			ValidationRuleID.AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures => ValidationSR.AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures, 
			ValidationRuleID.Dimension_IsNotParentChildAndHasNoHierarchy => ValidationSR.Dimension_IsNotParentChildAndHasNoHierarchy, 
			ValidationRuleID.HierarchyIsUnNatural => ValidationSR.Hierarchy_IsUnNatural2, 
			ValidationRuleID.DimensionIgnoresDuplicateKeys => ValidationSR.DimensionIgnoresDuplicateKeys, 
			ValidationRuleID.DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy => ValidationSR.DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy, 
			ValidationRuleID.DimensionHasMultipleNonAggregatableAttributes => ValidationSR.Dimension_HasMultipleNonAggregatableAttributes2(parameters[0]), 
			ValidationRuleID.ParentChildDimensionWithNonAggregatableAttribute => ValidationSR.DimensionAttribute_IsNonAggregatableInParentChild, 
			ValidationRuleID.NonAggregatableAttributeNeedsDefaultMember => ValidationSR.NonAggregatableAttributeNeedsDefaultMember, 
			ValidationRuleID.KeyAttributeOfParentChildHasVisibleHierarchy => ValidationSR.Dimension_KeyAttributeOfParentChildShouldHaveHierarchyNotVisible, 
			ValidationRuleID.DimensionHasUnknownMemberSetToHidden => ValidationSR.Dimension_HasUnknownMemberSetToHidden, 
			ValidationRuleID.AttributeIsLargeWithNonNumericKey => ValidationSR.Attribute_LargeAttributeWithNonNumericKey(500000L), 
			ValidationRuleID.NonKeyLargeAttributeWithVisibleHierarchy => ValidationSR.NonKeyLargeAttributeWithVisibleHierarchy(1000000, 95), 
			ValidationRuleID.Dimension_RolapWithUnaryOperatorsOrCustomRollups => ValidationSR.Dimension_RolapWithUnaryOperatorsOrCustomRollups, 
			ValidationRuleID.AttributeTypeAccountOrTimeNeedsMatchingDimension => ValidationSR.AttributeTypeAccountOrTimeNeedsMatchingDimension2(parameters[0], parameters[1]), 
			ValidationRuleID.AttributeTypeNeedsMatchingDimension => ValidationSR.AttributeTypeNeedsMatchingDimension2(parameters[0], parameters[1]), 
			ValidationRuleID.DimensionTypeAccountOrTimeNeedsMatchingAttribute => ValidationSR.DimensionTypeAccountOrTimeNeedsMatchingAttribute2(parameters[0]), 
			ValidationRuleID.DimensionTypeNeedsMatchingAttribute => ValidationSR.DimensionTypeNeedsMatchingAttribute2(parameters[0]), 
			ValidationRuleID.AttributesTypesDontMatch => ValidationSR.AttributesTypesDontMatch2, 
			ValidationRuleID.LevelHasFewerMembersThanUpperLevel => ValidationSR.LevelHasFewerMembersThanUpperLevel, 
			ValidationRuleID.DimensionAndRelationshipTypes => ValidationSR.DimensionAndRelationshipTypes, 
			ValidationRuleID.RedundantRelationship => ValidationSR.RedundantRelationship2, 
			ValidationRuleID.DiamondShapeRelationships => ValidationSR.DiamondShapeRelationships2, 
			ValidationRuleID.AttributeRelationshipName => ValidationSR.AttributeRelationshipName2, 
			ValidationRuleID.DimensionWithPollingQuery => ValidationSR.DimensionWithPollingQuery, 
			ValidationRuleID.ParentChildDimensionWithLargeKey => ValidationSR.ParentChildDimensionWithLargeKey(500000L), 
			ValidationRuleID.DimensionProcessByTable => ValidationSR.DimensionProcessByTable2, 
			ValidationRuleID.LinkedDimensionWithOutlineCalculations => ValidationSR.LinkedDimensionWithOutlineCalculations, 
			ValidationRuleID.AttributeRelationshipNamedDescription => ValidationSR.AttributeRelationshipNamedDescription, 
			ValidationRuleID.NoTimeDimension => ValidationSR.NoTimeDimension2, 
			ValidationRuleID.TooManyParentChildDimsWithOutlineCalcs => ValidationSR.TooManyParentChildDimsWithOutlineCalcs(3), 
			ValidationRuleID.DatabaseHasTooManyDimensionsWithSingleAttribute => ValidationSR.Database_TooManyDimensionsWithSingleAttribute, 
			ValidationRuleID.DistinctCountMeasure => ValidationSR.DistinctCountMeasure, 
			ValidationRuleID.ManyToManyHasLargeIntermediate => ValidationSR.ManyToManyHasLargeIntermediate, 
			ValidationRuleID.CubeWithSingleDimension => ValidationSR.CubeWithSingleDimension, 
			ValidationRuleID.ReferencedMeasureGroupDimensionNotMaterialized => ValidationSR.ReferencedMeasureGroupDimensionNotMaterialized, 
			ValidationRuleID.IndependentMeasureGroup => ValidationSR.IndependentMeasureGroup2, 
			ValidationRuleID.MeasureGroupsWithTheSameDimensionalityAndGranularity => ValidationSR.MeasureGroupsWithTheSameDimensionalityAndGranularity2(parameters[0], parameters[1]), 
			ValidationRuleID.CubeHasTooManyMeasureGroups => ValidationSR.CubeHasTooManyMeasureGroups2, 
			ValidationRuleID.PerspectiveDefaultMeasureNotIncluded => ValidationSR.PerspectiveDefaultMeasureNotIncluded2(parameters[0]), 
			ValidationRuleID.MeasureGroupWithSemiAdditiveMeasuresAndRolapDimension => ValidationSR.MeasureGroupWithSemiAdditiveMeasuresAndRolapDimensions2(parameters[0]), 
			ValidationRuleID.MeasureGroupWithNoPartitions => ValidationSR.MeasureGroupWithNoPartitions, 
			ValidationRuleID.DotNetSqlClientProvider => ValidationSR.DotNetSqlClientProvider, 
			ValidationRuleID.UnsupportedOledbProvider => ValidationSR.UnsupportedOledbProvider, 
			_ => throw new NotImplementedException(), 
		};
	}

	static ValidationRule()
	{
		LargePartitionWithNoAggs = wh(ValidationRuleID.LargePartitionWithNoAggs, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.Partition_IsLargeWithNoAggs1(500000L), "sql13.asvs.amovalidationwarning.Partition_IsLargeWithNoAggs", "746CD96E-44F6-4501-A3BC-9BAD92144B7F");
		MeasureGroupHasLargePartitions = wm(ValidationRuleID.MeasureGroupHasLargePartitions, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.MeasureGroup_HasLargePartitions(20, 250), "sql13.asvs.amovalidationwarning.MeasureGroup_HasLargePartitions", "9C291B22-78C2-418C-BEF4-E09A0BBDBCFD");
		MeasureGroupHasPartitionsToConsolidate = wm(ValidationRuleID.MeasureGroupHasPartitionsToConsolidate, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.MeasureGroup_HasPartitionsToConsolidate(5, 2, 50), "sql13.asvs.amovalidationwarning.MeasureGroup_HasPartitionsToConsolidate", "D2973B49-2452-48E4-A42F-9D6EC2669407");
		AggregationDesignIsNotUsedByAnyPartition = wl(ValidationRuleID.AggregationDesignIsNotUsedByAnyPartition, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.AggregationDesign_NotUsedByAnyPartition1, "sql13.asvs.amovalidationwarning.AggregationDesign_NotUsedByAnyPartition", "FF7DAEB4-597D-4C7B-BBAC-2C67401B72C4");
		MeasureGroupHasTooManyAggregationDesigns = wl(ValidationRuleID.MeasureGroupHasTooManyAggregationDesigns, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.MeasureGroup_HasTooManyAggregationDesigns, "sql13.asvs.amovalidationwarning.MeasureGroup_HasTooManyAggregationDesigns", "3175B96B-0A76-4705-9953-C2E91DEA51BF");
		IntermediateGranularityNotAggregated = wm(ValidationRuleID.IntermediateGranularityNotAggregated, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.IntermediateGranularityNotAggregated1, "sql13.asvs.amovalidationwarning.IntermediateGranularityNotAggregated", "6513250E-E3E5-4B21-B30C-DA146A4B8372");
		CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup = wm(ValidationRuleID.CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup1, "sql13.asvs.amovalidationwarning.CubeAttributeAggregationUsageWithUnaryOperatorOrCustomRollup", "6B571D8B-2E6F-4CDC-B418-56673A75FB0D");
		PartitionWithTooManyAggregations = wh(ValidationRuleID.PartitionWithTooManyAggregations, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.PartitionWithTooManyAggregations(500), "sql13.asvs.amovalidationwarning.PartitionWithTooManyAggregations", "9DBA0CAC-0DC0-4768-A111-2934897C7BBF");
		AggregationHasRelatedAttributes = wm(ValidationRuleID.AggregationHasRelatedAttributes, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.AggregationHasRelatedAttributes1, "sql13.asvs.amovalidationwarning.AggregationHasRelatedAttributes", "BFD03532-6B3E-4257-B62D-EFF72CF89DF3");
		Partition_RolapWithNoSlice = wm(ValidationRuleID.Partition_RolapWithNoSlice, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.Partition_RolapWithNoSlice, "sql13.asvs.amovalidationwarning.Partition_RolapWithNoSlice", "B2CA5420-D470-4A50-BE5A-145E818D9231");
		PartitionWithPollingQuery = wm(ValidationRuleID.PartitionWithPollingQuery, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.PartitionWithPollingQuery, "sql13.asvs.amovalidationwarning.PartitionWithPollingQuery", "899C8F6A-E532-4155-99E7-603ED55B600D");
		PartitionIsRemoteRolap = wm(ValidationRuleID.PartitionIsRemoteRolap, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.PartitionIsRemoteRolap, "sql13.asvs.amovalidationwarning.PartitionIsRemoteRolap", "4BAE4684-D4F0-4C38-81DE-825B9537299B");
		AggregationBelowGranularity = wh(ValidationRuleID.AggregationBelowGranularity, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.AggregationBelowGranularity1, "sql13.asvs.amovalidationwarning.AggregationBelowGranularity", "B30FE307-1454-4CDF-978D-B802EBC6498A");
		AggregationDesignWithNoEstimatedRows = wl(ValidationRuleID.AggregationDesignWithNoEstimatedRows, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.AggregationDesignWithNoEstimatedRows1, "sql13.asvs.amovalidationwarning.AggregationDesignWithNoEstimatedRows", "94990F77-AD04-402F-A0BA-D5B400429174");
		AggregationsForTimeGranularityWithSemiAdditiveMeasures = wh(ValidationRuleID.AggregationsForTimeGranularityWithSemiAdditiveMeasures, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.AggregationsForTimeGranularityWithSemiAdditiveMeasures, "sql13.asvs.amovalidationwarning.AggregationsForTimeGranularityWithSemiAdditiveMeasures", "1B734A19-E779-4841-8013-F891A76C5FD2");
		AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures = wh(ValidationRuleID.AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures, ValidationSR.RuleCategory_PartitionAndAggregation, ValidationSR.AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures, "sql13.asvs.amovalidationwarning.AggregationsForTimeGranularityWithOnlySemiAdditiveMeasures", "22049383-1DA5-4820-B0A2-A524FAAB47C3");
		Dimension_IsNotParentChildAndHasNoHierarchy = wl(ValidationRuleID.Dimension_IsNotParentChildAndHasNoHierarchy, ValidationSR.RuleCategory_Dimension, ValidationSR.Dimension_IsNotParentChildAndHasNoHierarchy, "sql13.asvs.amovalidationwarning.Dimension_IsNotParentChildAndHasNoHierarchy", "BD9F268D-37AC-4C43-91E0-0F39A3CA3645");
		HierarchyIsUnNatural = wh(ValidationRuleID.HierarchyIsUnNatural, ValidationSR.RuleCategory_Dimension, ValidationSR.Hierarchy_IsUnNatural1, "sql13.asvs.amovalidationwarning.Hierarchy_IsUnNatural", "7B5BAA61-EAAA-4E35-B544-8AFE9E7A0898");
		DimensionIgnoresDuplicateKeys = wm(ValidationRuleID.DimensionIgnoresDuplicateKeys, ValidationSR.RuleCategory_Dimension, ValidationSR.DimensionIgnoresDuplicateKeys, "sql13.asvs.amovalidationwarning.DimensionIgnoresDuplicateKeys", "95538ECB-3378-4529-AA2F-136942ACC898");
		DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy = wl(ValidationRuleID.DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy, ValidationSR.RuleCategory_Dimension, ValidationSR.DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy, "sql13.asvs.amovalidationwarning.DimensionHasAttributeUsedByLevelsAndWithVisibleHierarchy", "93BC58C7-0B96-42B3-939C-7A0A433A35B8");
		DimensionHasMultipleNonAggregatableAttributes = wh(ValidationRuleID.DimensionHasMultipleNonAggregatableAttributes, ValidationSR.RuleCategory_Dimension, ValidationSR.Dimension_HasMultipleNonAggregatableAttributes1, "sql13.asvs.amovalidationwarning.Dimension_HasMultipleNonAggregatableAttributes", "99A61963-2734-4FCF-B54E-0102A22EB647");
		ParentChildDimensionWithNonAggregatableAttribute = wm(ValidationRuleID.ParentChildDimensionWithNonAggregatableAttribute, ValidationSR.RuleCategory_Dimension, ValidationSR.DimensionAttribute_IsNonAggregatableInParentChild, "sql13.asvs.amovalidationwarning.DimensionAttribute_IsNonAggregatableInParentChild", "2FE9F0AC-A523-436A-A3F7-11AF7299037D");
		NonAggregatableAttributeNeedsDefaultMember = wm(ValidationRuleID.NonAggregatableAttributeNeedsDefaultMember, ValidationSR.RuleCategory_Dimension, ValidationSR.NonAggregatableAttributeNeedsDefaultMember, "sql13.asvs.amovalidationwarning.NonAggregatableAttributeNeedsDefaultMember", "C0642833-8186-46BB-8DCB-681CF9D6E43C");
		KeyAttributeOfParentChildHasVisibleHierarchy = wm(ValidationRuleID.KeyAttributeOfParentChildHasVisibleHierarchy, ValidationSR.RuleCategory_Dimension, ValidationSR.Dimension_KeyAttributeOfParentChildShouldHaveHierarchyNotVisible, "sql13.asvs.amovalidationwarning.Dimension_KeyAttributeOfParentChildShouldHaveHierarchyNotVisible", "A0CA0E56-6790-40FD-A6B6-86E2B23859D7");
		DimensionHasUnknownMemberSetToHidden = wm(ValidationRuleID.DimensionHasUnknownMemberSetToHidden, ValidationSR.RuleCategory_Dimension, ValidationSR.Dimension_HasUnknownMemberSetToHidden, "sql13.asvs.amovalidationwarning.Dimension_HasUnknownMemberSetToHidden", "1B611736-FB53-4B0E-9328-DEFCA410599C");
		AttributeIsLargeWithNonNumericKey = wh(ValidationRuleID.AttributeIsLargeWithNonNumericKey, ValidationSR.RuleCategory_Dimension, ValidationSR.Attribute_LargeAttributeWithNonNumericKey(500000L), "sql13.asvs.amovalidationwarning.Attribute_LargeAttributeWithNonNumericKey", "7B3FEA13-96D0-4975-9151-01955A8FCA65");
		NonKeyLargeAttributeWithVisibleHierarchy = wm(ValidationRuleID.NonKeyLargeAttributeWithVisibleHierarchy, ValidationSR.RuleCategory_Dimension, ValidationSR.NonKeyLargeAttributeWithVisibleHierarchy(1000000, 95), "sql13.asvs.amovalidationwarning.NonKeyLargeAttributeWithVisibleHierarchy", "9B98D369-7550-4E62-A371-56A0730E3010");
		Dimension_RolapWithUnaryOperatorsOrCustomRollups = wh(ValidationRuleID.Dimension_RolapWithUnaryOperatorsOrCustomRollups, ValidationSR.RuleCategory_Dimension, ValidationSR.Dimension_RolapWithUnaryOperatorsOrCustomRollups, "sql13.asvs.amovalidationwarning.Dimension_RolapWithUnaryOperatorsOrCustomRollups", "453D3B08-D6FA-45C8-B2D7-76C0DCEA0F5E");
		AttributeTypeAccountOrTimeNeedsMatchingDimension = wm(ValidationRuleID.AttributeTypeAccountOrTimeNeedsMatchingDimension, ValidationSR.RuleCategory_Dimension, ValidationSR.AttributeTypeAccountOrTimeNeedsMatchingDimension1, "sql13.asvs.amovalidationwarning.AttributeTypeAccountOrTimeNeedsMatchingDimension", "4904C7EA-F234-4728-A11A-0E64675BF757");
		AttributeTypeNeedsMatchingDimension = wl(ValidationRuleID.AttributeTypeNeedsMatchingDimension, ValidationSR.RuleCategory_Dimension, ValidationSR.AttributeTypeNeedsMatchingDimension1, "sql13.asvs.amovalidationwarning.AttributeTypeNeedsMatchingDimension", "E159FA26-EBB6-424E-9946-8AC84DEAC677");
		DimensionTypeAccountOrTimeNeedsMatchingAttribute = wm(ValidationRuleID.DimensionTypeAccountOrTimeNeedsMatchingAttribute, ValidationSR.RuleCategory_Dimension, ValidationSR.DimensionTypeAccountOrTimeNeedsMatchingAttribute1, "sql13.asvs.amovalidationwarning.DimensionTypeAccountOrTimeNeedsMatchingAttribute", "E12FE9AC-56BE-436E-AD7E-57693133DF7C");
		DimensionTypeNeedsMatchingAttribute = wl(ValidationRuleID.DimensionTypeNeedsMatchingAttribute, ValidationSR.RuleCategory_Dimension, ValidationSR.DimensionTypeNeedsMatchingAttribute1, "sql13.asvs.amovalidationwarning.DimensionTypeNeedsMatchingAttribute", "838AC9B2-9D15-496B-AACA-BFD943E03C88");
		AttributesTypesDontMatch = wl(ValidationRuleID.AttributesTypesDontMatch, ValidationSR.RuleCategory_Dimension, ValidationSR.AttributesTypesDontMatch1, "sql13.asvs.amovalidationwarning.AttributesTypesDontMatch", "E9EF1C38-52BA-49A4-962E-0280A3FE9341");
		LevelHasFewerMembersThanUpperLevel = wh(ValidationRuleID.LevelHasFewerMembersThanUpperLevel, ValidationSR.RuleCategory_Dimension, ValidationSR.LevelHasFewerMembersThanUpperLevel, "sql13.asvs.amovalidationwarning.LevelHasFewerMembersThanUpperLevel", "6A2166E4-C977-4F46-A79A-91155052549D");
		DimensionAndRelationshipTypes = wm(ValidationRuleID.DimensionAndRelationshipTypes, ValidationSR.RuleCategory_Dimension, ValidationSR.DimensionAndRelationshipTypes, "sql13.asvs.amovalidationwarning.DimensionAndRelationshipTypes", "CA7A6461-FB87-4957-96C2-3E239CD8FA28");
		RedundantRelationship = wm(ValidationRuleID.RedundantRelationship, ValidationSR.RuleCategory_Dimension, ValidationSR.RedundantRelationship1, "sql13.asvs.amovalidationwarning.RedundantRelationship", "F5662EC2-1672-45BB-8B41-45A2AB7BE81F");
		DiamondShapeRelationships = wm(ValidationRuleID.DiamondShapeRelationships, ValidationSR.RuleCategory_Dimension, ValidationSR.DiamondShapeRelationships1, "sql13.asvs.amovalidationwarning.DiamondShapeRelationships", "1DA64AB7-CE5A-46ED-9B9D-6B2DE4115E87");
		AttributeRelationshipName = wl(ValidationRuleID.AttributeRelationshipName, ValidationSR.RuleCategory_Dimension, ValidationSR.AttributeRelationshipName1, "sql13.asvs.amovalidationwarning.AttributeRelationshipName", "A114A463-373E-4C30-9EFF-5F555B23267C");
		DimensionWithPollingQuery = wm(ValidationRuleID.DimensionWithPollingQuery, ValidationSR.RuleCategory_Dimension, ValidationSR.DimensionWithPollingQuery, "sql13.asvs.amovalidationwarning.DimensionWithPollingQuery", "B22D3D69-3568-4DB3-951B-83A40024B87B");
		ParentChildDimensionWithLargeKey = wm(ValidationRuleID.ParentChildDimensionWithLargeKey, ValidationSR.RuleCategory_Dimension, ValidationSR.ParentChildDimensionWithLargeKey(500000L), "sql13.asvs.amovalidationwarning.ParentChildDimensionWithLargeKey", "28DEBDA4-7B4F-4970-9081-6343A2B7265D");
		DimensionProcessByTable = wm(ValidationRuleID.DimensionProcessByTable, ValidationSR.RuleCategory_Dimension, ValidationSR.DimensionProcessByTable1, "sql13.asvs.amovalidationwarning.DimensionProcessByTable", "05571735-5f1a-4c8c-986b-3e2cd699506d");
		LinkedDimensionWithOutlineCalculations = wm(ValidationRuleID.LinkedDimensionWithOutlineCalculations, ValidationSR.RuleCategory_Dimension, ValidationSR.LinkedDimensionWithOutlineCalculations, "sql13.asvs.amovalidationwarning.LinkedDimensionWithOutlineCalculations", "A9857F56-7858-44F2-A4E3-FBA647B26044");
		AttributeRelationshipNamedDescription = wl(ValidationRuleID.AttributeRelationshipNamedDescription, ValidationSR.RuleCategory_Dimension, ValidationSR.AttributeRelationshipNamedDescription, "sql13.asvs.amovalidationwarning.AttributeRelationshipNamedDescription", "");
		NoTimeDimension = wm(ValidationRuleID.NoTimeDimension, ValidationSR.RuleCategory_Database, ValidationSR.NoTimeDimension1, "sql13.asvs.amovalidationwarning.NoTimeDimension", "000E1FE0-65FF-4F4F-88FB-BDDAAF59DE30");
		TooManyParentChildDimsWithOutlineCalcs = wm(ValidationRuleID.TooManyParentChildDimsWithOutlineCalcs, ValidationSR.RuleCategory_Database, ValidationSR.TooManyParentChildDimsWithOutlineCalcs(3), "sql13.asvs.amovalidationwarning.TooManyParentChildDimsWithOutlineCalcs", "F11AA0C8-7441-4B78-9D4F-ABC3CBBA292A");
		DatabaseHasTooManyDimensionsWithSingleAttribute = wm(ValidationRuleID.DatabaseHasTooManyDimensionsWithSingleAttribute, ValidationSR.RuleCategory_Database, ValidationSR.Database_TooManyDimensionsWithSingleAttribute, "sql13.asvs.amovalidationwarning.Database_TooManyDimensionsWithSingleAttribute", "E6A2C95E-F4C0-4B49-AFC0-E97EF03D365F");
		DistinctCountMeasure = wh(ValidationRuleID.DistinctCountMeasure, ValidationSR.RuleCategory_Cube, ValidationSR.DistinctCountMeasure, "sql13.asvs.amovalidationwarning.DistinctCountMeasure", "3C6226F9-7A4C-4E00-8AE0-43CC0854EAF2");
		ManyToManyHasLargeIntermediate = wh(ValidationRuleID.ManyToManyHasLargeIntermediate, ValidationSR.RuleCategory_Cube, ValidationSR.ManyToManyHasLargeIntermediate, "sql13.asvs.amovalidationwarning.ManyToManyHasLargeIntermediate", "4F19DA5F-C072-44CC-939F-BBAFAF2D8069");
		CubeWithSingleDimension = wm(ValidationRuleID.CubeWithSingleDimension, ValidationSR.RuleCategory_Cube, ValidationSR.CubeWithSingleDimension, "sql13.asvs.amovalidationwarning.CubeWithSingleDimension", "74BE6E99-AA72-4993-A0F1-3B2FBF1B6A42");
		ReferencedMeasureGroupDimensionNotMaterialized = wm(ValidationRuleID.ReferencedMeasureGroupDimensionNotMaterialized, ValidationSR.RuleCategory_Cube, ValidationSR.ReferencedMeasureGroupDimensionNotMaterialized, "sql13.asvs.amovalidationwarning.ReferencedMeasureGroupDimensionNotMaterialized", "51CE179F-2DFC-4EC9-A291-47ECC7DA690F");
		IndependentMeasureGroup = wm(ValidationRuleID.IndependentMeasureGroup, ValidationSR.RuleCategory_Cube, ValidationSR.IndependentMeasureGroup1, "sql13.asvs.amovalidationwarning.IndependentMeasureGroup", "469B99CB-C070-4D11-B241-7A3F0939B9A1");
		MeasureGroupsWithTheSameDimensionalityAndGranularity = wh(ValidationRuleID.MeasureGroupsWithTheSameDimensionalityAndGranularity, ValidationSR.RuleCategory_Cube, ValidationSR.MeasureGroupsWithTheSameDimensionalityAndGranularity1, "sql13.asvs.amovalidationwarning.MeasureGroupsWithTheSameDimensionalityAndGranularity", "7E10139B-7207-438D-85E7-D6869B37F623");
		CubeHasTooManyMeasureGroups = wm(ValidationRuleID.CubeHasTooManyMeasureGroups, ValidationSR.RuleCategory_Cube, ValidationSR.CubeHasTooManyMeasureGroups1, "sql13.asvs.amovalidationwarning.CubeHasTooManyMeasureGroups", "3DF2FCD8-766D-4C1F-925D-D5470F661D6D");
		PerspectiveDefaultMeasureNotIncluded = wh(ValidationRuleID.PerspectiveDefaultMeasureNotIncluded, ValidationSR.RuleCategory_Cube, ValidationSR.PerspectiveDefaultMeasureNotIncluded1, "sql13.asvs.amovalidationwarning.PerspectiveDefaultMeasureNotIncluded", "62595798-BBCD-4D2D-A910-8E2A84BE19DA");
		MeasureGroupWithSemiAdditiveMeasuresAndRolapDimension = wh(ValidationRuleID.MeasureGroupWithSemiAdditiveMeasuresAndRolapDimension, ValidationSR.RuleCategory_Cube, ValidationSR.MeasureGroupWithSemiAdditiveMeasuresAndRolapDimensions1, "sql13.asvs.amovalidationwarning.MeasureGroupWithSemiAdditiveMeasuresAndRolapDimensions", "99A128D6-62B1-45E1-95C6-5C85E42AB83E");
		MeasureGroupWithNoPartitions = wl(ValidationRuleID.MeasureGroupWithNoPartitions, ValidationSR.RuleCategory_Cube, ValidationSR.MeasureGroupWithNoPartitions, "sql13.asvs.amovalidationwarning.MeasureGroupWithNoPartitions", "385517BB-4BFE-4D8E-8500-A7DB6199478B");
		DotNetSqlClientProvider = wh(ValidationRuleID.DotNetSqlClientProvider, ValidationSR.RuleCategory_DataSource, ValidationSR.DotNetSqlClientProvider, "sql13.asvs.amovalidationwarning.DotNetSqlClientProvider", "0E9F0FC3-98A8-4F28-8955-5E0672C68D2C");
		UnsupportedOledbProvider = wm(ValidationRuleID.UnsupportedOledbProvider, ValidationSR.RuleCategory_DataSource, ValidationSR.UnsupportedOledbProvider, "sql13.asvs.amovalidationwarning.UnsupportedOledbProvider", "6572AB0D-DEF6-4E44-81DE-511607CB75E8");
		ErrorHigh = eh(ValidationRuleID.ErrorHigh);
		ErrorMedium = em(ValidationRuleID.ErrorMedium);
		NoDimensionsDefined = eh(ValidationRuleID.NoDimensionsDefined);
		MeasureGroupHasMoreThanOneDegenerateDimension = eh(ValidationRuleID.MeasureGroupHasMoreThanOneDegenerateDimension);
		MeasureGroupHasSemiadditiveMeasureWithNoTimeDimension = eh(ValidationRuleID.MeasureGroupHasSemiadditiveMeasureWithNoTimeDimension);
		ArrayList arrayList = new ArrayList();
		FieldInfo[] fields = typeof(ValidationRule).GetFields(BindingFlags.Static | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.FieldType == typeof(ValidationRule))
			{
				ValidationRule validationRule = (ValidationRule)fieldInfo.GetValue(null);
				if (validationRule != null && validationRule.type == ValidationRuleType.Warning)
				{
					arrayList.Add(validationRule);
				}
			}
		}
		warnings = new WarningCollection(arrayList);
	}

	internal static ValidationRule Find(int id)
	{
		foreach (ValidationRule item in (IEnumerable)warnings)
		{
			if (item.id == id)
			{
				return item;
			}
		}
		return null;
	}

	private static ValidationRule wh(ValidationRuleID id, string category, string description, string helpId, string bpaHelpId)
	{
		return new ValidationRule(id, ValidationRuleType.Warning, ValidationRulePriority.High, category, description, helpId, bpaHelpId);
	}

	private static ValidationRule wm(ValidationRuleID id, string category, string description, string helpId, string bpaHelpId)
	{
		return new ValidationRule(id, ValidationRuleType.Warning, ValidationRulePriority.Medium, category, description, helpId, bpaHelpId);
	}

	private static ValidationRule wl(ValidationRuleID id, string category, string description, string helpId, string bpaHelpId)
	{
		return new ValidationRule(id, ValidationRuleType.Warning, ValidationRulePriority.Low, category, description, helpId, bpaHelpId);
	}

	private static ValidationRule eh(ValidationRuleID id)
	{
		return new ValidationRule(id, ValidationRuleType.Error, ValidationRulePriority.High, null, null, null, null);
	}

	private static ValidationRule em(ValidationRuleID id)
	{
		return new ValidationRule(id, ValidationRuleType.Error, ValidationRulePriority.Medium, null, null, null, null);
	}
}
