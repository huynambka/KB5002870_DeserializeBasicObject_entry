using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssColumnFillProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.ColumnFillConverter.OrDefault(value: true);

	internal override IValueConverter Converter => StyleConverter;

	internal CssColumnFillProperty()
		: base(PropertyNames.ColumnFill)
	{
	}
}
