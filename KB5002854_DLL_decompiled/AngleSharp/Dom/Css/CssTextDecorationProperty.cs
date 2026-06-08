using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssTextDecorationProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.WithAny(Converters.ColorConverter.Option().For(PropertyNames.TextDecorationColor), Converters.TextDecorationStyleConverter.Option().For(PropertyNames.TextDecorationStyle), Converters.TextDecorationLinesConverter.Option().For(PropertyNames.TextDecorationLine)).OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssTextDecorationProperty()
		: base(PropertyNames.TextDecoration, PropertyFlags.Animatable)
	{
	}
}
