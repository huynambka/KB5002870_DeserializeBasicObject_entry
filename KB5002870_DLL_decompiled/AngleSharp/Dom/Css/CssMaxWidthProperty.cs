using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssMaxWidthProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.OptionalLengthOrPercentConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssMaxWidthProperty()
		: base(PropertyNames.MaxWidth, PropertyFlags.Animatable)
	{
	}
}
