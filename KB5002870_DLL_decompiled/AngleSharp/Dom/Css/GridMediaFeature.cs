using AngleSharp.Css;

namespace AngleSharp.Dom.Css;

internal sealed class GridMediaFeature : MediaFeature
{
	internal override IValueConverter Converter => Converters.BinaryConverter;

	public GridMediaFeature()
		: base(FeatureNames.Grid)
	{
	}

	public override bool Validate(RenderDevice device)
	{
		bool isGrid = device.IsGrid;
		return !isGrid;
	}
}
