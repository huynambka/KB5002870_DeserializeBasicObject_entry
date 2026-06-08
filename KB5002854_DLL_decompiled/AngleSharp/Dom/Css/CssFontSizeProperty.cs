using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssFontSizeProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.FontSizeConverter.OrDefault(FontSize.Medium.ToLength());

	internal override IValueConverter Converter => StyleConverter;

	internal CssFontSizeProperty()
		: base(PropertyNames.FontSize, PropertyFlags.Inherited | PropertyFlags.Unitless | PropertyFlags.Animatable)
	{
	}
}
