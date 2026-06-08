using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssFontFamilyProperty : CssProperty
{
	private enum SystemFonts
	{
		Serif,
		SansSerif,
		Monospace,
		Cursive,
		Fantasy
	}

	private static readonly IValueConverter StyleConverter = Converters.FontFamiliesConverter.OrDefault("Times New Roman");

	internal override IValueConverter Converter => StyleConverter;

	internal CssFontFamilyProperty()
		: base(PropertyNames.FontFamily, PropertyFlags.Inherited)
	{
	}
}
