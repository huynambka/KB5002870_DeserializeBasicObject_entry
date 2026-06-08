using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssOutlineColorProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.InvertedColorConverter.OrDefault(Color.Transparent);

	internal override IValueConverter Converter => StyleConverter;

	internal CssOutlineColorProperty()
		: base(PropertyNames.OutlineColor, PropertyFlags.Animatable)
	{
	}
}
