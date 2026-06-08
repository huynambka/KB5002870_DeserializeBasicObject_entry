using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssColumnCountProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.OptionalIntegerConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssColumnCountProperty()
		: base(PropertyNames.ColumnCount, PropertyFlags.Animatable)
	{
	}
}
