using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssClipProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.ShapeConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssClipProperty()
		: base(PropertyNames.Clip, PropertyFlags.Animatable)
	{
	}
}
