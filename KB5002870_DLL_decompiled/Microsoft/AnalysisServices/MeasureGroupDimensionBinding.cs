using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("30D79AC4-3579-4D63-9D69-B8F18FAFAC28")]
public sealed class MeasureGroupDimensionBinding : Binding
{
	private string cubeDimensionID;

	[XmlElement(IsNullable = false)]
	public string CubeDimensionID
	{
		get
		{
			return cubeDimensionID;
		}
		set
		{
			cubeDimensionID = Utils.Trim(value);
		}
	}

	internal static MeasureGroupDimensionBinding Copy(MeasureGroupDimensionBinding source, MeasureGroupDimensionBinding dest)
	{
		if (source == null)
		{
			return null;
		}
		if (dest != null)
		{
			return source.CopyTo(dest);
		}
		return (MeasureGroupDimensionBinding)source.Clone();
	}

	public MeasureGroupDimensionBinding CopyTo(MeasureGroupDimensionBinding obj)
	{
		CopyTo((Binding)obj);
		obj.CubeDimensionID = CubeDimensionID;
		return obj;
	}

	public override Binding Clone()
	{
		return CopyTo(new MeasureGroupDimensionBinding());
	}
}
