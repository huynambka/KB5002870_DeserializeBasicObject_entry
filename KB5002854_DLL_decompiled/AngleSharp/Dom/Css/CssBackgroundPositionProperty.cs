using AngleSharp.Css;
using AngleSharp.Css.Values;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBackgroundPositionProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.PointConverter.FromList().OrDefault(Point.Center);

	internal override IValueConverter Converter => ListConverter;

	internal CssBackgroundPositionProperty()
		: base(PropertyNames.BackgroundPosition, PropertyFlags.Animatable)
	{
	}
}
