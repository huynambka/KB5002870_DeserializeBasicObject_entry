using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("1A5D1111-F0FA-46b4-A048-C4328E7DD2BB")]
public sealed class DegenerateMeasureGroupDimension : RegularMeasureGroupDimension
{
	private StorageSharingMode shareDimensionStorage;

	[DefaultValue(StorageSharingMode.Distinct)]
	[LocalizedDescription("PropertyDescription_DegenerateMeasureGroupDimension_ShareDimensionStorage")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200")]
	public StorageSharingMode ShareDimensionStorage
	{
		get
		{
			return shareDimensionStorage;
		}
		set
		{
			shareDimensionStorage = value;
		}
	}

	public DegenerateMeasureGroupDimension()
	{
	}

	public DegenerateMeasureGroupDimension(string cubeDimensionId)
		: base(cubeDimensionId)
	{
	}

	public DegenerateMeasureGroupDimension CopyTo(DegenerateMeasureGroupDimension obj)
	{
		CopyTo((RegularMeasureGroupDimension)obj);
		obj.ShareDimensionStorage = ShareDimensionStorage;
		return obj;
	}

	public override MeasureGroupDimension Clone()
	{
		return CopyTo(new DegenerateMeasureGroupDimension());
	}

	internal override bool HasSameDimensionalityAndGranularity(MeasureGroupDimension obj)
	{
		if (!(obj is DegenerateMeasureGroupDimension degenerateMeasureGroupDimension))
		{
			return false;
		}
		return Utils.AreTrimmedIDsEqual(GetGranularityAttributeID(), degenerateMeasureGroupDimension.GetGranularityAttributeID());
	}
}
