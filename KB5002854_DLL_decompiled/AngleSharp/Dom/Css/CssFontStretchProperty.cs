using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssFontStretchProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.FontStretchConverter.OrDefault(FontStretch.Normal);

	internal override IValueConverter Converter => StyleConverter;

	internal CssFontStretchProperty()
		: base(PropertyNames.FontStretch, PropertyFlags.Inherited | PropertyFlags.Animatable)
	{
	}
}
