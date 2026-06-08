using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssUnicodeBidiProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.UnicodeModeConverter.OrDefault(UnicodeMode.Normal);

	internal override IValueConverter Converter => StyleConverter;

	internal CssUnicodeBidiProperty()
		: base(PropertyNames.UnicodeBidi)
	{
	}
}
