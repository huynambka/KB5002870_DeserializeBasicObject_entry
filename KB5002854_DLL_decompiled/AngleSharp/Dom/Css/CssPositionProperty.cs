using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssPositionProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.PositionModeConverter.OrDefault(PositionMode.Static);

	internal override IValueConverter Converter => StyleConverter;

	internal CssPositionProperty()
		: base(PropertyNames.Position)
	{
	}
}
