using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssOpacityProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.NumberConverter.OrDefault(1f);

	internal override IValueConverter Converter => StyleConverter;

	internal CssOpacityProperty()
		: base(PropertyNames.Opacity, PropertyFlags.Animatable)
	{
	}
}
