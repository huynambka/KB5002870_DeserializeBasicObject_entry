using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class HoverMediaFeature : MediaFeature
{
	private static readonly IValueConverter TheConverter = Map.HoverAbilities.ToConverter();

	internal override IValueConverter Converter => TheConverter;

	public HoverMediaFeature()
		: base(FeatureNames.Hover)
	{
	}

	public override bool Validate(RenderDevice device)
	{
		return 2 == 0;
	}
}
