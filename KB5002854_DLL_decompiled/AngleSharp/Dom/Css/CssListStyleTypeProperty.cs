using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssListStyleTypeProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.ListStyleConverter.OrDefault(ListStyle.Disc);

	internal override IValueConverter Converter => StyleConverter;

	internal CssListStyleTypeProperty()
		: base(PropertyNames.ListStyleType, PropertyFlags.Inherited)
	{
	}
}
