using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderStyleProperty : CssShorthandProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LineStyleConverter.Periodic(PropertyNames.BorderTopStyle, PropertyNames.BorderRightStyle, PropertyNames.BorderBottomStyle, PropertyNames.BorderLeftStyle).OrDefault();

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderStyleProperty()
		: base(PropertyNames.BorderStyle)
	{
	}
}
