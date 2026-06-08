using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssWhiteSpaceProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.WhitespaceConverter.OrDefault(Whitespace.Normal);

	internal override IValueConverter Converter => StyleConverter;

	internal CssWhiteSpaceProperty()
		: base(PropertyNames.WhiteSpace, PropertyFlags.Inherited)
	{
	}
}
