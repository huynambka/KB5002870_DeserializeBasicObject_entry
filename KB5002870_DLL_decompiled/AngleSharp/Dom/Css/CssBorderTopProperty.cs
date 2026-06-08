using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderTopProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.WithAny(Converters.LineWidthConverter.Option().For(PropertyNames.BorderTopWidth), Converters.LineStyleConverter.Option().For(PropertyNames.BorderTopStyle), Converters.CurrentColorConverter.Option().For(PropertyNames.BorderTopColor)).OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderTopProperty()
		: base(PropertyNames.BorderTop, PropertyFlags.Animatable)
	{
	}
}
