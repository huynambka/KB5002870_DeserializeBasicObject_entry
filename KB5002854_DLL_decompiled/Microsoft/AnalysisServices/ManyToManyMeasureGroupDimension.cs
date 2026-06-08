using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Hosting;

namespace Microsoft.AnalysisServices;

[Guid("5ACC8E22-751A-4c17-AA86-931B6FC71314")]
public sealed class ManyToManyMeasureGroupDimension : MeasureGroupDimension
{
	private string measureGroupID;

	private string directSlice;

	[Browsable(false)]
	[XmlElement(IsNullable = false)]
	public string MeasureGroupID
	{
		get
		{
			return measureGroupID;
		}
		set
		{
			measureGroupID = Utils.Trim(value);
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.MDXUITypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_ManyToManyMeasureGroupDimension_DirectSlice")]
	[XmlElement(IsNullable = false)]
	public string DirectSlice
	{
		get
		{
			return directSlice;
		}
		set
		{
			directSlice = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public MeasureGroup MeasureGroup
	{
		get
		{
			if (measureGroupID != null)
			{
				return MeasureGroupOrException;
			}
			return null;
		}
	}

	internal MeasureGroup MeasureGroupOrException => base.ParentCubeOrException.MeasureGroups[measureGroupID];

	internal MeasureGroup MeasureGroupOrNull => base.ParentCubeOrNull?.MeasureGroups.Find(measureGroupID);

	public ManyToManyMeasureGroupDimension()
	{
	}

	public ManyToManyMeasureGroupDimension(string cubeDimensionId, string measureGroupId)
		: base(cubeDimensionId)
	{
		MeasureGroupID = measureGroupId;
	}

	public ManyToManyMeasureGroupDimension CopyTo(ManyToManyMeasureGroupDimension obj)
	{
		CopyTo((MeasureGroupDimension)obj);
		obj.MeasureGroupID = MeasureGroupID;
		obj.DirectSlice = DirectSlice;
		return obj;
	}

	public override MeasureGroupDimension Clone()
	{
		return CopyTo(new ManyToManyMeasureGroupDimension());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!base.Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		MeasureGroup measureGroupOrNull = MeasureGroupOrNull;
		if (measureGroupOrNull == null)
		{
			if (base.Source == null || measureGroupID != null)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.MeasureGroup, measureGroupID, "MeasureGroupID"));
				return false;
			}
			return true;
		}
		if (measureGroupOrNull == base.Parent)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ManyToManyMeasureGroupDimension_MeasureGroupIsSameAsParent(((NamedComponent)measureGroupOrNull).Name));
			return false;
		}
		if (!measureGroupOrNull.Dimensions.Contains(base.CubeDimensionID))
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ManyToManyMeasureGroupDimension_MeasureGroupShouldContainTheCubeDimension(((NamedComponent)base.CubeDimensionOrException).Name, ((NamedComponent)measureGroupOrNull).Name));
			return false;
		}
		return true;
	}

	internal override void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		base.Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		if ((flags & 4) != 0 && (dismissedRules == null || !dismissedRules.Contains(ValidationRule.ManyToManyHasLargeIntermediate)) && (dismissedResults == null || !dismissedResults.Contains((ModelComponent)(object)this, ValidationRule.ManyToManyHasLargeIntermediate, new string[0])) && HasLargeIntermediates(1000000L))
		{
			results.Add((ModelComponent)(object)this, ValidationRule.ManyToManyHasLargeIntermediate, new string[0]);
		}
	}

	private bool HasLargeIntermediates(long rowsThreshold)
	{
		MeasureGroup parent = base.Parent;
		if (parent == null)
		{
			return false;
		}
		MeasureGroup measureGroupOrNull = MeasureGroupOrNull;
		if (measureGroupOrNull == null)
		{
			return false;
		}
		if (measureGroupOrNull.EstimatedRows >= rowsThreshold)
		{
			return true;
		}
		MeasureGroupDimensionCollection dimensions = measureGroupOrNull.Dimensions;
		foreach (MeasureGroupDimension item in (ModelComponentCollection)parent.Dimensions)
		{
			if (item != this && dimensions.Find(item.CubeDimensionID) is RegularMeasureGroupDimension regularMeasureGroupDimension)
			{
				DimensionAttribute granularityAttribute = regularMeasureGroupDimension.GetGranularityAttribute();
				if (granularityAttribute != null && granularityAttribute.EstimatedCount >= rowsThreshold)
				{
					return true;
				}
			}
		}
		PartitionCollection partitions = measureGroupOrNull.Partitions;
		if (((IOnDemandLoadableCollection)partitions).Loaded)
		{
			foreach (Partition item2 in (ModelComponentCollection)partitions)
			{
				if (item2.EstimatedRows >= rowsThreshold)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal override bool HasSameDimensionalityAndGranularity(MeasureGroupDimension obj)
	{
		if (!(obj is ManyToManyMeasureGroupDimension manyToManyMeasureGroupDimension))
		{
			return false;
		}
		return Utils.AreTrimmedIDsEqual(measureGroupID, manyToManyMeasureGroupDimension.measureGroupID);
	}
}
