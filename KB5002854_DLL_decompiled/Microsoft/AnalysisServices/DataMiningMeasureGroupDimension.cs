using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("D4E938F5-4649-4BAE-8A02-B4EDF58BFCAB")]
public sealed class DataMiningMeasureGroupDimension : MeasureGroupDimension
{
	private string caseCubeDimensionID;

	[Browsable(false)]
	[XmlElement(IsNullable = false)]
	public string CaseCubeDimensionID
	{
		get
		{
			return caseCubeDimensionID;
		}
		set
		{
			caseCubeDimensionID = Utils.Trim(value);
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public CubeDimension CaseCubeDimension
	{
		get
		{
			if (caseCubeDimensionID != null)
			{
				return CaseCubeDimensionOrException;
			}
			return null;
		}
	}

	internal CubeDimension CaseCubeDimensionOrException => base.ParentCubeOrException.Dimensions[caseCubeDimensionID];

	internal CubeDimension CaseCubeDimensionOrNull => base.ParentCubeOrNull?.Dimensions.Find(caseCubeDimensionID);

	[Browsable(false)]
	[XmlIgnore]
	internal Dimension CaseDimensionOrException => CaseCubeDimensionOrException.DimensionOrNull;

	internal Dimension CaseDimensionOrNull => CaseCubeDimensionOrNull?.DimensionOrNull;

	public DataMiningMeasureGroupDimension()
	{
	}

	public DataMiningMeasureGroupDimension(string cubeDimensionId, string caseCubeDimensionId)
		: base(cubeDimensionId)
	{
		CaseCubeDimensionID = caseCubeDimensionId;
	}

	public DataMiningMeasureGroupDimension CopyTo(DataMiningMeasureGroupDimension obj)
	{
		CopyTo((MeasureGroupDimension)obj);
		obj.CaseCubeDimensionID = CaseCubeDimensionID;
		return obj;
	}

	public override MeasureGroupDimension Clone()
	{
		return CopyTo(new DataMiningMeasureGroupDimension());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!base.Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		CubeDimension caseCubeDimensionOrNull = CaseCubeDimensionOrNull;
		Dimension dimensionOrNull = base.DimensionOrNull;
		if (caseCubeDimensionOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.DataMiningMeasureGroupDimension_CaseCubeDimensionIsInvalid);
		}
		if (dimensionOrNull != null)
		{
			MiningModel miningModelOrNull = dimensionOrNull.MiningModelOrNull;
			if (miningModelOrNull == null)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.DataMiningMeasureGroupDimension_CubeDimensionShouldBeDataMiningDimension(((NamedComponent)base.CubeDimensionOrException).Name));
			}
			else if (caseCubeDimensionOrNull != null)
			{
				bool flag = false;
				Dimension dimensionOrNull2 = caseCubeDimensionOrNull.DimensionOrNull;
				if (dimensionOrNull2 != null)
				{
					MiningModelColumn keyColumn = miningModelOrNull.KeyColumn;
					if (keyColumn != null && keyColumn.SourceColumnOrNull is ScalarMiningStructureColumn { SourceObject: var sourceObject } && sourceObject is CubeAttribute)
					{
						flag = dimensionOrNull2 == ((CubeAttribute)(object)sourceObject).ParentOrException.DimensionOrNull;
					}
				}
				if (!flag)
				{
					errors.Add((IModelComponent)(object)this, ValidationSR.DataMiningMeasureGroupDimension_CaseDimensionsShouldMatch);
				}
			}
		}
		return count == errors.Count;
	}

	internal override bool HasSameDimensionalityAndGranularity(MeasureGroupDimension obj)
	{
		if (!(obj is DataMiningMeasureGroupDimension dataMiningMeasureGroupDimension))
		{
			return false;
		}
		return Utils.AreTrimmedIDsEqual(caseCubeDimensionID, dataMiningMeasureGroupDimension.caseCubeDimensionID);
	}
}
