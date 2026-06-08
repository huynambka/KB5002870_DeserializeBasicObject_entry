using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderWidthProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LineWidthConverter.Periodic(PropertyNames.BorderTopWidth, PropertyNames.BorderRightWidth, PropertyNames.BorderBottomWidth, PropertyNames.BorderLeftWidth).OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderWidthProperty()
		: base(PropertyNames.BorderWidth, PropertyFlags.Animatable)
	{
	}
}
