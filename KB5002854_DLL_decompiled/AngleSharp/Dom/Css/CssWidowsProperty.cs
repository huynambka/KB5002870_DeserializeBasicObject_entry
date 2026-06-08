using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssWidowsProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.IntegerConverter.OrDefault(2);

	internal override IValueConverter Converter => StyleConverter;

	internal CssWidowsProperty()
		: base(PropertyNames.Widows, PropertyFlags.Inherited)
	{
	}
}
