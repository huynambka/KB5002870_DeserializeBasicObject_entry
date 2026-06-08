using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("B5941C86-A91E-4d3a-91E8-00E8ED8B70EB")]
public class RegularMeasureGroupDimension : MeasureGroupDimension
{
	private Cardinality cardinality;

	private MeasureGroupAttributeCollection attributes;

	[DefaultValue(Cardinality.Many)]
	[LocalizedDescription("PropertyDescription_RegularMeasureGroupDimension_Cardinality")]
	public Cardinality Cardinality
	{
		get
		{
			return cardinality;
		}
		set
		{
			cardinality = value;
		}
	}

	[Browsable(false)]
	[XmlArrayItem("Attribute")]
	[XmlArray]
	public MeasureGroupAttributeCollection Attributes => attributes;

	private void Initialize()
	{
		attributes = new MeasureGroupAttributeCollection(this);
	}

	public RegularMeasureGroupDimension()
	{
		Initialize();
	}

	public RegularMeasureGroupDimension(string cubeDimensionId)
		: base(cubeDimensionId)
	{
		Initialize();
	}

	public RegularMeasureGroupDimension CopyTo(RegularMeasureGroupDimension obj)
	{
		CopyTo((MeasureGroupDimension)obj);
		obj.Cardinality = Cardinality;
		((ModelComponentCollection)Attributes).CopyTo((ModelComponentCollection)(object)obj.Attributes);
		return obj;
	}

	public override MeasureGroupDimension Clone()
	{
		return CopyTo(new RegularMeasureGroupDimension());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (!base.Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		int num = 0;
		foreach (MeasureGroupAttribute item in (ModelComponentCollection)Attributes)
		{
			if (item.Type == MeasureGroupAttributeType.Granularity)
			{
				num++;
			}
			((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
		}
		if (num == 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.RegularMeasureGroupDimension_GranularityNotDefined);
		}
		else if (num > 1)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.RegularMeasureGroupDimension_MultipleGranularitiesDefined);
		}
		return count == errors.Count;
	}

	internal DimensionAttribute GetGranularityAttribute()
	{
		MeasureGroupAttribute measureGroupAttribute = null;
		foreach (MeasureGroupAttribute item in (ModelComponentCollection)Attributes)
		{
			if (item.Type == MeasureGroupAttributeType.Granularity)
			{
				if (measureGroupAttribute != null)
				{
					return null;
				}
				measureGroupAttribute = item;
			}
		}
		return measureGroupAttribute.AttributeOrNull;
	}

	internal string GetGranularityAttributeID()
	{
		MeasureGroupAttribute measureGroupAttribute = null;
		foreach (MeasureGroupAttribute item in (ModelComponentCollection)Attributes)
		{
			if (item.Type == MeasureGroupAttributeType.Granularity)
			{
				if (measureGroupAttribute != null)
				{
					return null;
				}
				measureGroupAttribute = item;
			}
		}
		return measureGroupAttribute.AttributeID;
	}

	internal override bool HasSameDimensionalityAndGranularity(MeasureGroupDimension obj)
	{
		if (obj == null || ((object)this).GetType() != ((object)obj).GetType())
		{
			return false;
		}
		if (!(obj is RegularMeasureGroupDimension regularMeasureGroupDimension))
		{
			return false;
		}
		return Utils.AreTrimmedIDsEqual(GetGranularityAttributeID(), regularMeasureGroupDimension.GetGranularityAttributeID());
	}
}
