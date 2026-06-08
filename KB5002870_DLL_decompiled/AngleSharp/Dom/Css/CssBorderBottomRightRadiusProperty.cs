using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderBottomRightRadiusProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.BorderRadiusConverter.OrDefault(Length.Zero);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderBottomRightRadiusProperty()
		: base(PropertyNames.BorderBottomRightRadius, PropertyFlags.Animatable)
	{
	}
}
