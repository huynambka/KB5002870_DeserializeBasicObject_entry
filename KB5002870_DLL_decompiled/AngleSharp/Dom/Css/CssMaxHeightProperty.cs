using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssMaxHeightProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.OptionalLengthOrPercentConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssMaxHeightProperty()
		: base(PropertyNames.MaxHeight, PropertyFlags.Animatable)
	{
	}
}
