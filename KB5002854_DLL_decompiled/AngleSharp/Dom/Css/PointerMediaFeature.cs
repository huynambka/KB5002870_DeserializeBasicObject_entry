using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class PointerMediaFeature : MediaFeature
{
	private static readonly IValueConverter TheConverter = Map.PointerAccuracies.ToConverter();

	internal override IValueConverter Converter => TheConverter;

	public PointerMediaFeature()
		: base(FeatureNames.Pointer)
	{
	}

	public override bool Validate(RenderDevice device)
	{
		return 2 == 0;
	}
}
