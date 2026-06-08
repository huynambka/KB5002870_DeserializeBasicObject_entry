using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssObjectPositionProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.PointConverter.OrDefault(Point.Center);

	internal override IValueConverter Converter => StyleConverter;

	internal CssObjectPositionProperty()
		: base(PropertyNames.ObjectPosition, PropertyFlags.Animatable)
	{
	}
}
