using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderRadiusProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.BorderRadiusShorthandConverter.OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderRadiusProperty()
		: base(PropertyNames.BorderRadius, PropertyFlags.Animatable)
	{
	}
}
