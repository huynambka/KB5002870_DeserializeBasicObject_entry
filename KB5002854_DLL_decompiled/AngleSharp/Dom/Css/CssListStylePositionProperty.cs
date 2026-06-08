using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssListStylePositionProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.ListPositionConverter.OrDefault(ListPosition.Outside);

	internal override IValueConverter Converter => StyleConverter;

	internal CssListStylePositionProperty()
		: base(PropertyNames.ListStylePosition, PropertyFlags.Inherited)
	{
	}
}
