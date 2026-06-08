using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssColorProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.ColorConverter.OrDefault(Color.Black);

	internal override IValueConverter Converter => StyleConverter;

	internal CssColorProperty()
		: base(PropertyNames.Color, PropertyFlags.Inherited | PropertyFlags.Hashless | PropertyFlags.Animatable)
	{
	}
}
