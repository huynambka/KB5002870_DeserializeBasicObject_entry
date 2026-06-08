using AngleSharp.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Dom.Css;

internal sealed class CssBorderTopStyleProperty : CssProperty
{
	private static readonly IValueConverter StyleConverter = Converters.LineStyleConverter.OrDefault(LineStyle.None);

	internal override IValueConverter Converter => StyleConverter;

	internal CssBorderTopStyleProperty()
		: base(PropertyNames.BorderTopStyle)
	{
	}
}
