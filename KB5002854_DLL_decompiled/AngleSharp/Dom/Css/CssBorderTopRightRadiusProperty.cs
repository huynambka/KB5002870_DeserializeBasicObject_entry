using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderTopRightRadiusProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.BorderRadiusConverter.OrDefault(Length.Zero);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderTopRightRadiusProperty()
		: base(PropertyNames.BorderTopRightRadius, PropertyFlags.Animatable)
	{
	}
}
