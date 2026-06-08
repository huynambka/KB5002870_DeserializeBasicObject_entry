using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssQuotesProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.EvenStringsConverter.OrNone().OrDefault(new string[2] { "«", "»" });

	internal override IValueConverter Converter => StyleConverter;

	internal CssQuotesProperty()
		: base(PropertyNames.Quotes, PropertyFlags.Inherited)
	{
	}
}
