using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssFontStyleProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.FontStyleConverter.OrDefault(FontStyle.Normal);

	internal override IValueConverter Converter => StyleConverter;

	internal CssFontStyleProperty()
		: base(PropertyNames.FontStyle, PropertyFlags.Inherited)
	{
	}
}
