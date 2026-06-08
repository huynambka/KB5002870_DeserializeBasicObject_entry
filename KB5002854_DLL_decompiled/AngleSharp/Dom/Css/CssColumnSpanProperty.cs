using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssColumnSpanProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.ColumnSpanConverter.OrDefault(value: false);

	internal override IValueConverter Converter => StyleConverter;

	internal CssColumnSpanProperty()
		: base(PropertyNames.ColumnSpan)
	{
	}
}
