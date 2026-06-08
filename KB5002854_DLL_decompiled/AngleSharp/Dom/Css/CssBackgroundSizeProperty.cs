using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBackgroundSizeProperty : CssProperty
{
	private static readonly IValueConverter ListConverter = Converters.BackgroundSizeConverter.FromList().OrDefault();

	internal override IValueConverter Converter => ListConverter;

	internal CssBackgroundSizeProperty()
		: base(PropertyNames.BackgroundSize, PropertyFlags.Animatable)
	{
	}
}
