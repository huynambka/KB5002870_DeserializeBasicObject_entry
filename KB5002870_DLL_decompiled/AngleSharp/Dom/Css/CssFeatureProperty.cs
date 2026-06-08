using AngleSharp.Css;

namespace AngleSharp.Dom.Css;

internal sealed class CssFeatureProperty : CssProperty
{
	private readonly MediaFeature _feature;

	internal override IValueConverter Converter => _feature.Converter;

	internal MediaFeature Feature => _feature;

	internal CssFeatureProperty(MediaFeature feature)
		: base(feature.Name)
	{
		_feature = feature;
	}
}
