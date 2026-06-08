using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("625F1F60-342A-40e1-86D2-C0CBABC574F4")]
public sealed class ReferenceMeasureGroupDimension : RegularMeasureGroupDimension
{
	private string intermediateCubeDimensionID;

	private string intermediateGranularityAttributeID;

	private ReferenceDimensionMaterialization materialization = ReferenceDimensionMaterialization.Indirect;

	private ProcessingState processingState;

	private string relationshipID;

	[Browsable(false)]
	[XmlElement(IsNullable = false)]
	public string IntermediateCubeDimensionID
	{
		get
		{
			return intermediateCubeDimensionID;
		}
		set
		{
			intermediateCubeDimensionID = value;
		}
	}

	[Browsable(false)]
	[XmlElement(IsNullable = false)]
	public string IntermediateGranularityAttributeID
	{
		get
		{
			return intermediateGranularityAttributeID;
		}
		set
		{
			intermediateGranularityAttributeID = value;
		}
	}

	[DefaultValue(ReferenceDimensionMaterialization.Indirect)]
	[LocalizedDescription("PropertyDescription_ReferenceMeasureGroupDimension_Materialization")]
	public ReferenceDimensionMaterialization Materialization
	{
		get
		{
			return materialization;
		}
		set
		{
			materialization = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_ReferenceMeasureGroupDimension_ProcessingState")]
	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200")]
	public ProcessingState ProcessingState
	{
		get
		{
			return processingState;
		}
		set
		{
			processingState = value;
		}
	}

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public string RelationshipID
	{
		get
		{
			return relationshipID;
		}
		set
		{
			relationshipID = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public CubeDimension IntermediateCubeDimension
	{
		get
		{
			if (intermediateCubeDimensionID != null)
			{
				return IntermediateCubeDimensionOrException;
			}
			return null;
		}
	}

	internal CubeDimension IntermediateCubeDimensionOrException => base.ParentCubeOrException.Dimensions[intermediateCubeDimensionID];

	internal CubeDimension IntermediateCubeDimensionOrNull => base.ParentCubeOrNull?.Dimensions.Find(intermediateCubeDimensionID);

	[Browsable(false)]
	[XmlIgnore]
	public Dimension IntermediateDimension
	{
		get
		{
			if (intermediateCubeDimensionID != null)
			{
				return IntermediateDimensionOrException;
			}
			return null;
		}
	}

	internal Dimension IntermediateDimensionOrException => IntermediateCubeDimensionOrException.DimensionOrException;

	internal Dimension IntermediateDimensionOrNull => IntermediateCubeDimensionOrNull?.DimensionOrNull;

	[Browsable(false)]
	[XmlIgnore]
	public CubeAttribute IntermediateGranularityAttribute
	{
		get
		{
			if (intermediateGranularityAttributeID != null)
			{
				return IntermediateGranularityAttributeOrException;
			}
			return null;
		}
	}

	internal CubeAttribute IntermediateGranularityAttributeOrException => IntermediateCubeDimensionOrException.Attributes[intermediateGranularityAttributeID];

	internal CubeAttribute IntermediateGranularityAttributeOrNull => IntermediateCubeDimensionOrNull?.Attributes.Find(intermediateGranularityAttributeID);

	public ReferenceMeasureGroupDimension CopyTo(ReferenceMeasureGroupDimension obj)
	{
		CopyTo((RegularMeasureGroupDimension)obj);
		obj.IntermediateCubeDimensionID = IntermediateCubeDimensionID;
		obj.IntermediateGranularityAttributeID = IntermediateGranularityAttributeID;
		obj.Materialization = Materialization;
		obj.ProcessingState = ProcessingState;
		obj.RelationshipID = RelationshipID;
		return obj;
	}

	public override MeasureGroupDimension Clone()
	{
		return CopyTo(new ReferenceMeasureGroupDimension());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!base.Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		CubeAttribute intermediateGranularityAttributeOrNull = IntermediateGranularityAttributeOrNull;
		DimensionAttribute dimensionAttribute = intermediateGranularityAttributeOrNull?.AttributeOrNull;
		CubeDimension intermediateCubeDimensionOrNull = IntermediateCubeDimensionOrNull;
		DimensionAttribute granularityAttribute = GetGranularityAttribute();
		if (intermediateCubeDimensionOrNull == null)
		{
			if (base.Source == null || intermediateCubeDimensionID != null)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceMeasureGroupDimension_IntermediateCubeDimensionIsUnknown(IntermediateCubeDimensionID));
			}
		}
		else
		{
			MeasureGroup parentOrException = base.ParentOrException;
			MeasureGroupDimension measureGroupDimension = parentOrException.Dimensions.Find(intermediateCubeDimensionID);
			if (measureGroupDimension == null)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceMeasureGroupDimension_IntermediateCubeDimensionShouldBeIncludedInMeasureGroup(((NamedComponent)intermediateCubeDimensionOrNull).Name, ((NamedComponent)parentOrException).Name));
			}
			else if (measureGroupDimension is ReferenceMeasureGroupDimension)
			{
				if (materialization != ReferenceDimensionMaterialization.Regular)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceMeasureGroupDimension_ChainingRequiresMaterialization(((NamedComponent)intermediateCubeDimensionOrNull).Name));
				}
				if (((ReferenceMeasureGroupDimension)measureGroupDimension).materialization != ReferenceDimensionMaterialization.Regular)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceMeasureGroupDimension_IntermediateReferenceDimensionIsNotMaterialized(((NamedComponent)intermediateCubeDimensionOrNull).Name, ((NamedComponent)parentOrException).Name));
				}
			}
			if (dimensionAttribute == null)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceMeasureGroupDimension_IntermediateGranularityAttributeIsUnknown(IntermediateGranularityAttributeID));
			}
			else if (!intermediateGranularityAttributeOrNull.AttributeHierarchyEnabled)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceMeasureGroupDimension_IntermediateGranularityAttribute_AttributeHierarchyShouldBeEnabled(((NamedComponent)dimensionAttribute).Name));
			}
		}
		if (granularityAttribute != null && dimensionAttribute != null)
		{
			DataItemCollection keyColumns = granularityAttribute.KeyColumns;
			DataItemCollection keyColumns2 = dimensionAttribute.KeyColumns;
			if (keyColumns.Count != keyColumns2.Count)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceMeasureGroupDimension_KeyColumnsCountDontMatch(keyColumns.Count, keyColumns2.Count));
			}
			else
			{
				int i = 0;
				for (int count2 = keyColumns.Count; i < count2; i++)
				{
					DataItem dataItem = keyColumns[i];
					DataItem dataItem2 = keyColumns2[i];
					if (dataItem.DataType != dataItem2.DataType)
					{
						errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceMeasureGroupDimension_KeyColumnsDataTypesDontMatch(i, dataItem.DataType.ToString(), dataItem2.DataType.ToString()));
					}
				}
			}
		}
		if (materialization == ReferenceDimensionMaterialization.Regular && intermediateCubeDimensionOrNull != null)
		{
			Dimension dimensionOrNull = intermediateCubeDimensionOrNull.DimensionOrNull;
			if (dimensionOrNull != null && dimensionOrNull.Source is TimeBinding)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceMeasureGroupDimension_MaterializedCannotHaveIntermediateTimeDimension);
			}
		}
		return count == errors.Count;
	}

	internal override void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		base.Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		if ((flags & 4) != 0 && materialization != ReferenceDimensionMaterialization.Regular)
		{
			results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.ReferencedMeasureGroupDimensionNotMaterialized, dismissedRules, dismissedResults, new string[0]);
		}
	}

	internal override bool HasSameDimensionalityAndGranularity(MeasureGroupDimension obj)
	{
		if (!(obj is ReferenceMeasureGroupDimension referenceMeasureGroupDimension))
		{
			return false;
		}
		if (Utils.AreTrimmedIDsEqual(intermediateCubeDimensionID, referenceMeasureGroupDimension.intermediateCubeDimensionID) && Utils.AreTrimmedIDsEqual(intermediateGranularityAttributeID, referenceMeasureGroupDimension.intermediateGranularityAttributeID))
		{
			return Utils.AreTrimmedIDsEqual(GetGranularityAttributeID(), referenceMeasureGroupDimension.GetGranularityAttributeID());
		}
		return false;
	}
}
