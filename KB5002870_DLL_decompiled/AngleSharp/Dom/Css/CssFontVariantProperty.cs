using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssFontVariantProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.FontVariantConverter.OrDefault(FontVariant.Normal);

	internal override IValueConverter Converter => StyleConverter;

	internal CssFontVariantProperty()
		: base(PropertyNames.FontVariant, PropertyFlags.Inherited)
	{
	}
}
