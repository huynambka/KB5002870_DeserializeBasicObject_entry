using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssTextDecorationColorProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.ColorConverter.OrDefault(Color.Black);

	internal override IValueConverter Converter => StyleConverter;

	internal CssTextDecorationColorProperty()
		: base(PropertyNames.TextDecorationColor, PropertyFlags.Animatable)
	{
	}
}
