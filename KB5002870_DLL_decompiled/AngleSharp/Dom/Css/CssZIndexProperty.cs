using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssZIndexProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.OptionalIntegerConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssZIndexProperty()
		: base(PropertyNames.ZIndex, PropertyFlags.Animatable)
	{
	}
}
